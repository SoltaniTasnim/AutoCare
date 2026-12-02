using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;

namespace AutoCare.UI.Views
{
    public partial class RendezVousView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        private readonly RendezVousController controller;
        private bool chargement = true;
        private int selection;
        private RendezVous rendezVousSelectionne;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public RendezVousView() : this(null)
        {
        }

        public RendezVousView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            if (session != null)
            {
                controller = new RendezVousController(session.IdUtilisateur);
                btnConfirmer.Visible = session.EstGarage;
                btnRefuser.Visible = session.EstGarage;
                btnReceptionner.Visible = session.EstGarage;
                btnAffecter.Visible = session.EstGarage;
                if (!session.EstGarage)
                {
                    lblTitre.Text = "Mes rendez-vous";
                }
            }

            DateTime jour = DateTime.Today.AddDays(1);
            while (jour.DayOfWeek == DayOfWeek.Sunday)
            {
                jour = jour.AddDays(1);
            }

            dateJour.Value = jour;
            chargement = false;
        }

        private int? MecanicienChoisi()
        {
            int id = cboMecanicien.SelectedValue is int ? (int)cboMecanicien.SelectedValue : 0;
            return id == 0 ? (int? )null : id;
        }

        public void Actualiser()
        {
            if (session == null)
                return;
            int ancien = selection;
            chargement = true;
            try
            {
                cboVehicule.DataSource = new CompteDao().VehiculesAutorises(session.IdUtilisateur);
                var mecaniciens = new PlanningDao().Mecaniciens(session.IdUtilisateur);
                mecaniciens.Insert(0, new ChoixMecanicien { IdMecanicien = 0, NomComplet = "Sans préférence (affectation à la confirmation)" });
                cboMecanicien.DataSource = mecaniciens;
                ChargerListe();
            }
            finally
            {
                chargement = false;
            }

            if (ancien > 0)
            {
                foreach (DataGridViewRow ligne in grilleRdv.Rows)
                {
                    if (((RendezVous)ligne.DataBoundItem).IdRendezVous != ancien)
                        continue;
                    grilleRdv.CurrentCell = ligne.Cells[0];
                    ligne.Selected = true;
                    if (selection != ancien)
                        grilleRdv_SelectionChanged(this, EventArgs.Empty);
                    break;
                }
            }
        }

        private void ChargerCreneaux()
        {
            if (controller == null || rendezVousSelectionne != null)
                return;
            cboCreneau.DataSource = controller.Disponibles(dateJour.Value.Date, MecanicienChoisi());
            btnDemander.Enabled = cboVehicule.Items.Count > 0 && cboMecanicien.Items.Count > 1 && cboCreneau.Items.Count > 0;
            lblEtat.Text = cboCreneau.Items.Count == 0 ? "Aucun créneau disponible pour ce choix. Changez de date ou de mécanicien." : "Les demandes doivent être confirmées par le garage.";
        }

        private void ChargerListe()
        {
            bool precedent = chargement;
            chargement = true;
            try
            {
                selection = 0;
                rendezVousSelectionne = null;
                grilleRdv.DataSource = new BindingList<RendezVous>(controller.Lister(cboStatut.SelectedIndex <= 0 ? "" : cboStatut.Text));
                grilleRdv.ClearSelection();
                grilleRdv.CurrentCell = null;
                grilleJournal.DataSource = null;
                lblCompteur.Text = grilleRdv.Rows.Count + " rendez-vous affichés";
                lblSelection.Text = "Nouvelle demande";
                cboVehicule.Enabled = true;
                dateJour.Enabled = true;
                cboCreneau.Enabled = true;
                cboMecanicien.Enabled = true;
                txtMotif.ReadOnly = false;
                txtMotif.Clear();
                txtNote.Clear();
                cboCreneauLabel.Text = "Créneau disponible";
                dateJourLabel.Text = "Date souhaitée";
                if (cboVehicule.Items.Count > 0)
                    cboVehicule.SelectedIndex = 0;
                cboMecanicien.SelectedValue = 0;
                btnConfirmer.Enabled = false;
                btnRefuser.Enabled = false;
                btnAnnuler.Enabled = false;
                btnReceptionner.Enabled = false;
                btnAffecter.Enabled = false;
                btnReceptionner.Text = "Réceptionner le véhicule";
                ChargerCreneaux();
            }
            finally
            {
                chargement = precedent;
            }
        }

        private void Faire(Action action)
        {
            ActionsPage.Executer(this, lblEtat, action, "Opération terminée.");
        }

        private void grilleRdv_SelectionChanged(object sender, EventArgs e)
        {
            if (Disposing || IsDisposed || Parent == null || chargement || grilleRdv.SelectedRows.Count == 0 || controller == null)
            {
                return;
            }

            rendezVousSelectionne = grilleRdv.SelectedRows[0].DataBoundItem as RendezVous;
            if (rendezVousSelectionne == null)
            {
                return;
            }

            var rendezVous = rendezVousSelectionne;
            selection = rendezVous.IdRendezVous;
            lblSelection.Text = "Rendez-vous n° " + selection + " · " + rendezVous.Statut;
            btnConfirmer.Enabled = session.EstGarage && rendezVous.Statut == "Demandé" && rendezVous.DateDebut > DateTime.Now;
            btnRefuser.Enabled = btnConfirmer.Enabled;
            btnAnnuler.Enabled = (rendezVous.Statut == "Demandé" || rendezVous.Statut == "Confirmé") && rendezVous.DateDebut > DateTime.Now;
            btnReceptionner.Enabled = session.EstGarage && (rendezVous.Statut == "Confirmé" || rendezVous.IdReparation.HasValue);
            btnAffecter.Enabled = session.EstGarage && rendezVous.Statut == "Confirmé" && rendezVous.DateDebut > DateTime.Now;
            btnReceptionner.Text = rendezVous.IdReparation.HasValue ? "Ouvrir la réparation" : "Réceptionner le véhicule";
            txtNote.Text = rendezVous.NoteGarage;
            bool precedent = chargement;
            chargement = true;
            try
            {
                var vehicules = new List<Vehicule>((List<Vehicule>)cboVehicule.DataSource);
                if (!vehicules.Any(v => v.IdVehicule == rendezVous.IdVehicule))
                    vehicules.Add(new Vehicule { IdVehicule = rendezVous.IdVehicule, Immatriculation = rendezVous.Immatriculation });
                cboVehicule.DataSource = vehicules;
                cboVehicule.SelectedValue = rendezVous.IdVehicule;
                var mecaniciens = new List<ChoixMecanicien>((List<ChoixMecanicien>)cboMecanicien.DataSource);
                if (rendezVous.IdMecanicien.HasValue && !mecaniciens.Any(m => m.IdMecanicien == rendezVous.IdMecanicien.Value))
                    mecaniciens.Add(new ChoixMecanicien { IdMecanicien = rendezVous.IdMecanicien.Value, NomComplet = rendezVous.Mecanicien });
                cboMecanicien.DataSource = mecaniciens;
                cboMecanicien.SelectedValue = rendezVous.IdMecanicien ?? 0;
                dateJour.Value = rendezVous.DateDebut.Date;
                cboCreneau.DataSource = new List<CreneauPlanning>
                {
                    new CreneauPlanning
                    {
                        Debut = rendezVous.DateDebut
                    }
                };
                txtMotif.Text = rendezVous.Motif;
                cboVehicule.Enabled = false;
                dateJour.Enabled = false;
                cboCreneau.Enabled = false;
                txtMotif.ReadOnly = true;
                cboMecanicien.Enabled = session.EstGarage && (btnConfirmer.Enabled || btnAffecter.Enabled);
                btnDemander.Enabled = false;
                cboCreneauLabel.Text = "Horaire du rendez-vous";
                dateJourLabel.Text = "Date du rendez-vous";
            }
            finally
            {
                chargement = precedent;
            }

            Faire(() =>
            {
                grilleJournal.DataSource = new BindingList<JournalRendezVous>(controller.Historique(selection));
            });
            lblEtat.Text = rendezVous.Immatriculation + " · " + rendezVous.Mecanicien + " · " + rendezVous.Motif;
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            selection = 0;
            rendezVousSelectionne = null;
            chargement = true;
            try
            {
                DateTime jour = DateTime.Today.AddDays(1);
                while (jour.DayOfWeek == DayOfWeek.Sunday)
                    jour = jour.AddDays(1);
                dateJour.Value = jour;
            }
            finally
            {
                chargement = false;
            }

            Faire(Actualiser);
        }

        private void btnDemander_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                if (selection > 0)
                    throw new InvalidOperationException("Cliquez sur Nouvelle demande pour créer un autre rendez-vous.");
                if (!(cboVehicule.SelectedValue is int) || !(cboCreneau.SelectedItem is CreneauPlanning))
                {
                    throw new ArgumentException("Choisissez le véhicule et un créneau disponible.");
                }

                controller.Demander((int)cboVehicule.SelectedValue, ((CreneauPlanning)cboCreneau.SelectedItem).Debut, txtMotif.Text, MecanicienChoisi());
                txtMotif.Clear();
                Actualiser();
                lblEtat.Text = "Demande enregistrée.";
            });
        }

        private void Decision(string statut)
        {
            Faire(() =>
            {
                if (selection <= 0)
                {
                    throw new ArgumentException("Sélectionnez un rendez-vous.");
                }

                controller.ChangerStatut(selection, statut, txtNote.Text, MecanicienChoisi());
                txtNote.Clear();
                Actualiser();
            });
        }

        private void btnReceptionner_Click(object sender, EventArgs e)
        {
            if (rendezVousSelectionne == null)
            {
                return;
            }

            int? reparation = rendezVousSelectionne.IdReparation;
            if (!reparation.HasValue)
            {
                if (!ActionsPage.Confirmer(this, "Confirmer l’arrivée du véhicule et ouvrir son dossier de réparation à partir de ce rendez-vous ?"))
                {
                    return;
                }

                Faire(() =>
                {
                    reparation = new ReparationController(session.IdUtilisateur).ReceptionnerRendezVous(selection);
                });
            }

            var navigation = NavigationDemandee;
            if (reparation.HasValue && navigation != null)
            {
                navigation(this, new NavigationPageEventArgs("reparations", null, reparation));
            }
        }

        private void btnAffecter_Click(object sender, EventArgs e)
        {
            if (selection <= 0 || !ActionsPage.Confirmer(this, "Réaffecter ce rendez-vous au mécanicien sélectionné ? Le créneau doit être libre dans son planning."))
            {
                return;
            }

            Faire(() =>
            {
                controller.Reaffecter(selection, MecanicienChoisi());
                Actualiser();
            });
        }

        private void btnConfirmer_Click(object sender, EventArgs e)
        {
            Decision("Confirmé");
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            Decision("Refusé");
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            if (selection > 0 && ActionsPage.Confirmer(this, "Annuler ce rendez-vous ?"))
            {
                Decision("Annulé");
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Faire(Actualiser);
        }

        private void cboStatut_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!chargement && controller != null)
            {
                Faire(Actualiser);
            }
        }

        private void dateJour_ValueChanged(object sender, EventArgs e)
        {
            if (!chargement && controller != null)
            {
                Faire(ChargerCreneaux);
            }
        }

        private void cboMecanicien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!chargement && controller != null)
            {
                Faire(ChargerCreneaux);
            }
        }
    }
}
