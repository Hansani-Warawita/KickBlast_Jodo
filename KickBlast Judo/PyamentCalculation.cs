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
    public partial class frmPyamentCalculation : Form
    {
        public frmPyamentCalculation()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-6503LH0U;Initial Catalog=KickBlastJudo;Integrated Security=True");
        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        string AthID,tplan;
        decimal WC,CC,PC,Tot; // to store the weekly,competition,privatecoach,total cost
        decimal Pchours, ComE;//to store textbox values
        private void btnLogout_Click(object sender, EventArgs e)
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
                string queAthID = "SELECT AthID FROM AthleteReg";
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
                if((cmbAthID.Items.Count > 0))
                {
                    cmbAthID.SelectedIndex = 0;
                }

            }
            catch (Exception loadCOMIDErr)
            {
                MessageBox.Show("Error while AthID Generating..." + Environment.NewLine + loadCOMIDErr);
            }
        }

        private void frmPyamentCalculation_Load(object sender, EventArgs e)
        {
            LoadAthID();
            cmbMonth.SelectedIndex = 0;
            cmbAthIDSer.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            btnUp.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AthID = cmbAthID.SelectedItem.ToString();
            string Month = cmbMonth.SelectedItem.ToString();
            try
            {
                String queSave = "INSERT INTO MonthlyPaymentCalcu(AthID,Name,TPlan,Month,PCoH,NoComEnte,WeeCost,CompCost,PCoCost,TotCost) VALUES('" + AthID + "','" + lblAthName.Text + "','" + lblTplan.Text + "','" + Month + "','" + txtPCoach.Text + "','" + txtComEntered.Text + "','" + lblWeCost.Text + "','" + lblComCost.Text + "','" + lblPriCost.Text + "','" + lblTotCost.Text + "')";
                conn.Open();
                cmd = new SqlCommand(queSave, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Athlete ID:" + AthID + " Calculation details successfully SAVE to the Database!", "Calculation Save Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                String query = "SELECT DISTINCT AthID FROM MonthlyPaymentCalcu";//get AthIDs without duplicate
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAthIDSer.Items.Clear();
                cmbAthIDSer.Items.Add("--SELECT--");


                foreach (DataRow row in dt.Rows)
                {
                    cmbAthIDSer.Items.Add(row["AthID"].ToString());
                }
                if (cmbAthIDSer.Items.Count > 0)
                    cmbAthIDSer.SelectedIndex = 0;

                cmbMonth.SelectedIndex = 0;
                cmbAthID.Visible = false;
                btnSave.Visible = false;
                btnCalculate.Visible = false;
                btnUp.Visible = true;
                btnDelete.Visible = true;
                cmbAthIDSer.Visible = true;
            
            }
            catch (Exception SeaErr)
            {
                MessageBox.Show("Error while Delete..." + Environment.NewLine + SeaErr);
            }
        }

        private void cmbAthIDSer_SelectedIndexChanged(object sender, EventArgs e)
        {
            string AthIDSer = cmbAthIDSer.SelectedItem.ToString();

            if (cmbAthIDSer.SelectedIndex > 0)
            {
                try
                {
                    String queryAth = "SELECT Name,TPlan FROM MonthlyPaymentCalcu WHERE AthID='" + AthIDSer + "'";
                    SqlCommand cmd1 = new SqlCommand(queryAth, conn);
                    cmd1.Parameters.AddWithValue("AthID", AthIDSer);
                    conn.Open();
                    SqlDataReader reader = cmd1.ExecuteReader();
                    if (reader.Read())
                    {
                        lblAthName.Text = reader["Name"].ToString();
                        lblTplan.Text = reader["TPlan"].ToString();

                        if (lblTplan.Text.Trim().Equals("Beginner", StringComparison.OrdinalIgnoreCase))
                        {
                            txtComEntered.Visible = false;
                            lblComentry.Visible = false;
                        }
                        else
                        {
                            txtComEntered.Visible = true;
                            lblComentry.Visible = true;
                        }
                    }
                    conn.Close();
                    //load available month for selected athlete
                    string queryMonth = "SELECT DISTINCT Month FROM MonthlyPaymentCalcu WHERE AthID ='" + AthIDSer + "'";
                    SqlDataAdapter da = new SqlDataAdapter(queryMonth, conn);
                    da.SelectCommand.Parameters.AddWithValue("AthID", AthIDSer);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbMonth.Items.Clear();
                    cmbMonth.Items.Add("--SELECT--");
                    foreach (DataRow row in dt.Rows)
                    {
                        cmbMonth.Items.Add(row["Month"].ToString());
                    }

                    if (cmbMonth.Items.Count > 0)
                        cmbMonth.SelectedIndex = 0;
                    
                }
                catch (Exception ChErr)
                {
                    MessageBox.Show("Error while Index Change..." + Environment.NewLine + ChErr);
                    conn.Close();
                }

            }
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            AthID = cmbAthIDSer.SelectedItem.ToString();
            string month = cmbMonth.SelectedItem.ToString();
            DialogResult resDel = MessageBox.Show("Are you sure, You want to DELETE Calculatio detaiols of: " + AthID + " calculated Month: "+month+" records from the Database??? ", "Confirm to DELETE!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resDel == DialogResult.Yes)
            {
                try
                {
                    String queDel = "DELETE FROM MonthlyPaymentCalcu WHERE AthID = @AthID AND Month = @Month ";
                    cmd = new SqlCommand(queDel, conn);
                    cmd.Parameters.AddWithValue("@AthID", AthID);
                    cmd.Parameters.AddWithValue("@Month", month);

                    conn.Open();
                    cmd.ExecuteNonQuery(); // Now this has the correct parameters
                    conn.Close();

                    MessageBox.Show("Monthly Calculation Details of:" + AthID + " for: "+month+ "  record successfully DELETED from the Database!", "DELETED!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Erase();

                }
                catch (Exception DelErr)
                {
                    MessageBox.Show("Error while Delete..." + Environment.NewLine + DelErr);
                }
            }
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAthIDSer.SelectedIndex > 0 && cmbMonth.SelectedIndex > 0)
            {
                AthID = cmbAthIDSer.SelectedItem.ToString();
                string selectedMonth = cmbMonth.SelectedItem.ToString();

                try
                {
                    string query = "SELECT * FROM MonthlyPaymentCalcu WHERE AthID ='" + AthID + "' AND Month ='" + selectedMonth + "'";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@AthID", AthID);
                    cmd.Parameters.AddWithValue("@Month", selectedMonth);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtPCoach.Text = reader["PCoH"].ToString();
                        txtComEntered.Text = reader["NoComEnte"].ToString();
                        lblWeCost.Text = reader["WeeCost"].ToString();
                        lblComCost.Text = reader["CompCost"].ToString();
                        lblPriCost.Text = reader["PCoCost"].ToString();
                        lblTotCost.Text = reader["TotCost"].ToString();
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading month data: " + ex.Message);
                    conn.Close();
                }
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            AthID = cmbAthIDSer.SelectedItem.ToString();
            string month = cmbMonth.SelectedItem.ToString();

            decimal pcoHours = string.IsNullOrWhiteSpace(txtPCoach.Text) ? 0 : decimal.Parse(txtPCoach.Text);
            decimal comEntered = string.IsNullOrWhiteSpace(txtComEntered.Text) ? 0 : decimal.Parse(txtComEntered.Text);

            decimal PC = pcoHours * 90.50m;
            decimal CC = comEntered * 220.00m;
            decimal WC = 0;
            string tplan = lblTplan.Text;
            //recalculate on updates
            if (tplan == "Beginner")
                WC = 8 * 250.00m;
            else if (tplan == "Intermediate")
                WC = 12 * 300.00m;
            else
                WC = 20 * 350.00m;

            decimal total = WC + PC + CC;


            //update database
            try
            {
                string updateQuery = "UPDATE MonthlyPaymentCalcu SET PCoH=@PCoH, NoComEnte=@NoComEnte, WeeCost=@WeeCost, CompCost=@CompCost, PCoCost=@PCoCost, TotCost=@TotCost WHERE AthID=@AthID AND Month=@Month";
                SqlCommand cmdUpdate = new SqlCommand(updateQuery, conn);
                cmdUpdate.Parameters.AddWithValue("@PCoH", pcoHours);
                cmdUpdate.Parameters.AddWithValue("@NoComEnte", comEntered);
                cmdUpdate.Parameters.AddWithValue("@WeeCost", WC);
                cmdUpdate.Parameters.AddWithValue("@CompCost", CC);
                cmdUpdate.Parameters.AddWithValue("@PCoCost", PC);
                cmdUpdate.Parameters.AddWithValue("@TotCost", total);
                cmdUpdate.Parameters.AddWithValue("@AthID", AthID);
                cmdUpdate.Parameters.AddWithValue("@Month", month);

                conn.Open();
                int rows = cmdUpdate.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    MessageBox.Show("Calculation updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Update failed. No matching record found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // Update UI labels
                lblWeCost.Text = WC.ToString("0.00");
                lblPriCost.Text = PC.ToString("0.00");
                lblComCost.Text = CC.ToString("0.00");
                lblTotCost.Text = total.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during update: " + ex.Message);
                conn.Close();
            }
        }

        private void cmbAthID_SelectedIndexChanged(object sender, EventArgs e)
        {
            AthID = cmbAthID.SelectedItem.ToString();
            if (cmbAthID.SelectedIndex > 0)
            {
                try
                {
                    String queAth = "SELECT Name,TPlan FROM AthleteReg WHERE AthID='" + AthID + "'";
                    conn.Open();
                    cmd = new SqlCommand(queAth, conn);
                    SqlDataReader Rm = cmd.ExecuteReader();

                    while (Rm.Read())
                    {
                        lblAthName.Text = Rm.GetValue(0).ToString();
                        lblTplan.Text = Rm.GetValue(1).ToString();

                        if (lblTplan.Text.Trim().Equals("Beginner", StringComparison.OrdinalIgnoreCase))//check the selected Athlete's Tplan is beginner
                        {
                            txtComEntered.Visible = false; //if that Athlete a beginner hide the no. of competition enetered label and textbox
                            lblComentry.Visible = false;
                        }
                        else
                        {
                            txtComEntered.Visible = true;
                            lblComentry.Visible = true;
                        }

                    }
                    conn.Close();
                }
                catch (Exception SeleAthIDErr)
                {
                    MessageBox.Show("Error while selecting the Athlete..." + Environment.NewLine + SeleAthIDErr);
                }
            }
            else
            {
                lblAthName.Text = "";
                lblTplan.Text = "";
            }
        }

        private void Erase()
        {
            lblTplan.Text = "";
            lblAthName.Text = "";
            cmbAthID.SelectedIndex = 0;
            cmbMonth.SelectedIndex = 0;
            cmbAthIDSer.SelectedIndex = 0;
            cmbAthIDSer.Visible = false;
            cmbAthID.Visible = true;//should be display when again click clear
            txtPCoach.Text = "";
            txtComEntered.Text = "";
            lblPriCost.Text = "";
            lblTotCost.Text = "";
            lblWeCost.Text = "";
            lblComCost.Text = "";
            btnUp.Visible = false;
            btnDelete.Visible = false;
            btnSave.Visible = true;
            btnCalculate.Visible = true;
            cmbAthID.Focus();
        }
        private void btnCl_Click(object sender, EventArgs e)
        {
            Erase();
        }

        //this function for check the duplication in calculation. called in calculation button
        private bool calculationExist(string athID,string month)//after save button code check this
        {
            bool exists = false;
            try
            {
                string query = "SELECT COUNT(*) FROM MonthlyPaymentCalcu WHERE AthID ='" + AthID + "' AND Month ='" + month + "'";
                using (SqlCommand cmdCheck = new SqlCommand(query, conn))
                {
                    cmdCheck.Parameters.AddWithValue("AthID", AthID);
                    cmdCheck.Parameters.AddWithValue("Month", month);

                    conn.Open();
                    int count = (int)cmdCheck.ExecuteScalar();
                    exists = count > 0;
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking existing calculation: " + ex.Message);
                conn.Close();
            }

            return exists;
        }
        


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            tplan = lblTplan.Text; //Training plan
            Pchours = string.IsNullOrWhiteSpace(txtPCoach.Text) ? 0 : decimal.Parse(txtPCoach.Text);  // private coaching hours textbox
            string selectedMonth = cmbMonth.SelectedItem?.ToString();//for check the duplication

            //check the user select a month
            if (cmbMonth.SelectedIndex <= 0 || string.IsNullOrWhiteSpace(cmbMonth.SelectedItem?.ToString()))
            {
                MessageBox.Show("Please select a month before calculating.", "Month Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //after save button code check this
            if (calculationExist(AthID, selectedMonth))
            {
                MessageBox.Show("This athlete already has a calculation for the selected month. Please update or choose a different month.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            

            Pchours = string.IsNullOrWhiteSpace(txtPCoach.Text) ? 0 : decimal.Parse(txtPCoach.Text);
            //check the private no. of coaching hours
            if (Pchours > 20)
            {
                MessageBox.Show("Private Coaching hours cannot exceed 20 hours.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal hourRate = 90.50m; // private coaching hourly rate
            decimal BRate = 250.00m;   // beginner weekly rate
            decimal IRate = 300.00m;   // intermediate weekly rate
            decimal ERate = 350.00m;  // Elite weekly rate
            decimal CRate = 220.00m;  // competition rate
            if (tplan == "Beginner")
            {
                WC = 8 * BRate;
                PC = Pchours * hourRate;
                Tot = WC + PC;

            }
            else if (tplan == "Intermediate")
            {
                ComE = string.IsNullOrWhiteSpace(txtComEntered.Text) ? 0 : decimal.Parse(txtComEntered.Text);
                WC = 12 * IRate;
                PC = Pchours * hourRate;
                CC = ComE * CRate;
                Tot = WC + PC + CC;
            }
            else
            {
                ComE = string.IsNullOrWhiteSpace(txtComEntered.Text) ? 0 : decimal.Parse(txtComEntered.Text);
                WC = 20 * ERate;
                PC = Pchours * hourRate;
                CC = ComE * CRate;
                Tot = WC + PC + CC;
            }
            lblWeCost.Text = WC.ToString("0.00");
            lblPriCost.Text = PC.ToString("0.00");
            lblComCost.Text = CC.ToString("0.00");
            lblTotCost.Text = Tot.ToString("0.00");
            btnSave.Visible = true;//display the save button
        }
    }
}
