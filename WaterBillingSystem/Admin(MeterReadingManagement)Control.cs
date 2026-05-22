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
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_MeterReadingManagement_Control()
        {
            InitializeComponent();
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

                if (ACCOUNT_STATUS.Text == "INACTIVE")
                {
                    CURRENT_READING.Enabled = false;
                    UPDATE.Enabled = false;
                }
                else if (ACCOUNT_STATUS.Text == "DISCONNECTED")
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
                return Convert.ToInt32(cmd.ExecuteScalar());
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

            decimal oldCurrentReading = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string getOldReadingQuery = @"
                SELECT ISNULL(CURRENT_READING, 0)
                FROM dbo.CUSTOMER_MANAGEMENT
                WHERE ACCOUNT_NUMBER = @AccountNumber";

                using (SqlCommand cmd = new SqlCommand(getOldReadingQuery, con))
                {
                    cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNT_NUMBER.Text.Trim());
                    oldCurrentReading = Convert.ToDecimal(cmd.ExecuteScalar());
                }

                if (newCurrentReading < oldCurrentReading)
                {
                    MessageBox.Show("New current reading cannot be lower than the old current reading.", "Invalid Reading", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CURRENT_READING.Focus();
                    return;
                }

                decimal consumption = newCurrentReading - oldCurrentReading;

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
                    cmd.Parameters.AddWithValue("@ReadingDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNT_NUMBER.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                decimal ratePerCubicMeter = 25.00m;
                decimal totalAmount = consumption * ratePerCubicMeter;
                DateTime dateGenerated = DateTime.Now;
                DateTime dueDate = dateGenerated.AddDays(15);
                string billingMonth = dateGenerated.ToString("MMMM yyyy");

                int billId = GetNextBillId(con);
                int customerId = GetCustomerId(con, ACCOUNT_NUMBER.Text.Trim());

                string insertBillQuery = @"
                INSERT INTO dbo.BILLING_MANAGEMENT
                (
                    BILL_ID,
                    CUSTOMER_ID,
                    ACCOUNT_NUMBER,
                    BILLING_MONTH,
                    CONSUMPTION,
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
