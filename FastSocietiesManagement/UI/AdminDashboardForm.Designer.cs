namespace FastSocietiesManagement.UI
{
    partial class AdminDashboardForm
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
            lblDashboardTitle = new Label();
            lblManageStudents = new Label();
            dgvStudents = new DataGridView();
            lblEditName = new Label();
            txtEditName = new TextBox();
            lblEditEmail = new Label();
            txtEditEmail = new TextBox();
            btnUpdateStudent = new Button();
            btnDeleteStudent = new Button();
            lblManageSocieties = new Label();
            dgvSocieties = new DataGridView();
            lblSocietyName = new Label();
            txtSocietyName = new TextBox();
            lblSocietyDesc = new Label();
            txtSocietyDesc = new TextBox();
            btnCreateSociety = new Button();
            btnApproveSociety = new Button();
            btnSuspendSociety = new Button();
            btnDeleteSociety = new Button();
            lblGlobalActivity = new Label();
            lblActivityFilter = new Label();
            cmbActivityFilter = new ComboBox();
            btnRefreshMonitor = new Button();
            dgvActivityMonitor = new DataGridView();
            lblPendingEvents = new Label();
            dgvPendingEvents = new DataGridView();
            btnApproveEvent = new Button();
            btnRejectEvent = new Button();
            lblUniversityReports = new Label();
            btnExportAllStudents = new Button();
            btnExportAllSocieties = new Button();
            btnExportAllEvents = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocieties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvActivityMonitor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPendingEvents).BeginInit();
            SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDashboardTitle.Location = new Point(23, 23);
            lblDashboardTitle.Margin = new Padding(4, 0, 4, 0);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(200, 30);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Admin Dashboard";
            // 
            // lblManageStudents
            // 
            lblManageStudents.AutoSize = true;
            lblManageStudents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblManageStudents.ForeColor = Color.DarkSlateGray;
            lblManageStudents.Location = new Point(23, 81);
            lblManageStudents.Margin = new Padding(4, 0, 4, 0);
            lblManageStudents.Name = "lblManageStudents";
            lblManageStudents.Size = new Size(210, 21);
            lblManageStudents.TabIndex = 1;
            lblManageStudents.Text = "Manage Student Accounts";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(28, 115);
            dgvStudents.Margin = new Padding(4, 3, 4, 3);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(875, 231);
            dgvStudents.TabIndex = 2;
            // 
            // lblEditName
            // 
            lblEditName.AutoSize = true;
            lblEditName.Location = new Point(23, 369);
            lblEditName.Margin = new Padding(4, 0, 4, 0);
            lblEditName.Name = "lblEditName";
            lblEditName.Size = new Size(64, 15);
            lblEditName.TabIndex = 3;
            lblEditName.Text = "Full Name:";
            // 
            // txtEditName
            // 
            txtEditName.Location = new Point(97, 366);
            txtEditName.Margin = new Padding(4, 3, 4, 3);
            txtEditName.Name = "txtEditName";
            txtEditName.Size = new Size(233, 23);
            txtEditName.TabIndex = 4;
            // 
            // lblEditEmail
            // 
            lblEditEmail.AutoSize = true;
            lblEditEmail.Location = new Point(350, 369);
            lblEditEmail.Margin = new Padding(4, 0, 4, 0);
            lblEditEmail.Name = "lblEditEmail";
            lblEditEmail.Size = new Size(39, 15);
            lblEditEmail.TabIndex = 5;
            lblEditEmail.Text = "Email:";
            // 
            // txtEditEmail
            // 
            txtEditEmail.Location = new Point(398, 366);
            txtEditEmail.Margin = new Padding(4, 3, 4, 3);
            txtEditEmail.Name = "txtEditEmail";
            txtEditEmail.Size = new Size(233, 23);
            txtEditEmail.TabIndex = 6;
            // 
            // btnUpdateStudent
            // 
            btnUpdateStudent.BackColor = Color.FromArgb(255, 193, 7);
            btnUpdateStudent.FlatStyle = FlatStyle.Flat;
            btnUpdateStudent.ForeColor = Color.Black;
            btnUpdateStudent.Location = new Point(28, 415);
            btnUpdateStudent.Margin = new Padding(4, 3, 4, 3);
            btnUpdateStudent.Name = "btnUpdateStudent";
            btnUpdateStudent.Size = new Size(140, 35);
            btnUpdateStudent.TabIndex = 7;
            btnUpdateStudent.Text = "Update Student";
            btnUpdateStudent.UseVisualStyleBackColor = false;
            // 
            // btnDeleteStudent
            // 
            btnDeleteStudent.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteStudent.FlatStyle = FlatStyle.Flat;
            btnDeleteStudent.ForeColor = Color.White;
            btnDeleteStudent.Location = new Point(187, 415);
            btnDeleteStudent.Margin = new Padding(4, 3, 4, 3);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(140, 35);
            btnDeleteStudent.TabIndex = 8;
            btnDeleteStudent.Text = "Delete Student";
            btnDeleteStudent.UseVisualStyleBackColor = false;
            // 
            // lblManageSocieties
            // 
            lblManageSocieties.AutoSize = true;
            lblManageSocieties.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblManageSocieties.ForeColor = Color.DarkSlateGray;
            lblManageSocieties.Location = new Point(23, 473);
            lblManageSocieties.Margin = new Padding(4, 0, 4, 0);
            lblManageSocieties.Name = "lblManageSocieties";
            lblManageSocieties.Size = new Size(144, 21);
            lblManageSocieties.TabIndex = 9;
            lblManageSocieties.Text = "Manage Societies";
            // 
            // dgvSocieties
            // 
            dgvSocieties.AllowUserToAddRows = false;
            dgvSocieties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSocieties.BackgroundColor = Color.White;
            dgvSocieties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocieties.Location = new Point(28, 508);
            dgvSocieties.Margin = new Padding(4, 3, 4, 3);
            dgvSocieties.Name = "dgvSocieties";
            dgvSocieties.ReadOnly = true;
            dgvSocieties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSocieties.Size = new Size(875, 231);
            dgvSocieties.TabIndex = 10;
            // 
            // lblSocietyName
            // 
            lblSocietyName.AutoSize = true;
            lblSocietyName.Location = new Point(23, 762);
            lblSocietyName.Margin = new Padding(4, 0, 4, 0);
            lblSocietyName.Name = "lblSocietyName";
            lblSocietyName.Size = new Size(83, 15);
            lblSocietyName.TabIndex = 11;
            lblSocietyName.Text = "Society Name:";
            // 
            // txtSocietyName
            // 
            txtSocietyName.Location = new Point(119, 758);
            txtSocietyName.Margin = new Padding(4, 3, 4, 3);
            txtSocietyName.Name = "txtSocietyName";
            txtSocietyName.Size = new Size(209, 23);
            txtSocietyName.TabIndex = 12;
            // 
            // lblSocietyDesc
            // 
            lblSocietyDesc.AutoSize = true;
            lblSocietyDesc.Location = new Point(350, 762);
            lblSocietyDesc.Margin = new Padding(4, 0, 4, 0);
            lblSocietyDesc.Name = "lblSocietyDesc";
            lblSocietyDesc.Size = new Size(111, 15);
            lblSocietyDesc.TabIndex = 13;
            lblSocietyDesc.Text = "Society Description:";
            // 
            // txtSocietyDesc
            // 
            txtSocietyDesc.Location = new Point(475, 758);
            txtSocietyDesc.Margin = new Padding(4, 3, 4, 3);
            txtSocietyDesc.Multiline = true;
            txtSocietyDesc.Name = "txtSocietyDesc";
            txtSocietyDesc.Size = new Size(428, 46);
            txtSocietyDesc.TabIndex = 14;
            // 
            // btnCreateSociety
            // 
            btnCreateSociety.BackColor = Color.FromArgb(0, 120, 215);
            btnCreateSociety.FlatStyle = FlatStyle.Flat;
            btnCreateSociety.ForeColor = Color.White;
            btnCreateSociety.Location = new Point(28, 819);
            btnCreateSociety.Margin = new Padding(4, 3, 4, 3);
            btnCreateSociety.Name = "btnCreateSociety";
            btnCreateSociety.Size = new Size(140, 35);
            btnCreateSociety.TabIndex = 15;
            btnCreateSociety.Text = "Create Society";
            btnCreateSociety.UseVisualStyleBackColor = false;
            // 
            // btnApproveSociety
            // 
            btnApproveSociety.BackColor = Color.FromArgb(40, 167, 69);
            btnApproveSociety.FlatStyle = FlatStyle.Flat;
            btnApproveSociety.ForeColor = Color.White;
            btnApproveSociety.Location = new Point(187, 819);
            btnApproveSociety.Margin = new Padding(4, 3, 4, 3);
            btnApproveSociety.Name = "btnApproveSociety";
            btnApproveSociety.Size = new Size(140, 35);
            btnApproveSociety.TabIndex = 16;
            btnApproveSociety.Text = "Approve";
            btnApproveSociety.UseVisualStyleBackColor = false;
            // 
            // btnSuspendSociety
            // 
            btnSuspendSociety.BackColor = Color.FromArgb(253, 126, 20);
            btnSuspendSociety.FlatStyle = FlatStyle.Flat;
            btnSuspendSociety.ForeColor = Color.White;
            btnSuspendSociety.Location = new Point(345, 819);
            btnSuspendSociety.Margin = new Padding(4, 3, 4, 3);
            btnSuspendSociety.Name = "btnSuspendSociety";
            btnSuspendSociety.Size = new Size(140, 35);
            btnSuspendSociety.TabIndex = 17;
            btnSuspendSociety.Text = "Suspend";
            btnSuspendSociety.UseVisualStyleBackColor = false;
            // 
            // btnDeleteSociety
            // 
            btnDeleteSociety.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteSociety.FlatStyle = FlatStyle.Flat;
            btnDeleteSociety.ForeColor = Color.White;
            btnDeleteSociety.Location = new Point(504, 819);
            btnDeleteSociety.Margin = new Padding(4, 3, 4, 3);
            btnDeleteSociety.Name = "btnDeleteSociety";
            btnDeleteSociety.Size = new Size(140, 35);
            btnDeleteSociety.TabIndex = 18;
            btnDeleteSociety.Text = "Delete";
            btnDeleteSociety.UseVisualStyleBackColor = false;
            // 
            // 
            // lblPendingEvents
            // 
            lblPendingEvents.AutoSize = true;
            lblPendingEvents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPendingEvents.ForeColor = Color.DarkSlateGray;
            lblPendingEvents.Location = new Point(23, 870);
            lblPendingEvents.Margin = new Padding(4, 0, 4, 0);
            lblPendingEvents.Name = "lblPendingEvents";
            lblPendingEvents.Size = new Size(199, 21);
            lblPendingEvents.TabIndex = 24;
            lblPendingEvents.Text = "Pending Event Approvals";
            // 
            // dgvPendingEvents
            // 
            dgvPendingEvents.AllowUserToAddRows = false;
            dgvPendingEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendingEvents.BackgroundColor = Color.White;
            dgvPendingEvents.BorderStyle = BorderStyle.FixedSingle;
            dgvPendingEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingEvents.Location = new Point(28, 900);
            dgvPendingEvents.Margin = new Padding(4, 3, 4, 3);
            dgvPendingEvents.Name = "dgvPendingEvents";
            dgvPendingEvents.ReadOnly = true;
            dgvPendingEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPendingEvents.Size = new Size(875, 150);
            dgvPendingEvents.TabIndex = 25;
            // 
            // btnApproveEvent
            // 
            btnApproveEvent.BackColor = Color.FromArgb(40, 167, 69);
            btnApproveEvent.FlatStyle = FlatStyle.Flat;
            btnApproveEvent.ForeColor = Color.White;
            btnApproveEvent.Location = new Point(28, 1060);
            btnApproveEvent.Margin = new Padding(4, 3, 4, 3);
            btnApproveEvent.Name = "btnApproveEvent";
            btnApproveEvent.Size = new Size(140, 35);
            btnApproveEvent.TabIndex = 26;
            btnApproveEvent.Text = "Approve Event";
            btnApproveEvent.UseVisualStyleBackColor = false;
            // 
            // btnRejectEvent
            // 
            btnRejectEvent.BackColor = Color.FromArgb(220, 53, 69);
            btnRejectEvent.FlatStyle = FlatStyle.Flat;
            btnRejectEvent.ForeColor = Color.White;
            btnRejectEvent.Location = new Point(187, 1060);
            btnRejectEvent.Margin = new Padding(4, 3, 4, 3);
            btnRejectEvent.Name = "btnRejectEvent";
            btnRejectEvent.Size = new Size(140, 35);
            btnRejectEvent.TabIndex = 27;
            btnRejectEvent.Text = "Reject Event";
            btnRejectEvent.UseVisualStyleBackColor = false;
            // 
            // lblGlobalActivity
            // 
            lblGlobalActivity.AutoSize = true;
            lblGlobalActivity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGlobalActivity.ForeColor = Color.DarkSlateGray;
            lblGlobalActivity.Location = new Point(23, 1117);
            lblGlobalActivity.Margin = new Padding(4, 0, 4, 0);
            lblGlobalActivity.Name = "lblGlobalActivity";
            lblGlobalActivity.Size = new Size(189, 21);
            lblGlobalActivity.TabIndex = 19;
            lblGlobalActivity.Text = "Global Activity Monitor";
            // 
            // lblActivityFilter
            // 
            lblActivityFilter.AutoSize = true;
            lblActivityFilter.Location = new Point(23, 1152);
            lblActivityFilter.Margin = new Padding(4, 0, 4, 0);
            lblActivityFilter.Name = "lblActivityFilter";
            lblActivityFilter.Size = new Size(36, 15);
            lblActivityFilter.TabIndex = 20;
            lblActivityFilter.Text = "Filter:";
            // 
            // cmbActivityFilter
            // 
            cmbActivityFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActivityFilter.FormattingEnabled = true;
            cmbActivityFilter.Items.AddRange(new object[] { "Events Overview", "Memberships Overview", "Tasks Overview" });
            cmbActivityFilter.Location = new Point(70, 1148);
            cmbActivityFilter.Margin = new Padding(4, 3, 4, 3);
            cmbActivityFilter.Name = "cmbActivityFilter";
            cmbActivityFilter.Size = new Size(233, 23);
            cmbActivityFilter.TabIndex = 21;
            // 
            // btnRefreshMonitor
            // 
            btnRefreshMonitor.BackColor = Color.FromArgb(23, 162, 184);
            btnRefreshMonitor.FlatStyle = FlatStyle.Flat;
            btnRefreshMonitor.ForeColor = Color.White;
            btnRefreshMonitor.Location = new Point(327, 1146);
            btnRefreshMonitor.Margin = new Padding(4, 3, 4, 3);
            btnRefreshMonitor.Name = "btnRefreshMonitor";
            btnRefreshMonitor.Size = new Size(117, 29);
            btnRefreshMonitor.TabIndex = 22;
            btnRefreshMonitor.Text = "Refresh View";
            btnRefreshMonitor.UseVisualStyleBackColor = false;
            // 
            // dgvActivityMonitor
            // 
            dgvActivityMonitor.AllowUserToAddRows = false;
            dgvActivityMonitor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivityMonitor.BackgroundColor = Color.White;
            dgvActivityMonitor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivityMonitor.Location = new Point(28, 1186);
            dgvActivityMonitor.Margin = new Padding(4, 3, 4, 3);
            dgvActivityMonitor.Name = "dgvActivityMonitor";
            dgvActivityMonitor.ReadOnly = true;
            dgvActivityMonitor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivityMonitor.Size = new Size(875, 231);
            dgvActivityMonitor.TabIndex = 23;
            // 
            // lblUniversityReports
            // 
            lblUniversityReports.AutoSize = true;
            lblUniversityReports.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUniversityReports.ForeColor = Color.DarkSlateGray;
            lblUniversityReports.Location = new Point(23, 1437);
            lblUniversityReports.Margin = new Padding(4, 0, 4, 0);
            lblUniversityReports.Name = "lblUniversityReports";
            lblUniversityReports.Size = new Size(209, 21);
            lblUniversityReports.TabIndex = 28;
            lblUniversityReports.Text = "University-Wide Reports";
            // 
            // btnExportAllStudents
            // 
            btnExportAllStudents.BackColor = Color.FromArgb(108, 117, 125);
            btnExportAllStudents.FlatStyle = FlatStyle.Flat;
            btnExportAllStudents.ForeColor = Color.White;
            btnExportAllStudents.Location = new Point(28, 1475);
            btnExportAllStudents.Margin = new Padding(4, 3, 4, 3);
            btnExportAllStudents.Name = "btnExportAllStudents";
            btnExportAllStudents.Size = new Size(200, 35);
            btnExportAllStudents.TabIndex = 29;
            btnExportAllStudents.Text = "Export All Students (CSV)";
            btnExportAllStudents.UseVisualStyleBackColor = false;
            // 
            // btnExportAllSocieties
            // 
            btnExportAllSocieties.BackColor = Color.FromArgb(108, 117, 125);
            btnExportAllSocieties.FlatStyle = FlatStyle.Flat;
            btnExportAllSocieties.ForeColor = Color.White;
            btnExportAllSocieties.Location = new Point(247, 1475);
            btnExportAllSocieties.Margin = new Padding(4, 3, 4, 3);
            btnExportAllSocieties.Name = "btnExportAllSocieties";
            btnExportAllSocieties.Size = new Size(200, 35);
            btnExportAllSocieties.TabIndex = 30;
            btnExportAllSocieties.Text = "Export All Societies (CSV)";
            btnExportAllSocieties.UseVisualStyleBackColor = false;
            // 
            // btnExportAllEvents
            // 
            btnExportAllEvents.BackColor = Color.FromArgb(108, 117, 125);
            btnExportAllEvents.FlatStyle = FlatStyle.Flat;
            btnExportAllEvents.ForeColor = Color.White;
            btnExportAllEvents.Location = new Point(466, 1475);
            btnExportAllEvents.Margin = new Padding(4, 3, 4, 3);
            btnExportAllEvents.Name = "btnExportAllEvents";
            btnExportAllEvents.Size = new Size(200, 35);
            btnExportAllEvents.TabIndex = 31;
            btnExportAllEvents.Text = "Export All Events (CSV)";
            btnExportAllEvents.UseVisualStyleBackColor = false;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(933, 1540);
            Controls.Add(btnExportAllEvents);
            Controls.Add(btnExportAllSocieties);
            Controls.Add(btnExportAllStudents);
            Controls.Add(lblUniversityReports);
            Controls.Add(dgvActivityMonitor);
            Controls.Add(btnRefreshMonitor);
            Controls.Add(cmbActivityFilter);
            Controls.Add(lblActivityFilter);
            Controls.Add(lblGlobalActivity);
            Controls.Add(btnRejectEvent);
            Controls.Add(btnApproveEvent);
            Controls.Add(dgvPendingEvents);
            Controls.Add(lblPendingEvents);
            Controls.Add(btnDeleteSociety);
            Controls.Add(btnSuspendSociety);
            Controls.Add(btnApproveSociety);
            Controls.Add(btnCreateSociety);
            Controls.Add(txtSocietyDesc);
            Controls.Add(lblSocietyDesc);
            Controls.Add(txtSocietyName);
            Controls.Add(lblSocietyName);
            Controls.Add(dgvSocieties);
            Controls.Add(lblManageSocieties);
            Controls.Add(btnDeleteStudent);
            Controls.Add(btnUpdateStudent);
            Controls.Add(txtEditEmail);
            Controls.Add(lblEditEmail);
            Controls.Add(txtEditName);
            Controls.Add(lblEditName);
            Controls.Add(dgvStudents);
            Controls.Add(lblManageStudents);
            Controls.Add(lblDashboardTitle);
            Margin = new Padding(4, 3, 4, 3);
            Name = "AdminDashboardForm";
            Text = "AdminDashboardForm";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocieties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvActivityMonitor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPendingEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblManageStudents;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblEditName;
        private System.Windows.Forms.TextBox txtEditName;
        private System.Windows.Forms.Label lblEditEmail;
        private System.Windows.Forms.TextBox txtEditEmail;
        private System.Windows.Forms.Button btnUpdateStudent;
        private System.Windows.Forms.Button btnDeleteStudent;
        private System.Windows.Forms.Label lblManageSocieties;
        private System.Windows.Forms.DataGridView dgvSocieties;
        private System.Windows.Forms.Label lblSocietyName;
        private System.Windows.Forms.TextBox txtSocietyName;
        private System.Windows.Forms.Label lblSocietyDesc;
        private System.Windows.Forms.TextBox txtSocietyDesc;
        private System.Windows.Forms.Button btnCreateSociety;
        private System.Windows.Forms.Button btnApproveSociety;
        private System.Windows.Forms.Button btnSuspendSociety;
        private System.Windows.Forms.Button btnDeleteSociety;
        private System.Windows.Forms.Label lblGlobalActivity;
        private System.Windows.Forms.Label lblActivityFilter;
        private System.Windows.Forms.ComboBox cmbActivityFilter;
        private System.Windows.Forms.DataGridView dgvActivityMonitor;
        private System.Windows.Forms.Button btnRefreshMonitor;
        private System.Windows.Forms.Label lblPendingEvents;
        private System.Windows.Forms.DataGridView dgvPendingEvents;
        private System.Windows.Forms.Button btnApproveEvent;
        private System.Windows.Forms.Button btnRejectEvent;
        private System.Windows.Forms.Label lblUniversityReports;
        private System.Windows.Forms.Button btnExportAllStudents;
        private System.Windows.Forms.Button btnExportAllSocieties;
        private System.Windows.Forms.Button btnExportAllEvents;
    }
}