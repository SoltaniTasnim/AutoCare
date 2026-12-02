using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using AutoCare.Models;
using AutoCare.DAL;
using AutoCare.UI.Presentation;
namespace AutoCare.UI.Views
{
    public partial class TableauBordView : UserControl, IPageAutoCare, IPageNavigation
    {
        private readonly SessionUtilisateur session;
        public event EventHandler<NavigationPageEventArgs> NavigationDemandee;
        public TableauBordView() : this(null, false) { }
        public TableauBordView(SessionUtilisateur s, bool seulementVehicules = false)
        {
            session = s;
            InitializeComponent();
            AutoCare.UI.Presentation.StyleApplication.Appliquer(this);
            if (s != null && !s.EstGarage)
            {
                lblTitre.Text = seulementVehicules ? "Mes véhicules" : "Mon espace client";
                btnClients.Visible = false;
                titreClients.Text = "MON COMPTE";
                detailClients.Text = "Accès personnel";
                btnVehicules.Text = "Mes véhicules";
                btnRendezVous.Text = "Mes rendez-vous";
            }
        }
        public void Actualiser()
        {
            if (session == null)
                return;
            var dao = new CompteDao();
            var actuel = dao.ChargerSession(session.IdUtilisateur);
            var v = dao.VehiculesAutorises(actuel.IdUtilisateur);
            var rdv = new RendezVousDao().Lister(actuel.IdUtilisateur);
            valeurClients.Text = actuel.EstGarage ? new ClientDao().Lister().Count.ToString() : "Actif";
            valeurVehicules.Text = v.Count.ToString();
            valeurRdv.Text = rdv.Count(x => x.DateDebut > DateTime.Now && (x.Statut == "Demandé" || x.Statut == "Confirmé")).ToString();
            grilleRecents.DataSource = new BindingList<Vehicule>(v.Take(20).ToList());
            grilleRecents.ClearSelection();
            lblVide.Visible = v.Count == 0;
            if (lblVide.Visible)
                lblVide.BringToFront();
            lblEtat.Text = "Données actualisées à " + DateTime.Now.ToString("HH:mm") + ".";
        }
        private void Naviguer(string module)
        {
            var h = NavigationDemandee;
            if (h != null)
                h(this, new NavigationPageEventArgs(module));
        }
        private void btnClients_Click(object sender, EventArgs e)
        {
            Naviguer("clients");
        }
        private void btnVehicules_Click(object sender, EventArgs e)
        {
            Naviguer("vehicules");
        }
        private void btnRendezVous_Click(object sender, EventArgs e)
        {
            Naviguer("rdv");
        }
    }
}
