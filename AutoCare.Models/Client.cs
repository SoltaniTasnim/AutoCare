using System;
namespace AutoCare.Models
{
    public class Client
    {
        public Client()
        {
            Actif = true;
        }
        public bool Actif
        {
            get; set;
        }
        public DateTime? DateArchivage
        {
            get; set;
        }
        public string Etat
        {
            get
            {
                return Actif ? "Actif" : "Archivé";
            }
        }
        public string NomComplet
        {
            get
            {
                return Prenom + " " + Nom + " (n° " + IdClient + ")";
            }
        }
        public int IdClient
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
        public string Email
        {
            get; set;
        }
        public string Adresse
        {
            get; set;
        }
        public DateTime DateCreation
        {
            get; set;
        }
    }
}
