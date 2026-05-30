using System;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void btnComputeSalary_Click(object sender, EventArgs e)
        {
            // Get input values from form
            string firstName = txtFirstName.Text;
            string lastName = txtLastName.Text;
            string department = txtDepartment.Text;
            string jobTitle = txtJobTitle.Text;

            double ratePerHour = double.Parse(txtRatePerHour.Text);
            int hoursWorked = int.Parse(txtHoursWorked.Text);

            // Create PartTimeEmployee object using constructor
            PartTimeEmployee employee = new PartTimeEmployee(firstName, lastName, department, jobTitle);

            // Compute salary
            employee.computeSalary(hoursWorked, ratePerHour);

            // Display results using properties (get)
            lblFirstName.Text = "First name:  " + employee.FirstName;
            lblLastName.Text = "Last name:   " + employee.LastName;
            lblBasicSalary.Text = "Basic Salary: " + employee.getSalary().ToString("F2");
        }
    }
}