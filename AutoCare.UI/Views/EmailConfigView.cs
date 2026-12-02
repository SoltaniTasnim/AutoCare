using System;
using System.Net.Mail;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;

namespace AutoCare.UI.Views
{
    public partial class EmailConfigView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public EmailConfigView() : this(null)
        {
        }

        public EmailConfigView(SessionUtilisateur s)
        {
            session = s;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
        }

        public void Actualiser()
        {
            if (session == null)
                return;
            if (!new CompteDao().ChargerSession(session.IdUtilisateur).EstGarage)
                throw new UnauthorizedAccessException();
            var c = ConfigurationGmail.Charger();
            txtAdresseGmail.Text = c == null ? "" : c.Adresse;
            txtSecretGmail.Clear();
            lblEtat.Text = c == null ? "Gmail n'est pas encore configuré." : "Une configuration chiffrée est enregistrée sur ce poste.";
        }

        private void btnEnregistrerGmail_Click(object sender, EventArgs e)
        {
            try
            {
                if (!new CompteDao().ChargerSession(session.IdUtilisateur).EstGarage)
                    throw new UnauthorizedAccessException();
                ConfigurationGmail.Enregistrer(txtAdresseGmail.Text, txtSecretGmail.Text);
                txtSecretGmail.Clear();
                lblEtat.Text = "Configuration Gmail enregistrée pour votre compte Windows. Les envois automatiques reprennent sous une minute.";
            }
            catch (Exception ex)
            {
                lblEtat.Text = ex is FormatException ? "Saisissez une adresse email valide." : ex.Message;
            }
        }

        private void btnSuiviEmails_Click(object sender, EventArgs e)
        {
            var navigation = NavigationDemandee;
            if (navigation != null)
                navigation(this, new NavigationPageEventArgs("notifications"));
        }

        private void btnRetourComptes_Click(object sender, EventArgs e)
        {
            var h = NavigationDemandee;
            if (h != null)
                h(this, new NavigationPageEventArgs("comptes"));
        }
    }
}
