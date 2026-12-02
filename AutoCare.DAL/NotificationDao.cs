using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.DAL
{
    public class NotificationDao
    {
        internal static void Ajouter(SqlConnection connexion, SqlTransaction transaction, int reparation, int? devis)
        {
            var message = Composer(connexion, transaction, reparation, devis);
            string cle = devis.HasValue ? "devis-" + devis.Value : "pret-" + reparation;
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
IF NOT EXISTS(SELECT 1 FROM dbo.NotificationEmail WITH(UPDLOCK,HOLDLOCK) WHERE CleEvenement=@Cle)
INSERT dbo.NotificationEmail(IdReparation,IdDevis,CleEvenement,TypeNotification,Destinataire,Sujet,Corps)
VALUES(@Reparation,@Devis,@Cle,@Type,@Email,@Sujet,@Corps);", AtelierSql.Parametre("@Reparation", reparation), AtelierSql.Parametre("@Devis", devis), AtelierSql.Parametre("@Cle", cle), AtelierSql.Parametre("@Type", message.TypeNotification), AtelierSql.Parametre("@Email", message.Destinataire), AtelierSql.Parametre("@Sujet", message.Sujet), AtelierSql.Parametre("@Corps", message.Corps)))
            {
                commande.ExecuteNonQuery();
            }
        }

        private static NotificationEmail Composer(SqlConnection connexion, SqlTransaction transaction, int reparation, int? devis)
        {
            string email, prenom, plaque;
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT ISNULL(c.Email,N''),c.Prenom,v.Immatriculation FROM dbo.Reparation r
JOIN dbo.Client c ON c.IdClient=r.IdClient JOIN dbo.Vehicule v ON v.IdVehicule=r.IdVehicule WHERE r.IdReparation=@Id;", AtelierSql.Parametre("@Id", reparation)))
            using (var lecteur = commande.ExecuteReader())
            {
                if (!lecteur.Read())
                {
                    throw new InvalidOperationException("Dossier introuvable pour la notification.");
                }

                email = (string)lecteur[0];
                prenom = (string)lecteur[1];
                plaque = (string)lecteur[2];
            }

            string type = devis.HasValue ? "Devis disponible" : "Véhicule prêt";
            string sujet, corps;
            if (devis.HasValue)
            {
                decimal total;
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT TotalTTC FROM dbo.Devis WHERE IdDevis=@Id AND IdReparation=@Reparation;", AtelierSql.Parametre("@Id", devis), AtelierSql.Parametre("@Reparation", reparation)))
                {
                    total = (decimal)commande.ExecuteScalar();
                }

                sujet = "AutoCare · Votre devis DEV-" + devis.Value.ToString("D5") + " est disponible";
                corps = "Bonjour " + prenom + ",\n\nVotre devis DEV-" + devis.Value.ToString("D5") + " pour le véhicule " + plaque + " est disponible.\nMontant TTC : " + total.ToString("N3") + " TND.\n\nOuvrez l’application AutoCare et connectez-vous avec votre identifiant et votre mot de passe. Dans Mes devis, consultez les prestations et acceptez ou refusez la proposition.\n\nPour toute question, contactez votre garage.\nL’équipe AutoCare";
            }
            else
            {
                sujet = "AutoCare · Votre véhicule " + plaque + " est prêt";
                corps = "Bonjour " + prenom + ",\n\nLa réparation de votre véhicule " + plaque + " est terminée. Votre véhicule est prêt à être récupéré au garage.\nDossier : REP-" + reparation.ToString("D5") + ".\n\nVous pouvez consulter le suivi et les documents dans votre espace AutoCare. Contactez le garage pour organiser la récupération.\n\nL’équipe AutoCare";
            }

            return new NotificationEmail
            {
                IdReparation = reparation,
                IdDevis = devis,
                Destinataire = email,
                TypeNotification = type,
                Sujet = sujet,
                Corps = corps
            };
        }

        private static NotificationEmail Lire(SqlDataReader lecteur)
        {
            return new NotificationEmail
            {
                IdNotification = (int)lecteur["IdNotification"],
                IdReparation = (int)lecteur["IdReparation"],
                IdDevis = lecteur["IdDevis"] == DBNull.Value ? (int? )null : (int)lecteur["IdDevis"],
                TypeNotification = (string)lecteur["TypeNotification"],
                Destinataire = (string)lecteur["Destinataire"],
                Sujet = (string)lecteur["Sujet"],
                Corps = (string)lecteur["Corps"],
                Etat = (string)lecteur["Etat"],
                DateCreationUtc = (DateTime)lecteur["DateCreationUtc"],
                Tentatives = (int)lecteur["Tentatives"],
                DerniereErreur = (string)lecteur["DerniereErreur"],
                JetonEnvoi = lecteur["JetonEnvoi"] == DBNull.Value ? (Guid? )null : (Guid)lecteur["JetonEnvoi"]
            };
        }

        public List<NotificationEmail> Lister(int utilisateur)
        {
            var resultat = new List<NotificationEmail>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur, true);
                using (var commande = new SqlCommand("SELECT TOP(200) * FROM dbo.NotificationEmail ORDER BY IdNotification DESC;", connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(Lire(lecteur));
                    }
                }
            }

            return resultat;
        }

        public NotificationEmail Prendre(int utilisateur, string cle = null, int? notification = null)
        {
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                NotificationEmail resultat;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT TOP(1) n.*,ISNULL(c.Email,N'') AS EmailActuel,c.Actif AS ClientActif,
CASE WHEN n.IdDevis IS NOT NULL AND d.Statut=N'En attente' AND r.Statut<>N'Annulé' THEN 1
WHEN n.IdDevis IS NULL AND r.Statut=N'Prêt' THEN 1 ELSE 0 END AS Pertinent
FROM dbo.NotificationEmail n WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Reparation r ON r.IdReparation=n.IdReparation
JOIN dbo.Client c ON c.IdClient=r.IdClient LEFT JOIN dbo.Devis d ON d.IdDevis=n.IdDevis
WHERE n.Etat=N'En attente' AND (@Cle IS NULL OR n.CleEvenement=@Cle) AND (@Id IS NULL OR n.IdNotification=@Id)
ORDER BY n.IdNotification;", AtelierSql.Parametre("@Cle", cle), AtelierSql.Parametre("@Id", notification)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        return (NotificationEmail)null;
                    }

                    resultat = Lire(lecteur);
                    resultat.Destinataire = (string)lecteur["EmailActuel"];
                    resultat.ClientActif = (bool)lecteur["ClientActif"];
                    resultat.EnvoiPertinent = (int)lecteur["Pertinent"] == 1;
                }

                if (resultat.EnvoiPertinent)
                {
                    var contenu = Composer(connexion, transaction, resultat.IdReparation, resultat.IdDevis);
                    resultat.Sujet = contenu.Sujet;
                    resultat.Corps = contenu.Corps;
                }

                resultat.JetonEnvoi = Guid.NewGuid();
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.NotificationEmail SET Etat=N'En cours',DateTentativeUtc=SYSUTCDATETIME(),Tentatives=Tentatives+1,JetonEnvoi=@Jeton,Destinataire=@Email,Sujet=@Sujet,Corps=@Corps
WHERE IdNotification=@Id;", AtelierSql.Parametre("@Id", resultat.IdNotification), AtelierSql.Parametre("@Jeton", resultat.JetonEnvoi), AtelierSql.Parametre("@Email", resultat.Destinataire), AtelierSql.Parametre("@Sujet", resultat.Sujet), AtelierSql.Parametre("@Corps", resultat.Corps)))
                {
                    commande.ExecuteNonQuery();
                }

                resultat.Etat = "En cours";
                return resultat;
            });
        }

        public void Terminer(int utilisateur, int notification, Guid jeton, bool envoye, string erreur)
        {
            erreur = (erreur ?? "");
            if (erreur.Length > 500)
            {
                erreur = erreur.Substring(0, 500);
            }

            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.NotificationEmail SET Etat=@Etat,DerniereErreur=@Erreur,
DateEnvoiUtc=CASE WHEN @Envoye=1 THEN SYSUTCDATETIME() ELSE NULL END
WHERE IdNotification=@Id AND Etat=N'En cours' AND JetonEnvoi=@Jeton;", AtelierSql.Parametre("@Id", notification), AtelierSql.Parametre("@Jeton", jeton), AtelierSql.Parametre("@Etat", envoye ? "Envoyé" : "Échec"), AtelierSql.Parametre("@Erreur", erreur), AtelierSql.Parametre("@Envoye", envoye)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "L’état de la tentative d’envoi a changé. Actualisez les notifications.");
                }

                return true;
            });
        }

        public void Relancer(int utilisateur, int notification)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.NotificationEmail SET Etat=N'En attente',JetonEnvoi=NULL
WHERE IdNotification=@Id AND (Etat=N'Échec' OR (Etat=N'En cours' AND DateTentativeUtc<DATEADD(minute,-5,SYSUTCDATETIME())));", AtelierSql.Parametre("@Id", notification)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Cette notification est déjà envoyée, en attente, ou son envoi est encore en cours.");
                }

                return true;
            });
        }
    }
}
