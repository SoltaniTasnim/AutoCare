using System.Collections.Generic;
using AutoCare.DAL;
using AutoCare.Models;
namespace AutoCare.UI.Controllers
{
    public class ReparationController
    {
        private readonly int utilisateur;
        private readonly ReparationDao dao = new ReparationDao();
        public ReparationController(int idUtilisateur)
        {
            utilisateur = idUtilisateur;
        }

        public List<Reparation> Lister(bool archives = false, string recherche = "")
        {
            return dao.Lister(utilisateur, archives, recherche);
        }
        public int Creer(int vehicule, string symptomes)
        {
            return dao.Creer(utilisateur, vehicule, symptomes);
        }
        public int ReceptionnerRendezVous(int rendezVous)
        {
            return dao.ReceptionnerRendezVous(utilisateur, rendezVous);
        }
        public void EnregistrerDiagnostic(int reparation, int? mecanicien, string diagnostic)
        {
            dao.EnregistrerDiagnostic(utilisateur, reparation, mecanicien, diagnostic);
        }
        public List<ReparationLigne> Lignes(int reparation)
        {
            return dao.Lignes(utilisateur, reparation);
        }
        public List<JournalReparation> Historique(int reparation)
        {
            return dao.Historique(utilisateur, reparation);
        }
        public void AjouterLigne(int reparation, int? piece, string designation, decimal quantite, decimal prix)
        {
            dao.AjouterLigne(utilisateur, reparation, piece, designation, quantite, prix);
        }
        public void RetirerLigne(int reparation, int ligne)
        {
            dao.RetirerLigne(utilisateur, reparation, ligne);
        }
        public void ChangerStatut(int reparation, string statut)
        {
            dao.ChangerStatut(utilisateur, reparation, statut);
        }
        public void Archiver(int reparation, bool restaurer)
        {
            dao.Archiver(utilisateur, reparation, restaurer);
        }
    }
}
