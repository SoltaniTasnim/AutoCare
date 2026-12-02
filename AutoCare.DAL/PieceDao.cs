using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class PieceDao
    {
        public List<Piece> Lister(int utilisateur, string recherche = "", bool inclureArchives = false)
        {
            var resultat = new List<Piece>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur, true);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT * FROM dbo.Piece WHERE (@Archives=1 OR Actif=1)
AND (@Recherche=N'' OR CHARINDEX(@Recherche,Reference+N' '+Designation)>0) ORDER BY Designation;",
                    AtelierSql.Parametre("@Archives", inclureArchives), AtelierSql.Parametre("@Recherche", (recherche ?? "").Trim())))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new Piece
                        {
                            IdPiece = (int)lecteur["IdPiece"],
                            Reference = (string)lecteur["Reference"],
                            Designation = (string)lecteur["Designation"],
                            PrixVente = (decimal)lecteur["PrixVente"],
                            Stock = (int)lecteur["Stock"],
                            SeuilAlerte = (int)lecteur["SeuilAlerte"],
                            Actif = (bool)lecteur["Actif"],
                            DateArchivage = lecteur["DateArchivage"] == DBNull.Value ? (DateTime?)null : (DateTime)lecteur["DateArchivage"]
                        });
                    }
                }
            }
            return resultat;
        }
        public int Enregistrer(int utilisateur, Piece piece)
        {
            if (piece == null)
            {
                throw new ArgumentNullException("piece");
            }
            piece.Reference = AtelierSql.Texte(piece.Reference, "Référence", 50).ToUpperInvariant();
            piece.Designation = AtelierSql.Texte(piece.Designation, "Désignation", 150);
            if (piece.PrixVente < 0 || piece.PrixVente > 1000000 || decimal.Round(piece.PrixVente, 3) != piece.PrixVente)
            {
                throw new ArgumentException("Le prix doit être compris entre 0 et 1 000 000, avec trois décimales maximum.");
            }
            if (piece.SeuilAlerte < 0 || piece.SeuilAlerte > 1000000)
            {
                throw new ArgumentException("Seuil de stock invalide.");
            }
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                // Le stock se modifie exclusivement par des mouvements tracés, jamais par cette fiche.
                string sql = piece.IdPiece == 0 ? @"
INSERT dbo.Piece(Reference,Designation,PrixVente,SeuilAlerte)
OUTPUT INSERTED.IdPiece VALUES(@Reference,@Designation,@Prix,@Seuil);" : @"
UPDATE dbo.Piece SET Reference=@Reference,Designation=@Designation,PrixVente=@Prix,SeuilAlerte=@Seuil
OUTPUT INSERTED.IdPiece WHERE IdPiece=@Id AND Actif=1;";
                using (var commande = AtelierSql.Commande(connexion, transaction, sql,
                    AtelierSql.Parametre("@Id", piece.IdPiece), AtelierSql.Parametre("@Reference", piece.Reference),
                    AtelierSql.Parametre("@Designation", piece.Designation), AtelierSql.Parametre("@Prix", piece.PrixVente), AtelierSql.Parametre("@Seuil", piece.SeuilAlerte)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                    {
                        throw new InvalidOperationException("Pièce introuvable ou archivée.");
                    }
                    return (int)id;
                }
            });
        }
        internal static void Mouvement(SqlConnection connexion, SqlTransaction transaction, int utilisateur, int piece, int variation, string motif, int? reparation = null)
        {
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Piece SET Stock=Stock+@Variation WHERE IdPiece=@Piece AND Stock+@Variation BETWEEN 0 AND 1000000;
IF @@ROWCOUNT<>1 THROW 50001,N'Stock insuffisant ou limite de stock dépassée.',1;
INSERT dbo.MouvementStock(IdPiece,IdReparation,IdAuteur,Variation,Motif) VALUES(@Piece,@Reparation,@Auteur,@Variation,@Motif);",
                AtelierSql.Parametre("@Piece", piece), AtelierSql.Parametre("@Variation", variation), AtelierSql.Parametre("@Reparation", reparation),
                AtelierSql.Parametre("@Auteur", utilisateur), AtelierSql.Parametre("@Motif", motif)))
            {
                commande.ExecuteNonQuery();
            }
        }
        public void AjusterStock(int utilisateur, int piece, int variation, string motif)
        {
            if (variation == 0 || variation < -1000000 || variation > 1000000)
            {
                throw new ArgumentException("Indiquez une variation de stock non nulle, entre -1 000 000 et 1 000 000.");
            }
            motif = AtelierSql.Texte(motif, "Motif du mouvement", 250);
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                using (var verification = AtelierSql.Commande(connexion, transaction, "SELECT COUNT(*) FROM dbo.Piece WITH(UPDLOCK,HOLDLOCK) WHERE IdPiece=@Id AND Actif=1;", AtelierSql.Parametre("@Id", piece)))
                {
                    if ((int)verification.ExecuteScalar() != 1)
                    {
                        throw new InvalidOperationException("Choisissez une pièce active.");
                    }
                }
                Mouvement(connexion, transaction, utilisateur, piece, variation, motif);
                return true;
            });
        }
        public List<MouvementStock> Historique(int utilisateur, int piece)
        {
            var resultat = new List<MouvementStock>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur, true);
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT DateAction,Variation,Motif,IdReparation FROM dbo.MouvementStock WHERE IdPiece=@Id ORDER BY IdMouvement DESC;", AtelierSql.Parametre("@Id", piece)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new MouvementStock { DateAction = (DateTime)lecteur[0], Variation = (int)lecteur[1], Motif = (string)lecteur[2], IdReparation = lecteur[3] == DBNull.Value ? (int?)null : (int)lecteur[3] });
                    }
                }
            }
            return resultat;
        }
        public void Archiver(int utilisateur, int piece, bool restaurer = false)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                if (!restaurer)
                {
                    using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.ReparationLigne l JOIN dbo.Reparation r ON r.IdReparation=l.IdReparation
WHERE l.IdPiece=@Id AND l.Actif=1 AND r.Statut NOT IN(N'Livré',N'Annulé');", AtelierSql.Parametre("@Id", piece)))
                    {
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Cette pièce est réservée sur une réparation en cours. Clôturez le dossier avant de l’archiver.");
                        }
                    }
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Piece SET Actif=@Actif, DateArchivage=CASE WHEN @Actif=1 THEN NULL ELSE SYSDATETIME() END
WHERE IdPiece=@Id AND Actif<>@Actif;", AtelierSql.Parametre("@Id", piece), AtelierSql.Parametre("@Actif", restaurer)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Pièce introuvable ou état déjà modifié. Actualisez la liste.");
                }
                return true;
            });
        }
    }
}
