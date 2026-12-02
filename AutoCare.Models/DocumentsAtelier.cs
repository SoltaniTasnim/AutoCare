using System;
namespace AutoCare.Models
{
    public class DocumentAtelier
    {
        public decimal MontantRegle
        {
            get; set;
        }
        public decimal ResteAPayer
        {
            get
            {
                return Math.Max(0, TotalTTC - MontantRegle);
            }
        }
        public string EtatPaiement
        {
            get
            {
                return ResteAPayer == 0 ? "Payé" : MontantRegle > 0 ? "Partiel" : "À régler";
            }
        }
        public int IdDocument
        {
            get; set;
        }
        public int IdDevis
        {
            get; set;
        }
        public int IdReparation
        {
            get; set;
        }
        public string Numero
        {
            get; set;
        }
        public string Client
        {
            get; set;
        }
        public string Immatriculation
        {
            get; set;
        }
        public DateTime DateCreation
        {
            get; set;
        }
        public decimal TotalHT
        {
            get; set;
        }
        public decimal TauxTVA
        {
            get; set;
        }
        public decimal MontantTVA
        {
            get; set;
        }
        public decimal TotalTTC
        {
            get; set;
        }
        public string Statut
        {
            get; set;
        }
        public DateTime? DateReglement
        {
            get; set;
        }
    }
    public class DocumentLigne
    {
        public string TypeLigne
        {
            get; set;
        }
        public string Designation
        {
            get; set;
        }
        public decimal Quantite
        {
            get; set;
        }
        public decimal PrixUnitaire
        {
            get; set;
        }
        public decimal Montant
        {
            get
            {
                return decimal.Round(Quantite * PrixUnitaire, 3, MidpointRounding.AwayFromZero);
            }
        }
    }
}
