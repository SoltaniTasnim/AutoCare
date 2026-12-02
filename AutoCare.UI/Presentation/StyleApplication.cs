using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutoCare.UI.Presentation
{
    internal static class StyleApplication
    {
        public static readonly Color Accent = Color.FromArgb(18, 119, 98);
        public static readonly Color Encre = Color.FromArgb(25, 44, 52);
        public static readonly Color Fond = Color.FromArgb(243, 246, 250);
        public static void BoutonPrincipal(Button bouton)
        {
            bouton.BackColor = bouton.Enabled ? Accent : Color.FromArgb(239, 244, 243);
            bouton.ForeColor = bouton.Enabled ? Color.White : Color.FromArgb(103, 120, 127);
        }

        public static void Appliquer(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                var texte = c as TextBox;
                var choix = c as ComboBox;
                var grille = c as DataGridView;
                var bouton = c as Button;
                if (texte != null && !(parent is UpDownBase))
                {
                    int largeur = texte.Multiline ? 620 : texte.Name.IndexOf("Recherche", StringComparison.OrdinalIgnoreCase) >= 0 ? 480 : 380;
                    texte.AutoSize = !texte.Multiline;
                    texte.MaximumSize = new Size(largeur, texte.Multiline ? 2000 : 80);
                    texte.BackColor = texte.ReadOnly ? Color.FromArgb(246, 248, 250) : Color.White;
                    texte.ForeColor = Encre;
                    texte.BorderStyle = BorderStyle.FixedSingle;
                    texte.Margin = new Padding(3, 4, 12, 6);
                }

                if (choix != null)
                    choix.MaximumSize = new Size(560, 80);
                if (bouton != null)
                {
                    bouton.Cursor = Cursors.Hand;
                    bouton.FlatStyle = FlatStyle.Flat;
                    bouton.FlatAppearance.MouseOverBackColor = bouton.ForeColor == Color.White ? Color.FromArgb(23, 135, 112) : Color.FromArgb(233, 243, 240);
                    bouton.FlatAppearance.BorderColor = Color.FromArgb(216, 225, 230);
                }

                if (grille != null)
                {
                    grille.BackgroundColor = Color.White;
                    grille.BorderStyle = BorderStyle.None;
                    grille.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grille.GridColor = Color.FromArgb(234, 239, 243);
                    grille.EnableHeadersVisualStyles = false;
                    grille.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 244, 248);
                    grille.ColumnHeadersDefaultCellStyle.ForeColor = Encre;
                    grille.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    grille.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 241, 234);
                    grille.DefaultCellStyle.SelectionForeColor = Encre;
                    grille.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 252);
                    grille.RowHeadersVisible = false;
                }

                Appliquer(c);
            }
        }
    }
}
