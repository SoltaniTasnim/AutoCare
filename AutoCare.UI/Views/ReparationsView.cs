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
    public partial class ReparationsView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        private readonly ReparationController controller;
        private Reparation selection;
        private bool chargement;
        private readonly int? dossierInitial;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public ReparationsView() : this(null) { }
        public ReparationsView(SessionUtilisateur utilisateur, int? reparationInitiale = null)
        {
            session = utilisateur;
            dossierInitial = reparationInitiale;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            if (session != null)
            {
                controller = new ReparationController(session.IdUtilisateur);
                if (!session.EstGarage)
                {
                    lblTitre.Text = "Mes réparations";
                    lblSousTitre.Text = "Diagnostic, avancement, pièces et historique de vos dossiers.";
                    panneauCreation.Visible = false;
                    panneauLigne.Visible = false;
                    panneauDecisions.Visible = false;
                    btnNouveau.Visible = false;
                    chkArchives.Visible = false;
                    btnDiagnostic.Visible = false;
                    btnRetirerLigne.Visible = false;
                    detailsLignes.RowStyles[2].Height = 0;
                    txtDiagnostic.ReadOnly = true;
                    cboMecanicien.Enabled = false;
                    editeur.RowStyles[0].Height = 0;
                    editeur.RowStyles[3].Height = 0;
                    editeur.RowStyles[4].Height = 0;
                    editeur.Height = 300;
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
                Faire(Charger, "Dossiers de réparation actualisés.");
            }
        }
        private void Charger()
        {
            int idConserver = selection == null ? (dossierInitial ?? 0) : selection.IdReparation;
            chargement = true;
            try
            {
                if (session.EstGarage)
                {
                    cboVehicule.DataSource = new CompteDao().VehiculesAutorises(session.IdUtilisateur);
                    var mecaniciens = new MecanicienDao().Lister(session.IdUtilisateur);
                    mecaniciens.Insert(0, new Mecanicien { IdMecanicien = 0, Prenom = "Non", Nom = "affecté" });
                    cboMecanicien.DataSource = mecaniciens;
                    var pieces = new PieceDao().Lister(session.IdUtilisateur);
                    pieces.Insert(0, new Piece { IdPiece = 0, Reference = "MO", Designation = "Main-d’œuvre" });
                    cboPiece.DataSource = pieces;
                }
                grilleReparations.DataSource = new BindingList<Reparation>(controller.Lister(chkArchives.Checked || dossierInitial.HasValue, txtRecherche.Text));
                Nouveau();
            }
            finally { chargement = false; }
            if (idConserver > 0)
            {
                foreach (DataGridViewRow ligne in grilleReparations.Rows)
                {
                    if (((Reparation)ligne.DataBoundItem).IdReparation == idConserver)
                    {
                        grilleReparations.CurrentCell = ligne.Cells[0];
                        ligne.Selected = true;
                        break;
                    }
                }
            }
        }
        private void Nouveau()
        {
            selection = null;
            grilleReparations.ClearSelection();
            btnCreer.Enabled = true;
            txtSymptomes.ReadOnly = false;
            txtSymptomes.Clear();
            txtDiagnostic.Clear();
            cboVehicule.Enabled = true;
            if (cboMecanicien.Items.Count > 0)
            {
                cboMecanicien.SelectedIndex = 0;
            }
            grilleLignes.DataSource = null;
            grilleJournal.DataSource = null;
            lblSelection.Text = "Sélectionnez un dossier ou créez une réception";
            lblTotal.Text = "Total des lignes HT : 0,000 TND";
            btnDiagnostic.Enabled = false;
            btnAjouterLigne.Enabled = false;
            btnRetirerLigne.Enabled = false;
            btnStatut.Enabled = false;
            btnArchiver.Enabled = false;
            btnArchiver.Text = "Archiver";
        }
        private void grilleReparations_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleReparations.SelectedRows.Count == 0)
            {
                return;
            }
            selection = grilleReparations.SelectedRows[0].DataBoundItem as Reparation;
            if (selection == null)
            {
                return;
            }
            lblSelection.Text = selection.Numero + " · " + selection.Etat;
            txtSymptomes.Text = selection.Symptomes;
            txtDiagnostic.Text = selection.Diagnostic;
            cboVehicule.Enabled = false;
            btnCreer.Enabled = false;
            txtSymptomes.ReadOnly = true;
            if (session.EstGarage)
            {
                cboVehicule.SelectedValue = selection.IdVehicule;
                cboMecanicien.SelectedValue = selection.IdMecanicien ?? 0;
            }
            else
            {
                cboMecanicien.DataSource = new[] { new Mecanicien { Prenom = selection.Mecanicien, Nom = "" } };
            }
            bool modifiable = session.EstGarage && selection.Actif && !selection.EstCloturee && selection.Statut != "Prêt";
            btnDiagnostic.Enabled = modifiable;
            txtDiagnostic.ReadOnly = !modifiable;
            bool lignesModifiables = modifiable && (selection.Statut == "Reçu" || selection.Statut == "Diagnostic");
            btnAjouterLigne.Enabled = lignesModifiables;
            btnRetirerLigne.Enabled = lignesModifiables;
            btnStatut.Enabled = modifiable || (session.EstGarage && selection.Actif && selection.Statut == "Prêt");
            btnArchiver.Enabled = session.EstGarage && selection.EstCloturee;
            btnArchiver.Text = selection.Actif ? "Archiver" : "Restaurer";
            Faire(ChargerDetails, "Dossier et historique chargés.");
        }
        private void ChargerDetails()
        {
            var lignes = controller.Lignes(selection.IdReparation);
            grilleLignes.DataSource = new BindingList<ReparationLigne>(lignes);
            grilleJournal.DataSource = new BindingList<JournalReparation>(controller.Historique(selection.IdReparation));
            lblTotal.Text = "Total des lignes HT : " + lignes.Sum(ligne => ligne.Montant).ToString("N3") + " TND";
        }
        private void btnCreer_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                if (!(cboVehicule.SelectedValue is int))
                {
                    throw new ArgumentException("Choisissez un véhicule.");
                }
                int id = controller.Creer((int)cboVehicule.SelectedValue, txtSymptomes.Text);
                selection = new Reparation { IdReparation = id };
                Charger();
            }, "Réception enregistrée. Affectez un mécanicien et préparez le diagnostic.");
        }
        private void btnDiagnostic_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            Faire(() =>
            {
                int idMecanicien = cboMecanicien.SelectedValue is int ? (int)cboMecanicien.SelectedValue : 0;
                controller.EnregistrerDiagnostic(selection.IdReparation, idMecanicien == 0 ? (int?)null : idMecanicien, txtDiagnostic.Text);
                Charger();
            }, "Diagnostic et affectation enregistrés.");
        }
        private void cboPiece_SelectedIndexChanged(object sender, EventArgs e)
        {
            var piece = cboPiece.SelectedItem as Piece;
            bool mainOeuvre = piece == null || piece.IdPiece == 0;
            txtDesignation.ReadOnly = !mainOeuvre;
            numPrix.Enabled = mainOeuvre;
            numQuantite.DecimalPlaces = mainOeuvre ? 3 : 0;
            numQuantite.Value = 1;
            if (!mainOeuvre)
            {
                txtDesignation.Text = piece.Designation;
                numPrix.Value = piece.PrixVente;
            }
            else
            {
                txtDesignation.Clear();
                numPrix.Value = 0;
            }
        }
        private void btnAjouterLigne_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            Faire(() =>
            {
                var piece = cboPiece.SelectedItem as Piece;
                controller.AjouterLigne(selection.IdReparation, piece == null || piece.IdPiece == 0 ? (int?)null : piece.IdPiece,
                    txtDesignation.Text, numQuantite.Value, numPrix.Value);
                Charger();
            }, "Ligne ajoutée ; le stock des pièces est réservé.");
        }
        private void btnRetirerLigne_Click(object sender, EventArgs e)
        {
            var ligne = grilleLignes.CurrentRow == null ? null : grilleLignes.CurrentRow.DataBoundItem as ReparationLigne;
            if (selection == null || ligne == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Retirer cette ligne ? Les pièces réservées seront remises dans le stock disponible."))
            {
                return;
            }
            Faire(() => { controller.RetirerLigne(selection.IdReparation, ligne.IdLigne); Charger(); }, "Ligne retirée et mouvement conservé dans l’historique.");
        }
        private async void btnStatut_Click(object sender, EventArgs e)
        {
            if (selection == null || cboStatut.SelectedItem == null)
            {
                return;
            }
            string statut = cboStatut.Text;
            if (!ActionsPage.Confirmer(this, "Passer " + selection.Numero + " au statut « " + statut + " » ?" + (statut == "Annulé" ? " Les pièces seront restituées au stock." : "")))
            {
                return;
            }
            int reparation = selection.IdReparation;
            bool modifie = false;
            Faire(() => { controller.ChangerStatut(reparation, statut); modifie = true; Charger(); }, "Avancement du dossier mis à jour.");
            if (modifie && statut == "Prêt")
            {
                try
                {
                    string bilan = await new ServiceNotifications().EnvoyerVehiculePretAsync(session.IdUtilisateur, reparation);
                    if (!IsDisposed)
                    {
                        lblEtat.Text = "Véhicule prêt. " + bilan;
                    }
                }
                catch (Exception) { if (!IsDisposed) { lblEtat.Text = "Véhicule prêt. Envoi non terminé : consultez Notifications."; } }
            }
        }
        private void btnArchiver_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, (selection.Actif ? "Archiver " : "Restaurer ") + selection.Numero + " ? Le dossier et ses documents seront conservés."))
            {
                return;
            }
            Faire(() => { controller.Archiver(selection.IdReparation, !selection.Actif); Charger(); }, "État du dossier mis à jour.");
        }
        private void btnDevis_Click(object sender, EventArgs e)
        {
            var navigation = NavigationDemandee;
            if (navigation != null)
            {
                navigation(this, new NavigationPageEventArgs("devis"));
            }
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
