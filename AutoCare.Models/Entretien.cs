using System;

namespace AutoCare.Models
{
    public class EntreeCarnet
    {
        public int IdReparation { get; set; }

        public string Numero
        {
            get
            {
                return "REP-" + IdReparation.ToString("D5");
            }
        }

        public string Immatriculation { get; set; }
        public DateTime Date { get; set; }
        public int? Kilometrage { get; set; }
        public string Diagnostic { get; set; }
        public string Statut { get; set; }
        public string Interventions { get; set; }
        public string Pieces { get; set; }
    }

    public class PhotoReception
    {
        public int IdPhoto { get; set; }
        public string Legende { get; set; }
        public DateTime DateAjout { get; set; }
        public bool Actif { get; set; }
        public string MotifArchivage { get; set; }
    }

    public class RappelEntretien
    {
        public int IdRappel { get; set; }
        public int IdVehicule { get; set; }
        public int IdClient { get; set; }
        public string Immatriculation { get; set; }
        public string Libelle { get; set; }
        public DateTime? DateEcheance { get; set; }
        public int? KilometrageEcheance { get; set; }
        public int JoursAvant { get; set; }
        public int KmAvant { get; set; }
        public int KilometrageActuel { get; set; }
        public string Statut { get; set; }
        public string EtatEnvoi { get; set; }
        public DateTime? DateTentativeUtc { get; set; }

        public bool EnvoiEnCours
        {
            get
            {
                return EtatEnvoi == "En cours" && (!DateTentativeUtc.HasValue || DateTentativeUtc.Value >= DateTime.UtcNow.AddMinutes(-5));
            }
        }

        public string ErreurEnvoi { get; set; }
        public string Email { get; set; }
        public Guid? JetonEnvoi { get; set; }

        public bool EstDu
        {
            get
            {
                return Statut == "Actif" && ((DateEcheance.HasValue && DateEcheance.Value.Date <= DateTime.Today.AddDays(JoursAvant)) || (KilometrageEcheance.HasValue && KilometrageActuel >= KilometrageEcheance.Value - KmAvant));
            }
        }

        public string Priorite
        {
            get
            {
                return EstDu ? "À prévoir maintenant" : Statut == "Actif" ? "À venir" : Statut;
            }
        }
    }

}
