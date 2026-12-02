using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;

namespace AutoCare.UI.Views
{
    public partial class CarnetView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        private readonly EntretienController controller;
        private List<EntreeCarnet> lignes = new List<EntreeCarnet>();
        private List<Reparation> dossiers = new List<Reparation>();
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public CarnetView() : this(null)
        {
        }

        public CarnetView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            btnActualiser.Click += (s, e) => Actualiser();
            btnPhotos.Click += (s, e) => OuvrirPhotos();
            cboDossier.SelectedIndexChanged += (s, e) => Filtrer();
            btnKm.Click += (s, e) => EnregistrerKm();
            grille.SelectionChanged += (s, e) => AfficherDetails();
            if (session != null)
                controller = new EntretienController(session.IdUtilisateur);
            btnKm.Visible = session == null || session.EstGarage;
            numKm.Visible = btnKm.Visible;
            numKmLabel.Visible = btnKm.Visible;
            if (!btnKm.Visible)
            {
                edition.RowStyles[2].Height = 0;
                edition.RowStyles[3].Height = 0;
                edition.RowStyles[4].Height = 0;
            }

            StyleApplication.Appliquer(this);
        }

        public void Actualiser()
        {
            if (controller == null)
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                lignes = controller.Carnet();
                dossiers = new ReparationDao().Lister(session.IdUtilisateur, true);
                var tous = new List<Reparation>
                {
                    new Reparation
                    {
                        IdReparation = 0,
                        Immatriculation = "Tous les véhicules",
                        Client = "",
                        Statut = ""
                    }
                };
                tous.AddRange(dossiers);
                cboDossier.DataSource = tous;
                Filtrer();
            }, "Le carnet conserve les dossiers clôturés et archivés. Un compteur absent n’est pas estimé.");
        }

        private void Filtrer()
        {
            if (grille == null)
                return;
            var dossier = cboDossier.SelectedItem as Reparation;
            grille.DataSource = lignes.Where(l => dossier == null || dossier.IdReparation == 0 || dossiers.Any(r => r.IdReparation == l.IdReparation && r.IdVehicule == dossier.IdVehicule)).ToList();
        }

        private EntreeCarnet Selection
        {
            get
            {
                return grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as EntreeCarnet;
            }
        }

        private void AfficherDetails()
        {
            var ligne = Selection;
            var dossier = ligne == null ? null : dossiers.FirstOrDefault(r => r.IdReparation == ligne.IdReparation);
            btnKm.Enabled = ligne != null && !ligne.Kilometrage.HasValue && dossier != null && dossier.Actif && (dossier.Statut == "Reçu" || dossier.Statut == "Diagnostic");
            details.Text = ligne == null ? "Sélectionnez une intervention." : ligne.Numero + "\r\n\r\nDiagnostic : " + ligne.Diagnostic + "\r\n\r\nPrestations : " + ligne.Interventions + "\r\n\r\nPièces : " + ligne.Pieces;
            if (ligne != null && ligne.Kilometrage.HasValue)
                numKm.Value = Math.Min(numKm.Maximum, ligne.Kilometrage.Value);
        }

        private void EnregistrerKm()
        {
            var ligne = Selection;
            if (ligne == null)
            {
                lblEtat.Text = "Sélectionnez un dossier dans le carnet.";
                return;
            }

            if (!ActionsPage.Confirmer(this, "Enregistrer définitivement le compteur de réception de " + ligne.Numero + " à " + numKm.Value + " km ?"))
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.Kilometrage(ligne.IdReparation, (int)numKm.Value);
                Actualiser();
            }, "Kilométrage enregistré.");
        }

        private void OuvrirPhotos()
        {
            var ligne = Selection;
            if (ligne != null && NavigationDemandee != null)
                NavigationDemandee(this, new NavigationPageEventArgs("photos", null, ligne.IdReparation));
        }
    }
}
