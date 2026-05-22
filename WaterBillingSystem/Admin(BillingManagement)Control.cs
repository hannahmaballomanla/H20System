using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Admin_BillingManagement_Control : UserControl
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        private decimal penaltyAmount = 0;
        private int selectedBillId = 0;

        public Admin_BillingManagement_Control()
        {
            InitializeComponent();

            CUSTOMERS.Dock = DockStyle.Fill;
            CUSTOMERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CUSTOMERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMERS.MultiSelect = true;
            CUSTOMERS.ReadOnly = true;
            CUSTOMERS.SelectionChanged += CUSTOMERS_SelectionChanged;

            LoadBilling();
        }

        private void LoadBilling()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        B.BILL_ID,
                        'BI' + RIGHT('00000' + CAST(B.BILL_ID AS VARCHAR(10)), 5) AS BILL_NUMBER,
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
                    FROM dbo.BILLING_MANAGEMENT B
                    INNER JOIN dbo.CUSTOMER_MANAGEMENT C
                    ON B.CUSTOMER_ID = C.CUSTOMER_ID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
        }

        private void CUSTOMERS_SelectionChanged(object sender, EventArgs e)
        {
            if (CUSTOMERS.CurrentRow == null)
                return;

            DataGridViewRow row = CUSTOMERS.CurrentRow;

            if (row.Cells["BILL_ID"].Value == null)
                return;

            selectedBillId = Convert.ToInt32(row.Cells["BILL_ID"].Value);

            BILLINGID.Text = row.Cells["BILL_NUMBER"].Value.ToString();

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

        private void GENERATE_Click(object sender, EventArgs e)
        {
            if (selectedBillId == 0)
            {
                MessageBox.Show("Please select a billing record first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal rate;
            decimal totalDue;

            if (!decimal.TryParse(RATE_PER_CUBIC_METER.Text, out rate) ||
                !decimal.TryParse(TOTAL_DUE.Text, out totalDue))
            {
                MessageBox.Show("Invalid billing amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    UPDATE dbo.BILLING_MANAGEMENT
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
                    cmd.Parameters.AddWithValue("@BillId", selectedBillId);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bill generated successfully.", "Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBilling();
        }

        private void SENDTOCASHIER_Click(object sender, EventArgs e)
        {
            if (CUSTOMERS.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more bills first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sentCount = 0;
            int skippedCount = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in CUSTOMERS.SelectedRows)
                {
                    if (row.Cells["BILL_ID"].Value == null)
                        continue;

                    int billId = Convert.ToInt32(row.Cells["BILL_ID"].Value);
                    string billNumber = "BI" + billId.ToString("D5");

                    string billStatus = row.Cells["BILL_STATUS"].Value.ToString();

                    if (billStatus != "Generated")
                    {
                        skippedCount++;
                        continue;
                    }

                    string checkQuery = "SELECT COUNT(*) FROM dbo.CASHIER_BILLING_MANAGEMENT WHERE BILL_ID = @BillId";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@BillId", billId);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            skippedCount++;
                            continue;
                        }
                    }

                    string insertQuery = @"
                INSERT INTO dbo.CASHIER_BILLING_MANAGEMENT
                (
                    BILL_ID,
                    BILL_NUMBER,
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
                    @BillNumber,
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
                FROM dbo.BILLING_MANAGEMENT
                WHERE BILL_ID = @BillId";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BillNumber", billNumber);
                        cmd.Parameters.AddWithValue("@BillId", billId);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteBilling = @"
                    DELETE FROM dbo.BILLING_MANAGEMENT
                    WHERE BILL_ID = @BillId";

                    using (SqlCommand cmd = new SqlCommand(deleteBilling, con))
                    {
                        cmd.Parameters.AddWithValue("@BillId", billId);
                        cmd.ExecuteNonQuery();
                    }

                    sentCount++;
                }
            }

            MessageBox.Show(
                sentCount + " bill(s) sent to cashier successfully.\n" +
                skippedCount + " bill(s) were skipped because they were not generated yet or were already sent.",
                "Send Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            LoadBilling();
        }

        private void CANCEL_Click(object sender, EventArgs e)
        {
            if (CUSTOMERS.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more bills first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to cancel and delete the selected bill(s)?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.No)
            {
                return;
            }

            int deletedCount = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in CUSTOMERS.SelectedRows)
                {
                    if (row.Cells["BILL_ID"].Value == null)
                        continue;

                    int billId = Convert.ToInt32(row.Cells["BILL_ID"].Value);

                    string deleteCashierQuery = "DELETE FROM dbo.CASHIER_BILLING_MANAGEMENT WHERE BILL_ID = @BillId";

                    using (SqlCommand cmd = new SqlCommand(deleteCashierQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BillId", billId);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteBillingQuery = "DELETE FROM dbo.BILLING_MANAGEMENT WHERE BILL_ID = @BillId";

                    using (SqlCommand cmd = new SqlCommand(deleteBillingQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@BillId", billId);
                        deletedCount += cmd.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show(deletedCount + " bill(s) cancelled and deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadBilling();
        }

        private void ClearFields()
        {
            selectedBillId = 0;

            BILLINGID.Clear();
            BILLINGMONTH.SelectedIndex = -1;
            ACCOUNT_STATUS.Clear();
            CUSTOMER_TYPE.Clear();
            RATE_PER_CUBIC_METER.Clear();
            PER_ADDITIONAL.Clear();
            CONSUMPTION.Clear();
            TOTAL_DUE.Clear();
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

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void TOTAL_DUE_TextChanged(object sender, EventArgs e)
        {

        }
    }
}