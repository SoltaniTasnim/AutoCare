using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class PaiementDao
    {
        private static void Valider(decimal montant, string mode, string reference, Guid operation)
        {
            if (montant <= 0 || montant > 1000000000000m || decimal.Round(montant, 3) != montant)
            {
                throw new ArgumentException("Le paiement doit être positif et comporter au maximum trois décimales.");
            }
            if (Array.IndexOf(new[] { "Espèces", "Carte", "Virement", "Chèque" }, mode) < 0)
            {
                throw new ArgumentException("Choisissez un mode de règlement valide.");
            }
            if ((reference ?? "").Length > 100)
            {
                throw new ArgumentException("Référence limitée à 100 caractères.");
            }
            if (operation == Guid.Empty)
            {
                throw new ArgumentException("Identifiant d’opération invalide.");
            }
        }
        internal static decimal MontantRecu(SqlConnection connexion, SqlTransaction transaction, int devis)
        {
            using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT ISNULL(SUM(Montant),0) FROM dbo.Paiement WHERE IdDevis=@Id AND Actif=1;", AtelierSql.Parametre("@Id", devis)))
            {
                return (decimal)commande.ExecuteScalar();
            }
        }
        internal static void ActualiserFacture(SqlConnection connexion, SqlTransaction transaction, int devis)
        {
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE f SET Statut=CASE WHEN ISNULL(p.Recu,0)>=d.TotalTTC THEN N'Payée' WHEN ISNULL(p.Recu,0)>0 THEN N'Partiellement réglée' ELSE N'Non réglée' END,
DateReglement=CASE WHEN ISNULL(p.Recu,0)>=d.TotalTTC THEN ISNULL(f.DateReglement,SYSDATETIME()) ELSE NULL END
FROM dbo.Facture f JOIN dbo.Devis d ON d.IdDevis=f.IdDevis
OUTER APPLY(SELECT SUM(Montant) AS Recu FROM dbo.Paiement WHERE IdDevis=d.IdDevis AND Actif=1) p
WHERE f.IdDevis=@Id;", AtelierSql.Parametre("@Id", devis)))
            {
                commande.ExecuteNonQuery();
            }
        }
        private static int EnregistrerDansTransaction(SqlConnection connexion, SqlTransaction transaction, int utilisateur, int devis, decimal montant, string mode, string reference, Guid operation)
        {
            using (var verification = AtelierSql.Commande(connexion, transaction, "SELECT IdPaiement,IdDevis,Montant,Mode,Reference,Actif FROM dbo.Paiement WITH(UPDLOCK,HOLDLOCK) WHERE CleOperation=@Cle;", AtelierSql.Parametre("@Cle", operation)))
            using (var lecteur = verification.ExecuteReader())
            {
                if (lecteur.Read())
                {
                    if ((int)lecteur[1] != devis || (decimal)lecteur[2] != montant || (string)lecteur[3] != mode || (string)lecteur[4] != reference)
                    {
                        throw new InvalidOperationException("Cette opération a déjà été utilisée pour un autre règlement.");
                    }
                    if (!(bool)lecteur[5])
                    {
                        throw new InvalidOperationException("Cette opération a été annulée. Enregistrez une nouvelle opération si nécessaire.");
                    }
                    return (int)lecteur[0];
                }
            }
            int reparation;
            decimal total;
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT d.IdReparation,d.TotalTTC FROM dbo.Devis d WITH(UPDLOCK,HOLDLOCK)
JOIN dbo.Reparation r ON r.IdReparation=d.IdReparation
WHERE d.IdDevis=@Id AND d.Statut=N'Accepté' AND r.Statut<>N'Annulé';", AtelierSql.Parametre("@Id", devis)))
            using (var lecteur = commande.ExecuteReader())
            {
                if (!lecteur.Read())
                {
                    throw new InvalidOperationException("Le règlement exige un devis accepté et un dossier non annulé.");
                }
                reparation = (int)lecteur[0];
                total = (decimal)lecteur[1];
            }
            decimal restant = total - MontantRecu(connexion, transaction, devis);
            if (montant > restant)
            {
                throw new InvalidOperationException("Le montant dépasse le solde restant de " + restant.ToString("N3") + " TND.");
            }
            int paiement;
            using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.Paiement(IdDevis,Montant,Mode,Reference,IdAuteur,CleOperation)
OUTPUT INSERTED.IdPaiement VALUES(@Devis,@Montant,@Mode,@Reference,@Auteur,@Cle);",
                AtelierSql.Parametre("@Devis", devis), AtelierSql.Parametre("@Montant", montant), AtelierSql.Parametre("@Mode", mode), AtelierSql.Parametre("@Reference", reference), AtelierSql.Parametre("@Auteur", utilisateur), AtelierSql.Parametre("@Cle", operation)))
            {
                paiement = (int)commande.ExecuteScalar();
            }
            ActualiserFacture(connexion, transaction, devis);
            AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Paiement enregistré", "Paiement n° " + paiement + " · " + montant.ToString("N3") + " TND · " + mode);
            return paiement;
        }
        public int Enregistrer(int utilisateur, int devis, decimal montant, string mode, string reference, Guid operation)
        {
            reference = (reference ?? "").Trim();
            Valider(montant, mode, reference, operation);
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
                EnregistrerDansTransaction(connexion, transaction, utilisateur, devis, montant, mode, reference, operation));
        }
        public void ReglerSolde(int utilisateur, int facture)
        {
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int devis;
                decimal total;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT d.IdDevis,d.TotalTTC FROM dbo.Facture f JOIN dbo.Devis d WITH(UPDLOCK,HOLDLOCK) ON d.IdDevis=f.IdDevis
WHERE f.IdFacture=@Id;", AtelierSql.Parametre("@Id", facture)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new ArgumentException("Facture introuvable.");
                    }
                    devis = (int)lecteur[0];
                    total = (decimal)lecteur[1];
                }
                decimal solde = total - MontantRecu(connexion, transaction, devis);
                if (solde <= 0)
                {
                    throw new InvalidOperationException("Cette facture est déjà réglée.");
                }
                EnregistrerDansTransaction(connexion, transaction, utilisateur, devis, solde, "Espèces", "Règlement du solde", Guid.NewGuid());
                return true;
            });
        }
        public List<Paiement> Lister(int utilisateur, int devis)
        {
            var resultat = new List<Paiement>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                int reparation;
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT IdReparation FROM dbo.Devis WHERE IdDevis=@Id;", AtelierSql.Parametre("@Id", devis)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                    {
                        throw new ArgumentException("Devis introuvable.");
                    }
                    reparation = (int)id;
                }
                ReparationDao.VerifierAcces(connexion, null, utilisateur, reparation);
                using (var commande = AtelierSql.Commande(connexion, null, @"
SELECT IdPaiement,DatePaiement,Montant,Mode,Reference,Actif,ISNULL(MotifAnnulation,N'') FROM dbo.Paiement WHERE IdDevis=@Id ORDER BY IdPaiement DESC;", AtelierSql.Parametre("@Id", devis)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new Paiement { IdPaiement = (int)lecteur[0], IdDevis = devis, DatePaiement = (DateTime)lecteur[1], Montant = (decimal)lecteur[2], Mode = (string)lecteur[3], Reference = (string)lecteur[4], Actif = (bool)lecteur[5], MotifAnnulation = (string)lecteur[6] });
                    }
                }
            }
            return resultat;
        }
        public void Annuler(int utilisateur, int paiement, string motif)
        {
            motif = AtelierSql.Texte(motif, "Motif de l’annulation", 250);
            if (motif.Length < 3)
            {
                throw new ArgumentException("Précisez le motif de l’annulation en au moins trois caractères.");
            }
            AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int devis, reparation;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT p.IdDevis,d.IdReparation FROM dbo.Paiement p WITH(UPDLOCK,HOLDLOCK)
JOIN dbo.Devis d WITH(UPDLOCK,HOLDLOCK) ON d.IdDevis=p.IdDevis WHERE p.IdPaiement=@Id AND p.Actif=1;", AtelierSql.Parametre("@Id", paiement)))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (!lecteur.Read())
                    {
                        throw new InvalidOperationException("Paiement introuvable ou déjà annulé.");
                    }
                    devis = (int)lecteur[0];
                    reparation = (int)lecteur[1];
                }
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
UPDATE dbo.Paiement SET Actif=0,DateAnnulation=SYSDATETIME(),MotifAnnulation=@Motif,IdAnnulateur=@Auteur WHERE IdPaiement=@Id;",
                    AtelierSql.Parametre("@Id", paiement), AtelierSql.Parametre("@Motif", motif), AtelierSql.Parametre("@Auteur", utilisateur)))
                {
                    commande.ExecuteNonQuery();
                }
                ActualiserFacture(connexion, transaction, devis);
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Paiement annulé", "Paiement n° " + paiement + " · " + motif);
                return true;
            });
        }
    }
}
