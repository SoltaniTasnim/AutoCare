using System;
using System.Collections.Generic;
using AutoCare.DAL;
using AutoCare.Models;

namespace AutoCare.UI.Controllers
{
    public class EntretienController
    {
        private readonly int utilisateur;
        public EntretienController(int idUtilisateur)
        {
            utilisateur = idUtilisateur;
        }

        public List<EntreeCarnet> Carnet()
        {
            return new EntretienDao().Carnet(utilisateur);
        }

        public void Kilometrage(int dossier, int km)
        {
            new EntretienDao().KilometrageReception(utilisateur, dossier, km);
        }

        public List<PhotoReception> Photos(int dossier, bool archives)
        {
            return new EntretienDao().Photos(utilisateur, dossier, archives);
        }

        public byte[] Image(int photo)
        {
            return new EntretienDao().LirePhoto(utilisateur, photo);
        }

        public int AjouterPhoto(int dossier, string legende, byte[] image)
        {
            return new EntretienDao().AjouterPhoto(utilisateur, dossier, legende, image);
        }

        public void SupprimerPhoto(int photo, string motif = "")
        {
            new EntretienDao().SupprimerPhoto(utilisateur, photo, motif);
        }

        public void SupprimerRappel(int rappel)
        {
            new RappelDao().Supprimer(utilisateur, rappel);
        }

        public void ArchiverPhoto(int photo, string motif)
        {
            new EntretienDao().ArchiverPhoto(utilisateur, photo, motif);
        }

        public List<RappelEntretien> Rappels(bool historique)
        {
            return new RappelDao().Lister(utilisateur, historique);
        }

        public int CreerRappel(int vehicule, string libelle, DateTime? date, int? km, int joursAvant = 7, int kmAvant = 500)
        {
            return new RappelDao().Creer(utilisateur, vehicule, libelle, date, km, joursAvant, kmAvant);
        }

        public void CloturerRappel(int rappel, bool termine)
        {
            new RappelDao().Cloturer(utilisateur, rappel, termine);
        }

    }
}
