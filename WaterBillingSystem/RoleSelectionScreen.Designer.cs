namespace WaterBillingSystem
{
    partial class RoleSelectionScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RoleSelectionScreen));
            this.PASSWORD_CB = new System.Windows.Forms.CheckBox();
            this.LOGIN_BUTTON = new System.Windows.Forms.Button();
            this.SIGNUP_LL = new System.Windows.Forms.LinkLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.PASSWORD_TB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.USERNAME_TB = new System.Windows.Forms.TextBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ForgotPassword = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // PASSWORD_CB
            // 
            this.PASSWORD_CB.AutoSize = true;
            this.PASSWORD_CB.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PASSWORD_CB.Location = new System.Drawing.Point(51, 284);
            this.PASSWORD_CB.Name = "PASSWORD_CB";
            this.PASSWORD_CB.Size = new System.Drawing.Size(121, 21);
            this.PASSWORD_CB.TabIndex = 133;
            this.PASSWORD_CB.Text = "Show Password";
            this.PASSWORD_CB.UseVisualStyleBackColor = true;
            // 
            // LOGIN_BUTTON
            // 
            this.LOGIN_BUTTON.BackColor = System.Drawing.SystemColors.HotTrack;
            this.LOGIN_BUTTON.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LOGIN_BUTTON.Font = new System.Drawing.Font("Segoe UI Variable Display", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LOGIN_BUTTON.ForeColor = System.Drawing.SystemColors.Control;
            this.LOGIN_BUTTON.Location = new System.Drawing.Point(148, 321);
            this.LOGIN_BUTTON.Name = "LOGIN_BUTTON";
            this.LOGIN_BUTTON.Size = new System.Drawing.Size(89, 28);
            this.LOGIN_BUTTON.TabIndex = 132;
            this.LOGIN_BUTTON.Text = "LOG-IN";
            this.LOGIN_BUTTON.UseVisualStyleBackColor = false;
            this.LOGIN_BUTTON.Click += new System.EventHandler(this.LOGIN_BUTTON_Click);
            // 
            // SIGNUP_LL
            // 
            this.SIGNUP_LL.AccessibleName = "";
            this.SIGNUP_LL.AutoSize = true;
            this.SIGNUP_LL.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SIGNUP_LL.Location = new System.Drawing.Point(66, 420);
            this.SIGNUP_LL.Name = "SIGNUP_LL";
            this.SIGNUP_LL.Size = new System.Drawing.Size(236, 17);
            this.SIGNUP_LL.TabIndex = 131;
            this.SIGNUP_LL.TabStop = true;
            this.SIGNUP_LL.Text = "Don\'t have an account? Sign Up now!\r\n";
            this.SIGNUP_LL.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.SIGNUP_LL_LinkClicked);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Variable Display", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(147, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 17);
            this.label2.TabIndex = 130;
            this.label2.Text = "PASSWORD";
            // 
            // PASSWORD_TB
            // 
            this.PASSWORD_TB.Location = new System.Drawing.Point(51, 260);
            this.PASSWORD_TB.Name = "PASSWORD_TB";
            this.PASSWORD_TB.Size = new System.Drawing.Size(282, 22);
            this.PASSWORD_TB.TabIndex = 129;
            this.PASSWORD_TB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.PASSWORD_TB.TextChanged += new System.EventHandler(this.PASSWORD_TB_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Variable Display", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(150, 186);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 17);
            this.label1.TabIndex = 128;
            this.label1.Text = "USERNAME";
            // 
            // USERNAME_TB
            // 
            this.USERNAME_TB.Location = new System.Drawing.Point(51, 206);
            this.USERNAME_TB.Name = "USERNAME_TB";
            this.USERNAME_TB.Size = new System.Drawing.Size(282, 22);
            this.USERNAME_TB.TabIndex = 127;
            this.USERNAME_TB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.USERNAME_TB.TextChanged += new System.EventHandler(this.USERNAME_TB_TextChanged);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AccessibleName = "";
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Segoe UI Variable Small", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(126, 460);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(122, 17);
            this.linkLabel1.TabIndex = 134;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Continue as Guest.";
            // 
            // label3
            // 
            this.label3.AccessibleName = "/";
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(182, 444);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(19, 16);
            this.label3.TabIndex = 135;
            this.label3.Text = "or";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(372, 174);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 136;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ForgotPassword);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.linkLabel1);
            this.panel1.Controls.Add(this.PASSWORD_CB);
            this.panel1.Controls.Add(this.LOGIN_BUTTON);
            this.panel1.Controls.Add(this.SIGNUP_LL);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.PASSWORD_TB);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.USERNAME_TB);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(396, 527);
            this.panel1.TabIndex = 137;
            // 
            // ForgotPassword
            // 
            this.ForgotPassword.AutoSize = true;
            this.ForgotPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForgotPassword.Location = new System.Drawing.Point(220, 284);
            this.ForgotPassword.Name = "ForgotPassword";
            this.ForgotPassword.Size = new System.Drawing.Size(113, 17);
            this.ForgotPassword.TabIndex = 137;
            this.ForgotPassword.TabStop = true;
            this.ForgotPassword.Text = "Forgot Password?";
            this.ForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ForgotPassword_LinkClicked);
            // 
            // RoleSelectionScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(396, 527);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RoleSelectionScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "H2O BILLING SYSTEM";
            this.Load += new System.EventHandler(this.RoleSelectionScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckBox PASSWORD_CB;
        private System.Windows.Forms.Button LOGIN_BUTTON;
        private System.Windows.Forms.LinkLabel SIGNUP_LL;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox PASSWORD_TB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox USERNAME_TB;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.LinkLabel ForgotPassword;
    }
}

