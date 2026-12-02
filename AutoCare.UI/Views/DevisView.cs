using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;

namespace AutoCare.UI.Views
{
    public partial class DevisView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        private readonly DocumentController controller;
        private DocumentAtelier selection;
        private bool chargement;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public DevisView() : this(null)
        {
        }

        public DevisView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            if (session != null)
            {
                controller = new DocumentController(session.IdUtilisateur);
                paiements.Initialiser(session);
                paiements.PaiementsModifies += (sender, evenement) => Charger();
                panneauCreation.Visible = session.EstGarage;
                btnFacturer.Visible = session.EstGarage;
                if (!session.EstGarage)
                {
                    contenu.RowStyles[0].Height = 0;
                    lblTitre.Text = "Mes devis";
                    lblSousTitre.Text = "Consultez les prestations proposées et acceptez ou refusez le devis.";
                }
            }
        }

        private void Faire(Action action, string message)
        {
            ActionsPage.Executer(this, lblEtat, action, message);
        }

        public void Actualiser()
        {
            if (controller != null)
            {
                Faire(Charger, "Devis actualisés.");
            }
        }

        private void Charger()
        {
            int documentPrecedent = selection == null ? 0 : selection.IdDocument;
            chargement = true;
            try
            {
                if (session.EstGarage)
                {
                    cboReparation.DataSource = new ReparationDao().Lister(session.IdUtilisateur).Where(dossier => dossier.Statut == "Diagnostic").ToList();
                }

                grilleDevis.DataSource = new BindingList<DocumentAtelier>(controller.Lister());
                grilleDevis.ClearSelection();
                selection = null;
                grilleLignes.DataSource = null;
                paiements.AfficherDevis(null);
                lblTotal.Text = "Sélectionnez un devis pour consulter ses lignes.";
                btnAccepter.Enabled = false;
                btnRefuser.Enabled = false;
                btnFacturer.Enabled = false;
                btnExporter.Enabled = false;
            }
            finally
            {
                chargement = false;
            }

            foreach (DataGridViewRow ligne in grilleDevis.Rows)
            {
                if (((DocumentAtelier)ligne.DataBoundItem).IdDocument == documentPrecedent)
                {
                    grilleDevis.CurrentCell = ligne.Cells[0];
                    ligne.Selected = true;
                    break;
                }
            }
        }

        private void grilleDevis_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleDevis.SelectedRows.Count == 0)
            {
                return;
            }

            selection = grilleDevis.SelectedRows[0].DataBoundItem as DocumentAtelier;
            if (selection == null)
            {
                return;
            }

            Faire(() =>
            {
                grilleLignes.DataSource = new BindingList<DocumentLigne>(controller.Lignes(selection.IdDevis));
            }, "Devis chargé.");
            lblTotal.Text = selection.Numero + " · HT " + selection.TotalHT.ToString("N3") + " · TVA " + selection.MontantTVA.ToString("N3") + " · TTC " + selection.TotalTTC.ToString("N3") + " TND";
            btnAccepter.Enabled = selection.Statut == "En attente";
            btnRefuser.Enabled = btnAccepter.Enabled;
            btnFacturer.Enabled = session.EstGarage && selection.Statut == "Accepté";
            paiements.AfficherDevis(selection.IdDevis);
            lblTotal.Text += " · Reçu " + selection.MontantRegle.ToString("N3") + " · Reste " + selection.ResteAPayer.ToString("N3") + " TND";
            btnExporter.Enabled = true;
        }

        private async void btnCreer_Click(object sender, EventArgs e)
        {
            int? nouveauDevis = null;
            Faire(() =>
            {
                if (!(cboReparation.SelectedValue is int))
                {
                    throw new ArgumentException("Choisissez un dossier au stade Diagnostic.");
                }

                nouveauDevis = controller.CreerDevis((int)cboReparation.SelectedValue, numTva.Value);
                selection = new DocumentAtelier
                {
                    IdDocument = nouveauDevis.Value
                };
                Charger();
            }, "Devis émis. Ses lignes sont conservées et verrouillées pendant la décision.");
            if (nouveauDevis.HasValue)
            {
                try
                {
                    string bilan = await new ServiceNotifications().EnvoyerDevisAsync(session.IdUtilisateur, nouveauDevis.Value);
                    if (!IsDisposed)
                    {
                        lblEtat.Text = "Devis émis. " + bilan;
                    }
                }
                catch (Exception)
                {
                    if (!IsDisposed)
                    {
                        lblEtat.Text = "Devis émis. Envoi non terminé : consultez Notifications.";
                    }
                }
            }
        }

        private void Decider(bool accepter)
        {
            if (selection == null)
            {
                return;
            }

            string action = accepter ? "Accepter" : "Refuser";
            string message = session.EstGarage ? "Enregistrer " + (accepter ? "l’accord" : "le refus") + " du client pour " : action + " ";
            if (!ActionsPage.Confirmer(this, message + selection.Numero + " de " + selection.TotalTTC.ToString("N3") + " TND ?"))
            {
                return;
            }

            Faire(() =>
            {
                controller.DeciderDevis(selection.IdDevis, accepter);
                Charger();
            }, accepter ? "Devis accepté." : "Devis refusé. Le garage peut préparer une nouvelle proposition.");
        }

        private void btnAccepter_Click(object sender, EventArgs e)
        {
            Decider(true);
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            Decider(false);
        }

        private void btnFacturer_Click(object sender, EventArgs e)
        {
            if (selection == null || !ActionsPage.Confirmer(this, "Émettre la facture de " + selection.Numero + " ? La réparation doit être prête ou livrée."))
            {
                return;
            }

            Faire(() =>
            {
                controller.CreerFacture(selection.IdDevis);
                Charger();
            }, "Facture créée. Consultez l’écran Factures.");
        }

        private void btnExporter_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }

            bool termine = false;
            bool exporte = false;
            Faire(() =>
            {
                var document = controller.Lister(false).SingleOrDefault(item => item.IdDocument == selection.IdDocument);
                if (document == null)
                {
                    throw new InvalidOperationException("Le document n’est plus disponible. Actualisez la liste.");
                }

                exporte = DocumentsPdf.Exporter(this, document, controller.Lignes(document.IdDevis), false, controller.Paiements(document.IdDevis));
                termine = true;
            }, "PDF enregistré.");
            if (termine && !exporte)
            {
                lblEtat.Text = "Export PDF annulé.";
            }
        }

        private void btnFactures_Click(object sender, EventArgs e)
        {
            var navigation = NavigationDemandee;
            if (navigation != null)
            {
                navigation(this, new NavigationPageEventArgs("factures"));
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }
    }
}
