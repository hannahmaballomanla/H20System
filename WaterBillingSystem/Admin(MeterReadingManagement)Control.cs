using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WaterBillingSystem
{
    public partial class Admin_MeterReadingManagement_Control : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_MeterReadingManagement_Control()
        {
            InitializeComponent();
            SetupInputLimits();
            LoadConsumer();
            CUSTOMERS.CellClick += CUSTOMERS_CellClick;
        }
        private void LoadConsumer()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    ACCOUNT_NUMBER,
                    FIRSTNAME,
                    LASTNAME,
                    METER_NUMBER,
                    PREVIOUS_READING,
                    CURRENT_READING,    
                    CONSUMPTION, 
                    ACCOUNT_STATUS,
                    CUSTOMER_TYPE,
                    READING_DATE
                FROM dbo.CUSTOMER_MANAGEMENT";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
        }

        private void SetupInputLimits()
        {
            ACCOUNT_NUMBER.MaxLength = 30;
            FIRST_NAME.MaxLength = 75;
            LAST_NAME.MaxLength = 75;
            METER_NUMBER.MaxLength = 50;
            ACCOUNT_STATUS.MaxLength = 20;
            CUSTOMER_TYPE.MaxLength = 50;
            PREVIOUS_READING.MaxLength = 10;
            CURRENT_READING.MaxLength = 10;
            CONSUMPTION.MaxLength = 10;

            CURRENT_READING.KeyPress += DecimalOnly_KeyPress;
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

        private void CUSTOMERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = CUSTOMERS.Rows[e.RowIndex];

                ACCOUNT_NUMBER.Text = row.Cells["ACCOUNT_NUMBER"].Value.ToString();
                FIRST_NAME.Text = row.Cells["FIRSTNAME"].Value.ToString();
                LAST_NAME.Text = row.Cells["LASTNAME"].Value.ToString();
                METER_NUMBER.Text = row.Cells["METER_NUMBER"].Value.ToString();
                ACCOUNT_STATUS.Text = row.Cells["ACCOUNT_STATUS"].Value.ToString();
                CUSTOMER_TYPE.Text = row.Cells["CUSTOMER_TYPE"].Value.ToString();
                PREVIOUS_READING.Text = row.Cells["CURRENT_READING"].Value.ToString();
                CURRENT_READING.Clear();
                CONSUMPTION.Text = row.Cells["CONSUMPTION"].Value.ToString();

                string status = ACCOUNT_STATUS.Text.Trim().ToUpper();

                if (status == "INACTIVE" || status == "DISCONNECTED")
                {
                    CURRENT_READING.Enabled = false;
                    UPDATE.Enabled = false;
                }
                else
                {
                    CURRENT_READING.Enabled = true;
                    UPDATE.Enabled = true;
                }
            }
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private int GetNextBillId(SqlConnection con)
        {
            string query = "SELECT ISNULL(MAX(BILL_ID), 0) + 1 FROM dbo.BILLING_MANAGEMENT";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetCustomerId(SqlConnection con, string accountNumber)
        {
            string query = "SELECT CUSTOMER_ID FROM dbo.CUSTOMER_MANAGEMENT WHERE ACCOUNT_NUMBER = @AccountNumber";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ACCOUNT_NUMBER_TextChanged(object sender, EventArgs e)
        {

        }

        private void UPDATE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ACCOUNT_NUMBER.Text))
            {
                MessageBox.Show("Please select a customer first.", "No Customer Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newCurrentReading;

            if (!decimal.TryParse(CURRENT_READING.Text, out newCurrentReading))
            {
                MessageBox.Show("Please enter a valid current reading.", "Invalid Reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CURRENT_READING.Focus();
                return;
            }

            if (newCurrentReading < 0)
            {
                MessageBox.Show("Current reading cannot be negative.", "Invalid Reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CURRENT_READING.Focus();
                return;
            }

            if (newCurrentReading > 999999)
            {
                MessageBox.Show("Current reading is too large.", "Overflow Prevention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CURRENT_READING.Focus();
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                DateTime dateGenerated = DateTime.Now;
                string billingMonth = dateGenerated.ToString("MMMM yyyy");

                if (BillAlreadyExists(con, ACCOUNT_NUMBER.Text.Trim(), billingMonth))
                {
                    MessageBox.Show("This customer already has a bill for this billing month.", "Duplicate Bill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal oldCurrentReading = 0;

                string getOldReadingQuery = @"
            SELECT ISNULL(CURRENT_READING, 0)
            FROM dbo.CUSTOMER_MANAGEMENT
            WHERE ACCOUNT_NUMBER = @AccountNumber";

                using (SqlCommand cmd = new SqlCommand(getOldReadingQuery, con))
                {
                    cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNT_NUMBER.Text.Trim());

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("Customer record was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    oldCurrentReading = Convert.ToDecimal(result);
                }

                if (newCurrentReading < oldCurrentReading)
                {
                    MessageBox.Show("New current reading cannot be lower than the old current reading.", "Invalid Reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CURRENT_READING.Focus();
                    return;
                }

                decimal consumption = newCurrentReading - oldCurrentReading;

                if (consumption <= 0)
                {
                    MessageBox.Show("Consumption must be greater than 0 to generate a bill.", "No Consumption", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int customerId = GetCustomerId(con, ACCOUNT_NUMBER.Text.Trim());

                if (customerId == 0)
                {
                    MessageBox.Show("Customer record was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal ratePerCubicMeter = 25.00m;
                decimal totalAmount = consumption * ratePerCubicMeter;
                DateTime dueDate = dateGenerated.AddDays(15);

                string updateReadingQuery = @"
            UPDATE dbo.CUSTOMER_MANAGEMENT
            SET
                PREVIOUS_READING = @OldCurrentReading,
                CURRENT_READING = @NewCurrentReading,
                CONSUMPTION = @Consumption,
                READING_DATE = @ReadingDate
            WHERE ACCOUNT_NUMBER = @AccountNumber";

                using (SqlCommand cmd = new SqlCommand(updateReadingQuery, con))
                {
                    cmd.Parameters.AddWithValue("@OldCurrentReading", oldCurrentReading);
                    cmd.Parameters.AddWithValue("@NewCurrentReading", newCurrentReading);
                    cmd.Parameters.AddWithValue("@Consumption", consumption);
                    cmd.Parameters.AddWithValue("@ReadingDate", dateGenerated);
                    cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNT_NUMBER.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                int billId = GetNextBillId(con);

                string insertBillQuery = @"
            INSERT INTO dbo.BILLING_MANAGEMENT
            (
                BILL_ID,
                CUSTOMER_ID,
                ACCOUNT_NUMBER,
                BILLING_MONTH,
                CONSUMPTION,
                RATE_PER_CUBIC_METER,
                TOTAL_AMOUNT,
                PENALTY_AMOUNT,
                DUE_DATE,
                BILL_STATUS,
                DATE_GENERATED
            )
            VALUES
            (
                @BillId,
                @CustomerId,
                @AccountNumber,
                @BillingMonth,
                @Consumption,
                @RatePerCubicMeter,
                @TotalAmount,
                @PenaltyAmount,
                @DueDate,
                @BillStatus,
                @DateGenerated
            )";

                using (SqlCommand billCmd = new SqlCommand(insertBillQuery, con))
                {
                    billCmd.Parameters.AddWithValue("@BillId", billId);
                    billCmd.Parameters.AddWithValue("@CustomerId", customerId);
                    billCmd.Parameters.AddWithValue("@AccountNumber", ACCOUNT_NUMBER.Text.Trim());
                    billCmd.Parameters.AddWithValue("@BillingMonth", billingMonth);
                    billCmd.Parameters.AddWithValue("@Consumption", consumption);
                    billCmd.Parameters.AddWithValue("@RatePerCubicMeter", ratePerCubicMeter);
                    billCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    billCmd.Parameters.AddWithValue("@PenaltyAmount", 0);
                    billCmd.Parameters.AddWithValue("@DueDate", dueDate);
                    billCmd.Parameters.AddWithValue("@BillStatus", "Unpaid");
                    billCmd.Parameters.AddWithValue("@DateGenerated", dateGenerated);

                    billCmd.ExecuteNonQuery();
                }

                PREVIOUS_READING.Text = oldCurrentReading.ToString("0.00");
                CONSUMPTION.Text = consumption.ToString("0.00");
            }

            MessageBox.Show("Meter reading updated and new billing record created successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadConsumer();
            CURRENT_READING.Clear();
        }

        private bool BillAlreadyExists(SqlConnection con, string accountNumber, string billingMonth)
        {
            string query = @"
        SELECT COUNT(*)
        FROM dbo.BILLING_MANAGEMENT
        WHERE ACCOUNT_NUMBER = @AccountNumber
        AND BILLING_MONTH = @BillingMonth";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                cmd.Parameters.AddWithValue("@BillingMonth", billingMonth);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private void CURRENT_READING_TextChanged(object sender, EventArgs e)
        {
            decimal previousReading;
            decimal currentReading;

            if (decimal.TryParse(PREVIOUS_READING.Text, out previousReading) &&
                decimal.TryParse(CURRENT_READING.Text, out currentReading) &&
                currentReading >= previousReading)
            {
                CONSUMPTION.Text = (currentReading - previousReading).ToString("0.00");
            }
            else
            {
                CONSUMPTION.Clear();
            }
        }

        private void PREVIOUS_READING_TextChanged(object sender, EventArgs e)
        {

        }

        private void ACCOUNT_STATUS_TextChanged(object sender, EventArgs e)
        {

        }

        private void CONSUMPTION_TextChanged(object sender, EventArgs e)
        {

        }

        private void CUSTOMER_TYPE_TextChanged(object sender, EventArgs e)
        {

        }

        private void FIRST_NAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void LAST_NAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void METER_NUMBER_TextChanged(object sender, EventArgs e)
        {

        }

        private void SEARCHBAR_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SEARCHBAR.Text))
            {
                LoadConsumer();
            }
            else
            {
                SearchCustomer();
            }
        }

        private void SearchCustomer()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    ACCOUNT_NUMBER,
                    FIRSTNAME,
                    LASTNAME,
                    METER_NUMBER,
                    PREVIOUS_READING,
                    CURRENT_READING,    
                    CONSUMPTION, 
                    ACCOUNT_STATUS,
                    CUSTOMER_TYPE,
                    READING_DATE
                FROM dbo.CUSTOMER_MANAGEMENT
                WHERE ACCOUNT_NUMBER LIKE @Search
                OR FIRSTNAME LIKE @Search
                OR LASTNAME LIKE @Search
                OR METER_NUMBER LIKE @Search
                OR ACCOUNT_STATUS LIKE @Search
                OR CUSTOMER_TYPE LIKE @Search";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + SEARCHBAR.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    CUSTOMERS.DataSource = dt;
                }
            }
        }

        private void BILLINGMONTH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
