using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AutoCare.Models;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
namespace AutoCare.UI.Services
{
    /// <summary>
    /// Génération locale des devis et factures PDF : aucune imprimante, aucun navigateur et aucun accès réseau.
    /// Les montants proviennent des documents émis et des règlements conservés en base.
    /// </summary>
    public static class DocumentsPdf
    {
        private static readonly Color Vert = Color.FromRgb(18, 119, 98);
        private static readonly Color Encre = Color.FromRgb(25, 44, 52);
        private static readonly Color Gris = Color.FromRgb(103, 120, 127);
        private static readonly Color Fond = Color.FromRgb(244, 247, 247);
        private static readonly Color Bordure = Color.FromRgb(224, 232, 231);
        private static readonly CultureInfo Francais = CultureInfo.GetCultureInfo("fr-TN");

        private static string Texte(string valeur)
        {
            valeur = Regex.Replace(valeur ?? "", @"[\x00-\x08\x0B\x0C\x0E-\x1F]", " ");
            return valeur.Replace('\u2010', '-').Replace('\u2011', '-').Replace('\u2013', '-').Replace('\u2014', '-');
        }
        private static string Montant(decimal valeur)
        {
            return valeur.ToString("N3", Francais);
        }
        private static void ConfigurerStyles(Document pdf)
        {
            var normal = pdf.Styles[StyleNames.Normal];
            normal.Font.Name = "Segoe UI";
            normal.Font.Size = Unit.FromPoint(9);
            normal.Font.Color = Encre;
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(4);
            normal.ParagraphFormat.KeepWithNext = false;
            var titre = pdf.Styles[StyleNames.Heading1];
            titre.Font.Size = Unit.FromPoint(23);
            titre.Font.Bold = true;
            titre.Font.Color = Encre;
            titre.ParagraphFormat.SpaceAfter = Unit.FromPoint(4);
            titre.ParagraphFormat.KeepWithNext = true;
            var sousTitre = pdf.Styles[StyleNames.Heading2];
            sousTitre.Font.Size = Unit.FromPoint(10);
            sousTitre.Font.Bold = true;
            sousTitre.Font.Color = Vert;
            sousTitre.ParagraphFormat.SpaceBefore = Unit.FromPoint(13);
            sousTitre.ParagraphFormat.SpaceAfter = Unit.FromPoint(7);
            sousTitre.ParagraphFormat.KeepWithNext = true;
        }
        private static void AjouterEnteteEtPied(Section section, DocumentAtelier document)
        {
            var entete = section.Headers.Primary.AddTable();
            entete.Borders.Visible = false;
            entete.Rows.LeftIndent = Unit.Zero;
            entete.AddColumn(Unit.FromCentimeter(9));
            entete.AddColumn(Unit.FromCentimeter(8.4));
            var ligne = entete.AddRow();
            var marque = ligne[0].AddParagraph("AutoCare");
            marque.Format.Font.Size = Unit.FromPoint(21);
            marque.Format.Font.Bold = true;
            marque.Format.Font.Color = Vert;
            var reference = ligne[1].AddParagraph(Texte(document.Numero));
            reference.Format.Alignment = ParagraphAlignment.Right;
            reference.Format.Font.Size = Unit.FromPoint(10);
            reference.Format.Font.Color = Gris;
            ligne.VerticalAlignment = VerticalAlignment.Center;
            var pied = section.Footers.Primary.AddParagraph();
            pied.Format.Font.Size = Unit.FromPoint(8);
            pied.Format.Font.Color = Gris;
            pied.Format.TabStops.AddTabStop(Unit.FromCentimeter(17.4), MigraDoc.DocumentObjectModel.TabAlignment.Right);
            pied.AddText("AutoCare - " + Texte(document.Numero) + "\tPage ");
            pied.AddPageField();
            pied.AddText(" / ");
            pied.AddNumPagesField();
        }
        private static void AjouterInformations(Section section, DocumentAtelier document, bool facture)
        {
            section.AddParagraph(facture ? "FACTURE" : "DEVIS", StyleNames.Heading1);
            var reference = section.AddParagraph(Texte(document.Numero));
            reference.Format.Font.Size = Unit.FromPoint(11);
            reference.Format.Font.Color = Gris;
            reference.Format.SpaceAfter = Unit.FromPoint(13);
            reference.Format.KeepWithNext = true;
            var informations = section.AddTable();
            informations.Rows.LeftIndent = Unit.Zero;
            informations.Borders.Visible = false;
            informations.Shading.Color = Fond;
            informations.TopPadding = Unit.FromPoint(8);
            informations.BottomPadding = Unit.FromPoint(8);
            informations.LeftPadding = Unit.FromPoint(9);
            informations.RightPadding = Unit.FromPoint(9);
            informations.AddColumn(Unit.FromCentimeter(10));
            informations.AddColumn(Unit.FromCentimeter(7.4));
            var ligne = informations.AddRow();
            var client = ligne[0].AddParagraph("CLIENT");
            client.Format.Font.Size = Unit.FromPoint(8);
            client.Format.Font.Color = Gris;
            var nom = ligne[0].AddParagraph(Texte(document.Client));
            nom.Format.Font.Bold = true;
            nom.Format.Font.Size = Unit.FromPoint(11);
            ligne[0].AddParagraph("Véhicule : " + Texte(document.Immatriculation));
            ligne[1].AddParagraph("Émis le : " + document.DateCreation.ToString("dd/MM/yyyy HH:mm", Francais));
            ligne[1].AddParagraph("Dossier : REP-" + document.IdReparation.ToString("D5"));
            var etat = ligne[1].AddParagraph("Statut : " + Texte(document.Statut));
            etat.Format.Font.Bold = true;
        }
        private static Table CreerTable(Section section, double[] largeurs, string[] titres)
        {
            var table = section.AddTable();
            table.Rows.LeftIndent = Unit.Zero;
            table.Borders.Visible = false;
            table.Borders.Bottom.Visible = true;
            table.Borders.Bottom.Width = Unit.FromPoint(0.4);
            table.Borders.Bottom.Color = Bordure;
            table.LeftPadding = Unit.FromPoint(5);
            table.RightPadding = Unit.FromPoint(5);
            table.TopPadding = Unit.FromPoint(6);
            table.BottomPadding = Unit.FromPoint(6);
            table.Format.Font.Size = Unit.FromPoint(8.5);
            table.Format.SpaceAfter = Unit.Zero;
            foreach (double largeur in largeurs)
            {
                table.AddColumn(Unit.FromCentimeter(largeur));
            }
            var entete = table.AddRow();
            entete.HeadingFormat = true;
            entete.Shading.Color = Encre;
            entete.Format.Font.Color = Colors.White;
            entete.Format.Font.Bold = true;
            entete.VerticalAlignment = VerticalAlignment.Center;
            for (int index = 0; index < titres.Length; index++)
            {
                entete[index].AddParagraph(titres[index]);
            }
            return table;
        }
        private static void AjouterPrestations(Section section, IList<DocumentLigne> lignes)
        {
            section.AddParagraph("PRESTATIONS ET PIÈCES", StyleNames.Heading2);
            var table = CreerTable(section, new[] { 2.0, 6.7, 2.0, 3.1, 3.6 },
                new[] { "Type", "Désignation", "Quantité", "Prix HT (TND)", "Montant HT (TND)" });
            for (int colonne = 2; colonne < 5; colonne++)
            {
                table.Columns[colonne].Format.Alignment = ParagraphAlignment.Right;
            }
            for (int index = 0; index < lignes.Count; index++)
            {
                var prestation = lignes[index];
                var ligne = table.AddRow();
                ligne.VerticalAlignment = VerticalAlignment.Center;
                if (index % 2 == 1)
                {
                    ligne.Shading.Color = Fond;
                }
                ligne[0].AddParagraph(Texte(prestation.TypeLigne));
                ligne[1].AddParagraph(Texte(prestation.Designation));
                ligne[2].AddParagraph(Montant(prestation.Quantite));
                ligne[3].AddParagraph(Montant(prestation.PrixUnitaire));
                ligne[4].AddParagraph(Montant(prestation.Montant));
            }
            if (lignes.Count == 0)
            {
                var vide = table.AddRow();
                vide[0].MergeRight = 4;
                vide[0].AddParagraph("Aucune prestation enregistrée.");
            }
        }
        private static void AjouterTotaux(Section section, DocumentAtelier document)
        {
            var titre = section.AddParagraph("RÉCAPITULATIF", StyleNames.Heading2);
            titre.Format.Alignment = ParagraphAlignment.Right;
            var table = section.AddTable();
            table.Rows.Alignment = RowAlignment.Right;
            table.Borders.Visible = false;
            table.AddColumn(Unit.FromCentimeter(6));
            table.AddColumn(Unit.FromCentimeter(4));
            table.Columns[1].Format.Alignment = ParagraphAlignment.Right;
            table.TopPadding = Unit.FromPoint(6);
            table.BottomPadding = Unit.FromPoint(6);
            table.LeftPadding = Unit.FromPoint(8);
            table.RightPadding = Unit.FromPoint(8);
            string[] libelles = { "Total HT", "TVA (" + document.TauxTVA.ToString("0.##", Francais) + " %)", "Total TTC", "Déjà réglé", "Reste à payer" };
            decimal[] montants = { document.TotalHT, document.MontantTVA, document.TotalTTC, document.MontantRegle, document.ResteAPayer };
            for (int index = 0; index < libelles.Length; index++)
            {
                var ligne = table.AddRow();
                ligne.Shading.Color = Fond;
                ligne[0].AddParagraph(libelles[index]);
                ligne[1].AddParagraph(Montant(montants[index]) + " TND");
                if (index == 0)
                {
                    ligne.KeepWith = libelles.Length - 1;
                }
                if (index == 2 || index == 4)
                {
                    ligne.Format.Font.Bold = true;
                    ligne.Format.Font.Size = Unit.FromPoint(10.5);
                }
                if (index == 2)
                {
                    ligne.Shading.Color = Vert;
                    ligne.Format.Font.Color = Colors.White;
                }
            }
            if (document.DateReglement.HasValue)
            {
                var paiement = section.AddParagraph("Règlement intégral enregistré le " + document.DateReglement.Value.ToString("dd/MM/yyyy HH:mm", Francais) + ".");
                paiement.Format.Alignment = ParagraphAlignment.Right;
                paiement.Format.SpaceBefore = Unit.FromPoint(7);
                paiement.Format.Font.Color = Gris;
            }
        }
        private static void AjouterPaiements(Section section, IList<Paiement> paiements)
        {
            if (paiements == null || paiements.Count == 0)
            {
                return;
            }
            section.AddParagraph("HISTORIQUE DES PAIEMENTS", StyleNames.Heading2);
            var table = CreerTable(section, new[] { 2.8, 2.8, 2.1, 6.8, 2.9 },
                new[] { "Date", "Montant (TND)", "Mode", "Référence / motif", "État" });
            table.Columns[1].Format.Alignment = ParagraphAlignment.Right;
            foreach (var paiement in paiements.OrderBy(item => item.DatePaiement).ThenBy(item => item.IdPaiement))
            {
                var ligne = table.AddRow();
                ligne[0].AddParagraph(paiement.DatePaiement.ToString("dd/MM/yyyy HH:mm", Francais));
                ligne[1].AddParagraph(Montant(paiement.Montant));
                ligne[2].AddParagraph(Texte(paiement.Mode));
                string reference = paiement.Reference;
                if (!paiement.Actif && !string.IsNullOrWhiteSpace(paiement.MotifAnnulation))
                {
                    reference = (reference ?? "") + " - " + paiement.MotifAnnulation;
                }
                ligne[3].AddParagraph(Texte(reference));
                ligne[4].AddParagraph(paiement.Etat);
                if (!paiement.Actif)
                {
                    ligne.Format.Font.Color = Gris;
                    ligne.Shading.Color = Fond;
                }
            }
        }
        public static byte[] Generer(DocumentAtelier document, IList<DocumentLigne> lignes, bool facture, IList<Paiement> paiements = null)
        {
            if (document == null)
            {
                throw new ArgumentNullException("document");
            }
            if (lignes == null || lignes.Any(ligne => ligne == null))
            {
                throw new ArgumentException("Les prestations du document sont indisponibles.");
            }
            if (paiements != null && (paiements.Any(paiement => paiement == null) || paiements.Where(paiement => paiement.Actif).Sum(paiement => paiement.Montant) != document.MontantRegle))
            {
                throw new InvalidOperationException("Les paiements ont changé. Actualisez le document avant de l’exporter.");
            }
            var pdf = new Document();
            pdf.Info.Title = (facture ? "Facture " : "Devis ") + Texte(document.Numero);
            pdf.Info.Author = "AutoCare";
            pdf.Info.Subject = "Véhicule " + Texte(document.Immatriculation);
            ConfigurerStyles(pdf);
            var section = pdf.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.Orientation = MigraDoc.DocumentObjectModel.Orientation.Portrait;
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.8);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.8);
            section.PageSetup.TopMargin = Unit.FromCentimeter(2.8);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(1.9);
            section.PageSetup.HeaderDistance = Unit.FromCentimeter(1.0);
            section.PageSetup.FooterDistance = Unit.FromCentimeter(0.9);
            AjouterEnteteEtPied(section, document);
            AjouterInformations(section, document, facture);
            AjouterPrestations(section, lignes);
            AjouterTotaux(section, document);
            AjouterPaiements(section, paiements);
            var note = section.AddParagraph("Tous les montants sont exprimés en dinars tunisiens (TND).");
            note.Format.SpaceBefore = Unit.FromPoint(11);
            note.Format.Font.Size = Unit.FromPoint(8);
            note.Format.Font.Color = Gris;
            var rendu = new PdfDocumentRenderer();
            rendu.Document = pdf;
            try
            {
                rendu.RenderDocument();
                using (var memoire = new MemoryStream())
                {
                    rendu.PdfDocument.Save(memoire, false);
                    return memoire.ToArray();
                }
            }
            finally { if (rendu.PdfDocument != null) { rendu.PdfDocument.Dispose(); } }
        }
        public static void Enregistrer(string chemin, DocumentAtelier document, IList<DocumentLigne> lignes, bool facture, IList<Paiement> paiements = null)
        {
            if (string.IsNullOrWhiteSpace(chemin) || !string.Equals(Path.GetExtension(chemin), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Choisissez un fichier avec l’extension .pdf.");
            }
            byte[] contenu = Generer(document, lignes, facture, paiements);
            chemin = Path.GetFullPath(chemin);
            string temporaire = Path.Combine(Path.GetDirectoryName(chemin), "." + Path.GetFileName(chemin) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var fichier = new FileStream(temporaire, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    fichier.Write(contenu, 0, contenu.Length);
                    fichier.Flush(true);
                }
                if (File.Exists(chemin))
                {
                    File.Replace(temporaire, chemin, null);
                }
                else
                {
                    File.Move(temporaire, chemin);
                }
            }
            finally { if (File.Exists(temporaire)) { File.Delete(temporaire); } }
        }
        public static bool Exporter(IWin32Window parent, DocumentAtelier document, IList<DocumentLigne> lignes, bool facture, IList<Paiement> paiements = null)
        {
            string numero = Regex.Replace(document.Numero ?? "document", @"[^a-zA-Z0-9_-]", "_");
            using (var dialogue = new SaveFileDialog
            {
                Filter = "Document PDF (*.pdf)|*.pdf",
                FileName = numero + ".pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                CheckPathExists = true,
                Title = "Enregistrer le " + (facture ? "PDF de la facture" : "PDF du devis")
            })
            {
                if (dialogue.ShowDialog(parent) != DialogResult.OK)
                {
                    return false;
                }
                Enregistrer(dialogue.FileName, document, lignes, facture, paiements);
                return true;
            }
        }
    }
}
