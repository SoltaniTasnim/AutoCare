using System;
using System.Data.SqlClient;
using System.Drawing;
using AutoCare.Models;
using System.Windows.Forms;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;

namespace AutoCare.UI.Views
{
    public partial class ConnexionView : UserControl, IPageAutoCare
    {
        private readonly CompteController controller = new CompteController();
        public event EventHandler<ConnexionEventArgs> ConnexionReussie;
        public ConnexionView()
        {
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ConfigurerCarteCompacte();
            ActionsPage.ConfigurerBoutons(this);
            tabs.SelectedIndexChanged += (sender, evenement) => AfficherAide();
            txtMot.KeyDown += (sender, evenement) =>
            {
                if (evenement.KeyCode == Keys.Enter)
                {
                    evenement.SuppressKeyPress = true;
                    btnConnexion.PerformClick();
                }
            };
        }

        private void ConfigurerCarteCompacte()
        {
            foreach (TabPage onglet in tabs.TabPages)
                onglet.AutoScroll = true;
            aideConnexion.TextAlign = ContentAlignment.TopLeft;
            aideActivation.TextAlign = ContentAlignment.TopLeft;
            aidePremier.TextAlign = ContentAlignment.TopLeft;
            Action ajuster = () =>
            {
                float echelle = Font.Size / 10F;
                cadre.ColumnStyles[1].Width = Math.Min(560 * echelle, Math.Max(280, cadre.ClientSize.Width - cadre.Padding.Horizontal));
                cadre.RowStyles[0].SizeType = SizeType.Percent;
                cadre.RowStyles[0].Height = 50;
                cadre.RowStyles[1].SizeType = SizeType.Absolute;
                cadre.RowStyles[1].Height = Math.Min(610 * echelle, Math.Max(420, cadre.ClientSize.Height - 100 * echelle));
                cadre.RowStyles[2].SizeType = SizeType.Percent;
                cadre.RowStyles[2].Height = 50;
                foreach (TabPage onglet in tabs.TabPages)
                    foreach (Control bloc in onglet.Controls)
                        bloc.MinimumSize = new Size(0, (int)(onglet == pageConnexion ? 290 * echelle : 410 * echelle));
            };
            SizeChanged += (s, e) => ajuster();
            ajuster();
        }

        public void Actualiser()
        {
            if (controller.PremierGarageRequis())
            {
                if (!tabs.TabPages.Contains(pagePremier))
                    tabs.TabPages.Add(pagePremier);
                tabs.SelectedTab = pagePremier;
                lblEtat.Text = "Créez le premier compte responsable du garage.";
            }
            else
            {
                tabs.TabPages.Remove(pagePremier);
                tabs.SelectedTab = pageConnexion;
                AfficherAide();
            }
        }

        public void AfficherErreur(string message)
        {
            lblEtat.ForeColor = Color.Firebrick;
            lblEtat.Text = message;
        }

        private void Faire(Action a)
        {
            try
            {
                UseWaitCursor = true;
                Enabled = false;
                a();
            }
            catch (SqlException ex)
            {
                AfficherErreur((ex.Number == 2601 || ex.Number == 2627) ? "Cet identifiant est déjà utilisé. Choisissez-en un autre puis réessayez avec le même code." : "La base de données n’est pas disponible. Vérifiez la configuration.");
            }
            catch (ArgumentException ex)
            {
                AfficherErreur(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                AfficherErreur(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                AfficherErreur(ex.Message);
            }
            finally
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                SessionUtilisateur session = controller.Connecter(txtLogin.Text, txtMot.Text);
                txtMot.Clear();
                OuvrirSession(session);
            });
        }

        private void btnActivation_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                SessionUtilisateur session = controller.Activer(txtCode.Text, txtLoginActivation.Text, txtMotActivation.Text, txtConfirmationActivation.Text);
                txtLogin.Text = session.Identifiant;
                txtCode.Clear();
                txtMotActivation.Clear();
                txtConfirmationActivation.Clear();
                txtMot.Clear();
                tabs.SelectedTab = pageConnexion;
                lblEtat.ForeColor = Color.FromArgb(18, 119, 98);
                lblEtat.Text = "Compte activé. Ouverture de votre espace client…";
                OuvrirSession(session);
            });
        }

        private void OuvrirSession(SessionUtilisateur session)
        {
            var connexion = ConnexionReussie;
            if (connexion != null)
            {
                connexion(this, new ConnexionEventArgs(session));
            }
        }

        private void AfficherAide()
        {
            lblEtat.ForeColor = Color.FromArgb(103, 120, 127);
            lblEtat.Text = tabs.SelectedTab == pageActivation ? "Première visite : saisissez le dernier code reçu et choisissez votre identifiant et votre mot de passe." : "Compte déjà activé : utilisez l’identifiant et le mot de passe choisis. Le code reçu sert uniquement à l’activation.";
        }

        private void btnPremier_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                controller.CreerPremierGarage(txtLoginGarage.Text, txtNomGarage.Text, txtMotGarage.Text, txtConfirmationGarage.Text);
                txtLogin.Text = txtLoginGarage.Text;
                txtMotGarage.Clear();
                txtConfirmationGarage.Clear();
                Actualiser();
                lblEtat.Text = "Compte garage créé. Connectez-vous avec vos identifiants.";
            });
        }
    }
}
