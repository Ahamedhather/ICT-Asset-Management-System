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
    public partial class SoftwareAssets : Form
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");
        private string connectionString = "server=localhost;database=asset;username=root;Password=;";


        public SoftwareAssets()
        {
            InitializeComponent();
            LoadSoftwareAssets();

        }
        private void LoadSoftwareAssets()
        {
            string query = "SELECT * FROM SoftwareAssets";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            // Remove any reference to ExpiryDate since it has been deleted from the table
            dgvSoftwareAssets.DataSource = dt; // Bind the DataTable to DataGridView
        }



        /*  private void LoadSoftwareAssets()
          {
              string query = "SELECT * FROM SoftwareAssets";
              MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
              DataTable dt = new DataTable();
              adapter.Fill(dt);

              // Try to parse the date column to handle invalid formats
              foreach (DataRow row in dt.Rows)
              {
                  if (row["ExpiryDate"] != DBNull.Value)
                  {
                      DateTime expiryDate;
                      bool isValidDate = DateTime.TryParse(row["ExpiryDate"].ToString(), out expiryDate);
                      if (!isValidDate)
                      {
                          // Handle invalid date format, set to default or null
                          row["ExpiryDate"] = DBNull.Value; // Set it to DBNull if the date is invalid
                      }
                  }
              }

              dgvSoftwareAssets.DataSource = dt; // Bind the DataTable to DataGridView



              *//*            string query = "SELECT * FROM SoftwareAssets ";
                          MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                          DataTable dt = new DataTable();
                          adapter.Fill(dt);
                          dgvSoftwareAssets.DataSource = dt;*//*




          }*/




        private void ClearForm()
        {
            softwareName.Clear();
            licenseKey.Clear();
            maxUsers.Clear();
            assignedTo.Clear();
            expiryDate.Value = DateTime.Now;
        }



        private void btnadd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO SoftwareAssets (SoftwareName, LicenseKey, MaxUsers, AssignedTo) " +
                            "VALUES (@softwareName, @licenseKey, @maxUsers, @assignedTo)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@softwareName", softwareName.Text);
                cmd.Parameters.AddWithValue("@licenseKey", licenseKey.Text);
                
                cmd.Parameters.AddWithValue("@maxUsers", maxUsers.Text);
                cmd.Parameters.AddWithValue("@assignedTo", assignedTo.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Software asset added successfully.");
                LoadSoftwareAssets();
                ClearForm();
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            string query = "UPDATE SoftwareAssets SET SoftwareName=@softwareName, LicenseKey=@licenseKey," +
                   "MaxUsers=@maxUsers, AssignedTo=@assignedTo WHERE SoftwareID=@softwareID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@softwareID", softwareID);
                cmd.Parameters.AddWithValue("@softwareName", softwareName);
                cmd.Parameters.AddWithValue("@licenseKey", licenseKey);
            
                cmd.Parameters.AddWithValue("@maxUsers", maxUsers);
                cmd.Parameters.AddWithValue("@assignedTo", assignedTo);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Software asset updated successfully.");
                LoadSoftwareAssets();
                ClearForm();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM SoftwareAssets WHERE SoftwareID=@softwareID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@softwareID", softwareID);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Software asset deleted successfully.");
                LoadSoftwareAssets();
                ClearForm();
            }
        }

        private void softdvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
             if (e.RowIndex >= 0) // Ensure a row is selected
             {
                 // Get the selected row
                 DataGridViewRow row = dgvSoftwareAssets.Rows[e.RowIndex];

                 // Populate fields with values from the selected row
                 softwareID.Text = row.Cells["SoftwareID"].Value.ToString();
                 softwareName.Text = row.Cells["SoftwareName"].Value.ToString();
                 licenseKey.Text = row.Cells["LicenseKey"].Value.ToString();
              //   expiryDate.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                 maxUsers.Text = row.Cells["MaxUsers"].Value.ToString();
                 assignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
             }

            /*if (e.RowIndex >= 0) // Ensure a row is selected
            {
                DataGridViewRow row = dgvSoftwareAssets.Rows[e.RowIndex];

                // Populate fields with values from the selected row
                softwareID.Text = row.Cells["SoftwareID"].Value.ToString();
                softwareName.Text = row.Cells["SoftwareName"].Value.ToString();
                licenseKey.Text = row.Cells["LicenseKey"].Value.ToString();

                // Handle ExpiryDate safely, checking for NULL or invalid dates
                if (row.Cells["ExpiryDate"].Value != DBNull.Value && DateTime.TryParse(row.Cells["ExpiryDate"].Value.ToString(), out DateTime expiryDateValue))
                {
                    expiryDate.Value = expiryDateValue;
                }
                else
                {
                    expiryDate.Value = DateTime.Now; // Default value if date is invalid
                }

                maxUsers.Text = row.Cells["MaxUsers"].Value.ToString();
                assignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
            }*/
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Software Assets";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvSoftwareAssets);
        }
    }
}
