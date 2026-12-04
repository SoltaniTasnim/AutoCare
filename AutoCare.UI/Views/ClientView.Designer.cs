namespace AutoCare.UI.Views
{
    partial class ClientView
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
            this.outils = new System.Windows.Forms.TableLayoutPanel();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.chkArchives = new System.Windows.Forms.CheckBox();
            this.contenu = new System.Windows.Forms.TableLayoutPanel();
            this.editeur = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelection = new System.Windows.Forms.Label();
            this.zoneChamps = new System.Windows.Forms.Panel();
            this.champs = new System.Windows.Forms.TableLayoutPanel();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnVehiculesClient = new System.Windows.Forms.Button();
            this.liste = new System.Windows.Forms.TableLayoutPanel();
            this.lblListe = new System.Windows.Forms.Label();
            this.lblCompteur = new System.Windows.Forms.Label();
            this.grilleClients = new System.Windows.Forms.DataGridView();
            this.page.SuspendLayout();
            this.entete.SuspendLayout();
            this.outils.SuspendLayout();
            this.contenu.SuspendLayout();
            this.editeur.SuspendLayout();
            this.zoneChamps.SuspendLayout();
            this.champs.SuspendLayout();
            this.actions.SuspendLayout();
            this.liste.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilleClients)).BeginInit();
            this.SuspendLayout();
            // 
            // page
            // 
            this.page.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.page.ColumnCount = 1;
            this.page.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.Controls.Add(this.entete, 0, 0);
            this.page.Controls.Add(this.lblEtat, 0, 3);
            this.page.Controls.Add(this.outils, 0, 1);
            this.page.Controls.Add(this.contenu, 0, 2);
            this.page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.page.Location = new System.Drawing.Point(0, 0);
            this.page.Margin = new System.Windows.Forms.Padding(0);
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
            this.lblTitre.Text = "Les clients de votre garage";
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
            this.lblSousTitre.Text = "Coordonnées, propriétaires et accès à leurs véhicules.";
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
            // outils
            // 
            this.outils.ColumnCount = 4;
            this.outils.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outils.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.outils.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.outils.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.outils.Controls.Add(this.txtRecherche, 0, 0);
            this.outils.Controls.Add(this.btnRechercher, 1, 0);
            this.outils.Controls.Add(this.btnActualiser, 2, 0);
            this.outils.Controls.Add(this.chkArchives, 3, 0);
            this.outils.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outils.Location = new System.Drawing.Point(24, 116);
            this.outils.Margin = new System.Windows.Forms.Padding(0);
            this.outils.Name = "outils";
            this.outils.RowCount = 1;
            this.outils.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outils.Size = new System.Drawing.Size(1032, 60);
            this.outils.TabIndex = 2;
            // 
            // txtRecherche
            // 
            this.txtRecherche.AccessibleName = "Rechercher par nom, téléphone ou email";
            this.txtRecherche.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecherche.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRecherche.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRecherche.Location = new System.Drawing.Point(6, 6);
            this.txtRecherche.Margin = new System.Windows.Forms.Padding(6);
            this.txtRecherche.MaxLength = 150;
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(632, 30);
            this.txtRecherche.TabIndex = 0;
            this.txtRecherche.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRecherche_KeyDown);
            // 
            // btnRechercher
            // 
            this.btnRechercher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnRechercher.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnRechercher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechercher.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRechercher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnRechercher.Location = new System.Drawing.Point(647, 3);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(100, 38);
            this.btnRechercher.TabIndex = 1;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = false;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // btnActualiser
            // 
            this.btnActualiser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnActualiser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnActualiser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualiser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnActualiser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnActualiser.Location = new System.Drawing.Point(755, 3);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(100, 38);
            this.btnActualiser.TabIndex = 2;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = false;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // chkArchives
            // 
            this.chkArchives.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkArchives.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkArchives.Location = new System.Drawing.Point(866, 6);
            this.chkArchives.Margin = new System.Windows.Forms.Padding(6);
            this.chkArchives.Name = "chkArchives";
            this.chkArchives.Size = new System.Drawing.Size(160, 48);
            this.chkArchives.TabIndex = 3;
            this.chkArchives.Text = "Inclure les archives";
            this.chkArchives.CheckedChanged += new System.EventHandler(this.chkArchives_CheckedChanged);
            // 
            // contenu
            // 
            this.contenu.ColumnCount = 2;
            this.contenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 324F));
            this.contenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contenu.Controls.Add(this.editeur, 0, 0);
            this.contenu.Controls.Add(this.liste, 1, 0);
            this.contenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contenu.Location = new System.Drawing.Point(24, 176);
            this.contenu.Margin = new System.Windows.Forms.Padding(0);
            this.contenu.Name = "contenu";
            this.contenu.RowCount = 1;
            this.contenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contenu.Size = new System.Drawing.Size(1032, 566);
            this.contenu.TabIndex = 3;
            // 
            // editeur
            // 
            this.editeur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.editeur.ColumnCount = 1;
            this.editeur.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.editeur.Controls.Add(this.lblSelection, 0, 0);
            this.editeur.Controls.Add(this.zoneChamps, 0, 1);
            this.editeur.Controls.Add(this.actions, 0, 2);
            this.editeur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editeur.Location = new System.Drawing.Point(0, 0);
            this.editeur.Margin = new System.Windows.Forms.Padding(0);
            this.editeur.Name = "editeur";
            this.editeur.Padding = new System.Windows.Forms.Padding(16);
            this.editeur.RowCount = 3;
            this.editeur.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.editeur.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.editeur.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.editeur.Size = new System.Drawing.Size(324, 566);
            this.editeur.TabIndex = 0;
            // 
            // lblSelection
            // 
            this.lblSelection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelection.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.lblSelection.Location = new System.Drawing.Point(19, 16);
            this.lblSelection.Name = "lblSelection";
            this.lblSelection.Size = new System.Drawing.Size(286, 47);
            this.lblSelection.TabIndex = 0;
            this.lblSelection.Text = "Nouveau client";
            this.lblSelection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // zoneChamps
            // 
            this.zoneChamps.AutoScroll = true;
            this.zoneChamps.Controls.Add(this.champs);
            this.zoneChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.zoneChamps.Location = new System.Drawing.Point(19, 66);
            this.zoneChamps.Name = "zoneChamps";
            this.zoneChamps.Size = new System.Drawing.Size(286, 341);
            this.zoneChamps.TabIndex = 1;
            // 
            // champs
            // 
            this.champs.ColumnCount = 1;
            this.champs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.champs.Controls.Add(this.lblNom, 0, 0);
            this.champs.Controls.Add(this.txtNom, 0, 1);
            this.champs.Controls.Add(this.lblPrenom, 0, 2);
            this.champs.Controls.Add(this.txtPrenom, 0, 3);
            this.champs.Controls.Add(this.lblTelephone, 0, 4);
            this.champs.Controls.Add(this.txtTelephone, 0, 5);
            this.champs.Controls.Add(this.lblEmail, 0, 6);
            this.champs.Controls.Add(this.txtEmail, 0, 7);
            this.champs.Controls.Add(this.lblAdresse, 0, 8);
            this.champs.Controls.Add(this.txtAdresse, 0, 9);
            this.champs.Dock = System.Windows.Forms.DockStyle.Top;
            this.champs.Location = new System.Drawing.Point(0, 0);
            this.champs.Margin = new System.Windows.Forms.Padding(0);
            this.champs.Name = "champs";
            this.champs.RowCount = 10;
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.champs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.champs.Size = new System.Drawing.Size(286, 310);
            this.champs.TabIndex = 0;
            // 
            // lblNom
            // 
            this.lblNom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblNom.Location = new System.Drawing.Point(3, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(280, 22);
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "NOM *";
            this.lblNom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNom
            // 
            this.txtNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNom.Location = new System.Drawing.Point(3, 25);
            this.txtNom.MaxLength = 100;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(280, 30);
            this.txtNom.TabIndex = 1;
            // 
            // lblPrenom
            // 
            this.lblPrenom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrenom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrenom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblPrenom.Location = new System.Drawing.Point(3, 56);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(280, 22);
            this.lblPrenom.TabIndex = 2;
            this.lblPrenom.Text = "PRÉNOM *";
            this.lblPrenom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPrenom
            // 
            this.txtPrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrenom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrenom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrenom.Location = new System.Drawing.Point(3, 81);
            this.txtPrenom.MaxLength = 100;
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(280, 30);
            this.txtPrenom.TabIndex = 3;
            // 
            // lblTelephone
            // 
            this.lblTelephone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelephone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTelephone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblTelephone.Location = new System.Drawing.Point(3, 112);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(280, 22);
            this.lblTelephone.TabIndex = 4;
            this.lblTelephone.Text = "TÉLÉPHONE *";
            this.lblTelephone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTelephone
            // 
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelephone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelephone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTelephone.Location = new System.Drawing.Point(3, 137);
            this.txtTelephone.MaxLength = 20;
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(280, 30);
            this.txtTelephone.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblEmail.Location = new System.Drawing.Point(3, 168);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(280, 22);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "EMAIL";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(3, 193);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(280, 30);
            this.txtEmail.TabIndex = 7;
            // 
            // lblAdresse
            // 
            this.lblAdresse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAdresse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdresse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblAdresse.Location = new System.Drawing.Point(3, 224);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(280, 22);
            this.lblAdresse.TabIndex = 8;
            this.lblAdresse.Text = "ADRESSE";
            this.lblAdresse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAdresse
            // 
            this.txtAdresse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdresse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAdresse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAdresse.Location = new System.Drawing.Point(3, 249);
            this.txtAdresse.MaxLength = 250;
            this.txtAdresse.Multiline = true;
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.Size = new System.Drawing.Size(280, 58);
            this.txtAdresse.TabIndex = 9;
            // 
            // actions
            // 
            this.actions.Controls.Add(this.btnNouveau);
            this.actions.Controls.Add(this.btnAjouter);
            this.actions.Controls.Add(this.btnModifier);
            this.actions.Controls.Add(this.btnSupprimer);
            this.actions.Controls.Add(this.btnVehiculesClient);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(19, 413);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(286, 134);
            this.actions.TabIndex = 2;
            // 
            // btnNouveau
            // 
            this.btnNouveau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNouveau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNouveau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnNouveau.Location = new System.Drawing.Point(3, 3);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(132, 38);
            this.btnNouveau.TabIndex = 0;
            this.btnNouveau.Text = "Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(119)))), ((int)(((byte)(98)))));
            this.btnAjouter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAjouter.Location = new System.Drawing.Point(141, 3);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(132, 38);
            this.btnAjouter.TabIndex = 1;
            this.btnAjouter.Text = "Enregistrer";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnModifier.Enabled = false;
            this.btnModifier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnModifier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnModifier.Location = new System.Drawing.Point(3, 47);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(132, 38);
            this.btnModifier.TabIndex = 2;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSupprimer.Enabled = false;
            this.btnSupprimer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSupprimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(61)))), ((int)(((byte)(62)))));
            this.btnSupprimer.Location = new System.Drawing.Point(141, 47);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(132, 38);
            this.btnSupprimer.TabIndex = 3;
            this.btnSupprimer.Text = "Archiver";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnVehiculesClient
            // 
            this.btnVehiculesClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnVehiculesClient.Enabled = false;
            this.btnVehiculesClient.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.btnVehiculesClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVehiculesClient.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnVehiculesClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.btnVehiculesClient.Location = new System.Drawing.Point(3, 91);
            this.btnVehiculesClient.Name = "btnVehiculesClient";
            this.btnVehiculesClient.Size = new System.Drawing.Size(270, 38);
            this.btnVehiculesClient.TabIndex = 4;
            this.btnVehiculesClient.Text = "Voir ses véhicules";
            this.btnVehiculesClient.UseVisualStyleBackColor = false;
            this.btnVehiculesClient.Click += new System.EventHandler(this.btnVehiculesClient_Click);
            // 
            // liste
            // 
            this.liste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.liste.ColumnCount = 1;
            this.liste.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.liste.Controls.Add(this.lblListe, 0, 0);
            this.liste.Controls.Add(this.lblCompteur, 0, 1);
            this.liste.Controls.Add(this.grilleClients, 0, 2);
            this.liste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.liste.Location = new System.Drawing.Point(340, 0);
            this.liste.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.liste.Name = "liste";
            this.liste.Padding = new System.Windows.Forms.Padding(14);
            this.liste.RowCount = 3;
            this.liste.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.liste.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.liste.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.liste.Size = new System.Drawing.Size(692, 566);
            this.liste.TabIndex = 1;
            // 
            // lblListe
            // 
            this.lblListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblListe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.lblListe.Location = new System.Drawing.Point(17, 14);
            this.lblListe.Name = "lblListe";
            this.lblListe.Size = new System.Drawing.Size(658, 32);
            this.lblListe.TabIndex = 0;
            this.lblListe.Text = "Répertoire clients";
            this.lblListe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompteur
            // 
            this.lblCompteur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompteur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompteur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.lblCompteur.Location = new System.Drawing.Point(17, 46);
            this.lblCompteur.Name = "lblCompteur";
            this.lblCompteur.Size = new System.Drawing.Size(658, 28);
            this.lblCompteur.TabIndex = 1;
            this.lblCompteur.Text = "Sélectionnez une ligne pour ouvrir sa fiche.";
            this.lblCompteur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grilleClients
            // 
            this.grilleClients.AllowUserToAddRows = false;
            this.grilleClients.AllowUserToDeleteRows = false;
            this.grilleClients.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.grilleClients.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grilleClients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grilleClients.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grilleClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grilleClients.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(120)))), ((int)(((byte)(127)))));
            this.grilleClients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grilleClients.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(119)))), ((int)(((byte)(98)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grilleClients.DefaultCellStyle = dataGridViewCellStyle3;
            this.grilleClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilleClients.EnableHeadersVisualStyles = false;
            this.grilleClients.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(232)))), ((int)(((byte)(231)))));
            this.grilleClients.Location = new System.Drawing.Point(17, 77);
            this.grilleClients.MultiSelect = false;
            this.grilleClients.Name = "grilleClients";
            this.grilleClients.ReadOnly = true;
            this.grilleClients.RowHeadersVisible = false;
            this.grilleClients.RowHeadersWidth = 51;
            this.grilleClients.RowTemplate.Height = 38;
            this.grilleClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grilleClients.Size = new System.Drawing.Size(658, 472);
            this.grilleClients.TabIndex = 2;
            this.grilleClients.SelectionChanged += new System.EventHandler(this.grilleClients_SelectionChanged);
            // 
            // ClientView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.page);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ClientView";
            this.Size = new System.Drawing.Size(1080, 800);
            this.page.ResumeLayout(false);
            this.entete.ResumeLayout(false);
            this.outils.ResumeLayout(false);
            this.outils.PerformLayout();
            this.contenu.ResumeLayout(false);
            this.editeur.ResumeLayout(false);
            this.zoneChamps.ResumeLayout(false);
            this.champs.ResumeLayout(false);
            this.champs.PerformLayout();
            this.actions.ResumeLayout(false);
            this.liste.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grilleClients)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.TableLayoutPanel page;
        private System.Windows.Forms.TableLayoutPanel entete;
        private System.Windows.Forms.Label lblRubrique;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Label lblEtat;
        private System.Windows.Forms.TableLayoutPanel outils;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.TableLayoutPanel contenu;
        private System.Windows.Forms.TableLayoutPanel editeur;
        private System.Windows.Forms.Label lblSelection;
        private System.Windows.Forms.Panel zoneChamps;
        private System.Windows.Forms.TableLayoutPanel champs;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnNouveau;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnVehiculesClient;
        private System.Windows.Forms.TableLayoutPanel liste;
        private System.Windows.Forms.Label lblListe;
        private System.Windows.Forms.Label lblCompteur;
        private System.Windows.Forms.DataGridView grilleClients;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColIdClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColPrenom;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColTelephone;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColDateCreation;
        private System.Windows.Forms.DataGridViewTextBoxColumn grilleClientsColEtat;
        private System.Windows.Forms.CheckBox chkArchives;
    }
}
