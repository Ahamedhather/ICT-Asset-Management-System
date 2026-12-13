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
    public partial class MaintenanceSupport : Form
    {

        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");


        public MaintenanceSupport()
        {
            InitializeComponent();
            LoadMaintenanceRecords();
        }


        private void LoadMaintenanceRecords()
        {
            string query = "SELECT * FROM MaintenanceSupportRecords";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvMaintenanceRecords.DataSource = dt;
        }


        private void ClearFields()
        {
            txtAssetID.Clear();
            dtpMaintenanceDate.Value = DateTime.Now;
            cmbMaintenanceType.SelectedIndex = -1;  // Reset to no selection
            txtDescription.Clear();
            cmbStatus.SelectedIndex = -1;           // Reset to no selection
            txtReportedBy.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO MaintenanceSupportRecords (AssetID, MaintenanceDate, MaintenanceType, Description, Status, ReportedBy) " +
                           "VALUES (@assetID, @date, @type, @description, @status, @reportedBy)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@assetID", txtAssetID.Text);
                cmd.Parameters.AddWithValue("@date", dtpMaintenanceDate.Value);
                cmd.Parameters.AddWithValue("@type", cmbMaintenanceType.SelectedItem);
                cmd.Parameters.AddWithValue("@description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem);
                cmd.Parameters.AddWithValue("@reportedBy", txtReportedBy.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Maintenance record added successfully.");
                LoadMaintenanceRecords();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMaintenanceRecords.SelectedRows.Count > 0)
            {
                int recordID = Convert.ToInt32(dgvMaintenanceRecords.SelectedRows[0].Cells[0].Value);

                string query = "UPDATE MaintenanceSupportRecords SET AssetID=@assetID, MaintenanceDate=@date, MaintenanceType=@type, " +
                               "Description=@description, Status=@status, ReportedBy=@reportedBy WHERE RecordID=@recordID";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@assetID", txtAssetID.Text);
                    cmd.Parameters.AddWithValue("@date", dtpMaintenanceDate.Value);
                    cmd.Parameters.AddWithValue("@type", cmbMaintenanceType.SelectedItem);
                    cmd.Parameters.AddWithValue("@description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem);
                    cmd.Parameters.AddWithValue("@reportedBy", txtReportedBy.Text);
                    cmd.Parameters.AddWithValue("@recordID", recordID);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Maintenance record updated successfully.");
                    LoadMaintenanceRecords();
                    ClearFields();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMaintenanceRecords.SelectedRows.Count > 0)
            {
                int recordID = Convert.ToInt32(dgvMaintenanceRecords.SelectedRows[0].Cells[0].Value);

                string query = "DELETE FROM MaintenanceSupportRecords WHERE RecordID=@recordID";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@recordID", recordID);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Maintenance record deleted successfully.");
                    LoadMaintenanceRecords();
                    ClearFields();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        private void dgvMaintenanceRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the user clicked on a row
            {
                DataGridViewRow row = dgvMaintenanceRecords.Rows[e.RowIndex];
                txtAssetID.Text = row.Cells["AssetID"].Value.ToString();
                dtpMaintenanceDate.Value = Convert.ToDateTime(row.Cells["MaintenanceDate"].Value);
                cmbMaintenanceType.SelectedItem = row.Cells["MaintenanceType"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
                cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
                txtReportedBy.Text = row.Cells["ReportedBy"].Value.ToString();
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Maintenance Records";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvMaintenanceRecords);
        }
    }
}
