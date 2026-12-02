using System;
namespace AutoCare.Models
{
    public class Piece
    {
        public int IdPiece
        {
            get; set;
        }
        public string Reference
        {
            get; set;
        }
        public string Designation
        {
            get; set;
        }
        public decimal PrixVente
        {
            get; set;
        }
        public int Stock
        {
            get; set;
        }
        public int SeuilAlerte
        {
            get; set;
        }
        public bool Actif
        {
            get; set;
        }
        public DateTime? DateArchivage
        {
            get; set;
        }
        public string Libelle
        {
            get
            {
                return IdPiece == 0 ? "Main-d’œuvre (prestation)" : Reference + " · " + Designation + " (disponible : " + Stock + ")";
            }
        }
        public string Etat
        {
            get
            {
                return !Actif ? "Archivé" : Stock <= SeuilAlerte ? "Stock faible" : "Disponible";
            }
        }
        public Piece()
        {
            Actif = true;
        }
    }
    public class MouvementStock
    {
        public DateTime DateAction
        {
            get; set;
        }
        public int Variation
        {
            get; set;
        }
        public string Motif
        {
            get; set;
        }
        public int? IdReparation
        {
            get; set;
        }
    }
}
