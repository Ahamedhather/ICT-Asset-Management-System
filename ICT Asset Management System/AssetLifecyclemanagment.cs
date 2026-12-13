using DGVPrinterHelper;
using MySql.Data.MySqlClient;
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
    public partial class AssetLifecyclemanagment : Form
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        public AssetLifecyclemanagment()
        {
            InitializeComponent();
            LoadAssets();
        }

        private void LoadAssets()
        {
            string query = "SELECT * FROM Assets";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvAssets.DataSource = dt;
        }

        private void ClearForm()
        {
            txtAssetName.Clear();
            txtAssetType.Clear();
            txtSerialNumber.Clear();
            txtAssignedTo.Clear();
            txtAssignedTo.Clear();
            cboStatus.SelectedIndex = -1;
            //  txtStatus.Clear();
            dtpDeploymentDate.Value = DateTime.Now;
            dtpMaintenanceDate.Value = DateTime.Now;
            dtpUpgradeDate.Value = DateTime.Now;
            dtpDisposalDate.Value = DateTime.Now;
            // selectedUserID = -1;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Assets SET AssetName=@name, AssetType=@type, SerialNumber=@serial, " +
                           "Status=@status, DeploymentDate=@deployDate, MaintenanceDate=@maintainDate, " +
                           "UpgradeDate=@upgradeDate, DisposalDate=@disposeDate, AssignedTo=@assignedTo " +
                           "WHERE AssetID=@assetID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", txtAssetName.Text);
                cmd.Parameters.AddWithValue("@type", txtAssetType.Text);
                cmd.Parameters.AddWithValue("@serial", txtSerialNumber.Text);
                cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString());


                cmd.Parameters.AddWithValue("@deployDate", dtpDeploymentDate.Value);
                cmd.Parameters.AddWithValue("@maintainDate", dtpMaintenanceDate.Value);
                cmd.Parameters.AddWithValue("@upgradeDate", dtpUpgradeDate.Value);
                cmd.Parameters.AddWithValue("@disposeDate", dtpDisposalDate.Value);


                cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);
                cmd.Parameters.AddWithValue("@assetID", lblAssetID.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Asset updated successfully.");
                LoadAssets();
                ClearForm();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM Assets WHERE AssetID=@assetID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@assetID", lblAssetID.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Asset deleted successfully.");
                LoadAssets();
                ClearForm();
            }
        }

        private void dgvAssets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAssets.Rows[e.RowIndex];
                lblAssetID.Text = row.Cells["AssetID"].Value.ToString();
                txtAssetName.Text = row.Cells["AssetName"].Value.ToString();
                txtAssetType.Text = row.Cells["AssetType"].Value.ToString();
                txtSerialNumber.Text = row.Cells["SerialNumber"].Value.ToString();
                cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();

                // Use the actual database column names
                /* dtpDeploymentDate.Value = Convert.ToDateTime(row.Cells["DeploymentDate"].Value);
                 dtpMaintenanceDate.Value = Convert.ToDateTime(row.Cells["MaintenanceDate"].Value);
                 dtpUpgradeDate.Value = Convert.ToDateTime(row.Cells["UpgradeDate"].Value);
                 dtpDisposalDate.Value = Convert.ToDateTime(row.Cells["DisposalDate"].Value);*/

                dtpDeploymentDate.Value = row.Cells["DeploymentDate"].Value == DBNull.Value
            ? DateTime.Now // or use DateTime.MinValue or any default value you prefer
            : Convert.ToDateTime(row.Cells["DeploymentDate"].Value);

                dtpMaintenanceDate.Value = row.Cells["MaintenanceDate"].Value == DBNull.Value
                    ? DateTime.Now // or DateTime.MinValue
                    : Convert.ToDateTime(row.Cells["MaintenanceDate"].Value);

                dtpUpgradeDate.Value = row.Cells["UpgradeDate"].Value == DBNull.Value
                    ? DateTime.Now // or DateTime.MinValue
                    : Convert.ToDateTime(row.Cells["UpgradeDate"].Value);

                dtpDisposalDate.Value = row.Cells["DisposalDate"].Value == DBNull.Value
                    ? DateTime.Now // or DateTime.MinValue
                    : Convert.ToDateTime(row.Cells["DisposalDate"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Open the LoginForm
            AssetLifecycle AssetLifecycle = new AssetLifecycle();
            AssetLifecycle.Show();

            // Optionally close the Dashboard form to free resources
            this.Close();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = " Asset Life cycle Managment";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvAssets);
        }
    }
}
