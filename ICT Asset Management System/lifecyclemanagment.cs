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
    public partial class lifecyclemanagment : Form
    {
        public lifecyclemanagment()
        {
            InitializeComponent();
        }

        public void loadform(object Form)
        {
            if (this.childpanal.Controls.Count > 0)
                this.childpanal.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.childpanal.Controls.Add(f);
            this.childpanal.Tag = f;
            f.Show();
        }

        private void btnsoft_Click(object sender, EventArgs e)
        {
            loadform(new AssetLifecycle());
        }

        private void btnhard_Click(object sender, EventArgs e)
        {

            loadform(new AssetLifecyclemanagment());
        }
    }
}
