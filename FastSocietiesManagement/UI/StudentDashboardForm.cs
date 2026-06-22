using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FastSocietiesManagement.Models;
using FastSocietiesManagement.Services;

namespace FastSocietiesManagement.UI
{
    public partial class StudentDashboardForm : Form
    {
        private User _loggedInUser;
        private readonly MembershipService _membershipService;
        private readonly EventService _eventService;

        public StudentDashboardForm(User user)
        {
            InitializeComponent();
            _loggedInUser = user;
            _membershipService = new MembershipService();
            _eventService = new EventService();
            
            // Wire the button click events
            btnApply.Click += btnApply_Click;
            btnRegisterEvent.Click += btnRegisterEvent_Click;
        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (_loggedInUser != null)
                {
                    lblWelcome.Text = $"Welcome, {_loggedInUser.FullName}!";
                }

                SocietyService societyService = new SocietyService();
                var societies = societyService.GetAvailableSocieties();
                dgvSocieties.DataSource = societies;

                // Hide internal IDs from the UI
                if (dgvSocieties.Columns["SocietyID"] != null)
                    dgvSocieties.Columns["SocietyID"].Visible = false;
                
                if (dgvSocieties.Columns["HeadUserID"] != null)
                    dgvSocieties.Columns["HeadUserID"].Visible = false;

                // Load dependent data
                LoadMyMemberships();
                LoadUpcomingEvents();
                LoadMyTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load standard data: {ex.Message}", "Error loading Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMyMemberships()
        {
            try
            {
                if (_loggedInUser == null) return;
                DataTable myMemberships = _membershipService.GetUserMemberships(_loggedInUser.UserID);
                dgvMyMemberships.DataSource = myMemberships;
                dgvMyMemberships.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load your memberships: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadUpcomingEvents()
        {
            try
            {
                DataTable events = _eventService.GetUpcomingEvents();
                dgvEvents.DataSource = events;
                
                if (dgvEvents.Columns["EventID"] != null)
                    dgvEvents.Columns["EventID"].Visible = false;

                dgvEvents.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load upcoming events: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadMyTickets()
        {
            try
            {
                if (_loggedInUser == null) return;
                DataTable tickets = _eventService.GetMyTickets(_loggedInUser.UserID);
                dgvMyTickets.DataSource = tickets;
                dgvMyTickets.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load your tickets: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (dgvSocieties.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a society from the list to apply.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int selectedSocietyId = Convert.ToInt32(dgvSocieties.SelectedRows[0].Cells["SocietyID"].Value);
                string societyName = dgvSocieties.SelectedRows[0].Cells["Name"].Value.ToString();

                bool success = _membershipService.ApplyForMembership(_loggedInUser.UserID, selectedSocietyId);

                if (success)
                {
                    MessageBox.Show($"Successfully applied to {societyName}!", "Application Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyMemberships(); 
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Application Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegisterEvent_Click(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event from the list to register.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int selectedEventId = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);
                string eventTitle = dgvEvents.SelectedRows[0].Cells["Title"].Value.ToString();

                string passCode = _eventService.RegisterForEvent(_loggedInUser.UserID, selectedEventId);

                MessageBox.Show(
                    $"Success! You are registered for '{eventTitle}'.\n\nYour Ticket Passcode is: {passCode}", 
                    "Registration Successful", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
                    
                LoadMyTickets(); 
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Already Registered", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while registering: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMyMemberships_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMyMemberships.Columns.Contains("Status"))
            {
                var statusValue = dgvMyMemberships.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

                if (!string.IsNullOrEmpty(statusValue))
                {
                    if (statusValue == "Approved")
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.DarkGreen;
                    }
                    else if (statusValue == "Pending")
                    {
                        e.CellStyle.BackColor = Color.LightGoldenrodYellow;
                        e.CellStyle.ForeColor = Color.Black; 
                    }
                    else if (statusValue == "Rejected")
                    {
                        e.CellStyle.BackColor = Color.LightPink;
                        e.CellStyle.ForeColor = Color.Black; 
                    }
                }
            }
        }
    }
}
