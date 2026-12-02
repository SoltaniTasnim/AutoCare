using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;

namespace AutoCare.UI.Views
{
    public partial class PhotosReceptionView : UserControl, IPageAutoCare
    {
        private readonly SessionUtilisateur session;
        private readonly EntretienController controller;
        private readonly int? dossierInitial;
        public PhotosReceptionView() : this(null)
        {
        }

        public PhotosReceptionView(SessionUtilisateur utilisateur, int? dossier = null)
        {
            session = utilisateur;
            dossierInitial = dossier;
            InitializeComponent();
            btnActualiser.Click += (s, e) => Actualiser();
            chkArchives.CheckedChanged += (s, e) => ChargerPhotos();
            cboDossier.SelectedIndexChanged += (s, e) => ChargerPhotos();
            btnAjouter.Click += (s, e) => Ajouter();
            btnArchiver.Click += (s, e) => Archiver();
            btnSupprimer.Click += (s, e) => Supprimer();
            grille.SelectionChanged += (s, e) => Afficher();
            grille.CellFormatting += (s, e) =>
            {
                if (e.Value is bool)
                {
                    e.Value = (bool)e.Value ? "Oui" : "Non";
                    e.FormattingApplied = true;
                }
            };
            if (session != null)
                controller = new EntretienController(session.IdUtilisateur);
            btnAjouter.Visible = session == null || session.EstGarage;
            btnArchiver.Visible = btnAjouter.Visible;
            btnSupprimer.Visible = btnAjouter.Visible;
            chkArchives.Visible = btnAjouter.Visible;
            txtLegende.Visible = btnAjouter.Visible;
            txtMotif.Visible = btnAjouter.Visible;
            ActionsPage.ConfigurerBoutons(this);
            btnSupprimer.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 235, 235);
            ConfigurerActions();
        }

        public void Actualiser()
        {
            if (controller == null)
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                int? precedent = cboDossier.SelectedValue as int? ;
                cboDossier.DataSource = new ReparationDao().Lister(session.IdUtilisateur, true);
                if (precedent.HasValue || dossierInitial.HasValue)
                    cboDossier.SelectedValue = precedent ?? dossierInitial.Value;
                ChargerPhotos();
            }, "Photos du dossier chargées.");
        }

        private void ChargerPhotos()
        {
            if (controller == null || grille == null || !(cboDossier.SelectedValue is int))
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                grille.DataSource = controller.Photos((int)cboDossier.SelectedValue, chkArchives.Checked);
                Afficher();
            }, "Photos actualisées.");
        }

        private void Afficher()
        {
            if (apercu == null)
                return;
            if (apercu.Image != null)
            {
                apercu.Image.Dispose();
                apercu.Image = null;
            }

            var photo = grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as PhotoReception;
            ConfigurerActions();
            if (photo == null || controller == null)
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                using (var flux = new MemoryStream(controller.Image(photo.IdPhoto)))
                using (var source = Image.FromStream(flux))
                    apercu.Image = new Bitmap(source);
            }, photo.Legende);
        }

        private void Ajouter()
        {
            if (!(cboDossier.SelectedValue is int))
                return;
            using (var dialogue = new OpenFileDialog
            {
                Filter = "Photos JPEG / PNG|*.jpg;*.jpeg;*.png",
                Multiselect = false,
                Title = "Photo de réception"
            }

            )
            {
                if (dialogue.ShowDialog(this) != DialogResult.OK)
                    return;
                ActionsPage.Executer(this, lblEtat, () =>
                {
                    controller.AjouterPhoto((int)cboDossier.SelectedValue, txtLegende.Text, PhotosReception.Preparer(dialogue.FileName));
                    ChargerPhotos();
                }, "Photo ajoutée au dossier.");
            }
        }

        private void ConfigurerActions()
        {
            var dossier = cboDossier.SelectedItem as Reparation;
            var photo = grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as PhotoReception;
            bool garage = session != null && session.EstGarage;
            bool avantTravaux = dossier != null && dossier.Actif && (dossier.Statut == "Reçu" || dossier.Statut == "Diagnostic");
            btnAjouter.Enabled = garage && avantTravaux;
            btnSupprimer.Enabled = garage && avantTravaux && photo != null;
            btnArchiver.Enabled = garage && photo != null && photo.Actif;
            lblAide.Text = avantTravaux ? "JPEG ou PNG, 12 Mo maximum. Avant les travaux : ajout ou suppression définitive avec confirmation. Le fichier source sur votre PC reste intact." : "Après le début des travaux ou sur un dossier archivé : consultation et archivage des photos. Ajout et suppression définitive indisponibles.";
        }

        private void Supprimer()
        {
            var photo = grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as PhotoReception;
            if (photo == null || controller == null || !btnSupprimer.Enabled)
            {
                return;
            }

            if (!ActionsPage.Confirmer(this, "Supprimer définitivement la photo « " + photo.Legende + " » ?\n\nElle sera retirée de la base et ne sera plus récupérable depuis les archives. Cette action est irréversible."))
            {
                return;
            }

            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.SupprimerPhoto(photo.IdPhoto, txtMotif.Text);
                ChargerPhotos();
            }, "Photo supprimée définitivement. L’action reste inscrite dans le journal du dossier.");
        }

        private void Archiver()
        {
            var photo = grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as PhotoReception;
            if (photo == null || !ActionsPage.Confirmer(this, "Archiver cette photo ? L’original sera conservé avec son motif."))
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.ArchiverPhoto(photo.IdPhoto, txtMotif.Text);
                ChargerPhotos();
            }, "Photo archivée, original conservé.");
        }
    }
}
