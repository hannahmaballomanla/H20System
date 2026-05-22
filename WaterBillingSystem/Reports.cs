using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class Reports : UserControl
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";

        public Reports()
        {
            InitializeComponent();
            LoadPaidPayments();
        }

        public void LoadPaidPayments()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    SELECT
                        CUSTOMER_ID,
                        ACCOUNT_NUMBER,
                        BILL_NUMBER,
                        PAYMENT_NUMBER,
                        TOTAL_AMOUNT,
                        AMOUNT_PAID,
                        CHANGE_AMOUNT,
                        PAYMENT_STATUS,
                        CASHIER_NAME
                    FROM dbo.PAYMENT_MANAGEMENT
                    WHERE PAYMENT_STATUS = 'PAID'
                    ORDER BY PAYMENT_NUMBER DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    CUSTOMERS.DataSource = table;
                }
            }
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}