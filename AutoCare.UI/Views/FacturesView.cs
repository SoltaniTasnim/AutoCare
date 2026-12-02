using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
using AutoCare.UI.Services;
namespace AutoCare.UI.Views
{
    public partial class FacturesView : UserControl, IPageAutoCare
    {
        private readonly SessionUtilisateur session;
        private readonly DocumentController controller;
        private DocumentAtelier selection;
        private bool chargement;
        public FacturesView() : this(null) { }
        public FacturesView(SessionUtilisateur utilisateur)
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
                btnRegler.Visible = session.EstGarage;
                if (!session.EstGarage)
                {
                    lblTitre.Text = "Mes factures";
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
                Faire(Charger, "Factures actualisées.");
            }
        }
        private void Charger()
        {
            int documentPrecedent = selection == null ? 0 : selection.IdDocument;
            chargement = true;
            try
            {
                grilleFactures.DataSource = new BindingList<DocumentAtelier>(controller.Lister(true));
                grilleFactures.ClearSelection();
                selection = null;
                grilleLignes.DataSource = null;
                paiements.AfficherDevis(null);
                lblTotal.Text = "Les factures reprennent les montants du devis accepté.";
                btnRegler.Enabled = false;
                btnExporter.Enabled = false;
            }
            finally { chargement = false; }
            foreach (DataGridViewRow ligne in grilleFactures.Rows)
            {
                if (((DocumentAtelier)ligne.DataBoundItem).IdDocument == documentPrecedent)
                {
                    grilleFactures.CurrentCell = ligne.Cells[0];
                    ligne.Selected = true;
                    break;
                }
            }
        }
        private void grilleFactures_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleFactures.SelectedRows.Count == 0)
            {
                return;
            }
            selection = grilleFactures.SelectedRows[0].DataBoundItem as DocumentAtelier;
            if (selection == null)
            {
                return;
            }
            Faire(() => { grilleLignes.DataSource = new BindingList<DocumentLigne>(controller.Lignes(selection.IdDevis)); }, "Facture chargée.");
            lblTotal.Text = selection.Numero + " · HT " + selection.TotalHT.ToString("N3") + " · TVA " + selection.MontantTVA.ToString("N3") + " · TTC " + selection.TotalTTC.ToString("N3") + " TND · " + selection.Statut;
            btnRegler.Enabled = session.EstGarage && selection.ResteAPayer > 0;
            paiements.AfficherDevis(selection.IdDevis);
            lblTotal.Text += " · Reçu " + selection.MontantRegle.ToString("N3") + " · Reste " + selection.ResteAPayer.ToString("N3") + " TND";
            btnExporter.Enabled = true;
        }
        private void btnRegler_Click(object sender, EventArgs e)
        {
            if (selection == null || !ActionsPage.Confirmer(this, "Confirmer la réception en espèces du solde de " + selection.ResteAPayer.ToString("N3") + " TND pour " + selection.Numero + " ?"))
            {
                return;
            }
            Faire(() => { controller.ReglerFacture(selection.IdDocument); Charger(); }, "Règlement intégral enregistré. La facture reste conservée.");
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
                var document = controller.Lister(true).SingleOrDefault(item => item.IdDocument == selection.IdDocument);
                if (document == null)
                {
                    throw new InvalidOperationException("Le document n’est plus disponible. Actualisez la liste.");
                }
                exporte = DocumentsPdf.Exporter(this, document, controller.Lignes(document.IdDevis), true, controller.Paiements(document.IdDevis));
                termine = true;
            }, "PDF enregistré.");
            if (termine && !exporte)
            {
                lblEtat.Text = "Export PDF annulé.";
            }
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }
    }
}
