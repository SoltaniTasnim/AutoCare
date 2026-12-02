using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.DAL
{
    public class EntretienDao
    {
        public List<EntreeCarnet> Carnet(int utilisateur, int? vehicule = null)
        {
            var resultat = new List<EntreeCarnet>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT r.IdReparation,v.Immatriculation,r.DateCreation,r.KilometrageReception,r.Diagnostic,r.Statut,
STUFF((SELECT N'; '+l.Designation+N' × '+CONVERT(NVARCHAR(30),l.Quantite) FROM dbo.ReparationLigne l
WHERE l.IdReparation=r.IdReparation AND l.Actif=1 AND l.IdPiece IS NULL FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,N'') AS Interventions,
STUFF((SELECT N'; '+l.Designation+N' × '+CONVERT(NVARCHAR(30),l.Quantite) FROM dbo.ReparationLigne l
WHERE l.IdReparation=r.IdReparation AND l.Actif=1 AND l.IdPiece IS NOT NULL FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,2,N'') AS Pieces
FROM dbo.Reparation r JOIN dbo.Vehicule v ON v.IdVehicule=r.IdVehicule
WHERE (@Garage=1 OR r.IdClient=@Client) AND (@Vehicule IS NULL OR r.IdVehicule=@Vehicule)
ORDER BY r.DateCreation DESC,r.IdReparation DESC;", AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient), AtelierSql.Parametre("@Vehicule", vehicule)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new EntreeCarnet { IdReparation = (int)lecteur[0], Immatriculation = (string)lecteur[1], Date = (DateTime)lecteur[2], Kilometrage = lecteur[3] == DBNull.Value ? (int? )null : (int)lecteur[3], Diagnostic = (string)lecteur[4], Statut = (string)lecteur[5], Interventions = lecteur[6] as string ?? "", Pieces = lecteur[7] as string ?? "" });
                    }
                }
            }

            return resultat;
        }

        public void KilometrageReception(int utilisateur, int reparation, int kilometrage)
        {
            if (kilometrage < 0 || kilometrage > 5000000)
                throw new ArgumentException("Kilométrage : de 0 à 5 000 000 km.");
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = ReparationDao.VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                if (!dossier.Actif || (dossier.Statut != "Reçu" && dossier.Statut != "Diagnostic"))
                    throw new InvalidOperationException("Le kilométrage de réception se saisit avant les travaux.");
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT COUNT(*) FROM dbo.Reparation WHERE IdReparation=@Id AND KilometrageReception IS NOT NULL;", AtelierSql.Parametre("@Id", reparation)))
                    if ((int)commande.ExecuteScalar() != 0)
                        throw new InvalidOperationException("Le kilométrage de réception est déjà enregistré et conservé dans l’historique.");
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT Kilometrage,IdClient FROM dbo.Vehicule WITH(UPDLOCK,HOLDLOCK) WHERE IdVehicule=@Id;", AtelierSql.Parametre("@Id", dossier.IdVehicule)))
                using (var lecteur = commande.ExecuteReader())
                {
                    lecteur.Read();
                    if ((int)lecteur[1] != dossier.IdClient)
                        throw new InvalidOperationException("Le propriétaire a changé : ne modifiez pas cet ancien dossier.");
                    if (kilometrage < (int)lecteur[0])
                        throw new ArgumentException("Le kilométrage ne peut pas être inférieur au compteur déjà enregistré.");
                }

                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.Reparation SET KilometrageReception=@Km WHERE IdReparation=@Id; UPDATE dbo.Vehicule SET Kilometrage=@Km WHERE IdVehicule=@Vehicule;", AtelierSql.Parametre("@Km", kilometrage), AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Vehicule", dossier.IdVehicule)))
                    commande.ExecuteNonQuery();
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Kilométrage réception", kilometrage + " km");
                return true;
            });
        }

        public List<PhotoReception> Photos(int utilisateur, int reparation, bool archives = false)
        {
            var resultat = new List<PhotoReception>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                ReparationDao.VerifierAcces(connexion, null, utilisateur, reparation);
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT IdPhoto,Legende,DateAjout,Actif,MotifArchivage FROM dbo.PhotoReception WHERE IdReparation=@Id AND (Actif=1 OR @Archives=1) ORDER BY IdPhoto DESC;", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Archives", session.EstGarage && archives)))
                using (var lecteur = commande.ExecuteReader())
                    while (lecteur.Read())
                        resultat.Add(new PhotoReception { IdPhoto = (int)lecteur[0], Legende = (string)lecteur[1], DateAjout = (DateTime)lecteur[2], Actif = (bool)lecteur[3], MotifArchivage = (string)lecteur[4] });
            }

            return resultat;
        }

        public byte[] LirePhoto(int utilisateur, int photo)
        {
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                int dossier;
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT IdReparation FROM dbo.PhotoReception WHERE IdPhoto=@Id AND (Actif=1 OR @Garage=1);", AtelierSql.Parametre("@Id", photo), AtelierSql.Parametre("@Garage", session.EstGarage)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                        throw new UnauthorizedAccessException("Photo introuvable.");
                    dossier = (int)id;
                }

                ReparationDao.VerifierAcces(connexion, null, utilisateur, dossier);
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT ImagePng FROM dbo.PhotoReception WHERE IdPhoto=@Id;", AtelierSql.Parametre("@Id", photo)))
                    return (byte[])commande.ExecuteScalar();
            }
        }

        public int AjouterPhoto(int utilisateur, int reparation, string legende, byte[] image)
        {
            legende = AtelierSql.Texte(legende, "Légende", 200);
            byte[] signature =
            {
                137,
                80,
                78,
                71,
                13,
                10,
                26,
                10
            };
            if (image == null || image.Length < 8 || image.Length > 4194304)
                throw new ArgumentException("Photo PNG de 4 Mo maximum.");
            for (int i = 0; i < 8; i++)
                if (image[i] != signature[i])
                    throw new ArgumentException("Format PNG attendu.");
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = ReparationDao.VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                if (!dossier.Actif || (dossier.Statut != "Reçu" && dossier.Statut != "Diagnostic"))
                    throw new InvalidOperationException("Les photos de réception sont ajoutées avant le début des travaux.");
                int photo;
                using (var commande = AtelierSql.Commande(connexion, transaction, "INSERT dbo.PhotoReception(IdReparation,Legende,ImagePng,IdAuteur) OUTPUT INSERTED.IdPhoto VALUES(@Id,@Legende,@Image,@Auteur);", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Legende", legende), AtelierSql.Parametre("@Image", image), AtelierSql.Parametre("@Auteur", utilisateur)))
                    photo = (int)commande.ExecuteScalar();
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Photo de réception", legende);
                return photo;
            });
        }

        public void SupprimerPhoto(int utilisateur, int photo, string motif = "")
        {
            motif = AtelierSql.Texte(motif, "Motif de suppression", 300, false);
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int reparation;
                string legende;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT IdReparation,Legende FROM dbo.PhotoReception WITH(UPDLOCK,HOLDLOCK) WHERE IdPhoto=@Id;", AtelierSql.Parametre("@Id", photo)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new InvalidOperationException("Cette photo a déjà été supprimée ou n’existe plus. Actualisez la liste.");
                    }

                    reparation = (int)lecteur[0];
                    legende = (string)lecteur[1];
                }

                // En isolation Serializable, cette lecture conserve le verrou jusqu'au commit :
                // un autre poste ne peut pas démarrer les travaux pendant la suppression.
                var dossier = ReparationDao.VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                if (!dossier.Actif || (dossier.Statut != "Reçu" && dossier.Statut != "Diagnostic"))
                {
                    throw new InvalidOperationException("La suppression définitive est possible uniquement sur un dossier actif au statut Reçu ou Diagnostic. Après le début des travaux, utilisez Archiver.");
                }

                using (var commande = AtelierSql.Commande(connexion, transaction, "DELETE FROM dbo.PhotoReception WHERE IdPhoto=@Id AND IdReparation=@Dossier;", AtelierSql.Parametre("@Id", photo), AtelierSql.Parametre("@Dossier", reparation)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Photo déjà supprimée. Actualisez la liste.");
                }

                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Photo supprimée", "Photo n° " + photo + " · " + legende + (motif.Length == 0 ? "" : " · Motif : " + motif));
                return true;
            });
        }

        public void ArchiverPhoto(int utilisateur, int photo, string motif)
        {
            motif = AtelierSql.Texte(motif, "Motif d’archivage", 300);
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int dossier;
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT IdReparation FROM dbo.PhotoReception WITH(UPDLOCK,HOLDLOCK) WHERE IdPhoto=@Id AND Actif=1;", AtelierSql.Parametre("@Id", photo)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                        throw new InvalidOperationException("Photo déjà archivée ou introuvable.");
                    dossier = (int)id;
                }

                ReparationDao.VerifierAcces(connexion, transaction, utilisateur, dossier, true);
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.PhotoReception SET Actif=0,MotifArchivage=@Motif WHERE IdPhoto=@Id;", AtelierSql.Parametre("@Id", photo), AtelierSql.Parametre("@Motif", motif)))
                    commande.ExecuteNonQuery();
                AtelierSql.Journal(connexion, transaction, dossier, utilisateur, "Photo archivée", motif);
                return true;
            });
        }
    }
}
