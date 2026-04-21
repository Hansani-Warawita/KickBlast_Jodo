using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlast_Judo
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult resEx = MessageBox.Show("Are you sure you want to Exit ???", "EXIT!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resEx == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        

        private void btnCl_Click(object sender, EventArgs e)
        {
            txtUName.Text = "";
            txtPw.Text = "";
            txtUName.Focus();
        }

        private void chbShowPw_CheckedChanged(object sender, EventArgs e)
        {
            if (chbShowPw.Checked == false)//when checkbox unclicked pw show as '*'
            {
                txtPw.PasswordChar = '*';

            }
            else //when clicked show the pw 
            {
                txtPw.PasswordChar = default(char);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
             string Un, Pw;
                Un = txtUName.Text;
                Pw = txtPw.Text;
            if (Un == "Admin" && Pw == "123456")
            {
                MessageBox.Show("You have successfully logged in", "LOGIN SUCCESSFUL!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMenu Fmenu = new frmMenu(); //login
                this.Hide();
                Fmenu.Show();
            }
            else
            {
                MessageBox.Show("Login Failed! Please check your credentials again!", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUName.Text = ""; //clear
                txtPw.Text = "";
                txtUName.Focus();//focus
            }


        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
