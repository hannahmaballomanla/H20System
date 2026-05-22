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
    public partial class Admin_CustomerManagement_Control : UserControl
    {
        string connectionString = @"Server=DHANYELZACERASP\SQLEXPRESS;Database=H2O_BILLING_SYSTEM;Trusted_Connection=True;TrustServerCertificate=True;";
        public Admin_CustomerManagement_Control()
        {
            InitializeComponent();

            CUSTOMER.CellClick += CUSTOMER_CellClick;
            CUSTOMER.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CUSTOMER.MultiSelect = true;
            CUSTOMER.Dock = DockStyle.Fill;
            CUSTOMER.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadConsumer();
        }

        private void CUSTOMER_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadConsumer()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    ACCOUNT_NUMBER,
                    FIRSTNAME,
                    LASTNAME,
                    PHONENUMBER,
                    ADDRESS,
                    METER_NUMBER,
                    CUSTOMER_TYPE,
                    ACCOUNT_STATUS,
                    DATE_REGISTERED
                FROM dbo.CUSTOMER_MANAGEMENT";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                CUSTOMER.DataSource = dt;
            }
        }

        private int GetNextCustomerId()
        {
            int nextId;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT ISNULL(MAX(CUSTOMER_ID), 0) + 1 FROM dbo.CUSTOMER_MANAGEMENT";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    nextId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return nextId;
        }

        private string GenerateAccountNumber(int customerId)
        {
            return "ACC-" + customerId.ToString("D4");
        }

        private string GenerateMeterNumber(int customerId)
        {
            return "MTR-" + customerId.ToString("D4");
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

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

        private void ADDRESS_TextChanged(object sender, EventArgs e)
        {

        }

        private void CUSTOMERTYPE_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ACCOUNTSTATUS_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ACCOUNTNUMBER_TextChanged(object sender, EventArgs e)
        {

        }

        private bool IsValidLetter(string words)
        {
            if (string.IsNullOrWhiteSpace(words))
                return false;

            foreach (char c in words.Trim())
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsVaidAddress(string words)
        {
            if (string.IsNullOrWhiteSpace(words))
                return false;

            foreach (char c in words.Trim())
            {
                if (!char.IsLetterOrDigit(c) && c != ' ' && c != ',' && c != '.' && c != '-' && c != '#')
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsValisNumber(string words)
        {
            words = words.Trim();

            if (words.Length != 11 || !words.StartsWith("09"))
                return false;

            foreach (char c in words)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }


        private void ADD_Click(object sender, EventArgs e)
        {
            if (IsValidLetter(FIRSTNAME.Text) == true 
                && IsValidLetter(LASTNAME.Text) == true 
                && IsVaidAddress(ADDRESS.Text) == true
                && IsValisNumber(PHONENUMBER.Text) == true
                && CUSTOMERTYPE.SelectedIndex != -1
                && ACCOUNTSTATUS.SelectedIndex != -1
                && !string.IsNullOrEmpty(FIRSTNAME.Text)
                && !string.IsNullOrEmpty(LASTNAME.Text)
                && !string.IsNullOrEmpty(ADDRESS.Text)
                && !string.IsNullOrEmpty(PHONENUMBER.Text))
            {
                int customerId = GetNextCustomerId();
                string accountNumber = GenerateAccountNumber(customerId);
                string meterNumber = GenerateMeterNumber(customerId);

                if (CustomerAlreadyExists(
                    FIRSTNAME.Text,
                    LASTNAME.Text,
                    PHONENUMBER.Text,
                    ADDRESS.Text,
                    CUSTOMERTYPE.Text))
                {
                    MessageBox.Show(
                        "This customer already exists with the exact same information.",
                        "Duplicate Customer",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                    INSERT INTO dbo.CUSTOMER_MANAGEMENT
                    (
                        CUSTOMER_ID,
                        ACCOUNT_NUMBER,
                        FIRSTNAME,
                        LASTNAME,
                        PHONENUMBER,
                        ADDRESS,
                        METER_NUMBER,
                        CUSTOMER_TYPE,
                        ACCOUNT_STATUS,
                        DATE_REGISTERED,
                        PREVIOUS_READING,
                        CURRENT_READING,
                        CONSUMPTION,
                        READING_DATE
                    )
                    VALUES
                    (
                        @CustomerID,
                        @AccountNumber,
                        @Firstname,
                        @Lastname,
                        @PhoneNumber,
                        @Address,
                        @MeterNumber,
                        @CustomerType,
                        @AccountStatus,
                        @DateRegistered
                        , 0, 0, 0, NULL
                    )";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerId);
                        cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);
                        cmd.Parameters.AddWithValue("@Firstname", FIRSTNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@Lastname", LASTNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", PHONENUMBER.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", ADDRESS.Text.Trim());
                        cmd.Parameters.AddWithValue("@MeterNumber", meterNumber);
                        cmd.Parameters.AddWithValue("@CustomerType", CUSTOMERTYPE.Text);
                        cmd.Parameters.AddWithValue("@AccountStatus", ACCOUNTSTATUS.Text);
                        cmd.Parameters.AddWithValue("@DateRegistered", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Customer account added successfully!", "Account Created!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadConsumer();
                    ClearFields();
                }

            }
            else
            {
                MessageBox.Show("Acount creation error: Invalid input.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EDITSAVE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ACCOUNTNUMBER.Text))
            {
                MessageBox.Show("Please select a customer account to edit.", "No Account Selected!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string setClause = "";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;

                    if (!string.IsNullOrWhiteSpace(FIRSTNAME.Text))
                    {
                        if (!IsValidLetter(FIRSTNAME.Text.Trim()))
                        {
                            MessageBox.Show("Invalid first name.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        setClause += "FIRSTNAME = @Firstname, ";
                        cmd.Parameters.AddWithValue("@Firstname", FIRSTNAME.Text.Trim());
                    }

                    if (!string.IsNullOrWhiteSpace(LASTNAME.Text))
                    {
                        if (!IsValidLetter(LASTNAME.Text.Trim()))
                        {
                            MessageBox.Show("Invalid last name.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        setClause += "LASTNAME = @Lastname, ";
                        cmd.Parameters.AddWithValue("@Lastname", LASTNAME.Text.Trim());
                    }

                    if (!string.IsNullOrWhiteSpace(PHONENUMBER.Text))
                    {
                        if (!IsValisNumber(PHONENUMBER.Text.Trim()))
                        {
                            MessageBox.Show("Invalid phone number.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        setClause += "PHONENUMBER = @PhoneNumber, ";
                        cmd.Parameters.AddWithValue("@PhoneNumber", PHONENUMBER.Text.Trim());
                    }

                    if (!string.IsNullOrWhiteSpace(ADDRESS.Text))
                    {
                        if (!IsVaidAddress(ADDRESS.Text.Trim()))
                        {
                            MessageBox.Show("Invalid address.", "Invalid Input!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        setClause += "ADDRESS = @Address, ";
                        cmd.Parameters.AddWithValue("@Address", ADDRESS.Text.Trim());
                    }

                    if (CUSTOMERTYPE.SelectedIndex != -1)
                    {
                        setClause += "CUSTOMER_TYPE = @CustomerType, ";
                        cmd.Parameters.AddWithValue("@CustomerType", CUSTOMERTYPE.Text);
                    }

                    if (ACCOUNTSTATUS.SelectedIndex != -1)
                    {
                        setClause += "ACCOUNT_STATUS = @AccountStatus, ";
                        cmd.Parameters.AddWithValue("@AccountStatus", ACCOUNTSTATUS.Text);
                    }

                    if (setClause == "")
                    {
                        MessageBox.Show("No changes were entered.", "Nothing to Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    setClause = setClause.TrimEnd(' ', ',');

                    cmd.CommandText = @"
                    UPDATE dbo.CUSTOMER_MANAGEMENT
                    SET " + setClause + @"
                    WHERE ACCOUNT_NUMBER = @AccountNumber";

                    cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNTNUMBER.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Customer account updated successfully!", "Account Updated!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadConsumer();
            ClearFields();
        }

        private void DELETE_Click(object sender, EventArgs e)
        {
            if (CUSTOMER.SelectedRows.Count == 0 && string.IsNullOrWhiteSpace(ACCOUNTNUMBER.Text))
            {
                MessageBox.Show("Please select one or more customer accounts to delete.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete the selected customer account(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.No)
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.CUSTOMER_MANAGEMENT WHERE ACCOUNT_NUMBER = @AccountNumber", con))
                {
                    int deletedCount = 0;

                    if (CUSTOMER.SelectedRows.Count > 0)
                    {
                        foreach (DataGridViewRow row in CUSTOMER.SelectedRows)
                        {
                            if (row.Cells["ACCOUNT_NUMBER"].Value != null)
                            {
                                string accountNumber = row.Cells["ACCOUNT_NUMBER"].Value.ToString();

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@AccountNumber", accountNumber);

                                deletedCount += cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@AccountNumber", ACCOUNTNUMBER.Text.Trim());
                        deletedCount += cmd.ExecuteNonQuery();
                    }

                    if (deletedCount > 0)
                    {
                        MessageBox.Show(deletedCount + " customer account(s) deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadConsumer();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("No matching account found.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void CUSTOMER_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = CUSTOMER.Rows[e.RowIndex];

                ACCOUNTNUMBER.Text = row.Cells["ACCOUNT_NUMBER"].Value.ToString();
                FIRSTNAME.Text = row.Cells["FIRSTNAME"].Value.ToString();
                LASTNAME.Text = row.Cells["LASTNAME"].Value.ToString();
                PHONENUMBER.Text = row.Cells["PHONENUMBER"].Value.ToString();
                ADDRESS.Text = row.Cells["ADDRESS"].Value.ToString();
                CUSTOMERTYPE.Text = row.Cells["CUSTOMER_TYPE"].Value.ToString();
                ACCOUNTSTATUS.Text = row.Cells["ACCOUNT_STATUS"].Value.ToString();
            }
        }

        private void ClearFields()
        {
            ACCOUNTNUMBER.Clear();
            FIRSTNAME.Clear();
            LASTNAME.Clear();
            PHONENUMBER.Clear();
            ADDRESS.Clear();
            CUSTOMERTYPE.SelectedIndex = -1;
            ACCOUNTSTATUS.SelectedIndex = -1;
        }

        private void SEARCHBAR_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SEARCHBAR.Text))
            {
                LoadConsumer();
            }
            else
            {
                SearchCustomer();
            }
        }

        private void SearchCustomer()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT 
                    ACCOUNT_NUMBER,
                    FIRSTNAME,
                    LASTNAME,
                    PHONENUMBER,
                    ADDRESS,
                    METER_NUMBER,
                    CUSTOMER_TYPE,
                    ACCOUNT_STATUS,
                    DATE_REGISTERED
                FROM dbo.CUSTOMER_MANAGEMENT
                WHERE ACCOUNT_NUMBER LIKE @Search
                OR FIRSTNAME LIKE @Search
                OR LASTNAME LIKE @Search
                OR PHONENUMBER LIKE @Search
                OR ADDRESS LIKE @Search
                OR METER_NUMBER LIKE @Search
                OR CUSTOMER_TYPE LIKE @Search
                OR ACCOUNT_STATUS LIKE @Search";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + SEARCHBAR.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    CUSTOMER.DataSource = dt;
                }
            }
        }

        private bool CustomerAlreadyExists(string firstname, string lastname, string phoneNumber, string address, string customerType)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
            SELECT COUNT(*)
            FROM dbo.CUSTOMER_MANAGEMENT
            WHERE UPPER(FIRSTNAME) = UPPER(@Firstname)
            AND UPPER(LASTNAME) = UPPER(@Lastname)
            AND PHONENUMBER = @PhoneNumber
            AND UPPER(ADDRESS) = UPPER(@Address)
            AND UPPER(CUSTOMER_TYPE) = UPPER(@CustomerType)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Firstname", firstname.Trim());
                    cmd.Parameters.AddWithValue("@Lastname", lastname.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber.Trim());
                    cmd.Parameters.AddWithValue("@Address", address.Trim());
                    cmd.Parameters.AddWithValue("@CustomerType", customerType.Trim());

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        private void CUSTOMER_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
