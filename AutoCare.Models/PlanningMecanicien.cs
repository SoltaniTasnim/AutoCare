using System;
namespace AutoCare.Models
{
    public class ChoixMecanicien
    {
        public int IdMecanicien
        {
            get; set;
        }
        public string NomComplet
        {
            get; set;
        }
    }
    public class IndisponibiliteMecanicien
    {
        public int IdIndisponibilite
        {
            get; set;
        }
        public int IdMecanicien
        {
            get; set;
        }
        public string Mecanicien
        {
            get; set;
        }
        public DateTime DateDebut
        {
            get; set;
        }
        public DateTime DateFin
        {
            get; set;
        }
        public string Motif
        {
            get; set;
        }
        public bool Actif
        {
            get; set;
        }
        public string Etat
        {
            get
            {
                return Actif ? "Active" : "Retirée";
            }
        }
    }
}
