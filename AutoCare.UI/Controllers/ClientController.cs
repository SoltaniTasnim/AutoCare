using System;
using System.Collections.Generic;
using System.Net.Mail;
using AutoCare.Models;
using AutoCare.DAL;
namespace AutoCare.UI.Controllers
{
    public class ClientController
    {
        private readonly ClientDao dao = new ClientDao();
        public List<Client> Lister(string recherche = "", bool inclureArchives = false)
        {
            return dao.Lister(recherche, inclureArchives);
        }
        public int Ajouter(Client c)
        {
            Valider(c);
            return dao.Ajouter(c);
        }
        public void Modifier(Client c)
        {
            if (c.IdClient <= 0)
                throw new ArgumentException("Sélectionnez un client à modifier.");
            Valider(c);
            dao.Modifier(c);
        }
        public void Archiver(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un client.");
            dao.Archiver(id);
        }
        public void Restaurer(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un client.");
            dao.Restaurer(id);
        }
        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un client à supprimer.");
            dao.Supprimer(id);
        }
        private static string Champ(string valeur, string nom, int longueur, bool requis)
        {
            valeur = (valeur ?? "").Trim();
            if (requis && valeur.Length == 0)
                throw new ArgumentException(nom + " est obligatoire.");
            if (valeur.Length > longueur)
                throw new ArgumentException(nom + " dépasse " + longueur + " caractères.");
            return valeur;
        }
        private static void Valider(Client c)
        {
            if (c == null)
                throw new ArgumentNullException("client");
            c.Nom = Champ(c.Nom, "Le nom", 100, true);
            c.Prenom = Champ(c.Prenom, "Le prénom", 100, true);
            c.Telephone = Champ(c.Telephone, "Le téléphone", 20, true);
            c.Email = Champ(c.Email, "L'email", 150, false);
            c.Adresse = Champ(c.Adresse, "L'adresse", 250, false);
            if (c.Email.Length > 0)
            {
                try
                {
                    if (new MailAddress(c.Email).Address != c.Email)
                        throw new FormatException();
                }
                catch (FormatException) { throw new ArgumentException("Saisissez une adresse email valide."); }
            }
        }
    }
}
