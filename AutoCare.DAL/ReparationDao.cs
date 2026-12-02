using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class ReparationDao
    {
        private const string Selection = @"
SELECT r.*, v.Immatriculation, c.Prenom+N' '+c.Nom AS Client,
ISNULL(m.Prenom+N' '+m.Nom,N'Non affecté') AS Mecanicien
FROM dbo.Reparation r JOIN dbo.Vehicule v ON v.IdVehicule=r.IdVehicule
JOIN dbo.Client c ON c.IdClient=r.IdClient LEFT JOIN dbo.Mecanicien m ON m.IdMecanicien=r.IdMecanicien ";

        private static Reparation Lire(SqlDataReader lecteur)
        {
            return new Reparation
            {
                IdReparation = (int)lecteur["IdReparation"],
                IdRendezVous = lecteur["IdRendezVous"] == DBNull.Value ? (int?)null : (int)lecteur["IdRendezVous"],
                IdVehicule = (int)lecteur["IdVehicule"],
                IdClient = (int)lecteur["IdClient"],
                IdMecanicien = lecteur["IdMecanicien"] == DBNull.Value ? (int?)null : (int)lecteur["IdMecanicien"],
                Immatriculation = (string)lecteur["Immatriculation"],
                Client = (string)lecteur["Client"],
                Mecanicien = (string)lecteur["Mecanicien"],
                Symptomes = (string)lecteur["Symptomes"],
                Diagnostic = (string)lecteur["Diagnostic"],
                Statut = (string)lecteur["Statut"],
                Actif = (bool)lecteur["Actif"],
                DateCreation = (DateTime)lecteur["DateCreation"],
                DateArchivage = lecteur["DateArchivage"] == DBNull.Value ? (DateTime?)null : (DateTime)lecteur["DateArchivage"]
            };
        }
        internal static Reparation VerifierAcces(SqlConnection connexion, SqlTransaction transaction, int utilisateur, int id, bool garage = false)
        {
            var session = CompteDao.Session(connexion, transaction, utilisateur, garage);
            using (var commande = AtelierSql.Commande(connexion, transaction, Selection + @"
WHERE r.IdReparation=@Id AND (@Garage=1 OR r.IdClient=@Client);",
                AtelierSql.Parametre("@Id", id), AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient)))
            using (var lecteur = commande.ExecuteReader())
            {
                if (!lecteur.Read())
                {
                    throw new UnauthorizedAccessException("Dossier introuvable ou accès non autorisé.");
                }
                return Lire(lecteur);
            }
        }
        public List<Reparation> Lister(int utilisateur, bool inclureArchives = false, string recherche = "")
        {
            var resultat = new List<Reparation>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                using (var commande = AtelierSql.Commande(connexion, null, Selection + @"
WHERE (@Garage=1 OR r.IdClient=@Client) AND (@Archives=1 OR r.Actif=1)
AND (@Recherche=N'' OR CHARINDEX(@Recherche,v.Immatriculation+N' '+c.Prenom+N' '+c.Nom+N' '+r.Symptomes+N' '+r.Statut)>0)
ORDER BY r.IdReparation DESC;", AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient),
                    AtelierSql.Parametre("@Archives", inclureArchives || !session.EstGarage), AtelierSql.Parametre("@Recherche", (recherche ?? "").Trim())))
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
        public int Creer(int utilisateur, int vehicule, string symptomes)
        {
            symptomes = AtelierSql.Texte(symptomes, "Symptômes et demande du client", 1000);
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
                CreerDansTransaction(connexion, transaction, utilisateur, vehicule, symptomes, null, null, null));
        }
        private static int CreerDansTransaction(SqlConnection connexion, SqlTransaction transaction, int utilisateur,
            int vehicule, string symptomes, int? rendezVous, int? mecanicien, int? clientAttendu)
        {
            int client;
            using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT v.IdClient FROM dbo.Vehicule v JOIN dbo.Client c ON c.IdClient=v.IdClient
WHERE v.IdVehicule=@Vehicule AND v.Actif=1 AND c.Actif=1;", AtelierSql.Parametre("@Vehicule", vehicule)))
            {
                object resultat = verification.ExecuteScalar();
                if (resultat == null)
                {
                    throw new InvalidOperationException("Choisissez un véhicule et un propriétaire actifs.");
                }
                client = (int)resultat;
            }
            if (clientAttendu.HasValue && clientAttendu.Value != client)
            {
                throw new InvalidOperationException("Le propriétaire du véhicule a changé depuis le rendez-vous. Corrigez le rendez-vous avant la réception.");
            }
            using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.Reparation WITH(UPDLOCK,HOLDLOCK)
WHERE IdVehicule=@Vehicule AND Statut NOT IN(N'Livré',N'Annulé');", AtelierSql.Parametre("@Vehicule", vehicule)))
            {
                if ((int)verification.ExecuteScalar() > 0)
                {
                    throw new InvalidOperationException("Ce véhicule possède déjà un dossier de réparation ouvert.");
                }
            }
            int id;
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.Reparation(IdVehicule,IdClient,Symptomes,IdRendezVous,IdMecanicien)
OUTPUT INSERTED.IdReparation VALUES(@Vehicule,@Client,@Symptomes,@Rdv,@Mecanicien);",
                AtelierSql.Parametre("@Vehicule", vehicule), AtelierSql.Parametre("@Client", client), AtelierSql.Parametre("@Symptomes", symptomes),
                AtelierSql.Parametre("@Rdv", rendezVous), AtelierSql.Parametre("@Mecanicien", mecanicien)))
            {
                id = (int)commande.ExecuteScalar();
            }
            AtelierSql.Journal(connexion, transaction, id, utilisateur, "Réception", symptomes);
            return id;
        }
        public int ReceptionnerRendezVous(int utilisateur, int rendezVous)
        {
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int vehicule, client;
                int? mecanicien;
                string motif, statut;
                DateTime debut, fin;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT IdVehicule,IdClient,IdMecanicien,Motif,Statut,DateDebut,DateFin
FROM dbo.RendezVous WITH(UPDLOCK,HOLDLOCK) WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new ArgumentException("Rendez-vous introuvable.");
                    }
                    vehicule = (int)lecteur[0];
                    client = (int)lecteur[1];
                    mecanicien = lecteur[2] == DBNull.Value ? (int?)null : (int)lecteur[2];
                    motif = (string)lecteur[3];
                    statut = (string)lecteur[4];
                    debut = (DateTime)lecteur[5];
                    fin = (DateTime)lecteur[6];
                }
                // Rejouer l’action ouvre le même dossier, sans dupliquer la réception.
                using (var verification = AtelierSql.Commande(connexion, transaction, "SELECT IdReparation FROM dbo.Reparation WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous)))
                {
                    object existant = verification.ExecuteScalar();
                    if (existant != null)
                    {
                        return (int)existant;
                    }
                }
                if (statut != "Confirmé")
                {
                    throw new InvalidOperationException("Confirmez le rendez-vous avant de réceptionner le véhicule.");
                }
                mecanicien = PlanningDao.ChoisirLibre(connexion, transaction, debut, fin, mecanicien, rendezVous);
                int reparation = CreerDansTransaction(connexion, transaction, utilisateur, vehicule, motif, rendezVous, mecanicien, client);
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.RendezVous SET Statut=N'Reçu',IdMecanicien=@Mecanicien WHERE IdRendezVous=@Id;", AtelierSql.Parametre("@Id", rendezVous), AtelierSql.Parametre("@Mecanicien", mecanicien)))
                {
                    commande.ExecuteNonQuery();
                }
                RendezVousDao.Journal(connexion, transaction, rendezVous, utilisateur, "Reçu", "Dossier REP-" + reparation.ToString("D5") + " créé à la réception.");
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Rendez-vous réceptionné", "Rendez-vous n° " + rendezVous);
                return reparation;
            });
        }
        public void EnregistrerDiagnostic(int utilisateur, int id, int? mecanicien, string diagnostic)
        {
            diagnostic = AtelierSql.Texte(diagnostic, "Diagnostic", 2000);
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = VerifierAcces(connexion, transaction, utilisateur, id, true);
                if (!dossier.Actif || dossier.EstCloturee || dossier.Statut == "Prêt")
                {
                    throw new InvalidOperationException("Le diagnostic de ce dossier est verrouillé.");
                }
                if (mecanicien.HasValue)
                {
                    using (var verification = AtelierSql.Commande(connexion, transaction, "SELECT COUNT(*) FROM dbo.Mecanicien WHERE IdMecanicien=@Id AND Actif=1;", AtelierSql.Parametre("@Id", mecanicien)))
                    {
                        if ((int)verification.ExecuteScalar() != 1)
                        {
                            throw new ArgumentException("Choisissez un mécanicien actif.");
                        }
                    }
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Reparation SET Diagnostic=@Diagnostic,IdMecanicien=@Mecanicien,
Statut=CASE WHEN Statut=N'Reçu' THEN N'Diagnostic' ELSE Statut END WHERE IdReparation=@Id;",
                    AtelierSql.Parametre("@Id", id), AtelierSql.Parametre("@Diagnostic", diagnostic), AtelierSql.Parametre("@Mecanicien", mecanicien)))
                {
                    commande.ExecuteNonQuery();
                }
                AtelierSql.Journal(connexion, transaction, id, utilisateur, "Diagnostic / affectation", diagnostic);
                return true;
            });
        }
        internal static void VerifierLignesModifiables(SqlConnection connexion, SqlTransaction transaction, Reparation dossier)
        {
            if (!dossier.Actif || (dossier.Statut != "Reçu" && dossier.Statut != "Diagnostic"))
            {
                throw new InvalidOperationException("Les lignes sont modifiables pendant la réception et le diagnostic uniquement.");
            }
            using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.Devis WHERE IdReparation=@Id AND Statut IN(N'En attente',N'Accepté');", AtelierSql.Parametre("@Id", dossier.IdReparation)))
            {
                if ((int)verification.ExecuteScalar() > 0)
                {
                    throw new InvalidOperationException("Un devis est en attente ou accepté. Ses lignes sont verrouillées. Un devis refusé permet de préparer une nouvelle proposition.");
                }
            }
        }
        public void AjouterLigne(int utilisateur, int reparation, int? piece, string designation, decimal quantite, decimal prix)
        {
            if (quantite <= 0 || quantite > 10000 || decimal.Round(quantite, 3) != quantite)
            {
                throw new ArgumentException("Quantité : de 0,001 à 10 000, avec trois décimales maximum.");
            }
            if (piece.HasValue && decimal.Truncate(quantite) != quantite)
            {
                throw new ArgumentException("La quantité de pièces doit être un nombre entier.");
            }
            if (!piece.HasValue)
            {
                designation = AtelierSql.Texte(designation, "Prestation de main-d’œuvre", 150);
                if (prix < 0 || prix > 1000000 || decimal.Round(prix, 3) != prix)
                {
                    throw new ArgumentException("Prix unitaire invalide.");
                }
            }
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                VerifierLignesModifiables(connexion, transaction, dossier);
                if (piece.HasValue)
                {
                    using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT Designation,PrixVente FROM dbo.Piece WITH(UPDLOCK,HOLDLOCK) WHERE IdPiece=@Id AND Actif=1;", AtelierSql.Parametre("@Id", piece)))
                    using (var lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                        {
                            throw new ArgumentException("Choisissez une pièce active.");
                        }
                        designation = (string)lecteur[0];
                        prix = (decimal)lecteur[1];
                    }
                    // Réservation immédiate du stock disponible. Un retrait ou une annulation le restitue.
                    PieceDao.Mouvement(connexion, transaction, utilisateur, piece.Value, -(int)quantite, "Réservation pour réparation", reparation);
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.ReparationLigne(IdReparation,IdPiece,Designation,Quantite,PrixUnitaire)
VALUES(@Reparation,@Piece,@Designation,@Quantite,@Prix);", AtelierSql.Parametre("@Reparation", reparation),
                    AtelierSql.Parametre("@Piece", piece), AtelierSql.Parametre("@Designation", designation), AtelierSql.Parametre("@Quantite", quantite), AtelierSql.Parametre("@Prix", prix)))
                {
                    commande.ExecuteNonQuery();
                }
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Ligne ajoutée", designation + " · quantité " + quantite);
                return true;
            });
        }
        public void RetirerLigne(int utilisateur, int reparation, int ligne)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                VerifierLignesModifiables(connexion, transaction, dossier);
                int? piece;
                decimal quantite;
                string designation;
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT IdPiece,Quantite,Designation FROM dbo.ReparationLigne WHERE IdLigne=@Ligne AND IdReparation=@Reparation AND Actif=1;", AtelierSql.Parametre("@Ligne", ligne), AtelierSql.Parametre("@Reparation", reparation)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new ArgumentException("Ligne introuvable ou déjà retirée.");
                    }
                    piece = lecteur[0] == DBNull.Value ? (int?)null : (int)lecteur[0];
                    quantite = (decimal)lecteur[1];
                    designation = (string)lecteur[2];
                }
                if (piece.HasValue)
                {
                    PieceDao.Mouvement(connexion, transaction, utilisateur, piece.Value, (int)quantite, "Restitution après retrait de ligne", reparation);
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.ReparationLigne SET Actif=0,DateRetrait=SYSDATETIME() WHERE IdLigne=@Id;", AtelierSql.Parametre("@Id", ligne)))
                {
                    commande.ExecuteNonQuery();
                }
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Ligne retirée", designation);
                return true;
            });
        }
        public List<ReparationLigne> Lignes(int utilisateur, int reparation)
        {
            var resultat = new List<ReparationLigne>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                VerifierAcces(connexion, null, utilisateur, reparation);
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT IdLigne,IdPiece,Designation,Quantite,PrixUnitaire FROM dbo.ReparationLigne WHERE IdReparation=@Id AND Actif=1 ORDER BY IdLigne;", AtelierSql.Parametre("@Id", reparation)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new ReparationLigne { IdLigne = (int)lecteur[0], IdPiece = lecteur[1] == DBNull.Value ? (int?)null : (int)lecteur[1], Designation = (string)lecteur[2], Quantite = (decimal)lecteur[3], PrixUnitaire = (decimal)lecteur[4] });
                    }
                }
            }
            return resultat;
        }
        public void ChangerStatut(int utilisateur, int reparation, string statut)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                if (!dossier.Actif || dossier.EstCloturee)
                {
                    throw new InvalidOperationException("Ce dossier est clôturé ou archivé.");
                }
                bool transitionValide = (dossier.Statut == "Diagnostic" && statut == "En cours")
                    || (dossier.Statut == "En cours" && statut == "Prêt") || (dossier.Statut == "Prêt" && statut == "Livré")
                    || (statut == "Annulé" && dossier.Statut != "Prêt");
                if (!transitionValide)
                {
                    throw new ArgumentException("Suivez l’ordre : diagnostic, en cours, prêt, livré. L’annulation reste possible avant Prêt.");
                }
                if (statut == "En cours")
                {
                    using (var verification = AtelierSql.Commande(connexion, transaction, @"
SELECT COUNT(*) FROM dbo.Devis d JOIN dbo.Mecanicien m ON m.IdMecanicien=@Mecanicien
WHERE d.IdReparation=@Id AND d.Statut=N'Accepté' AND m.Actif=1;", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Mecanicien", dossier.IdMecanicien)))
                    {
                        if ((int)verification.ExecuteScalar() == 0)
                        {
                            throw new InvalidOperationException("Affectez un mécanicien actif et obtenez l’acceptation du devis avant de commencer.");
                        }
                    }
                }
                if (statut == "Annulé")
                {
                    using (var verification = AtelierSql.Commande(connexion, transaction, @"SELECT COUNT(*) FROM dbo.Paiement p JOIN dbo.Devis d ON d.IdDevis=p.IdDevis WHERE d.IdReparation=@Id AND p.Actif=1;", AtelierSql.Parametre("@Id", reparation)))
                    {
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Des paiements sont enregistrés. Traitez leur remboursement ou leur annulation comptable avant d’annuler le dossier.");
                        }
                    }
                    var restitutions = new List<ReparationLigne>();
                    using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT IdPiece,Quantite FROM dbo.ReparationLigne WHERE IdReparation=@Id AND Actif=1 AND IdPiece IS NOT NULL;", AtelierSql.Parametre("@Id", reparation)))
                    using (var lecteur = commande.ExecuteReader())
                    {
                        while (lecteur.Read())
                        {
                            restitutions.Add(new ReparationLigne { IdPiece = (int)lecteur[0], Quantite = (decimal)lecteur[1] });
                        }
                    }
                    foreach (var ligne in restitutions)
                    {
                        PieceDao.Mouvement(connexion, transaction, utilisateur, ligne.IdPiece.Value, (int)ligne.Quantite, "Restitution après annulation", reparation);
                    }
                    using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.Devis SET Statut=N'Refusé',DateDecision=SYSDATETIME(),IdDecideur=@Auteur WHERE IdReparation=@Id AND Statut=N'En attente';", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Auteur", utilisateur)))
                    {
                        commande.ExecuteNonQuery();
                    }
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.Reparation SET Statut=@Statut WHERE IdReparation=@Id;", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Statut", statut)))
                {
                    commande.ExecuteNonQuery();
                }
                if (statut == "Prêt")
                {
                    NotificationDao.Ajouter(connexion, transaction, reparation, null);
                }
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, statut, "Passage de " + dossier.Statut + " à " + statut + ".");
                return true;
            });
        }
        public void Archiver(int utilisateur, int reparation, bool restaurer = false)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                if (!dossier.EstCloturee)
                {
                    throw new InvalidOperationException("Seuls les dossiers livrés ou annulés peuvent être archivés.");
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Reparation SET Actif=@Actif,DateArchivage=CASE WHEN @Actif=1 THEN NULL ELSE SYSDATETIME() END
WHERE IdReparation=@Id AND Actif<>@Actif;", AtelierSql.Parametre("@Id", reparation), AtelierSql.Parametre("@Actif", restaurer)))
                {
                    AtelierSql.VerifierUneLigne(commande.ExecuteNonQuery(), "L’état du dossier a changé. Actualisez la liste.");
                }
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, restaurer ? "Restauration" : "Archivage", "Historique conservé.");
                return true;
            });
        }
        public List<JournalReparation> Historique(int utilisateur, int reparation)
        {
            var resultat = new List<JournalReparation>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                VerifierAcces(connexion, null, utilisateur, reparation);
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT DateAction,Action,Commentaire FROM dbo.JournalReparation WHERE IdReparation=@Id ORDER BY IdJournal DESC;", AtelierSql.Parametre("@Id", reparation)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new JournalReparation { DateAction = (DateTime)lecteur[0], Action = (string)lecteur[1], Commentaire = (string)lecteur[2] });
                    }
                }
            }
            return resultat;
        }
    }
}
