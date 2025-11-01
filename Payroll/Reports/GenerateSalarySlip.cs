using CrystalDecisions.CrystalReports.Engine;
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

namespace Payroll.Reports
{
    public partial class GenerateSalarySlip : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        PayrollSalaryDetailsDB payrollSalaryDetails = new PayrollSalaryDetailsDB();
        public static bool IsLoaded = false;
        public frmReportViewer objReportViewer = new frmReportViewer();

        public GenerateSalarySlip()
        {
            InitializeComponent();
        }
        public GenerateSalarySlip(int menuID)
        {

            InitializeComponent();
        }
        private void GenerateSalarySlip_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
        }
        private void btnGenerateSalarySlip_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Employee ID input
                if (string.IsNullOrWhiteSpace(txtEmployeeId.Text) || !int.TryParse(txtEmployeeId.Text, out int employeeId))
                {
                    MessageBox.Show("Please enter a valid Employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Fetch salary data
                DataTable employeeData = payrollSalaryDetails.GetEmployeeSalaryData(employeeId);
                employeeData = TransformData(employeeData);
                if (employeeData == null)
                {
                    MessageBox.Show("No data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (employeeData.Rows.Count > 0)
                {
                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport("SalarySlip.rpt", "Employee Salary Slip", false, "", employeeData);
                    objReportViewer.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Data doesn't exist for the given Employee ID.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Employee ID format. Please enter a numeric value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt)
        {
            // DataTable dtRadAppt = new DataTable();
            //this.reportTitle = reportTitle;
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();
            string time = DateTime.Now.ToShortTimeString();

            rdc_do = new ReportDocument();
            
            try
            {

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + reportName);
                //rdc_do.Load(ConfigurationManager.AppSettings.Get("HRReportPath").ToString() + "\\" + reportName);


                


               
               
                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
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
    }
}
