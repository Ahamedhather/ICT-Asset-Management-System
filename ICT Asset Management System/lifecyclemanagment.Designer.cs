namespace ICT_Asset_Management_System
{
    partial class lifecyclemanagment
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
            this.childpanal = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.btnhard = new Guna.UI2.WinForms.Guna2Button();
            this.btnsoft = new Guna.UI2.WinForms.Guna2Button();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // childpanal
            // 
            this.childpanal.Location = new System.Drawing.Point(12, 62);
            this.childpanal.Name = "childpanal";
            this.childpanal.Size = new System.Drawing.Size(1047, 465);
            this.childpanal.TabIndex = 5;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.btnhard);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnsoft);
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(247, 7);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(664, 33);
            this.guna2CustomGradientPanel1.TabIndex = 4;
            // 
            // btnhard
            // 
            this.btnhard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnhard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnhard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnhard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnhard.FillColor = System.Drawing.Color.Transparent;
            this.btnhard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnhard.ForeColor = System.Drawing.Color.Black;
            this.btnhard.Location = new System.Drawing.Point(355, 3);
            this.btnhard.Name = "btnhard";
            this.btnhard.Size = new System.Drawing.Size(305, 27);
            this.btnhard.TabIndex = 2;
            this.btnhard.Text = "UPDATE LIFE CYCLE MANAGMNET";
            this.btnhard.Click += new System.EventHandler(this.btnhard_Click);
            // 
            // btnsoft
            // 
            this.btnsoft.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnsoft.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnsoft.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnsoft.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnsoft.FillColor = System.Drawing.Color.Transparent;
            this.btnsoft.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnsoft.ForeColor = System.Drawing.Color.Black;
            this.btnsoft.Location = new System.Drawing.Point(3, 3);
            this.btnsoft.Name = "btnsoft";
            this.btnsoft.Size = new System.Drawing.Size(347, 27);
            this.btnsoft.TabIndex = 0;
            this.btnsoft.Text = "ADD LIFE CYCLE ";
            this.btnsoft.Click += new System.EventHandler(this.btnsoft_Click);
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Algerian", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(12, 10);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(221, 23);
            this.guna2HtmlLabel5.TabIndex = 77;
            this.guna2HtmlLabel5.Text = " LIFE CYCLE MANAGMNET";
            this.guna2HtmlLabel5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lifecyclemanagment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 532);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.childpanal);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "lifecyclemanagment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "lifecyclemanagment";
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel childpanal;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Button btnhard;
        private Guna.UI2.WinForms.Guna2Button btnsoft;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
    }
}