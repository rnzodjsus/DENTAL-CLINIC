namespace WindowsFormsApp3
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picDentalChart;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picDentalChart = new System.Windows.Forms.PictureBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picDentalChart)).BeginInit();
            this.SuspendLayout();
            // 
            // picDentalChart
            // 
            this.picDentalChart.Location = new System.Drawing.Point(20, 20);
            this.picDentalChart.Size = new System.Drawing.Size(500, 300);
            this.picDentalChart.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            // Load your tooth diagram image here
            
            // (Add the image to project resources)
            // 
            // lblRemarks
            // 
            this.lblRemarks.Text = "Abnormalities / Occlusions / Remarks:";
            this.lblRemarks.Location = new System.Drawing.Point(20, 340);
            this.lblRemarks.AutoSize = true;
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(20, 370);
            this.txtRemarks.Size = new System.Drawing.Size(500, 100);
            this.txtRemarks.Multiline = true;
            // 
            // btnBack
            // 
            this.btnBack.Text = "Back to Dashboard";
            this.btnBack.Location = new System.Drawing.Point(20, 490);
            this.btnBack.Size = new System.Drawing.Size(150, 40);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // DentalChartForm
            // 
            this.ClientSize = new System.Drawing.Size(600, 550);
            this.Controls.Add(this.picDentalChart);
            this.Controls.Add(this.lblRemarks);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.btnBack);
            this.Text = "Dental Charting";
            ((System.ComponentModel.ISupportInitialize)(this.picDentalChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}