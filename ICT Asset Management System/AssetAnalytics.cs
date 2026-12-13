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
    public partial class AssetAnalytics : Form
    {


        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        private int selectedAnalyticsID = 0;
        public AssetAnalytics()
        {
            InitializeComponent();
            LoadAssetAnalytics();


        }



        private void LoadAssetAnalytics()
        {
            string query = "SELECT * FROM AssetAnalytics";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvAssetAnalytics.DataSource = dt;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO AssetAnalytics (AssetID, UtilizationRate, LifetimeCost, DowntimeHours, ReportDate) " +
                          "VALUES (@assetID, @utilization, @cost, @downtime, @date)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@assetID", txtAssetID.Text);
                cmd.Parameters.AddWithValue("@utilization", txtUtilizationRate.Text);
                cmd.Parameters.AddWithValue("@cost", txtLifetimeCost.Text);
                cmd.Parameters.AddWithValue("@downtime", txtDowntimeHours.Text);
                cmd.Parameters.AddWithValue("@date", dtpReportDate.Value);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Analytics record added.");
                LoadAssetAnalytics();
                ClearAnalyticsFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAnalyticsID > 0)
            {
                string query = "UPDATE AssetAnalytics SET AssetID=@assetID, UtilizationRate=@utilization, LifetimeCost=@cost, " +
                               "DowntimeHours=@downtime, ReportDate=@date WHERE AnalyticsID=@analyticsID";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@assetID", txtAssetID.Text);
                    cmd.Parameters.AddWithValue("@utilization", txtUtilizationRate.Text);
                    cmd.Parameters.AddWithValue("@cost", txtLifetimeCost.Text);
                    cmd.Parameters.AddWithValue("@downtime", txtDowntimeHours.Text);
                    cmd.Parameters.AddWithValue("@date", dtpReportDate.Value);
                    cmd.Parameters.AddWithValue("@analyticsID", selectedAnalyticsID);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Analytics record updated.");
                    LoadAssetAnalytics();
                    ClearAnalyticsFields();
                }
            }
            else
            {
                MessageBox.Show("Please select a record to update.");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAnalyticsID > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string query = "DELETE FROM AssetAnalytics WHERE AnalyticsID=@analyticsID";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@analyticsID", selectedAnalyticsID);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Analytics record deleted.");
                        LoadAssetAnalytics();
                        ClearAnalyticsFields();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }


        private void ClearAnalyticsFields()
        {
            txtAssetID.Clear();
            txtUtilizationRate.Clear();
            txtLifetimeCost.Clear();
            txtDowntimeHours.Clear();
            dtpReportDate.Value = DateTime.Now;
            
            //selectedAnalyticsID = 0;
        }

      
        private void dgvComplianceRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAssetAnalytics.Rows[e.RowIndex];
                selectedAnalyticsID = Convert.ToInt32(row.Cells["AnalyticsID"].Value);
                txtAssetID.Text = row.Cells["AssetID"].Value.ToString();
                txtUtilizationRate.Text = row.Cells["UtilizationRate"].Value.ToString();
                txtLifetimeCost.Text = row.Cells["LifetimeCost"].Value.ToString();
                txtDowntimeHours.Text = row.Cells["DowntimeHours"].Value.ToString();
                dtpReportDate.Value = Convert.ToDateTime(row.Cells["ReportDate"].Value);
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "ASSET ANALYICS";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvAssetAnalytics);
        }
    }
}
