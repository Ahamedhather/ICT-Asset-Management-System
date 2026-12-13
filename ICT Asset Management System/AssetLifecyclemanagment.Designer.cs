namespace ICT_Asset_Management_System
{
    partial class AssetLifecyclemanagment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtpDisposalDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtAssignedTo = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblAssetID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
            this.btnCalculate = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.dgvAssets = new Guna.UI2.WinForms.Guna2DataGridView();
            this.cboStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpUpgradeDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpMaintenanceDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpDeploymentDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtAssetType = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSerialNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAssetName = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssets)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel5.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(22, 372);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(99, 17);
            this.guna2HtmlLabel5.TabIndex = 72;
            this.guna2HtmlLabel5.Text = "Disposal Date";
            this.guna2HtmlLabel5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpDisposalDate
            // 
            this.dtpDisposalDate.BorderColor = System.Drawing.Color.White;
            this.dtpDisposalDate.BorderRadius = 15;
            this.dtpDisposalDate.Checked = true;
            this.dtpDisposalDate.FillColor = System.Drawing.Color.Blue;
            this.dtpDisposalDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDisposalDate.ForeColor = System.Drawing.Color.White;
            this.dtpDisposalDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDisposalDate.Location = new System.Drawing.Point(12, 389);
            this.dtpDisposalDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDisposalDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDisposalDate.Name = "dtpDisposalDate";
            this.dtpDisposalDate.Size = new System.Drawing.Size(200, 36);
            this.dtpDisposalDate.TabIndex = 71;
            this.dtpDisposalDate.Value = new System.DateTime(2024, 11, 7, 19, 53, 48, 0);
            // 
            // txtAssignedTo
            // 
            this.txtAssignedTo.BorderColor = System.Drawing.Color.Blue;
            this.txtAssignedTo.BorderRadius = 15;
            this.txtAssignedTo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAssignedTo.DefaultText = "";
            this.txtAssignedTo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAssignedTo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAssignedTo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssignedTo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssignedTo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssignedTo.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssignedTo.ForeColor = System.Drawing.Color.Blue;
            this.txtAssignedTo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssignedTo.Location = new System.Drawing.Point(12, 431);
            this.txtAssignedTo.Name = "txtAssignedTo";
            this.txtAssignedTo.PasswordChar = '\0';
            this.txtAssignedTo.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtAssignedTo.PlaceholderText = "Assigned To ";
            this.txtAssignedTo.SelectedText = "";
            this.txtAssignedTo.Size = new System.Drawing.Size(200, 24);
            this.txtAssignedTo.TabIndex = 70;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel4.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(24, 155);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(51, 17);
            this.guna2HtmlLabel4.TabIndex = 69;
            this.guna2HtmlLabel4.Text = "Status";
            this.guna2HtmlLabel4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel3.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(22, 320);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(99, 17);
            this.guna2HtmlLabel3.TabIndex = 68;
            this.guna2HtmlLabel3.Text = "Upgrade Date";
            this.guna2HtmlLabel3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(22, 268);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(130, 17);
            this.guna2HtmlLabel2.TabIndex = 67;
            this.guna2HtmlLabel2.Text = "Maintenance Date";
            this.guna2HtmlLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(22, 212);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(121, 17);
            this.guna2HtmlLabel1.TabIndex = 66;
            this.guna2HtmlLabel1.Text = "Deployment Date";
            this.guna2HtmlLabel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAssetID
            // 
            this.lblAssetID.BackColor = System.Drawing.Color.Transparent;
            this.lblAssetID.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.lblAssetID.ForeColor = System.Drawing.Color.Blue;
            this.lblAssetID.Location = new System.Drawing.Point(22, 14);
            this.lblAssetID.Name = "lblAssetID";
            this.lblAssetID.Size = new System.Drawing.Size(58, 17);
            this.lblAssetID.TabIndex = 65;
            this.lblAssetID.Text = "Asset ID";
            this.lblAssetID.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Button5
            // 
            this.guna2Button5.BorderRadius = 15;
            this.guna2Button5.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button5.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button5.FillColor = System.Drawing.Color.Blue;
            this.guna2Button5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button5.ForeColor = System.Drawing.Color.White;
            this.guna2Button5.Location = new System.Drawing.Point(644, 422);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.PressedColor = System.Drawing.Color.DimGray;
            this.guna2Button5.Size = new System.Drawing.Size(123, 33);
            this.guna2Button5.TabIndex = 64;
            this.guna2Button5.Text = "PRINT";
            this.guna2Button5.Click += new System.EventHandler(this.guna2Button5_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BorderRadius = 15;
            this.btnCalculate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCalculate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCalculate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCalculate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCalculate.FillColor = System.Drawing.Color.Blue;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(785, 422);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.PressedColor = System.Drawing.Color.DimGray;
            this.btnCalculate.Size = new System.Drawing.Size(186, 33);
            this.btnCalculate.TabIndex = 63;
            this.btnCalculate.Text = "Calculate Depreciation";
            // 
            // btnDelete
            // 
            this.btnDelete.BorderRadius = 15;
            this.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDelete.FillColor = System.Drawing.Color.Blue;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(495, 422);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PressedColor = System.Drawing.Color.DimGray;
            this.btnDelete.Size = new System.Drawing.Size(123, 33);
            this.btnDelete.TabIndex = 62;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BorderRadius = 15;
            this.btnUpdate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUpdate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUpdate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUpdate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUpdate.FillColor = System.Drawing.Color.Blue;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(345, 422);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PressedColor = System.Drawing.Color.DimGray;
            this.btnUpdate.Size = new System.Drawing.Size(123, 33);
            this.btnUpdate.TabIndex = 61;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgvAssets
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dgvAssets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAssets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvAssets.ColumnHeadersHeight = 20;
            this.dgvAssets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAssets.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvAssets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssets.Location = new System.Drawing.Point(227, 53);
            this.dgvAssets.Name = "dgvAssets";
            this.dgvAssets.RowHeadersVisible = false;
            this.dgvAssets.Size = new System.Drawing.Size(832, 356);
            this.dgvAssets.TabIndex = 59;
            this.dgvAssets.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssets.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvAssets.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvAssets.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvAssets.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvAssets.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssets.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssets.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvAssets.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAssets.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssets.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAssets.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAssets.ThemeStyle.HeaderStyle.Height = 20;
            this.dgvAssets.ThemeStyle.ReadOnly = false;
            this.dgvAssets.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssets.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAssets.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssets.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAssets.ThemeStyle.RowsStyle.Height = 22;
            this.dgvAssets.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssets.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAssets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssets_CellClick);
            // 
            // cboStatus
            // 
            this.cboStatus.BackColor = System.Drawing.Color.Transparent;
            this.cboStatus.BorderRadius = 15;
            this.cboStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cboStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboStatus.ItemHeight = 30;
            this.cboStatus.Items.AddRange(new object[] {
            "Active ",
            "In Maintenance ",
            "Upgraded",
            "Disposed"});
            this.cboStatus.Location = new System.Drawing.Point(12, 172);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(200, 36);
            this.cboStatus.TabIndex = 58;
            // 
            // dtpUpgradeDate
            // 
            this.dtpUpgradeDate.BorderColor = System.Drawing.Color.White;
            this.dtpUpgradeDate.BorderRadius = 15;
            this.dtpUpgradeDate.Checked = true;
            this.dtpUpgradeDate.FillColor = System.Drawing.Color.Blue;
            this.dtpUpgradeDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpUpgradeDate.ForeColor = System.Drawing.Color.White;
            this.dtpUpgradeDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpUpgradeDate.Location = new System.Drawing.Point(12, 337);
            this.dtpUpgradeDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpUpgradeDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpUpgradeDate.Name = "dtpUpgradeDate";
            this.dtpUpgradeDate.Size = new System.Drawing.Size(200, 36);
            this.dtpUpgradeDate.TabIndex = 57;
            this.dtpUpgradeDate.Value = new System.DateTime(2024, 11, 7, 19, 53, 48, 0);
            // 
            // dtpMaintenanceDate
            // 
            this.dtpMaintenanceDate.BorderColor = System.Drawing.Color.White;
            this.dtpMaintenanceDate.BorderRadius = 15;
            this.dtpMaintenanceDate.Checked = true;
            this.dtpMaintenanceDate.FillColor = System.Drawing.Color.Blue;
            this.dtpMaintenanceDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpMaintenanceDate.ForeColor = System.Drawing.Color.White;
            this.dtpMaintenanceDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpMaintenanceDate.Location = new System.Drawing.Point(12, 284);
            this.dtpMaintenanceDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpMaintenanceDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpMaintenanceDate.Name = "dtpMaintenanceDate";
            this.dtpMaintenanceDate.Size = new System.Drawing.Size(200, 36);
            this.dtpMaintenanceDate.TabIndex = 56;
            this.dtpMaintenanceDate.Value = new System.DateTime(2024, 11, 7, 19, 53, 48, 0);
            // 
            // dtpDeploymentDate
            // 
            this.dtpDeploymentDate.BorderColor = System.Drawing.Color.White;
            this.dtpDeploymentDate.BorderRadius = 15;
            this.dtpDeploymentDate.Checked = true;
            this.dtpDeploymentDate.FillColor = System.Drawing.Color.Blue;
            this.dtpDeploymentDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDeploymentDate.ForeColor = System.Drawing.Color.White;
            this.dtpDeploymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDeploymentDate.Location = new System.Drawing.Point(12, 231);
            this.dtpDeploymentDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDeploymentDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDeploymentDate.Name = "dtpDeploymentDate";
            this.dtpDeploymentDate.Size = new System.Drawing.Size(200, 36);
            this.dtpDeploymentDate.TabIndex = 55;
            this.dtpDeploymentDate.Value = new System.DateTime(2024, 11, 7, 19, 53, 48, 0);
            // 
            // txtAssetType
            // 
            this.txtAssetType.BorderColor = System.Drawing.Color.Blue;
            this.txtAssetType.BorderRadius = 15;
            this.txtAssetType.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAssetType.DefaultText = "";
            this.txtAssetType.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAssetType.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAssetType.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetType.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetType.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetType.ForeColor = System.Drawing.Color.Blue;
            this.txtAssetType.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetType.Location = new System.Drawing.Point(12, 75);
            this.txtAssetType.Name = "txtAssetType";
            this.txtAssetType.PasswordChar = '\0';
            this.txtAssetType.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtAssetType.PlaceholderText = "Asset Type ";
            this.txtAssetType.SelectedText = "";
            this.txtAssetType.Size = new System.Drawing.Size(200, 36);
            this.txtAssetType.TabIndex = 54;
            // 
            // txtSerialNumber
            // 
            this.txtSerialNumber.BorderColor = System.Drawing.Color.Blue;
            this.txtSerialNumber.BorderRadius = 15;
            this.txtSerialNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSerialNumber.DefaultText = "";
            this.txtSerialNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSerialNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSerialNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSerialNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSerialNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSerialNumber.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerialNumber.ForeColor = System.Drawing.Color.Blue;
            this.txtSerialNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSerialNumber.Location = new System.Drawing.Point(12, 117);
            this.txtSerialNumber.Name = "txtSerialNumber";
            this.txtSerialNumber.PasswordChar = '\0';
            this.txtSerialNumber.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtSerialNumber.PlaceholderText = "Seria Number ";
            this.txtSerialNumber.SelectedText = "";
            this.txtSerialNumber.Size = new System.Drawing.Size(200, 36);
            this.txtSerialNumber.TabIndex = 53;
            // 
            // txtAssetName
            // 
            this.txtAssetName.BorderColor = System.Drawing.Color.Blue;
            this.txtAssetName.BorderRadius = 15;
            this.txtAssetName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAssetName.DefaultText = "";
            this.txtAssetName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAssetName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAssetName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetName.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetName.ForeColor = System.Drawing.Color.Blue;
            this.txtAssetName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetName.Location = new System.Drawing.Point(12, 33);
            this.txtAssetName.Name = "txtAssetName";
            this.txtAssetName.PasswordChar = '\0';
            this.txtAssetName.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtAssetName.PlaceholderText = "Asset Name";
            this.txtAssetName.SelectedText = "";
            this.txtAssetName.Size = new System.Drawing.Size(200, 36);
            this.txtAssetName.TabIndex = 52;
            // 
            // AssetLifecyclemanagment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 465);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.dtpDisposalDate);
            this.Controls.Add(this.txtAssignedTo);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.lblAssetID);
            this.Controls.Add(this.guna2Button5);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.dgvAssets);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.dtpUpgradeDate);
            this.Controls.Add(this.dtpMaintenanceDate);
            this.Controls.Add(this.dtpDeploymentDate);
            this.Controls.Add(this.txtAssetType);
            this.Controls.Add(this.txtSerialNumber);
            this.Controls.Add(this.txtAssetName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AssetLifecyclemanagment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetLifecyclemanagment";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDisposalDate;
        private Guna.UI2.WinForms.Guna2TextBox txtAssignedTo;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAssetID;
        private Guna.UI2.WinForms.Guna2Button guna2Button5;
        private Guna.UI2.WinForms.Guna2Button btnCalculate;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAssets;
        private Guna.UI2.WinForms.Guna2ComboBox cboStatus;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpUpgradeDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpMaintenanceDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDeploymentDate;
        private Guna.UI2.WinForms.Guna2TextBox txtAssetType;
        private Guna.UI2.WinForms.Guna2TextBox txtSerialNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtAssetName;
    }
}