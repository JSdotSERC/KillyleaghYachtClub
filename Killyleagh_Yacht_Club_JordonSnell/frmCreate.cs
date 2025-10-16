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
    public partial class frmCreate : Form
    {
        string connectionString = @"Server=br-comp-sql\I50020076; Initial Catalog=KillyleaghVolunteers; Integrated Security = True;";
        //line to connect the SQL database to this form so it can save data
        public frmCreate()
        {
            InitializeComponent();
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

        private void btnReturn_Click(object sender, EventArgs e)
        {
            //code for the log out button to return the user to the menu screen
            DialogResult dr;
            dr = MessageBox.Show("Are you sure you want to return to the menu?\n\nAny unsaved entries will be lost.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                frmHome sw = new frmHome();
                this.Hide();
                sw.Show();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void lblDOB_Click(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void dtpQual1_ValueChanged(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //function to enable the populate the labels to show the relevant qualifications for each role, depending on which role is selected by the user
            //will also make visible and enable the DateTimePickers so the user can select the date obtained
            if (cboRole.Text == "National Race Officer")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true; 
                lblQual1.Text = "Race Officer Validation";

                lblQual2.Visible = true;
                lblQual2DO.Visible = true;
                dtpQual2.Visible = true;
                chbQual2.Visible = true;
                lblQual2.Text = "First Aid";

                lblQual3.Visible = true;
                lblQual3DO.Visible = true;
                dtpQual3.Visible = true;
                chbQual3.Visible = true;
                lblQual3.Text = "VHF Certificate";

                lblQual4.Visible = true;
                lblQual4DO.Visible = true;
                dtpQual4.Visible = true;
                chbQual4.Visible = true;
                lblQual4.Text = "Powerboat Level 2";

                lblQual5.Visible = false;
                lblQual5DO.Visible = false;
                dtpQual5.Visible = false;
                chbQual5.Visible = false;
                lblQual5.Text = "";
                chbQual5.Checked = true;
            }
            if (cboRole.Text == "Regional Race Officer")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "Race Officer Validation";

                lblQual2.Visible = true;
                lblQual2DO.Visible = true;
                dtpQual2.Visible = true;
                chbQual2.Visible = true;
                lblQual2.Text = "First Aid";

                lblQual3.Visible = true;
                lblQual3DO.Visible = true;
                dtpQual3.Visible = true;
                chbQual3.Visible = true;
                lblQual3.Text = "VHF Certificate";

                lblQual4.Visible = true;
                lblQual4DO.Visible = true;
                dtpQual4.Visible = true;
                chbQual4.Visible = true;
                lblQual4.Text = "Powerboat Level 2";

                lblQual5.Visible = false;
                lblQual5DO.Visible = false;
                dtpQual5.Visible = false;
                chbQual5.Visible = false;
                lblQual5.Text = "";
                chbQual5.Checked = true;
            }
            if (cboRole.Text == "Senior Instructor")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "Instructor Validation";

                lblQual2.Visible = true;
                lblQual2DO.Visible = true;
                dtpQual2.Visible = true;
                chbQual2.Visible = true;
                lblQual2.Text = "First Aid";

                lblQual3.Visible = true;
                lblQual3DO.Visible = true;
                dtpQual3.Visible = true;
                chbQual3.Visible = true;
                lblQual3.Text = "VHF Certificate";

                lblQual4.Visible = true;
                lblQual4DO.Visible = true;
                dtpQual4.Visible = true;
                chbQual4.Visible = true;
                lblQual4.Text = "Powerboat Level 2";

                lblQual5.Visible = true;
                lblQual5DO.Visible = true;
                dtpQual5.Visible = true;
                chbQual5.Visible = true;
                lblQual5.Text = "Child Protection";
            }
            if (cboRole.Text == "Dinghy Instructor")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "Instructor Validation";

                lblQual2.Visible = true;
                lblQual2DO.Visible = true;
                dtpQual2.Visible = true;
                chbQual2.Visible = true;
                lblQual2.Text = "First Aid";

                lblQual3.Visible = true;
                lblQual3DO.Visible = true;
                dtpQual3.Visible = true;
                chbQual3.Visible = true;
                lblQual3.Text = "VHF Certificate";

                lblQual4.Visible = true;
                lblQual4DO.Visible = true;
                dtpQual4.Visible = true;
                chbQual4.Visible = true;
                lblQual4.Text = "Powerboat Level 2";

                lblQual5.Visible = true;
                lblQual5DO.Visible = true;
                dtpQual5.Visible = true;
                chbQual5.Visible = true;
                lblQual5.Text = "Child Protection";
            }
            if (cboRole.Text == "Assistant Instructor")
            {

                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "Powerboat Level 2";

                lblQual2.Visible = true;
                lblQual2DO.Visible = true;
                dtpQual2.Visible = true;
                chbQual2.Visible = true;
                lblQual2.Text = "Child protection";

                lblQual3.Visible = false;
                lblQual3DO.Visible = false;
                dtpQual3.Visible = false;
                chbQual3.Visible = false;
                lblQual3.Text = "";
                chbQual3.Checked = true;

                lblQual4.Visible = false;
                lblQual4DO.Visible = false;
                dtpQual4.Visible = false;
                chbQual4.Visible = false;
                lblQual4.Text = "";
                chbQual4.Checked = true;

                lblQual5.Visible = false;
                lblQual5DO.Visible = false;
                dtpQual5.Visible = false;
                chbQual5.Visible = false;
                lblQual5.Text = "";
                chbQual5.Checked = true;

            }
            if (cboRole.Text == "RIB Driver")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "Powerboat Level 2";

                lblQual2.Visible = false;
                lblQual2DO.Visible = false;
                dtpQual2.Visible = false;
                chbQual2.Visible = false;
                lblQual2.Text = "";
                chbQual2.Checked = true;

                lblQual3.Visible = false;
                lblQual3DO.Visible = false;
                dtpQual3.Visible = false;
                chbQual3.Visible = false;
                lblQual3.Text = "";
                chbQual3.Checked = true;

                lblQual4.Visible = false;
                lblQual4DO.Visible = false;
                dtpQual4.Visible = false;
                chbQual4.Visible = false;
                lblQual4.Text = "";
                chbQual4.Checked = true;

                lblQual5.Visible = false;
                lblQual5DO.Visible = false;
                dtpQual5.Visible = false;
                chbQual5.Visible = false;
                lblQual5.Text = "";
                chbQual5.Checked = true;
            }
            if (cboRole.Text == "First Aider")
            {
                lblQual1.Visible = true;
                lblQual1DO.Visible = true;
                dtpQual1.Visible = true;
                chbQual1.Visible = true;
                lblQual1.Text = "First Aid";

                lblQual2.Visible = false;
                lblQual2DO.Visible = false;
                dtpQual2.Visible = false;
                chbQual2.Visible = false;
                lblQual2.Text = "";
                chbQual2.Checked = true;

                lblQual3.Visible = false;
                lblQual3DO.Visible = false;
                dtpQual3.Visible = false;
                chbQual3.Visible = false;
                lblQual3.Text = "";
                chbQual3.Checked = true;

                lblQual4.Visible = false;
                lblQual4DO.Visible = false;
                dtpQual4.Visible = false;
                chbQual4.Visible = false;
                lblQual4.Text = "";
                chbQual4.Checked = true;

                lblQual5.Visible = false;
                lblQual5DO.Visible = false;
                dtpQual5.Visible = false;
                chbQual5.Visible = false;
                lblQual5.Text = "";
                chbQual5.Checked = true;


            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            //procedure for the button to clear all inputs
            ClearDetails();
        }
        public void ClearDetails()
        {
            //defining the clear procedure
            txtForename.Text = "";
            txtSurname.Text = "";
            dtpDOB.Text = "";
            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtAddressTown.Text = "";
            txtCounty.Text = "";
            txtPostcode.Text = "";
            txtTelephone.Text = "";
            txtMobile.Text = "";
            txtEmail.Text = "";
            cboRole.Text = "";
            lblQual1.Text = "";
            chbQual1.Checked = false;
            dtpQual1.Text = "";
            dtpQual1.Enabled = false;
            lblQual2.Text = "";
            chbQual2.Checked = false;
            dtpQual2.Text = "";
            dtpQual2.Enabled = false;
            lblQual3.Text = "";
            chbQual3.Checked = false;
            dtpQual3.Text = "";
            dtpQual3.Enabled = false;
            lblQual4.Text = "";
            chbQual4.Checked = false;
            dtpQual4.Text = "";
            dtpQual4.Enabled = false;
            lblQual5.Text = "";
            chbQual5.Checked = false;
            dtpQual5.Text = "";
            dtpQual5.Enabled = false;
            lblQual1.Visible = false;
            lblQual1DO.Visible = false;
            dtpQual1.Visible = false;
            chbQual1.Visible = false;
            lblQual2.Visible = false;
            lblQual2DO.Visible = false;
            dtpQual2.Visible = false;
            chbQual2.Visible = false;
            lblQual3.Visible = false;
            lblQual3DO.Visible = false;
            dtpQual3.Visible = false;
            chbQual3.Visible = false;
            lblQual4.Visible = false;
            lblQual4DO.Visible = false;
            dtpQual4.Visible = false;
            chbQual4.Visible = false;
            lblQual5.Visible = false;
            lblQual5DO.Visible = false;
            dtpQual5.Visible = false;
            chbQual5.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //procedure for the save button
            if (txtForename.Text == "" || txtSurname.Text == "")
            { 
                MessageBox.Show("Please enter name");  
            }
            if (dtpDOB.Text == "")
            {
                MessageBox.Show("Please select a date of birth");
            }
            if ((txtAddress1.Text == "" || txtAddressTown.Text == "") || (txtCounty.Text == "" || txtPostcode.Text == ""))
            {
                MessageBox.Show("Please complete the address");
            }
            if (txtTelephone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Please enter required contact information");
            }
            if (cboRole.Text == "")
            {
                MessageBox.Show("Please select a role");
            }
            if ((chbQual1.Checked == false ||
                chbQual2.Checked == false ||
                chbQual3.Checked == false ||
                chbQual4.Checked == false || 
                chbQual5.Checked == false) || (chbConfirm.Checked == false))
            {
                MessageBox.Show("Ensure all confirmation boxes are checked");
            }
            //all above will ensure that the user has entered all required information and show them a prompt if anything has been missed, including checkboxes
            else
            {
                //this will save all the inputted data to the correct place in the database, provided all above ifs have passed 
                using (SqlConnection SqlCon = new SqlConnection(connectionString))
                {
                    SqlCon.Open(); //opens connection
                    SqlCommand sqlCmd = new SqlCommand("Add_Volunteer", SqlCon);
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@Forename", txtForename.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Surname", txtSurname.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@DOB", dtpDOB.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Address_Line_1", txtAddress1.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Address_Line_2", txtAddress2.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Town", txtAddressTown.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@County", txtCounty.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Postcode", txtPostcode.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Telephone", txtTelephone.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Role", cboRole.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@Qual1", lblQual1.Text.Trim());
                    if ((chbQual1.Visible == false))
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual1Date", dtpQual1.Text.Trim()).Value = DBNull.Value;
                    }
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual1Date", dtpQual1.Text.Trim());
                    }
                    sqlCmd.Parameters.AddWithValue("@Qual2", lblQual2.Text.Trim());
                    if ((chbQual2.Visible == false))
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual2Date", dtpQual2.Text.Trim()).Value = DBNull.Value;
                    }
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual2Date", dtpQual2.Text.Trim());
                    }
                    sqlCmd.Parameters.AddWithValue("@Qual3", lblQual3.Text.Trim());
                    if ((chbQual3.Visible == false))
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual3Date", dtpQual3.Text.Trim()).Value = DBNull.Value;
                    }
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual3Date", dtpQual3.Text.Trim());
                    }
                    sqlCmd.Parameters.AddWithValue("@Qual4", lblQual4.Text.Trim());
                    if ((chbQual4.Visible == false))
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual4Date", dtpQual4.Text.Trim()).Value = DBNull.Value;
                    }
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual4Date", dtpQual4.Text.Trim());
                    }
                    sqlCmd.Parameters.AddWithValue("@Qual5", lblQual5.Text.Trim());
                    if ((chbQual5.Visible == false))
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual5Date", dtpQual5.Text.Trim()).Value = DBNull.Value;
                    }
                    else
                    {
                        sqlCmd.Parameters.AddWithValue("@Qual5Date", dtpQual5.Text.Trim());
                    }

                    sqlCmd.ExecuteNonQuery();

                    //message box to inform the user that all data has been saved
                    MessageBox.Show("Volunteer information saved successfully");
                    //clears all inputs automatically on save so the user can create a new record straight away if needed
                    ClearDetails();
                }
            }
        }
       
    }
}
