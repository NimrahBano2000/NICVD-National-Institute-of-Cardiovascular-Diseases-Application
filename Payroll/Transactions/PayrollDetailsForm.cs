using Payroll.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace Payroll.Transactions
{
    public partial class PayrollDetailsForm : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();

        HeadsMaster HMaster = new HeadsMaster();
        HeadsMasterDB HMasterDB = new HeadsMasterDB();
        public static bool IsLoaded = false;
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        PayrollDetailsFormDB PayrollDetailsFormDB = new PayrollDetailsFormDB();
        public PayrollDetailsForm()
        {
            InitializeComponent();
        }
        public PayrollDetailsForm(int menuID)
        {

            InitializeComponent();
        }
        private void PayrollDetailsForm_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            PopulatePayrollDetailsGrid();
        }
        private void PopulatePayrollDetailsGrid()
        {
            try
            {
                        DataTable dt = PayrollDetailsFormDB.PopulatePayrollDetailsGrid();
                        // Bind the DataGridView to the DataTable
                        payrollDetails.DataSource = dt;

                        // Optionally, customize column headers
                        payrollDetails.Columns["EmpId"].HeaderText = "ID";
                        payrollDetails.Columns["EmployeeName"].HeaderText = "Employee Name";
                        payrollDetails.Columns["EmpCNIC"].HeaderText = "Employee CNIC";
                        payrollDetails.Columns["EarnedAllowance"].HeaderText = "Earned Allowance";
                        payrollDetails.Columns["DeductedAllowance"].HeaderText = "Deducted Allowance";
                        payrollDetails.Columns["TaxDeducted"].HeaderText = "TaxDeducted";
                        payrollDetails.Columns["Designation"].HeaderText = "Designation";
                        payrollDetails.Columns["grade"].HeaderText = "grade";
                        payrollDetails.Columns["LoanAmount"].HeaderText = "Loan Amount";
                        payrollDetails.Columns["Organization"].HeaderText = "Organization";
                        payrollDetails.Columns["GrossSalary"].HeaderText = "Gross Salary";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PayrollDetailsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
