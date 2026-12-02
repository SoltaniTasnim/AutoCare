using System;
namespace AutoCare.Models
{
    public class Vehicule
    {
        public Vehicule()
        {
            Actif = true;
            ProprietaireActif = true;
        }
        public bool Actif
        {
            get; set;
        }
        public bool ProprietaireActif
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
                return !ProprietaireActif ? "Client archivé" : Actif ? "Actif" : "Archivé";
            }
        }
        public string Libelle
        {
            get
            {
                return Immatriculation + " · " + Marque + " " + Modele;
            }
        }
        public int IdVehicule
        {
            get; set;
        }
        public string Immatriculation
        {
            get; set;
        }
        public string Marque
        {
            get; set;
        }
        public string Modele
        {
            get; set;
        }
        public int Annee
        {
            get; set;
        }
        public string Motorisation
        {
            get; set;
        }
        public int Kilometrage
        {
            get; set;
        }
        public int IdClient
        {
            get; set;
        }
        public string Proprietaire
        {
            get; set;
        }
        public DateTime DateCreation
        {
            get; set;
        }
    }
}
