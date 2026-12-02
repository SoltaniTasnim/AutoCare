using System;
namespace AutoCare.Models
{
    public class Paiement
    {
        public int IdPaiement
        {
            get; set;
        }
        public int IdDevis
        {
            get; set;
        }
        public DateTime DatePaiement
        {
            get; set;
        }
        public decimal Montant
        {
            get; set;
        }
        public string Mode
        {
            get; set;
        }
        public string Reference
        {
            get; set;
        }
        public bool Actif
        {
            get; set;
        }
        public string MotifAnnulation
        {
            get; set;
        }
        public string Etat
        {
            get
            {
                return Actif ? "Enregistré" : "Annulé";
            }
        }
    }
}
