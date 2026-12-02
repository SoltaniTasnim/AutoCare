using System;
using AutoCare.DAL;
namespace AutoCare.UI.Controllers
{
    public class RendezVousController
    {
        private readonly RendezVousDao dao = new RendezVousDao(); private readonly int utilisateur;
        public RendezVousController(int id)
        {
            utilisateur = id;
        }
        public System.Collections.Generic.List<AutoCare.Models.RendezVous> Lister(string statut = "")
        {
            return dao.Lister(utilisateur, statut);
        }
        public System.Collections.Generic.List<AutoCare.Models.CreneauPlanning> Disponibles(DateTime jour, int? mecanicien = null)
        {
            return dao.Disponibles(utilisateur, jour, mecanicien);
        }
        public int Demander(int v, DateTime date, string motif, int? mecanicien = null)
        {
            return dao.Demander(utilisateur, v, date, motif, mecanicien);
        }
        public void ChangerStatut(int id, string statut, string note, int? mecanicien = null)
        {
            dao.ChangerStatut(utilisateur, id, statut, note, mecanicien);
        }
        public void Reaffecter(int rendezVous, int? mecanicien)
        {
            dao.Reaffecter(utilisateur, rendezVous, mecanicien);
        }
        public System.Collections.Generic.List<AutoCare.Models.JournalRendezVous> Historique(int id)
        {
            return dao.Historique(utilisateur, id);
        }
    }
}
