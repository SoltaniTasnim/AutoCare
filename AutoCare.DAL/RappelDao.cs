using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.DAL
{
    public class RappelDao
    {
        private const string Selection = @"SELECT e.*,v.Immatriculation,v.Kilometrage,ISNULL(c.Email,N'') AS Email
FROM dbo.RappelEntretien e JOIN dbo.Vehicule v ON v.IdVehicule=e.IdVehicule JOIN dbo.Client c ON c.IdClient=e.IdClient ";
        private static RappelEntretien Lire(SqlDataReader l)
        {
            return new RappelEntretien
            {
                IdRappel = (int)l["IdRappel"],
                JoursAvant = (int)l["JoursAvant"],
                KmAvant = (int)l["KmAvant"],
                IdVehicule = (int)l["IdVehicule"],
                IdClient = (int)l["IdClient"],
                Immatriculation = (string)l["Immatriculation"],
                Libelle = (string)l["Libelle"],
                DateEcheance = l["DateEcheance"] == DBNull.Value ? (DateTime? )null : (DateTime)l["DateEcheance"],
                KilometrageEcheance = l["KilometrageEcheance"] == DBNull.Value ? (int? )null : (int)l["KilometrageEcheance"],
                KilometrageActuel = (int)l["Kilometrage"],
                Statut = (string)l["Statut"],
                EtatEnvoi = (string)l["EtatEnvoi"],
                DateTentativeUtc = l["DateTentativeUtc"] == DBNull.Value ? (DateTime? )null : (DateTime)l["DateTentativeUtc"],
                ErreurEnvoi = (string)l["ErreurEnvoi"],
                Email = (string)l["Email"],
                JetonEnvoi = l["JetonEnvoi"] == DBNull.Value ? (Guid? )null : (Guid)l["JetonEnvoi"]
            };
        }

        public List<RappelEntretien> Lister(int utilisateur, bool historique = false)
        {
            var resultat = new List<RappelEntretien>();
            using (var c = Connexion.Creer())
            {
                c.Open();
                var session = CompteDao.Session(c, null, utilisateur);
                using (var cmd = AtelierSql.Commande(c, null, Selection + @"WHERE v.IdClient=e.IdClient AND c.Actif=1 AND v.Actif=1
AND (@Garage=1 OR e.IdClient=@Client) AND (@Historique=1 OR e.Statut=N'Actif') ORDER BY e.DateEcheance,e.IdRappel DESC;", AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient), AtelierSql.Parametre("@Historique", historique)))
                using (var l = cmd.ExecuteReader())
                    while (l.Read())
                        resultat.Add(Lire(l));
            }

            return resultat;
        }

        public int Creer(int utilisateur, int vehicule, string libelle, DateTime? date, int? km, int joursAvant = 7, int kmAvant = 500)
        {
            if (joursAvant < 0 || joursAvant > 365 || kmAvant < 0 || kmAvant > 10000)
                throw new ArgumentException("Anticipation : 0 à 365 jours et 0 à 10 000 km.");
            libelle = AtelierSql.Texte(libelle, "Entretien / garantie", 150);
            if (!date.HasValue && !km.HasValue)
                throw new ArgumentException("Indiquez une date ou un kilométrage d’échéance.");
            if (km.HasValue && (km < 0 || km > 5000000))
                throw new ArgumentException("Kilométrage d’échéance invalide.");
            return AtelierSql.TransactionGarage(utilisateur, (c, t) =>
            {
                int client;
                using (var cmd = AtelierSql.Commande(c, t, "SELECT v.IdClient FROM dbo.Vehicule v WITH(UPDLOCK,HOLDLOCK) JOIN dbo.Client c ON c.IdClient=v.IdClient WHERE v.IdVehicule=@Id AND v.Actif=1 AND c.Actif=1;", AtelierSql.Parametre("@Id", vehicule)))
                {
                    object id = cmd.ExecuteScalar();
                    if (id == null)
                        throw new ArgumentException("Choisissez un véhicule actif.");
                    client = (int)id;
                }

                using (var verification = AtelierSql.Commande(c, t, @"
SELECT COUNT(*) FROM dbo.RappelEntretien WITH(UPDLOCK,HOLDLOCK)
WHERE IdVehicule=@V AND IdClient=@C AND Statut=N'Actif' AND UPPER(Libelle)=UPPER(@L)
AND (DateEcheance=@D OR (DateEcheance IS NULL AND @D IS NULL))
AND (KilometrageEcheance=@K OR (KilometrageEcheance IS NULL AND @K IS NULL));", AtelierSql.Parametre("@V", vehicule), AtelierSql.Parametre("@C", client), AtelierSql.Parametre("@L", libelle), AtelierSql.Parametre("@D", date.HasValue ? (object)date.Value.Date : null), AtelierSql.Parametre("@K", km)))
                {
                    if ((int)verification.ExecuteScalar() != 0)
                        throw new InvalidOperationException("Un rappel actif identique existe déjà pour ce véhicule et cette échéance. Consultez-le avant d’en créer un autre.");
                }

                using (var cmd = AtelierSql.Commande(c, t, "INSERT dbo.RappelEntretien(IdVehicule,IdClient,Libelle,DateEcheance,KilometrageEcheance,IdAuteur,JoursAvant,KmAvant) OUTPUT INSERTED.IdRappel VALUES(@V,@C,@L,@D,@K,@A,@Jours,@Avance);", AtelierSql.Parametre("@V", vehicule), AtelierSql.Parametre("@C", client), AtelierSql.Parametre("@L", libelle), AtelierSql.Parametre("@D", date.HasValue ? (object)date.Value.Date : null), AtelierSql.Parametre("@K", km), AtelierSql.Parametre("@A", utilisateur), AtelierSql.Parametre("@Jours", joursAvant), AtelierSql.Parametre("@Avance", kmAvant)))
                    return (int)cmd.ExecuteScalar();
            });
        }

        public void Supprimer(int utilisateur, int rappel)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                // La même protection de cinq minutes que la reprise d'envoi empêche
                // de supprimer un rappel pendant une tentative SMTP active.
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
DELETE FROM dbo.RappelEntretien WHERE IdRappel=@Id
AND (EtatEnvoi<>N'En cours' OR DateTentativeUtc<DATEADD(MINUTE,-5,SYSUTCDATETIME()));", AtelierSql.Parametre("@Id", rappel)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "Ce rappel a déjà été supprimé ou son email est en cours d’envoi. Attendez la fin de l’envoi puis actualisez.");
                }

                return true;
            });
        }

        public void Cloturer(int utilisateur, int rappel, bool termine)
        {
            AtelierSql.TransactionGarage(utilisateur, (c, t) =>
            {
                using (var cmd = AtelierSql.Commande(c, t, "UPDATE dbo.RappelEntretien SET Statut=@Statut WHERE IdRappel=@Id AND Statut=N'Actif' AND (EtatEnvoi<>N'En cours' OR DateTentativeUtc<DATEADD(MINUTE,-5,SYSUTCDATETIME()));", AtelierSql.Parametre("@Id", rappel), AtelierSql.Parametre("@Statut", termine ? "Terminé" : "Archivé")))
                    AtelierSql.VerifierUneLigne(cmd.ExecuteNonQuery(), "Rappel déjà traité ou envoi en cours.");
                return true;
            });
        }

        public RappelEntretien Prendre(int utilisateur, int rappel, DateTime aujourdHui)
        {
            return AtelierSql.TransactionGarage(utilisateur, (c, t) =>
            {
                RappelEntretien resultat;
                using (var cmd = AtelierSql.Commande(c, t, Selection.Replace("dbo.RappelEntretien e ", "dbo.RappelEntretien e WITH(UPDLOCK,HOLDLOCK) ") + @"WHERE e.IdRappel=@Id AND e.Statut=N'Actif' AND c.Actif=1 AND v.Actif=1 AND v.IdClient=e.IdClient
AND (e.DateEcheance<=DATEADD(DAY,e.JoursAvant,@Date) OR e.KilometrageEcheance-e.KmAvant<=v.Kilometrage)
AND (e.EtatEnvoi IN(N'En attente',N'Échec') OR (e.EtatEnvoi=N'En cours' AND e.DateTentativeUtc<DATEADD(MINUTE,-5,SYSUTCDATETIME())));", AtelierSql.Parametre("@Id", rappel), AtelierSql.Parametre("@Date", aujourdHui.Date)))
                using (var l = cmd.ExecuteReader())
                {
                    if (!l.Read())
                        return (RappelEntretien)null;
                    resultat = Lire(l);
                }

                resultat.JetonEnvoi = Guid.NewGuid();
                using (var cmd = AtelierSql.Commande(c, t, "UPDATE dbo.RappelEntretien SET EtatEnvoi=N'En cours',DateTentativeUtc=SYSUTCDATETIME(),Tentatives=Tentatives+1,JetonEnvoi=@Jeton WHERE IdRappel=@Id;", AtelierSql.Parametre("@Id", rappel), AtelierSql.Parametre("@Jeton", resultat.JetonEnvoi)))
                    cmd.ExecuteNonQuery();
                return resultat;
            });
        }

        public void Terminer(int utilisateur, int rappel, Guid jeton, bool succes, string erreur)
        {
            erreur = erreur ?? "";
            if (erreur.Length > 500)
                erreur = erreur.Substring(0, 500);
            AtelierSql.TransactionGarage(utilisateur, (c, t) =>
            {
                using (var cmd = AtelierSql.Commande(c, t, "UPDATE dbo.RappelEntretien SET EtatEnvoi=@Etat,ErreurEnvoi=@Erreur WHERE IdRappel=@Id AND JetonEnvoi=@Jeton AND EtatEnvoi=N'En cours';", AtelierSql.Parametre("@Id", rappel), AtelierSql.Parametre("@Jeton", jeton), AtelierSql.Parametre("@Etat", succes ? "Envoyé" : "Échec"), AtelierSql.Parametre("@Erreur", erreur)))
                    AtelierSql.VerifierUneLigne(cmd.ExecuteNonQuery(), "La tentative a changé. Actualisez.");
                return true;
            });
        }
    }
}
