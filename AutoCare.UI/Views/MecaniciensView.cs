using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.UI.Controllers;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class MecaniciensView : UserControl, IPageAutoCare
    {
        private readonly MecanicienController controller;
        private Mecanicien selection;
        private bool chargement;
        public MecaniciensView() : this(null) { }
        public MecaniciensView(SessionUtilisateur session)
        {
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            if (session != null)
            {
                controller = new MecanicienController(session.IdUtilisateur);
            }
        }
        public void Actualiser()
        {
            if (controller != null)
            {
                Faire(Charger, "Liste des mécaniciens actualisée.");
            }
        }
        private void Faire(Action action, string message)
        {
            ActionsPage.Executer(this, lblEtat, action, message);
        }
        private void Charger()
        {
            chargement = true;
            try
            {
                grilleMecaniciens.DataSource = new BindingList<Mecanicien>(controller.Lister(txtRecherche.Text, chkArchives.Checked));
                Nouveau();
            }
            finally { chargement = false; }
        }
        private void Nouveau()
        {
            selection = null;
            grilleMecaniciens.ClearSelection();
            txtNom.Clear();
            txtPrenom.Clear();
            txtTelephone.Clear();
            txtSpecialite.Clear();
            lblSelection.Text = "Nouveau mécanicien";
            LectureSeule(false);
            btnArchiver.Enabled = false;
            btnArchiver.Text = "Archiver";
        }
        private void LectureSeule(bool valeur)
        {
            foreach (var champ in new[] { txtNom, txtPrenom, txtTelephone, txtSpecialite })
            {
                champ.ReadOnly = valeur;
            }
            btnEnregistrer.Enabled = !valeur;
        }
        private void grilleMecaniciens_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || grilleMecaniciens.SelectedRows.Count == 0)
            {
                return;
            }
            selection = grilleMecaniciens.SelectedRows[0].DataBoundItem as Mecanicien;
            if (selection == null)
            {
                return;
            }
            txtNom.Text = selection.Nom;
            txtPrenom.Text = selection.Prenom;
            txtTelephone.Text = selection.Telephone;
            txtSpecialite.Text = selection.Specialite;
            lblSelection.Text = selection.NomComplet;
            LectureSeule(!selection.Actif);
            btnArchiver.Enabled = true;
            btnArchiver.Text = selection.Actif ? "Archiver" : "Restaurer";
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
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            Faire(() =>
            {
                controller.Enregistrer(new Mecanicien
                {
                    IdMecanicien = selection == null ? 0 : selection.IdMecanicien,
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Telephone = txtTelephone.Text,
                    Specialite = txtSpecialite.Text
                });
                Charger();
            }, "Fiche mécanicien enregistrée.");
        }
        private void btnArchiver_Click(object sender, EventArgs e)
        {
            if (selection == null)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, (selection.Actif ? "Archiver " : "Restaurer ") + selection.NomComplet + " ? Les dossiers et l’historique seront conservés."))
            {
                return;
            }
            Faire(() => { controller.Archiver(selection.IdMecanicien, !selection.Actif); Charger(); }, "État du mécanicien mis à jour.");
        }
    }
}
