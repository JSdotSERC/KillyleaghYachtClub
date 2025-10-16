using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Killyleagh_Yacht_Club_JordonSnell
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void mnuHomeLogout_Click(object sender, EventArgs e)
        {
            //procedure to log the user out and return to the login page
            DialogResult dr;
            dr = MessageBox.Show("Are you sure you want to log out?", "Confirm Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                frmLogin sw = new frmLogin();   //variable for the new form
                this.Hide();   //hides the current form
                sw.Show();   //shows the new form
            }
        }

        private void btnAddVol_Click(object sender, EventArgs e)
        {
            //procedure for the button to open the Add Volunteer page
            frmCreate sw = new frmCreate();
            this.Hide();
            sw.Show();
        }

        private void frmHome_Load(object sender, EventArgs e)   //created by mistake, ignore
        {

        }

        private void btnVolRec_Click(object sender, EventArgs e)
        {
            //procedure for the button to open the View Records page
            frmVolunteer sw = new frmVolunteer();
            this.Hide();
            sw.Show();
        }

        private void btnEditRecords_Click(object sender, EventArgs e)
        {
            //procedure for the button to open the Edit Records page
            frmAlter sw = new frmAlter();
            this.Hide();
            sw.Show();
        }
    }
}
