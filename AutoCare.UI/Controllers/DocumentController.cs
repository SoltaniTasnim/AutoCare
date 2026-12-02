using System.Collections.Generic;
using AutoCare.DAL;
using AutoCare.Models;
namespace AutoCare.UI.Controllers
{
    public class DocumentController
    {
        private readonly int utilisateur;
        private readonly DocumentDao dao = new DocumentDao();
        public DocumentController(int idUtilisateur)
        {
            utilisateur = idUtilisateur;
        }

        public List<DocumentAtelier> Lister(bool factures = false)
        {
            return dao.Lister(utilisateur, factures);
        }
        public List<DocumentLigne> Lignes(int devis)
        {
            return dao.Lignes(utilisateur, devis);
        }
        public int CreerDevis(int reparation, decimal tauxTVA)
        {
            return dao.CreerDevis(utilisateur, reparation, tauxTVA);
        }
        public void DeciderDevis(int devis, bool accepter)
        {
            dao.DeciderDevis(utilisateur, devis, accepter);
        }
        public int CreerFacture(int devis)
        {
            return dao.CreerFacture(utilisateur, devis);
        }
        public void ReglerFacture(int facture)
        {
            dao.ReglerFacture(utilisateur, facture);
        }
        public List<Paiement> Paiements(int devis)
        {
            return new PaiementDao().Lister(utilisateur, devis);
        }
        public int EnregistrerPaiement(int devis, decimal montant, string mode, string reference, System.Guid operation)
        {
            return new PaiementDao().Enregistrer(utilisateur, devis, montant, mode, reference, operation);
        }
        public void AnnulerPaiement(int paiement, string motif)
        {
            new PaiementDao().Annuler(utilisateur, paiement, motif);
        }
    }
}
