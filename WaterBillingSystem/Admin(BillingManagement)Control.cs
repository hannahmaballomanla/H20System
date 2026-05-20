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
    public partial class Admin_BillingManagement_Control : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        private decimal penaltyAmount = 0;

        public Admin_BillingManagement_Control()
        {
            InitializeComponent();

            CUSTOMERS.Dock = DockStyle.Fill;
            CUSTOMERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CUSTOMERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMERS.MultiSelect = false;
            CUSTOMERS.ReadOnly = true;
            CUSTOMERS.CellClick += CUSTOMERS_CellClick;

            LoadBilling();
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadConsumer()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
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
                FROM dbo.BILLING";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
        }

        private void LoadBilling()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        B.BILL_ID,
                        B.CUSTOMER_ID,
                        B.ACCOUNT_NUMBER,
                        C.FIRSTNAME,
                        C.LASTNAME,
                        C.ACCOUNT_STATUS,
                        C.CUSTOMER_TYPE,
                        B.BILLING_MONTH,
                        B.CONSUMPTION,
                        B.RATE_PER_CUBIC_METER,
                        B.TOTAL_AMOUNT,
                        B.PENALTY_AMOUNT,
                        B.DUE_DATE,
                        B.BILL_STATUS,
                        B.DATE_GENERATED
                    FROM dbo.BILLING B
                    INNER JOIN dbo.CUSTOMER_MANAGEMENT C
                    ON B.CUSTOMER_ID = C.CUSTOMER_ID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
        }

        private void CUSTOMERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = CUSTOMERS.Rows[e.RowIndex];

            string billId = row.Cells["BILL_ID"].Value.ToString();
            BILLINGID.Text = $"BI{billId}0000";
            BILLINGMONTH.Text = row.Cells["BILLING_MONTH"].Value.ToString();
            ACCOUNT_STATUS.Text = row.Cells["ACCOUNT_STATUS"].Value.ToString();
            CUSTOMER_TYPE.Text = row.Cells["CUSTOMER_TYPE"].Value.ToString();
            CONSUMPTION.Text = row.Cells["CONSUMPTION"].Value.ToString();

            LoadRatesByCustomerType(CUSTOMER_TYPE.Text);
            ComputeTotalDue();
        }

        private void LoadRatesByCustomerType(string customerType)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            SELECT MINIMUM_PER_CUBIC_METER, PER_ADDITIONAL, PENALTY_AMOUNT
            FROM dbo.MODIFICATIONS
            WHERE CUSTOMER_TYPE = @CustomerType";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerType", customerType.ToUpper());

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            RATE_PER_CUBIC_METER.Text = reader["MINIMUM_PER_CUBIC_METER"].ToString();
                            PER_ADDITIONAL.Text = reader["PER_ADDITIONAL"].ToString();

                            decimal.TryParse(reader["PENALTY_AMOUNT"].ToString(), out penaltyAmount);
                        }
                    }
                }
            }
        }

        private void ComputeTotalDue()
        {
            decimal consumption;
            decimal minimumRate;
            decimal perAdditional;

            decimal.TryParse(CONSUMPTION.Text, out consumption);
            decimal.TryParse(RATE_PER_CUBIC_METER.Text, out minimumRate);
            decimal.TryParse(PER_ADDITIONAL.Text, out perAdditional);

            decimal totalDue;

            if (consumption <= 10)
            {
                totalDue = minimumRate;
            }
            else
            {
                decimal excessConsumption = consumption - 10;
                totalDue = minimumRate + (excessConsumption * perAdditional);
            }

            TOTAL_DUE.Text = totalDue.ToString("0.00");
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BILLINGMONTH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AUTOGENERATEBILLINGID_Click(object sender, EventArgs e)
        {

        }

        private void BILLINGID_TextChanged(object sender, EventArgs e)
        {

        }

        private void ACCOUNT_STATUS_TextChanged(object sender, EventArgs e)
        {

        }

        private void CUSTOMER_TYPE_TextChanged(object sender, EventArgs e)
        {

        }

        private void RATE_PER_CUBIC_METER_TextChanged(object sender, EventArgs e)
        {
            ComputeTotalDue();
        }

        private void PER_ADDITIONAL_TextChanged(object sender, EventArgs e)
        {
            ComputeTotalDue();
        }

        private void CONSUMPTION_TextChanged(object sender, EventArgs e)
        {
            ComputeTotalDue();
        }

        private void TOTAL_DUE_TextChanged(object sender, EventArgs e)
        {

        }

        private void GENERATE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BILLINGID.Text))
            {
                MessageBox.Show("Please select a billing record first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal consumption = Convert.ToDecimal(CONSUMPTION.Text);
            decimal rate = Convert.ToDecimal(RATE_PER_CUBIC_METER.Text);
            decimal additional = Convert.ToDecimal(PER_ADDITIONAL.Text);
            decimal totalDue = Convert.ToDecimal(TOTAL_DUE.Text);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    UPDATE dbo.BILLING
                    SET
                        BILLING_MONTH = @BillingMonth,
                        RATE_PER_CUBIC_METER = @Rate,
                        TOTAL_AMOUNT = @TotalAmount,
                        PENALTY_AMOUNT = @Penalty,
                        BILL_STATUS = @BillStatus,
                        DATE_GENERATED = @DateGenerated
                    WHERE BILL_ID = @BillId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BillingMonth", BILLINGMONTH.Text);
                    cmd.Parameters.AddWithValue("@Rate", rate);
                    cmd.Parameters.AddWithValue("@TotalAmount", totalDue);
                    cmd.Parameters.AddWithValue("@Penalty", penaltyAmount);
                    cmd.Parameters.AddWithValue("@BillStatus", "Generated");
                    cmd.Parameters.AddWithValue("@DateGenerated", DateTime.Now);
                    cmd.Parameters.AddWithValue("@BillId", BILLINGID.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bill generated successfully.", "Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBilling();

        }

        private void SENDTOCASHIER_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BILLINGID.Text))
            {
                MessageBox.Show("Please select a bill first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM dbo.CASHIERBILLING WHERE BILL_ID = @BillId";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@BillId", BILLINGID.Text);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("This bill was already sent to the cashier.", "Already Sent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string query = @"
                INSERT INTO dbo.CASHIERBILLING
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
                SELECT
                    BILL_ID,
                    CUSTOMER_ID,
                    ACCOUNT_NUMBER,
                    BILLING_MONTH,
                    CONSUMPTION,
                    RATE_PER_CUBIC_METER,
                    TOTAL_AMOUNT,
                    PENALTY_AMOUNT,
                    DUE_DATE,
                    'Pending Payment',
                    DATE_GENERATED
                FROM dbo.BILLING
                WHERE BILL_ID = @BillId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BillId", BILLINGID.Text);
                    cmd.ExecuteNonQuery();
                }

                string updateStatus = "UPDATE dbo.BILLING SET BILL_STATUS = 'Sent to Cashier' WHERE BILL_ID = @BillId";

                using (SqlCommand cmd = new SqlCommand(updateStatus, con))
                {
                    cmd.Parameters.AddWithValue("@BillId", BILLINGID.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bill sent to cashier successfully.", "Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBilling();
        }

        private void CANCEL_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BILLINGID.Text))
            {
                MessageBox.Show("Please select a bill first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "UPDATE dbo.BILLING SET BILL_STATUS = 'Cancelled' WHERE BILL_ID = @BillId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BillId", BILLINGID.Text);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bill cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBilling();

        }
    }
}   