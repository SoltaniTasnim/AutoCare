using System;
namespace AutoCare.Models
{
    public class NotificationEmail
    {
        public bool EnvoiPertinent
        {
            get; set;
        }
        public bool ClientActif
        {
            get; set;
        }
        public int IdNotification
        {
            get; set;
        }
        public int IdReparation
        {
            get; set;
        }
        public int? IdDevis
        {
            get; set;
        }
        public string TypeNotification
        {
            get; set;
        }
        public string Destinataire
        {
            get; set;
        }
        public string Sujet
        {
            get; set;
        }
        public string Corps
        {
            get; set;
        }
        public string Etat
        {
            get; set;
        }
        public DateTime DateCreationUtc
        {
            get; set;
        }
        public int Tentatives
        {
            get; set;
        }
        public string DerniereErreur
        {
            get; set;
        }
        public Guid? JetonEnvoi
        {
            get; set;
        }
    }
}
