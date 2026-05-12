using System;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form2 : Form
    {
        private BindingSource appointmentsSource = new BindingSource();
        private BindingSource notificationsSource = new BindingSource();
        private BindingSource inventorySource = new BindingSource();
        private BindingSource auditLogsSource = new BindingSource();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Bind data sources
            appointmentsSource.DataSource = DataProvider.GetAppointments();
            notificationsSource.DataSource = DataProvider.GetNotifications();
            inventorySource.DataSource = DataProvider.GetInventory();
            auditLogsSource.DataSource = DataProvider.GetAuditLogs();

            // Attach BindingSource to controls
            lstAppointments.DataSource = appointmentsSource;
            lstNotifications.DataSource = notificationsSource;
            lstInventory.DataSource = inventorySource;
            lstAuditLogs.DataSource = auditLogsSource;
        }

       

      

        // Billing
        private void btnBilling_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Billing system placeholder. Integrate GCash/PayMaya/PayPal here.", "Billing");
        }

        // Reports
        private void btnDailyTransactions_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Show Daily Transactions Report here.", "Reports");
        }

        private void btnBillingSummary_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Show Billing Summaries here.", "Reports");
        }

        private void btnAppointmentsPerDoctor_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Show Appointments per Doctor here.", "Reports");
        }

        // Inventory
        private void btnAddInventory_Click(object sender, EventArgs e)
        {
            string newItem = "New Supply - " + DateTime.Now.ToShortDateString();
            inventorySource.Add(newItem);
            auditLogsSource.Add("Inventory updated: " + newItem);
            MessageBox.Show("Supply added to inventory!", "Inventory");
        }



        private void btnPatient_Click_1(object sender, EventArgs e)
        {
            PatientForm Form = new PatientForm();
            Form.Show();
            this.Hide();

        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            InventoryForm inventoryForm = new InventoryForm();
            inventoryForm.ShowDialog();
        }
    }
}
