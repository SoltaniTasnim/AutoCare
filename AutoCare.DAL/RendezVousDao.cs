using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class RendezVousDao
    {
        private const string Selection = @"
SELECT r.IdRendezVous,r.IdVehicule,r.DateDebut,r.DateFin,r.Motif,r.Statut,ISNULL(r.NoteGarage,N'') AS NoteGarage,
v.Immatriculation,c.Prenom+N' '+c.Nom AS Client,r.IdMecanicien,
ISNULL(m.Prenom+N' '+m.Nom,N'Sans préférence / à affecter') AS Mecanicien,p.IdReparation
FROM dbo.RendezVous r JOIN dbo.Vehicule v ON v.IdVehicule=r.IdVehicule JOIN dbo.Client c ON c.IdClient=r.IdClient
LEFT JOIN dbo.Mecanicien m ON m.IdMecanicien=r.IdMecanicien LEFT JOIN dbo.Reparation p ON p.IdRendezVous=r.IdRendezVous ";
        public List<RendezVous> Lister(int utilisateur, string statut = "")
        {
            var resultat = new List<RendezVous>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                using (var commande = AtelierSql.Commande(connexion, null, Selection + @"
WHERE (@Garage=1 OR r.IdClient=@Client) AND (@Statut=N'' OR r.Statut=@Statut) ORDER BY r.DateDebut DESC,r.IdRendezVous DESC;",
                    AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient), AtelierSql.Parametre("@Statut", statut ?? "")))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new RendezVous { IdRendezVous = (int)lecteur["IdRendezVous"], IdVehicule = (int)lecteur["IdVehicule"], DateDebut = (DateTime)lecteur["DateDebut"], DateFin = (DateTime)lecteur["DateFin"], Motif = (string)lecteur["Motif"], Statut = (string)lecteur["Statut"], NoteGarage = (string)lecteur["NoteGarage"], Immatriculation = (string)lecteur["Immatriculation"], Client = (string)lecteur["Client"], Mecanicien = (string)lecteur["Mecanicien"], IdMecanicien = lecteur["IdMecanicien"] == DBNull.Value ? (int?)null : (int)lecteur["IdMecanicien"], IdReparation = lecteur["IdReparation"] == DBNull.Value ? (int?)null : (int)lecteur["IdReparation"] });
                    }
                }
            }
            return resultat;
        }
        public List<CreneauPlanning> Disponibles(int utilisateur, DateTime jour, int? mecanicien = null)
        {
            var resultat = new List<CreneauPlanning>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                CompteDao.Session(connexion, null, utilisateur);
                var candidats = new List<int>();
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT IdMecanicien FROM dbo.Mecanicien WHERE Actif=1 AND (@Id IS NULL OR IdMecanicien=@Id);", AtelierSql.Parametre("@Id", mecanicien)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        candidats.Add((int)lecteur[0]);
                    }
                }
                foreach (var creneau in ReglesPlanning.Creneaux(jour))
                {
                    foreach (int candidat in candidats)
                    {
                        if (PlanningDao.EstLibre(connexion, null, candidat, creneau.Debut, creneau.Debut.AddHours(1)))
                        {
                            resultat.Add(creneau);
                            break;
                        }
                    }
                }
            }
            return resultat;
        }
        internal static void Journal(SqlConnection connexion, SqlTransaction transaction, int rendezVous, int auteur, string action, string note)
        {
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.JournalRendezVous(IdRendezVous,IdAuteur,Action,Commentaire) VALUES(@Id,@Auteur,@Action,@Note);",
                AtelierSql.Parametre("@Id", rendezVous), AtelierSql.Parametre("@Auteur", auteur), AtelierSql.Parametre("@Action", action), AtelierSql.Parametre("@Note", note ?? "")))
            {
                commande.ExecuteNonQuery();
            }
        }
        public int Demander(int utilisateur, int vehicule, DateTime debut, string motif, int? mecanicien = null)
        {
            ReglesPlanning.Valider(debut);
            motif = (motif ?? "").Trim();
            if (motif.Length < 5 || motif.Length > 500)
            {
                throw new ArgumentException("Décrivez le motif en 5 à 500 caractères.");
            }
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    var session = CompteDao.Session(connexion, transaction, utilisateur);
                    int client;
                    using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT v.IdClient FROM dbo.Vehicule v JOIN dbo.Client c ON c.IdClient=v.IdClient
WHERE v.IdVehicule=@Vehicule AND v.Actif=1 AND c.Actif=1 AND (@Garage=1 OR v.IdClient=@Client);",
                        AtelierSql.Parametre("@Vehicule", vehicule), AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient)))
                    {
                        object valeur = commande.ExecuteScalar();
                        if (valeur == null)
                        {
                            throw new UnauthorizedAccessException("Véhicule introuvable, archivé ou non autorisé.");
                        }
                        client = (int)valeur;
                    }
                    PlanningDao.ChoisirLibre(connexion, transaction, debut, debut.AddHours(1), mecanicien);
                    using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.RendezVous WITH(UPDLOCK,HOLDLOCK)
WHERE IdVehicule=@Vehicule AND Statut IN(N'Demandé',N'Confirmé',N'Reçu') AND DateDebut<@Fin AND DateFin>@Debut;",
                        AtelierSql.Parametre("@Vehicule", vehicule), AtelierSql.Parametre("@Debut", debut), AtelierSql.Parametre("@Fin", debut.AddHours(1))))
                    {
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Un rendez-vous existe déjà pour ce véhicule sur cet horaire.");
                        }
                    }
                    int id;
                    using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.RendezVous(IdVehicule,IdClient,DateDebut,DateFin,Motif,IdCreateur,IdMecanicien)
OUTPUT INSERTED.IdRendezVous VALUES(@Vehicule,@Client,@Debut,@Fin,@Motif,@Auteur,@Mecanicien);",
                        AtelierSql.Parametre("@Vehicule", vehicule), AtelierSql.Parametre("@Client", client), AtelierSql.Parametre("@Debut", debut), AtelierSql.Parametre("@Fin", debut.AddHours(1)), AtelierSql.Parametre("@Motif", motif), AtelierSql.Parametre("@Auteur", utilisateur), AtelierSql.Parametre("@Mecanicien", mecanicien)))
                    {
                        id = (int)commande.ExecuteScalar();
                    }
                    Journal(connexion, transaction, id, utilisateur, "Demandé", motif);
                    transaction.Commit();
                    return id;
                }
            }
        }
        public void ChangerStatut(int utilisateur, int rendezVous, string statut, string note, int? mecanicien = null)
        {
            note = (note ?? "").Trim();
            if (note.Length > 1000)
            {
                throw new ArgumentException("Le commentaire est limité à 1000 caractères.");
            }
            if (statut != "Confirmé" && statut != "Refusé" && statut != "Annulé")
            {
                throw new ArgumentException("Statut non autorisé.");
            }
            if (statut == "Refusé" && note.Length < 3)
            {
                throw new ArgumentException("Précisez le motif du refus.");
            }
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    var session = CompteDao.Session(connexion, transaction, utilisateur);
                    string ancien;
                    DateTime debut, fin;
                    int client;
                    int? affectation;
                    using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT Statut,DateDebut,DateFin,IdClient,IdMecanicien FROM dbo.RendezVous WITH(UPDLOCK,HOLDLOCK) WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous)))
                    using (var lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                        {
                            throw new ArgumentException("Rendez-vous introuvable.");
                        }
                        ancien = (string)lecteur[0];
                        debut = (DateTime)lecteur[1];
                        fin = (DateTime)lecteur[2];
                        client = (int)lecteur[3];
                        affectation = lecteur[4] == DBNull.Value ? (int?)null : (int)lecteur[4];
                    }
                    if (!session.EstGarage && (session.IdClient != client || statut != "Annulé"))
                    {
                        throw new UnauthorizedAccessException("Cette décision est réservée au garage ou au propriétaire de la demande.");
                    }
                    if (ancien == "Annulé" || ancien == "Refusé" || ancien == "Reçu")
                    {
                        throw new InvalidOperationException("Ce rendez-vous est déjà clôturé ou réceptionné.");
                    }
                    if (debut <= DateTime.Now)
                    {
                        throw new InvalidOperationException("Le rendez-vous a déjà commencé. Une réception reste possible depuis un rendez-vous confirmé.");
                    }
                    if (statut != "Annulé" && ancien != "Demandé")
                    {
                        throw new InvalidOperationException("Seule une demande en attente peut être confirmée ou refusée.");
                    }
                    if (statut == "Confirmé")
                    {
                        affectation = PlanningDao.ChoisirLibre(connexion, transaction, debut, fin, mecanicien ?? affectation, rendezVous);
                    }
                    using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.RendezVous SET Statut=@Statut,NoteGarage=@Note,IdMecanicien=@Mecanicien WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous), AtelierSql.Parametre("@Statut", statut), AtelierSql.Parametre("@Note", note), AtelierSql.Parametre("@Mecanicien", affectation)))
                    {
                        commande.ExecuteNonQuery();
                    }
                    Journal(connexion, transaction, rendezVous, utilisateur, statut, note);
                    transaction.Commit();
                }
            }
        }
        public void Reaffecter(int utilisateur, int rendezVous, int? mecanicien)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                DateTime debut, fin;
                string statut;
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT DateDebut,DateFin,Statut FROM dbo.RendezVous WITH(UPDLOCK,HOLDLOCK) WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new ArgumentException("Rendez-vous introuvable.");
                    }
                    debut = (DateTime)lecteur[0];
                    fin = (DateTime)lecteur[1];
                    statut = (string)lecteur[2];
                }
                if (statut != "Confirmé" || debut <= DateTime.Now)
                {
                    throw new InvalidOperationException("Seul un rendez-vous confirmé à venir peut être réaffecté.");
                }
                int affectation = PlanningDao.ChoisirLibre(connexion, transaction, debut, fin, mecanicien, rendezVous);
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.RendezVous SET IdMecanicien=@Mecanicien WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous), AtelierSql.Parametre("@Mecanicien", affectation)))
                {
                    commande.ExecuteNonQuery();
                }
                Journal(connexion, transaction, rendezVous, utilisateur, "Affectation", "Mécanicien n° " + affectation + " affecté au rendez-vous.");
                return true;
            });
        }
        public List<JournalRendezVous> Historique(int utilisateur, int rendezVous)
        {
            var resultat = new List<JournalRendezVous>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT j.DateAction,j.Action,ISNULL(j.Commentaire,N'') FROM dbo.JournalRendezVous j JOIN dbo.RendezVous r ON r.IdRendezVous=j.IdRendezVous
WHERE j.IdRendezVous=@Id AND (@Garage=1 OR r.IdClient=@Client) ORDER BY j.IdJournal;",
                    AtelierSql.Parametre("@Id", rendezVous), AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new JournalRendezVous { DateAction = (DateTime)lecteur[0], Action = (string)lecteur[1], Commentaire = (string)lecteur[2] });
                    }
                }
            }
            return resultat;
        }
    }
}
