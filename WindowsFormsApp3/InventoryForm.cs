using System;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class InventoryForm : Form
    {
        public InventoryForm()
        {
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            // Pre-populate inventory items
            dgvInventory.Rows.Add("Anesthetics", "Local anesthesia cartridges, topical gels", 50);
            dgvInventory.Rows.Add("Rubber Gloves", "Latex, nitrile, vinyl", 200);
            dgvInventory.Rows.Add("Face Masks", "Surgical masks, face shields", 150);
            dgvInventory.Rows.Add("Sterilization Pouches", "Disinfectants, sterilization bags", 100);
            dgvInventory.Rows.Add("Dental Cotton Rolls", "Cotton rolls, gauze pads", 300);
            dgvInventory.Rows.Add("Syringes", "Needles and syringes", 80);
            dgvInventory.Rows.Add("Dental Burs", "Handpiece accessories", 120);
            dgvInventory.Rows.Add("Impression Materials", "Alginate, silicone", 60);
            dgvInventory.Rows.Add("X-ray Films", "Digital sensor covers", 40);
            dgvInventory.Rows.Add("Patient Bibs", "Disposable bibs, suction tips", 90);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 dashboard = new Form2();
            dashboard.Show();
        }
    }
}
