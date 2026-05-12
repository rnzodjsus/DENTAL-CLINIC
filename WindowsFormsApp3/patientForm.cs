using System;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            // Example: preload some patients
            dgvPatients.Rows.Add("Patient A", "09123456789", "25", "Dr. Smith", "Cleaning", "2026-05-13 09:00 AM", "Confirmed");
            dgvPatients.Rows.Add("Patient B", "09987654321", "30", "Dr. Adams", "Extraction", "2026-05-14 10:30 AM", "Pending");
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) ||
        string.IsNullOrWhiteSpace(txtAge.Text) || string.IsNullOrWhiteSpace(txtDentist.Text) ||
        cmbTreatments.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all patient details and select a treatment.", "Validation");
                return;
            }

            dgvPatients.Rows.Add(
                txtName.Text,
                txtPhone.Text,
                txtAge.Text,
                txtDentist.Text,
                cmbTreatments.SelectedItem.ToString(),
                dtpAppointment.Value.ToString("yyyy-MM-dd hh:mm tt"),
                cmbStatus.SelectedItem?.ToString() ?? "Pending"
            );

            MessageBox.Show("Appointment scheduled successfully!", "Appointment");
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtAge.Clear();
            txtDentist.Clear();
            cmbTreatment.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            dtpAppointment.Value = DateTime.Now;
        }

       
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 dashboard = new Form2();
            dashboard.Show();
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        

        private void cmbTreatments_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTreatment.SelectedItem != null)
            {
                string selectedTreatment = cmbTreatment.SelectedItem.ToString();

                // Example: Show a quick info message
                MessageBox.Show("Selected Treatment: " + selectedTreatment, "Treatment Selection");

                // Optional: Auto-fill related info (example logic)
                switch (selectedTreatment)
                {
                    case "Root Canal Treatment":
                        txtDentist.Text = "Dr. Smith (Endodontist)";
                        break;
                    case "Orthodontic Treatment":
                    case "Clear Aligners":
                    case "Complete Ortho Package":
                        txtDentist.Text = "Dr. Adams (Orthodontist)";
                        break;
                    case "Implant":
                    case "Bone Grafting":
                    case "Sinus Lifting":
                        txtDentist.Text = "Dr. Cruz (Oral Surgeon)";
                        break;
                    default:
                        txtDentist.Text = ""; // clear if no auto-match
                        break;
                }
            }
        }
    }
}
