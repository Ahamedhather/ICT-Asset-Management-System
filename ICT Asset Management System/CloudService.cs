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
    public partial class CloudService : Form
    {

        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        public CloudService()
        {
            InitializeComponent();
            //LoadCloudServices();
            softdvg.CellClick += softdvg_CellClick;
            DGVPrinter printer = new DGVPrinter();
            LoadCloudServicesData();
        }


        /* private void ClearForm()
         {
             txtServiceName.Clear();
             txtProvider.Clear();
            // maxUsers.Clear();
             txtAssignedTo.Clear();
             // txtAssetAssigned.Clear();
             // cmbAccessLevel.SelectedIndex = -1;
             //  txtStatus.Clear();
             dtpSubscriptionStart.Value = DateTime.Now;
             dtpSubscriptionEnd.Value = DateTime.Now;
             // selectedUserID = -1;
         }




         private void LoadCloudServices()
         {
             string query = "SELECT * FROM CloudServices";
             MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
             DataTable dt = new DataTable();
             adapter.Fill(dt);
             softdvg.DataSource = dt;
         }*/

        private void LoadCloudServicesData()
        {
            string query = "SELECT * FROM CloudServices";
            MySqlDataAdapter sda = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            softdvg.DataSource = dt;
        }

        private void ClearFields()
        {
            txtServiceID.Clear();
            txtServiceName.Clear();
            txtProvider.Clear();
            dtpSubscriptionDate.Value = DateTime.Now;
            dtpExpiryDate.Value = DateTime.Now;
            txtAssignedUsers.Clear();
        }

        private void AddCloudService()
        {
            try
            {
                string query = "INSERT INTO CloudServices (ServiceName, Provider, SubscriptionDate, ExpiryDate, AssignedUsers) " +
                               "VALUES (@ServiceName, @Provider, @SubscriptionDate, @ExpiryDate, @AssignedUsers)";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@ServiceName", txtServiceName.Text);
                cmd.Parameters.AddWithValue("@Provider", txtProvider.Text);
                cmd.Parameters.AddWithValue("@SubscriptionDate", dtpSubscriptionDate.Value);
                cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value);
                cmd.Parameters.AddWithValue("@AssignedUsers", txtAssignedUsers.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
                LoadCloudServicesData();
                ClearFields();
                MessageBox.Show("Service Added Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateCloudService()
        {
            try
            {
                string query = "UPDATE CloudServices SET ServiceName = @ServiceName, Provider = @Provider, " +
                               "SubscriptionDate = @SubscriptionDate, ExpiryDate = @ExpiryDate, AssignedUsers = @AssignedUsers " +
                               "WHERE ServiceID = @ServiceID";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@ServiceID", Convert.ToInt32(txtServiceID.Text));
                cmd.Parameters.AddWithValue("@ServiceName", txtServiceName.Text);
                cmd.Parameters.AddWithValue("@Provider", txtProvider.Text);
                cmd.Parameters.AddWithValue("@SubscriptionDate", dtpSubscriptionDate.Value);
                cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value);
                cmd.Parameters.AddWithValue("@AssignedUsers", txtAssignedUsers.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
                LoadCloudServicesData();
                ClearFields();
                MessageBox.Show("Service Updated Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void DeleteCloudService()
        {
            try
            {
                string query = "DELETE FROM CloudServices WHERE ServiceID = @ServiceID";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@ServiceID", Convert.ToInt32(txtServiceID.Text));

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();
                LoadCloudServicesData();
                ClearFields();
                MessageBox.Show("Service Deleted Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnadd_Click(object sender, EventArgs e)
        {
            /*string query = "INSERT INTO CloudServices (ServiceName, Provider, SubscriptionStart, SubscriptionEnd, Status, AssignedTo) " +
                           "VALUES (@name, @provider, @start, @end, @status, @assignedTo)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", txtServiceName.Text);
                cmd.Parameters.AddWithValue("@provider", txtProvider.Text);
                cmd.Parameters.AddWithValue("@start", dtpSubscriptionStart.Value);
                cmd.Parameters.AddWithValue("@end", dtpSubscriptionEnd.Value);
              
                cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Cloud service added successfully.");
                LoadCloudServices();
                ClearForm();
            }*/
            AddCloudService();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            /* string query = "UPDATE CloudServices SET ServiceName=@name, Provider=@provider, SubscriptionDate=@start, " +
                           " Status=@status, AssignedTo=@assignedTo WHERE ServiceID=@serviceID";
             using (MySqlCommand cmd = new MySqlCommand(query, connection))
             {
                 cmd.Parameters.AddWithValue("@name", txtServiceName.Text);
                 cmd.Parameters.AddWithValue("@provider", txtProvider.Text);
                 cmd.Parameters.AddWithValue("@start", dtpSubscriptionStart.Value);
                 cmd.Parameters.AddWithValue("@end", dtpSubscriptionEnd.Value);  

                 cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);
                 cmd.Parameters.AddWithValue("@serviceID", lblServiceID.Text); // Assuming lblServiceID holds the ID

                 connection.Open();
                 cmd.ExecuteNonQuery();
                 connection.Close();

                 MessageBox.Show("Cloud service updated successfully.");
                 LoadCloudServices();
                 ClearForm();
             }*/
            UpdateCloudService();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            /* string query = "DELETE FROM CloudServices WHERE ServiceID=@serviceID";
             using (MySqlCommand cmd = new MySqlCommand(query, connection))
             {
                 cmd.Parameters.AddWithValue("@serviceID", lblServiceID.Text); // Assuming lblServiceID holds the ID

                 connection.Open();
                 cmd.ExecuteNonQuery();
                 connection.Close();

                 MessageBox.Show("Cloud service deleted successfully.");
                 LoadCloudServices();
                 ClearForm();
             }*/
            DeleteCloudService();
        }

        private void softdvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            /*if (e.RowIndex >= 0) // Ensure the click is on a valid row
            {
                DataGridViewRow row = softdvg.Rows[e.RowIndex];
                lblServiceID.Text = row.Cells["ServiceID"].Value.ToString(); // Assuming lblServiceID is used to store ServiceID
                txtServiceName.Text = row.Cells["ServiceName"].Value.ToString();
                txtProvider.Text = row.Cells["Provider"].Value.ToString();
                dtpSubscriptionStart.Value = Convert.ToDateTime(row.Cells["SubscriptionStart"].Value);
                dtpSubscriptionEnd.Value = Convert.ToDateTime(row.Cells["SubscriptionEnd"].Value);
               
                txtAssignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
            }*/

            /*if (e.RowIndex >= 0) // Ensure the click is on a valid row
            {
                DataGridViewRow row = softdvg.Rows[e.RowIndex];

                // Check if the required columns exist
                if (softdvg.Columns.Contains("ServiceID") &&
                    softdvg.Columns.Contains("ServiceName") &&
                    softdvg.Columns.Contains("Provider") &&
                    softdvg.Columns.Contains("SubscriptionStart") &&
                    softdvg.Columns.Contains("SubscriptionEnd") &&
                    softdvg.Columns.Contains("AssignedTo"))
                {
                    lblServiceID.Text = row.Cells["ServiceID"].Value.ToString();
                    txtServiceName.Text = row.Cells["ServiceName"].Value.ToString();
                    txtProvider.Text = row.Cells["Provider"].Value.ToString();

                    // Handle DBNull values for date columns to avoid InvalidCastException
                    dtpSubscriptionStart.Value = row.Cells["SubscriptionStart"].Value == DBNull.Value
                        ? DateTime.Now
                        : Convert.ToDateTime(row.Cells["SubscriptionStart"].Value);

                    dtpSubscriptionEnd.Value = row.Cells["SubscriptionEnd"].Value == DBNull.Value
                        ? DateTime.Now
                        : Convert.ToDateTime(row.Cells["SubscriptionEnd"].Value);

                    txtAssignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
                }
                else
                {
                    MessageBox.Show("Required columns are missing.");
                }
            }*/

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = softdvg.Rows[e.RowIndex];
                txtServiceID.Text = row.Cells["ServiceID"].Value.ToString();
                txtServiceName.Text = row.Cells["ServiceName"].Value.ToString();
                txtProvider.Text = row.Cells["Provider"].Value.ToString();
                dtpSubscriptionDate.Value = Convert.ToDateTime(row.Cells["SubscriptionDate"].Value);
                dtpExpiryDate.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                txtAssignedUsers.Text = row.Cells["AssignedUsers"].Value.ToString();
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Cloud Service ";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.softdvg);
        }
    }
}
