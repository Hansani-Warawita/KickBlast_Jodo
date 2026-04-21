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
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void mothlyPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPyamentCalculation frm = new frmPyamentCalculation();
            frm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult resEx = MessageBox.Show("Are you sure you want to Exit ???","EXIT!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resEx == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnAthleReg_Click(object sender, EventArgs e)
        {
            frmAthleteRegistration frm = new frmAthleteRegistration();
            frm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.Show();
            this.Hide();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult resEx = MessageBox.Show("Are you sure you want to Exit ???", "EXIT!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resEx == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin frm = new frmLogin();
            frm.Show();
            this.Hide();
        }

        private void athleteRegistrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAthleteRegistration frm = new frmAthleteRegistration();
            frm.Show();
            this.Hide();
        }

        private void competitionRegistrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCompetitionRegistration frm = new frmCompetitionRegistration();
            frm.Show();
            this.Hide();
        }

        private void athleteCompetitionAssignmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAthleteCompetitionAssignment frm = new frmAthleteCompetitionAssignment();
            frm.Show();
            this.Hide();
        }

        private void monthlyPaymentSummeryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaymentSummery frm = new frmPaymentSummery();
            frm.Show();
            this.Hide();
        }
    }
}
