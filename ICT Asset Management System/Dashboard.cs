using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ICT_Asset_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }


        public void loadform(object Form)
        {
            if (this.childpanal1.Controls.Count > 0)
                this.childpanal1.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.childpanal1.Controls.Add(f);
            this.childpanal1.Tag = f;
            f.Show();
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Open the LoginForm
            login loginForm = new login();
            loginForm.Show();

            // Optionally close the Dashboard form to free resources
            this.Close();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            // Confirm exit action with the user
            var confirmResult = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo);

            if (confirmResult == DialogResult.Yes)
            {
                // Exit the application
                Application.Exit();
            }
        }

        private void UserAssignment_Click(object sender, EventArgs e)
        {
            loadform(new UserAssignment());
        }

        private void assetmana_Click(object sender, EventArgs e)
        {
            loadform(new AssetManagementForm());
        }

        private void assetanaly_Click(object sender, EventArgs e)
        {
            loadform(new AssetAnalytics());
        }

        private void mainten_Click(object sender, EventArgs e)
        {
            loadform(new MaintenanceSupport());
        }

        private void assetlifecyc_Click(object sender, EventArgs e)
        {
            loadform(new lifecyclemanagment());
        }

        private void compli_Click(object sender, EventArgs e)
        {
            loadform(new ComplianceManagement());
        }
    }
}
