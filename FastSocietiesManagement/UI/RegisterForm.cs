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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Replace 'txtFullName', 'txtEmail', 'txtPassword' with your actual TextBox names
                string fullName = txtFullName.Text;
                string email = txtEmail.Text;
                string password = txtPassword.Text;

                // Initialize Service and invoke RegisterStudent
                FastSocietiesManagement.Services.AuthService authService = new FastSocietiesManagement.Services.AuthService();
                bool success = authService.RegisterStudent(fullName, email, password);

                if (success)
                {
                    MessageBox.Show("Student registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Close the form on success
                }
                else
                {
                    MessageBox.Show("Registration failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration Error:\n{ex.Message}", "Error Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Close the RegisterForm, which will return the user to the LoginForm 
            this.Close();
        }
    }
}
