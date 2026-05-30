namespace EmployeeApplication
{
    partial class frmComputeSalary
    {
        private System.ComponentModel.IContainer components = null;

        // Controls
        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6;
        private System.Windows.Forms.TextBox txtFirstName, txtLastName, txtDepartment;
        private System.Windows.Forms.TextBox txtJobTitle, txtRatePerHour, txtHoursWorked;
        private System.Windows.Forms.Button btnComputeSalary;
        private System.Windows.Forms.Label lblFirstName, lblLastName, lblBasicSalary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Employee Salary Calculator";
            this.Size = new System.Drawing.Size(560, 380);

            // Labels
            label1 = new System.Windows.Forms.Label() { Text = "First name", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            label2 = new System.Windows.Forms.Label() { Text = "Last name", Location = new System.Drawing.Point(290, 20), AutoSize = true };
            label3 = new System.Windows.Forms.Label() { Text = "Department", Location = new System.Drawing.Point(20, 70), AutoSize = true };
            label4 = new System.Windows.Forms.Label() { Text = "Job title", Location = new System.Drawing.Point(290, 70), AutoSize = true };
            label5 = new System.Windows.Forms.Label() { Text = "Rate per hour", Location = new System.Drawing.Point(20, 140), AutoSize = true };
            label6 = new System.Windows.Forms.Label() { Text = "Total hours worked", Location = new System.Drawing.Point(290, 140), AutoSize = true };

            // TextBoxes
            txtFirstName = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(20, 40), Size = new System.Drawing.Size(240, 20) };
            txtLastName = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(290, 40), Size = new System.Drawing.Size(240, 20) };
            txtDepartment = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(20, 90), Size = new System.Drawing.Size(240, 20) };
            txtJobTitle = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(290, 90), Size = new System.Drawing.Size(240, 20) };
            txtRatePerHour = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(20, 160), Size = new System.Drawing.Size(240, 20) };
            txtHoursWorked = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(290, 160), Size = new System.Drawing.Size(240, 20) };

            // Button
            btnComputeSalary = new System.Windows.Forms.Button()
            {
                Text = "Compute Salary",
                Location = new System.Drawing.Point(190, 195),
                Size = new System.Drawing.Size(120, 30)
            };
            btnComputeSalary.Click += new System.EventHandler(this.btnComputeSalary_Click);

            // Output Labels
            lblFirstName = new System.Windows.Forms.Label() { Text = "First name:  <first name here>", Location = new System.Drawing.Point(20, 240), AutoSize = true };
            lblLastName = new System.Windows.Forms.Label() { Text = "Last name:   <last name here>", Location = new System.Drawing.Point(20, 265), AutoSize = true };
            lblBasicSalary = new System.Windows.Forms.Label() { Text = "Basic Salary: 00.00", Location = new System.Drawing.Point(20, 290), AutoSize = true };

            // Add controls to form
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                label1, label2, label3, label4, label5, label6,
                txtFirstName, txtLastName, txtDepartment, txtJobTitle,
                txtRatePerHour, txtHoursWorked,
                btnComputeSalary,
                lblFirstName, lblLastName, lblBasicSalary
            });
        }
    }
}