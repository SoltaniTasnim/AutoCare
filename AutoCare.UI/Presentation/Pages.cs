using System;
using AutoCare.Models;
namespace AutoCare.UI.Presentation
{
    public interface IPageAutoCare
    {
        void Actualiser();
    }
    public interface IPageNavigation
    {
        event EventHandler<NavigationPageEventArgs> NavigationDemandee;
    }
    public class NavigationPageEventArgs : EventArgs
    {
        public string Module
        {
            get; private set;
        }
        public int? IdClient
        {
            get; private set;
        }
        public int? IdReparation
        {
            get; private set;
        }
        public NavigationPageEventArgs(string module, int? client = null, int? reparation = null)
        {
            Module = module;
            IdClient = client;
            IdReparation = reparation;
        }
    }
    public class ConnexionEventArgs : EventArgs
    {
        public SessionUtilisateur Session
        {
            get; private set;
        }
        public ConnexionEventArgs(SessionUtilisateur s)
        {
            Session = s;
        }
    }
    internal class ChoixClient
    {
        public int Id
        {
            get; set;
        }
        public string Libelle
        {
            get; set;
        }
    }
}
