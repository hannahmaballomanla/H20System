using System;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace WaterBillingSystem
{
    public partial class SignUpScreen : Form
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";

        public SignUpScreen()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        private void SignUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (FirstName.Text == "" || LastName.Text == "" ||
                    PhoneNumber.Text == "" || EmailAddress.Text == "" ||
                    Username.Text == "" || Password.Text == "" ||
                    SecurityCode.Text == "")
                {
                    MessageBox.Show("Please complete all required fields.");
                    return;
                }

                if (SecurityCode.Text.Length != 4)
                {
                    MessageBox.Show("Security code must be exactly 4 characters.");
                    return;
                }

                string userRole = "";

                if (Admin.Checked)
                    userRole = "Admin";
                else if (CashierStaff.Checked)
                    userRole = "Cashier Staff";
                else if (BillingStaff.Checked)
                    userRole = "Billing Staff";
                else
                {
                    MessageBox.Show("Please select a role.");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM USER_ACCOUNTS WHERE USERNAME=@USERNAME";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@USERNAME", Username.Text);

                    int existingUser = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (existingUser > 0)
                    {
                        MessageBox.Show("Username already exists.");
                        return;
                    }

                    string insertQuery = @"INSERT INTO USER_ACCOUNTS
            (FIRST_NAME, LAST_NAME, PHONE_NUMBER, EMAIL_ADDRESS, USER_ROLE, USERNAME, PASSWORD, SECURITY_CODE, ACCOUNT_STATUS)
            VALUES
            (@FIRST_NAME, @LAST_NAME, @PHONE_NUMBER, @EMAIL_ADDRESS, @USER_ROLE, @USERNAME, @PASSWORD, @SECURITY_CODE, @ACCOUNT_STATUS)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@FIRST_NAME", FirstName.Text);
                    cmd.Parameters.AddWithValue("@LAST_NAME", LastName.Text);
                    cmd.Parameters.AddWithValue("@PHONE_NUMBER", PhoneNumber.Text);
                    cmd.Parameters.AddWithValue("@EMAIL_ADDRESS", EmailAddress.Text);
                    cmd.Parameters.AddWithValue("@USER_ROLE", userRole);
                    cmd.Parameters.AddWithValue("@USERNAME", Username.Text);
                    cmd.Parameters.AddWithValue("@PASSWORD", Password.Text);
                    cmd.Parameters.AddWithValue("@SECURITY_CODE", SecurityCode.Text);
                    cmd.Parameters.AddWithValue("@ACCOUNT_STATUS", "Pending");

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Account created successfully. Please wait for admin approval.");

                RoleSelectionScreen login = new RoleSelectionScreen();
                login.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void ContinueAsGuest_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Continuing as guest.");

            // Put your guest dashboard form here later
            // GuestDashboard guest = new GuestDashboard();
            // guest.Show();

            this.Close();
        }

        private void SignUpScreen_Load(object sender, EventArgs e)
        {

        }

        private void ContinueAsGuest_Click_1(object sender, EventArgs e)
        {

        }

        private void ClearFields()
        {
            FirstName.Clear();
            LastName.Clear();
            PhoneNumber.Clear();
            EmailAddress.Clear();
            Username.Clear();
            Password.Clear();
            SecurityCode.Clear();

            Admin.Checked = false;
            CashierStaff.Checked = false;
            BillingStaff.Checked = false;
        }

        private void SignUp_Click1(object sender, EventArgs e)
        {
            MessageBox.Show("Sign Up button clicked");
        }
    }
}