using CrystalDecisions.Windows.Forms;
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
using Telerik.WinControls.UI;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Payroll.Reports
{
    public partial class PayrollSalaryDetails : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        PayrollSalaryDetailsDB payrollSalaryDetails = new PayrollSalaryDetailsDB();
        public static bool IsLoaded = false;
        public PayrollSalaryDetails()
        {
            InitializeComponent();
        }
        public PayrollSalaryDetails(int menuID)
        {

            InitializeComponent();
        }
        private void PayrollSalarySlip_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetUserOrganizations();
            InitializeMultiSelectDropdownForDesignation();
            InitializeMultiSelectDropdownForDepartment();
            InitializeMultiSelectDropdownForGrade();
        }
        private void GetUserOrganizations()
        {
            orgList = employeeDB.GetEmployeeOrganizations(m_objUser.EmployeeId, cmbOrganization);

            if (orgList.Count >= 1)
                cmbOrganization.SelectedValue = orgList.FirstOrDefault();

            if (orgList.Count > 1)
                cmbOrganization.Enabled = true;
            else
                cmbOrganization.Enabled = false;
        }
        private void InitializeMultiSelectDropdownForDesignation()
        {

            // Load data from database
            LoadDataFromDatabase(radCheckedDropDownList3);
            radCheckedDropDownList3.Text = "Select Options"; // Default text
            radCheckedDropDownList3.DropDownListElement.ItemHeight = 20;

            // Event handler to update selected items

        }
        private void InitializeMultiSelectDropdownForDepartment()
        {

            // Load data from database
            LoadDataFromDatabase(departmentDropdown);
            departmentDropdown.Text = "Select Options";
            departmentDropdown.DropDownListElement.ItemHeight = 20;

            // Event handler to update selected items

        }
        private void InitializeMultiSelectDropdownForGrade()
        {

            // Load data from database
            LoadDataFromDatabase(radCheckedDropDownList4);
            radCheckedDropDownList4.Text = "Select Options";
            radCheckedDropDownList4.DropDownListElement.ItemHeight = 20;

            // Event handler to update selected items

        }
        private void LoadDataFromDatabase(RadCheckedDropDownList dropdown)
        {
                try
                {
                    if (dropdown == radCheckedDropDownList3)
                    {
                        DataTable data = payrollSalaryDetails.GetAllDesignationMaster(null, null);

                        if (data.Rows.Count > 0)
                        {
                            foreach (DataRow row in data.Rows)
                            {

                                int id = Convert.ToInt32(row["DesignationID"]);
                                string optionName = row["Designation"].ToString();
                                RadCheckedListDataItem item = new RadCheckedListDataItem
                                {
                                    Text = optionName, // Display text
                                    Value = id   // ID value
                                };
                                dropdown.Items.Add(item);
                        }
                    }
                    }
                    else if(dropdown == departmentDropdown)
                    {
                        DataTable data = payrollSalaryDetails.GetAllDepartments(null, null);

                        if (data.Rows.Count > 0)
                        {
                            foreach (DataRow row in data.Rows)
                            {
                                int id = Convert.ToInt32(row["DepartmentID"]);
                                string optionName = row["DepartmentName"].ToString();
                                RadCheckedListDataItem item = new RadCheckedListDataItem
                                {
                                    Text = optionName, // Display text
                                    Value = id   // ID value
                                };
                                dropdown.Items.Add(item);

                            }
                        }
                    }
                    else if (dropdown == radCheckedDropDownList4)
                    {
                        DataTable data = payrollSalaryDetails.GetAllMasterGrade(null, null);

                        if (data.Rows.Count > 0)
                        {
                            foreach (DataRow row in data.Rows)
                            {
                                int id = Convert.ToInt32(row["id"]);
                                string optionName = row["grade"].ToString();
                                RadCheckedListDataItem item = new RadCheckedListDataItem
                                {
                                    Text = optionName, // Display text
                                    Value = id   // ID value
                                };
                                dropdown.Items.Add(item);

                            }
                        }
                    }

                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
        }
        private void PayrollSalarySlip_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate organization ID
                int? organizationId = null;
                if (cmbOrganization.SelectedValue != null && int.TryParse(cmbOrganization.SelectedValue.ToString(), out int orgId))
                {
                    organizationId = orgId; // Assign only if valid
                }

                // Get Employee ID (Optional)
                int? empid = null;
                if (!string.IsNullOrWhiteSpace(employeeid.Text) && int.TryParse(employeeid.Text, out int empId))
                {
                    empid = empId; // Assign only if valid
                }

                // Initialize lists for selected values
                List<string> selectedValuesfordesignation = new List<string>();
                List<string> selectedValuesfordepartments = new List<string>();
                List<string> selectedValuesforgrades = new List<string>();

                // Check and add selected designations
                if (radCheckedDropDownList3.CheckedItems?.Count > 0)
                {
                    foreach (var item in radCheckedDropDownList3.CheckedItems)
                    {
                        if (item?.Value != null)
                            selectedValuesfordesignation.Add(item.Value.ToString());
                    }
                }

                // Check and add selected departments
                if (departmentDropdown.CheckedItems?.Count > 0)
                {
                    foreach (var item in departmentDropdown.CheckedItems)
                    {
                        if (item?.Value != null)
                            selectedValuesfordepartments.Add(item.Value.ToString());
                    }
                }

                // Check and add selected grades
                if (radCheckedDropDownList4.CheckedItems?.Count > 0)
                {
                    foreach (var item in radCheckedDropDownList4.CheckedItems)
                    {
                        if (item?.Value != null)
                            selectedValuesforgrades.Add(item.Value.ToString());
                    }
                }

                // Fetch payroll salary details
                DataTable dt = payrollSalaryDetails.GetPayrollSalaryDetails(
                    selectedValuesfordepartments, selectedValuesfordesignation, selectedValuesforgrades, organizationId, empid);

                // Check if the result is valid
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No payroll records found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    DataTable formattedTable = TransformData(dt);
                    OpenFormWithGrid(formattedTable);
                }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable TransformData(DataTable dt)
        {
            DataTable formattedTable = new DataTable();

            // Add existing columns (except "Allowances")
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName != "Allowances")
                    formattedTable.Columns.Add(col.ColumnName, col.DataType);
            }

            // Extract unique allowance names dynamically
            var uniqueAllowances = dt.AsEnumerable()
                .SelectMany(row => row["Allowances"].ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(pair => pair.Split(':')[0].Trim())
                .Distinct()
                .ToList();

            // Add dynamic allowance columns
            foreach (var allowance in uniqueAllowances)
            {
                formattedTable.Columns.Add(allowance, typeof(decimal));
            }

            // Populate rows with transformed allowance data
            foreach (DataRow row in dt.Rows)
            {
                DataRow newRow = formattedTable.NewRow();

                // Copy existing column values
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName != "Allowances")
                        newRow[col.ColumnName] = row[col.ColumnName];
                }

                // Extract and assign allowance values
                string allowances = row["Allowances"].ToString();
                if (!string.IsNullOrEmpty(allowances))
                {
                    foreach (var pair in allowances.Split(','))
                    {
                        var parts = pair.Split(':');
                        if (parts.Length == 2)
                        {
                            string name = parts[0].Trim();
                            if (decimal.TryParse(parts[1].Trim(), out decimal value))
                            {
                                newRow[name] = value;
                            }
                        }
                    }
                }

                formattedTable.Rows.Add(newRow);
            }

            return formattedTable;
        }
    




    private void OpenFormWithGrid(DataTable data)
        {
            // Check if there is any data
            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show("No data found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Open the new form and pass the DataTable
            FormWithPayrollSalaryDetails formWithGrid = new FormWithPayrollSalaryDetails(data);
            formWithGrid.Show();
        }




    }
}
