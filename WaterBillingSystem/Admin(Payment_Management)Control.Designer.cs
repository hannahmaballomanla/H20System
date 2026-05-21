namespace WaterBillingSystem
{
    partial class Admin_Payment_Management_Control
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.SEARCHBAR = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.CUSTOMER_TYPE = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.PENALTY_AMOUNT = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.CONSUMPTION = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.RATE = new System.Windows.Forms.Label();
            this.PER_ADDITIONAL = new System.Windows.Forms.Label();
            this.AMOUNT_DUE = new System.Windows.Forms.Label();
            this.TOTAL = new System.Windows.Forms.Label();
            this.CURRENT_READING = new System.Windows.Forms.Label();
            this.LAST_READING = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.BILL_NUMBER = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.PAYAMENT_NUMBER = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ACCOUNT_NUMBER = new System.Windows.Forms.Label();
            this.ACCOUNT_NAME = new System.Windows.Forms.Label();
            this.PAY = new System.Windows.Forms.Button();
            this.CUSTOMERS = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CUSTOMERS)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.SEARCHBAR);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(929, 91);
            this.panel1.TabIndex = 8;
            // 
            // SEARCHBAR
            // 
            this.SEARCHBAR.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SEARCHBAR.Location = new System.Drawing.Point(129, 52);
            this.SEARCHBAR.Name = "SEARCHBAR";
            this.SEARCHBAR.Size = new System.Drawing.Size(174, 22);
            this.SEARCHBAR.TabIndex = 140;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(56, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 20);
            this.label3.TabIndex = 141;
            this.label3.Text = "SEARCH:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI Variable Display", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(425, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "       PAYMENT MANAGEMENT";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(495, 91);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 536);
            this.panel2.TabIndex = 10;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.panel3.Controls.Add(this.CUSTOMER_TYPE);
            this.panel3.Controls.Add(this.label24);
            this.panel3.Controls.Add(this.PENALTY_AMOUNT);
            this.panel3.Controls.Add(this.label23);
            this.panel3.Controls.Add(this.CONSUMPTION);
            this.panel3.Controls.Add(this.label21);
            this.panel3.Controls.Add(this.label20);
            this.panel3.Controls.Add(this.label19);
            this.panel3.Controls.Add(this.label18);
            this.panel3.Controls.Add(this.RATE);
            this.panel3.Controls.Add(this.PER_ADDITIONAL);
            this.panel3.Controls.Add(this.AMOUNT_DUE);
            this.panel3.Controls.Add(this.TOTAL);
            this.panel3.Controls.Add(this.CURRENT_READING);
            this.panel3.Controls.Add(this.LAST_READING);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.BILL_NUMBER);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.PAYAMENT_NUMBER);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.ACCOUNT_NUMBER);
            this.panel3.Controls.Add(this.ACCOUNT_NAME);
            this.panel3.Controls.Add(this.PAY);
            this.panel3.Location = new System.Drawing.Point(45, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(348, 467);
            this.panel3.TabIndex = 214;
            // 
            // CUSTOMER_TYPE
            // 
            this.CUSTOMER_TYPE.AutoSize = true;
            this.CUSTOMER_TYPE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CUSTOMER_TYPE.Location = new System.Drawing.Point(20, 55);
            this.CUSTOMER_TYPE.Name = "CUSTOMER_TYPE";
            this.CUSTOMER_TYPE.Size = new System.Drawing.Size(107, 17);
            this.CUSTOMER_TYPE.TabIndex = 237;
            this.CUSTOMER_TYPE.Text = "CUSTOMER TYPE";
            this.CUSTOMER_TYPE.Click += new System.EventHandler(this.CUSTOMER_TYPE_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(15, 330);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(135, 20);
            this.label24.TabIndex = 236;
            this.label24.Text = "PENALTY AMOUNT";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PENALTY_AMOUNT
            // 
            this.PENALTY_AMOUNT.AutoSize = true;
            this.PENALTY_AMOUNT.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PENALTY_AMOUNT.Location = new System.Drawing.Point(291, 330);
            this.PENALTY_AMOUNT.Name = "PENALTY_AMOUNT";
            this.PENALTY_AMOUNT.Size = new System.Drawing.Size(40, 20);
            this.PENALTY_AMOUNT.TabIndex = 235;
            this.PENALTY_AMOUNT.Text = "0.00";
            this.PENALTY_AMOUNT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PENALTY_AMOUNT.Click += new System.EventHandler(this.PENALTY_AMOUNT_Click);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(15, 229);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(113, 20);
            this.label23.TabIndex = 234;
            this.label23.Text = "CONSUMPTION";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CONSUMPTION
            // 
            this.CONSUMPTION.AutoSize = true;
            this.CONSUMPTION.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CONSUMPTION.Location = new System.Drawing.Point(291, 229);
            this.CONSUMPTION.Name = "CONSUMPTION";
            this.CONSUMPTION.Size = new System.Drawing.Size(40, 20);
            this.CONSUMPTION.TabIndex = 233;
            this.CONSUMPTION.Text = "0.00";
            this.CONSUMPTION.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.CONSUMPTION.Click += new System.EventHandler(this.CONSUMPTION_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(15, 310);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(105, 20);
            this.label21.TabIndex = 232;
            this.label21.Text = "AMOUNT DUE";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(15, 249);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(144, 20);
            this.label20.TabIndex = 231;
            this.label20.Text = "RATE PER MINIMUM";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(15, 269);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(163, 20);
            this.label19.TabIndex = 230;
            this.label19.Text = "RATE PER ADDITIONAL";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(15, 370);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(50, 20);
            this.label18.TabIndex = 229;
            this.label18.Text = "TOTAL";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RATE
            // 
            this.RATE.AutoSize = true;
            this.RATE.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RATE.Location = new System.Drawing.Point(291, 249);
            this.RATE.Name = "RATE";
            this.RATE.Size = new System.Drawing.Size(40, 20);
            this.RATE.TabIndex = 228;
            this.RATE.Text = "0.00";
            this.RATE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.RATE.Click += new System.EventHandler(this.RATE_Click);
            // 
            // PER_ADDITIONAL
            // 
            this.PER_ADDITIONAL.AutoSize = true;
            this.PER_ADDITIONAL.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PER_ADDITIONAL.Location = new System.Drawing.Point(291, 269);
            this.PER_ADDITIONAL.Name = "PER_ADDITIONAL";
            this.PER_ADDITIONAL.Size = new System.Drawing.Size(40, 20);
            this.PER_ADDITIONAL.TabIndex = 227;
            this.PER_ADDITIONAL.Text = "0.00";
            this.PER_ADDITIONAL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.PER_ADDITIONAL.Click += new System.EventHandler(this.PER_ADDITIONAL_Click);
            // 
            // AMOUNT_DUE
            // 
            this.AMOUNT_DUE.AutoSize = true;
            this.AMOUNT_DUE.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AMOUNT_DUE.Location = new System.Drawing.Point(291, 310);
            this.AMOUNT_DUE.Name = "AMOUNT_DUE";
            this.AMOUNT_DUE.Size = new System.Drawing.Size(40, 20);
            this.AMOUNT_DUE.TabIndex = 226;
            this.AMOUNT_DUE.Text = "0.00";
            this.AMOUNT_DUE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AMOUNT_DUE.Click += new System.EventHandler(this.AMOUNT_DUE_Click);
            // 
            // TOTAL
            // 
            this.TOTAL.AutoSize = true;
            this.TOTAL.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TOTAL.Location = new System.Drawing.Point(291, 370);
            this.TOTAL.Name = "TOTAL";
            this.TOTAL.Size = new System.Drawing.Size(40, 20);
            this.TOTAL.TabIndex = 225;
            this.TOTAL.Text = "0.00";
            this.TOTAL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TOTAL.Click += new System.EventHandler(this.TOTAL_Click);
            // 
            // CURRENT_READING
            // 
            this.CURRENT_READING.AutoSize = true;
            this.CURRENT_READING.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CURRENT_READING.Location = new System.Drawing.Point(175, 174);
            this.CURRENT_READING.Name = "CURRENT_READING";
            this.CURRENT_READING.Size = new System.Drawing.Size(140, 20);
            this.CURRENT_READING.TabIndex = 224;
            this.CURRENT_READING.Text = "CURRENT READING";
            this.CURRENT_READING.Click += new System.EventHandler(this.CURRENT_READING_Click);
            // 
            // LAST_READING
            // 
            this.LAST_READING.AutoSize = true;
            this.LAST_READING.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LAST_READING.Location = new System.Drawing.Point(140, 154);
            this.LAST_READING.Name = "LAST_READING";
            this.LAST_READING.Size = new System.Drawing.Size(109, 20);
            this.LAST_READING.TabIndex = 223;
            this.LAST_READING.Text = "LAST READING";
            this.LAST_READING.Click += new System.EventHandler(this.LAST_READING_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(14, 174);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(155, 20);
            this.label10.TabIndex = 222;
            this.label10.Text = "CURRENT READING:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(14, 154);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(120, 20);
            this.label11.TabIndex = 221;
            this.label11.Text = "LAST READING:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(15, 174);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 20);
            this.label9.TabIndex = 220;
            // 
            // BILL_NUMBER
            // 
            this.BILL_NUMBER.AutoSize = true;
            this.BILL_NUMBER.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BILL_NUMBER.Location = new System.Drawing.Point(91, 120);
            this.BILL_NUMBER.Name = "BILL_NUMBER";
            this.BILL_NUMBER.Size = new System.Drawing.Size(100, 20);
            this.BILL_NUMBER.TabIndex = 219;
            this.BILL_NUMBER.Text = "BILL NUMBER";
            this.BILL_NUMBER.Click += new System.EventHandler(this.BILL_NUMBER_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 120);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 20);
            this.label6.TabIndex = 218;
            this.label6.Text = "BILL NO:";
            // 
            // PAYAMENT_NUMBER
            // 
            this.PAYAMENT_NUMBER.AutoSize = true;
            this.PAYAMENT_NUMBER.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PAYAMENT_NUMBER.Location = new System.Drawing.Point(131, 100);
            this.PAYAMENT_NUMBER.Name = "PAYAMENT_NUMBER";
            this.PAYAMENT_NUMBER.Size = new System.Drawing.Size(137, 20);
            this.PAYAMENT_NUMBER.TabIndex = 217;
            this.PAYAMENT_NUMBER.Text = "PAYMENT NUMBER";
            this.PAYAMENT_NUMBER.Click += new System.EventHandler(this.PAYAMENT_NUMBER_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 20);
            this.label4.TabIndex = 216;
            this.label4.Text = "PAYMENT NO:";
            // 
            // ACCOUNT_NUMBER
            // 
            this.ACCOUNT_NUMBER.AutoSize = true;
            this.ACCOUNT_NUMBER.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACCOUNT_NUMBER.Location = new System.Drawing.Point(20, 38);
            this.ACCOUNT_NUMBER.Name = "ACCOUNT_NUMBER";
            this.ACCOUNT_NUMBER.Size = new System.Drawing.Size(127, 17);
            this.ACCOUNT_NUMBER.TabIndex = 215;
            this.ACCOUNT_NUMBER.Text = "ACCOUNT NUMBER";
            this.ACCOUNT_NUMBER.Click += new System.EventHandler(this.ACCOUNT_NUMBER_Click);
            // 
            // ACCOUNT_NAME
            // 
            this.ACCOUNT_NAME.AutoSize = true;
            this.ACCOUNT_NAME.Font = new System.Drawing.Font("Segoe UI Variable Display", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACCOUNT_NAME.Location = new System.Drawing.Point(15, 18);
            this.ACCOUNT_NAME.Name = "ACCOUNT_NAME";
            this.ACCOUNT_NAME.Size = new System.Drawing.Size(132, 20);
            this.ACCOUNT_NAME.TabIndex = 214;
            this.ACCOUNT_NAME.Text = "ACCOUNT NAME";
            this.ACCOUNT_NAME.Click += new System.EventHandler(this.ACCOUNT_NAME_Click);
            // 
            // PAY
            // 
            this.PAY.BackColor = System.Drawing.Color.Blue;
            this.PAY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PAY.Font = new System.Drawing.Font("Segoe UI Variable Display", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PAY.ForeColor = System.Drawing.SystemColors.Control;
            this.PAY.Location = new System.Drawing.Point(19, 411);
            this.PAY.Name = "PAY";
            this.PAY.Size = new System.Drawing.Size(312, 36);
            this.PAY.TabIndex = 213;
            this.PAY.Text = "PAY";
            this.PAY.UseVisualStyleBackColor = false;
            // 
            // CUSTOMERS
            // 
            this.CUSTOMERS.AllowUserToAddRows = false;
            this.CUSTOMERS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CUSTOMERS.BackgroundColor = System.Drawing.Color.White;
            this.CUSTOMERS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CUSTOMERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CUSTOMERS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CUSTOMERS.Location = new System.Drawing.Point(0, 91);
            this.CUSTOMERS.Name = "CUSTOMERS";
            this.CUSTOMERS.ReadOnly = true;
            this.CUSTOMERS.RowHeadersVisible = false;
            this.CUSTOMERS.RowHeadersWidth = 51;
            this.CUSTOMERS.RowTemplate.Height = 24;
            this.CUSTOMERS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CUSTOMERS.Size = new System.Drawing.Size(495, 536);
            this.CUSTOMERS.TabIndex = 11;
            this.CUSTOMERS.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CUSTOMERS_CellContentClick);
            // 
            // Admin_Payment_Management_Control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CUSTOMERS);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Admin_Payment_Management_Control";
            this.Size = new System.Drawing.Size(929, 627);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CUSTOMERS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox SEARCHBAR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button PAY;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label PAYAMENT_NUMBER;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label ACCOUNT_NUMBER;
        private System.Windows.Forms.Label ACCOUNT_NAME;
        private System.Windows.Forms.Label CURRENT_READING;
        private System.Windows.Forms.Label LAST_READING;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label BILL_NUMBER;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label TOTAL;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label CONSUMPTION;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label RATE;
        private System.Windows.Forms.Label PER_ADDITIONAL;
        private System.Windows.Forms.Label AMOUNT_DUE;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label PENALTY_AMOUNT;
        private System.Windows.Forms.DataGridView CUSTOMERS;
        private System.Windows.Forms.Label CUSTOMER_TYPE;
    }
}
