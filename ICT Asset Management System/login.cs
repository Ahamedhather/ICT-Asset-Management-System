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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void Login(string userName, string password)
        {
            string connectionString = "server=localhost;username=root;password=;database=asset";

            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                string query = "SELECT * FROM UserAssignments WHERE UserName = @UserName AND Password = @Password";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    con.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string role = reader["Role"].ToString();
                        string accessLevel = reader["AccessLevel"].ToString();
                        MessageBox.Show("Login Successful!");

                        // Further processing based on role and access level
                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();

                        // Optionally hide the Login form
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text;
            string password = txtPassword.Text;
            Login(userName, password);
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
    }
}
