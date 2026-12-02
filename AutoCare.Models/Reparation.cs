using System;
namespace AutoCare.Models
{
    public class Reparation
    {
        public int? IdRendezVous
        {
            get; set;
        }
        public int IdReparation
        {
            get; set;
        }
        public int IdVehicule
        {
            get; set;
        }
        // Le propriétaire est mémorisé à l'ouverture du dossier, même si le véhicule est vendu ensuite.
        public int IdClient
        {
            get; set;
        }
        public int? IdMecanicien
        {
            get; set;
        }
        public string Immatriculation
        {
            get; set;
        }
        public string Client
        {
            get; set;
        }
        public string Mecanicien
        {
            get; set;
        }
        public string Symptomes
        {
            get; set;
        }
        public string Diagnostic
        {
            get; set;
        }
        public string Statut
        {
            get; set;
        }
        public DateTime DateCreation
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
        public string Numero
        {
            get
            {
                return "REP-" + IdReparation.ToString("D5");
            }
        }
        public string Libelle
        {
            get
            {
                if (IdReparation == 0) return Immatriculation;
                return Numero + " · " + Immatriculation + " · " + Client;
            }
        }
        public string Etat
        {
            get
            {
                return Actif ? Statut : "Archivé (" + Statut + ")";
            }
        }
        public bool EstCloturee
        {
            get
            {
                return Statut == "Livré" || Statut == "Annulé";
            }
        }
    }
    public class ReparationLigne
    {
        public int IdLigne
        {
            get; set;
        }
        public int? IdPiece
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
        public string TypeLigne
        {
            get
            {
                return IdPiece.HasValue ? "Pièce" : "Main-d'œuvre";
            }
        }
        public decimal Montant
        {
            get
            {
                return decimal.Round(Quantite * PrixUnitaire, 3, MidpointRounding.AwayFromZero);
            }
        }
    }
    public class JournalReparation
    {
        public DateTime DateAction
        {
            get; set;
        }
        public string Action
        {
            get; set;
        }
        public string Commentaire
        {
            get; set;
        }
    }
}
