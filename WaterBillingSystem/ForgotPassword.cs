using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WaterBillingSystem
{
    public partial class ForgotPassword : Form
    {


        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";

        public ForgotPassword()
        {
            InitializeComponent();
            txtNewPassword.Enabled = false;
            txtConfirmPassword.Enabled = false;
            btnChangePassword.Enabled = false;
        }



        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtSecurityCode.Text == "")
            {
                MessageBox.Show("Please enter your username and security code.");
                return;
            }

            if (txtSecurityCode.Text.Length != 4)
            {
                MessageBox.Show("Security code must be 4 digits only.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT COUNT(*) 
            FROM dbo.USER_MANAGEMENT 
            WHERE USERNAME = @Username 
            AND SECURITY_CODE = @SecurityCode";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@SecurityCode", txtSecurityCode.Text.Trim());

                    con.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Security code verified. You may now change your password.");

                        txtNewPassword.Enabled = true;
                        txtConfirmPassword.Enabled = true;
                        btnChangePassword.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or security code.");
                    }
                }
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please enter and confirm your new password.");
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and confirm password do not match.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to change your password?",
                "Confirm Password Change",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                MessageBox.Show("Password change cancelled.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE dbo.USER_MANAGEMENT SET PASSWORD=@Password WHERE USERNAME=@Username";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Password", txtNewPassword.Text);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Password changed successfully.");

                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to cancel password recovery?",
                "Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}

