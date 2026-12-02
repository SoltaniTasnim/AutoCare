using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class PaiementsView : UserControl
    {
        private SessionUtilisateur session;
        private DocumentController controller;
        private DocumentAtelier document;
        private Guid operation = Guid.NewGuid();
        public event EventHandler PaiementsModifies;
        public PaiementsView()
        {
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
        }
        public void Initialiser(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            controller = new DocumentController(session.IdUtilisateur);
            panneauEncaissement.Visible = session.EstGarage;
            panneauAnnulation.Visible = session.EstGarage;
            if (!session.EstGarage)
            {
                racinePaiements.RowStyles[1].Height = 0;
                racinePaiements.RowStyles[3].Height = 0;
            }
        }
        public void AfficherDevis(int? devis)
        {
            document = null;
            grillePaiements.DataSource = null;
            btnEncaisser.Enabled = false;
            btnAnnulerPaiement.Enabled = false;
            lblSolde.Text = "Sélectionnez un devis ou une facture pour consulter les paiements.";
            if (controller == null || !devis.HasValue)
            {
                return;
            }
            document = controller.Lister().SingleOrDefault(item => item.IdDevis == devis.Value);
            if (document == null)
            {
                return;
            }
            grillePaiements.DataSource = new BindingList<Paiement>(controller.Paiements(document.IdDevis));
            grillePaiements.ClearSelection();
            lblSolde.Text = "TTC " + document.TotalTTC.ToString("N3") + " · Reçu " + document.MontantRegle.ToString("N3") + " · Reste " + document.ResteAPayer.ToString("N3") + " TND";
            numMontant.Maximum = Math.Max(1, document.TotalTTC);
            numMontant.Value = document.ResteAPayer;
            btnEncaisser.Enabled = session.EstGarage && document.Statut == "Accepté" && document.ResteAPayer > 0;
            operation = Guid.NewGuid();
            txtReference.Clear();
            txtMotifAnnulation.Clear();
        }
        private void btnEncaisser_Click(object sender, EventArgs e)
        {
            if (document == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Confirmer la réception effective de " + numMontant.Value.ToString("N3") + " TND par " + cboMode.Text + " ?"))
            {
                return;
            }
            ActionsPage.Executer(this, lblEtat, () =>
            {
                int devis = document.IdDevis;
                controller.EnregistrerPaiement(devis, numMontant.Value, cboMode.Text, txtReference.Text, operation);
                AfficherDevis(devis);
                NotifierModification();
            }, "Paiement enregistré et solde actualisé.");
        }
        private void grillePaiements_SelectionChanged(object sender, EventArgs e)
        {
            var paiement = grillePaiements.SelectedRows.Count == 0 ? null : grillePaiements.SelectedRows[0].DataBoundItem as Paiement;
            btnAnnulerPaiement.Enabled = session != null && session.EstGarage && paiement != null && paiement.Actif;
        }
        private void btnAnnulerPaiement_Click(object sender, EventArgs e)
        {
            var paiement = grillePaiements.SelectedRows.Count == 0 ? null : grillePaiements.SelectedRows[0].DataBoundItem as Paiement;
            if (paiement == null || document == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Annuler cet enregistrement de " + paiement.Montant.ToString("N3") + " TND ? Indiquez le motif. Cette action ne déclenche aucun remboursement bancaire."))
            {
                return;
            }
            ActionsPage.Executer(this, lblEtat, () =>
            {
                int devis = document.IdDevis;
                controller.AnnulerPaiement(paiement.IdPaiement, txtMotifAnnulation.Text);
                AfficherDevis(devis);
                NotifierModification();
            }, "Annulation enregistrée. L’historique du paiement reste conservé.");
        }
        private void NotifierModification()
        {
            var evenement = PaiementsModifies;
            if (evenement != null)
            {
                evenement(this, EventArgs.Empty);
            }
        }
    }
}
