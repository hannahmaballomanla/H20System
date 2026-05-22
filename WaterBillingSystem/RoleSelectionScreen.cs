using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class RoleSelectionScreen : Form
    {
        public RoleSelectionScreen()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        private void RoleSelectionScreen_Load(object sender, EventArgs e)
        {

        }

        private void SIGNUP_LL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUpScreen newForm = new SignUpScreen();
            newForm.Show();
            this.Hide();
        }

        private void LOGIN_BUTTON_Click(object sender, EventArgs e)
        {
            string username = USERNAME_TB.Text.Trim();
            string password = PASSWORD_TB.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                    SELECT USER_ROLE, ACCOUNT_STATUS
                    FROM dbo.USER_ACCOUNTS
                    WHERE USERNAME COLLATE Latin1_General_CS_AS = @Username
                    AND PASSWORD COLLATE Latin1_General_CS_AS = @Password";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string role = reader["USER_ROLE"].ToString();
                            string status = reader["ACCOUNT_STATUS"].ToString();

                            if (status != "Approved")
                            {
                                MessageBox.Show("Your account is still pending admin approval.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            if (role == "Admin")
                            {
                                MessageBox.Show("Welcome to H2O Billing System!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                AdminDashboard adminDashboard = new AdminDashboard();
                                adminDashboard.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show(role + " dashboard is not created yet.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void USERNAME_TB_TextChanged(object sender, EventArgs e)
        {

        }

        private void PASSWORD_TB_TextChanged(object sender, EventArgs e)
        {

        }

        private void ForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ForgotPassword newform = new ForgotPassword();
            newform.Show();
        }
    }
}
