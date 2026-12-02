using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class ClientView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly ClientController controller = new ClientController();
        private int selectedId;
        private bool chargement;
        private bool selectionArchivee;
        public ClientView()
        {
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            btnAjouter.EnabledChanged += (s, e) => StyleApplication.BoutonPrincipal(btnAjouter);
            StyleApplication.BoutonPrincipal(btnAjouter);
        }
        public void Actualiser()
        {
            Executer(Charger, "Liste actualisée.");
        }
        private void Charger()
        {
            chargement = true;
            try
            {
                var clients = controller.Lister(txtRecherche.Text, chkArchives.Checked);
                grilleClients.DataSource = new BindingList<Client>(clients);
                lblCompteur.Text = clients.Count + (clients.Count > 1 ? " clients affichés" : " client affiché");
                Nouveau();
            }
            finally { chargement = false; }
        }
        private void Nouveau()
        {
            selectedId = 0;
            selectionArchivee = false;
            grilleClients.ClearSelection();
            LectureSeule(false);
            btnSupprimer.Text = "Archiver";
            txtNom.Clear();
            txtPrenom.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            txtAdresse.Clear();
            lblSelection.Text = "Nouveau client";
            btnAjouter.Enabled = true;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnVehiculesClient.Enabled = false;
        }
        private Client Lire()
        {
            return new Client { IdClient = selectedId, Nom = txtNom.Text, Prenom = txtPrenom.Text, Telephone = txtTelephone.Text, Email = txtEmail.Text, Adresse = txtAdresse.Text };
        }
        private void grilleClients_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleClients.SelectedRows.Count == 0)
                return;
            var c = grilleClients.SelectedRows[0].DataBoundItem as Client;
            if (c == null)
                return;
            selectedId = c.IdClient;
            txtNom.Text = c.Nom;
            txtPrenom.Text = c.Prenom;
            txtTelephone.Text = c.Telephone;
            txtEmail.Text = c.Email;
            txtAdresse.Text = c.Adresse;
            lblSelection.Text = "Client n° " + selectedId + (c.Actif ? "" : " (archivé)");
            selectionArchivee = !c.Actif;
            LectureSeule(selectionArchivee);
            btnSupprimer.Text = c.Actif ? "Archiver" : "Restaurer";
            btnAjouter.Enabled = false;
            btnModifier.Enabled = c.Actif;
            btnSupprimer.Enabled = true;
            btnVehiculesClient.Enabled = c.Actif;
        }
        private void btnNouveau_Click(object sender, EventArgs e)
        {
            Nouveau();
            txtNom.Focus();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Executer(() => { controller.Ajouter(Lire()); txtRecherche.Clear(); Charger(); }, "Client ajouté.");
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            Executer(() => { controller.Modifier(Lire()); Charger(); }, "Client modifié.");
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (selectedId <= 0)
                return;
            bool restaurer = selectionArchivee;
            string question = restaurer
                ? "Restaurer la fiche de " + txtPrenom.Text + " " + txtNom.Text + " ?\nSon compte restera désactivé. Vous pourrez le réactiver dans Comptes clients."
                : "Archiver " + txtPrenom.Text + " " + txtNom.Text + " ?\nLes véhicules et l’historique seront conservés. Le compte sera désactivé et les codes d’activation invalidés.";
            if (MessageBox.Show(this, question, restaurer ? "Restaurer le client" : "Archiver le client", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            Executer(() => { if (restaurer) controller.Restaurer(selectedId); else controller.Archiver(selectedId); Charger(); }, restaurer ? "Client restauré. Son compte reste désactivé." : "Client archivé. Son historique est conservé.");
        }
        private void LectureSeule(bool valeur)
        {
            foreach (var champ in new[] { txtNom, txtPrenom, txtTelephone, txtEmail, txtAdresse })
                champ.ReadOnly = valeur;
        }
        private void chkArchives_CheckedChanged(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            Actualiser();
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
                Actualiser();
            }
        }
        private void Executer(Action action, string succes)
        {
            try
            {
                UseWaitCursor = true;
                action();
                lblEtat.ForeColor = Color.FromArgb(18, 119, 98);
                lblEtat.Text = succes;
            }
            catch (ArgumentException ex) { Signaler(ex.Message); }
            catch (SqlException ex)
            {
                string message = MessagesSql.Lire(ex);
                Signaler(message);
            }
            catch (InvalidOperationException ex) { Signaler(ex.Message); }
            finally { UseWaitCursor = false; }
        }
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        private void btnVehiculesClient_Click(object sender, EventArgs e)
        {
            var handler = NavigationDemandee;
            if (selectedId > 0 && handler != null)
                handler(this, new NavigationPageEventArgs("vehicules", selectedId));
        }
        private void Signaler(string message)
        {
            lblEtat.ForeColor = Color.Firebrick;
            lblEtat.Text = "Opération non effectuée.";
            MessageBox.Show(this, message, "AutoCare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
