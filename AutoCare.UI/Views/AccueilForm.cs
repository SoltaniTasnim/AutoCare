using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoCare.UI.Services;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Presentation;

namespace AutoCare.UI.Views
{
    public partial class AccueilForm : Form
    {
        private readonly bool emailsAutomatiques;
        private readonly ServiceNotifications serviceEmails;
        private System.Windows.Forms.Timer minuterieEmails;
        private CancellationTokenSource annulationEmails;
        private bool traitementEmails;
        private string dernierBilanEmails;
        private SessionUtilisateur session;
        private Control pageCourante;
        private float largeurNavigation = 210F;
        public AccueilForm() : this(true)
        {
        }

        public AccueilForm(bool activerEmailsAutomatiques, ServiceNotifications emails = null)
        {
            emailsAutomatiques = activerEmailsAutomatiques;
            serviceEmails = emails ?? new ServiceNotifications();
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            zoneNavigation.SizeChanged += (sender, evenement) => AjusterHauteurNavigation();
            AjusterHauteurNavigation();
            if (components == null)
                components = new Container();
            minuterieEmails = new System.Windows.Forms.Timer(components)
            {
                Interval = 60000
            };
            minuterieEmails.Tick += async (sender, evenement) => await TraiterEmailsAutomatiquesAsync();
            FormClosing += (sender, evenement) => ArreterEmailsAutomatiques();
        }

        private void AjusterHauteurNavigation()
        {
            // Le panneau parent défile ; le tableau intérieur garde toute la place nécessaire à ses boutons.
            // Sur une grande fenêtre, la ligne souple maintient le pied du menu en bas.
            int hauteur = Math.Max(0, zoneNavigation.ClientSize.Height);
            if (barreLaterale.MinimumSize.Height != hauteur)
            {
                barreLaterale.MinimumSize = new Size(0, hauteur);
            }
        }

        private void AccueilForm_Shown(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                AfficherConnexion();
            }
        }

        // Une seule fenêtre reste ouverte. Chaque vue conserve son propre Designer.
        private void Remplacer(Control nouvellePage)
        {
            zoneContenu.SuspendLayout();
            foreach (Control anciennePage in zoneContenu.Controls.Cast<Control>().ToArray())
            {
                anciennePage.Dispose();
            }

            pageCourante = nouvellePage;
            StyleApplication.Appliquer(nouvellePage);
            nouvellePage.Dock = DockStyle.Fill;
            zoneContenu.Controls.Add(nouvellePage);
            zoneContenu.ResumeLayout(true);
        }

        private void AfficherConnexion()
        {
            ArreterEmailsAutomatiques();
            session = null;
            barreLaterale.Visible = false;
            if (racine.ColumnStyles[0].Width > 0)
            {
                // Conserver la largeur déjà adaptée par WinForms à l’échelle du poste.
                largeurNavigation = racine.ColumnStyles[0].Width;
            }

            racine.ColumnStyles[0].Width = 0;
            var connexion = new ConnexionView();
            connexion.ConnexionReussie += (sender, evenement) => BeginInvoke(new Action(() => DemarrerSession(evenement.Session)));
            Remplacer(connexion);
            try
            {
                connexion.Actualiser();
            }
            catch (Exception)
            {
                connexion.AfficherErreur("Connexion impossible. Vérifiez SQL Server et les scripts du dossier Database.");
            }
        }

        private Button[] BoutonsNavigation()
        {
            return new[]
            {
                btnTableau,
                btnClients,
                btnVehicules,
                btnComptes,
                btnRendezVous,
                btnMecaniciens,
                btnPlanning,
                btnPieces,
                btnReparations,
                btnDevis,
                btnFactures,
                btnParametres,
                btnCarnet,
                btnRappels,
                btnPhotos
            };
        }

        private void DemarrerSession(SessionUtilisateur utilisateur)
        {
            session = new CompteDao().ChargerSession(utilisateur.IdUtilisateur);
            racine.ColumnStyles[0].Width = largeurNavigation;
            lblIdentite.Text = session.NomAffiche + "\n" + (session.EstGarage ? "ESPACE GARAGE" : "ESPACE CLIENT");
            ConfigurerNavigation(session.EstGarage);
            AfficherPage("tableau");
            DemarrerEmailsAutomatiques();
        }

        private void DemarrerEmailsAutomatiques()
        {
            ArreterEmailsAutomatiques();
            if (!emailsAutomatiques || LicenseManager.UsageMode == LicenseUsageMode.Designtime || session == null || !session.EstGarage)
                return;
            annulationEmails = new CancellationTokenSource();
            minuterieEmails.Start();
            _ = TraiterEmailsAutomatiquesAsync();
        }

        private void ArreterEmailsAutomatiques()
        {
            if (minuterieEmails != null)
                minuterieEmails.Stop();
            if (annulationEmails != null)
            {
                annulationEmails.Cancel();
                annulationEmails.Dispose();
                annulationEmails = null;
            }
        }

        private async Task TraiterEmailsAutomatiquesAsync()
        {
            if (traitementEmails || IsDisposed || session == null || !session.EstGarage || annulationEmails == null)
                return;
            int utilisateur = session.IdUtilisateur;
            CancellationToken annulation = annulationEmails.Token;
            traitementEmails = true;
            try
            {
                string bilan = await serviceEmails.TraiterAutomatiquementAsync(utilisateur, annulation);
                if (!IsDisposed && session != null && session.IdUtilisateur == utilisateur)
                    dernierBilanEmails = bilan;
            }
            catch (OperationCanceledException)
            {
            }
            catch (UnauthorizedAccessException)
            {
                if (!IsDisposed && session != null && session.IdUtilisateur == utilisateur)
                    AfficherConnexion();
            }
            catch (Exception erreur)
            {
                dernierBilanEmails = "Traitement automatique interrompu : " + erreur.Message;
                System.Diagnostics.Trace.WriteLine(dernierBilanEmails);
            }
            finally
            {
                traitementEmails = false;
            }
        }

        private void ConfigurerNavigation(bool estGarage)
        {
            barreLaterale.SuspendLayout();
            try
            {
                barreLaterale.Visible = true;
                Button[] boutons = BoutonsNavigation();
                for (int index = 0; index < boutons.Length; index++)
                {
                    bool reserveGarage = boutons[index] == btnClients || boutons[index] == btnComptes || boutons[index] == btnMecaniciens || boutons[index] == btnPlanning || boutons[index] == btnPieces || boutons[index] == btnParametres;
                    boutons[index].Visible = estGarage || !reserveGarage;
                    // AutoSize respecte la police, les marges et la hauteur minimale déjà mises à l’échelle.
                    // Une ligne masquée ne garde pas de place dans le menu client.
                    barreLaterale.RowStyles[index + 2].SizeType = SizeType.AutoSize;
                    barreLaterale.RowStyles[index + 2].Height = 0;
                }

                btnTableau.Text = estGarage ? "Tableau de bord" : "Mon espace";
                btnVehicules.Text = estGarage ? "Véhicules" : "Mes véhicules";
                btnRendezVous.Text = estGarage ? "Rendez-vous" : "Mes rendez-vous";
                btnReparations.Text = estGarage ? "Réparations" : "Mes réparations";
                btnDevis.Text = estGarage ? "Devis" : "Mes devis";
                btnFactures.Text = estGarage ? "Factures" : "Mes factures";
            }
            finally
            {
                barreLaterale.ResumeLayout(true);
            }
        }

        private Control CreerPage(string module, int? client, int? reparation)
        {
            switch (module)
            {
                case "carnet":
                    return new CarnetView(session);
                case "rappels":
                    return new RappelsView(session);
                case "photos":
                    return new PhotosReceptionView(session, reparation);
                case "clients":
                    return new ClientView();
                case "vehicules":
                    return session.EstGarage ? (Control)new VehiculeView(client) : new TableauBordView(session, true);
                case "comptes":
                    return new ComptesView(session);
                case "email":
                    return new EmailConfigView(session);
                case "rdv":
                    return new RendezVousView(session);
                case "mecaniciens":
                    return new MecaniciensView(session);
                case "planning":
                    return new PlanningView(session);
                case "notifications":
                    return new NotificationsView(session);
                case "pieces":
                    return new PiecesView(session);
                case "reparations":
                    return new ReparationsView(session, reparation);
                case "devis":
                    return new DevisView(session);
                case "factures":
                    return new FacturesView(session);
                default:
                    return new TableauBordView(session);
            }
        }

        private Button BoutonDuModule(string module)
        {
            switch (module)
            {
                case "carnet":
                    return btnCarnet;
                case "rappels":
                    return btnRappels;
                case "photos":
                    return btnPhotos;
                case "clients":
                    return btnClients;
                case "vehicules":
                    return btnVehicules;
                case "comptes":
                    return btnComptes;
                case "email":
                    return btnParametres;
                case "rdv":
                    return btnRendezVous;
                case "mecaniciens":
                    return btnMecaniciens;
                case "planning":
                    return btnPlanning;
                case "notifications":
                    return btnParametres;
                case "pieces":
                    return btnPieces;
                case "reparations":
                    return btnReparations;
                case "devis":
                    return btnDevis;
                case "factures":
                    return btnFactures;
                default:
                    return btnTableau;
            }
        }

        public void AfficherPage(string module, int? idClient = null, int? idReparation = null)
        {
            if (session == null)
            {
                return;
            }

            try
            {
                // Relecture en base : une désactivation invalide aussi une session déjà ouverte.
                session = new CompteDao().ChargerSession(session.IdUtilisateur);
                bool reserveGarage = new[]
                {
                    "clients",
                    "comptes",
                    "email",
                    "mecaniciens",
                    "planning",
                    "pieces",
                    "notifications"
                }.Contains(module);
                if (!session.EstGarage && reserveGarage)
                {
                    throw new UnauthorizedAccessException("Accès réservé au garage.");
                }

                Control vue = CreerPage(module, idClient, idReparation);
                var navigation = vue as IPageNavigation;
                if (navigation != null)
                {
                    navigation.NavigationDemandee += (sender, evenement) => BeginInvoke(new Action(() => AfficherPage(evenement.Module, evenement.IdClient, evenement.IdReparation)));
                }

                Remplacer(vue);
                foreach (Button bouton in BoutonsNavigation())
                {
                    bouton.BackColor = Color.FromArgb(19, 37, 47);
                }

                BoutonDuModule(module).BackColor = Color.FromArgb(18, 119, 98);
                ((IPageAutoCare)vue).Actualiser();
            }
            catch (UnauthorizedAccessException)
            {
                AfficherConnexion();
            }
            catch (Exception erreur)
            {
                string message = erreur is System.Data.SqlClient.SqlException ? "Impossible de charger les données. Vérifiez la connexion et les migrations Database." : erreur.Message;
                MessageBox.Show(this, message, "AutoCare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCarnet_Click(object sender, EventArgs e)
        {
            AfficherPage("carnet");
        }

        private void btnRappels_Click(object sender, EventArgs e)
        {
            AfficherPage("rappels");
        }

        private void btnPhotos_Click(object sender, EventArgs e)
        {
            AfficherPage("photos");
        }


        private void btnTableau_Click(object sender, EventArgs e)
        {
            AfficherPage("tableau");
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            AfficherPage("clients");
        }

        private void btnVehicules_Click(object sender, EventArgs e)
        {
            AfficherPage("vehicules");
        }

        private void btnComptes_Click(object sender, EventArgs e)
        {
            AfficherPage("comptes");
        }

        private void btnRendezVous_Click(object sender, EventArgs e)
        {
            AfficherPage("rdv");
        }

        private void btnMecaniciens_Click(object sender, EventArgs e)
        {
            AfficherPage("mecaniciens");
        }

        private void btnPieces_Click(object sender, EventArgs e)
        {
            AfficherPage("pieces");
        }

        private void btnReparations_Click(object sender, EventArgs e)
        {
            AfficherPage("reparations");
        }

        private void btnDevis_Click(object sender, EventArgs e)
        {
            AfficherPage("devis");
        }

        private void btnFactures_Click(object sender, EventArgs e)
        {
            AfficherPage("factures");
        }

        private void btnPlanning_Click(object sender, EventArgs e)
        {
            AfficherPage("planning");
        }

        private void btnParametres_Click(object sender, EventArgs e)
        {
            AfficherPage("email");
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            AfficherConnexion();
        }
    }
}
