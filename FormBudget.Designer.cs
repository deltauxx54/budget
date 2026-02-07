namespace GestionBudgetApp
{
    partial class FormBudget
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            
            this.panelTitleBar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnMaximize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitleBar = new System.Windows.Forms.Label();
            this.panelLeft = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblMontant = new System.Windows.Forms.Label();
            this.numMontant = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblPeriode = new System.Windows.Forms.Label();
            this.cmbPeriode = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDateDebut = new System.Windows.Forms.Label();
            this.dtpDebut = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblDateFin = new System.Windows.Forms.Label();
            this.dtpFin = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblService = new System.Windows.Forms.Label();
            this.cmbService = new Guna.UI2.WinForms.Guna2ComboBox();
            
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnEdit = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnAccepter = new Guna.UI2.WinForms.Guna2Button();
            this.btnRefuser = new Guna.UI2.WinForms.Guna2Button();
            this.chkAdminMode = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblAdmin = new System.Windows.Forms.Label();
            
            this.panelRight = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvBudgets = new Guna.UI2.WinForms.Guna2DataGridView();

            this.panelTitleBar.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMontant)).BeginInit();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.panelTitleBar.Controls.Add(this.btnClose);
            this.panelTitleBar.Controls.Add(this.btnMaximize);
            this.panelTitleBar.Controls.Add(this.btnMinimize);
            this.panelTitleBar.Controls.Add(this.lblTitleBar);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(0, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Size = new System.Drawing.Size(1000, 35);
            this.panelTitleBar.TabIndex = 100;

            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.btnClose.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.btnClose.HoverState.IconColor = System.Drawing.Color.White;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(955, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(45, 35);
            this.btnClose.TabIndex = 0;

            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            this.btnMaximize.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.btnMaximize.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(58)))), ((int)(((byte)(90)))));
            this.btnMaximize.HoverState.IconColor = System.Drawing.Color.White;
            this.btnMaximize.IconColor = System.Drawing.Color.White;
            this.btnMaximize.Location = new System.Drawing.Point(910, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(45, 35);
            this.btnMaximize.TabIndex = 1;

            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.btnMinimize.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(22)))), ((int)(((byte)(55)))));
            this.btnMinimize.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(58)))), ((int)(((byte)(90)))));
            this.btnMinimize.HoverState.IconColor = System.Drawing.Color.White;
            this.btnMinimize.IconColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(865, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(45, 35);
            this.btnMinimize.TabIndex = 2;

            // 
            // lblTitleBar
            // 
            this.lblTitleBar.AutoSize = true;
            this.lblTitleBar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitleBar.ForeColor = System.Drawing.Color.White;
            this.lblTitleBar.Location = new System.Drawing.Point(10, 8);
            this.lblTitleBar.Name = "lblTitleBar";
            this.lblTitleBar.Size = new System.Drawing.Size(150, 19);
            this.lblTitleBar.TabIndex = 3;
            this.lblTitleBar.Text = "📊 Gestion des Budgets";

            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.panelLeft.Controls.Add(this.lblTitle);
            this.panelLeft.Controls.Add(this.lblLibelle);
            this.panelLeft.Controls.Add(this.txtLibelle);
            this.panelLeft.Controls.Add(this.lblMontant);
            this.panelLeft.Controls.Add(this.numMontant);
            this.panelLeft.Controls.Add(this.lblPeriode);
            this.panelLeft.Controls.Add(this.cmbPeriode);
            this.panelLeft.Controls.Add(this.lblDateDebut);
            this.panelLeft.Controls.Add(this.dtpDebut);
            this.panelLeft.Controls.Add(this.lblDateFin);
            this.panelLeft.Controls.Add(this.dtpFin);
            this.panelLeft.Controls.Add(this.lblService);
            this.panelLeft.Controls.Add(this.cmbService);
            this.panelLeft.Controls.Add(this.btnAdd);
            this.panelLeft.Controls.Add(this.btnEdit);
            this.panelLeft.Controls.Add(this.btnDelete);
            this.panelLeft.Controls.Add(this.btnAccepter);
            this.panelLeft.Controls.Add(this.btnRefuser);
            this.panelLeft.Controls.Add(this.chkAdminMode);
            this.panelLeft.Controls.Add(this.lblAdmin);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 35);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(300, 565);
            this.panelLeft.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 Suivi Pro+";

            // 
            // lblLibelle
            // 
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLibelle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblLibelle.Location = new System.Drawing.Point(20, 70);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Text = "📝 Libellé";
            
            // 
            // txtLibelle
            // 
            this.txtLibelle.BorderRadius = 5;
            this.txtLibelle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLibelle.DefaultText = "";
            this.txtLibelle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLibelle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLibelle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLibelle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLibelle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLibelle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLibelle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLibelle.Location = new System.Drawing.Point(20, 95);
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.PasswordChar = '\0';
            this.txtLibelle.PlaceholderText = "";
            this.txtLibelle.SelectedText = "";
            this.txtLibelle.Size = new System.Drawing.Size(250, 30);
            this.txtLibelle.TabIndex = 1;

            // 
            // lblMontant
            // 
            this.lblMontant.AutoSize = true;
            this.lblMontant.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMontant.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblMontant.Location = new System.Drawing.Point(20, 135);
            this.lblMontant.Name = "lblMontant";
            this.lblMontant.Text = "💰 Montant Total";

            // 
            // numMontant
            // 
            this.numMontant.BackColor = System.Drawing.Color.Transparent;
            this.numMontant.BorderRadius = 5;
            this.numMontant.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numMontant.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numMontant.Location = new System.Drawing.Point(20, 160);
            this.numMontant.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numMontant.Name = "numMontant";
            this.numMontant.Size = new System.Drawing.Size(250, 30);
            this.numMontant.TabIndex = 2;
            this.numMontant.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(255)))));

            // 
            // lblPeriode
            // 
            this.lblPeriode.AutoSize = true;
            this.lblPeriode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPeriode.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblPeriode.Location = new System.Drawing.Point(20, 200);
            this.lblPeriode.Name = "lblPeriode";
            this.lblPeriode.Text = "📅 Période";

            // 
            // cmbPeriode
            // 
            this.cmbPeriode.BackColor = System.Drawing.Color.Transparent;
            this.cmbPeriode.BorderRadius = 5;
            this.cmbPeriode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriode.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPeriode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbPeriode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPeriode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPeriode.ItemHeight = 30;
            this.cmbPeriode.Items.AddRange(new object[] { "Mensuel", "Annuel" });
            this.cmbPeriode.Location = new System.Drawing.Point(20, 225);
            this.cmbPeriode.Name = "cmbPeriode";
            this.cmbPeriode.Size = new System.Drawing.Size(250, 36);
            this.cmbPeriode.TabIndex = 3;

            // 
            // lblDateDebut
            // 
            this.lblDateDebut.AutoSize = true;
            this.lblDateDebut.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateDebut.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDateDebut.Location = new System.Drawing.Point(20, 270);
            this.lblDateDebut.Name = "lblDateDebut";
            this.lblDateDebut.Text = "🛫 Début";

            // 
            // dtpDebut
            // 
            this.dtpDebut.BorderRadius = 5;
            this.dtpDebut.Checked = true;
            this.dtpDebut.FillColor = System.Drawing.Color.White;
            this.dtpDebut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDebut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDebut.Location = new System.Drawing.Point(20, 295);
            this.dtpDebut.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDebut.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDebut.Name = "dtpDebut";
            this.dtpDebut.Size = new System.Drawing.Size(250, 30);
            this.dtpDebut.TabIndex = 4;
            this.dtpDebut.Value = new System.DateTime(2023, 1, 1, 0, 0, 0, 0);

            // 
            // lblDateFin
            // 
            this.lblDateFin.AutoSize = true;
            this.lblDateFin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateFin.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDateFin.Location = new System.Drawing.Point(20, 335);
            this.lblDateFin.Name = "lblDateFin";
            this.lblDateFin.Text = "🏁 Fin";

            // 
            // dtpFin
            // 
            this.dtpFin.BorderRadius = 5;
            this.dtpFin.Checked = true;
            this.dtpFin.FillColor = System.Drawing.Color.White;
            this.dtpFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFin.Location = new System.Drawing.Point(20, 360);
            this.dtpFin.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFin.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(250, 30);
            this.dtpFin.TabIndex = 5;
            this.dtpFin.Value = new System.DateTime(2023, 1, 31, 0, 0, 0, 0);

            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblService.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblService.Location = new System.Drawing.Point(20, 400);
            this.lblService.Name = "lblService";
            this.lblService.Text = "🏢 Service";

            // 
            // cmbService
            // 
            this.cmbService.BackColor = System.Drawing.Color.Transparent;
            this.cmbService.BorderRadius = 5;
            this.cmbService.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbService.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbService.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbService.ItemHeight = 30;
            this.cmbService.Location = new System.Drawing.Point(20, 425);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(250, 36);
            this.cmbService.TabIndex = 6;

            // 
            // btnAdd
            // 
            this.btnAdd.BorderRadius = 5;
            this.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdd.FillColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 480);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(250, 40);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Ajouter";

            // 
            // btnEdit
            // 
            this.btnEdit.BorderRadius = 5;
            this.btnEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEdit.FillColor = System.Drawing.Color.DarkOrange;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(20, 530);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(120, 40);
            this.btnEdit.TabIndex = 8;
            this.btnEdit.Text = "Modifier";

            // 
            // btnDelete
            // 
            this.btnDelete.BorderRadius = 5;
            this.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDelete.FillColor = System.Drawing.Color.Crimson;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(150, 530);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 40);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Supprimer";

            // 
            // btnAccepter
            // 
            this.btnAccepter.BorderRadius = 5;
            this.btnAccepter.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAccepter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAccepter.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAccepter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAccepter.FillColor = System.Drawing.Color.MediumSeaGreen;
            this.btnAccepter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAccepter.ForeColor = System.Drawing.Color.White;
            this.btnAccepter.Location = new System.Drawing.Point(20, 530);
            this.btnAccepter.Name = "btnAccepter";
            this.btnAccepter.Size = new System.Drawing.Size(120, 40);
            this.btnAccepter.TabIndex = 10;
            this.btnAccepter.Text = "Valider";
            this.btnAccepter.Visible = false;

            // 
            // btnRefuser
            // 
            this.btnRefuser.BorderRadius = 5;
            this.btnRefuser.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefuser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefuser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefuser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefuser.FillColor = System.Drawing.Color.Firebrick;
            this.btnRefuser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefuser.ForeColor = System.Drawing.Color.White;
            this.btnRefuser.Location = new System.Drawing.Point(150, 530);
            this.btnRefuser.Name = "btnRefuser";
            this.btnRefuser.Size = new System.Drawing.Size(120, 40);
            this.btnRefuser.TabIndex = 11;
            this.btnRefuser.Text = "Refuser";
            this.btnRefuser.Visible = false;

            // 
            // chkAdminMode
            // 
            this.chkAdminMode.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkAdminMode.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkAdminMode.CheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.chkAdminMode.CheckedState.InnerColor = System.Drawing.Color.White;
            this.chkAdminMode.Location = new System.Drawing.Point(220, 30);
            this.chkAdminMode.Name = "chkAdminMode";
            this.chkAdminMode.Size = new System.Drawing.Size(35, 20);
            this.chkAdminMode.TabIndex = 12;
            this.chkAdminMode.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chkAdminMode.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.chkAdminMode.UncheckedState.InnerBorderColor = System.Drawing.Color.White;
            this.chkAdminMode.UncheckedState.InnerColor = System.Drawing.Color.White;

            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdmin.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAdmin.Location = new System.Drawing.Point(260, 32);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Text = "Admin";

            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRight.Controls.Add(this.dgvBudgets);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(300, 35);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(20);
            this.panelRight.Size = new System.Drawing.Size(700, 565);
            this.panelRight.TabIndex = 1;

            // 
            // dgvBudgets
            // 
            this.dgvBudgets.AllowUserToAddRows = false;
            this.dgvBudgets.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvBudgets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBudgets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBudgets.ColumnHeadersHeight = 40;
            this.dgvBudgets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBudgets.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBudgets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBudgets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBudgets.Location = new System.Drawing.Point(20, 20);
            this.dgvBudgets.Name = "dgvBudgets";
            this.dgvBudgets.ReadOnly = true;
            this.dgvBudgets.RowHeadersVisible = false;
            this.dgvBudgets.Size = new System.Drawing.Size(660, 560);
            this.dgvBudgets.TabIndex = 0;
            this.dgvBudgets.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBudgets.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvBudgets.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvBudgets.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvBudgets.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvBudgets.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvBudgets.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBudgets.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvBudgets.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBudgets.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBudgets.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBudgets.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBudgets.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvBudgets.ThemeStyle.ReadOnly = true;
            this.dgvBudgets.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBudgets.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBudgets.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBudgets.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBudgets.ThemeStyle.RowsStyle.Height = 22;
            this.dgvBudgets.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBudgets.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));

            // 
            // FormBudget
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; 
            this.Name = "FormBudget";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des Budgets";
            this.panelTitleBar.ResumeLayout(false);
            this.panelTitleBar.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMontant)).EndInit();
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelTitleBar;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private Guna.UI2.WinForms.Guna2ControlBox btnMaximize;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private System.Windows.Forms.Label lblTitleBar;
        private Guna.UI2.WinForms.Guna2Panel panelLeft;
        private Guna.UI2.WinForms.Guna2Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLibelle;
        private Guna.UI2.WinForms.Guna2TextBox txtLibelle;
        private System.Windows.Forms.Label lblMontant;
        private Guna.UI2.WinForms.Guna2NumericUpDown numMontant;
        private System.Windows.Forms.Label lblPeriode;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPeriode;
        private System.Windows.Forms.Label lblDateDebut;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDebut;
        private System.Windows.Forms.Label lblDateFin;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFin;
        private System.Windows.Forms.Label lblService;
        private Guna.UI2.WinForms.Guna2ComboBox cmbService;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnAccepter;
        private Guna.UI2.WinForms.Guna2Button btnRefuser;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkAdminMode;
        private System.Windows.Forms.Label lblAdmin;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBudgets;
    }
}
