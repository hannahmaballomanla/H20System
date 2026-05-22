using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Admin_Rates_Control : UserControl
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_Rates_Control()
        {
            InitializeComponent();
            LoadRates();
        }

        private void LoadRates()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM dbo.MODIFICATIONS";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string customerType = reader["CUSTOMER_TYPE"].ToString();

                        string minimumRate = reader["MINIMUM_PER_CUBIC_METER"] == DBNull.Value ? "" : reader["MINIMUM_PER_CUBIC_METER"].ToString();
                        string perAdditional = reader["PER_ADDITIONAL"] == DBNull.Value ? "" : reader["PER_ADDITIONAL"].ToString();
                        string dueDate = reader["DUE_DATE"] == DBNull.Value ? "" : reader["DUE_DATE"].ToString();
                        string penalty = reader["PENALTY_AMOUNT"] == DBNull.Value ? "" : reader["PENALTY_AMOUNT"].ToString();

                        if (customerType == "COMMERCIAL")
                        {
                            COMMERCIAL_MR.Text = minimumRate;
                            COMMERCIAL_PA.Text = perAdditional;
                            COMMERCIAL_PENALTY.Text = penalty;
                        }
                        else if (customerType == "INDUSTRIAL")
                        {
                            INDUSTRIAL_MR.Text = minimumRate;
                            INDUSTRIAL_PA.Text = perAdditional;
                            INDUSTRIAL_PENALTY.Text = penalty;
                        }
                        else if (customerType == "RESIDENTIAL")
                        {
                            RESIDENTIAL_MR.Text = minimumRate;
                            RESEDENTIAL_PA.Text = perAdditional;
                            RESEDENTIAL_PENALTY.Text = penalty;
                        }

                        textBox1.Text = dueDate;
                    }
                }
            }
        }

        private bool IsValidNumber(string value)
        {
            int number;
            return int.TryParse(value, out number) && number >= 0;
        }

        private void UpdateRate(SqlConnection con, string customerType, string minimumRate, string perAdditional, string dueDate, string penaltyAmount)
        {
            string query = @"
                UPDATE dbo.MODIFICATIONS
                SET
                    MINIMUM_PER_CUBIC_METER = @MinimumRate,
                    PER_ADDITIONAL = @PerAdditional,
                    DUE_DATE = @DueDate,
                    PENALTY_AMOUNT = @PenaltyAmount
                WHERE CUSTOMER_TYPE = @CustomerType";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@CustomerType", customerType);
                cmd.Parameters.AddWithValue("@MinimumRate", minimumRate);
                cmd.Parameters.AddWithValue("@PerAdditional", perAdditional);
                cmd.Parameters.AddWithValue("@DueDate", dueDate);
                cmd.Parameters.AddWithValue("@PenaltyAmount", penaltyAmount);

                cmd.ExecuteNonQuery();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            if (!IsValidNumber(COMMERCIAL_MR.Text) ||
                !IsValidNumber(INDUSTRIAL_MR.Text) ||
                !IsValidNumber(RESIDENTIAL_MR.Text) ||
                !IsValidNumber(COMMERCIAL_PA.Text) ||
                !IsValidNumber(INDUSTRIAL_PA.Text) ||
                !IsValidNumber(RESEDENTIAL_PA.Text) ||
                !IsValidNumber(COMMERCIAL_PENALTY.Text) ||
                !IsValidNumber(INDUSTRIAL_PENALTY.Text) ||
                !IsValidNumber(RESEDENTIAL_PENALTY.Text) ||
                !IsValidNumber(textBox1.Text))
            {
                MessageBox.Show("Please enter valid numbers only.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                UpdateRate(con, "COMMERCIAL", COMMERCIAL_MR.Text.Trim(), COMMERCIAL_PA.Text.Trim(), textBox1.Text.Trim(), COMMERCIAL_PENALTY.Text.Trim());
                UpdateRate(con, "INDUSTRIAL", INDUSTRIAL_MR.Text.Trim(), INDUSTRIAL_PA.Text.Trim(), textBox1.Text.Trim(), INDUSTRIAL_PENALTY.Text.Trim());
                UpdateRate(con, "RESIDENTIAL", RESIDENTIAL_MR.Text.Trim(), RESEDENTIAL_PA.Text.Trim(), textBox1.Text.Trim(), RESEDENTIAL_PENALTY.Text.Trim());
            }

            MessageBox.Show("Rates updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadRates();
        }

        private void COMMERCIAL_MR_TextChanged(object sender, EventArgs e)
        {

        }

        private void INDUSTRIAL_MR_TextChanged(object sender, EventArgs e)
        {

        }

        private void RESIDENTIAL_MR_TextChanged(object sender, EventArgs e)
        {

        }

        private void COMMERCIAL_PA_TextChanged(object sender, EventArgs e)
        {

        }

        private void INDUSTRIAL_PA_TextChanged(object sender, EventArgs e)
        {

        }

        private void RESEDENTIAL_PA_TextChanged(object sender, EventArgs e)
        {

        }

        private void COMMERCIAL_PENALTY_TextChanged(object sender, EventArgs e)
        {

        }

        private void INDUSTRIAL_PENALTY_TextChanged(object sender, EventArgs e)
        {

        }

        private void RESEDENTIAL_PENALTY_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
