using System.Collections.Generic;
using AutoCare.DAL;
using AutoCare.Models;
namespace AutoCare.UI.Controllers
{
    public class PieceController
    {
        private readonly int utilisateur;
        private readonly PieceDao dao = new PieceDao();
        public PieceController(int idUtilisateur)
        {
            utilisateur = idUtilisateur;
        }

        public List<Piece> Lister(string recherche = "", bool archives = false)
        {
            return dao.Lister(utilisateur, recherche, archives);
        }
        public int Enregistrer(Piece piece)
        {
            return dao.Enregistrer(utilisateur, piece);
        }
        public void AjusterStock(int piece, int variation, string motif)
        {
            dao.AjusterStock(utilisateur, piece, variation, motif);
        }
        public List<MouvementStock> Historique(int piece)
        {
            return dao.Historique(utilisateur, piece);
        }
        public void Archiver(int piece, bool restaurer)
        {
            dao.Archiver(utilisateur, piece, restaurer);
        }
    }
}
