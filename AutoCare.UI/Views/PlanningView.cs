using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.DAL;
using AutoCare.Models;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class PlanningView : UserControl, IPageAutoCare
    {
        private readonly SessionUtilisateur session;
        private bool chargement = true;
        public PlanningView() : this(null) { }
        public PlanningView(SessionUtilisateur utilisateur)
        {
            session = utilisateur;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            ActionsPage.ConfigurerBoutons(this);
            dateDebut.Value = DateTime.Today.AddDays(1).AddHours(8.5);
            dateFin.Value = DateTime.Today.AddDays(1).AddHours(12.5);
            dateAgenda.Value = DateTime.Today.AddDays(1);
            chargement = false;
        }
        private int? MecanicienChoisi()
        {
            return cboMecanicien.SelectedValue is int ? (int?)cboMecanicien.SelectedValue : null;
        }
        public void Actualiser()
        {
            if (session == null)
            {
                return;
            }
            ActionsPage.Executer(this, lblEtat, () =>
            {
                int? mecanicien = MecanicienChoisi();
                chargement = true;
                try
                {
                    cboMecanicien.DataSource = new PlanningDao().Mecaniciens(session.IdUtilisateur);
                    if (mecanicien.HasValue)
                    {
                        cboMecanicien.SelectedValue = mecanicien.Value;
                    }
                }
                finally { chargement = false; }
                ChargerAgenda();
            }, "Planning actualisé. Les indisponibilités bloquent les confirmations sur leur période.");
        }
        private void ChargerAgenda()
        {
            int? mecanicien = MecanicienChoisi();
            grilleIndisponibilites.DataSource = new BindingList<IndisponibiliteMecanicien>(new PlanningDao().Indisponibilites(session.IdUtilisateur, mecanicien, chkArchives.Checked));
            grilleAgenda.DataSource = new BindingList<RendezVous>(new RendezVousDao().Lister(session.IdUtilisateur).Where(rdv => rdv.DateDebut.Date == dateAgenda.Value.Date && (!mecanicien.HasValue || rdv.IdMecanicien == mecanicien)).ToList());
            grilleCreneaux.DataSource = new BindingList<CreneauPlanning>(new RendezVousDao().Disponibles(session.IdUtilisateur, dateAgenda.Value.Date, mecanicien));
            btnAjouter.Enabled = mecanicien.HasValue;
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            ActionsPage.Executer(this, lblEtat, () =>
            {
                int? mecanicien = MecanicienChoisi();
                if (!mecanicien.HasValue)
                {
                    throw new ArgumentException("Choisissez un mécanicien.");
                }
                new PlanningDao().AjouterIndisponibilite(session.IdUtilisateur, mecanicien.Value, dateDebut.Value, dateFin.Value, txtMotif.Text);
                ChargerAgenda();
            }, "Indisponibilité enregistrée.");
        }
        private void btnRetirer_Click(object sender, EventArgs e)
        {
            var choix = grilleIndisponibilites.CurrentRow == null ? null : grilleIndisponibilites.CurrentRow.DataBoundItem as IndisponibiliteMecanicien;
            if (choix == null || !choix.Actif)
            {
                return;
            }
            if (!ActionsPage.Confirmer(this, "Retirer cette indisponibilité ? Elle restera dans l’historique."))
            {
                return;
            }
            ActionsPage.Executer(this, lblEtat, () => { new PlanningDao().RetirerIndisponibilite(session.IdUtilisateur, choix.IdIndisponibilite); ChargerAgenda(); }, "Indisponibilité retirée.");
        }
        private void FiltreChange(object sender, EventArgs e)
        {
            if (!chargement && session != null)
            {
                ActionsPage.Executer(this, lblEtat, ChargerAgenda, "Planning filtré.");
            }
        }
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }
    }
}
