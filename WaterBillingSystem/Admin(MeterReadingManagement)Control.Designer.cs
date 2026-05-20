namespace WaterBillingSystem
{
    partial class Admin_MeterReadingManagement_Control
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
            this.CUSTOMER_TYPE = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ACCOUNT_STATUS = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.FIRST_NAME = new System.Windows.Forms.TextBox();
            this.LAST_NAME = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.METER_NUMBER = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.ACCOUNT_NUMBER = new System.Windows.Forms.TextBox();
            this.UPDATE = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.CURRENT_READING = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CONSUMPTION = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.PREVIOUS_READING = new System.Windows.Forms.TextBox();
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
            this.SEARCHBAR.TextChanged += new System.EventHandler(this.SEARCHBAR_TextChanged);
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
            this.label1.Size = new System.Drawing.Size(529, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "       METER READING  MANAGEMENT";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.CUSTOMER_TYPE);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.ACCOUNT_STATUS);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.FIRST_NAME);
            this.panel2.Controls.Add(this.LAST_NAME);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.METER_NUMBER);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.ACCOUNT_NUMBER);
            this.panel2.Controls.Add(this.UPDATE);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.CURRENT_READING);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.CONSUMPTION);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.PREVIOUS_READING);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(495, 91);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 536);
            this.panel2.TabIndex = 9;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // CUSTOMER_TYPE
            // 
            this.CUSTOMER_TYPE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.CUSTOMER_TYPE.Location = new System.Drawing.Point(225, 179);
            this.CUSTOMER_TYPE.Name = "CUSTOMER_TYPE";
            this.CUSTOMER_TYPE.ReadOnly = true;
            this.CUSTOMER_TYPE.Size = new System.Drawing.Size(162, 22);
            this.CUSTOMER_TYPE.TabIndex = 189;
            this.CUSTOMER_TYPE.TextChanged += new System.EventHandler(this.CUSTOMER_TYPE_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(221, 156);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(127, 20);
            this.label12.TabIndex = 188;
            this.label12.Text = "CUSTOMER TYPE:";
            // 
            // ACCOUNT_STATUS
            // 
            this.ACCOUNT_STATUS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ACCOUNT_STATUS.Location = new System.Drawing.Point(48, 179);
            this.ACCOUNT_STATUS.Name = "ACCOUNT_STATUS";
            this.ACCOUNT_STATUS.ReadOnly = true;
            this.ACCOUNT_STATUS.Size = new System.Drawing.Size(162, 22);
            this.ACCOUNT_STATUS.TabIndex = 187;
            this.ACCOUNT_STATUS.TextChanged += new System.EventHandler(this.ACCOUNT_STATUS_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(44, 156);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(136, 20);
            this.label11.TabIndex = 186;
            this.label11.Text = "ACCOUNT STATUS:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(221, 100);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 20);
            this.label10.TabIndex = 185;
            this.label10.Text = "FIRST NAME:";
            // 
            // FIRST_NAME
            // 
            this.FIRST_NAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.FIRST_NAME.Location = new System.Drawing.Point(225, 123);
            this.FIRST_NAME.Name = "FIRST_NAME";
            this.FIRST_NAME.ReadOnly = true;
            this.FIRST_NAME.Size = new System.Drawing.Size(162, 22);
            this.FIRST_NAME.TabIndex = 184;
            this.FIRST_NAME.TextChanged += new System.EventHandler(this.FIRST_NAME_TextChanged);
            // 
            // LAST_NAME
            // 
            this.LAST_NAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.LAST_NAME.Location = new System.Drawing.Point(48, 123);
            this.LAST_NAME.Name = "LAST_NAME";
            this.LAST_NAME.ReadOnly = true;
            this.LAST_NAME.Size = new System.Drawing.Size(162, 22);
            this.LAST_NAME.TabIndex = 183;
            this.LAST_NAME.TextChanged += new System.EventHandler(this.LAST_NAME_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(221, 48);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(125, 20);
            this.label9.TabIndex = 182;
            this.label9.Text = "METER NUMBER:";
            // 
            // METER_NUMBER
            // 
            this.METER_NUMBER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.METER_NUMBER.Location = new System.Drawing.Point(225, 71);
            this.METER_NUMBER.Name = "METER_NUMBER";
            this.METER_NUMBER.ReadOnly = true;
            this.METER_NUMBER.Size = new System.Drawing.Size(162, 22);
            this.METER_NUMBER.TabIndex = 181;
            this.METER_NUMBER.TextChanged += new System.EventHandler(this.METER_NUMBER_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(44, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 20);
            this.label7.TabIndex = 179;
            this.label7.Text = "LAST NAME:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(44, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(147, 20);
            this.label8.TabIndex = 178;
            this.label8.Text = "ACCOUNT NUMBER:";
            // 
            // ACCOUNT_NUMBER
            // 
            this.ACCOUNT_NUMBER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ACCOUNT_NUMBER.Location = new System.Drawing.Point(48, 71);
            this.ACCOUNT_NUMBER.Name = "ACCOUNT_NUMBER";
            this.ACCOUNT_NUMBER.ReadOnly = true;
            this.ACCOUNT_NUMBER.Size = new System.Drawing.Size(162, 22);
            this.ACCOUNT_NUMBER.TabIndex = 177;
            this.ACCOUNT_NUMBER.TextChanged += new System.EventHandler(this.ACCOUNT_NUMBER_TextChanged);
            // 
            // UPDATE
            // 
            this.UPDATE.BackColor = System.Drawing.Color.Green;
            this.UPDATE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UPDATE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UPDATE.ForeColor = System.Drawing.SystemColors.Control;
            this.UPDATE.Location = new System.Drawing.Point(161, 453);
            this.UPDATE.Name = "UPDATE";
            this.UPDATE.Size = new System.Drawing.Size(113, 38);
            this.UPDATE.TabIndex = 176;
            this.UPDATE.Text = "UPDATE";
            this.UPDATE.UseVisualStyleBackColor = false;
            this.UPDATE.Click += new System.EventHandler(this.UPDATE_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 375);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 20);
            this.label6.TabIndex = 165;
            this.label6.Text = "CURRENT READING:";
            // 
            // CURRENT_READING
            // 
            this.CURRENT_READING.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.CURRENT_READING.Location = new System.Drawing.Point(48, 398);
            this.CURRENT_READING.Name = "CURRENT_READING";
            this.CURRENT_READING.Size = new System.Drawing.Size(339, 22);
            this.CURRENT_READING.TabIndex = 166;
            this.CURRENT_READING.TextChanged += new System.EventHandler(this.CURRENT_READING_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 322);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 20);
            this.label5.TabIndex = 163;
            this.label5.Text = "CONSUMPTION:";
            // 
            // CONSUMPTION
            // 
            this.CONSUMPTION.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.CONSUMPTION.Location = new System.Drawing.Point(48, 345);
            this.CONSUMPTION.Name = "CONSUMPTION";
            this.CONSUMPTION.ReadOnly = true;
            this.CONSUMPTION.Size = new System.Drawing.Size(339, 22);
            this.CONSUMPTION.TabIndex = 164;
            this.CONSUMPTION.TextChanged += new System.EventHandler(this.CONSUMPTION_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 270);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 20);
            this.label4.TabIndex = 161;
            this.label4.Text = "PREVOUS READING:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Variable Display", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(119, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 24);
            this.label2.TabIndex = 162;
            this.label2.Text = "CUSTOMER DETAILS";
            // 
            // PREVIOUS_READING
            // 
            this.PREVIOUS_READING.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.PREVIOUS_READING.Location = new System.Drawing.Point(48, 293);
            this.PREVIOUS_READING.Name = "PREVIOUS_READING";
            this.PREVIOUS_READING.ReadOnly = true;
            this.PREVIOUS_READING.Size = new System.Drawing.Size(339, 22);
            this.PREVIOUS_READING.TabIndex = 160;
            this.PREVIOUS_READING.TextChanged += new System.EventHandler(this.PREVIOUS_READING_TextChanged);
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
            // Admin_MeterReadingManagement_Control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CUSTOMERS);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Admin_MeterReadingManagement_Control";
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
        private System.Windows.Forms.Button UPDATE;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox CURRENT_READING;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox CONSUMPTION;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox PREVIOUS_READING;
        private System.Windows.Forms.DataGridView CUSTOMERS;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox METER_NUMBER;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox ACCOUNT_NUMBER;
        private System.Windows.Forms.TextBox ACCOUNT_STATUS;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox FIRST_NAME;
        private System.Windows.Forms.TextBox LAST_NAME;
        private System.Windows.Forms.TextBox CUSTOMER_TYPE;
        private System.Windows.Forms.Label label12;
    }
}
