using System.Collections.Generic;
using AutoCare.DAL;
using AutoCare.Models;
namespace AutoCare.UI.Controllers
{
    public class MecanicienController
    {
        private readonly int utilisateur;
        private readonly MecanicienDao dao = new MecanicienDao();
        public MecanicienController(int idUtilisateur)
        {
            utilisateur = idUtilisateur;
        }

        public List<Mecanicien> Lister(string recherche = "", bool archives = false)
        {
            return dao.Lister(utilisateur, recherche, archives);
        }
        public int Enregistrer(Mecanicien mecanicien)
        {
            return dao.Enregistrer(utilisateur, mecanicien);
        }
        public void Archiver(int mecanicien, bool restaurer)
        {
            dao.Archiver(utilisateur, mecanicien, restaurer);
        }
    }
}
