using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using AutoCare.UI.Services;
using AutoCare.UI.Securite;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class ComptesView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        private readonly ServiceNotifications email;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public ComptesView() : this(null) { }
        public ComptesView(SessionUtilisateur s) : this(s, new ServiceNotifications()) { }
        public ComptesView(SessionUtilisateur s, ServiceNotifications transport)
        {
            session = s;
            email = transport;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            btnCopier.Enabled = false;
            btnRenvoyer.Enabled = false;
            cboClient.SelectedIndexChanged += (sender, e) => { txtCode.Clear(); btnCopier.Enabled = false; btnRenvoyer.Enabled = false; };
        }
        public void Actualiser()
        {
            if (session == null)
                return;
            new CompteDao().ChargerSession(session.IdUtilisateur);
            var comptes = new CompteDao().ListerComptesClients(session.IdUtilisateur);
            grilleComptes.DataSource = new BindingList<CompteClient>(comptes);
            cboClient.DataSource = new ClientDao().Lister();
            txtCode.Clear();
            btnCopier.Enabled = false;
            btnRenvoyer.Enabled = false;
            lblEtat.Text = comptes.Count + " comptes clients activés.";
        }
        private void Faire(Action a)
        {
            try
            {
                UseWaitCursor = true;
                a();
            }
            catch (Exception ex) { MessageBox.Show(this, ex is System.Data.SqlClient.SqlException ? "Impossible de modifier le compte. Vérifiez la connexion et l'identifiant." : ex.Message, "Comptes clients", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { UseWaitCursor = false; }
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Faire(Actualiser);
        }
        private Client Destinataire()
        {
            if (session == null || !new CompteDao().ChargerSession(session.IdUtilisateur).EstGarage)
                throw new UnauthorizedAccessException();
            if (!(cboClient.SelectedValue is int))
                throw new ArgumentException("Choisissez un client.");
            int id = (int)cboClient.SelectedValue;
            var c = new ClientDao().Lister().SingleOrDefault(x => x.IdClient == id);
            if (c == null)
                throw new ArgumentException("Le client n'existe plus. Actualisez la liste.");
            if (string.IsNullOrWhiteSpace(c.Email))
                throw new ArgumentException("Ajoutez d'abord une adresse email dans la fiche de ce client.");
            if (new MailAddress(c.Email).Address != c.Email)
                throw new ArgumentException("Corrigez l'email dans la fiche du client.");
            return c;
        }
        private async Task Envoyer(bool generer)
        {
            try
            {
                if (ConfigurationGmail.Charger() == null)
                    throw new InvalidOperationException("Cliquez sur Configurer Gmail avant l'envoi.");
                var c = Destinataire();
                if (generer)
                    txtCode.Text = new CompteController().EmettreCode(session.IdUtilisateur, c.IdClient);
                if (!new CompteDao().ActivationValide(session.IdUtilisateur, c.IdClient, MotsDePasse.HashCode(txtCode.Text)))
                    throw new InvalidOperationException("Le code a expiré ou n'est plus valide. Générez un nouveau code.");
                btnCopier.Enabled = true;
                btnRenvoyer.Enabled = true;
                Enabled = false;
                UseWaitCursor = true;
                lblEtat.Text = "Envoi en cours à " + c.Email + "…";
                await email.EnvoyerActivationAsync(c.Email, c.Prenom, txtCode.Text);
                if (!IsDisposed)
                    lblEtat.Text = "Email transmis à Gmail pour " + c.Email + ". Le code est valable 48 heures après sa création.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    lblEtat.Text = (ex is SmtpException || ex is OperationCanceledException) ? "Gmail n'a pas confirmé l'envoi. Vérifiez la connexion et le mot de passe d'application, puis renvoyez le même code." :
                 ex is System.Data.SqlClient.SqlException ? "La base n'a pas pu traiter la demande. Actualisez la liste." : ex.Message;
            }
            finally { if (!IsDisposed) { Enabled = true; UseWaitCursor = false; } }
        }
        private async void btnGenerer_Click(object sender, EventArgs e)
        {
            await Envoyer(true);
        }
        private async void btnRenvoyer_Click(object sender, EventArgs e)
        {
            await Envoyer(false);
        }
        private void btnConfigurer_Click(object sender, EventArgs e)
        {
            var h = NavigationDemandee;
            if (h != null)
                h(this, new NavigationPageEventArgs("email"));
        }
        private void btnCopier_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Length > 0)
            {
                Clipboard.SetText(txtCode.Text);
                lblEtat.Text = "Code copié dans le presse-papiers.";
            }
        }
        private void btnEtat_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                var c = grilleComptes.CurrentRow == null ? null : grilleComptes.CurrentRow.DataBoundItem as CompteClient;
                if (c == null)
                    throw new ArgumentException("Sélectionnez un compte client.");
                new CompteDao().ChangerEtat(session.IdUtilisateur, c.IdUtilisateur, !c.Actif);
                Actualiser();
            });
        }
    }
}
