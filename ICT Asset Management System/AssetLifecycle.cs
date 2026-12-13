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
    public partial class AssetLifecycle : Form
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        public AssetLifecycle()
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
            dtpSupportContractExpiry.Value = DateTime.Now;
            // selectedUserID = -1;
        }




        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Assets (AssetName, AssetType, SerialNumber, PurchaseDate, Status, AssignedTo, WarrantyExpiry, SupportContractExpiry) " +
                           "VALUES (@name, @type, @serial, @purchaseDate, @status, @assignedTo, @warrantyExpiry, @supportExpiry)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", txtAssetName.Text);
                cmd.Parameters.AddWithValue("@type", txtAssetType.Text);
                cmd.Parameters.AddWithValue("@serial", txtSerialNumber.Text);
                cmd.Parameters.AddWithValue("@purchaseDate", dtpDeploymentDate.Value);
                cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);
                cmd.Parameters.AddWithValue("@warrantyExpiry", dtpMaintenanceDate.Value);
                cmd.Parameters.AddWithValue("@supportExpiry", dtpSupportContractExpiry.Value);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Asset added successfully.");
                LoadAssets();
                ClearForm();
            }
        }

        

        

       /* private void btnCalculate_Click(object sender, EventArgs e)
        {
            double purchasePrice = Convert.ToDouble(txtPurchasePrice.Text);
            double depreciationRate = Convert.ToDouble(txtDepreciationRate.Text) / 100;
            int yearsOwned = DateTime.Now.Year - dtpDeploymentDate.Value.Year;

            double depreciation = purchasePrice * Math.Pow(1 - depreciationRate, yearsOwned);
            MessageBox.Show($"Current value of the asset after depreciation: {depreciation:C}");
        }*/

        private void dgvAssets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAssets.Rows[e.RowIndex];
                txtAssetName.Text = row.Cells["AssetName"].Value.ToString();
                txtAssetType.Text = row.Cells["AssetType"].Value.ToString();
                txtSerialNumber.Text = row.Cells["SerialNumber"].Value.ToString();
                cboStatus.SelectedItem = row.Cells["Status"].Value.ToString();
                dtpDeploymentDate.Value = Convert.ToDateTime(row.Cells["PurchaseDate"].Value);
                dtpMaintenanceDate.Value = Convert.ToDateTime(row.Cells["WarrantyExpiry"].Value);
                dtpSupportContractExpiry.Value = Convert.ToDateTime(row.Cells["SupportContractExpiry"].Value);
                // Populate additional fields if needed
            }
        }

        private void AssetLifecyclemanagment_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Open the LoginForm
            AssetLifecyclemanagment AssetLifecyclemanagment = new AssetLifecyclemanagment();
            AssetLifecyclemanagment.Show();

            // Optionally close the Dashboard form to free resources
            this.Close();
            
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Asset Life cycle";  // Header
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
