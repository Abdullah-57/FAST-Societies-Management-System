namespace FastSocietiesManagement.UI
{
    partial class SocietyHeadDashboardForm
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
            lblDashboardTitle = new System.Windows.Forms.Label();
            lblProfileSection = new System.Windows.Forms.Label();
            lblSocietyName = new System.Windows.Forms.Label();
            txtSocietyName = new System.Windows.Forms.TextBox();
            lblSocietyDescription = new System.Windows.Forms.Label();
            txtSocietyDescription = new System.Windows.Forms.TextBox();
            lblApprovalStatus = new System.Windows.Forms.Label();
            btnSaveProfile = new System.Windows.Forms.Button();
            lblPendingRequests = new System.Windows.Forms.Label();
            dgvPendingRequests = new System.Windows.Forms.DataGridView();
            btnApprove = new System.Windows.Forms.Button();
            btnReject = new System.Windows.Forms.Button();
            lblActiveMembers = new System.Windows.Forms.Label();
            dgvActiveMembers = new System.Windows.Forms.DataGridView();
            btnRemoveMember = new System.Windows.Forms.Button();
            lblManageEvents = new System.Windows.Forms.Label();
            lblEventTitle = new System.Windows.Forms.Label();
            txtEventTitle = new System.Windows.Forms.TextBox();
            lblEventDescription = new System.Windows.Forms.Label();
            txtEventDescription = new System.Windows.Forms.TextBox();
            lblEventDate = new System.Windows.Forms.Label();
            dtpEventDate = new System.Windows.Forms.DateTimePicker();
            btnCreateEvent = new System.Windows.Forms.Button();
            btnUpdateEvent = new System.Windows.Forms.Button();
            btnCancelEvent = new System.Windows.Forms.Button();
            dgvSocietyEvents = new System.Windows.Forms.DataGridView();

            // Task Management Controls
            lblAssignTasks = new System.Windows.Forms.Label();
            lblSelectMember = new System.Windows.Forms.Label();
            cmbActiveMembers = new System.Windows.Forms.ComboBox();
            lblTaskDescription = new System.Windows.Forms.Label();
            txtTaskDescription = new System.Windows.Forms.TextBox();
            btnAssignTask = new System.Windows.Forms.Button();
            dgvSocietyTasks = new System.Windows.Forms.DataGridView();

            // Reporting Controls
            lblReporting = new System.Windows.Forms.Label();
            btnExportMembers = new System.Windows.Forms.Button();
            btnExportEvents = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)dgvPendingRequests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvActiveMembers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocietyEvents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocietyTasks).BeginInit();
            SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblDashboardTitle.Location = new System.Drawing.Point(18, 15);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new System.Drawing.Size(268, 30);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Society Head Dashboard";
            // 
            // lblProfileSection
            // 
            lblProfileSection.AutoSize = true;
            lblProfileSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblProfileSection.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblProfileSection.Location = new System.Drawing.Point(18, 65);
            lblProfileSection.Name = "lblProfileSection";
            lblProfileSection.Size = new System.Drawing.Size(149, 21);
            lblProfileSection.TabIndex = 1;
            lblProfileSection.Text = "My Society Profile";
            // 
            // lblSocietyName
            // 
            lblSocietyName.AutoSize = true;
            lblSocietyName.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblSocietyName.Location = new System.Drawing.Point(18, 105);
            lblSocietyName.Name = "lblSocietyName";
            lblSocietyName.Size = new System.Drawing.Size(91, 17);
            lblSocietyName.TabIndex = 2;
            lblSocietyName.Text = "Society Name:";
            // 
            // txtSocietyName
            // 
            txtSocietyName.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSocietyName.Location = new System.Drawing.Point(18, 125);
            txtSocietyName.Name = "txtSocietyName";
            txtSocietyName.Size = new System.Drawing.Size(400, 25);
            txtSocietyName.TabIndex = 3;
            // 
            // lblSocietyDescription
            // 
            lblSocietyDescription.AutoSize = true;
            lblSocietyDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblSocietyDescription.Location = new System.Drawing.Point(18, 165);
            lblSocietyDescription.Name = "lblSocietyDescription";
            lblSocietyDescription.Size = new System.Drawing.Size(122, 17);
            lblSocietyDescription.TabIndex = 4;
            lblSocietyDescription.Text = "Society Description:";
            // 
            // txtSocietyDescription
            // 
            txtSocietyDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSocietyDescription.Location = new System.Drawing.Point(18, 185);
            txtSocietyDescription.Multiline = true;
            txtSocietyDescription.Name = "txtSocietyDescription";
            txtSocietyDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtSocietyDescription.Size = new System.Drawing.Size(650, 100);
            txtSocietyDescription.TabIndex = 5;
            // 
            // lblApprovalStatus
            // 
            lblApprovalStatus.AutoSize = true;
            lblApprovalStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            lblApprovalStatus.ForeColor = System.Drawing.Color.DarkGray;
            lblApprovalStatus.Location = new System.Drawing.Point(18, 295);
            lblApprovalStatus.Name = "lblApprovalStatus";
            lblApprovalStatus.Size = new System.Drawing.Size(175, 19);
            lblApprovalStatus.TabIndex = 6;
            lblApprovalStatus.Text = "Approval Status: Unknown";
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnSaveProfile.FlatAppearance.BorderSize = 0;
            btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveProfile.ForeColor = System.Drawing.Color.White;
            btnSaveProfile.Location = new System.Drawing.Point(18, 330);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new System.Drawing.Size(150, 35);
            btnSaveProfile.TabIndex = 7;
            btnSaveProfile.Text = "Save Profile";
            btnSaveProfile.UseVisualStyleBackColor = false;
            // 
            // lblPendingRequests
            // 
            lblPendingRequests.AutoSize = true;
            lblPendingRequests.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblPendingRequests.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblPendingRequests.Location = new System.Drawing.Point(18, 390);
            lblPendingRequests.Name = "lblPendingRequests";
            lblPendingRequests.Size = new System.Drawing.Size(246, 21);
            lblPendingRequests.TabIndex = 8;
            lblPendingRequests.Text = "Pending Membership Requests";
            // 
            // dgvPendingRequests
            // 
            dgvPendingRequests.AllowUserToAddRows = false;
            dgvPendingRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendingRequests.BackgroundColor = System.Drawing.Color.White;
            dgvPendingRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvPendingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingRequests.Location = new System.Drawing.Point(18, 420);
            dgvPendingRequests.Name = "dgvPendingRequests";
            dgvPendingRequests.ReadOnly = true;
            dgvPendingRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPendingRequests.Size = new System.Drawing.Size(650, 150);
            dgvPendingRequests.TabIndex = 9;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnApprove.ForeColor = System.Drawing.Color.White;
            btnApprove.Location = new System.Drawing.Point(18, 580);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new System.Drawing.Size(150, 35);
            btnApprove.TabIndex = 10;
            btnApprove.Text = "Approve Request";
            btnApprove.UseVisualStyleBackColor = false;
            // 
            // btnReject
            // 
            btnReject.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnReject.FlatAppearance.BorderSize = 0;
            btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReject.ForeColor = System.Drawing.Color.White;
            btnReject.Location = new System.Drawing.Point(185, 580);
            btnReject.Name = "btnReject";
            btnReject.Size = new System.Drawing.Size(150, 35);
            btnReject.TabIndex = 11;
            btnReject.Text = "Reject Request";
            btnReject.UseVisualStyleBackColor = false;
            // 
            // lblActiveMembers
            // 
            lblActiveMembers.AutoSize = true;
            lblActiveMembers.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblActiveMembers.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblActiveMembers.Location = new System.Drawing.Point(18, 640);
            lblActiveMembers.Name = "lblActiveMembers";
            lblActiveMembers.Size = new System.Drawing.Size(193, 21);
            lblActiveMembers.TabIndex = 12;
            lblActiveMembers.Text = "Active Society Members";
            // 
            // dgvActiveMembers
            // 
            dgvActiveMembers.AllowUserToAddRows = false;
            dgvActiveMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvActiveMembers.BackgroundColor = System.Drawing.Color.White;
            dgvActiveMembers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvActiveMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActiveMembers.Location = new System.Drawing.Point(18, 670);
            dgvActiveMembers.Name = "dgvActiveMembers";
            dgvActiveMembers.ReadOnly = true;
            dgvActiveMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvActiveMembers.Size = new System.Drawing.Size(650, 150);
            dgvActiveMembers.TabIndex = 13;
            // 
            // btnRemoveMember
            // 
            btnRemoveMember.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnRemoveMember.FlatAppearance.BorderSize = 0;
            btnRemoveMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRemoveMember.ForeColor = System.Drawing.Color.White;
            btnRemoveMember.Location = new System.Drawing.Point(18, 830);
            btnRemoveMember.Name = "btnRemoveMember";
            btnRemoveMember.Size = new System.Drawing.Size(150, 35);
            btnRemoveMember.TabIndex = 14;
            btnRemoveMember.Text = "Revoke Membership";
            btnRemoveMember.UseVisualStyleBackColor = false;
            // 
            // lblManageEvents
            // 
            lblManageEvents.AutoSize = true;
            lblManageEvents.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblManageEvents.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblManageEvents.Location = new System.Drawing.Point(18, 890);
            lblManageEvents.Name = "lblManageEvents";
            lblManageEvents.Size = new System.Drawing.Size(186, 21);
            lblManageEvents.TabIndex = 15;
            lblManageEvents.Text = "Manage Society Events";
            // 
            // lblEventTitle
            // 
            lblEventTitle.AutoSize = true;
            lblEventTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblEventTitle.Location = new System.Drawing.Point(18, 925);
            lblEventTitle.Name = "lblEventTitle";
            lblEventTitle.Size = new System.Drawing.Size(70, 17);
            lblEventTitle.TabIndex = 16;
            lblEventTitle.Text = "Event Title:";
            // 
            // txtEventTitle
            // 
            txtEventTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtEventTitle.Location = new System.Drawing.Point(18, 945);
            txtEventTitle.Name = "txtEventTitle";
            txtEventTitle.Size = new System.Drawing.Size(400, 25);
            txtEventTitle.TabIndex = 17;
            // 
            // lblEventDescription
            // 
            lblEventDescription.AutoSize = true;
            lblEventDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblEventDescription.Location = new System.Drawing.Point(18, 980);
            lblEventDescription.Name = "lblEventDescription";
            lblEventDescription.Size = new System.Drawing.Size(112, 17);
            lblEventDescription.TabIndex = 18;
            lblEventDescription.Text = "Event Description:";
            // 
            // txtEventDescription
            // 
            txtEventDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtEventDescription.Location = new System.Drawing.Point(18, 1000);
            txtEventDescription.Multiline = true;
            txtEventDescription.Name = "txtEventDescription";
            txtEventDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtEventDescription.Size = new System.Drawing.Size(650, 70);
            txtEventDescription.TabIndex = 19;
            // 
            // lblEventDate
            // 
            lblEventDate.AutoSize = true;
            lblEventDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblEventDate.Location = new System.Drawing.Point(18, 1080);
            lblEventDate.Name = "lblEventDate";
            lblEventDate.Size = new System.Drawing.Size(73, 17);
            lblEventDate.TabIndex = 20;
            lblEventDate.Text = "Event Date:";
            // 
            // dtpEventDate
            // 
            dtpEventDate.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpEventDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            dtpEventDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpEventDate.Location = new System.Drawing.Point(18, 1100);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new System.Drawing.Size(250, 25);
            dtpEventDate.TabIndex = 21;
            // 
            // btnCreateEvent
            // 
            btnCreateEvent.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnCreateEvent.FlatAppearance.BorderSize = 0;
            btnCreateEvent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCreateEvent.ForeColor = System.Drawing.Color.White;
            btnCreateEvent.Location = new System.Drawing.Point(18, 1140);
            btnCreateEvent.Name = "btnCreateEvent";
            btnCreateEvent.Size = new System.Drawing.Size(120, 35);
            btnCreateEvent.TabIndex = 22;
            btnCreateEvent.Text = "Create Event";
            btnCreateEvent.UseVisualStyleBackColor = false;
            // 
            // btnUpdateEvent
            // 
            btnUpdateEvent.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            btnUpdateEvent.FlatAppearance.BorderSize = 0;
            btnUpdateEvent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdateEvent.ForeColor = System.Drawing.Color.Black;
            btnUpdateEvent.Location = new System.Drawing.Point(150, 1140);
            btnUpdateEvent.Name = "btnUpdateEvent";
            btnUpdateEvent.Size = new System.Drawing.Size(120, 35);
            btnUpdateEvent.TabIndex = 23;
            btnUpdateEvent.Text = "Update Event";
            btnUpdateEvent.UseVisualStyleBackColor = false;
            // 
            // btnCancelEvent
            // 
            btnCancelEvent.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnCancelEvent.FlatAppearance.BorderSize = 0;
            btnCancelEvent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelEvent.ForeColor = System.Drawing.Color.White;
            btnCancelEvent.Location = new System.Drawing.Point(282, 1140);
            btnCancelEvent.Name = "btnCancelEvent";
            btnCancelEvent.Size = new System.Drawing.Size(120, 35);
            btnCancelEvent.TabIndex = 24;
            btnCancelEvent.Text = "Cancel Event";
            btnCancelEvent.UseVisualStyleBackColor = false;
            // 
            // dgvSocietyEvents
            // 
            dgvSocietyEvents.AllowUserToAddRows = false;
            dgvSocietyEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSocietyEvents.BackgroundColor = System.Drawing.Color.White;
            dgvSocietyEvents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvSocietyEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocietyEvents.Location = new System.Drawing.Point(18, 1190);
            dgvSocietyEvents.Name = "dgvSocietyEvents";
            dgvSocietyEvents.ReadOnly = true;
            dgvSocietyEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSocietyEvents.Size = new System.Drawing.Size(650, 150);
            dgvSocietyEvents.TabIndex = 25;

            // 
            // lblAssignTasks
            // 
            lblAssignTasks.AutoSize = true;
            lblAssignTasks.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblAssignTasks.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblAssignTasks.Location = new System.Drawing.Point(18, 1370);
            lblAssignTasks.Name = "lblAssignTasks";
            lblAssignTasks.Size = new System.Drawing.Size(104, 21);
            lblAssignTasks.TabIndex = 26;
            lblAssignTasks.Text = "Assign Tasks";

            // 
            // lblSelectMember
            // 
            lblSelectMember.AutoSize = true;
            lblSelectMember.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblSelectMember.Location = new System.Drawing.Point(18, 1405);
            lblSelectMember.Name = "lblSelectMember";
            lblSelectMember.Size = new System.Drawing.Size(99, 17);
            lblSelectMember.TabIndex = 27;
            lblSelectMember.Text = "Select Member:";

            // 
            // cmbActiveMembers
            // 
            cmbActiveMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbActiveMembers.Font = new System.Drawing.Font("Segoe UI", 10F);
            cmbActiveMembers.FormattingEnabled = true;
            cmbActiveMembers.Location = new System.Drawing.Point(18, 1425);
            cmbActiveMembers.Name = "cmbActiveMembers";
            cmbActiveMembers.Size = new System.Drawing.Size(300, 25);
            cmbActiveMembers.TabIndex = 28;

            // 
            // lblTaskDescription
            // 
            lblTaskDescription.AutoSize = true;
            lblTaskDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblTaskDescription.Location = new System.Drawing.Point(18, 1465);
            lblTaskDescription.Name = "lblTaskDescription";
            lblTaskDescription.Size = new System.Drawing.Size(105, 17);
            lblTaskDescription.TabIndex = 29;
            lblTaskDescription.Text = "Task Description:";

            // 
            // txtTaskDescription
            // 
            txtTaskDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtTaskDescription.Location = new System.Drawing.Point(18, 1485);
            txtTaskDescription.Multiline = true;
            txtTaskDescription.Name = "txtTaskDescription";
            txtTaskDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtTaskDescription.Size = new System.Drawing.Size(650, 70);
            txtTaskDescription.TabIndex = 30;

            // 
            // btnAssignTask
            // 
            btnAssignTask.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnAssignTask.FlatAppearance.BorderSize = 0;
            btnAssignTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAssignTask.ForeColor = System.Drawing.Color.White;
            btnAssignTask.Location = new System.Drawing.Point(18, 1565);
            btnAssignTask.Name = "btnAssignTask";
            btnAssignTask.Size = new System.Drawing.Size(120, 35);
            btnAssignTask.TabIndex = 31;
            btnAssignTask.Text = "Assign Task";
            btnAssignTask.UseVisualStyleBackColor = false;

            // 
            // dgvSocietyTasks
            // 
            dgvSocietyTasks.AllowUserToAddRows = false;
            dgvSocietyTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSocietyTasks.BackgroundColor = System.Drawing.Color.White;
            dgvSocietyTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvSocietyTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocietyTasks.Location = new System.Drawing.Point(18, 1615);
            dgvSocietyTasks.Name = "dgvSocietyTasks";
            dgvSocietyTasks.ReadOnly = true;
            dgvSocietyTasks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSocietyTasks.Size = new System.Drawing.Size(650, 150);
            dgvSocietyTasks.TabIndex = 32;

            // 
            // lblReporting
            // 
            lblReporting.AutoSize = true;
            lblReporting.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblReporting.ForeColor = System.Drawing.Color.DarkSlateGray;
            lblReporting.Location = new System.Drawing.Point(18, 1785);
            lblReporting.Name = "lblReporting";
            lblReporting.Size = new System.Drawing.Size(142, 21);
            lblReporting.TabIndex = 33;
            lblReporting.Text = "Generate Reports";

            // 
            // btnExportMembers
            // 
            btnExportMembers.BackColor = System.Drawing.Color.FromArgb(23, 162, 184); // #17A2B8
            btnExportMembers.FlatAppearance.BorderSize = 0;
            btnExportMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportMembers.ForeColor = System.Drawing.Color.White;
            btnExportMembers.Location = new System.Drawing.Point(18, 1815);
            btnExportMembers.Name = "btnExportMembers";
            btnExportMembers.Size = new System.Drawing.Size(250, 40);
            btnExportMembers.TabIndex = 34;
            btnExportMembers.Text = "Export Active Members (CSV)";
            btnExportMembers.UseVisualStyleBackColor = false;

            // 
            // btnExportEvents
            // 
            btnExportEvents.BackColor = System.Drawing.Color.FromArgb(23, 162, 184); // #17A2B8
            btnExportEvents.FlatAppearance.BorderSize = 0;
            btnExportEvents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExportEvents.ForeColor = System.Drawing.Color.White;
            btnExportEvents.Location = new System.Drawing.Point(280, 1815);
            btnExportEvents.Name = "btnExportEvents";
            btnExportEvents.Size = new System.Drawing.Size(250, 40);
            btnExportEvents.TabIndex = 35;
            btnExportEvents.Text = "Export Society Events (CSV)";
            btnExportEvents.UseVisualStyleBackColor = false;

            // 
            // SocietyHeadDashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = System.Drawing.Color.WhiteSmoke;
            ClientSize = new System.Drawing.Size(700, 1900); // Expanded from 1800 to fit new controls

            // Add Reporting Controls
            Controls.Add(btnExportEvents);
            Controls.Add(btnExportMembers);
            Controls.Add(lblReporting);

            // Add Task Assignment Controls
            Controls.Add(dgvSocietyTasks);
            Controls.Add(btnAssignTask);
            Controls.Add(txtTaskDescription);
            Controls.Add(lblTaskDescription);
            Controls.Add(cmbActiveMembers);
            Controls.Add(lblSelectMember);
            Controls.Add(lblAssignTasks);

            // Add existing controls
            Controls.Add(dgvSocietyEvents);
            Controls.Add(btnCancelEvent);
            Controls.Add(btnUpdateEvent);
            Controls.Add(btnCreateEvent);
            Controls.Add(dtpEventDate);
            Controls.Add(lblEventDate);
            Controls.Add(txtEventDescription);
            Controls.Add(lblEventDescription);
            Controls.Add(txtEventTitle);
            Controls.Add(lblEventTitle);
            Controls.Add(lblManageEvents);
            Controls.Add(btnRemoveMember);
            Controls.Add(dgvActiveMembers);
            Controls.Add(lblActiveMembers);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(dgvPendingRequests);
            Controls.Add(lblPendingRequests);
            Controls.Add(btnSaveProfile);
            Controls.Add(lblApprovalStatus);
            Controls.Add(txtSocietyDescription);
            Controls.Add(lblSocietyDescription);
            Controls.Add(txtSocietyName);
            Controls.Add(lblSocietyName);
            Controls.Add(lblProfileSection);
            Controls.Add(lblDashboardTitle);
            Name = "SocietyHeadDashboardForm";
            Text = "Society Head Dashboard";
            ((System.ComponentModel.ISupportInitialize)dgvPendingRequests).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvActiveMembers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocietyEvents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSocietyTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblProfileSection;
        private System.Windows.Forms.Label lblSocietyName;
        private System.Windows.Forms.TextBox txtSocietyName;
        private System.Windows.Forms.Label lblSocietyDescription;
        private System.Windows.Forms.TextBox txtSocietyDescription;
        private System.Windows.Forms.Label lblApprovalStatus;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.DataGridView dgvPendingRequests;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Label lblActiveMembers;
        private System.Windows.Forms.DataGridView dgvActiveMembers;
        private System.Windows.Forms.Button btnRemoveMember;
        private System.Windows.Forms.Label lblManageEvents;
        private System.Windows.Forms.Label lblEventTitle;
        private System.Windows.Forms.TextBox txtEventTitle;
        private System.Windows.Forms.Label lblEventDescription;
        private System.Windows.Forms.TextBox txtEventDescription;
        private System.Windows.Forms.Label lblEventDate;
        private System.Windows.Forms.DateTimePicker dtpEventDate;
        private System.Windows.Forms.Button btnCreateEvent;
        private System.Windows.Forms.Button btnUpdateEvent;
        private System.Windows.Forms.Button btnCancelEvent;
        private System.Windows.Forms.DataGridView dgvSocietyEvents;

        // Assign Tasks variables
        private System.Windows.Forms.Label lblAssignTasks;
        private System.Windows.Forms.Label lblSelectMember;
        private System.Windows.Forms.ComboBox cmbActiveMembers;
        private System.Windows.Forms.Label lblTaskDescription;
        private System.Windows.Forms.TextBox txtTaskDescription;
        private System.Windows.Forms.Button btnAssignTask;
        private System.Windows.Forms.DataGridView dgvSocietyTasks;

        // Reporting variables
        private System.Windows.Forms.Label lblReporting;
        private System.Windows.Forms.Button btnExportMembers;
        private System.Windows.Forms.Button btnExportEvents;
    }
}