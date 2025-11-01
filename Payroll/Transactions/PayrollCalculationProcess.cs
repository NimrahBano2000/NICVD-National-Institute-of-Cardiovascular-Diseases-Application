using Payroll.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace Payroll.Transactions
{
    public partial class PayrollCalculationProcess : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();

        HeadsMaster HMaster = new HeadsMaster();
        HeadsMasterDB HMasterDB = new HeadsMasterDB();
        public static bool IsLoaded = false;
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        PayrollCalculationProcessDB payrollCalculationProcessDB = new PayrollCalculationProcessDB();
        public PayrollCalculationProcess()
        {
            InitializeComponent();
        }
        public PayrollCalculationProcess(int menuID)
        {
            
            InitializeComponent();
            //PopulateSalaryRegisterGrid();
        }
        private void PayrollCalculationProcess_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            PopulateSalaryRegisterGrid();
        }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void PopulateSalaryRegisterGrid()
        {
            try
            {
                DataTable dt = payrollCalculationProcessDB.PopulateSalaryRegisterGrid();

                // Bind the DataGridView to the DataTable
                radGridView1.DataSource = dt;

                // Optionally, customize column headers
                radGridView1.Columns["Id"].HeaderText = "ID";
                radGridView1.Columns["RecName"].HeaderText = "Record Name";
                radGridView1.Columns["StartDate"].HeaderText = "Start Date";
                radGridView1.Columns["EndDate"].HeaderText = "End Date";
                radGridView1.Columns["WorkingDays"].HeaderText = "Working Days";
                radGridView1.Columns["EmpCount"].HeaderText = "Employee Count";
                radGridView1.Columns["OrganizationId"].HeaderText = "Organization ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void radGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (radGridView1.SelectedRows.Count > 0 && radGridView1.SelectedRows[0].Cells["Id"].Value != null)
                {
                    if (int.TryParse(radGridView1.SelectedRows[0].Cells["Id"].Value.ToString(), out int selectedId))
                    {
                        label1.Text = "Selected Record: " + selectedId;
                    }
                    else
                    {
                        label1.Text = "Invalid ID format";
                    }
                }
                else
                {
                    label1.Text = "No valid record selected";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void CalculatePayroll(int salaryRegisterId)
        {
            try
            {

                payrollCalculationProcessDB.CalculatePayroll(salaryRegisterId);
                MessageBox.Show("Payroll calculation completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateIsCompletedStatus(salaryRegisterId);
                PopulateSalaryRegisterGrid();
                PayrollDetailsForm detailsForm = new PayrollDetailsForm();
                detailsForm.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during payroll calculation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateIsCompletedStatus(int salaryRegisterId)
        {
            try
            {
                
                payrollCalculationProcessDB.UpdateIsCompletedStatus(salaryRegisterId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating IsCompleted status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (radGridView1.SelectedRows.Count > 0)
                {
                    var cellValue = radGridView1.SelectedRows[0].Cells["Id"].Value;

                    if (cellValue != null && int.TryParse(cellValue.ToString(), out int selectedId))
                    {
                        MessageBox.Show("Selected Record: " + selectedId, "Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Call your payroll calculation method here
                        CalculatePayroll(selectedId);
                    }
                    else
                    {
                        MessageBox.Show("Invalid ID format. Please select a valid row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a row.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PayrollCalculationProcess_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}
