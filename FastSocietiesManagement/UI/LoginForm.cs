using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FastSocietiesManagement.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text;
                string password = txtPassword.Text;

                FastSocietiesManagement.Services.AuthService authService = new FastSocietiesManagement.Services.AuthService();
                var loggedInUser = authService.AuthenticateUser(email, password);

                if (loggedInUser != null)
                {
                    MessageBox.Show($"Login successful! Role: {loggedInUser.Role}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.Hide();

                    if (loggedInUser.Role == "Student")
                    {
                        StudentDashboardForm dashboard = new StudentDashboardForm(loggedInUser);
                        dashboard.FormClosed += (s, args) => this.Close(); 
                        dashboard.Show();
                    }
                    else if (loggedInUser.Role == "SocietyHead")
                    {
                        SocietyHeadDashboardForm dashboard = new SocietyHeadDashboardForm(loggedInUser);
                        dashboard.FormClosed += (s, args) => this.Close();
                        dashboard.Show();
                    }
                    else if (loggedInUser.Role == "Admin")
                    {
                        AdminDashboardForm dashboard = new AdminDashboardForm(loggedInUser);
                        dashboard.FormClosed += (s, args) => this.Close();
                        dashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Dashboard for this role is not yet implemented.");
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Login failed. Invalid email or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login Error:\n{ex.Message}", "Error Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            this.Hide();
            registerForm.ShowDialog();
            this.Show();
        }
    }
}
