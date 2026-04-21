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
    public partial class frmAthleteCompetitionAssignment : Form
    {
        public frmAthleteCompetitionAssignment()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-6503LH0U;Initial Catalog=KickBlastJudo;Integrated Security=True");
        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        string AthID, ComId, serID;
        private void btnBack_Click(object sender, EventArgs e)
        {
            frmMenu frm = new frmMenu();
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

        private void LoadAthID()
        {
            try
            {
                string queAthID = "SELECT AthID FROM AthleteReg WHERE TPlan='Intermediate' OR TPlan='Elite'";
                conn.Open();
                SqlDa = new SqlDataAdapter(queAthID, conn);
                DataTable dt = new DataTable();
                SqlDa.Fill(dt);
                conn.Close();

                cmbAthID.Items.Clear();
                cmbAthID.Items.Add("--SELECT--");
                foreach (DataRow row in dt.Rows)
                {
                    cmbAthID.Items.Add(row["AthID"].ToString());

                }
                if (cmbAthID.Items.Count > 0)
                {
                    cmbAthID.SelectedIndex = 0;//last add
                }
            }
            catch (Exception loadAthIDErr)
            {
                MessageBox.Show("Error while AthID Generating..." + Environment.NewLine + loadAthIDErr);
            }
        }

        private void LoadComID()
        {
            try
            {
                string queComID = "SELECT ComID FROM CompetitionReg";
                conn.Open();
                SqlDa = new SqlDataAdapter(queComID, conn);
                DataTable dt = new DataTable();
                SqlDa.Fill(dt);
                conn.Close();

                cmbComID.Items.Clear();
                cmbComID.Items.Add("--SELECT--");
                foreach (DataRow row in dt.Rows)
                {
                    cmbComID.Items.Add(row["ComID"].ToString());
                }
                if (cmbComID.Items.Count > 0)//change
                {
                    cmbComID.SelectedIndex = 0;
                }
            }
            catch (Exception loadCOMIDErr)
            {
                MessageBox.Show("Error while COMID Generating..." + Environment.NewLine + loadCOMIDErr);
            }
        }

        private void cmbAthID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAthID.SelectedIndex > 0)
            {
                try
                {
                    String queAth = "SELECT Name,Gender,CWeight FROM AthleteReg WHERE AthID='" + cmbAthID.SelectedItem.ToString() + "'";
                    conn.Open();
                    cmd = new SqlCommand(queAth, conn);
                    SqlDataReader Rm = cmd.ExecuteReader();

                    while (Rm.Read())
                    {
                        lblAthName.Text = Rm.GetValue(0).ToString();
                        lblGender.Text = Rm.GetValue(1).ToString();
                        decimal cWeight = Convert.ToDecimal(Rm["CWeight"]);
                        lblCWeight.Text = cWeight.ToString("F2"); // 2 decimal places

                    }
                    conn.Close();
                }
                catch (Exception SeleAthIDErr)
                {
                    MessageBox.Show("Error while selecting the Book..." + Environment.NewLine +SeleAthIDErr);

                }
                
            }
            else
            {
                lblAthName.Text = "";
                lblGender.Text = "";
                lblCWeight.Text = "";
            }

        }

        private void cmbComID_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           
                string selectedAthID = cmbAthID.Visible ? cmbAthID.SelectedItem.ToString() : cmbSearch.SelectedItem.ToString();
                if (!string.IsNullOrEmpty(selectedAthID) && cmbComID.SelectedIndex > 0)
                {
                    try
                    {
                        string selectedComID = cmbComID.SelectedItem.ToString();
                        String queCom = "SELECT CName,CDate FROM CompetitionReg WHERE ComID='" + selectedComID + "'";

                    
                        conn.Open();
                        cmd = new SqlCommand(queCom, conn);
                        SqlDataReader Rm = cmd.ExecuteReader();

                        while (Rm.Read())
                        {
                            lblComName.Text = Rm.GetValue(0).ToString();

                            DateTime compDate = Convert.ToDateTime(Rm.GetValue(1)); //format the date to show only date part
                            lblComDate.Text = compDate.ToString("MM/dd/yyyy");

                        }
                        conn.Close();
                    }
                    catch (Exception SeleComIDErr)
                    {
                        MessageBox.Show("Error while selecting the competition..." + Environment.NewLine + SeleComIDErr);
     
                    }
                }
                else
                {
                    lblComName.Text = "";
                    lblComDate.Text = "";
                }
                    
            
            
        }

        private void Erase()
        {
            lblAthName.Text = "";
            lblGender.Text = "";
            lblCWeight.Text = "";
            lblComName.Text = "";
            lblComDate.Text = "";
            cmbAthID.SelectedIndex = 0;
            cmbWeiCat.SelectedIndex = 0;
            cmbComID.SelectedIndex = 0;
            cmbAthID.Focus();
            btnSave.Visible = true;
            btnDelete.Visible = false;
            cmbSearch.Visible = false;
            cmbAthID.Visible = true;
            btnUp.Visible = false;

        }
        private void btnCl_Click(object sender, EventArgs e)
        {
            Erase();
        }

        private bool IsWeightInCategory(decimal weight, string category)
        {
            category = category.Trim(); // just in case of extra spaces

            if (category.Contains("Flyweight") && weight >= 1 && weight <= 66)
                return true;
            else if (category.Contains("Lightweight") && !category.Contains("Middle") && weight >= 67 && weight <= 73)
                return true;
            else if (category.Contains("Light-Middleweight") && weight >= 74 && weight <= 81)
                return true;
            else if (category.Contains("Middleweight") && !category.Contains("Light") && weight >= 82 && weight <= 90)
                return true;
            else if (category.Contains("Light-Heavyweight") && weight >= 91 && weight <= 100)
                return true;
            else if (category.Contains("Heavyweight") && !category.Contains("Light") && weight > 100)
                return true;

            return false;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
           
            try
            {
                AthID = cmbAthID.SelectedItem.ToString();
                ComId = cmbComID.SelectedItem.ToString();
                decimal cWeight = Convert.ToDecimal(lblCWeight.Text);
                string selectedCategory = cmbWeiCat.SelectedItem.ToString();
                if (!IsWeightInCategory(cWeight, selectedCategory))
                {
                    MessageBox.Show($"The selected category \"{selectedCategory}\" does not match the current weight ({cWeight} kg). Please select the correct category.", "Category Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string queSave = "INSERT INTO AthleteCompetiAssignmenet(AthID,Name,Gender,CWeight,WeCatog,ComID,CName,CDate) VALUES('" + AthID + "','" + lblAthName.Text + "','" + lblGender.Text + "','" + lblCWeight.Text + "','" + cmbWeiCat.SelectedItem + "','" + ComId + "','" + lblComName.Text + "','" + lblComDate.Text + "')";
                conn.Open();
                cmd = new SqlCommand(queSave, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show(" Athlete Competition Assignmenet details successfully SAVE to the Database!", "Save Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                String queLoad = "SELECT AthID FROM AthleteCompetiAssignmenet";
                conn.Open();
                SqlDa = new SqlDataAdapter(queLoad, conn);
                DataTable DtR = new DataTable();
                SqlDa.Fill(DtR);
               

                if (DtR.Rows.Count > 0)
                {
                    cmbSearch.Items.Clear();
                    cmbSearch.Items.Add("--SELECT--");
                    foreach (DataRow rD in DtR.Rows)
                    {
                        cmbSearch.Items.Add(rD["AthID"]);
                    }
                    cmbAthID.SelectedIndex = 0;//recorrect
                    cmbComID.SelectedIndex = 0;
                    cmbWeiCat.SelectedIndex = 0;
                    cmbSearch.SelectedIndex = 0;
                    btnSave.Visible = false;
                    btnUp.Visible = true;
                    btnDelete.Visible = true;
                    cmbAthID.Visible = false;
                    cmbSearch.Visible = true;
                    
                }
                else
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

        private void btnUp_Click(object sender, EventArgs e)
        {
            decimal cWeight = Convert.ToDecimal(lblCWeight.Text);
            try
            {
                AthID = cmbSearch.SelectedItem.ToString();
                string selectedCategory = cmbWeiCat.SelectedItem?.ToString().Trim();

                if (!IsWeightInCategory(cWeight, selectedCategory))
                {
                    MessageBox.Show("Selected category does not match the current weight!\nPlease select the correct weight category.", "Invalid Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // stop update
                }


                String queUp = "UPDATE AthleteCompetiAssignmenet SET Name='" + lblAthName.Text + "',Gender='" + lblGender.Text + "',CWeight='" + lblCWeight.Text + "',WeCatog='" + cmbWeiCat.Text + "',ComID='" + cmbComID.Text + "',CName='" + lblComName.Text + "',CDate='" + lblComDate.Text + "' WHERE AthID='" + AthID + "' ";
                conn.Open();
                cmd = new SqlCommand(queUp, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Athlete Competition Assignmenet" + AthID + " recordssuccessfully UPDATED!", "RECORD UPDATED!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Erase();
            }
            catch (Exception UpErr)
            {
                MessageBox.Show("Error while Update..." + Environment.NewLine + UpErr);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            AthID = cmbSearch.SelectedItem.ToString();
            DialogResult resDel = MessageBox.Show("Are you sure, You want to DELETE Competition ID: " + AthID + " records from the Database??? ", "Confirm to DELETE!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resDel == DialogResult.Yes)
            {
                try
                {
                    String queDel = "DELETE FROM AthleteCompetiAssignmenet WHERE AthID='" + AthID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queDel, conn);
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Athlete Competition Assignmenet ID:" + AthID + " record successfully DELETED from the Database!", "DELETED!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();

                }
                catch (Exception DelErr)
                {
                    MessageBox.Show("Error while Delete..." + Environment.NewLine + DelErr);
                }
            }
        }

        private void cmbWeiCat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            //in this code when i click the search button the error is occur
            try 
            {
                serID = cmbSearch.SelectedItem.ToString();
                if (cmbSearch.SelectedIndex > 0)
                {
                    String cmid = "";
                    String queGet = "SELECT * FROM AthleteCompetiAssignmenet WHERE AthID = '" + serID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queGet, conn);
                    SqlDataReader Ry = cmd.ExecuteReader();
                    while (Ry.Read())
                    {
                        lblAthName.Text = Ry.GetValue(1).ToString();
                        lblGender.Text = Ry.GetValue(2).ToString();
                        decimal cWeight = Convert.ToDecimal(Ry["CWeight"]);
                        lblCWeight.Text = cWeight.ToString("F2"); // 2 decimal places
                        cmbWeiCat.Text = Ry.GetValue(4).ToString();
                        cmid = Ry.GetValue(5).ToString();
                        lblComName.Text= Ry.GetValue(6).ToString();
            
                        DateTime compDate = Convert.ToDateTime(Ry.GetValue(7)); //format the date to show only date part
                        lblComDate.Text = compDate.ToString("MM/dd/yyyy");
                        
                    }
                    conn.Close();
                    cmbComID.SelectedItem = cmid;
                }
                else
                {
                    lblAthName.Text = "";
                    lblGender.Text = "";
                    lblCWeight.Text = "";
                    cmbWeiCat.Text = "";
                    cmbComID.Text = "";
                    lblComName.Text = "";
                    lblComDate.Text = "";
                }

            }
            catch (Exception ChErr)
            {
                MessageBox.Show("Error while Index Change..." + Environment.NewLine + ChErr);
            }
        }

        private void frmAthleteCompetitionAssignment_Load(object sender, EventArgs e)
        {
            LoadAthID();
            LoadComID();
            cmbSearch.Visible = false;
            cmbWeiCat.SelectedIndex = 0;
            
        }
    }
}
