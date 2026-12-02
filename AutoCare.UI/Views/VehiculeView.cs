using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class VehiculeView : UserControl, IPageAutoCare
    {
        private readonly VehiculeController controller = new VehiculeController();
        private readonly int? clientInitial;
        private bool chargement;
        private bool initialisation = true;
        private bool clientsDisponibles;
        private int selectedId;
        private Vehicule selection;
        public VehiculeView() : this(null) { }
        public VehiculeView(int? idClient)
        {
            clientInitial = idClient;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            btnAjouter.EnabledChanged += (s, e) => StyleApplication.BoutonPrincipal(btnAjouter);
            StyleApplication.BoutonPrincipal(btnAjouter);
            numAnnee.Maximum = DateTime.Today.Year + 1;
            numAnnee.Value = DateTime.Today.Year;
        }
        public void Actualiser()
        {
            Executer(() => { ChargerClients(); Charger(); }, null);
            if (lblEtat.ForeColor != Color.Firebrick)
                lblEtat.Text = clientsDisponibles ? "Choisissez un propriétaire pour enregistrer un véhicule." : "Aucun client disponible. Ouvrez Clients et créez une fiche propriétaire.";
        }
        private int FiltreClient()
        {
            return cboFiltreClient.SelectedValue is int ? (int)cboFiltreClient.SelectedValue : 0;
        }
        private void ChargerClients()
        {
            int filtre = initialisation ? (clientInitial ?? 0) : FiltreClient();
            chargement = true;
            try
            {
                var clients = new ClientDao().Lister();
                clientsDisponibles = clients.Count > 0;
                cboClient.DataSource = clients;
                var choix = new List<ChoixClient> { new ChoixClient { Id = 0, Libelle = "Tous les propriétaires" } };
                choix.AddRange(clients.Select(c => new ChoixClient { Id = c.IdClient, Libelle = c.Prenom + " " + c.Nom }));
                cboFiltreClient.DataSource = choix;
                cboFiltreClient.SelectedValue = choix.Any(c => c.Id == filtre) ? filtre : 0;
                initialisation = false;
            }
            finally { chargement = false; }
        }
        private void Charger()
        {
            chargement = true;
            try
            {
                int filtre = FiltreClient();
                var vehicules = controller.Lister(txtRecherche.Text, filtre > 0 ? (int?)filtre : null, chkArchives.Checked);
                grilleVehicules.DataSource = new BindingList<Vehicule>(vehicules);
                lblCompteur.Text = vehicules.Count + (vehicules.Count > 1 ? " véhicules affichés" : " véhicule affiché");
                Nouveau();
            }
            finally { chargement = false; }
        }
        private void Nouveau()
        {
            selectedId = 0;
            selection = null;
            grilleVehicules.ClearSelection();
            Edition(true);
            btnSupprimer.Text = "Archiver";
            txtImmatriculation.Clear();
            txtMarque.Clear();
            txtModele.Clear();
            numAnnee.Value = DateTime.Today.Year;
            numKilometrage.Value = 0;
            cboMotorisation.SelectedIndex = 0;
            int filtre = FiltreClient();
            if (filtre > 0)
                cboClient.SelectedValue = filtre;
            else
                cboClient.SelectedIndex = -1;
            lblSelection.Text = "Nouveau véhicule";
            btnAjouter.Enabled = clientsDisponibles;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
        }
        private Vehicule Lire()
        {
            return new Vehicule
            {
                IdVehicule = selectedId,
                Immatriculation = txtImmatriculation.Text,
                Marque = txtMarque.Text,
                Modele = txtModele.Text,
                Annee = (int)numAnnee.Value,
                Kilometrage = (int)numKilometrage.Value,
                Motorisation = cboMotorisation.Text,
                IdClient = cboClient.SelectedValue is int ? (int)cboClient.SelectedValue : 0
            };
        }
        private void grilleVehicules_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleVehicules.SelectedRows.Count == 0)
                return;
            var v = grilleVehicules.SelectedRows[0].DataBoundItem as Vehicule;
            if (v == null)
                return;
            selection = v;
            selectedId = v.IdVehicule;
            txtImmatriculation.Text = v.Immatriculation;
            txtMarque.Text = v.Marque;
            txtModele.Text = v.Modele;
            numAnnee.Value = Math.Min(numAnnee.Maximum, Math.Max(numAnnee.Minimum, v.Annee));
            numKilometrage.Value = v.Kilometrage;
            cboClient.SelectedValue = v.IdClient;
            cboMotorisation.SelectedItem = v.Motorisation;
            lblSelection.Text = "Véhicule n° " + selectedId + " · " + v.Etat;
            Edition(v.Actif && v.ProprietaireActif);
            btnAjouter.Enabled = false;
            btnModifier.Enabled = v.Actif && v.ProprietaireActif;
            btnSupprimer.Enabled = v.ProprietaireActif;
            btnSupprimer.Text = v.Actif ? "Archiver" : "Restaurer";
        }
        private void btnNouveau_Click(object sender, EventArgs e)
        {
            Nouveau();
            txtImmatriculation.Focus();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Executer(() => { var v = Lire(); controller.Ajouter(v); txtRecherche.Clear(); AfficherProprietaire(v.IdClient); Charger(); }, "Véhicule enregistré.");
        }
        private void AfficherProprietaire(int id)
        {
            chargement = true;
            try
            {
                cboFiltreClient.SelectedValue = id;
            }
            finally { chargement = false; }
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            Executer(() => { var v = Lire(); controller.Modifier(v); if (FiltreClient() > 0) AfficherProprietaire(v.IdClient); Charger(); }, "Véhicule modifié.");
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0 || selection == null)
                return;
            bool restaurer = !selection.Actif;
            string action = restaurer ? "Restaurer" : "Archiver";
            if (MessageBox.Show(this, action + " le véhicule " + txtImmatriculation.Text + " ?\nLes dossiers et rendez-vous seront conservés.", "AutoCare", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            Executer(() => { if (restaurer) controller.Restaurer(selectedId); else controller.Archiver(selectedId); Charger(); }, restaurer ? "Véhicule restauré." : "Véhicule archivé, historique conservé.");
        }
        private void Edition(bool actif)
        {
            txtImmatriculation.ReadOnly = !actif;
            txtMarque.ReadOnly = !actif;
            txtModele.ReadOnly = !actif;
            numAnnee.Enabled = actif;
            numKilometrage.Enabled = actif;
            cboMotorisation.Enabled = actif;
            cboClient.Enabled = actif;
        }
        private void chkArchives_CheckedChanged(object sender, EventArgs e)
        {
            Actualiser();
        }
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            Executer(Charger, "Recherche effectuée.");
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            Actualiser();
        }
        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Executer(Charger, "Recherche effectuée.");
            }
        }
        private void cboFiltreClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!chargement && !initialisation)
                Executer(Charger, "Filtre propriétaire appliqué.");
        }
        private void Executer(Action action, string succes)
        {
            try
            {
                UseWaitCursor = true;
                action();
                lblEtat.ForeColor = Color.FromArgb(18, 119, 98);
                if (succes != null)
                    lblEtat.Text = succes;
            }
            catch (ArgumentException ex) { Signaler(ex.Message); }
            catch (InvalidOperationException ex) { Signaler(ex.Message); }
            catch (SqlException ex) { Signaler(MessagesSql.Lire(ex)); }
            finally { UseWaitCursor = false; }
        }
        private void Signaler(string message)
        {
            lblEtat.ForeColor = Color.Firebrick;
            lblEtat.Text = "Opération non effectuée.";
            MessageBox.Show(this, message, "AutoCare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
