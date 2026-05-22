using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Admin_Payment_Management_Control : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";

        public Admin_Payment_Management_Control()
        {
            InitializeComponent();

            CUSTOMERS.Dock = DockStyle.Fill;
            CUSTOMERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CUSTOMERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMERS.MultiSelect = false;
            CUSTOMERS.ReadOnly = true;
            CUSTOMERS.CellClick += CUSTOMERS_CellClick;

            LoadPayment();
        }

        private void LoadPayment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT
                    CB.BILL_NUMBER,
                    CB.CUSTOMER_ID,
                    CB.ACCOUNT_NUMBER,
                    CONCAT(C.FIRSTNAME, ' ', C.LASTNAME) AS CUSTOMER_NAME,
                    C.CUSTOMER_TYPE,
                    C.PREVIOUS_READING,
                    C.CURRENT_READING,
                    CB.BILLING_MONTH,
                    CB.CONSUMPTION,
                    CB.RATE_PER_CUBIC_METER,
                    M.PER_ADDITIONAL,
                    CB.TOTAL_AMOUNT,
                    CB.PENALTY_AMOUNT,
                    (CB.TOTAL_AMOUNT + CB.PENALTY_AMOUNT) AS TOTAL_DUE,
                    CB.DUE_DATE,
                    CB.BILL_STATUS,
                    CB.DATE_GENERATED
                    FROM dbo.CASHIER_BILLING_MANAGEMENT CB
                    INNER JOIN dbo.CUSTOMER_MANAGEMENT C
                        ON CB.ACCOUNT_NUMBER = C.ACCOUNT_NUMBER
                    INNER JOIN dbo.MODIFICATIONS M
                        ON UPPER(C.CUSTOMER_TYPE) = UPPER(M.CUSTOMER_TYPE)";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
        }

        private void CUSTOMERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = CUSTOMERS.Rows[e.RowIndex];

            BILL_NUMBER.Text = row.Cells["BILL_NUMBER"].Value.ToString();
            ACCOUNT_NUMBER.Text = row.Cells["ACCOUNT_NUMBER"].Value.ToString();
            ACCOUNT_NAME.Text = row.Cells["CUSTOMER_NAME"].Value.ToString();
            CUSTOMER_TYPE.Text = row.Cells["CUSTOMER_TYPE"].Value.ToString();

            LAST_READING.Text = row.Cells["PREVIOUS_READING"].Value.ToString();
            CURRENT_READING.Text = row.Cells["CURRENT_READING"].Value.ToString();

            CONSUMPTION.Text = row.Cells["CONSUMPTION"].Value.ToString();
            RATEPERMINIMUM.Text = row.Cells["RATE_PER_CUBIC_METER"].Value.ToString();
            RATEPERADDITIONAL.Text = row.Cells["PER_ADDITIONAL"].Value.ToString();
            AMOUNTDUE.Text = row.Cells["TOTAL_AMOUNT"].Value.ToString();
            PENALTYAMOUNT.Text = row.Cells["PENALTY_AMOUNT"].Value.ToString();
            TOTAL.Text = row.Cells["TOTAL_DUE"].Value.ToString();
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CURRENT_READING_Click(object sender, EventArgs e)
        {

        }

        private void ACCOUNT_NUMBER_Click(object sender, EventArgs e)
        {

        }

        private void CUSTOMER_TYPE_Click(object sender, EventArgs e)
        {

        }

        private void PAYAMENT_NUMBER_Click(object sender, EventArgs e)
        {

        }

        private void ACCOUNT_NAME_Click(object sender, EventArgs e)
        {

        }

        private void BILL_NUMBER_Click(object sender, EventArgs e)
        {

        }

        private void LAST_READING_Click(object sender, EventArgs e)
        {

        }

        private void PENALTY_AMOUNT_Click(object sender, EventArgs e)
        {

        }

        private void CONSUMPTION_Click(object sender, EventArgs e)
        {

        }

        private void RATE_Click(object sender, EventArgs e)
        {

        }

        private void PER_ADDITIONAL_Click(object sender, EventArgs e)
        {

        }

        private void AMOUNT_DUE_Click(object sender, EventArgs e)
        {

        }

        private void TOTAL_Click(object sender, EventArgs e)
        {

        }

        private void CONSUMPTION_TextChanged(object sender, EventArgs e)
        {

        }

        private void RATEPERMINIMUM_TextChanged(object sender, EventArgs e)
        {

        }

        private void RATEPERADDITIONAL_TextChanged(object sender, EventArgs e)
        {

        }

        private void AMOUNTDUE_TextChanged(object sender, EventArgs e)
        {

        }

        private void PENALTYAMOUNT_TextChanged(object sender, EventArgs e)
        {

        }

        private void TOTAL_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
