using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;

namespace AutoCare.DAL
{
    public class DocumentDao
    {
        public int CreerDevis(int utilisateur, int reparation, decimal tauxTVA)
        {
            if (tauxTVA < 0 || tauxTVA > 100 || decimal.Round(tauxTVA, 2) != tauxTVA)
            {
                throw new ArgumentException("Taux de TVA : de 0 à 100 %, avec deux décimales maximum.");
            }

            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                var dossier = ReparationDao.VerifierAcces(connexion, transaction, utilisateur, reparation, true);
                ReparationDao.VerifierLignesModifiables(connexion, transaction, dossier);
                if (dossier.Statut != "Diagnostic")
                {
                    throw new InvalidOperationException("Enregistrez d’abord le diagnostic.");
                }

                decimal totalHT;
                using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT SUM(ROUND(Quantite*PrixUnitaire,3)) FROM dbo.ReparationLigne WHERE IdReparation=@Id AND Actif=1;", AtelierSql.Parametre("@Id", reparation)))
                {
                    object resultat = commande.ExecuteScalar();
                    if (resultat == DBNull.Value)
                    {
                        throw new InvalidOperationException("Ajoutez au moins une pièce ou une prestation au dossier.");
                    }

                    totalHT = (decimal)resultat;
                }

                decimal montantTVA = decimal.Round(totalHT * tauxTVA / 100, 3, MidpointRounding.AwayFromZero);
                int devis;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.Devis(IdReparation,NomClient,Immatriculation,TotalHT,TauxTVA,MontantTVA,TotalTTC)
OUTPUT INSERTED.IdDevis VALUES(@Reparation,@Client,@Plaque,@HT,@Taux,@TVA,@TTC);", AtelierSql.Parametre("@Reparation", reparation), AtelierSql.Parametre("@Client", dossier.Client), AtelierSql.Parametre("@Plaque", dossier.Immatriculation), AtelierSql.Parametre("@HT", totalHT), AtelierSql.Parametre("@Taux", tauxTVA), AtelierSql.Parametre("@TVA", montantTVA), AtelierSql.Parametre("@TTC", totalHT + montantTVA)))
                {
                    devis = (int)commande.ExecuteScalar();
                }

                // Les lignes émises sont copiées : les changements du catalogue ne modifieront pas le devis.
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
INSERT dbo.DevisLigne(IdDevis,TypeLigne,Designation,Quantite,PrixUnitaire)
SELECT @Devis,CASE WHEN IdPiece IS NULL THEN N'Main-d’œuvre' ELSE N'Pièce' END,Designation,Quantite,PrixUnitaire
FROM dbo.ReparationLigne WHERE IdReparation=@Reparation AND Actif=1;", AtelierSql.Parametre("@Devis", devis), AtelierSql.Parametre("@Reparation", reparation)))
                {
                    commande.ExecuteNonQuery();
                }

                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Devis émis", "DEV-" + devis.ToString("D5") + " · " + (totalHT + montantTVA).ToString("N3") + " TND");
                NotificationDao.Ajouter(connexion, transaction, reparation, devis);
                return devis;
            });
        }

        public List<DocumentAtelier> Lister(int utilisateur, bool factures = false)
        {
            var resultat = new List<DocumentAtelier>();
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                var session = CompteDao.Session(connexion, null, utilisateur);
                string sql = factures ? @"
SELECT f.IdFacture AS IdDocument,d.IdDevis,d.IdReparation,d.NomClient,d.Immatriculation,
f.DateCreation,d.TotalHT,d.TauxTVA,d.MontantTVA,d.TotalTTC,f.Statut,f.DateReglement,
(SELECT ISNULL(SUM(p.Montant),0) FROM dbo.Paiement p WHERE p.IdDevis=d.IdDevis AND p.Actif=1) AS MontantRegle
FROM dbo.Facture f JOIN dbo.Devis d ON d.IdDevis=f.IdDevis JOIN dbo.Reparation r ON r.IdReparation=d.IdReparation
WHERE (@Garage=1 OR r.IdClient=@Client) ORDER BY f.IdFacture DESC;" : @"
SELECT d.IdDevis AS IdDocument,d.IdDevis,d.IdReparation,d.NomClient,d.Immatriculation,
d.DateCreation,d.TotalHT,d.TauxTVA,d.MontantTVA,d.TotalTTC,d.Statut,CAST(NULL AS DATETIME2) AS DateReglement,
(SELECT ISNULL(SUM(p.Montant),0) FROM dbo.Paiement p WHERE p.IdDevis=d.IdDevis AND p.Actif=1) AS MontantRegle
FROM dbo.Devis d JOIN dbo.Reparation r ON r.IdReparation=d.IdReparation
WHERE (@Garage=1 OR r.IdClient=@Client) ORDER BY d.IdDevis DESC;";
                using (var commande = AtelierSql.Commande(connexion, null, sql, AtelierSql.Parametre("@Garage", session.EstGarage), AtelierSql.Parametre("@Client", session.IdClient)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        int id = (int)lecteur["IdDocument"];
                        resultat.Add(new DocumentAtelier { IdDocument = id, IdDevis = (int)lecteur["IdDevis"], IdReparation = (int)lecteur["IdReparation"], Numero = (factures ? "FAC-" : "DEV-") + id.ToString("D5"), Client = (string)lecteur["NomClient"], Immatriculation = (string)lecteur["Immatriculation"], DateCreation = (DateTime)lecteur["DateCreation"], TotalHT = (decimal)lecteur["TotalHT"], TauxTVA = (decimal)lecteur["TauxTVA"], MontantTVA = (decimal)lecteur["MontantTVA"], TotalTTC = (decimal)lecteur["TotalTTC"], MontantRegle = (decimal)lecteur["MontantRegle"], Statut = (string)lecteur["Statut"], DateReglement = lecteur["DateReglement"] == DBNull.Value ? (DateTime? )null : (DateTime)lecteur["DateReglement"] });
                    }
                }
            }

            return resultat;
        }

        public List<DocumentLigne> Lignes(int utilisateur, int devis)
        {
            var resultat = new List<DocumentLigne>();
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
                using (var commande = AtelierSql.Commande(connexion, null, "SELECT TypeLigne,Designation,Quantite,PrixUnitaire FROM dbo.DevisLigne WHERE IdDevis=@Id ORDER BY IdLigne;", AtelierSql.Parametre("@Id", devis)))
                using (var lecteur = commande.ExecuteReader())
                {
                    while (lecteur.Read())
                    {
                        resultat.Add(new DocumentLigne { TypeLigne = (string)lecteur[0], Designation = (string)lecteur[1], Quantite = (decimal)lecteur[2], PrixUnitaire = (decimal)lecteur[3] });
                    }
                }
            }

            return resultat;
        }

        public void DeciderDevis(int utilisateur, int devis, bool accepter)
        {
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    int reparation;
                    string statut;
                    using (var commande = AtelierSql.Commande(connexion, transaction, "SELECT IdReparation,Statut FROM dbo.Devis WITH(UPDLOCK,HOLDLOCK) WHERE IdDevis=@Id;", AtelierSql.Parametre("@Id", devis)))
                    using (var lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                        {
                            throw new ArgumentException("Devis introuvable.");
                        }

                        reparation = (int)lecteur[0];
                        statut = (string)lecteur[1];
                    }

                    var dossier = ReparationDao.VerifierAcces(connexion, transaction, utilisateur, reparation);
                    if (statut != "En attente" || !dossier.Actif || dossier.Statut != "Diagnostic")
                    {
                        throw new InvalidOperationException("Ce devis a déjà été traité ou le dossier est clôturé.");
                    }

                    string decision = accepter ? "Accepté" : "Refusé";
                    using (var commande = AtelierSql.Commande(connexion, transaction, "UPDATE dbo.Devis SET Statut=@Statut,DateDecision=SYSDATETIME(),IdDecideur=@Auteur WHERE IdDevis=@Id;", AtelierSql.Parametre("@Id", devis), AtelierSql.Parametre("@Statut", decision), AtelierSql.Parametre("@Auteur", utilisateur)))
                    {
                        commande.ExecuteNonQuery();
                    }

                    AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Devis " + decision.ToLowerInvariant(), "DEV-" + devis.ToString("D5"));
                    transaction.Commit();
                }
            }
        }

        public int CreerFacture(int utilisateur, int devis)
        {
            return AtelierSql.TransactionGarage(utilisateur, (connexion, transaction) =>
            {
                int reparation;
                using (var commande = AtelierSql.Commande(connexion, transaction, @"
SELECT d.IdReparation FROM dbo.Devis d JOIN dbo.Reparation r ON r.IdReparation=d.IdReparation
WHERE d.IdDevis=@Id AND d.Statut=N'Accepté' AND r.Statut IN(N'Prêt',N'Livré');", AtelierSql.Parametre("@Id", devis)))
                {
                    object id = commande.ExecuteScalar();
                    if (id == null)
                    {
                        throw new InvalidOperationException("La facture exige un devis accepté et une réparation prête ou livrée.");
                    }

                    reparation = (int)id;
                }

                using (var verification = AtelierSql.Commande(connexion, transaction, "SELECT COUNT(*) FROM dbo.Facture WITH(UPDLOCK,HOLDLOCK) WHERE IdDevis=@Id;", AtelierSql.Parametre("@Id", devis)))
                {
                    if ((int)verification.ExecuteScalar() > 0)
                    {
                        throw new InvalidOperationException("Ce devis possède déjà une facture.");
                    }
                }

                int facture;
                using (var commande = AtelierSql.Commande(connexion, transaction, "INSERT dbo.Facture(IdDevis) OUTPUT INSERTED.IdFacture VALUES(@Id);", AtelierSql.Parametre("@Id", devis)))
                {
                    facture = (int)commande.ExecuteScalar();
                }

                PaiementDao.ActualiserFacture(connexion, transaction, devis);
                AtelierSql.Journal(connexion, transaction, reparation, utilisateur, "Facture émise", "FAC-" + facture.ToString("D5"));
                return facture;
            });
        }

        public void ReglerFacture(int utilisateur, int facture)
        {
            new PaiementDao().ReglerSolde(utilisateur, facture);
        }

    }
}
