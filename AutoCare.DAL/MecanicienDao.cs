using System;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace AutoCare.DAL
{
    public class MecanicienDao
    {
        public List<AutoCare.Models.Mecanicien> Lister(int utilisateur, string recherche = "", bool inclureArchives = false)
        {
            var resultat = new List<AutoCare.Models.Mecanicien>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur, true);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT IdMecanicien, Nom, Prenom, Telephone, Specialite, Actif, DateArchivage
FROM dbo.Mecanicien WHERE (@Archives=1 OR Actif=1)
AND (@Recherche=N'' OR CHARINDEX(@Recherche, Nom+N' '+Prenom+N' '+Specialite+N' '+Telephone)>0)
ORDER BY Nom, Prenom;", AtelierSql.Parametre("@Archives", inclureArchives), AtelierSql.Parametre("@Recherche", (recherche ?? "").Trim())))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new AutoCare.Models.Mecanicien
                        {
                            IdMecanicien = (int)lecteur["IdMecanicien"],
                            Nom = (string)lecteur["Nom"],
                            Prenom = (string)lecteur["Prenom"],
                            Telephone = (string)lecteur["Telephone"],
                            Specialite = (string)lecteur["Specialite"],
                            Actif = (bool)lecteur["Actif"],
                            DateArchivage = lecteur["DateArchivage"] == DBNull.Value ? (DateTime?)null : (DateTime)lecteur["DateArchivage"]
                        });
                    }
                }
            }
            return resultat;
        }
        public int Enregistrer(int utilisateur, AutoCare.Models.Mecanicien mecanicien)
        {
            if (mecanicien == null)
            {
                throw new ArgumentNullException("mecanicien");
            }
            mecanicien.Nom = AtelierSql.Texte(mecanicien.Nom, "Nom", 100);
            mecanicien.Prenom = AtelierSql.Texte(mecanicien.Prenom, "Prénom", 100);
            mecanicien.Telephone = AtelierSql.Texte(mecanicien.Telephone, "Téléphone", 20);
            mecanicien.Specialite = AtelierSql.Texte(mecanicien.Specialite, "Spécialité", 100);
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                string sql = mecanicien.IdMecanicien == 0 ? @"
INSERT dbo.Mecanicien(Nom, Prenom, Telephone, Specialite)
OUTPUT INSERTED.IdMecanicien VALUES(@Nom, @Prenom, @Telephone, @Specialite);" : @"
UPDATE dbo.Mecanicien SET Nom=@Nom, Prenom=@Prenom, Telephone=@Telephone, Specialite=@Specialite
OUTPUT INSERTED.IdMecanicien WHERE IdMecanicien=@Id AND Actif=1;";
                using (var commande = AtelierSql.Commande(connexion, transaction, sql,
                    AtelierSql.Parametre("@Id", mecanicien.IdMecanicien), AtelierSql.Parametre("@Nom", mecanicien.Nom),
                    AtelierSql.Parametre("@Prenom", mecanicien.Prenom), AtelierSql.Parametre("@Telephone", mecanicien.Telephone),
                    AtelierSql.Parametre("@Specialite", mecanicien.Specialite)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                    {
                        throw new InvalidOperationException("Mécanicien introuvable ou archivé.");
                    }
                    return (int)id;
                }
            });
        }
        public void Archiver(int utilisateur, int id, bool restaurer = false)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                if (!restaurer)
                {
                    using (var rendezVous = AtelierSql.Commande(connexion, transaction, "SELECT COUNT(*) FROM dbo.RendezVous WHERE IdMecanicien=@Id AND DateFin>SYSDATETIME() AND Statut IN(N'Confirmé',N'Reçu');", AtelierSql.Parametre("@Id", id)))
                    {
                        if ((int)rendezVous.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Ce mécanicien possède des rendez-vous confirmés. Traitez son planning avant de l’archiver.");
                        }
                    }
                    using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.Reparation WHERE IdMecanicien=@Id AND Statut NOT IN(N'Livré',N'Annulé');", AtelierSql.Parametre("@Id", id)))
                    {
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Réaffectez ou clôturez les réparations en cours avant d’archiver ce mécanicien.");
                        }
                    }
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Mecanicien SET Actif=@Actif, DateArchivage=CASE WHEN @Actif=1 THEN NULL ELSE SYSDATETIME() END
WHERE IdMecanicien=@Id AND Actif<>@Actif;", AtelierSql.Parametre("@Id", id), AtelierSql.Parametre("@Actif", restaurer)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Actualisez la liste : l’état du mécanicien a changé.");
                }
                return true;
            });
        }
    }
}
