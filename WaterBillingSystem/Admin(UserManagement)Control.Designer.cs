namespace WaterBillingSystem
{
    partial class Admin_UserManagement_Control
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SEARCHBAR = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.USER_ID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.EMAILADDRESS = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.SECURITY_CODE = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.PASSWORD = new System.Windows.Forms.TextBox();
            this.USERNAME = new System.Windows.Forms.TextBox();
            this.EDITSAVE = new System.Windows.Forms.Button();
            this.DELETE = new System.Windows.Forms.Button();
            this.ADD = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.PHONENUMBER = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.LASTNAME = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.FIRSTNAME = new System.Windows.Forms.TextBox();
            this.USERS = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.USERS)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Segoe UI Variable Display", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(361, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "       USER MANAGEMENT";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.SEARCHBAR);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(929, 91);
            this.panel1.TabIndex = 6;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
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
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.USER_ID);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.EMAILADDRESS);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.SECURITY_CODE);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.radioButton3);
            this.panel2.Controls.Add(this.radioButton2);
            this.panel2.Controls.Add(this.radioButton1);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.PASSWORD);
            this.panel2.Controls.Add(this.USERNAME);
            this.panel2.Controls.Add(this.EDITSAVE);
            this.panel2.Controls.Add(this.DELETE);
            this.panel2.Controls.Add(this.ADD);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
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
            this.panel2.TabIndex = 8;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // USER_ID
            // 
            this.USER_ID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.USER_ID.Location = new System.Drawing.Point(48, 429);
            this.USER_ID.Name = "USER_ID";
            this.USER_ID.Size = new System.Drawing.Size(341, 22);
            this.USER_ID.TabIndex = 192;
            this.USER_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.USER_ID.TextChanged += new System.EventHandler(this.USER_ID_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(46, 209);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(124, 20);
            this.label7.TabIndex = 190;
            this.label7.Text = "EMAIL ADDRESS:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // EMAILADDRESS
            // 
            this.EMAILADDRESS.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.EMAILADDRESS.Location = new System.Drawing.Point(50, 232);
            this.EMAILADDRESS.Name = "EMAILADDRESS";
            this.EMAILADDRESS.Size = new System.Drawing.Size(339, 22);
            this.EMAILADDRESS.TabIndex = 191;
            this.EMAILADDRESS.TextChanged += new System.EventHandler(this.EMAILADDRESS_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(58, 332);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 17);
            this.label12.TabIndex = 189;
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(45, 359);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(121, 20);
            this.label13.TabIndex = 188;
            this.label13.Text = "SECURITY CODE:";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // SECURITY_CODE
            // 
            this.SECURITY_CODE.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.SECURITY_CODE.Location = new System.Drawing.Point(178, 357);
            this.SECURITY_CODE.Name = "SECURITY_CODE";
            this.SECURITY_CODE.Size = new System.Drawing.Size(209, 22);
            this.SECURITY_CODE.TabIndex = 187;
            this.SECURITY_CODE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.SECURITY_CODE.TextChanged += new System.EventHandler(this.SECURITY_CODE_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(57, 230);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 17);
            this.label8.TabIndex = 186;
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(260, 266);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(93, 20);
            this.radioButton3.TabIndex = 185;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "Billing Staff";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(149, 266);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(103, 20);
            this.radioButton2.TabIndex = 184;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Cashier Staff";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(77, 266);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(66, 20);
            this.radioButton1.TabIndex = 183;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Admin";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(228, 295);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 20);
            this.label9.TabIndex = 180;
            this.label9.Text = "PASSWORD:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(46, 295);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(91, 20);
            this.label14.TabIndex = 179;
            this.label14.Text = "USERNAME:";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // PASSWORD
            // 
            this.PASSWORD.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.PASSWORD.Location = new System.Drawing.Point(230, 319);
            this.PASSWORD.Name = "PASSWORD";
            this.PASSWORD.Size = new System.Drawing.Size(157, 22);
            this.PASSWORD.TabIndex = 178;
            this.PASSWORD.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.PASSWORD.TextChanged += new System.EventHandler(this.PASSWORD_TextChanged);
            // 
            // USERNAME
            // 
            this.USERNAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.USERNAME.Location = new System.Drawing.Point(48, 319);
            this.USERNAME.Name = "USERNAME";
            this.USERNAME.Size = new System.Drawing.Size(157, 22);
            this.USERNAME.TabIndex = 177;
            this.USERNAME.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.USERNAME.TextChanged += new System.EventHandler(this.USERNAME_TextChanged);
            // 
            // EDITSAVE
            // 
            this.EDITSAVE.BackColor = System.Drawing.Color.Green;
            this.EDITSAVE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EDITSAVE.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EDITSAVE.ForeColor = System.Drawing.SystemColors.Control;
            this.EDITSAVE.Location = new System.Drawing.Point(161, 478);
            this.EDITSAVE.Name = "EDITSAVE";
            this.EDITSAVE.Size = new System.Drawing.Size(113, 38);
            this.EDITSAVE.TabIndex = 176;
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
            this.DELETE.Location = new System.Drawing.Point(274, 478);
            this.DELETE.Name = "DELETE";
            this.DELETE.Size = new System.Drawing.Size(113, 38);
            this.DELETE.TabIndex = 175;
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
            this.ADD.Location = new System.Drawing.Point(48, 478);
            this.ADD.Name = "ADD";
            this.ADD.Size = new System.Drawing.Size(113, 38);
            this.ADD.TabIndex = 174;
            this.ADD.Text = "ADD";
            this.ADD.UseVisualStyleBackColor = false;
            this.ADD.Click += new System.EventHandler(this.ADD_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Variable Display", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(45, 454);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(254, 17);
            this.label11.TabIndex = 173;
            this.label11.Text = "Fill Only When Deleting/Editing an Account";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(44, 406);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(67, 20);
            this.label10.TabIndex = 171;
            this.label10.Text = "USER ID:";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 155);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 20);
            this.label6.TabIndex = 165;
            this.label6.Text = "PHONE NUMBER:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // PHONENUMBER
            // 
            this.PHONENUMBER.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.PHONENUMBER.Location = new System.Drawing.Point(48, 178);
            this.PHONENUMBER.Name = "PHONENUMBER";
            this.PHONENUMBER.Size = new System.Drawing.Size(339, 22);
            this.PHONENUMBER.TabIndex = 166;
            this.PHONENUMBER.TextChanged += new System.EventHandler(this.PHONENUMBER_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 102);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 20);
            this.label5.TabIndex = 163;
            this.label5.Text = "LAST NAME:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // LASTNAME
            // 
            this.LASTNAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.LASTNAME.Location = new System.Drawing.Point(48, 125);
            this.LASTNAME.Name = "LASTNAME";
            this.LASTNAME.Size = new System.Drawing.Size(339, 22);
            this.LASTNAME.TabIndex = 164;
            this.LASTNAME.TextChanged += new System.EventHandler(this.LASTNAME_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Variable Small", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(96, 20);
            this.label4.TabIndex = 161;
            this.label4.Text = "FIRST NAME:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Variable Display", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(155, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 24);
            this.label2.TabIndex = 162;
            this.label2.Text = "USER DETAILS";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // FIRSTNAME
            // 
            this.FIRSTNAME.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.FIRSTNAME.Location = new System.Drawing.Point(48, 73);
            this.FIRSTNAME.Name = "FIRSTNAME";
            this.FIRSTNAME.Size = new System.Drawing.Size(339, 22);
            this.FIRSTNAME.TabIndex = 160;
            this.FIRSTNAME.TextChanged += new System.EventHandler(this.FIRSTNAME_TextChanged);
            // 
            // USERS
            // 
            this.USERS.AllowUserToAddRows = false;
            this.USERS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.USERS.BackgroundColor = System.Drawing.Color.White;
            this.USERS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.USERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.USERS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.USERS.Location = new System.Drawing.Point(0, 91);
            this.USERS.Name = "USERS";
            this.USERS.ReadOnly = true;
            this.USERS.RowHeadersVisible = false;
            this.USERS.RowHeadersWidth = 51;
            this.USERS.RowTemplate.Height = 24;
            this.USERS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.USERS.Size = new System.Drawing.Size(495, 536);
            this.USERS.TabIndex = 9;
            this.USERS.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.USERS_CellContentClick_1);
            // 
            // Admin_UserManagement_Control
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.USERS);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Admin_UserManagement_Control";
            this.Size = new System.Drawing.Size(929, 627);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.USERS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView USERS;
        private System.Windows.Forms.TextBox SEARCHBAR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button EDITSAVE;
        private System.Windows.Forms.Button DELETE;
        private System.Windows.Forms.Button ADD;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox PHONENUMBER;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox LASTNAME;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox FIRSTNAME;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox EMAILADDRESS;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox SECURITY_CODE;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox PASSWORD;
        private System.Windows.Forms.TextBox USERNAME;
        private System.Windows.Forms.TextBox USER_ID;
    }
}
