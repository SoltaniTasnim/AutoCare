using System;
using System.ComponentModel;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class PiecesView : UserControl, IPageAutoCare
    {
        private readonly PieceController controller;
        private Piece selection;
        private bool chargement;
        public PiecesView() : this(null) { }
        public PiecesView(SessionUtilisateur session)
        {
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            if (session != null)
            {
                controller = new PieceController(session.IdUtilisateur);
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
                Faire(Charger, "Stock et catalogue actualisés.");
            }
        }
        private void Charger()
        {
            chargement = true;
            try
            {
                grillePieces.DataSource = new BindingList<Piece>(controller.Lister(txtRecherche.Text, chkArchives.Checked));
                Nouveau();
            }
            finally { chargement = false; }
        }
        private void Nouveau()
        {
            selection = null;
            grillePieces.ClearSelection();
            txtReference.Clear();
            txtDesignation.Clear();
            numPrix.Value = 0;
            numSeuil.Value = 2;
            numVariation.Value = 1;
            txtMotif.Clear();
            lblSelection.Text = "Nouvelle référence";
            lblStock.Text = "Stock disponible : 0";
            grilleMouvements.DataSource = null;
            Edition(true);
            btnArchiver.Enabled = false;
            btnArchiver.Text = "Archiver";
            btnMouvement.Enabled = false;
        }
        private void Edition(bool actif)
        {
            txtReference.ReadOnly = !actif;
            txtDesignation.ReadOnly = !actif;
            numPrix.Enabled = actif;
            numSeuil.Enabled = actif;
            btnEnregistrer.Enabled = actif;
            numVariation.Enabled = actif;
            txtMotif.ReadOnly = !actif;
            btnMouvement.Enabled = actif && selection != null;
        }
        private void grillePieces_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grillePieces.SelectedRows.Count == 0)
            {
                return;
            }
            selection = grillePieces.SelectedRows[0].DataBoundItem as Piece;
            if (selection == null)
            {
                return;
            }
            txtReference.Text = selection.Reference;
            txtDesignation.Text = selection.Designation;
            numPrix.Value = selection.PrixVente;
            numSeuil.Value = selection.SeuilAlerte;
            lblSelection.Text = selection.Reference;
            lblStock.Text = "Stock disponible : " + selection.Stock + " · " + selection.Etat;
            Edition(selection.Actif);
            btnArchiver.Enabled = true;
            btnArchiver.Text = selection.Actif ? "Archiver" : "Restaurer";
            Faire(() => { grilleMouvements.DataSource = new BindingList<MouvementStock>(controller.Historique(selection.IdPiece)); }, "Mouvements de stock chargés.");
        }
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                controller.Enregistrer(new Piece
                {
                    IdPiece = selection == null ? 0 : selection.IdPiece,
                    Reference = txtReference.Text,
                    Designation = txtDesignation.Text,
                    PrixVente = numPrix.Value,
                    SeuilAlerte = (int)numSeuil.Value
                });
                Charger();
            }, "Référence enregistrée. Utilisez un mouvement pour ajouter du stock.");
        }
        private void btnMouvement_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Enregistrer une variation de " + numVariation.Value + " unité(s) pour " + selection.Reference + " ?"))
            {
                return;
            }
            Faire(() => { controller.AjusterStock(selection.IdPiece, (int)numVariation.Value, txtMotif.Text); Charger(); }, "Mouvement enregistré et stock mis à jour.");
        }
        private void btnArchiver_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, (selection.Actif ? "Archiver " : "Restaurer ") + selection.Reference + " ? Le stock et les mouvements seront conservés."))
            {
                return;
            }
            Faire(() => { controller.Archiver(selection.IdPiece, !selection.Actif); Charger(); }, "État de la pièce mis à jour.");
        }
        private void btnNouveau_Click(object sender, EventArgs e)
        {
            Nouveau();
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }
        private void chkArchives_CheckedChanged(object sender, EventArgs e)
        {
            Actualiser();
        }
    }
}
