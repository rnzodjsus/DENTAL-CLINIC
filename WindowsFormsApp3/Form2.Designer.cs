namespace WindowsFormsApp3
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpAppointments;
        private System.Windows.Forms.ListBox lstAppointments;
        private System.Windows.Forms.GroupBox grpNotifications;
        private System.Windows.Forms.ListBox lstNotifications;
        private System.Windows.Forms.GroupBox grpReports;
        private System.Windows.Forms.Button btnDailyTransactions;
        private System.Windows.Forms.Button btnBillingSummary;
        private System.Windows.Forms.Button btnAppointmentsPerDoctor;
        private System.Windows.Forms.GroupBox grpAuditLogs;
        private System.Windows.Forms.ListBox lstAuditLogs;
        private System.Windows.Forms.GroupBox grpInventory;
        private System.Windows.Forms.ListBox lstInventory;
        private System.Windows.Forms.Button btnAddInventory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpAppointments = new System.Windows.Forms.GroupBox();
            this.lstAppointments = new System.Windows.Forms.ListBox();
            this.grpNotifications = new System.Windows.Forms.GroupBox();
            this.lstNotifications = new System.Windows.Forms.ListBox();
            this.grpReports = new System.Windows.Forms.GroupBox();
            this.btnDailyTransactions = new System.Windows.Forms.Button();
            this.btnBillingSummary = new System.Windows.Forms.Button();
            this.btnAppointmentsPerDoctor = new System.Windows.Forms.Button();
            this.grpAuditLogs = new System.Windows.Forms.GroupBox();
            this.lstAuditLogs = new System.Windows.Forms.ListBox();
            this.grpInventory = new System.Windows.Forms.GroupBox();
            this.lstInventory = new System.Windows.Forms.ListBox();
            this.btnAddInventory = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnPatient = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnBills = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnInventory = new System.Windows.Forms.Button();
            this.grpAppointments.SuspendLayout();
            this.grpNotifications.SuspendLayout();
            this.grpReports.SuspendLayout();
            this.grpAuditLogs.SuspendLayout();
            this.grpInventory.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAppointments
            // 
            this.grpAppointments.Controls.Add(this.lstAppointments);
            this.grpAppointments.Location = new System.Drawing.Point(590, 240);
            this.grpAppointments.Name = "grpAppointments";
            this.grpAppointments.Size = new System.Drawing.Size(300, 150);
            this.grpAppointments.TabIndex = 1;
            this.grpAppointments.TabStop = false;
            this.grpAppointments.Text = "Appointments Today";
            // 
            // lstAppointments
            // 
            this.lstAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAppointments.Location = new System.Drawing.Point(3, 16);
            this.lstAppointments.Name = "lstAppointments";
            this.lstAppointments.Size = new System.Drawing.Size(294, 131);
            this.lstAppointments.TabIndex = 0;
            // 
            // grpNotifications
            // 
            this.grpNotifications.Controls.Add(this.lstNotifications);
            this.grpNotifications.Location = new System.Drawing.Point(590, 84);
            this.grpNotifications.Name = "grpNotifications";
            this.grpNotifications.Size = new System.Drawing.Size(297, 150);
            this.grpNotifications.TabIndex = 5;
            this.grpNotifications.TabStop = false;
            this.grpNotifications.Text = "Notifications";
            // 
            // lstNotifications
            // 
            this.lstNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstNotifications.Location = new System.Drawing.Point(3, 16);
            this.lstNotifications.Name = "lstNotifications";
            this.lstNotifications.Size = new System.Drawing.Size(291, 131);
            this.lstNotifications.TabIndex = 0;
            // 
            // grpReports
            // 
            this.grpReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.grpReports.Controls.Add(this.btnDailyTransactions);
            this.grpReports.Controls.Add(this.btnBillingSummary);
            this.grpReports.Controls.Add(this.btnAppointmentsPerDoctor);
            this.grpReports.Location = new System.Drawing.Point(298, 300);
            this.grpReports.Name = "grpReports";
            this.grpReports.Size = new System.Drawing.Size(242, 65);
            this.grpReports.TabIndex = 6;
            this.grpReports.TabStop = false;
            this.grpReports.Text = "Reports";
            // 
            // btnDailyTransactions
            // 
            this.btnDailyTransactions.Location = new System.Drawing.Point(3, 30);
            this.btnDailyTransactions.Name = "btnDailyTransactions";
            this.btnDailyTransactions.Size = new System.Drawing.Size(75, 23);
            this.btnDailyTransactions.TabIndex = 0;
            this.btnDailyTransactions.Text = "Daily Transactions";
            this.btnDailyTransactions.Click += new System.EventHandler(this.btnDailyTransactions_Click);
            // 
            // btnBillingSummary
            // 
            this.btnBillingSummary.Location = new System.Drawing.Point(80, 30);
            this.btnBillingSummary.Name = "btnBillingSummary";
            this.btnBillingSummary.Size = new System.Drawing.Size(75, 23);
            this.btnBillingSummary.TabIndex = 1;
            this.btnBillingSummary.Text = "Billing Summaries";
            this.btnBillingSummary.Click += new System.EventHandler(this.btnBillingSummary_Click);
            // 
            // btnAppointmentsPerDoctor
            // 
            this.btnAppointmentsPerDoctor.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAppointmentsPerDoctor.Location = new System.Drawing.Point(161, 30);
            this.btnAppointmentsPerDoctor.Name = "btnAppointmentsPerDoctor";
            this.btnAppointmentsPerDoctor.Size = new System.Drawing.Size(75, 23);
            this.btnAppointmentsPerDoctor.TabIndex = 2;
            this.btnAppointmentsPerDoctor.Text = "Appointments per Doctor";
            this.btnAppointmentsPerDoctor.UseVisualStyleBackColor = false;
            this.btnAppointmentsPerDoctor.Click += new System.EventHandler(this.btnAppointmentsPerDoctor_Click);
            // 
            // grpAuditLogs
            // 
            this.grpAuditLogs.Controls.Add(this.lstAuditLogs);
            this.grpAuditLogs.Location = new System.Drawing.Point(593, 404);
            this.grpAuditLogs.Name = "grpAuditLogs";
            this.grpAuditLogs.Size = new System.Drawing.Size(300, 147);
            this.grpAuditLogs.TabIndex = 7;
            this.grpAuditLogs.TabStop = false;
            this.grpAuditLogs.Text = "Audit Logs";
            // 
            // lstAuditLogs
            // 
            this.lstAuditLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAuditLogs.Location = new System.Drawing.Point(3, 16);
            this.lstAuditLogs.Name = "lstAuditLogs";
            this.lstAuditLogs.Size = new System.Drawing.Size(294, 128);
            this.lstAuditLogs.TabIndex = 0;
            // 
            // grpInventory
            // 
            this.grpInventory.Controls.Add(this.lstInventory);
            this.grpInventory.Controls.Add(this.btnAddInventory);
            this.grpInventory.Location = new System.Drawing.Point(301, 493);
            this.grpInventory.Name = "grpInventory";
            this.grpInventory.Size = new System.Drawing.Size(242, 150);
            this.grpInventory.TabIndex = 8;
            this.grpInventory.TabStop = false;
            this.grpInventory.Text = "Inventory Management";
            // 
            // lstInventory
            // 
            this.lstInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstInventory.Location = new System.Drawing.Point(3, 16);
            this.lstInventory.Name = "lstInventory";
            this.lstInventory.Size = new System.Drawing.Size(236, 95);
            this.lstInventory.TabIndex = 0;
            // 
            // btnAddInventory
            // 
            this.btnAddInventory.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAddInventory.Location = new System.Drawing.Point(3, 124);
            this.btnAddInventory.Name = "btnAddInventory";
            this.btnAddInventory.Size = new System.Drawing.Size(236, 23);
            this.btnAddInventory.TabIndex = 1;
            this.btnAddInventory.Text = "Add Supply";
            this.btnAddInventory.Click += new System.EventHandler(this.btnAddInventory_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Highlight;
            this.groupBox1.Controls.Add(this.btnInventory);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.btnBills);
            this.groupBox1.Controls.Add(this.btnUsers);
            this.groupBox1.Controls.Add(this.btnPatient);
            this.groupBox1.Controls.Add(this.btnDashboard);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.groupBox1.Location = new System.Drawing.Point(2, -13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(275, 692);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // btnUsers
            // 
            this.btnUsers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnUsers.Location = new System.Drawing.Point(2, 585);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(267, 44);
            this.btnUsers.TabIndex = 2;
            this.btnUsers.Text = "Users";
            this.btnUsers.UseVisualStyleBackColor = true;
            // 
            // btnPatient
            // 
            this.btnPatient.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnPatient.FlatAppearance.BorderSize = 0;
            this.btnPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatient.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPatient.Location = new System.Drawing.Point(10, 334);
            this.btnPatient.Name = "btnPatient";
            this.btnPatient.Size = new System.Drawing.Size(262, 44);
            this.btnPatient.TabIndex = 1;
            this.btnPatient.Text = "Patients";
            this.btnPatient.UseVisualStyleBackColor = true;
            this.btnPatient.Click += new System.EventHandler(this.btnPatient_Click_1);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDashboard.Location = new System.Drawing.Point(6, 253);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(267, 44);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // btnBills
            // 
            this.btnBills.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnBills.FlatAppearance.BorderSize = 0;
            this.btnBills.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBills.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBills.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBills.Location = new System.Drawing.Point(5, 417);
            this.btnBills.Name = "btnBills";
            this.btnBills.Size = new System.Drawing.Size(267, 44);
            this.btnBills.TabIndex = 10;
            this.btnBills.Text = "Billing";
            this.btnBills.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp3.Properties.Resources._0748f487_21d7_424a_80fd_b007159415b4;
            this.pictureBox1.Location = new System.Drawing.Point(67, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(135, 133);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // btnInventory
            // 
            this.btnInventory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventory.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnInventory.Location = new System.Drawing.Point(6, 501);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(267, 44);
            this.btnInventory.TabIndex = 12;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.UseVisualStyleBackColor = true;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // Form2
            // 
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(906, 655);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpAppointments);
            this.Controls.Add(this.grpNotifications);
            this.Controls.Add(this.grpReports);
            this.Controls.Add(this.grpAuditLogs);
            this.Controls.Add(this.grpInventory);
            this.Name = "Form2";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.grpAppointments.ResumeLayout(false);
            this.grpNotifications.ResumeLayout(false);
            this.grpReports.ResumeLayout(false);
            this.grpAuditLogs.ResumeLayout(false);
            this.grpInventory.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnPatient;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnBills;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnInventory;
    }
}