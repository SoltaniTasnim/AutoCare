using System;
using System.Linq;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;

namespace AutoCare.UI.Views
{
    public partial class RappelsView : UserControl, IPageAutoCare
    {
        private bool envoiEnCours;
        private readonly SessionUtilisateur session;
        private readonly EntretienController controller;
        public RappelsView() : this(null)
        {
        }

        public RappelsView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            dateEcheance.Value = DateTime.Today.AddMonths(6);
            btnActualiser.Click += (s, e) => Actualiser();
            btnEnvoyer.Click += Envoyer;
            btnTerminer.Click += (s, e) => Cloturer(true);
            btnArchiver.Click += (s, e) => Cloturer(false);
            btnSupprimer.Click += (s, e) => Supprimer();
            grille.SelectionChanged += (s, e) => ConfigurerActions();
            chkHistorique.CheckedChanged += (s, e) => Actualiser();
            btnCreer.Click += (s, e) => Creer();
            if (session != null)
                controller = new EntretienController(session.IdUtilisateur);
            bool garage = session == null || session.EstGarage;
            edition.Visible = garage;
            btnEnvoyer.Visible = garage;
            btnTerminer.Visible = garage;
            btnArchiver.Visible = garage;
            btnSupprimer.Visible = garage;
            if (!garage)
                contenu.ColumnStyles[0].Width = 0;
            ActionsPage.ConfigurerBoutons(this);
            ConfigurerActions();
        }

        public void Actualiser()
        {
            if (controller == null)
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                if (session.EstGarage)
                    cboVehicule.DataSource = new CompteDao().VehiculesAutorises(session.IdUtilisateur);
                var rappels = controller.Rappels(chkHistorique.Checked);
                grille.DataSource = rappels.OrderByDescending(r => r.EstDu).ThenBy(r => r.DateEcheance).ToList();
                ConfigurerActions();
            }, "Rappels actualisés. Un email accepté par Gmail n’est pas une garantie de réception.");
        }

        private void Creer()
        {
            if (!(cboVehicule.SelectedValue is int))
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.CreerRappel((int)cboVehicule.SelectedValue, txtLibelle.Text, dateEcheance.Checked ? (DateTime? )dateEcheance.Value.Date : null, chkKm.Checked ? (int? )numKm.Value : null, (int)numJoursAvant.Value, (int)numKmAvant.Value);
                Actualiser();
            }, "Rappel créé.");
        }

        private RappelEntretien Selection
        {
            get
            {
                return grille.CurrentRow == null ? null : grille.CurrentRow.DataBoundItem as RappelEntretien;
            }
        }

        private async void Envoyer(object sender, EventArgs e)
        {
            var ligne = Selection;
            if (ligne == null || !ActionsPage.Confirmer(this, "Envoyer ce rappel au client par Gmail ? En cas d’échec antérieur, vérifiez qu’il n’a pas déjà été reçu."))
                return;
            envoiEnCours = true;
            ConfigurerActions();
            try
            {
                string resultat = await new ServiceNotifications().EnvoyerRappelAsync(session.IdUtilisateur, ligne.IdRappel);
                if (!IsDisposed)
                {
                    Actualiser();
                    lblEtat.Text = resultat;
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                    lblEtat.Text = "Envoi non terminé. Actualisez et vérifiez Gmail avant de réessayer.";
            }
            finally
            {
                if (!IsDisposed)
                {
                    envoiEnCours = false;
                    ConfigurerActions();
                }
            }
        }

        private void ConfigurerActions()
        {
            var ligne = Selection;
            bool disponible = session != null && session.EstGarage && ligne != null && !envoiEnCours && !ligne.EnvoiEnCours;
            btnSupprimer.Enabled = disponible;
            btnArchiver.Enabled = disponible && ligne.Statut == "Actif";
            btnTerminer.Enabled = btnArchiver.Enabled;
            btnEnvoyer.Enabled = disponible && ligne.Statut == "Actif" && ligne.EstDu && ligne.EtatEnvoi != "Envoyé";
        }

        private void Supprimer()
        {
            var ligne = Selection;
            if (ligne == null || controller == null || !btnSupprimer.Enabled)
            {
                return;
            }

            if (!ActionsPage.Confirmer(this, "Supprimer définitivement le rappel « " + ligne.Libelle + " » pour " + ligne.Immatriculation + " ?\n\nIl disparaîtra aussi de l’historique et de l’espace client. Cette action est irréversible."))
            {
                return;
            }

            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.SupprimerRappel(ligne.IdRappel);
                Actualiser();
            }, "Rappel supprimé définitivement.");
        }

        private void Cloturer(bool termine)
        {
            var ligne = Selection;
            if (ligne == null || !ActionsPage.Confirmer(this, (termine ? "Terminer" : "Archiver") + " ce rappel ? Il sera conservé dans l’historique."))
                return;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                controller.CloturerRappel(ligne.IdRappel, termine);
                Actualiser();
            }, "Rappel conservé dans l’historique.");
        }
    }
}
