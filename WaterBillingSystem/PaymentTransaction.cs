using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class PaymentTransaction : Form
    {
        string connectionString = @"Server=HANS\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;";

        public PaymentTransaction()
        {
            InitializeComponent();

            CustomerID.ReadOnly = true;
            AccountNumber.ReadOnly = true;
            BillNumber.ReadOnly = true;
            PaymentNumber.ReadOnly = true;
            TotalAmount.ReadOnly = true;
            ChangeAmount.ReadOnly = true;

            GeneratePaymentNumber();
        }

        public void FillPaymentDetails(string customerID, string accountNumber, string billNumber, string totalAmount)
        {
            CustomerID.Text = customerID;
            AccountNumber.Text = accountNumber;
            BillNumber.Text = billNumber;
            TotalAmount.Text = totalAmount;
            ChangeAmount.Text = "0.00";
        }

        private void GeneratePaymentNumber()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT ISNULL(COUNT(*), 0) + 1 FROM dbo.PAYMENT_MANAGEMENT";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    int nextNumber = Convert.ToInt32(cmd.ExecuteScalar());
                    PaymentNumber.Text = "PAY-" + nextNumber.ToString("D4");
                }
            }
        }

        private void ConfirmPayment_Click(object sender, EventArgs e)
        {
            if (CustomerID.Text == "" ||
                AccountNumber.Text == "" ||
                BillNumber.Text == "" ||
                TotalAmount.Text == "" ||
                AmountPaid.Text == "" ||
                CashierName.Text == "")
            {
                MessageBox.Show("Please complete all payment details.");
                return;
            }

            decimal totalAmount;
            decimal amountPaid;

            if (!decimal.TryParse(TotalAmount.Text, out totalAmount) ||
                !decimal.TryParse(AmountPaid.Text, out amountPaid))
            {
                MessageBox.Show("Invalid amount input.");
                return;
            }

            if (amountPaid < totalAmount)
            {
                MessageBox.Show("Cash amount is not enough.");
                return;
            }

            decimal change = amountPaid - totalAmount;
            ChangeAmount.Text = change.ToString("0.00");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
                    INSERT INTO dbo.PAYMENT_MANAGEMENT
                    (
                        CUSTOMER_ID,
                        ACCOUNT_NUMBER,
                        BILL_NUMBER,
                        PAYMENT_NUMBER,
                        TOTAL_AMOUNT,
                        AMOUNT_PAID,
                        CHANGE_AMOUNT,
                        PAYMENT_STATUS,
                        CASHIER_NAME
                    )
                    VALUES
                    (
                        @CustomerID,
                        @AccountNumber,
                        @BillNumber,
                        @PaymentNumber,
                        @TotalAmount,
                        @AmountPaid,
                        @ChangeAmount,
                        @PaymentStatus,
                        @CashierName
                    )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", CustomerID.Text.Trim());
                    cmd.Parameters.AddWithValue("@AccountNumber", AccountNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@BillNumber", BillNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@PaymentNumber", PaymentNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                    cmd.Parameters.AddWithValue("@AmountPaid", amountPaid);
                    cmd.Parameters.AddWithValue("@ChangeAmount", change);
                    cmd.Parameters.AddWithValue("@PaymentStatus", "PAID");
                    cmd.Parameters.AddWithValue("@CashierName", CashierName.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                string updateBill = @"
                    UPDATE dbo.CASHIER_BILLING_MANAGEMENT
                    SET BILL_STATUS = 'PAID'
                    WHERE BILL_NUMBER = @BillNumber";

                using (SqlCommand cmd = new SqlCommand(updateBill, con))
                {
                    cmd.Parameters.AddWithValue("@BillNumber", BillNumber.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Payment successfully recorded.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CancelPayment_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to cancel the payment transaction?", "Cancel Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void AmountPaid_TextChanged(object sender, EventArgs e)
        {
            decimal totalAmountValue;
            decimal amountPaidValue;

            if (decimal.TryParse(TotalAmount.Text, out totalAmountValue) &&
                decimal.TryParse(AmountPaid.Text, out amountPaidValue))
            {
                decimal change = amountPaidValue - totalAmountValue;
                ChangeAmount.Text = change >= 0 ? change.ToString("0.00") : "0.00";
            }
            else
            {
                ChangeAmount.Text = "0.00";
            }
        }

        private void PaymentTransaction_Load(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
    }
}