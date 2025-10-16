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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            //set the username and password
            if (txtUser.Text.ToLower() == "admin" && txtPass.Text == "$ail1805")
            {
                frmHome sw = new frmHome();

                //this will hide your form
                this.Hide();

                //this will show your frmHome
                sw.Show();
            }
            else
            {
                //will display a message box to show incorrect details
                MessageBox.Show("Please re-enter your login details.", "Invalid Login",
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Hand);

                //call the clear procedure
                ClearDetails();
            }
        }
        public void ClearDetails()
        {
            //procedure to clear login details
            txtUser.Text = "";
            txtPass.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //procedure to close the application
            Halt();
        }
        public void Halt()
        {
            //local variable to store result
            DialogResult dr;
            //accept responce
            dr = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            //if yes then close program
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
