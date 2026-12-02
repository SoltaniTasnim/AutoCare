using System;
namespace AutoCare.Models
{
    public class RendezVous
    {
        public int? IdMecanicien
        {
            get; set;
        }
        public string Mecanicien
        {
            get; set;
        }
        public int? IdReparation
        {
            get; set;
        }
        public string Dossier
        {
            get
            {
                return IdReparation.HasValue ? "REP-" + IdReparation.Value.ToString("D5") : "";
            }
        }
        public int IdRendezVous
        {
            get; set;
        }
        public int IdVehicule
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
        public string Statut
        {
            get; set;
        }
        public string NoteGarage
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
    }
    public class JournalRendezVous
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
    public class CreneauPlanning
    {
        public DateTime Debut
        {
            get; set;
        }
        public string Libelle
        {
            get
            {
                return Debut.ToString("HH:mm") + " - " + Debut.AddHours(1).ToString("HH:mm");
            }
        }
    }
    public static class ReglesPlanning
    {
        public static System.Collections.Generic.List<CreneauPlanning> Creneaux(DateTime jour)
        {
            var result = new System.Collections.Generic.List<CreneauPlanning>();
            if (jour.Date < DateTime.Today || jour.Date > DateTime.Today.AddDays(90) || jour.DayOfWeek == DayOfWeek.Sunday)
                return result;
            foreach (var heure in new[] { 8.5, 9.5, 10.5, 11.5, 14.0, 15.0, 16.0 })
            {
                var debut = jour.Date.AddHours(heure);
                if (debut > DateTime.Now)
                    result.Add(new CreneauPlanning { Debut = debut });
            }
            return result;
        }
        public static void Valider(DateTime debut)
        {
            if (!Creneaux(debut.Date).Exists(c => c.Debut == debut))
                throw new ArgumentException("Choisissez un créneau futur disponible, du lundi au samedi, dans les 90 prochains jours.");
        }
    }
}
