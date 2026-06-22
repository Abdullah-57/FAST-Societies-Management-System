using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace FastSocietiesManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Request a connection from our central config class
                using (SqlConnection conn = DatabaseConfig.GetConnection())
                {
                    conn.Open();
                    MessageBox.Show("Database Connected Successfully!", "System Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: \n" + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}