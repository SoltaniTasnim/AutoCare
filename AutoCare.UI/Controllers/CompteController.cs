using System;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Securite;
namespace AutoCare.UI.Controllers
{
    public class CompteController
    {
        private readonly CompteDao dao = new CompteDao();
        private static readonly Lazy<string> hashFictif = new Lazy<string>(() => MotsDePasse.Hacher(Guid.NewGuid().ToString()));
        private static string Login(string s)
        {
            s = (s ?? "").Trim().ToLowerInvariant();
            if (!Regex.IsMatch(s, @"^[a-z0-9][a-z0-9._@-]{2,99}$"))
                throw new ArgumentException("L'identifiant doit contenir 3 à 100 caractères : lettres, chiffres, point, tiret ou @.");
            return s;
        }
        public bool PremierGarageRequis()
        {
            return dao.PremierGarageRequis();
        }
        public void CreerPremierGarage(string login, string nom, string mot, string confirmation)
        {
            login = Login(login);
            nom = (nom ?? "").Trim();
            if (nom.Length == 0 || nom.Length > 150)
                throw new ArgumentException("Indiquez le nom du responsable (150 caractères maximum).");
            if (mot != confirmation)
                throw new ArgumentException("Les mots de passe ne correspondent pas.");
            dao.CreerPremierGarage(login, nom, MotsDePasse.Hacher(mot));
        }
        public SessionUtilisateur Connecter(string login, string mot)
        {
            login = (login ?? "").Trim().ToLowerInvariant();
            if (login.Length > 100)
                throw new ArgumentException("Connexion refusée.");
            var d = dao.ChercherConnexion(login);
            bool ok = MotsDePasse.Verifier(mot, d == null ? hashFictif.Value : d.Hash);
            if (d == null || !d.Actif || d.BloqueJusquaUtc > DateTime.UtcNow || !ok)
            {
                if (d != null && d.Actif && !(d.BloqueJusquaUtc > DateTime.UtcNow))
                    dao.EchecConnexion(d.IdUtilisateur);
                throw new ArgumentException("Connexion refusée. Vérifiez vos identifiants ou réessayez plus tard.");
            }
            dao.ConnexionReussie(d.IdUtilisateur);
            return dao.ChargerSession(d.IdUtilisateur);
        }
        public string EmettreCode(int auteur, int client)
        {
            var code = MotsDePasse.NouveauCode();
            dao.EmettreActivation(auteur, client, MotsDePasse.HashCode(code));
            return code;
        }
        public SessionUtilisateur Activer(string code, string login, string mot, string confirmation)
        {
            login = Login(login);
            if ((code ?? "").Length > 150)
            {
                throw new ArgumentException("Copiez uniquement le code d’activation envoyé par le garage.");
            }
            code = MotsDePasse.NormaliserCode(code);
            if (!Regex.IsMatch(code, @"^[A-F0-9]{24}$"))
                throw new ArgumentException("Le code comporte 24 lettres et chiffres et est fourni par le garage.");
            if (mot != confirmation)
                throw new ArgumentException("Les mots de passe ne correspondent pas.");
            return dao.Activer(MotsDePasse.HashCode(code), login, MotsDePasse.Hacher(mot));
        }
    }
}
