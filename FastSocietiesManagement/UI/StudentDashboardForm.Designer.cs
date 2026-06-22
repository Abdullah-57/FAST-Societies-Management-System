namespace FastSocietiesManagement.UI
{
    partial class StudentDashboardForm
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
            System.Windows.Forms.DataGridViewCellStyle dgvMyMembershipsHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            lblWelcome = new Label();
            lblAvailableSocieties = new Label();
            dgvSocieties = new DataGridView();
            btnApply = new Button();
            lblMyMemberships = new Label();
            dgvMyMemberships = new DataGridView();
            lblUpcomingEvents = new Label();
            dgvEvents = new DataGridView();
            btnRegisterEvent = new Button();
            lblMyEventPasses = new Label();
            dgvMyTickets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSocieties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyMemberships).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyTickets).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(18, 15);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(382, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to the Student Dashboard";
            // 
            // lblAvailableSocieties
            // 
            lblAvailableSocieties.AutoSize = true;
            lblAvailableSocieties.Font = new Font("Segoe UI", 10.2F);
            lblAvailableSocieties.Location = new Point(18, 56);
            lblAvailableSocieties.Name = "lblAvailableSocieties";
            lblAvailableSocieties.Size = new Size(122, 19);
            lblAvailableSocieties.TabIndex = 1;
            lblAvailableSocieties.Text = "Available Societies:";
            // 
            // dgvSocieties
            // 
            dgvSocieties.AllowUserToAddRows = false;
            dgvSocieties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSocieties.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocieties.Location = new Point(18, 79);
            dgvSocieties.Margin = new Padding(3, 2, 3, 2);
            dgvSocieties.Name = "dgvSocieties";
            dgvSocieties.ReadOnly = true;
            dgvSocieties.RowHeadersWidth = 51;
            dgvSocieties.Size = new Size(648, 150);
            dgvSocieties.TabIndex = 2;
            // 
            // btnApply
            // 
            btnApply.BackColor = Color.FromArgb(0, 120, 215);
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.FlatStyle = FlatStyle.Flat;
            btnApply.ForeColor = Color.White;
            btnApply.Location = new Point(18, 240);
            btnApply.Margin = new Padding(3, 2, 3, 2);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(175, 34);
            btnApply.TabIndex = 3;
            btnApply.Text = "Apply to Selected Society";
            btnApply.UseVisualStyleBackColor = false;
            // 
            // lblMyMemberships
            // 
            lblMyMemberships.AutoSize = true;
            lblMyMemberships.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMyMemberships.ForeColor = Color.DarkSlateGray;
            lblMyMemberships.Location = new Point(18, 290);
            lblMyMemberships.Name = "lblMyMemberships";
            lblMyMemberships.Size = new Size(244, 21);
            lblMyMemberships.TabIndex = 4;
            lblMyMemberships.Text = "My Memberships & Applications";
            // 
            // dgvMyMemberships
            // 
            dgvMyMemberships.AllowUserToAddRows = false;
            dgvMyMemberships.AllowUserToResizeRows = false;
            dgvMyMemberships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyMemberships.BackgroundColor = Color.White;
            dgvMyMemberships.BorderStyle = BorderStyle.None;
            // Header Styles (My Memberships)
            dgvMyMembershipsHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvMyMembershipsHeaderStyle.BackColor = Color.DimGray;
            dgvMyMembershipsHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvMyMembershipsHeaderStyle.ForeColor = Color.White;
            dgvMyMembershipsHeaderStyle.SelectionBackColor = SystemColors.Highlight;
            dgvMyMembershipsHeaderStyle.SelectionForeColor = SystemColors.HighlightText;
            dgvMyMembershipsHeaderStyle.WrapMode = DataGridViewTriState.True;
            dgvMyMemberships.ColumnHeadersDefaultCellStyle = dgvMyMembershipsHeaderStyle;
            dgvMyMemberships.EnableHeadersVisualStyles = false;
            dgvMyMemberships.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyMemberships.Location = new Point(18, 320);
            dgvMyMemberships.Margin = new Padding(3, 2, 3, 2);
            dgvMyMemberships.Name = "dgvMyMemberships";
            dgvMyMemberships.ReadOnly = true;
            dgvMyMemberships.RowHeadersWidth = 51;
            dgvMyMemberships.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyMemberships.Size = new Size(648, 150);
            dgvMyMemberships.TabIndex = 5;
            dgvMyMemberships.CellFormatting += dgvMyMemberships_CellFormatting;
            // 
            // lblUpcomingEvents
            // 
            lblUpcomingEvents.AutoSize = true;
            lblUpcomingEvents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUpcomingEvents.ForeColor = Color.DarkSlateGray;
            lblUpcomingEvents.Location = new Point(18, 490);
            lblUpcomingEvents.Name = "lblUpcomingEvents";
            lblUpcomingEvents.Size = new Size(144, 21);
            lblUpcomingEvents.TabIndex = 6;
            lblUpcomingEvents.Text = "Upcoming Events";
            // 
            // dgvEvents
            // 
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.BackgroundColor = Color.White;
            dgvEvents.BorderStyle = BorderStyle.None;
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvents.Location = new Point(18, 520);
            dgvEvents.Margin = new Padding(3, 2, 3, 2);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersWidth = 51;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(648, 150);
            dgvEvents.TabIndex = 7;
            // 
            // btnRegisterEvent
            // 
            btnRegisterEvent.BackColor = Color.FromArgb(0, 120, 215);
            btnRegisterEvent.FlatAppearance.BorderSize = 0;
            btnRegisterEvent.FlatStyle = FlatStyle.Flat;
            btnRegisterEvent.ForeColor = Color.White;
            btnRegisterEvent.Location = new Point(18, 680);
            btnRegisterEvent.Margin = new Padding(3, 2, 3, 2);
            btnRegisterEvent.Name = "btnRegisterEvent";
            btnRegisterEvent.Size = new Size(175, 34);
            btnRegisterEvent.TabIndex = 8;
            btnRegisterEvent.Text = "Register for Event";
            btnRegisterEvent.UseVisualStyleBackColor = false;
            // 
            // lblMyEventPasses
            // 
            lblMyEventPasses.AutoSize = true;
            lblMyEventPasses.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMyEventPasses.ForeColor = Color.DarkSlateGray;
            lblMyEventPasses.Location = new Point(18, 730);
            lblMyEventPasses.Name = "lblMyEventPasses";
            lblMyEventPasses.Size = new Size(133, 21);
            lblMyEventPasses.TabIndex = 9;
            lblMyEventPasses.Text = "My Event Passes";
            // 
            // dgvMyTickets
            // 
            dgvMyTickets.AllowUserToAddRows = false;
            dgvMyTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyTickets.BackgroundColor = Color.White;
            dgvMyTickets.BorderStyle = BorderStyle.None;
            dgvMyTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyTickets.Location = new Point(18, 760);
            dgvMyTickets.Margin = new Padding(3, 2, 3, 2);
            dgvMyTickets.Name = "dgvMyTickets";
            dgvMyTickets.ReadOnly = true;
            dgvMyTickets.RowHeadersWidth = 51;
            dgvMyTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyTickets.Size = new Size(648, 150);
            dgvMyTickets.TabIndex = 10;
            // 
            // StudentDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 950);
            Controls.Add(dgvMyTickets);
            Controls.Add(lblMyEventPasses);
            Controls.Add(btnRegisterEvent);
            Controls.Add(dgvEvents);
            Controls.Add(lblUpcomingEvents);
            Controls.Add(dgvMyMemberships);
            Controls.Add(lblMyMemberships);
            Controls.Add(btnApply);
            Controls.Add(dgvSocieties);
            Controls.Add(lblAvailableSocieties);
            Controls.Add(lblWelcome);
            Margin = new Padding(3, 2, 3, 2);
            Name = "StudentDashboardForm";
            Text = "Student Dashboard";
            Load += StudentDashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSocieties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyMemberships).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblAvailableSocieties;
        private System.Windows.Forms.DataGridView dgvSocieties;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label lblMyMemberships;
        private System.Windows.Forms.DataGridView dgvMyMemberships;

        // Event Registration Scope
        private System.Windows.Forms.Label lblUpcomingEvents;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.Button btnRegisterEvent;
        private System.Windows.Forms.Label lblMyEventPasses;
        private System.Windows.Forms.DataGridView dgvMyTickets;
    }
}