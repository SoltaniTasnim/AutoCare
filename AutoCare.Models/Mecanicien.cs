using System;
namespace AutoCare.Models
{
    public class Mecanicien
    {
        public int IdMecanicien
        {
            get; set;
        }
        public string Nom
        {
            get; set;
        }
        public string Prenom
        {
            get; set;
        }
        public string Telephone
        {
            get; set;
        }
        public string Specialite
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
        public string NomComplet
        {
            get
            {
                return Prenom + " " + Nom;
            }
        }
        public string Etat
        {
            get
            {
                return Actif ? "Actif" : "Archivé";
            }
        }
        public Mecanicien()
        {
            Actif = true;
        }
    }
}
