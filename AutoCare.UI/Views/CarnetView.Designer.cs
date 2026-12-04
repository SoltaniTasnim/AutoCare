namespace AutoCare.UI.Views
{
    partial class CarnetView
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

#region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.page = new System.Windows.Forms.TableLayoutPanel();
            this.entete = new System.Windows.Forms.TableLayoutPanel();
            this.lblRubrique = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblEtat = new System.Windows.Forms.Label();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.btnPhotos = new System.Windows.Forms.Button();
            this.contenu = new System.Windows.Forms.TableLayoutPanel();
            this.zoneEdition = new System.Windows.Forms.Panel();
            this.edition = new System.Windows.Forms.TableLayoutPanel();
            this.cboDossierLabel = new System.Windows.Forms.Label();
            this.cboDossier = new System.Windows.Forms.ComboBox();
            this.numKmLabel = new System.Windows.Forms.Label();
            this.numKm = new System.Windows.Forms.NumericUpDown();
            this.btnKm = new System.Windows.Forms.Button();
            this.detailsLabel = new System.Windows.Forms.Label();
            this.details = new System.Windows.Forms.TextBox();
            this.grille = new System.Windows.Forms.DataGridView();
            this.page.SuspendLayout();
            this.entete.SuspendLayout();
            this.actions.SuspendLayout();
            this.contenu.SuspendLayout();
            this.zoneEdition.SuspendLayout();
            this.edition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.SuspendLayout();
            // 
            // page
            // 
            this.page.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.page.ColumnCount = 1;
            this.page.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.Controls.Add(this.entete, 0, 0);
            this.page.Controls.Add(this.lblEtat, 0, 3);
            this.page.Controls.Add(this.actions, 0, 1);
            this.page.Controls.Add(this.contenu, 0, 2);
            this.page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.page.Location = new System.Drawing.Point(0, 0);
            this.page.Margin = new System.Windows.Forms.Padding(0);
            this.page.MinimumSize = new System.Drawing.Size(790, 640);
            this.page.Name = "page";
            this.page.Padding = new System.Windows.Forms.Padding(24);
            this.page.RowCount = 4;
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.page.Size = new System.Drawing.Size(1080, 800);
            this.page.TabIndex = 0;
            // 
            // entete
            // 
            this.entete.ColumnCount = 1;
            this.entete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.entete.Controls.Add(this.lblRubrique, 0, 0);
            this.entete.Controls.Add(this.lblTitre, 0, 1);
            this.entete.Controls.Add(this.lblSousTitre, 0, 2);
            this.entete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entete.Location = new System.Drawing.Point(24, 24);
            this.entete.Margin = new System.Windows.Forms.Padding(0);
            this.entete.Name = "entete";
            this.entete.RowCount = 3;
            this.entete.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.entete.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.entete.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.entete.Size = new System.Drawing.Size(1032, 92);
            this.entete.TabIndex = 0;
            // 
            // lblRubrique
            // 
            this.lblRubrique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRubrique.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRubrique.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblRubrique.Location = new System.Drawing.Point(3, 0);
            this.lblRubrique.Name = "lblRubrique";
            this.lblRubrique.Size = new System.Drawing.Size(1026, 19);
            this.lblRubrique.TabIndex = 0;
            this.lblRubrique.Text = "AUTOCARE / ESPACE DE GESTION";
            this.lblRubrique.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTitre
            // 
            this.lblTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.lblTitre.Location = new System.Drawing.Point(3, 19);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(1026, 42);
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Carnet d’entretien";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblSousTitre.Location = new System.Drawing.Point(3, 61);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(1026, 31);
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Historique par véhicule · kilométrages relevés · interventions et pièces remplacé" +
    "es";
            this.lblSousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEtat
            // 
            this.lblEtat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEtat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblEtat.Location = new System.Drawing.Point(27, 742);
            this.lblEtat.Name = "lblEtat";
            this.lblEtat.Size = new System.Drawing.Size(1026, 34);
            this.lblEtat.TabIndex = 1;
            this.lblEtat.Text = "Prêt.";
            this.lblEtat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // actions
            // 
            this.actions.AutoSize = true;
            this.actions.Controls.Add(this.btnActualiser);
            this.actions.Controls.Add(this.btnPhotos);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(24, 116);
            this.actions.Margin = new System.Windows.Forms.Padding(0);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(1032, 60);
            this.actions.TabIndex = 2;
            // 
            // btnActualiser
            // 
            this.btnActualiser.AutoSize = true;
            this.btnActualiser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnActualiser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnActualiser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualiser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnActualiser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnActualiser.Location = new System.Drawing.Point(3, 3);
            this.btnActualiser.MinimumSize = new System.Drawing.Size(100, 38);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Padding = new System.Windows.Forms.Padding(5);
            this.btnActualiser.Size = new System.Drawing.Size(130, 45);
            this.btnActualiser.TabIndex = 0;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = false;
            // 
            // btnPhotos
            // 
            this.btnPhotos.AutoSize = true;
            this.btnPhotos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPhotos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnPhotos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhotos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPhotos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnPhotos.Location = new System.Drawing.Point(139, 3);
            this.btnPhotos.MinimumSize = new System.Drawing.Size(100, 38);
            this.btnPhotos.Name = "btnPhotos";
            this.btnPhotos.Padding = new System.Windows.Forms.Padding(5);
            this.btnPhotos.Size = new System.Drawing.Size(168, 45);
            this.btnPhotos.TabIndex = 1;
            this.btnPhotos.Text = "Photos du dossier";
            this.btnPhotos.UseVisualStyleBackColor = false;
            // 
            // contenu
            // 
            this.contenu.ColumnCount = 2;
            this.contenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 324F));
            this.contenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contenu.Controls.Add(this.zoneEdition, 0, 0);
            this.contenu.Controls.Add(this.grille, 1, 0);
            this.contenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contenu.Location = new System.Drawing.Point(24, 176);
            this.contenu.Margin = new System.Windows.Forms.Padding(0);
            this.contenu.Name = "contenu";
            this.contenu.RowCount = 1;
            this.contenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contenu.Size = new System.Drawing.Size(1032, 566);
            this.contenu.TabIndex = 3;
            // 
            // zoneEdition
            // 
            this.zoneEdition.AutoScroll = true;
            this.zoneEdition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.zoneEdition.Controls.Add(this.edition);
            this.zoneEdition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoneEdition.Location = new System.Drawing.Point(0, 0);
            this.zoneEdition.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.zoneEdition.Name = "zoneEdition";
            this.zoneEdition.Padding = new System.Windows.Forms.Padding(18);
            this.zoneEdition.Size = new System.Drawing.Size(308, 566);
            this.zoneEdition.TabIndex = 0;
            // 
            // edition
            // 
            this.edition.ColumnCount = 1;
            this.edition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.edition.Controls.Add(this.cboDossierLabel, 0, 0);
            this.edition.Controls.Add(this.cboDossier, 0, 1);
            this.edition.Controls.Add(this.numKmLabel, 0, 2);
            this.edition.Controls.Add(this.numKm, 0, 3);
            this.edition.Controls.Add(this.btnKm, 0, 4);
            this.edition.Controls.Add(this.detailsLabel, 0, 5);
            this.edition.Controls.Add(this.details, 0, 6);
            this.edition.Dock = System.Windows.Forms.DockStyle.Top;
            this.edition.Location = new System.Drawing.Point(18, 18);
            this.edition.Margin = new System.Windows.Forms.Padding(0);
            this.edition.Name = "edition";
            this.edition.RowCount = 7;
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.edition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.edition.Size = new System.Drawing.Size(272, 477);
            this.edition.TabIndex = 0;
            // 
            // cboDossierLabel
            // 
            this.cboDossierLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboDossierLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboDossierLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.cboDossierLabel.Location = new System.Drawing.Point(3, 0);
            this.cboDossierLabel.Name = "cboDossierLabel";
            this.cboDossierLabel.Size = new System.Drawing.Size(266, 27);
            this.cboDossierLabel.TabIndex = 0;
            this.cboDossierLabel.Text = "Véhicule / dossier";
            this.cboDossierLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboDossier
            // 
            this.cboDossier.DisplayMember = "Libelle";
            this.cboDossier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboDossier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDossier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboDossier.Location = new System.Drawing.Point(3, 30);
            this.cboDossier.MaximumSize = new System.Drawing.Size(380, 0);
            this.cboDossier.Name = "cboDossier";
            this.cboDossier.Size = new System.Drawing.Size(266, 31);
            this.cboDossier.TabIndex = 1;
            this.cboDossier.ValueMember = "IdReparation";
            // 
            // numKmLabel
            // 
            this.numKmLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numKmLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numKmLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.numKmLabel.Location = new System.Drawing.Point(3, 69);
            this.numKmLabel.Name = "numKmLabel";
            this.numKmLabel.Size = new System.Drawing.Size(266, 27);
            this.numKmLabel.TabIndex = 2;
            this.numKmLabel.Text = "Compteur à la réception (km)";
            this.numKmLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numKm
            // 
            this.numKm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numKm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numKm.Location = new System.Drawing.Point(3, 99);
            this.numKm.Maximum = new decimal(new int[] {
            5000000,
            0,
            0,
            0});
            this.numKm.MaximumSize = new System.Drawing.Size(380, 0);
            this.numKm.Name = "numKm";
            this.numKm.Size = new System.Drawing.Size(266, 30);
            this.numKm.TabIndex = 3;
            this.numKm.ThousandsSeparator = true;
            // 
            // btnKm
            // 
            this.btnKm.AutoSize = true;
            this.btnKm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(119)))), ((int)(((byte)(98)))));
            this.btnKm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnKm.FlatAppearance.BorderSize = 0;
            this.btnKm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnKm.Location = new System.Drawing.Point(3, 141);
            this.btnKm.MinimumSize = new System.Drawing.Size(100, 38);
            this.btnKm.Name = "btnKm";
            this.btnKm.Padding = new System.Windows.Forms.Padding(5);
            this.btnKm.Size = new System.Drawing.Size(220, 43);
            this.btnKm.TabIndex = 4;
            this.btnKm.Text = "Enregistrer le compteur";
            this.btnKm.UseVisualStyleBackColor = false;
            // 
            // detailsLabel
            // 
            this.detailsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.detailsLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.detailsLabel.Location = new System.Drawing.Point(3, 190);
            this.detailsLabel.Name = "detailsLabel";
            this.detailsLabel.Size = new System.Drawing.Size(266, 27);
            this.detailsLabel.TabIndex = 5;
            this.detailsLabel.Text = "Intervention sélectionnée";
            this.detailsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // details
            // 
            this.details.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.details.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.details.Location = new System.Drawing.Point(3, 220);
            this.details.MaximumSize = new System.Drawing.Size(380, 2000);
            this.details.MaxLength = 200;
            this.details.Multiline = true;
            this.details.Name = "details";
            this.details.ReadOnly = true;
            this.details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.details.Size = new System.Drawing.Size(266, 254);
            this.details.TabIndex = 6;
            // 
            // grille
            // 
            this.grille.AllowUserToAddRows = false;
            this.grille.AllowUserToDeleteRows = false;
            this.grille.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grille.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grille.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grille.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grille.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grille.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.grille.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grille.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(119)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grille.DefaultCellStyle = dataGridViewCellStyle3;
            this.grille.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grille.EnableHeadersVisualStyles = false;
            this.grille.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.grille.Location = new System.Drawing.Point(327, 3);
            this.grille.MultiSelect = false;
            this.grille.Name = "grille";
            this.grille.ReadOnly = true;
            this.grille.RowHeadersVisible = false;
            this.grille.RowHeadersWidth = 51;
            this.grille.RowTemplate.Height = 38;
            this.grille.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grille.Size = new System.Drawing.Size(702, 560);
            this.grille.TabIndex = 1;
            // 
            // CarnetView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.page);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "CarnetView";
            this.Size = new System.Drawing.Size(1080, 800);
            this.page.ResumeLayout(false);
            this.page.PerformLayout();
            this.entete.ResumeLayout(false);
            this.actions.ResumeLayout(false);
            this.actions.PerformLayout();
            this.contenu.ResumeLayout(false);
            this.zoneEdition.ResumeLayout(false);
            this.edition.ResumeLayout(false);
            this.edition.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.ResumeLayout(false);

        }

#endregion
        private System.Windows.Forms.TableLayoutPanel page;
        private System.Windows.Forms.TableLayoutPanel entete;
        private System.Windows.Forms.Label lblRubrique;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Label lblEtat;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.TableLayoutPanel contenu;
        private System.Windows.Forms.Panel zoneEdition;
        private System.Windows.Forms.TableLayoutPanel edition;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Button btnPhotos;
        private System.Windows.Forms.Label cboDossierLabel;
        private System.Windows.Forms.ComboBox cboDossier;
        private System.Windows.Forms.Label numKmLabel;
        private System.Windows.Forms.NumericUpDown numKm;
        private System.Windows.Forms.Button btnKm;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.TextBox details;
        private System.Windows.Forms.DataGridView grille;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleColNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleColImmatriculation;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleColKilometrage;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleColStatut;
    }
}
