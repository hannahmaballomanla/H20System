using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Admin_Payment_Management_Control : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";
        private bool isLoading = false;

        public Admin_Payment_Management_Control()
        {
            InitializeComponent();

            CUSTOMERS.Dock = DockStyle.Fill;
            CUSTOMERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CUSTOMERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMERS.MultiSelect = false;
            CUSTOMERS.ReadOnly = true;
            CUSTOMERS.SelectionChanged += CUSTOMERS_SelectionChanged;

            LoadPayment();
        }

        private void LoadPayment()
        {
            try
            {
                isLoading = true;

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
                            (ISNULL(CB.TOTAL_AMOUNT, 0) + ISNULL(CB.PENALTY_AMOUNT, 0)) AS TOTAL_DUE,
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
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payment records:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;
            }
        }

        private void CUSTOMERS_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading)
                return;

            if (CUSTOMERS.CurrentRow == null)
                return;

            FillFieldsFromRow(CUSTOMERS.CurrentRow);
        }

        private void FillFieldsFromRow(DataGridViewRow row)
        {
            BILL_NUMBER.Text = GetCellValue(row, "BILL_NUMBER");
            ACCOUNT_NUMBER.Text = GetCellValue(row, "ACCOUNT_NUMBER");
            ACCOUNT_NAME.Text = GetCellValue(row, "CUSTOMER_NAME");
            CUSTOMER_TYPE.Text = GetCellValue(row, "CUSTOMER_TYPE");

            LAST_READING.Text = FormatDecimal(GetCellValue(row, "PREVIOUS_READING"));
            CURRENT_READING.Text = FormatDecimal(GetCellValue(row, "CURRENT_READING"));

            CONSUMPTION.Text = FormatDecimal(GetCellValue(row, "CONSUMPTION"));
            RATEPERMINIMUM.Text = FormatDecimal(GetCellValue(row, "RATE_PER_CUBIC_METER"));
            RATEPERADDITIONAL.Text = FormatDecimal(GetCellValue(row, "PER_ADDITIONAL"));
            AMOUNTDUE.Text = FormatDecimal(GetCellValue(row, "TOTAL_AMOUNT"));
            PENALTYAMOUNT.Text = FormatDecimal(GetCellValue(row, "PENALTY_AMOUNT"));
            TOTAL.Text = FormatDecimal(GetCellValue(row, "TOTAL_DUE"));
        }

        private string GetCellValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null || row.Cells[columnName].Value == DBNull.Value)
            {
                return "";
            }

            return row.Cells[columnName].Value.ToString();
        }

        private string FormatDecimal(string value)
        {
            decimal amount;

            if (decimal.TryParse(value, out amount))
            {
                return amount.ToString("0.00");
            }

            return value;
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void CURRENT_READING_Click(object sender, EventArgs e) { }
        private void ACCOUNT_NUMBER_Click(object sender, EventArgs e) { }
        private void CUSTOMER_TYPE_Click(object sender, EventArgs e) { }
        private void PAYAMENT_NUMBER_Click(object sender, EventArgs e) { }
        private void ACCOUNT_NAME_Click(object sender, EventArgs e) { }
        private void BILL_NUMBER_Click(object sender, EventArgs e) { }
        private void LAST_READING_Click(object sender, EventArgs e) { }
        private void PENALTY_AMOUNT_Click(object sender, EventArgs e) { }
        private void CONSUMPTION_Click(object sender, EventArgs e) { }
        private void RATE_Click(object sender, EventArgs e) { }
        private void PER_ADDITIONAL_Click(object sender, EventArgs e) { }
        private void AMOUNT_DUE_Click(object sender, EventArgs e) { }
        private void TOTAL_Click(object sender, EventArgs e) { }
        private void CONSUMPTION_TextChanged(object sender, EventArgs e) { }
        private void RATEPERMINIMUM_TextChanged(object sender, EventArgs e) { }
        private void RATEPERADDITIONAL_TextChanged(object sender, EventArgs e) { }
        private void AMOUNTDUE_TextChanged(object sender, EventArgs e) { }
        private void PENALTYAMOUNT_TextChanged(object sender, EventArgs e) { }
        private void TOTAL_TextChanged(object sender, EventArgs e) { }

        private void PAY_Click(object sender, EventArgs e)
        {
            if (CUSTOMERS.CurrentRow == null)
            {
                MessageBox.Show("Please select a bill first.", "No Bill Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = CUSTOMERS.CurrentRow;

            PaymentTransaction paymentForm = new PaymentTransaction();

            paymentForm.FillPaymentDetails(
                row.Cells["CUSTOMER_ID"].Value.ToString(),
                row.Cells["ACCOUNT_NUMBER"].Value.ToString(),
                row.Cells["BILL_NUMBER"].Value.ToString(),
                row.Cells["TOTAL_DUE"].Value.ToString()
            );

            if (paymentForm.ShowDialog() == DialogResult.OK)
            {
                LoadPayment();
            }
        }
    }
}