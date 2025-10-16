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
    public partial class frmAlter : Form
    {
        string connectionString = @"Server=br-comp-sql\I50020076; Initial Catalog=KillyleaghVolunteers; Integrated Security = True;";
        //line to connect the SQL database to this form so it can call data
        public frmAlter()
        {
            InitializeComponent();
        }

        private void btnAlterReturn_Click(object sender, EventArgs e)
        {
            //code for the log out button to return the user to the menu screen
            DialogResult dr;
            dr = MessageBox.Show("Are you sure you want to return to the menu? \n\nAny unsaved edits will be lost.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                frmHome sw = new frmHome();
                this.Hide();
                sw.Show();
            }
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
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

        private void frmAlter_Load(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void lblFilter_Click(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void btnEditSearch_Click(object sender, EventArgs e)
        {
            //various search procedures to work depending on which filter is selected: if "Forename" then any records where the forename matches the input will show, and so on
            if (cboEditFilter.Text == "Forename")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Forename = '" + txtEditSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditFilter.Text == "Surname")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Surname = '" + txtEditSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditFilter.Text == "Address")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where AddressLine1 = '" + txtEditSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditFilter.Text == "Town")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where Town = '" + txtEditSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditFilter.Text == "County")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "Select * from Volunteers Where County = '" + txtEditSearch.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            //this will show all records saved in the database on the grid view when the button is clicked
            SqlConnection sqlCon = new SqlConnection(connectionString);
            string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers;";
            SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
            DataTable dtbl = new DataTable();
            sda.Fill(dtbl);
            dgvEditVolunteers.DataSource = dtbl;
        }

        private void cboEditRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //this allows the user to filter by role: if "First Aider" is selected then all records with "First Aider" as the role will show, and so on
            if (cboEditRoleFilter.Text == "National Race Officer")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "Regional Race Officer")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "Senior Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "Dinghy Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "Assistant Instructor")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "RIB Driver")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
            if (cboEditRoleFilter.Text == "First Aider")
            {
                SqlConnection sqlCon = new SqlConnection(connectionString);
                string query = "SELECT [Volunteer ID], Forename, Surname, DOB, Role FROM Volunteers WHERE Role = '" + cboEditRoleFilter.Text.ToLower().Trim() + "'";
                SqlDataAdapter sda = new SqlDataAdapter(query, sqlCon);
                DataTable dtbl = new DataTable();
                sda.Fill(dtbl);
                dgvEditVolunteers.DataSource = dtbl;
            }
        }

        private void btnEditClear_Click(object sender, EventArgs e)
        {
            //procedure for the clear button to clear search inputs
            ClearSearch();
        }
        public void ClearSearch()
        {
            //clear procedure defined
            cboEditFilter.Text = "";
            txtEditSearch.Text = "";
            cboEditRoleFilter.Text = "";
            txtEdit.Text = "";
            txtDelete.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(!(txtDelete.Text == string.Empty))
            {
                //code for the delete button to delete a record
                DialogResult dr;
                dr = MessageBox.Show("Are you sure you want to delete record #" + txtDelete.Text + "?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)   //if yes the deletion will go ahead
                {
                    SqlConnection con = new SqlConnection(connectionString);
                    string query = "DELETE from Volunteers where [Volunteer ID] = '" + this.txtDelete.Text + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader myreader;
                    try
                    {
                        con.Open();
                        myreader = cmd.ExecuteReader();
                        MessageBox.Show("Deletion successful\n\nRecord #" + txtDelete.Text + " has been deleted", "Notification");
                        while (myreader.Read())
                        {
                        }
                        con.Close();
                    }
                    catch (Exception ec)
                    {
                        MessageBox.Show(ec.Message);
                    }
                }
                if (dr == DialogResult.No)   //if no the deletion is cancelled
                {
                    MessageBox.Show("Deletion cancelled\n\nRecord #" + txtDelete.Text + " has not been deleted", "Notification");
                    ClearSearch();
                }
            }
            else
            {
                //prompting the user to enter a volunteer ID if none has been entered
                MessageBox.Show("Please type the ID of the record you wish to delete into the search bar then try again", "Notification");
            }
            ClearSearch();   //clears the delete search bar
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!(txtEdit.Text == string.Empty))
            {
                //procedure for enabling all edit textboxes and datetimepickers
                txtEditForename.Enabled = true;
                txtEditSurname.Enabled = true;
                dtpEditDOB.Enabled = true;
                txtEditAddress1.Enabled = true;
                txtEditAddress2.Enabled = true;
                txtEditTown.Enabled = true;
                txtEditCounty.Enabled = true;
                txtEditPostcode.Enabled = true;
                txtEditTelephone.Enabled = true;
                txtEditMobile.Enabled = true;
                txtEditEmail.Enabled = true;
                dtpEditQual1.Enabled = true;
                dtpEditQual2.Enabled = true;
                dtpEditQual3.Enabled = true;
                dtpEditQual4.Enabled = true;
                dtpEditQual5.Enabled = true;
            }
            else
            {
                MessageBox.Show("Please type the ID of the record you wish to edit, click 'View', then try again", "Notification");
            }
        }

        private void txtEditTown_TextChanged(object sender, EventArgs e)   //created by mistake, ignore
        {  

        }

        private void txtEditEmail_TextChanged(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (!(txtEdit.Text == string.Empty))
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                string query = "Select * from Volunteers where [Volunteer ID] = '" + this.txtEdit.Text + "'";  //will read the inputeed volunteer ID and find a record to match
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader myreader = myreader = cmd.ExecuteReader();
                try
                {
                    while (myreader.Read())   //will read the database and populate the textboxes with the data assigned to the selected volunteer ID
                    {
                        txtEditForename.Text = myreader["Forename"].ToString();
                        txtEditSurname.Text = myreader["Surname"].ToString();
                        dtpEditDOB.Text = myreader["DOB"].ToString();
                        txtEditAddress1.Text = myreader["AddressLine1"].ToString();
                        txtEditAddress2.Text = myreader["AddressLine2"].ToString();
                        txtEditTown.Text = myreader["Town"].ToString();
                        txtEditCounty.Text = myreader["County"].ToString();
                        txtEditPostcode.Text = myreader["Postcode"].ToString();
                        txtEditTelephone.Text = myreader["Telephone"].ToString();
                        txtEditMobile.Text = myreader["Mobile"].ToString();
                        txtEditEmail.Text = myreader["Email"].ToString();
                        txtReadRole.Text = myreader["Role"].ToString();
                        if (txtReadRole.Text == "National Race Officer")
                        {
                            lblReadQual1.Text = "Race Officer Validation";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "First Aid";
                            dtpEditQual2.Visible = true;
                            lblReadQual3.Text = "VHF Certificate";
                            dtpEditQual3.Visible = true;
                            lblReadQual4.Text = "Powerboard Level 2";
                            dtpEditQual4.Visible = true;
                            lblReadQual5.Text = "";
                        }
                        if (txtReadRole.Text == "Regional Race Officer")
                        {
                            lblReadQual1.Text = "Race Officer Validation";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "First Aid";
                            dtpEditQual2.Visible = true;
                            lblReadQual3.Text = "VHF Certificate";
                            dtpEditQual3.Visible = true;
                            lblReadQual4.Text = "Powerboard Level 2";
                            dtpEditQual4.Visible = true;
                            lblReadQual5.Text = "";
                        }
                        if (txtReadRole.Text == "Senior Instructor")
                        {
                            lblReadQual1.Text = "Instructor Validation";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "First Aid";
                            dtpEditQual2.Visible = true;
                            lblReadQual3.Text = "VHF Certificate";
                            dtpEditQual3.Visible = true;
                            lblReadQual4.Text = "Powerboard Level 2";
                            dtpEditQual4.Visible = true;
                            lblReadQual5.Text = "Child Protection";
                            dtpEditQual5.Visible = true;
                        }
                        if (txtReadRole.Text == "Dinghy Instructor")
                        {
                            lblReadQual1.Text = "Instructor Validation";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "First Aid";
                            dtpEditQual2.Visible = true;
                            lblReadQual3.Text = "VHF Certificate";
                            dtpEditQual3.Visible = true;
                            lblReadQual4.Text = "Powerboard Level 2";
                            dtpEditQual4.Visible = true;
                            lblReadQual5.Text = "Child Protection";
                            dtpEditQual5.Visible = true;
                        }
                        if (txtReadRole.Text == "Assistant Instructor")
                        {
                            lblReadQual1.Text = "Powerboard Level 2";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "Child Protection";
                            dtpEditQual2.Visible = true;
                            lblReadQual3.Text = "";
                            lblReadQual4.Text = "";
                            lblReadQual5.Text = "";
                        }
                        if (txtReadRole.Text == "RIB Driver")
                        {
                            lblReadQual1.Text = "Powerboard Level 2";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "";
                            lblReadQual3.Text = "";
                            lblReadQual4.Text = "";
                            lblReadQual5.Text = "";
                        }
                        if (txtReadRole.Text == "First Aider")
                        {
                            lblReadQual1.Text = "First Aid";
                            dtpEditQual1.Visible = true;
                            lblReadQual2.Text = "";
                            lblReadQual3.Text = "";
                            lblReadQual4.Text = "";
                            lblReadQual5.Text = "";
                        }
                        dtpEditQual1.Text = myreader["Qual1Date"].ToString();
                        dtpEditQual2.Text = myreader["Qual2Date"].ToString();
                        dtpEditQual3.Text = myreader["Qual3Date"].ToString();
                        dtpEditQual4.Text = myreader["Qual4Date"].ToString();
                        dtpEditQual5.Text = myreader["Qual5Date"].ToString();
                    }
                    con.Close();
                }
                catch (Exception ec)
                {
                    MessageBox.Show(ec.Message);
                }

            }
            else
            {
                //prompting the user to enter a volunteer ID if none has been entered
                MessageBox.Show("Please type the ID of the record you wish to edit then try again", "Notification");
            }

        }
        private void btnClearEdits_Click(object sender, EventArgs e)
        {
             ClearEdits();
        }
        public void ClearEdits()
        {
            //procedure for clearing all edit textboxes and datetimepickers
            txtEditForename.Text = "";
            txtEditSurname.Text = "";
            dtpEditDOB.Text = "";
            txtEditAddress1.Text = "";
            txtEditAddress2.Text = "";
            txtEditTown.Text = "";
            txtEditCounty.Text = "";
            txtEditPostcode.Text = "";
            txtEditTelephone.Text = "";
            txtEditMobile.Text = "";
            txtEditEmail.Text = "";
            txtReadRole.Text = "";
            lblReadQual1.Text = "";
            dtpEditQual1.Text = "";
            lblReadQual2.Text = "";
            dtpEditQual2.Text = "";
            lblReadQual3.Text = "";
            dtpEditQual3.Text = "";
            lblReadQual4.Text = "";
            dtpEditQual4.Text = "";
            lblReadQual5.Text = "";
            dtpEditQual5.Text = "";
            dtpEditQual1.Visible = false;
            dtpEditQual2.Visible = false;
            dtpEditQual3.Visible = false;
            dtpEditQual4.Visible = false;
            dtpEditQual5.Visible = false;
            txtEditForename.Enabled = false;
            txtEditSurname.Enabled = false;
            dtpEditDOB.Enabled = false;
            txtEditAddress1.Enabled = false;
            txtEditAddress2.Enabled = false;
            txtEditTown.Enabled = false;
            txtEditCounty.Enabled = false;
            txtEditPostcode.Enabled = false;
            txtEditTelephone.Enabled = false;
            txtEditMobile.Enabled = false;
            txtEditEmail.Enabled = false;
            dtpEditQual1.Enabled = false;
            dtpEditQual2.Enabled = false;
            dtpEditQual3.Enabled = false;
            dtpEditQual4.Enabled = false;
            dtpEditQual5.Enabled = false;
        }

        private void btnSaveEdits_Click(object sender, EventArgs e)
        {
            if (txtEditForename.Text == "" || txtEditSurname.Text == "")
            {
                MessageBox.Show("Please enter name");
            }
            if (dtpEditDOB.Text == "")
            {
                MessageBox.Show("Please select a date of birth");
            }
            if ((txtEditAddress1.Text == "" || txtEditTown.Text == "") || (txtEditCounty.Text == "" || txtEditPostcode.Text == ""))
            {
                MessageBox.Show("Please complete the address");
            }
            if (txtEditTelephone.Text == "" || txtEditEmail.Text == "")
            {
                MessageBox.Show("Please enter required contact information");
            }
            //above ifs will check if all required information is still present
            else
            {
                DialogResult dr;
                dr = MessageBox.Show("Are you sure you want to update this record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)   //if yes will save the updates
                {
                    SqlConnection con = new SqlConnection(connectionString);
                    con.Open();
                    SqlCommand UPcmd = new SqlCommand("Update [Volunteers] SET Forename = @p1, " + "Surname = @p2, " + "DOB = @p3, " + "AddressLine1 = @p4, " +
                    "AddressLine2 = @p5, " + "Town = @p6, " + "County = @p7, " + "Postcode = @p8, " + "Telephone = @p9, " + "Mobile = @p10, " + "Email = @p11, " +
                    "Qual1Date = @p12, " + "Qual2Date = @p13, " + "Qual3Date = @p14, " + "Qual4Date = @p15, " + "Qual5Date = @p16 Where [Volunteer ID] = " +
                    txtEdit.Text, con);
                    using (SqlCommand command = con.CreateCommand())
                    {
                        UPcmd.Parameters.AddWithValue("@p1", txtEditForename.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p2", txtEditSurname.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p3", dtpEditDOB.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p4", txtEditAddress1.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p5", txtEditAddress2.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p6", txtEditTown.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p7", txtEditCounty.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p8", txtEditPostcode.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p9", txtEditTelephone.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p10", txtEditMobile.Text.Trim());
                        UPcmd.Parameters.AddWithValue("@p11", txtEditEmail.Text.Trim());
                        if ((lblReadQual1.Text == ""))
                        {
                            UPcmd.Parameters.AddWithValue("@p12", dtpEditQual1.Text.Trim()).Value = DBNull.Value;
                        }
                        else
                        {
                            UPcmd.Parameters.AddWithValue("@p12", dtpEditQual1.Text.Trim());
                        }
                        if ((lblReadQual2.Text == ""))
                        {
                            UPcmd.Parameters.AddWithValue("@p13", dtpEditQual2.Text.Trim()).Value = DBNull.Value;
                        }
                        else
                        {
                            UPcmd.Parameters.AddWithValue("@p13", dtpEditQual2.Text.Trim());
                        }
                        if ((lblReadQual3.Text == ""))
                        {
                            UPcmd.Parameters.AddWithValue("@p14", dtpEditQual3.Text.Trim()).Value = DBNull.Value;
                        }
                        else
                        {
                            UPcmd.Parameters.AddWithValue("@p14", dtpEditQual3.Text.Trim());
                        }
                        if ((lblReadQual4.Text == ""))
                        {
                            UPcmd.Parameters.AddWithValue("@p15", dtpEditQual4.Text.Trim()).Value = DBNull.Value;
                        }
                        else
                        {
                            UPcmd.Parameters.AddWithValue("@p15", dtpEditQual4.Text.Trim());
                        }
                        if ((lblReadQual5.Text == ""))
                        {
                            UPcmd.Parameters.AddWithValue("@p16", dtpEditQual5.Text.Trim()).Value = DBNull.Value;
                        }
                        else
                        {
                            UPcmd.Parameters.AddWithValue("@p16", dtpEditQual5.Text.Trim());
                        }

                        UPcmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Record successfully updated", "Notification");
                        //resetting the editing tabs and clearing searches
                        txtEditForename.Enabled = false;   
                        txtEditSurname.Enabled = false;
                        dtpEditDOB.Enabled = false;
                        txtEditAddress1.Enabled = false;
                        txtEditAddress2.Enabled = false;
                        txtEditTown.Enabled = false;
                        txtEditCounty.Enabled = false;
                        txtEditPostcode.Enabled = false;
                        txtEditTelephone.Enabled = false;
                        txtEditMobile.Enabled = false;
                        txtEditEmail.Enabled = false;
                        dtpEditQual1.Enabled = false;
                        dtpEditQual2.Enabled = false;
                        dtpEditQual3.Enabled = false;
                        dtpEditQual4.Enabled = false;
                        dtpEditQual5.Enabled = false;
                        ClearEdits();
                        ClearSearch();
                    }
                }
            }
        }
    }
}
