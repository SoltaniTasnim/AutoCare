using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
namespace AutoCare.UI.Presentation
{
    internal static class ActionsPage
    {
        public static void Executer(Control page, Label etat, Action action, string succes)
        {
            try
            {
                page.UseWaitCursor = true;
                action();
                etat.ForeColor = Color.FromArgb(18, 119, 98);
                etat.Text = succes;
            }
            catch (Exception erreur)
            {
                var erreurSql = erreur as SqlException;
                string message = erreurSql == null ? erreur.Message : erreurSql.Number == 50001 ? erreurSql.Message :
                    (erreurSql.Number == 2601 || erreurSql.Number == 2627) ? "Cette référence existe déjà. Choisissez une référence unique." :
                    erreurSql.Number == 1205 ? "Une autre opération a modifié ce dossier. Actualisez puis réessayez." : MessagesSql.Lire(erreurSql);
                etat.ForeColor = Color.Firebrick;
                etat.Text = "Opération non effectuée.";
                MessageBox.Show(page, message, "AutoCare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { page.UseWaitCursor = false; }
        }
        public static void ConfigurerBoutons(Control parent)
        {
            if (parent is UserControl) StyleApplication.Appliquer(parent);
            foreach (Control controle in parent.Controls)
            {
                var bouton = controle as Button;
                if (bouton != null && bouton.BackColor == Color.FromArgb(18, 119, 98))
                {
                    bouton.EnabledChanged += (sender, evenement) => StyleApplication.BoutonPrincipal(bouton);
                    StyleApplication.BoutonPrincipal(bouton);
                }
                ConfigurerBoutons(controle);
            }
        }
        public static bool Confirmer(Control page, string message)
        {
            return MessageBox.Show(page, message, "AutoCare · Confirmation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
