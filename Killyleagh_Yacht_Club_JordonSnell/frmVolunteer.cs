using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Killyleagh_Yacht_Club_JordonSnell
{
    public partial class frmVolunteer : Form
    {
        string connectionString = @"Server=br-comp-sql\I50020076; Initial Catalog=KillyleaghVolunteers; Integrated Security = True;";
        //line to connect the SQL database to this form so it can call data
        public frmVolunteer()
        {
            InitializeComponent();
        }

        private void mnuVolunteerLogout_Click(object sender, EventArgs e)
        {
            //code for the log out button to return the user to the login screen
            DialogResult dr;
            dr = MessageBox.Show("Are you sure you want to log out?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                frmLogin sw = new frmLogin();
                this.Hide();
                sw.Show();
            }
        }

        private void btnVolunteerReturn_Click(object sender, EventArgs e)
        {
            //code for the log out button to return the user to the menu screen
            frmHome sw = new frmHome();
            this.Hide();
            sw.Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //various search procedures to work depending on which filter is selected: if "Forename" then any records where the forename matches the input will show, and so on
            if (cboFilter.Text == "Forename")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Forename = '" + txtSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboFilter.Text == "Surname")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Surname = '" + txtSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboFilter.Text == "Address")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where AddressLine1 = '" + txtSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboFilter.Text == "Town")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Town = '" + txtSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboFilter.Text == "County")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where County = '" + txtSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
        }

        private void cboRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //this allows the user to filter by role: if "First Aider" is selected then all records with "First Aider" as the role will show, and so on
            if (cboRoleFilter.Text == "National Race Officer")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "Regional Race Officer")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "Senior Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "Dinghy Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "Assistant Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "RIB Driver")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
            if (cboRoleFilter.Text == "First Aider")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Role = '" + cboRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvVolunteers.DataSource = dtbl;
            }
        }

        private void btnSearchClear_Click(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void btnSearchClear_Click_1(object sender, EventArgs e)
        {
            //procedure for the clear button to clear search inputs
            ClearSearch();
        }
        public void ClearSearch()
        {
            //clear procedure defined
            cboFilter.Text = "";
            txtSearch.Text = "";
            cboRoleFilter.Text = "";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            //this will show all records saved in the database on the grid view when the button is clicked
            SqlConnection sqlCon = new SqlConnection(connectionString);
            string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers";
            SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
            DataTable dtbl = new DataTable();
            sda.Fill(dtbl);
            dgvVolunteers.DataSource = dtbl;
        }

        private void btnVolunteerEdit_Click(object sender, EventArgs e)
        {
            frmAlter sw = new frmAlter();
            this.Hide();
            sw.Show();
        }
    }
}
