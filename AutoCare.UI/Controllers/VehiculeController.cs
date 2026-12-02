using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AutoCare.Models;
using AutoCare.DAL;
namespace AutoCare.UI.Controllers
{
    public class VehiculeController
    {
        private readonly VehiculeDao dao = new VehiculeDao();
        public List<Vehicule> Lister(string recherche = "", int? idClient = null, bool inclureArchives = false)
        {
            return dao.Lister(recherche, idClient, inclureArchives);
        }
        public int Ajouter(Vehicule v)
        {
            Valider(v);
            return dao.Ajouter(v);
        }
        public void Modifier(Vehicule v)
        {
            Valider(v);
            if (v.IdVehicule <= 0)
                throw new ArgumentException("Sélectionnez un véhicule à modifier.");
            dao.Modifier(v);
        }
        public void Archiver(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un véhicule.");
            dao.Archiver(id);
        }
        public void Restaurer(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un véhicule.");
            dao.Restaurer(id);
        }
        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Sélectionnez un véhicule à supprimer.");
            dao.Supprimer(id);
        }
        private static string Requis(string s, string nom, int max)
        {
            s = (s ?? "").Trim();
            if (s.Length == 0 || s.Length > max)
                throw new ArgumentException(nom + " est obligatoire (" + max + " caractères maximum).");
            return s;
        }
        private static void Valider(Vehicule v)
        {
            if (v == null)
                throw new ArgumentNullException("vehicule");
            v.Immatriculation = Regex.Replace((v.Immatriculation ?? "").ToUpperInvariant(), @"[\s-]+", "");
            if (!Regex.IsMatch(v.Immatriculation, @"^[A-Z0-9]{3,20}$"))
                throw new ArgumentException("L'immatriculation doit comporter de 3 à 20 lettres ou chiffres. Les espaces et tirets sont ignorés.");
            v.Marque = Requis(v.Marque, "La marque", 60);
            v.Modele = Requis(v.Modele, "Le modèle", 80);
            if (v.Annee < 1900 || v.Annee > DateTime.Today.Year + 1)
                throw new ArgumentException("L'année doit être comprise entre 1900 et " + (DateTime.Today.Year + 1) + ".");
            if (v.Kilometrage < 0)
                throw new ArgumentException("Le kilométrage ne peut pas être négatif.");
            if (v.IdClient <= 0)
                throw new ArgumentException("Choisissez le propriétaire du véhicule.");
            if (Array.IndexOf(new[] { "Essence", "Diesel", "Hybride", "Électrique", "GPL", "Autre" }, v.Motorisation) < 0)
                throw new ArgumentException("Choisissez une motorisation valide.");
        }
    }
}
