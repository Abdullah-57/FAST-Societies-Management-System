namespace FastSocietiesManagement.UI
{
    partial class RegisterForm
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
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            btnRegister = new Button();
            label1 = new Label();
            labelName = new Label();
            labelEmail = new Label();
            labelPassword = new Label();
            lnkLogin = new LinkLabel();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 11F);
            txtFullName.Location = new Point(100, 138);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(250, 27);
            txtFullName.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(100, 223);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 27);
            txtEmail.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(100, 308);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(250, 27);
            txtPassword.TabIndex = 2;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(0, 120, 215);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(100, 380);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(250, 40);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += button1_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(47, 46);
            label1.Name = "label1";
            label1.Size = new Size(391, 40);
            label1.TabIndex = 4;
            label1.Text = "FAST Societies Management";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 10F);
            labelName.ForeColor = Color.DimGray;
            labelName.Location = new Point(100, 115);
            labelName.Name = "labelName";
            labelName.Size = new Size(70, 19);
            labelName.TabIndex = 5;
            labelName.Text = "Full Name";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10F);
            labelEmail.ForeColor = Color.DimGray;
            labelEmail.Location = new Point(100, 200);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(106, 19);
            labelEmail.TabIndex = 6;
            labelEmail.Text = "University Email";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 10F);
            labelPassword.ForeColor = Color.DimGray;
            labelPassword.Location = new Point(100, 285);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(67, 19);
            labelPassword.TabIndex = 7;
            labelPassword.Text = "Password";
            // 
            // lnkLogin
            // 
            lnkLogin.ActiveLinkColor = Color.DarkSlateGray;
            lnkLogin.AutoSize = true;
            lnkLogin.Font = new Font("Segoe UI", 9F);
            lnkLogin.LinkColor = Color.FromArgb(0, 120, 215);
            lnkLogin.Location = new Point(100, 445);
            lnkLogin.Name = "lnkLogin";
            lnkLogin.Size = new Size(201, 15);
            lnkLogin.TabIndex = 8;
            lnkLogin.TabStop = true;
            lnkLogin.Text = "Already have an account? Login here";
            lnkLogin.LinkClicked += lnkLogin_LinkClicked;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(450, 550);
            Controls.Add(lnkLogin);
            Controls.Add(labelPassword);
            Controls.Add(labelEmail);
            Controls.Add(labelName);
            Controls.Add(label1);
            Controls.Add(btnRegister);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtFullName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FAST Societies - Register";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnRegister;
        private Label label1;
        private Label labelName;
        private Label labelEmail;
        private Label labelPassword;
        private LinkLabel lnkLogin;
    }
}