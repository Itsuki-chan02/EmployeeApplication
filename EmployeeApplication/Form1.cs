using EmployeeApplicationn.EmployeeNamespace;

using System;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string fname = txtFirstName.Text;
                string lname = txtLastName.Text;
                string dept = txtDepartment.Text;
                string job = txtJobTitle.Text;

                double rate = double.Parse(txtRate.Text);
                int hours = int.Parse(txtHours.Text);

                PartTimeEmployee emp = new PartTimeEmployee(fname, lname, dept, job);
                emp.computeSalary(hours, rate);

                lblOutputFirst.Text = "First name: " + emp.FirstName;
                lblOutputLast.Text = "Last name: " + emp.LastName;
                lblOutputSalary.Text = "Basic Salary: " + emp.getSalary().ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtHours_TextChanged(object sender, EventArgs e)
        {

        }
    }
}