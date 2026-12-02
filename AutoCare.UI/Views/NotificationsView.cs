using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;
namespace AutoCare.UI.Views
{
    public partial class NotificationsView : UserControl, IPageAutoCare
    {
        private readonly SessionUtilisateur session;
        public NotificationsView() : this(null) { }
        public NotificationsView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
        }
        public void Actualiser()
        {
            if (session == null)
            {
                return;
            }
            ActionsPage.Executer(this, lblEtat, () =>
            {
                grilleNotifications.DataSource = new BindingList<NotificationEmail>(new NotificationDao().Lister(session.IdUtilisateur));
            }, "Les 200 dernières notifications sont affichées. Les dates sont en UTC.");
        }
        private async Task Envoyer(int? notification)
        {
            try
            {
                Enabled = false;
                UseWaitCursor = true;
                var service = new ServiceNotifications();
                string bilan = notification.HasValue ? await service.EnvoyerNotificationAsync(session.IdUtilisateur, notification.Value) : await service.EnvoyerEnAttenteAsync(session.IdUtilisateur);
                if (!IsDisposed)
                {
                    Actualiser();
                    lblEtat.Text = bilan;
                }
            }
            catch (Exception erreur) { if (!IsDisposed) { MessageBox.Show(this, erreur.Message, "Notifications", MessageBoxButtons.OK, MessageBoxIcon.Warning); } }
            finally { if (!IsDisposed) { Enabled = true; UseWaitCursor = false; } }
        }
        private async void btnEnvoyer_Click(object sender, EventArgs e)
        {
            await Envoyer(null);
        }
        private async void btnRelancer_Click(object sender, EventArgs e)
        {
            var choix = grilleNotifications.CurrentRow == null ? null : grilleNotifications.CurrentRow.DataBoundItem as NotificationEmail;
            if (choix == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Réessayer l’envoi en utilisant l’adresse actuelle de la fiche client ? Vérifiez d’abord la réception : un précédent envoi non confirmé a peut-être abouti."))
            {
                return;
            }
            bool possible = false;
            ActionsPage.Executer(this, lblEtat, () =>
            {
                if (choix.Etat != "En attente")
                {
                    new NotificationDao().Relancer(session.IdUtilisateur, choix.IdNotification);
                }
                possible = true;
            }, "Notification préparée.");
            if (possible)
            {
                await Envoyer(choix.IdNotification);
            }
        }
        private void grilleNotifications_SelectionChanged(object sender, EventArgs e)
        {
            var choix = grilleNotifications.CurrentRow == null ? null : grilleNotifications.CurrentRow.DataBoundItem as NotificationEmail;
            txtApercu.Text = choix == null ? "" : choix.Sujet + Environment.NewLine + Environment.NewLine + choix.Corps.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) + Environment.NewLine + Environment.NewLine + choix.DerniereErreur;
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }
    }
}
