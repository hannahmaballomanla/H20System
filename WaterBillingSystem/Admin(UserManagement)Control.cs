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
    public partial class Admin_UserManagement_Control : UserControl
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_UserManagement_Control()
        {
            InitializeComponent();
            USERS.CellClick += USERS_CellClick;
            USERS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            USERS.MultiSelect = true;
            USERS.Dock = DockStyle.Fill;
            USERS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadUser();
        }

        private void USERS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadUser()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    USER_ID,
                    FIRSTNAME,
                    LASTNAME,
                    PHONENUMBER,
                    EMAILADDRESS,
                    ROLE,
                    SECURITY_CODE,
                    USERNAME,
                    PASSWORD
                FROM dbo.USER_MANAGEMENT";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                USERS.DataSource = dt;
            }
        }

        private void FIRSTNAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void LASTNAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void PHONENUMBER_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void USERS_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void EDITSAVE_Click(object sender, EventArgs e)
        {
            if (USER_ID.Text.Trim() == "0")
            {
                MessageBox.Show("Default admin account cannot be edited.", "Edit Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(USER_ID.Text))
            {
                MessageBox.Show("Please select a user account to edit.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = GetSelectedRole();

            if (!IsValidLetter(FIRSTNAME.Text) ||
                !IsValidLetter(LASTNAME.Text) ||
                !IsValidPhoneNumber(PHONENUMBER.Text) ||
                !IsValidEmail(EMAILADDRESS.Text) ||
                string.IsNullOrWhiteSpace(USERNAME.Text) ||
                string.IsNullOrWhiteSpace(PASSWORD.Text) ||
                string.IsNullOrWhiteSpace(role) ||
                !IsValidSecurityCode(SECURITY_CODE.Text))
            {
                MessageBox.Show("User update error: Invalid input.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            UPDATE dbo.USER_MANAGEMENT
            SET
                FIRSTNAME = @Firstname,
                LASTNAME = @Lastname,
                PHONENUMBER = @PhoneNumber,
                EMAILADDRESS = @EmailAddress,
                ROLE = @Role,
                SECURITY_CODE = @SecurityCode,
                USERNAME = @Username,
                PASSWORD = @Password
            WHERE USER_ID = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Firstname", FIRSTNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lastname", LASTNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", PHONENUMBER.Text.Trim());
                    cmd.Parameters.AddWithValue("@EmailAddress", EMAILADDRESS.Text.Trim());
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@SecurityCode", SECURITY_CODE.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", USERNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", PASSWORD.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserId", USER_ID.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User account updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUser();
            ClearFields();
        }

        private void DELETE_Click(object sender, EventArgs e)
        {
            if (USERS.SelectedRows.Count == 0 && string.IsNullOrWhiteSpace(USER_ID.Text))
            {
                MessageBox.Show("Please select one or more user accounts to delete.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected user account(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                int deletedCount = 0;

                if (USERS.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in USERS.SelectedRows)
                    {
                        string userId = row.Cells["USER_ID"].Value.ToString();

                        if (userId == "0")
                        {
                            MessageBox.Show("Default admin cannot be deleted.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        deletedCount += DeleteUserById(con, userId);
                    }
                }
                else
                {
                    if (USER_ID.Text.Trim() == "0")
                    {
                        MessageBox.Show("Default admin cannot be deleted.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    deletedCount += DeleteUserById(con, USER_ID.Text.Trim());
                }

                MessageBox.Show(deletedCount + " user account(s) deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadUser();
            ClearFields();
        }

        private int DeleteUserById(SqlConnection con, string userId)
        {
            string query = "DELETE FROM dbo.USER_MANAGEMENT WHERE USER_ID = @UserId";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                return cmd.ExecuteNonQuery();
            }
        }

        private int GetNextUserId()
        {
            int nextId;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT ISNULL(MAX(USER_ID), 0) + 1 FROM dbo.USER_MANAGEMENT";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    nextId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return nextId;
        }

        private string GetSelectedRole()
        {
            if (radioButton1.Checked)
                return "Admin";

            if (radioButton2.Checked)
                return "Cashier";

            if (radioButton3.Checked)
                return "Billing Staff";

            return "";
        }

        private bool IsValidLetter(string words)
        {
            if (string.IsNullOrWhiteSpace(words))
                return false;

            foreach (char c in words.Trim())
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }

            return true;
        }

        private bool IsValidPhoneNumber(string number)
        {
            number = number.Trim();

            if (number.Length != 11 || !number.StartsWith("09"))
                return false;

            foreach (char c in number)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private bool IsValidSecurityCode(string code)
        {
            code = code.Trim();

            if (code.Length != 4)
                return false;

            foreach (char c in code)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            email = email.Trim();

            return email.Contains("@") && email.Contains(".");
        }
        private void ADD_Click(object sender, EventArgs e)
        {
            string role = GetSelectedRole();

            if (!IsValidLetter(FIRSTNAME.Text) ||
                !IsValidLetter(LASTNAME.Text) ||
                !IsValidPhoneNumber(PHONENUMBER.Text) ||
                !IsValidEmail(EMAILADDRESS.Text) ||
                string.IsNullOrWhiteSpace(USERNAME.Text) ||
                string.IsNullOrWhiteSpace(PASSWORD.Text) ||
                string.IsNullOrWhiteSpace(role) ||
                !IsValidSecurityCode(SECURITY_CODE.Text))
            {
                MessageBox.Show("User creation error: Invalid input.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (UserAlreadyExists(
                FIRSTNAME.Text,
                LASTNAME.Text,
                PHONENUMBER.Text,
                EMAILADDRESS.Text,
                USERNAME.Text))
            {
                MessageBox.Show(
                    "This user already exists or the username is already taken.",
                    "Duplicate User",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int userId = GetNextUserId();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            INSERT INTO dbo.USER_MANAGEMENT
            (
                USER_ID,
                FIRSTNAME,
                LASTNAME,
                PHONENUMBER,
                EMAILADDRESS,
                ROLE,
                SECURITY_CODE,
                USERNAME,
                PASSWORD
            )
            VALUES
            (
                @UserId,
                @Firstname,
                @Lastname,
                @PhoneNumber,
                @EmailAddress,
                @Role,
                @SecurityCode,
                @Username,
                @Password
            )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Firstname", FIRSTNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@Lastname", LASTNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", PHONENUMBER.Text.Trim());
                    cmd.Parameters.AddWithValue("@EmailAddress", EMAILADDRESS.Text.Trim());
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@SecurityCode", SECURITY_CODE.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", USERNAME.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", PASSWORD.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("User account added successfully!", "Account Created!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUser();
            ClearFields();
        }

        private void ClearFields()
        {
            USER_ID.Clear();
            FIRSTNAME.Clear();
            LASTNAME.Clear();
            PHONENUMBER.Clear();
            EMAILADDRESS.Clear();
            USERNAME.Clear();
            PASSWORD.Clear();
            SECURITY_CODE.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void USERS_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = USERS.Rows[e.RowIndex];

                USER_ID.Text = row.Cells["USER_ID"].Value.ToString();
                FIRSTNAME.Text = row.Cells["FIRSTNAME"].Value.ToString();
                LASTNAME.Text = row.Cells["LASTNAME"].Value.ToString();
                PHONENUMBER.Text = row.Cells["PHONENUMBER"].Value.ToString();
                EMAILADDRESS.Text = row.Cells["EMAILADDRESS"].Value.ToString();
                SECURITY_CODE.Text = row.Cells["SECURITY_CODE"].Value.ToString();
                USERNAME.Text = row.Cells["USERNAME"].Value.ToString();
                PASSWORD.Text = row.Cells["PASSWORD"].Value.ToString();

                string role = row.Cells["ROLE"].Value.ToString();

                radioButton1.Checked = role == "Admin";
                radioButton2.Checked = role == "Cashier";
                radioButton3.Checked = role == "Billing Staff";
            }
        }

        private void SEARCHBAR_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SEARCHBAR.Text))
            {
                LoadUser();
            }
            else
            {
                SearchUser();
            }
        }

        private void SearchUser()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT 
                USER_ID,
                FIRSTNAME,
                LASTNAME,
                PHONENUMBER,
                EMAILADDRESS,
                ROLE,
                SECURITY_CODE,
                USERNAME,
                PASSWORD
            FROM dbo.USER_MANAGEMENT
            WHERE FIRSTNAME LIKE @Search
            OR LASTNAME LIKE @Search
            OR PHONENUMBER LIKE @Search
            OR EMAILADDRESS LIKE @Search
            OR ROLE LIKE @Search
            OR USERNAME LIKE @Search";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + SEARCHBAR.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    USERS.DataSource = dt;
                }
            }
        }

        private bool UserAlreadyExists(string firstname, string lastname, string phoneNumber, string email, string username)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            SELECT COUNT(*)
            FROM dbo.USER_MANAGEMENT
            WHERE UPPER(USERNAME) = UPPER(@Username)
            OR (
                UPPER(FIRSTNAME) = UPPER(@Firstname)
                AND UPPER(LASTNAME) = UPPER(@Lastname)
                AND PHONENUMBER = @PhoneNumber
                AND UPPER(EMAILADDRESS) = UPPER(@EmailAddress)
            )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Firstname", firstname.Trim());
                    cmd.Parameters.AddWithValue("@Lastname", lastname.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber.Trim());
                    cmd.Parameters.AddWithValue("@EmailAddress", email.Trim());
                    cmd.Parameters.AddWithValue("@Username", username.Trim());

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void SECURITY_CODE_TextChanged(object sender, EventArgs e)
        {
            // 4 digits rani
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void PASSWORD_TextChanged(object sender, EventArgs e)
        {

        }

        private void USERNAME_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void EMAILADDRESS_TextChanged(object sender, EventArgs e)
        {

        }

        private void USER_ID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
