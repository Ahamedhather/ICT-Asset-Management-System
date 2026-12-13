namespace ICT_Asset_Management_System
{
    partial class AssetAnalytics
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
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtpReportDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2Button5 = new Guna.UI2.WinForms.Guna2Button();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();
            this.dgvAssetAnalytics = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.txtUtilizationRate = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtAssetID = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtLifetimeCost = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDowntimeHours = new Guna.UI2.WinForms.Guna2TextBox();
            this.selectedAnalytics = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetAnalytics)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Algerian", 9.75F);
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(22, 338);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(121, 17);
            this.guna2HtmlLabel2.TabIndex = 93;
            this.guna2HtmlLabel2.Text = "Deployment Date";
            this.guna2HtmlLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpReportDate
            // 
            this.dtpReportDate.BorderColor = System.Drawing.Color.White;
            this.dtpReportDate.BorderRadius = 15;
            this.dtpReportDate.Checked = true;
            this.dtpReportDate.FillColor = System.Drawing.Color.Blue;
            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpReportDate.ForeColor = System.Drawing.Color.White;
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpReportDate.Location = new System.Drawing.Point(12, 361);
            this.dtpReportDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpReportDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(200, 36);
            this.dtpReportDate.TabIndex = 92;
            this.dtpReportDate.Value = new System.DateTime(2024, 11, 7, 19, 53, 48, 0);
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
            this.guna2Button5.Location = new System.Drawing.Point(763, 486);
            this.guna2Button5.Name = "guna2Button5";
            this.guna2Button5.PressedColor = System.Drawing.Color.DimGray;
            this.guna2Button5.Size = new System.Drawing.Size(123, 33);
            this.guna2Button5.TabIndex = 90;
            this.guna2Button5.Text = "PRINT";
            this.guna2Button5.Click += new System.EventHandler(this.guna2Button5_Click);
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
            this.btnDelete.Location = new System.Drawing.Point(614, 486);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.PressedColor = System.Drawing.Color.DimGray;
            this.btnDelete.Size = new System.Drawing.Size(123, 33);
            this.btnDelete.TabIndex = 89;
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
            this.btnUpdate.Location = new System.Drawing.Point(464, 486);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.PressedColor = System.Drawing.Color.DimGray;
            this.btnUpdate.Size = new System.Drawing.Size(123, 33);
            this.btnUpdate.TabIndex = 88;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // dgvAssetAnalytics
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dgvAssetAnalytics.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAssetAnalytics.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvAssetAnalytics.ColumnHeadersHeight = 20;
            this.dgvAssetAnalytics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAssetAnalytics.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvAssetAnalytics.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssetAnalytics.Location = new System.Drawing.Point(229, 65);
            this.dgvAssetAnalytics.Name = "dgvAssetAnalytics";
            this.dgvAssetAnalytics.RowHeadersVisible = false;
            this.dgvAssetAnalytics.Size = new System.Drawing.Size(812, 356);
            this.dgvAssetAnalytics.TabIndex = 87;
            this.dgvAssetAnalytics.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssetAnalytics.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvAssetAnalytics.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvAssetAnalytics.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvAssetAnalytics.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvAssetAnalytics.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssetAnalytics.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAssetAnalytics.ThemeStyle.HeaderStyle.Height = 20;
            this.dgvAssetAnalytics.ThemeStyle.ReadOnly = false;
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.Height = 22;
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAssetAnalytics.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAssetAnalytics.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvComplianceRecords_CellClick);
            // 
            // btnAdd
            // 
            this.btnAdd.BorderRadius = 15;
            this.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdd.FillColor = System.Drawing.Color.Blue;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(297, 486);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.PressedColor = System.Drawing.Color.DimGray;
            this.btnAdd.Size = new System.Drawing.Size(123, 33);
            this.btnAdd.TabIndex = 86;
            this.btnAdd.Text = "ADD";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtUtilizationRate
            // 
            this.txtUtilizationRate.BorderColor = System.Drawing.Color.Blue;
            this.txtUtilizationRate.BorderRadius = 15;
            this.txtUtilizationRate.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUtilizationRate.DefaultText = "";
            this.txtUtilizationRate.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUtilizationRate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUtilizationRate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUtilizationRate.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUtilizationRate.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUtilizationRate.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUtilizationRate.ForeColor = System.Drawing.Color.Blue;
            this.txtUtilizationRate.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUtilizationRate.Location = new System.Drawing.Point(12, 158);
            this.txtUtilizationRate.Name = "txtUtilizationRate";
            this.txtUtilizationRate.PasswordChar = '\0';
            this.txtUtilizationRate.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtUtilizationRate.PlaceholderText = "Utilization Rate";
            this.txtUtilizationRate.SelectedText = "";
            this.txtUtilizationRate.Size = new System.Drawing.Size(200, 36);
            this.txtUtilizationRate.TabIndex = 85;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel5);
            this.guna2Panel1.Location = new System.Drawing.Point(2, 1);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1067, 44);
            this.guna2Panel1.TabIndex = 84;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Algerian", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(475, 10);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(167, 23);
            this.guna2HtmlLabel5.TabIndex = 76;
            this.guna2HtmlLabel5.Text = "Asset Analytics";
            this.guna2HtmlLabel5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtAssetID
            // 
            this.txtAssetID.BorderColor = System.Drawing.Color.Blue;
            this.txtAssetID.BorderRadius = 15;
            this.txtAssetID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAssetID.DefaultText = "";
            this.txtAssetID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAssetID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAssetID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAssetID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetID.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssetID.ForeColor = System.Drawing.Color.Blue;
            this.txtAssetID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAssetID.Location = new System.Drawing.Point(12, 116);
            this.txtAssetID.Name = "txtAssetID";
            this.txtAssetID.PasswordChar = '\0';
            this.txtAssetID.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtAssetID.PlaceholderText = "AssetID";
            this.txtAssetID.SelectedText = "";
            this.txtAssetID.Size = new System.Drawing.Size(200, 36);
            this.txtAssetID.TabIndex = 94;
            // 
            // txtLifetimeCost
            // 
            this.txtLifetimeCost.BorderColor = System.Drawing.Color.Blue;
            this.txtLifetimeCost.BorderRadius = 15;
            this.txtLifetimeCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLifetimeCost.DefaultText = "";
            this.txtLifetimeCost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtLifetimeCost.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtLifetimeCost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLifetimeCost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtLifetimeCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLifetimeCost.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLifetimeCost.ForeColor = System.Drawing.Color.Blue;
            this.txtLifetimeCost.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtLifetimeCost.Location = new System.Drawing.Point(12, 220);
            this.txtLifetimeCost.Name = "txtLifetimeCost";
            this.txtLifetimeCost.PasswordChar = '\0';
            this.txtLifetimeCost.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtLifetimeCost.PlaceholderText = "Lifetime Cost";
            this.txtLifetimeCost.SelectedText = "";
            this.txtLifetimeCost.Size = new System.Drawing.Size(200, 36);
            this.txtLifetimeCost.TabIndex = 95;
            // 
            // txtDowntimeHours
            // 
            this.txtDowntimeHours.BorderColor = System.Drawing.Color.Blue;
            this.txtDowntimeHours.BorderRadius = 15;
            this.txtDowntimeHours.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDowntimeHours.DefaultText = "";
            this.txtDowntimeHours.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDowntimeHours.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDowntimeHours.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDowntimeHours.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDowntimeHours.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDowntimeHours.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDowntimeHours.ForeColor = System.Drawing.Color.Blue;
            this.txtDowntimeHours.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDowntimeHours.Location = new System.Drawing.Point(12, 278);
            this.txtDowntimeHours.Name = "txtDowntimeHours";
            this.txtDowntimeHours.PasswordChar = '\0';
            this.txtDowntimeHours.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.txtDowntimeHours.PlaceholderText = "Downtime Hours";
            this.txtDowntimeHours.SelectedText = "";
            this.txtDowntimeHours.Size = new System.Drawing.Size(200, 36);
            this.txtDowntimeHours.TabIndex = 96;
            // 
            // selectedAnalytics
            // 
            this.selectedAnalytics.BorderColor = System.Drawing.Color.Blue;
            this.selectedAnalytics.BorderRadius = 15;
            this.selectedAnalytics.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.selectedAnalytics.DefaultText = "";
            this.selectedAnalytics.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.selectedAnalytics.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.selectedAnalytics.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.selectedAnalytics.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.selectedAnalytics.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.selectedAnalytics.Font = new System.Drawing.Font("Algerian", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectedAnalytics.ForeColor = System.Drawing.Color.Blue;
            this.selectedAnalytics.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.selectedAnalytics.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.selectedAnalytics.Location = new System.Drawing.Point(22, 65);
            this.selectedAnalytics.Name = "selectedAnalytics";
            this.selectedAnalytics.PasswordChar = '\0';
            this.selectedAnalytics.PlaceholderForeColor = System.Drawing.Color.Blue;
            this.selectedAnalytics.PlaceholderText = "Analytics ID";
            this.selectedAnalytics.SelectedText = "";
            this.selectedAnalytics.Size = new System.Drawing.Size(20, 17);
            this.selectedAnalytics.TabIndex = 97;
            // 
            // AssetAnalytics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 532);
            this.Controls.Add(this.selectedAnalytics);
            this.Controls.Add(this.txtDowntimeHours);
            this.Controls.Add(this.txtLifetimeCost);
            this.Controls.Add(this.txtAssetID);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.dtpReportDate);
            this.Controls.Add(this.guna2Button5);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.dgvAssetAnalytics);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtUtilizationRate);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AssetAnalytics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AssetAnalytics";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssetAnalytics)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpReportDate;
       
        private Guna.UI2.WinForms.Guna2Button guna2Button5;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnUpdate;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAssetAnalytics;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2TextBox txtUtilizationRate;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2TextBox txtAssetID;
        private Guna.UI2.WinForms.Guna2TextBox txtLifetimeCost;
        private Guna.UI2.WinForms.Guna2TextBox txtDowntimeHours;
        private Guna.UI2.WinForms.Guna2TextBox selectedAnalytics;
    }
}