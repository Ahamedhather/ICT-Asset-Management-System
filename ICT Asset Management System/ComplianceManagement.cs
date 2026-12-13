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
    public partial class ComplianceManagement : Form
    {



        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        public ComplianceManagement()
        {
            InitializeComponent();
            LoadComplianceRecords();
        }


        private void LoadComplianceRecords()
        {
            string query = "SELECT * FROM ComplianceRecords";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvComplianceRecords.DataSource = dt;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO ComplianceRecords (ComplianceType, Description, ComplianceDate, Status, AssignedTo) " +
                   "VALUES (@type, @desc, @date, @status, @assigned)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@type", txtComplianceType.Text);
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@date", dtpComplianceDate.Value);
                cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@assigned", txtAssignedTo.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Compliance record added successfully.");
                LoadComplianceRecords();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE ComplianceRecords SET ComplianceType=@type, Description=@desc, ComplianceDate=@date, " +
                   "Status=@status, AssignedTo=@assigned WHERE ComplianceID=@id";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@id", selectedComplianceID);
                cmd.Parameters.AddWithValue("@type", txtComplianceType.Text);
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@date", dtpComplianceDate.Value);
                cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@assigned", txtAssignedTo.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Compliance record updated successfully.");
                LoadComplianceRecords();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM ComplianceRecords WHERE ComplianceID=@id";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@id", selectedComplianceID);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Compliance record deleted successfully.");
                LoadComplianceRecords();
                ClearFields();
            }
        }

        private int selectedComplianceID;

        private void dgvMaintenanceRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvComplianceRecords.Rows[e.RowIndex];
                selectedComplianceID = Convert.ToInt32(row.Cells["ComplianceID"].Value);
                txtComplianceType.Text = row.Cells["ComplianceType"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
                dtpComplianceDate.Value = Convert.ToDateTime(row.Cells["ComplianceDate"].Value);
                cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
                txtAssignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
            }
        }


        private void ClearFields()
        {
            txtComplianceType.Clear();
            txtDescription.Clear();
            dtpComplianceDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
            txtAssignedTo.Clear();
            selectedComplianceID = 0;
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {

            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Compliance Management ";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvComplianceRecords);
        }
    }
}
