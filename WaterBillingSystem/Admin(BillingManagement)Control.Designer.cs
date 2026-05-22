namespace WaterBillingSystem
{
    partial class Admin_BillingManagement_Control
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
            this.SENDTOCASHIER = new System.Windows.Forms.Button();
            this.TOTAL_DUE = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.CONSUMPTION = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.PER_ADDITIONAL = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.BILLINGID = new System.Windows.Forms.TextBox();
            this.BILLINGMONTH = new System.Windows.Forms.ComboBox();
            this.RATE_PER_CUBIC_METER = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.CUSTOMER_TYPE = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ACCOUNT_STATUS = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.EDIT = new System.Windows.Forms.Button();
            this.CANCEL = new System.Windows.Forms.Button();
            this.GENERATE = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.CUSTOMERS = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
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
            this.panel1.TabIndex = 7;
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
            this.label1.Size = new System.Drawing.Size(397, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "       BILLING MANAGEMENT";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.SENDTOCASHIER);
            this.panel2.Controls.Add(this.TOTAL_DUE);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.CONSUMPTION);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.PER_ADDITIONAL);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.BILLINGID);
            this.panel2.Controls.Add(this.BILLINGMONTH);
            this.panel2.Controls.Add(this.RATE_PER_CUBIC_METER);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.CUSTOMER_TYPE);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.ACCOUNT_STATUS);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.EDIT);
            this.panel2.Controls.Add(this.CANCEL);
            this.panel2.Controls.Add(this.GENERATE);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(495, 91);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 536);
            this.panel2.TabIndex = 9;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // SENDTOCASHIER
            // 
            this.SENDTOCASHIER.BackColor = System.Drawing.Color.Black;
            this.SENDTOCASHIER.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SENDTOCASHIER.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SENDTOCASHIER.ForeColor = System.Drawing.SystemColors.Control;
            this.SENDTOCASHIER.Location = new System.Drawing.Point(50, 450);
            this.SENDTOCASHIER.Name = "SENDTOCASHIER";
            this.SENDTOCASHIER.Size = new System.Drawing.Size(341, 38);
            this.SENDTOCASHIER.TabIndex = 213;
            this.SENDTOCASHIER.Text = "SEND TO CASHIER";
            this.SENDTOCASHIER.UseVisualStyleBackColor = false;
            this.SENDTOCASHIER.Click += new System.EventHandler(this.SENDTOCASHIER_Click);
            // 
            // TOTAL_DUE
            // 
            this.TOTAL_DUE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TOTAL_DUE.Location = new System.Drawing.Point(229, 236);
            this.TOTAL_DUE.Name = "TOTAL_DUE";
            this.TOTAL_DUE.ReadOnly = true;
            this.TOTAL_DUE.Size = new System.Drawing.Size(162, 22);
            this.TOTAL_DUE.TabIndex = 212;
            this.TOTAL_DUE.TextChanged += new System.EventHandler(this.TOTAL_DUE_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(225, 213);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 20);
            this.label7.TabIndex = 211;
            this.label7.Text = "TOTAL DUE:";
            // 
            // CONSUMPTION
            // 
            this.CONSUMPTION.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.CONSUMPTION.Location = new System.Drawing.Point(50, 236);
            this.CONSUMPTION.Name = "CONSUMPTION";
            this.CONSUMPTION.ReadOnly = true;
            this.CONSUMPTION.Size = new System.Drawing.Size(162, 22);
            this.CONSUMPTION.TabIndex = 210;
            this.CONSUMPTION.TextChanged += new System.EventHandler(this.CONSUMPTION_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(46, 213);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 209;
            this.label6.Text = "CONSUMPTION:";
            // 
            // PER_ADDITIONAL
            // 
            this.PER_ADDITIONAL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.PER_ADDITIONAL.Location = new System.Drawing.Point(229, 182);
            this.PER_ADDITIONAL.Name = "PER_ADDITIONAL";
            this.PER_ADDITIONAL.ReadOnly = true;
            this.PER_ADDITIONAL.Size = new System.Drawing.Size(162, 22);
            this.PER_ADDITIONAL.TabIndex = 208;
            this.PER_ADDITIONAL.TextChanged += new System.EventHandler(this.PER_ADDITIONAL_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(225, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 207;
            this.label5.Text = "PER ADDITIONAL:";
            // 
            // BILLINGID
            // 
            this.BILLINGID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.BILLINGID.Location = new System.Drawing.Point(227, 76);
            this.BILLINGID.Name = "BILLINGID";
            this.BILLINGID.ReadOnly = true;
            this.BILLINGID.Size = new System.Drawing.Size(160, 22);
            this.BILLINGID.TabIndex = 206;
            this.BILLINGID.TextChanged += new System.EventHandler(this.BILLINGID_TextChanged);
            // 
            // BILLINGMONTH
            // 
            this.BILLINGMONTH.FormattingEnabled = true;
            this.BILLINGMONTH.Items.AddRange(new object[] {
            "JANUARY",
            "FEBRUARU",
            "MARCH",
            "APRIL",
            "MAY",
            "JUNE",
            "JULY",
            "AUGUST",
            "SPTEMBER",
            "OCTOBER",
            "NOVEMBER",
            "DECEMBER"});
            this.BILLINGMONTH.Location = new System.Drawing.Point(50, 74);
            this.BILLINGMONTH.Name = "BILLINGMONTH";
            this.BILLINGMONTH.Size = new System.Drawing.Size(162, 24);
            this.BILLINGMONTH.TabIndex = 204;
            this.BILLINGMONTH.SelectedIndexChanged += new System.EventHandler(this.BILLINGMONTH_SelectedIndexChanged);
            // 
            // RATE_PER_CUBIC_METER
            // 
            this.RATE_PER_CUBIC_METER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.RATE_PER_CUBIC_METER.Location = new System.Drawing.Point(50, 182);
            this.RATE_PER_CUBIC_METER.Name = "RATE_PER_CUBIC_METER";
            this.RATE_PER_CUBIC_METER.ReadOnly = true;
            this.RATE_PER_CUBIC_METER.Size = new System.Drawing.Size(162, 22);
            this.RATE_PER_CUBIC_METER.TabIndex = 203;
            this.RATE_PER_CUBIC_METER.TextChanged += new System.EventHandler(this.RATE_PER_CUBIC_METER_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(46, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 20);
            this.label4.TabIndex = 202;
            this.label4.Text = "RATE PER CUBIC METER:";
            // 
            // CUSTOMER_TYPE
            // 
            this.CUSTOMER_TYPE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.CUSTOMER_TYPE.Location = new System.Drawing.Point(227, 129);
            this.CUSTOMER_TYPE.Name = "CUSTOMER_TYPE";
            this.CUSTOMER_TYPE.ReadOnly = true;
            this.CUSTOMER_TYPE.Size = new System.Drawing.Size(162, 22);
            this.CUSTOMER_TYPE.TabIndex = 201;
            this.CUSTOMER_TYPE.TextChanged += new System.EventHandler(this.CUSTOMER_TYPE_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(223, 106);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(127, 20);
            this.label12.TabIndex = 200;
            this.label12.Text = "CUSTOMER TYPE:";
            // 
            // ACCOUNT_STATUS
            // 
            this.ACCOUNT_STATUS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ACCOUNT_STATUS.Location = new System.Drawing.Point(50, 129);
            this.ACCOUNT_STATUS.Name = "ACCOUNT_STATUS";
            this.ACCOUNT_STATUS.ReadOnly = true;
            this.ACCOUNT_STATUS.Size = new System.Drawing.Size(162, 22);
            this.ACCOUNT_STATUS.TabIndex = 199;
            this.ACCOUNT_STATUS.TextChanged += new System.EventHandler(this.ACCOUNT_STATUS_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(46, 106);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(136, 20);
            this.label11.TabIndex = 198;
            this.label11.Text = "ACCOUNT STATUS:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(223, 53);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(130, 20);
            this.label9.TabIndex = 194;
            this.label9.Text = "BILLING NUMBER:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(46, 53);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 20);
            this.label8.TabIndex = 191;
            this.label8.Text = "BILLING MONTH:";
            // 
            // EDIT
            // 
            this.EDIT.BackColor = System.Drawing.Color.Green;
            this.EDIT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EDIT.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EDIT.ForeColor = System.Drawing.SystemColors.Control;
            this.EDIT.Location = new System.Drawing.Point(163, 401);
            this.EDIT.Name = "EDIT";
            this.EDIT.Size = new System.Drawing.Size(113, 38);
            this.EDIT.TabIndex = 176;
            this.EDIT.Text = "EDIT BILL";
            this.EDIT.UseVisualStyleBackColor = false;
            // 
            // CANCEL
            // 
            this.CANCEL.BackColor = System.Drawing.Color.Red;
            this.CANCEL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CANCEL.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CANCEL.ForeColor = System.Drawing.SystemColors.Control;
            this.CANCEL.Location = new System.Drawing.Point(276, 401);
            this.CANCEL.Name = "CANCEL";
            this.CANCEL.Size = new System.Drawing.Size(113, 38);
            this.CANCEL.TabIndex = 175;
            this.CANCEL.Text = "CANCEL BILL";
            this.CANCEL.UseVisualStyleBackColor = false;
            this.CANCEL.Click += new System.EventHandler(this.CANCEL_Click);
            // 
            // GENERATE
            // 
            this.GENERATE.BackColor = System.Drawing.SystemColors.HotTrack;
            this.GENERATE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GENERATE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GENERATE.ForeColor = System.Drawing.SystemColors.Control;
            this.GENERATE.Location = new System.Drawing.Point(50, 401);
            this.GENERATE.Name = "GENERATE";
            this.GENERATE.Size = new System.Drawing.Size(113, 38);
            this.GENERATE.TabIndex = 174;
            this.GENERATE.Text = "GENERATE BILL";
            this.GENERATE.UseVisualStyleBackColor = false;
            this.GENERATE.Click += new System.EventHandler(this.GENERATE_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Variable Display", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(127, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 24);
            this.label2.TabIndex = 162;
            this.label2.Text = "CUSTOMER DETAILS";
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
            this.CUSTOMERS.TabIndex = 10;
            this.CUSTOMERS.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CUSTOMERS_CellContentClick);
            // 
            // Admin_BillingManagement_Control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CUSTOMERS);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Admin_BillingManagement_Control";
            this.Size = new System.Drawing.Size(929, 627);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CUSTOMERS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox SEARCHBAR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button EDIT;
        private System.Windows.Forms.Button CANCEL;
        private System.Windows.Forms.Button GENERATE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView CUSTOMERS;
        private System.Windows.Forms.TextBox CUSTOMER_TYPE;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox ACCOUNT_STATUS;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox RATE_PER_CUBIC_METER;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox BILLINGMONTH;
        private System.Windows.Forms.TextBox BILLINGID;
        private System.Windows.Forms.TextBox TOTAL_DUE;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox CONSUMPTION;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox PER_ADDITIONAL;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button SENDTOCASHIER;
    }
}
