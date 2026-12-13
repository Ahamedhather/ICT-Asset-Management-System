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
    public partial class UserAssignment : Form
    {

        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        private int selectedUserID = -1;

        public UserAssignment()
        {
            InitializeComponent();
            LoadUserAssignments();
        }



        private void LoadUserAssignments()
        {
            string query = "SELECT * FROM UserAssignments";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dgvUserAssignments.DataSource = dt;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO UserAssignments (UserName, Password, Role, Department, AssetAssigned, AccessLevel, AssignedBy, DateAssigned) " +
                          "VALUES (@userName, @password, @role, @department, @assetAssigned, @accessLevel, @assignedBy, @dateAssigned)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@userName", txtUserName.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text); // Add password
                cmd.Parameters.AddWithValue("@role", txtRole.Text);
                cmd.Parameters.AddWithValue("@department", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@assetAssigned", txtAssetAssigned.Text);
                cmd.Parameters.AddWithValue("@accessLevel", cmbAccessLevel.SelectedItem);
                cmd.Parameters.AddWithValue("@assignedBy", txtAssignedBy.Text);
                cmd.Parameters.AddWithValue("@dateAssigned", dtpDateAssigned.Value);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("User assignment added successfully.");
                LoadUserAssignments();
                ClearForm();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1) return;

            string query = "UPDATE UserAssignments SET UserName=@userName, Password=@password, Role=@role, Department=@department, " +
                           "AssetAssigned=@assetAssigned, AccessLevel=@accessLevel, AssignedBy=@assignedBy, DateAssigned=@dateAssigned WHERE UserID=@userID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@userName", txtUserName.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text); // Update password
                cmd.Parameters.AddWithValue("@role", txtRole.Text);
                cmd.Parameters.AddWithValue("@department", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@assetAssigned", txtAssetAssigned.Text);
                cmd.Parameters.AddWithValue("@accessLevel", cmbAccessLevel.SelectedItem);
                cmd.Parameters.AddWithValue("@assignedBy", txtAssignedBy.Text);
                cmd.Parameters.AddWithValue("@dateAssigned", dtpDateAssigned.Value);
                cmd.Parameters.AddWithValue("@userID", selectedUserID);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("User assignment updated successfully.");
                LoadUserAssignments();
                ClearForm();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1) return;

            string query = "DELETE FROM UserAssignments WHERE UserID=@userID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@userID", selectedUserID);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("User assignment deleted successfully.");
                LoadUserAssignments();
                ClearForm();
            }
        }





        private void dgvMaintenanceRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUserAssignments.Rows[e.RowIndex];
                selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);
                txtUserName.Text = row.Cells["UserName"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
                txtRole.Text = row.Cells["Role"].Value.ToString();
                txtDepartment.Text = row.Cells["Department"].Value.ToString();
                txtAssetAssigned.Text = row.Cells["AssetAssigned"].Value.ToString();
                cmbAccessLevel.SelectedItem = row.Cells["AccessLevel"].Value.ToString();
                txtAssignedBy.Text = row.Cells["AssignedBy"].Value.ToString();
                dtpDateAssigned.Value = Convert.ToDateTime(row.Cells["DateAssigned"].Value);
            }
        }

        private void ClearForm()
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtRole.Clear();
            txtDepartment.Clear();
            txtAssetAssigned.Clear();
            cmbAccessLevel.SelectedIndex = -1;
            txtAssignedBy.Clear();
            dtpDateAssigned.Value = DateTime.Now;
            selectedUserID = -1;
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "User Assignments";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.dgvUserAssignments);
        }
    }
}
