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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using DGVPrinterHelper;

namespace ICT_Asset_Management_System
{
    public partial class HardwareAsset : Form
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;database=asset;username=root;Password=;");

        public HardwareAsset()
        {
            InitializeComponent();

            /*string connectionString = "server=localhost;user=root;database=ICTAssetDB;password=your_password";
           // MySqlConnection connection = new MySqlConnection(connectionString);*/

            LoadHardwareAssets();
            harddvg.CellClick += harddvg_CellClick; // Attach the CellClick event

        }



        private void LoadHardwareAssets()
        {
            string query = "SELECT * FROM HardwareAssets";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            harddvg.DataSource = dt;
        }


        private void ClearForm()
        {
            txtAssetName.Clear();
            txtAssetType.Clear();
            txtAssignedTo.Clear();
            txtSerialNumber.Clear();
           // txtAssetAssigned.Clear();
            // cmbAccessLevel.SelectedIndex = -1;
            txtStatus.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
           // selectedUserID = -1;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO HardwareAssets (AssetName, AssetType, SerialNumber, PurchaseDate, Status, AssignedTo) " +
                           "VALUES (@name, @type, @serial, @purchaseDate, @status, @assignedTo)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", txtAssetName.Text);
                cmd.Parameters.AddWithValue("@type", txtAssetType.Text);
                cmd.Parameters.AddWithValue("@serial", txtSerialNumber.Text);
                cmd.Parameters.AddWithValue("@purchaseDate", dtpPurchaseDate.Value);
                cmd.Parameters.AddWithValue("@status", txtStatus.Text);
                cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Hardware asset added successfully.");
                LoadHardwareAssets();
                ClearForm();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string query = "UPDATE HardwareAssets SET AssetName=@name, AssetType=@type, SerialNumber=@serial, " +
                            "PurchaseDate=@purchaseDate, Status=@status, AssignedTo=@assignedTo WHERE AssetID=@assetID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", txtAssetName.Text);
                cmd.Parameters.AddWithValue("@type", txtAssetType.Text);
                cmd.Parameters.AddWithValue("@serial", txtSerialNumber.Text);
                cmd.Parameters.AddWithValue("@purchaseDate", dtpPurchaseDate.Value);
                cmd.Parameters.AddWithValue("@status", txtStatus.Text);
                cmd.Parameters.AddWithValue("@assignedTo", txtAssignedTo.Text);
                cmd.Parameters.AddWithValue("@assetID", lblAssetID.Text); // Assuming lblAssetID holds the ID

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Hardware asset updated successfully.");
                LoadHardwareAssets();
                ClearForm();
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM HardwareAssets WHERE AssetID=@assetID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@assetID", lblAssetID.Text); // Assuming lblAssetID holds the ID

                connection.Open();
                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Hardware asset deleted successfully.");
                LoadHardwareAssets();
                ClearForm();
            }

        }

        private void harddvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the click is on a valid row
            {
                DataGridViewRow row = harddvg.Rows[e.RowIndex];
                lblAssetID.Text = row.Cells["AssetID"].Value.ToString(); // Assuming lblAssetID is used to store AssetID
                txtAssetName.Text = row.Cells["AssetName"].Value.ToString();
                txtAssetType.Text = row.Cells["AssetType"].Value.ToString();
                txtSerialNumber.Text = row.Cells["SerialNumber"].Value.ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(row.Cells["PurchaseDate"].Value);
                txtStatus.Text = row.Cells["Status"].Value.ToString();
                txtAssignedTo.Text = row.Cells["AssignedTo"].Value.ToString();
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Hardware Asset";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.harddvg);
        }
    }
}
