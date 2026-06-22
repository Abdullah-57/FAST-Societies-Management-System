using System;
using System.IO;
using System.Data;
using System.Windows.Forms;
using FastSocietiesManagement.Models;
using FastSocietiesManagement.Services;

namespace FastSocietiesManagement.UI
{
    public partial class SocietyHeadDashboardForm : Form
    {
        private User _currentUser;
        private readonly SocietyService _societyService;
        private readonly MembershipService _membershipService;
        private readonly EventService _eventService;
        private readonly TaskService _taskService;
        private int? _currentSocietyId;
        private int? _selectedEventId;

        public SocietyHeadDashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _societyService = new SocietyService();
            _membershipService = new MembershipService();
            _eventService = new EventService();
            _taskService = new TaskService();

            this.Load += SocietyHeadDashboardForm_Load;
            btnSaveProfile.Click += btnSaveProfile_Click;
            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnRemoveMember.Click += btnRemoveMember_Click;

            // Event Management wires
            btnCreateEvent.Click += btnCreateEvent_Click;
            btnUpdateEvent.Click += btnUpdateEvent_Click;
            btnCancelEvent.Click += btnCancelEvent_Click;
            dgvSocietyEvents.CellClick += dgvSocietyEvents_CellClick;

            // Task Assignment wires
            btnAssignTask.Click += btnAssignTask_Click;

            // Reporting wires
            btnExportMembers.Click += btnExportMembers_Click;
            btnExportEvents.Click += btnExportEvents_Click;
        }

        private void SocietyHeadDashboardForm_Load(object sender, EventArgs e)
        {
            lblDashboardTitle.Text = $"Dashboard - Welcome, {_currentUser.FullName}!";
            LoadProfile();
        }

        private void LoadProfile()
        {
            try
            {
                var society = _societyService.GetSocietyProfile(_currentUser.UserID);
                if (society != null)
                {
                    _currentSocietyId = society.SocietyID;
                    txtSocietyName.Text = society.Name;
                    txtSocietyDescription.Text = society.Description;
                    lblApprovalStatus.Text = $"Approval Status: {society.ApprovalStatus}";

                    // Load DataGrids if a society exists
                    LoadPendingRequests(_currentSocietyId.Value);
                    LoadActiveMembers(_currentSocietyId.Value);
                    LoadSocietyEvents(_currentSocietyId.Value);
                    LoadActiveMembersDropdown(_currentSocietyId.Value);
                    LoadSocietyTasks(_currentSocietyId.Value);
                }
                else
                {
                    _currentSocietyId = null;
                    lblApprovalStatus.Text = "Approval Status: Not Created Yet";
                    dgvPendingRequests.DataSource = null;
                    dgvActiveMembers.DataSource = null;
                    dgvSocietyEvents.DataSource = null;
                    dgvSocietyTasks.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load profile: {ex.Message}", "Error Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPendingRequests(int societyId)
        {
            try
            {
                DataTable requests = _membershipService.GetPendingRequests(societyId);
                dgvPendingRequests.DataSource = requests;
                
                if (dgvPendingRequests.Columns["MembershipID"] != null)
                    dgvPendingRequests.Columns["MembershipID"].Visible = false;
                
                dgvPendingRequests.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load pending requests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadActiveMembers(int societyId)
        {
            try
            {
                DataTable members = _membershipService.GetActiveMembers(societyId);
                dgvActiveMembers.DataSource = members;
                
                if (dgvActiveMembers.Columns["MembershipID"] != null)
                    dgvActiveMembers.Columns["MembershipID"].Visible = false;
                if (dgvActiveMembers.Columns["StudentID"] != null)
                    dgvActiveMembers.Columns["StudentID"].Visible = false;
                
                dgvActiveMembers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load active members: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadActiveMembersDropdown(int societyId)
        {
            try
            {
                DataTable members = _membershipService.GetActiveMembers(societyId);
                cmbActiveMembers.DataSource = members;
                cmbActiveMembers.DisplayMember = "FullName";
                cmbActiveMembers.ValueMember = "StudentID";
                cmbActiveMembers.SelectedIndex = -1; // Deselect default matching
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load active members dropdown: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadSocietyTasks(int societyId)
        {
            try
            {
                DataTable tasks = _taskService.GetTasksBySociety(societyId);
                dgvSocietyTasks.DataSource = tasks;
                
                if (dgvSocietyTasks.Columns["TaskID"] != null)
                    dgvSocietyTasks.Columns["TaskID"].Visible = false;

                dgvSocietyTasks.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load society tasks: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadSocietyEvents(int societyId)
        {
            try
            {
                DataTable events = _eventService.GetEventsBySociety(societyId);
                dgvSocietyEvents.DataSource = events;
                
                if (dgvSocietyEvents.Columns["EventID"] != null)
                    dgvSocietyEvents.Columns["EventID"].Visible = false;

                _selectedEventId = null;
                ClearEventFields();
                dgvSocietyEvents.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load society events: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearEventFields()
        {
            txtEventTitle.Clear();
            txtEventDescription.Clear();
            dtpEventDate.Value = DateTime.Now;
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtSocietyName.Text.Trim();
                string description = txtSocietyDescription.Text.Trim();

                bool success = _societyService.SaveSocietyProfile(_currentUser.UserID, name, description);

                if (success)
                {
                    MessageBox.Show("Society profile saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProfile();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save profile:\n{ex.Message}", "Error Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ProcessSelectedRequest("Approved");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            ProcessSelectedRequest("Rejected");
        }

        private void ProcessSelectedRequest(string newStatus)
        {
            if (dgvPendingRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a pending request first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int membershipId = Convert.ToInt32(dgvPendingRequests.SelectedRows[0].Cells["MembershipID"].Value);
                string studentName = dgvPendingRequests.SelectedRows[0].Cells["FullName"].Value.ToString();

                bool success = _membershipService.ProcessMembershipRequest(membershipId, newStatus);
                
                if (success)
                {
                    MessageBox.Show($"Request for '{studentName}' successfully {newStatus.ToLower()}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (_currentSocietyId.HasValue)
                    {
                        LoadPendingRequests(_currentSocietyId.Value);
                        LoadActiveMembers(_currentSocietyId.Value); 
                        LoadActiveMembersDropdown(_currentSocietyId.Value); // Keep dropdown in sync
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveMember_Click(object sender, EventArgs e)
        {
            if (dgvActiveMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an active member to remove.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to remove this member?", "Confirm Revocation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int membershipId = Convert.ToInt32(dgvActiveMembers.SelectedRows[0].Cells["MembershipID"].Value);
                    string studentName = dgvActiveMembers.SelectedRows[0].Cells["FullName"].Value.ToString();

                    bool success = _membershipService.RevokeMembership(membershipId);

                    if (success)
                    {
                        MessageBox.Show($"Membership for '{studentName}' has been revoked.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (_currentSocietyId.HasValue)
                        {
                            LoadActiveMembers(_currentSocietyId.Value);
                            LoadActiveMembersDropdown(_currentSocietyId.Value); // Keep dropdown in sync
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvSocietyEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSocietyEvents.Rows[e.RowIndex];
                
                _selectedEventId = Convert.ToInt32(row.Cells["EventID"].Value);
                txtEventTitle.Text = row.Cells["Title"].Value?.ToString();
                txtEventDescription.Text = row.Cells["Description"].Value?.ToString();

                if (row.Cells["EventDate"].Value != DBNull.Value && row.Cells["EventDate"].Value != null)
                {
                    dtpEventDate.Value = Convert.ToDateTime(row.Cells["EventDate"].Value);
                }
            }
        }

        private void btnCreateEvent_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue)
            {
                MessageBox.Show("Please complete your Society Profile first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Event newEvent = new Event
                {
                    SocietyID = _currentSocietyId.Value,
                    Title = txtEventTitle.Text.Trim(),
                    Description = txtEventDescription.Text.Trim(),
                    EventDate = dtpEventDate.Value
                };

                if (_eventService.CreateEvent(newEvent))
                {
                    MessageBox.Show("Event created and marked as Pending (Awaiting Admin Approval).", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSocietyEvents(_currentSocietyId.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create event:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateEvent_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue || !_selectedEventId.HasValue)
            {
                MessageBox.Show("Please select an event from the list to update.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Event evtToUpdate = new Event
                {
                    EventID = _selectedEventId.Value,
                    Title = txtEventTitle.Text.Trim(),
                    Description = txtEventDescription.Text.Trim(),
                    EventDate = dtpEventDate.Value
                };

                if (_eventService.UpdateEvent(evtToUpdate))
                {
                    MessageBox.Show("Event updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSocietyEvents(_currentSocietyId.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update event:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelEvent_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue || !_selectedEventId.HasValue)
            {
                MessageBox.Show("Please select an event from the list to cancel.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to cancel this event?", "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_eventService.CancelEvent(_selectedEventId.Value))
                    {
                        MessageBox.Show("Event has been marked as cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSocietyEvents(_currentSocietyId.Value);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to cancel event:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnAssignTask_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue)
            {
                MessageBox.Show("Please complete your Society Profile first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbActiveMembers.SelectedValue == null)
            {
                MessageBox.Show("Please select a student to assign the task to.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int studentId = Convert.ToInt32(cmbActiveMembers.SelectedValue);
                string description = txtTaskDescription.Text.Trim();

                if (_taskService.AssignTask(_currentSocietyId.Value, studentId, description))
                {
                    MessageBox.Show("Task successfully assigned!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTaskDescription.Clear();
                    cmbActiveMembers.SelectedIndex = -1;
                    LoadSocietyTasks(_currentSocietyId.Value);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to assign task:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportMembers_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue)
            {
                MessageBox.Show("Please complete your Society Profile first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable membersTable = _membershipService.GetActiveMembers(_currentSocietyId.Value);
                ReportService reportService = new ReportService();
                string csvData = reportService.GenerateCsvFromDataTable(membersTable);

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV files (*.csv)|*.csv";
                    sfd.FileName = "MembersReport.csv";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        System.IO.File.WriteAllText(sfd.FileName, csvData);
                        MessageBox.Show("Members report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export members:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnExportEvents_Click(object sender, EventArgs e)
        {
            if (!_currentSocietyId.HasValue)
            {
                MessageBox.Show("Please complete your Society Profile first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable eventsTable = _eventService.GetEventsBySociety(_currentSocietyId.Value);
                ReportService reportService = new ReportService();
                string csvData = reportService.GenerateCsvFromDataTable(eventsTable);

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV files (*.csv)|*.csv";
                    sfd.FileName = "EventsReport.csv";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        System.IO.File.WriteAllText(sfd.FileName, csvData);
                        MessageBox.Show("Events report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to export events:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
