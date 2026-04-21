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
    public partial class frmAthleteRegistration : Form
    {
        public frmAthleteRegistration()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-6503LH0U;Initial Catalog=KickBlastJudo;Integrated Security=True");
        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        string AthleID, gen,TPlan;
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();//back to menu form
            menu.Show();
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

        private void Erase()
        {
            txtName.Text = "";
            txtConNo.Text = "";
            txtCWeight.Text = "";
            dtpDOB.Text = "";
            rbFemale.Checked = false;
            rbMale.Checked = false;
            lblAthID.Text = "";
            lblAthID.Visible = true;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnUpdate.Visible = false;
            cmbAthID.Visible = false;
            cmbTPlan.SelectedIndex = 0;
            txtName.Focus();
            autoNumGen();
        }
       

        private void btnCl_Click(object sender, EventArgs e)
        {
            Erase();//call the function
        }

        private void autoNumGen()
        {
            try
            {
                string queNum = "SELECT AthID FROM AthleteReg";//select the Athlete ID from table
                conn.Open();
                SqlDa = new SqlDataAdapter(queNum, conn);
                DataTable DtX = new DataTable();
                SqlDa.Fill(DtX);

                int AthID = 0; //private variable
                if (DtX.Rows.Count > 0)//check whether data are there or not in datatable
                {
                    String queMax = "SELECT MAX(Sno) FROM AthleteReg";//when data are there
                    cmd = new SqlCommand(queMax, conn);
                    SqlDataReader R = cmd.ExecuteReader();

                    while (R.Read())
                    {
                        AthID = int.Parse(R.GetValue(0).ToString());//convert datatype
                    }
                    AthID += 1;
                }
                else
                {
                    AthID = 1;
                }
                if (AthID < 10) { AthleID = "KB-000" + AthID; }
                else if (AthID < 100) { AthleID = "KB-00" + AthID; }
                else if (AthID < 1000) { AthleID = "KB-0" + AthID; }
                else if (AthID < 10000) { AthleID = "KB-" + AthID; }
                conn.Close();

                lblAthID.Text = AthleID;
            }
            catch (Exception numGenErr)
            {
                MessageBox.Show("Error while Number Generating..." +Environment.NewLine + numGenErr);

            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                String queLoad = "SELECT AthID FROM AthleteReg";
                conn.Open();
                SqlDa = new SqlDataAdapter(queLoad, conn);
                DataTable DtR = new DataTable();
                SqlDa.Fill(DtR);

                if (DtR.Rows.Count > 0)//check whether data are in datatable
                {
                    cmbAthID.Items.Clear();
                    cmbAthID.Items.Add("--SELECT--");
                    foreach (DataRow rD in DtR.Rows)
                    {
                        cmbAthID.Items.Add(rD["AthID"]);
                    }
                    cmbAthID.SelectedIndex = 0;
                    lblAthID.Visible = false;
                    cmbAthID.Visible = true;
                    btnSave.Visible = false;
                    btnUpdate.Visible = true;
                    btnDelete.Visible = true;
                }
                else //when there is not data to search
                {
                    MessageBox.Show("The Database is still EMPTY!" +Environment.NewLine + "Please Add data first!", "Database Empty!",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();
                }
                conn.Close();

            }
            catch (Exception SeaErr)
            {
                MessageBox.Show("Error while Searching..." +Environment.NewLine + SeaErr);
            }
        }

        private void cmbAthID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbAthID.SelectedIndex > 0)
                {
                    AthleID = cmbAthID.SelectedItem.ToString();
                    String queGet = "SELECT * FROM AthleteReg WHERE AthID = '" + AthleID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queGet, conn);
                    SqlDataReader Ry = cmd.ExecuteReader();

                    while (Ry.Read())
                    {
                        txtName.Text = Ry.GetValue(2).ToString();
                        gen = Ry.GetValue(3).ToString();
                        if (gen.Equals("Male"))
                        {
                            rbMale.Checked = true;
                        }
                        else if (gen.Equals("Female"))
                        {
                            rbFemale.Checked =true;
                        }
                        dtpDOB.Text = Ry.GetValue(4).ToString();
                        txtConNo.Text = Ry.GetValue(5).ToString();
                        cmbTPlan.Text = Ry.GetValue(6).ToString();
                        txtCWeight.Text = Ry.GetValue(7).ToString();

                    }
                    conn.Close();

                }
                else
                {
                    txtName.Text = "";
                    txtConNo.Text = "";
                    txtCWeight.Text="";
                    rbFemale.Checked = false;
                    rbMale.Checked = false;
                    dtpDOB.Text = "";
                    cmbTPlan.Text = "";
                }
            }
            catch (Exception ChErr)
            {
                MessageBox.Show("Error while Index Change..." +Environment.NewLine + ChErr);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (rbFemale.Checked == true) { gen = "Female"; }
            else if (rbMale.Checked == true) { gen = "Male"; }

            decimal cWeightDecimal;

            if (!decimal.TryParse(txtCWeight.Text, out cWeightDecimal))
            {
                MessageBox.Show("Please enter a valid numeric value for Current Weight.");
                return;
            }

            try
            {
                String queUp = "UPDATE AthleteReg SET Name='" + txtName.Text + "',Gender='" + gen + "',DOB='" + dtpDOB.Text + "',ConNo='" + txtConNo.Text + "',TPlan='" + cmbTPlan.Text + "',CWeight='" + txtCWeight.Text + "' WHERE AthID='" + AthleID + "' ";
                conn.Open();
                cmd = new SqlCommand(queUp, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Athlete ID:" + AthleID + " recordssuccessfully UPDATED!", "RECORD UPDATED!", MessageBoxButtons.OK,MessageBoxIcon.Information);
                Erase();


            }
            catch (Exception UpErr)
            {
                MessageBox.Show("Error while Update..." +Environment.NewLine + UpErr);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult resDel = MessageBox.Show("Are you sure, You want to DELETE Athlete ID: " + AthleID + " records from the Database??? ","Confirm to DELETE!", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (resDel == DialogResult.Yes)
            {
                try
                {
                    String queDel = "DELETE FROM AthleteReg WHERE AthID='" + AthleID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queDel, conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Athlete ID:" + AthleID + " record successfully DELETED from the Database!", "DELETED!",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();

                }
                catch(Exception DelErr)
                {
                    MessageBox.Show("Error while Delete..." +Environment.NewLine + DelErr);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            TPlan= cmbTPlan.SelectedItem.ToString();

            if (rbFemale.Checked == true) { gen = "Female"; }
            else if (rbMale.Checked == true) { gen = "Male"; }

            decimal cWeightDecimal;
            if (!decimal.TryParse(txtCWeight.Text, out cWeightDecimal))
            {
                MessageBox.Show("Please enter a valid numeric value for Current Weight.");
                return;
            }

            try
            {
                String queSave = "INSERT INTO AthleteReg(AthID,Name,Gender,DOB,ConNo,TPlan,CWeight) VALUES('" + AthleID + "','" + txtName.Text + "','" + gen + "','" + dtpDOB.Text + "','" + txtConNo.Text + "','" + TPlan + "','"+txtCWeight.Text+"')";
                conn.Open();
                cmd = new SqlCommand(queSave, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Athlete ID:" + AthleID + " details successfully SAVE to the Database!", "Save Success!",MessageBoxButtons.OK, MessageBoxIcon.Information);
                Erase();
            }
            catch (Exception SaveErr)
            {
                MessageBox.Show("Error while Save..." +Environment.NewLine + SaveErr);
            }
        }

        private void frmAthleteRegistration_Load(object sender, EventArgs e)
        {
            cmbAthID.Visible = false;
            cmbTPlan.SelectedIndex = 0;
            autoNumGen();
        }
    }
}
