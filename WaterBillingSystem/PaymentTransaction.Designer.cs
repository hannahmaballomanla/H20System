namespace WaterBillingSystem
{
    partial class PaymentTransaction
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
  
        private void InitializeComponent()
        {
            this.CustomerID = new System.Windows.Forms.TextBox();
            this.AccountNumber = new System.Windows.Forms.TextBox();
            this.BillNumber = new System.Windows.Forms.TextBox();
            this.PaymentNumber = new System.Windows.Forms.TextBox();
            this.TotalAmount = new System.Windows.Forms.TextBox();
            this.AmountPaid = new System.Windows.Forms.TextBox();
            this.ChangeAmount = new System.Windows.Forms.TextBox();
            this.CashierName = new System.Windows.Forms.TextBox();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();

            this.Confirm_Payment = new System.Windows.Forms.Button();
            this.Cancel_Payment = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 10);
            this.label1.Text = "Customer ID";

            // CustomerID
            this.CustomerID.Location = new System.Drawing.Point(30, 30);
            this.CustomerID.Name = "CustomerID";
            this.CustomerID.Size = new System.Drawing.Size(200, 22);

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 55);
            this.label2.Text = "Account Number";

            // AccountNumber
            this.AccountNumber.Location = new System.Drawing.Point(30, 75);
            this.AccountNumber.Name = "AccountNumber";
            this.AccountNumber.Size = new System.Drawing.Size(200, 22);

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 100);
            this.label3.Text = "Bill Number";

            // BillNumber
            this.BillNumber.Location = new System.Drawing.Point(30, 120);
            this.BillNumber.Name = "BillNumber";
            this.BillNumber.Size = new System.Drawing.Size(200, 22);

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 145);
            this.label4.Text = "Payment Number";

            // PaymentNumber
            this.PaymentNumber.Location = new System.Drawing.Point(30, 165);
            this.PaymentNumber.Name = "PaymentNumber";
            this.PaymentNumber.Size = new System.Drawing.Size(200, 22);
            this.PaymentNumber.ReadOnly = true;

            // label5
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 190);
            this.label5.Text = "Total Amount";

            // TotalAmount
            this.TotalAmount.Location = new System.Drawing.Point(30, 210);
            this.TotalAmount.Name = "TotalAmount";
            this.TotalAmount.Size = new System.Drawing.Size(200, 22);

            // label6
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(30, 235);
            this.label6.Text = "Amount Paid";

            // AmountPaid
            this.AmountPaid.Location = new System.Drawing.Point(30, 255);
            this.AmountPaid.Name = "AmountPaid";
            this.AmountPaid.Size = new System.Drawing.Size(200, 22);
            this.AmountPaid.TextChanged += new System.EventHandler(this.AmountPaid_TextChanged);

            // label7
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 280);
            this.label7.Text = "Change Amount";

            // ChangeAmount
            this.ChangeAmount.Location = new System.Drawing.Point(30, 300);
            this.ChangeAmount.Name = "ChangeAmount";
            this.ChangeAmount.Size = new System.Drawing.Size(200, 22);
            this.ChangeAmount.ReadOnly = true;

            // label8
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(30, 325);
            this.label9.Text = "Cashier Name";

            // CashierName
            this.CashierName.Location = new System.Drawing.Point(30, 345);
            this.CashierName.Name = "CashierName";
            this.CashierName.Size = new System.Drawing.Size(200, 22);

            // Confirm_Payment
            this.Confirm_Payment.Location = new System.Drawing.Point(30, 390);
            this.Confirm_Payment.Name = "Confirm_Payment";
            this.Confirm_Payment.Size = new System.Drawing.Size(90, 35);
            this.Confirm_Payment.Text = "CONFIRM";
            this.Confirm_Payment.UseVisualStyleBackColor = true;
            this.Confirm_Payment.Click += new System.EventHandler(this.ConfirmPayment_Click);

            // Cancel_Payment
            this.Cancel_Payment.Location = new System.Drawing.Point(140, 390);
            this.Cancel_Payment.Name = "Cancel_Payment";
            this.Cancel_Payment.Size = new System.Drawing.Size(90, 35);
            this.Cancel_Payment.Text = "CANCEL";
            this.Cancel_Payment.UseVisualStyleBackColor = true;
            this.Cancel_Payment.Click += new System.EventHandler(this.CancelPayment_Click);

            // PaymentTransaction
            this.ClientSize = new System.Drawing.Size(280, 450);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label9);

            this.Controls.Add(this.CustomerID);
            this.Controls.Add(this.AccountNumber);
            this.Controls.Add(this.BillNumber);
            this.Controls.Add(this.PaymentNumber);
            this.Controls.Add(this.TotalAmount);
            this.Controls.Add(this.AmountPaid);
            this.Controls.Add(this.ChangeAmount);
            this.Controls.Add(this.CashierName);

            this.Controls.Add(this.Confirm_Payment);
            this.Controls.Add(this.Cancel_Payment);

            this.Name = "PaymentTransaction";
            this.Text = "Payment Transaction";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox CustomerID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox AccountNumber;
        private System.Windows.Forms.TextBox BillNumber;
        private System.Windows.Forms.TextBox PaymentNumber;
        private System.Windows.Forms.TextBox TotalAmount;
        private System.Windows.Forms.TextBox ChangeAmount;
        private System.Windows.Forms.TextBox CashierName;
        private System.Windows.Forms.Button Confirm_Payment;
        private System.Windows.Forms.Button Cancel_Payment;
        private System.Windows.Forms.TextBox AmountPaid;
        private System.Windows.Forms.Label PaymentID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
    }
}