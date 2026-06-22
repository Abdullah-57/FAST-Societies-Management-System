using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using FastSocietiesManagement.Models;
using FastSocietiesManagement.Services;

namespace FastSocietiesManagement.UI
{
    public partial class AdminDashboardForm : Form
    {
        private User _loggedInUser;
        private AdminService _adminService;
        private ReportService _reportService;
        private int _selectedStudentId = -1;
        private int _selectedSocietyId = -1;

        public AdminDashboardForm(User user)
        {
            InitializeComponent();
            _loggedInUser = user;
            _adminService = new AdminService();
            _reportService = new ReportService();

            this.Load += AdminDashboardForm_Load;
            this.dgvStudents.CellClick += dgvStudents_CellClick;
            this.btnUpdateStudent.Click += btnUpdateStudent_Click;
            this.btnDeleteStudent.Click += btnDeleteStudent_Click;

            this.dgvSocieties.CellClick += dgvSocieties_CellClick;
            this.btnCreateSociety.Click += btnCreateSociety_Click;
            this.btnApproveSociety.Click += btnApproveSociety_Click;
            this.btnSuspendSociety.Click += btnSuspendSociety_Click;
            this.btnDeleteSociety.Click += btnDeleteSociety_Click;

            this.cmbActivityFilter.SelectedIndexChanged += cmbActivityFilter_SelectedIndexChanged;
            this.btnRefreshMonitor.Click += btnRefreshMonitor_Click;

            this.btnApproveEvent.Click += btnApproveEvent_Click;
            this.btnRejectEvent.Click += btnRejectEvent_Click;

            this.btnExportAllStudents.Click += btnExportAllStudents_Click;
            this.btnExportAllSocieties.Click += btnExportAllSocieties_Click;
            this.btnExportAllEvents.Click += btnExportAllEvents_Click;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadSocieties();
            LoadPendingEvents();
            cmbActivityFilter.SelectedIndex = 0;
        }

        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource = _adminService.GetAllStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSocieties()
        {
            try
            {
                dgvSocieties.DataSource = _adminService.GetAllSocieties();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading societies: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                _selectedStudentId = Convert.ToInt32(row.Cells["UserID"].Value);
                txtEditName.Text = row.Cells["FullName"].Value?.ToString();
                txtEditEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == -1)
            {
                MessageBox.Show("Please select a student to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtEditName.Text;
            string email = txtEditEmail.Text;

            try
            {
                bool success = _adminService.UpdateStudentAccount(_selectedStudentId, name, email);
                if (success)
                {
                    MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudents();
                    ClearStudentSelection();
                }
                else
                {
                    MessageBox.Show("Failed to update student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == -1)
            {
                MessageBox.Show("Please select a student to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _adminService.DeleteStudentAccount(_selectedStudentId);
                    if (success)
                    {
                        MessageBox.Show("Student deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStudents();
                        ClearStudentSelection();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearStudentSelection()
        {
            _selectedStudentId = -1;
            txtEditName.Clear();
            txtEditEmail.Clear();
        }

        private void dgvSocieties_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSocieties.Rows[e.RowIndex];
                _selectedSocietyId = Convert.ToInt32(row.Cells["SocietyID"].Value);
                txtSocietyName.Text = row.Cells["Name"].Value?.ToString();
                txtSocietyDesc.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        private void btnCreateSociety_Click(object sender, EventArgs e)
        {
            string name = txtSocietyName.Text;
            string desc = txtSocietyDesc.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Society name is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = _adminService.CreateSociety(name, desc);
                if (success)
                {
                    MessageBox.Show("Society created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSocieties();
                    ClearSocietySelection();
                }
                else
                {
                    MessageBox.Show("Failed to create society.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating society: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApproveSociety_Click(object sender, EventArgs e)
        {
            ChangeSocietyStatus("Approved");
        }

        private void btnSuspendSociety_Click(object sender, EventArgs e)
        {
            ChangeSocietyStatus("Suspended");
        }

        private void ChangeSocietyStatus(string status)
        {
            if (_selectedSocietyId == -1)
            {
                MessageBox.Show("Please select a society first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = _adminService.ChangeSocietyStatus(_selectedSocietyId, status);
                if (success)
                {
                    MessageBox.Show($"Society {status.ToLower()} successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSocieties();
                }
                else
                {
                    MessageBox.Show($"Failed to {status.ToLower()} society.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating society status: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSociety_Click(object sender, EventArgs e)
        {
            if (_selectedSocietyId == -1)
            {
                MessageBox.Show("Please select a society to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this society?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = _adminService.DeleteSociety(_selectedSocietyId);
                    if (success)
                    {
                        MessageBox.Show("Society deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSocieties();
                        ClearSocietySelection();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete society.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting society: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearSocietySelection()
        {
            _selectedSocietyId = -1;
            txtSocietyName.Clear();
            txtSocietyDesc.Clear();
        }

        private void LoadActivityMonitor()
        {
            if (cmbActivityFilter.SelectedItem == null) return;

            string filter = cmbActivityFilter.SelectedItem.ToString();
            try
            {
                if (filter == "Events Overview")
                {
                    dgvActivityMonitor.DataSource = _adminService.GetAllGlobalEvents();
                }
                else if (filter == "Memberships Overview")
                {
                    dgvActivityMonitor.DataSource = _adminService.GetAllGlobalMemberships();
                }
                else if (filter == "Tasks Overview")
                {
                    dgvActivityMonitor.DataSource = _adminService.GetAllGlobalTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading activity monitor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbActivityFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadActivityMonitor();
        }

        private void btnRefreshMonitor_Click(object sender, EventArgs e)
        {
            LoadActivityMonitor();
        }

        private void LoadPendingEvents()
        {
            try
            {
                dgvPendingEvents.DataSource = _adminService.GetPendingGlobalEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending events: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApproveEvent_Click(object sender, EventArgs e)
        {
            ProcessEventSelection("Approved");
        }

        private void btnRejectEvent_Click(object sender, EventArgs e)
        {
            ProcessEventSelection("Rejected");
        }

        private void ProcessEventSelection(string status)
        {
            if (dgvPendingEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eventId = Convert.ToInt32(dgvPendingEvents.SelectedRows[0].Cells["EventID"].Value);

            try
            {
                bool success = _adminService.ProcessEventRequest(eventId, status);
                if (success)
                {
                    MessageBox.Show($"Event {status.ToLower()} successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingEvents();
                    LoadActivityMonitor();
                }
                else
                {
                    MessageBox.Show("Failed to process event.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing event: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(System.Data.DataTable dt, string defaultFileName)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = defaultFileName;
                dialog.Title = "Save Report As";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string csvContent = _reportService.GenerateCsvFromDataTable(dt);
                        File.WriteAllText(dialog.FileName, csvContent, System.Text.Encoding.UTF8);
                        MessageBox.Show($"Report saved successfully to:\n{dialog.FileName}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportAllStudents_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _adminService.GetAllStudents();
                ExportToCsv(dt, "All_Students_Report.csv");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportAllSocieties_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _adminService.GetAllSocieties();
                ExportToCsv(dt, "All_Societies_Report.csv");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching societies: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportAllEvents_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _adminService.GetAllGlobalEvents();
                ExportToCsv(dt, "All_Events_Report.csv");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching events: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
