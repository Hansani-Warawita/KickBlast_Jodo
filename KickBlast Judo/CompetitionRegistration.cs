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

namespace KickBlast_Judo
{
    public partial class frmCompetitionRegistration : Form
    {
        public frmCompetitionRegistration()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-6503LH0U;Initial Catalog=KickBlastJudo;Integrated Security=True");
        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        string ComID;

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMenu frm = new frmMenu(); //hide this form and back to the menu form
            frm.Show();
            this.Hide();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {

            DialogResult resEx = MessageBox.Show("Are you sure you want to Exit ???", "EXIT!", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resEx == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void autoNumGen()
        {
            try
            {
                string queNum = "SELECT ComID FROM CompetitionReg";
                conn.Open();
                SqlDa = new SqlDataAdapter(queNum, conn);
                DataTable DtX = new DataTable();
                SqlDa.Fill(DtX);

                int comid = 0; //private variable
                if (DtX.Rows.Count > 0)//check whether data are there or not in datatable
                {
                    String queMax = "SELECT MAX(SerialNo) FROM CompetitionReg";//when data are there
                    cmd = new SqlCommand(queMax, conn);
                    SqlDataReader R = cmd.ExecuteReader();

                    while (R.Read())
                    {
                        comid = int.Parse(R.GetValue(0).ToString());//convert datatype
                    }
                    comid += 1;

                }
                else
                {
                    comid = 1;

                }
                if (comid < 10) { ComID = "CP-000" + comid; }
                else if (comid < 100) { ComID = "CP-00" + comid; }
                else if (comid < 1000) { ComID = "CP-0" + comid; }
                else if (comid < 10000) { ComID = "CP-" + comid; }
                conn.Close();

                lblComID.Text = ComID;
            }
            catch (Exception numGenErr)
            {
                MessageBox.Show("Error while Number Generating..." + Environment.NewLine + numGenErr);
            }
        }

        private void frmCompetitionRegistration_Load(object sender, EventArgs e)
        {
            cmbComID.Visible = false;
            autoNumGen();
        }

        private void Erase()
        {
            txtComName.Text = "";
            txtComLoc.Text = "";
            dtpDate.Text = "";
            lblComID.Text = "";
            lblComID.Visible = true;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnUp.Visible = false;
            cmbComID.Visible = false;
            txtComName.Focus();
            autoNumGen();
        }

        private void btnCl_Click(object sender, EventArgs e)
        {
            Erase();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                String queSave = "INSERT INTO CompetitionReg(ComID,CName,CDate,Location) VALUES('" + ComID + "','" + txtComName.Text + "','" + dtpDate.Text + "','" + txtComLoc.Text + "')";
                conn.Open();
                cmd = new SqlCommand(queSave, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Competition ID:" + ComID + " details successfully SAVE to the Database!", "Save Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Erase();

            }
            catch (Exception SaveErr)
            {
                MessageBox.Show("Error while Save..." + Environment.NewLine + SaveErr);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                String queLoad = "SELECT ComID FROM CompetitionReg";
                conn.Open();
                SqlDa = new SqlDataAdapter(queLoad, conn);
                DataTable DtR = new DataTable();
                SqlDa.Fill(DtR);

                if (DtR.Rows.Count > 0) //check the data are there in the table
                {
                    cmbComID.Items.Clear();
                    cmbComID.Items.Add("--SELECT--");
                    foreach (DataRow rD in DtR.Rows)
                    {
                        cmbComID.Items.Add(rD["ComID"]);
                    }
                    cmbComID.SelectedIndex = 0;
                    lblComID.Visible = false;
                    cmbComID.Visible = true;
                    btnSave.Visible = false;
                    btnUp.Visible = true;
                    btnDelete.Visible = true;
                }
                else //if data are not there 
                {
                    MessageBox.Show("The Database is still EMPTY!" + Environment.NewLine + "Please Add data first!", "Database Empty!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();
                }
                conn.Close();
            }
            catch (Exception SeaErr)
            {
                MessageBox.Show("Error while Searching..." + Environment.NewLine + SeaErr);
            }
        }

        private void cmbComID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbComID.SelectedIndex > 0)
                {
                    ComID = cmbComID.SelectedItem.ToString();
                    String queGet = "SELECT * FROM CompetitionReg WHERE ComID = '" + ComID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queGet, conn);
                    SqlDataReader Ry = cmd.ExecuteReader();

                    while (Ry.Read())
                    {
                        txtComName.Text = Ry.GetValue(2).ToString();
                        dtpDate.Text = Ry.GetValue(3).ToString();
                        txtComLoc.Text= Ry.GetValue(4).ToString();
                    }
                    conn.Close();
                }
                else
                {
                    txtComName.Text = "";
                    dtpDate.Text = "";
                    txtComLoc.Text = "";
                }
            }
            catch (Exception ChErr)
            {
                MessageBox.Show("Error while Index Change..." + Environment.NewLine + ChErr);
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                String queUp = "UPDATE CompetitionReg SET CName='" + txtComName.Text + "',CDate='" + dtpDate.Text + "',Location='" + txtComLoc.Text + "' WHERE ComID='" + ComID + "'";
                conn.Open();
                cmd = new SqlCommand(queUp, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Competition ID:" + ComID + " recordssuccessfully UPDATED!", "RECORD UPDATED!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Erase();

            }
            catch (Exception UpErr)
            {
                MessageBox.Show("Error while Update..." + Environment.NewLine + UpErr);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult resDel = MessageBox.Show("Are you sure, You want to DELETE Competition ID: " + ComID + " records from the Database??? ", "Confirm to DELETE!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resDel == DialogResult.Yes)
            {
                try
                {
                    String queDel = "DELETE FROM CompetitionReg WHERE ComID='" + ComID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queDel, conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Competition ID:" + ComID + " record successfully DELETED from the Database!", "DELETED!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();

                }
                catch (Exception DelErr)
                {
                    MessageBox.Show("Error while Delete..." + Environment.NewLine + DelErr);
                }
            }
        }
    }
}
