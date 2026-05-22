using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Admin_Rates_Control : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";

        public Admin_Rates_Control()
        {
            InitializeComponent();

            SetupInputLimits();
            LoadRates();
        }

        private void SetupInputLimits()
        {
            COMMERCIAL_MR.MaxLength = 10;
            INDUSTRIAL_MR.MaxLength = 10;
            RESIDENTIAL_MR.MaxLength = 10;

            COMMERCIAL_PA.MaxLength = 10;
            INDUSTRIAL_PA.MaxLength = 10;
            RESEDENTIAL_PA.MaxLength = 10;

            COMMERCIAL_PENALTY.MaxLength = 10;
            INDUSTRIAL_PENALTY.MaxLength = 10;
            RESEDENTIAL_PENALTY.MaxLength = 10;

            textBox1.MaxLength = 3;

            COMMERCIAL_MR.KeyPress += DecimalOnly_KeyPress;
            INDUSTRIAL_MR.KeyPress += DecimalOnly_KeyPress;
            RESIDENTIAL_MR.KeyPress += DecimalOnly_KeyPress;

            COMMERCIAL_PA.KeyPress += DecimalOnly_KeyPress;
            INDUSTRIAL_PA.KeyPress += DecimalOnly_KeyPress;
            RESEDENTIAL_PA.KeyPress += DecimalOnly_KeyPress;

            COMMERCIAL_PENALTY.KeyPress += DecimalOnly_KeyPress;
            INDUSTRIAL_PENALTY.KeyPress += DecimalOnly_KeyPress;
            RESEDENTIAL_PENALTY.KeyPress += DecimalOnly_KeyPress;

            textBox1.KeyPress += WholeNumberOnly_KeyPress;
        }

        private void DecimalOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.' && textBox != null && !textBox.Text.Contains("."))
                return;

            e.Handled = true;
        }

        private void WholeNumberOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            e.Handled = true;
        }

        private void LoadRates()
        {
            try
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
                            string customerType = reader["CUSTOMER_TYPE"].ToString().Trim().ToUpper();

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

                            if (!string.IsNullOrWhiteSpace(dueDate))
                            {
                                textBox1.Text = dueDate;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rates:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidMoney(string value)
        {
            decimal number;

            if (!decimal.TryParse(value, out number))
                return false;

            if (number < 0)
                return false;

            if (number > 999999)
                return false;

            return true;
        }

        private bool IsValidDueDate(string value)
        {
            int days;

            if (!int.TryParse(value, out days))
                return false;

            if (days < 0)
                return false;

            if (days > 365)
                return false;

            return true;
        }

        private void UpdateRate(SqlConnection con, string customerType, decimal minimumRate, decimal perAdditional, int dueDate, decimal penaltyAmount)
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

        private void UPDATE_Click(object sender, EventArgs e)
        {
            if (!IsValidMoney(COMMERCIAL_MR.Text) ||
                !IsValidMoney(INDUSTRIAL_MR.Text) ||
                !IsValidMoney(RESIDENTIAL_MR.Text) ||
                !IsValidMoney(COMMERCIAL_PA.Text) ||
                !IsValidMoney(INDUSTRIAL_PA.Text) ||
                !IsValidMoney(RESEDENTIAL_PA.Text) ||
                !IsValidMoney(COMMERCIAL_PENALTY.Text) ||
                !IsValidMoney(INDUSTRIAL_PENALTY.Text) ||
                !IsValidMoney(RESEDENTIAL_PENALTY.Text) ||
                !IsValidDueDate(textBox1.Text))
            {
                MessageBox.Show("Please enter valid numbers only. Rates must not be negative, and due date must be 0 to 365 days.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    int dueDate = Convert.ToInt32(textBox1.Text.Trim());

                    UpdateRate(con, "COMMERCIAL",
                        Convert.ToDecimal(COMMERCIAL_MR.Text.Trim()),
                        Convert.ToDecimal(COMMERCIAL_PA.Text.Trim()),
                        dueDate,
                        Convert.ToDecimal(COMMERCIAL_PENALTY.Text.Trim()));

                    UpdateRate(con, "INDUSTRIAL",
                        Convert.ToDecimal(INDUSTRIAL_MR.Text.Trim()),
                        Convert.ToDecimal(INDUSTRIAL_PA.Text.Trim()),
                        dueDate,
                        Convert.ToDecimal(INDUSTRIAL_PENALTY.Text.Trim()));

                    UpdateRate(con, "RESIDENTIAL",
                        Convert.ToDecimal(RESIDENTIAL_MR.Text.Trim()),
                        Convert.ToDecimal(RESEDENTIAL_PA.Text.Trim()),
                        dueDate,
                        Convert.ToDecimal(RESEDENTIAL_PENALTY.Text.Trim()));
                }

                MessageBox.Show("Rates updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating rates:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void COMMERCIAL_MR_TextChanged(object sender, EventArgs e) { }
        private void INDUSTRIAL_MR_TextChanged(object sender, EventArgs e) { }
        private void RESIDENTIAL_MR_TextChanged(object sender, EventArgs e) { }
        private void COMMERCIAL_PA_TextChanged(object sender, EventArgs e) { }
        private void INDUSTRIAL_PA_TextChanged(object sender, EventArgs e) { }
        private void RESEDENTIAL_PA_TextChanged(object sender, EventArgs e) { }
        private void COMMERCIAL_PENALTY_TextChanged(object sender, EventArgs e) { }
        private void INDUSTRIAL_PENALTY_TextChanged(object sender, EventArgs e) { }
        private void RESEDENTIAL_PENALTY_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}