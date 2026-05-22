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
    public partial class Admin_Payment_Management_Control : UserControl
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_Payment_Management_Control()
        {
            InitializeComponent();

            CUSTOMERS.Dock = DockStyle.Fill;
            CUSTOMERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CUSTOMERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMERS.MultiSelect = false;
            CUSTOMERS.ReadOnly = true;
            //CUSTOMERS.CellClick += CUSTOMERS_CellClick;

            LoadPayment();
        }

        private void CUSTOMERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadPayment()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM dbo.CASHIER_BILLING_MANAGEMENT";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMERS.DataSource = dt;
            }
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
    }
}
