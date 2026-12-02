namespace AutoCare.Models
{
    public class SessionUtilisateur
    {
        public int IdUtilisateur
        {
            get; set;
        }
        public string Identifiant
        {
            get; set;
        }
        public string NomAffiche
        {
            get; set;
        }
        public string Role
        {
            get; set;
        }
        public int? IdClient
        {
            get; set;
        }
        public bool EstGarage
        {
            get
            {
                return Role == "Garage";
            }
        }
    }
    public class CompteClient
    {
        public int IdUtilisateur
        {
            get; set;
        }
        public int IdClient
        {
            get; set;
        }
        public string Client
        {
            get; set;
        }
        public string Identifiant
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
                return Actif ? "Actif" : "Désactivé";
            }
        }
    }
}
