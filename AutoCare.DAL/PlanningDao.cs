using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class PlanningDao
    {
        public List<ChoixMecanicien> Mecaniciens(int utilisateur)
        {
            var resultat = new List<ChoixMecanicien>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur);
                using (var commande = new SqlCommand("SELECT IdMecanicien,Prenom+N' '+Nom FROM dbo.Mecanicien WHERE Actif=1 ORDER BY Nom,Prenom,IdMecanicien;", connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new ChoixMecanicien { IdMecanicien = (int)lecteur[0], NomComplet = (string)lecteur[1] });
                    }
                }
            }
            return resultat;
        }
        internal static bool EstLibre(SqlConnection connexion, SqlTransaction transaction, int mecanicien, DateTime debut, DateTime fin, int rendezVousExclu = 0)
        {
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Mecanicien WHERE IdMecanicien=@Mecanicien AND Actif=1)
AND NOT EXISTS(SELECT 1 FROM dbo.RendezVous WHERE IdRendezVous<>@Exclu AND Statut IN(N'Confirmé',N'Reçu')
AND (IdMecanicien=@Mecanicien OR IdMecanicien IS NULL) AND DateDebut<@Fin AND DateFin>@Debut)
AND NOT EXISTS(SELECT 1 FROM dbo.IndisponibiliteMecanicien WHERE IdMecanicien=@Mecanicien AND Actif=1 AND DateDebut<@Fin AND DateFin>@Debut)
THEN 1 ELSE 0 END;", AtelierSql.Parametre("@Mecanicien", mecanicien), AtelierSql.Parametre("@Exclu", rendezVousExclu),
                AtelierSql.Parametre("@Debut", debut), AtelierSql.Parametre("@Fin", fin)))
            {
                return (int)commande.ExecuteScalar() == 1;
            }
        }
        internal static List<int> VerrouillerMecaniciens(SqlConnection connexion, SqlTransaction transaction, int? mecanicien)
        {
            var resultat = new List<int>();
            // Même ordre de verrouillage pour les confirmations et les changements du planning.
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT IdMecanicien FROM dbo.Mecanicien WITH(UPDLOCK,HOLDLOCK)
WHERE Actif=1 AND (@Mecanicien IS NULL OR IdMecanicien=@Mecanicien) ORDER BY IdMecanicien;", AtelierSql.Parametre("@Mecanicien", mecanicien)))
            using (var lecteur = commande.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    resultat.Add((int)lecteur[0]);
                }
            }
            return resultat;
        }
        internal static int ChoisirLibre(SqlConnection connexion, SqlTransaction transaction, DateTime debut, DateTime fin, int? mecanicien, int rendezVousExclu = 0)
        {
            foreach (int candidat in VerrouillerMecaniciens(connexion, transaction, mecanicien))
            {
                if (EstLibre(connexion, transaction, candidat, debut, fin, rendezVousExclu))
                {
                    return candidat;
                }
            }
            throw new InvalidOperationException("Aucun mécanicien disponible sur ce créneau. Choisissez un autre horaire ou un autre mécanicien.");
        }
        public List<IndisponibiliteMecanicien> Indisponibilites(int utilisateur, int? mecanicien = null, bool inclureRetirees = false)
        {
            var resultat = new List<IndisponibiliteMecanicien>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur, true);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT i.IdIndisponibilite,i.IdMecanicien,m.Prenom+N' '+m.Nom,i.DateDebut,i.DateFin,i.Motif,i.Actif
FROM dbo.IndisponibiliteMecanicien i JOIN dbo.Mecanicien m ON m.IdMecanicien=i.IdMecanicien
WHERE (@Mecanicien IS NULL OR i.IdMecanicien=@Mecanicien) AND (@Archives=1 OR i.Actif=1) ORDER BY i.DateDebut DESC;",
                    AtelierSql.Parametre("@Mecanicien", mecanicien), AtelierSql.Parametre("@Archives", inclureRetirees)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new IndisponibiliteMecanicien { IdIndisponibilite = (int)lecteur[0], IdMecanicien = (int)lecteur[1], Mecanicien = (string)lecteur[2], DateDebut = (DateTime)lecteur[3], DateFin = (DateTime)lecteur[4], Motif = (string)lecteur[5], Actif = (bool)lecteur[6] });
                    }
                }
            }
            return resultat;
        }
        public int AjouterIndisponibilite(int utilisateur, int mecanicien, DateTime debut, DateTime fin, string motif)
        {
            if (debut.Date < DateTime.Today || fin <= debut || fin > DateTime.Today.AddDays(366))
            {
                throw new ArgumentException("Choisissez une période à partir d’aujourd’hui, avec une fin après le début et dans les 365 prochains jours.");
            }
            motif = AtelierSql.Texte(motif, "Motif de l’indisponibilité", 250);
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                if (VerrouillerMecaniciens(connexion, transaction, mecanicien).Count != 1)
                {
                    throw new ArgumentException("Choisissez un mécanicien actif.");
                }
                if (!EstLibre(connexion, transaction, mecanicien, debut, fin))
                {
                    throw new InvalidOperationException("Cette période chevauche un rendez-vous confirmé/reçu ou une indisponibilité. Traitez d’abord le conflit dans le planning.");
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.IndisponibiliteMecanicien(IdMecanicien,DateDebut,DateFin,Motif,IdAuteur)
OUTPUT INSERTED.IdIndisponibilite VALUES(@Mecanicien,@Debut,@Fin,@Motif,@Auteur);",
                    AtelierSql.Parametre("@Mecanicien", mecanicien), AtelierSql.Parametre("@Debut", debut), AtelierSql.Parametre("@Fin", fin), AtelierSql.Parametre("@Motif", motif), AtelierSql.Parametre("@Auteur", utilisateur)))
                {
                    return (int)commande.ExecuteScalar();
                }
            });
        }
        public void RetirerIndisponibilite(int utilisateur, int indisponibilite)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.IndisponibiliteMecanicien SET Actif=0,DateRetraitUtc=SYSUTCDATETIME() WHERE IdIndisponibilite=@Id AND Actif=1;", AtelierSql.Parametre("@Id", indisponibilite)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Cette indisponibilité est introuvable ou déjà retirée.");
                }
                return true;
            });
        }
    }
}
