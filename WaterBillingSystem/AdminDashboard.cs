using System;
using System.Drawing;
using System.Windows.Forms;

namespace WaterBillingSystem
{
    public partial class AdminDashboard : Form
    {
        private readonly Color activeColor = ColorTranslator.FromHtml("#0f74ba");
        private readonly Color defaultColor = Color.Gainsboro;
        private readonly Color activeTextColor = Color.White;
        private readonly Color defaultTextColor = Color.Black;

        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            SetActiveButton(CustomerManagement);
            LoadControl(new Admin_CustomerManagement_Control());
        }
     

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                CustomerManagement,
                UserAccountManagement,
                MeterReadingManagement,
                BillingManagement,
                PaymentManagement,
                Reports
            };

            foreach (Button button in buttons)
            {
                button.BackColor = defaultColor;
                button.ForeColor = defaultTextColor;
                button.Font = new Font(button.Font, FontStyle.Regular);
            }

            activeButton.BackColor = activeColor;
            activeButton.ForeColor = activeTextColor;
            activeButton.Font = new Font(activeButton.Font, FontStyle.Bold);
        }

        private void LoadControl(UserControl control)
        {
            PanelContent.Controls.Clear();

            control.Dock = DockStyle.Fill;
            PanelContent.Controls.Add(control);
            control.BringToFront();
        }

        private void CustomerManagement_Click(object sender, EventArgs e)
        {
            SetActiveButton(CustomerManagement);
            LoadControl(new Admin_CustomerManagement_Control());
        }

        private void UserAccountManagement_Click(object sender, EventArgs e)
        {
            SetActiveButton(UserAccountManagement);
            LoadControl(new Admin_UserManagement_Control());
        }

        private void MeterReadingManagement_Click(object sender, EventArgs e)
        {
            SetActiveButton(MeterReadingManagement);
            LoadControl(new Admin_MeterReadingManagement_Control());
        }

        private void BillingManagement_Click(object sender, EventArgs e)
        {
            SetActiveButton(BillingManagement);
            LoadControl(new Admin_BillingManagement_Control());
        }

        private void PaymentManagement_Click(object sender, EventArgs e)
        {
            SetActiveButton(PaymentManagement);
            LoadControl(new Admin_Payment_Management_Control());
        }

        private void Reports_Click(object sender, EventArgs e)
        {
            SetActiveButton(Reports);
            LoadControl(new Reports());
        }

        private void RATES_Click(object sender, EventArgs e)
        {
            SetActiveButton(RATES);
            LoadControl(new Admin_Rates_Control());
        }

        private void PanelContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
