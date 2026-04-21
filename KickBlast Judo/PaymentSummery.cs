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
    public partial class frmPaymentSummery : Form
    {
        public frmPaymentSummery()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-6503LH0U;Initial Catalog=KickBlastJudo;Integrated Security=True");
        SqlDataAdapter SqlDa = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();

        string AthID, month;
        private void btnback_Click(object sender, EventArgs e)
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

                String query = "SELECT DISTINCT AthID FROM MonthlyPaymentCalcu";//select AthID who has calculated paymenets
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbAthID.Items.Clear();
                cmbAthID.Items.Add("--SELECT--");

                foreach (DataRow row in dt.Rows)
                {
                    cmbAthID.Items.Add(row["AthID"].ToString());
                }
                if (cmbAthID.Items.Count > 0)
                    cmbAthID.SelectedIndex = 0;
            }

            catch (Exception SeaErr)
            {
                MessageBox.Show("Error while Delete..." + Environment.NewLine + SeaErr);
            }
        }



        private void frmPaymentSummery_Load(object sender, EventArgs e)
        {
            LoadAthID();
            cmbAthID.SelectedIndexChanged += cmbAthID_SelectedIndexChanged; // Attach event
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbAthID.SelectedIndex <= 0 || cmbMonth.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select both Athlete ID and Month.", "Input Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AthID = cmbAthID.SelectedItem.ToString();
            month = cmbMonth.SelectedItem.ToString();

            try
            {
                string query = "SELECT Name,WeeCost,CompCost,PCoCost,TotCost FROM MonthlyPaymentCalcu WHERE AthID=@AthID AND Month=@Month";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AthID", AthID);
                    cmd.Parameters.AddWithValue("@Month", month);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {

                        lblAthName.Text = reader["Name"].ToString();
                        lblMonthcost.Text = reader["WeeCost"].ToString();
                        lblTot.Text = reader["TotCost"].ToString();

                        // Handle Private Coach Hours
                        if (reader["PCoCost"] != DBNull.Value && Convert.ToInt32(reader["PCoCost"]) > 0)
                        {
                            lblPcoach.Text = reader["PCoCost"].ToString();
                            lblPcoach.Visible = true;
                            lblPrivatehorl.Visible = true; // Optional: label for text like "Private Coach Hours:"
                        }
                        else
                        {
                            lblPcoach.Visible = false;
                            lblPrivatehorl.Visible = false;
                        }
                        // Handle Number of Competitions
                        if (reader["CompCost"] != DBNull.Value && Convert.ToInt32(reader["CompCost"]) > 0)
                        {
                            lblComEnter.Text = reader["CompCost"].ToString();
                            lblComEnter.Visible = true;
                            lblComEnterl.Visible = true; // Optional: label for "No. of Competitions:"
                        }
                        else
                        {
                            lblComEnter.Visible = false;
                            lblComEnterl.Visible = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("No data found for selected Athlete and Month.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading details..." + Environment.NewLine + ex);
            }
        }

        private void btnCl_Click(object sender, EventArgs e)
        {
            cmbAthID.SelectedIndex = 0;
            cmbMonth.SelectedIndex = 0;
            lblAthName.Text = "";
            lblComEnter.Text = "";
            lblMonthcost.Text = "";
            lblPcoach.Text = "";
            lblTot.Text = "";
            cmbAthID.Focus();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to print this bill?", "Confirm Print", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Your bill is being prepared for printing.\nPlease wait...", "Printing", MessageBoxButtons.OK, MessageBoxIcon.Information) ;
            }
        }

        private void cmbAthID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAthID.SelectedIndex <= 0) return;
            AthID = cmbAthID.SelectedItem.ToString();

            try
            {
                string query = "SELECT DISTINCT Month FROM MonthlyPaymentCalcu WHERE AthID = @AthID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@AthID", AthID);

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
            catch (Exception MonthErr)
            {
                MessageBox.Show("Error while selecting month..." + Environment.NewLine + MonthErr);
            }
        }
    }
}

       
        
    
        
