namespace WaterBillingSystem
{
    partial class Admin_CustomerManagement_Control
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
            this.label1 = new System.Windows.Forms.Label();
            this.SEARCHBAR = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.CUSTOMER = new System.Windows.Forms.DataGridView();
            this.FIRSTNAME = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LASTNAME = new System.Windows.Forms.TextBox();
            this.PHONENUMBER = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ACCOUNTSTATUS = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.EDITSAVE = new System.Windows.Forms.Button();
            this.DELETE = new System.Windows.Forms.Button();
            this.ADD = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.ACCOUNTNUMBER = new System.Windows.Forms.TextBox();
            this.CUSTOMERTYPE = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.ADDRESS = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CUSTOMER)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.SEARCHBAR);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(929, 91);
            this.panel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI Variable Display", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(456, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "       CONSUMER MANAGEMENT";
            // 
            // SEARCHBAR
            // 
            this.SEARCHBAR.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SEARCHBAR.Location = new System.Drawing.Point(129, 52);
            this.SEARCHBAR.Name = "SEARCHBAR";
            this.SEARCHBAR.Size = new System.Drawing.Size(174, 22);
            this.SEARCHBAR.TabIndex = 6;
            this.SEARCHBAR.TextChanged += new System.EventHandler(this.SEARCHBAR_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(56, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 20);
            this.label3.TabIndex = 139;
            this.label3.Text = "SEARCH:";
            // 
            // CUSTOMER
            // 
            this.CUSTOMER.AllowUserToAddRows = false;
            this.CUSTOMER.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CUSTOMER.BackgroundColor = System.Drawing.Color.White;
            this.CUSTOMER.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CUSTOMER.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CUSTOMER.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CUSTOMER.Location = new System.Drawing.Point(0, 91);
            this.CUSTOMER.Name = "CUSTOMER";
            this.CUSTOMER.ReadOnly = true;
            this.CUSTOMER.RowHeadersVisible = false;
            this.CUSTOMER.RowHeadersWidth = 51;
            this.CUSTOMER.RowTemplate.Height = 24;
            this.CUSTOMER.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.CUSTOMER.Size = new System.Drawing.Size(495, 536);
            this.CUSTOMER.TabIndex = 6;
            this.CUSTOMER.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CUSTOMER_CellContentClick_1);
            // 
            // FIRSTNAME
            // 
            this.FIRSTNAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.FIRSTNAME.Location = new System.Drawing.Point(48, 73);
            this.FIRSTNAME.Name = "FIRSTNAME";
            this.FIRSTNAME.Size = new System.Drawing.Size(339, 22);
            this.FIRSTNAME.TabIndex = 140;
            this.FIRSTNAME.TextChanged += new System.EventHandler(this.FIRSTNAME_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Variable Display", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(125, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(182, 24);
            this.label2.TabIndex = 140;
            this.label2.Text = "CUSTOMER DETAILS";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 20);
            this.label4.TabIndex = 140;
            this.label4.Text = "FIRST NAME:";
            // 
            // LASTNAME
            // 
            this.LASTNAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.LASTNAME.Location = new System.Drawing.Point(48, 125);
            this.LASTNAME.Name = "LASTNAME";
            this.LASTNAME.Size = new System.Drawing.Size(339, 22);
            this.LASTNAME.TabIndex = 142;
            this.LASTNAME.TextChanged += new System.EventHandler(this.LASTNAME_TextChanged);
            // 
            // PHONENUMBER
            // 
            this.PHONENUMBER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.PHONENUMBER.Location = new System.Drawing.Point(48, 178);
            this.PHONENUMBER.Name = "PHONENUMBER";
            this.PHONENUMBER.Size = new System.Drawing.Size(339, 22);
            this.PHONENUMBER.TabIndex = 144;
            this.PHONENUMBER.TextChanged += new System.EventHandler(this.PHONENUMBER_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 155);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 20);
            this.label6.TabIndex = 143;
            this.label6.Text = "PHONE NUMBER:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.ACCOUNTSTATUS);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.EDITSAVE);
            this.panel2.Controls.Add(this.DELETE);
            this.panel2.Controls.Add(this.ADD);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.ACCOUNTNUMBER);
            this.panel2.Controls.Add(this.CUSTOMERTYPE);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.ADDRESS);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.PHONENUMBER);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.LASTNAME);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.FIRSTNAME);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(495, 91);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 536);
            this.panel2.TabIndex = 5;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // ACCOUNTSTATUS
            // 
            this.ACCOUNTSTATUS.FormattingEnabled = true;
            this.ACCOUNTSTATUS.Items.AddRange(new object[] {
            "ACTIVE",
            "INACTIVE",
            "DISCONNECTED"});
            this.ACCOUNTSTATUS.Location = new System.Drawing.Point(239, 286);
            this.ACCOUNTSTATUS.Name = "ACCOUNTSTATUS";
            this.ACCOUNTSTATUS.Size = new System.Drawing.Size(148, 24);
            this.ACCOUNTSTATUS.TabIndex = 159;
            this.ACCOUNTSTATUS.SelectedIndexChanged += new System.EventHandler(this.ACCOUNTSTATUS_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(235, 263);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(127, 20);
            this.label9.TabIndex = 158;
            this.label9.Text = "ACOUNT STATUS:";
            // 
            // EDITSAVE
            // 
            this.EDITSAVE.BackColor = System.Drawing.Color.Green;
            this.EDITSAVE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EDITSAVE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EDITSAVE.ForeColor = System.Drawing.SystemColors.Control;
            this.EDITSAVE.Location = new System.Drawing.Point(161, 457);
            this.EDITSAVE.Name = "EDITSAVE";
            this.EDITSAVE.Size = new System.Drawing.Size(113, 38);
            this.EDITSAVE.TabIndex = 157;
            this.EDITSAVE.Text = "EDIT/SAVE";
            this.EDITSAVE.UseVisualStyleBackColor = false;
            this.EDITSAVE.Click += new System.EventHandler(this.EDITSAVE_Click);
            // 
            // DELETE
            // 
            this.DELETE.BackColor = System.Drawing.Color.Red;
            this.DELETE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DELETE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DELETE.ForeColor = System.Drawing.SystemColors.Control;
            this.DELETE.Location = new System.Drawing.Point(274, 457);
            this.DELETE.Name = "DELETE";
            this.DELETE.Size = new System.Drawing.Size(113, 38);
            this.DELETE.TabIndex = 156;
            this.DELETE.Text = "DELETE";
            this.DELETE.UseVisualStyleBackColor = false;
            this.DELETE.Click += new System.EventHandler(this.DELETE_Click);
            // 
            // ADD
            // 
            this.ADD.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ADD.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ADD.ForeColor = System.Drawing.SystemColors.Control;
            this.ADD.Location = new System.Drawing.Point(48, 457);
            this.ADD.Name = "ADD";
            this.ADD.Size = new System.Drawing.Size(113, 38);
            this.ADD.TabIndex = 155;
            this.ADD.Text = "ADD";
            this.ADD.UseVisualStyleBackColor = false;
            this.ADD.Click += new System.EventHandler(this.ADD_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Variable Display", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(45, 398);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(254, 17);
            this.label11.TabIndex = 154;
            this.label11.Text = "Fill Only When Deleting/Editing an Account";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(44, 350);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(147, 20);
            this.label10.TabIndex = 152;
            this.label10.Text = "ACCOUNT NUMBER:";
            // 
            // ACCOUNTNUMBER
            // 
            this.ACCOUNTNUMBER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ACCOUNTNUMBER.Location = new System.Drawing.Point(48, 373);
            this.ACCOUNTNUMBER.Name = "ACCOUNTNUMBER";
            this.ACCOUNTNUMBER.Size = new System.Drawing.Size(339, 22);
            this.ACCOUNTNUMBER.TabIndex = 153;
            this.ACCOUNTNUMBER.TextChanged += new System.EventHandler(this.ACCOUNTNUMBER_TextChanged);
            // 
            // CUSTOMERTYPE
            // 
            this.CUSTOMERTYPE.FormattingEnabled = true;
            this.CUSTOMERTYPE.Items.AddRange(new object[] {
            "COMMERCIAL",
            "INDUSTRIAL",
            "RESIDENTIAL"});
            this.CUSTOMERTYPE.Location = new System.Drawing.Point(48, 286);
            this.CUSTOMERTYPE.Name = "CUSTOMERTYPE";
            this.CUSTOMERTYPE.Size = new System.Drawing.Size(148, 24);
            this.CUSTOMERTYPE.TabIndex = 149;
            this.CUSTOMERTYPE.SelectedIndexChanged += new System.EventHandler(this.CUSTOMERTYPE_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(44, 263);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(127, 20);
            this.label8.TabIndex = 147;
            this.label8.Text = "CUSTOMER TYPE:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(44, 209);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 20);
            this.label7.TabIndex = 145;
            this.label7.Text = "ADDRESS:";
            // 
            // ADDRESS
            // 
            this.ADDRESS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.ADDRESS.Location = new System.Drawing.Point(48, 232);
            this.ADDRESS.Name = "ADDRESS";
            this.ADDRESS.Size = new System.Drawing.Size(339, 22);
            this.ADDRESS.TabIndex = 146;
            this.ADDRESS.TextChanged += new System.EventHandler(this.ADDRESS_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 20);
            this.label5.TabIndex = 141;
            this.label5.Text = "LAST NAME:";
            // 
            // Admin_CustomerManagement_Control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.CUSTOMER);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Admin_CustomerManagement_Control";
            this.Size = new System.Drawing.Size(929, 627);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CUSTOMER)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox SEARCHBAR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView CUSTOMER;
        private System.Windows.Forms.TextBox FIRSTNAME;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox LASTNAME;
        private System.Windows.Forms.TextBox PHONENUMBER;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox ACCOUNTNUMBER;
        private System.Windows.Forms.ComboBox CUSTOMERTYPE;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox ADDRESS;
        private System.Windows.Forms.Button EDITSAVE;
        private System.Windows.Forms.Button DELETE;
        private System.Windows.Forms.Button ADD;
        private System.Windows.Forms.ComboBox ACCOUNTSTATUS;
        private System.Windows.Forms.Label label9;
    }
}
