using System;
using System.Collections.Generic;
using System.ComponentModel;

using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmEmployeeHR_Reports : MetroFramework.Forms.MetroForm
    {

        readonly string cs = Connection.FACEIDConnectionString.ConnectionString;
        public frmReportViewer objReportViewer = new frmReportViewer();
        DataTable dtEmployeePersonalInfo = new DataTable();
        DataTable dtBeneficaryInfo = new DataTable();
        DataTable dtDependantInfo = new DataTable();
        DataTable dtBloodRelativeInfo = new DataTable();
        DataTable dtEmpQualification = new DataTable();
        DataTable dtEmpHistory = new DataTable();

        public string empid;
        string reportName = "";
        string reportTitle = "";
        object oDesignation;
        object oDerpartmentID;

        public frmEmployeeHR_Reports()
        {
            InitializeComponent();
        }

        public frmEmployeeHR_Reports(int MenuID)
        {
            InitializeComponent();
        }

        public static bool IsLoaded = false;

        private void EmployeeHR_Reports_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            frmEmployeeRegisteration.FillCombo(cmbDeparment, 12);
            cmbDeparment.SelectedIndex = -1;
        }

        private void EmployeeHR_Reports_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            empid = txtEmployeeCode.Text;
            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);

            if (txtEmployeeCode.Text.Trim() == string.Empty)
            {
                empid = DBNull.Value.ToString();
            }
            else
            {
                empid = txtEmployeeCode.Text.Trim();
            }
            //Department Setup
            if (cmbDeparment.SelectedIndex.ToString().Equals("-1"))
            {
                oDerpartmentID = System.DBNull.Value.ToString();
            }
            else
            {
                oDerpartmentID = cmbDeparment.SelectedValue.ToString();
            }
            //Designation Setup
            if (cmbDesignation.SelectedIndex.ToString().Equals("-1"))
            {
                oDesignation = System.DBNull.Value.ToString();
            }
            else
            {
                oDesignation = cmbDesignation.SelectedValue.ToString();
            }

            if (radAllEmp.IsChecked || cbReportType.Text == "Personal Information")
            {
                reportTitle = "Employee Status and Information";

                if (cbReportType.Text == "Personal Information")
                {
                    reportName = "EmployeeStatusAndInfoReport.rpt";
                    oDerpartmentID = "";
                    oDesignation = "";
                }

                dtEmployeePersonalInfo = GetEmpPersonalInfo(empid, oDesignation, oDerpartmentID);

                if (dtEmployeePersonalInfo.Rows.Count > 0)
                {
                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtEmployeePersonalInfo);
                    objReportViewer.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                if (cbReportType.Text == "Beneficiary Information")
                {
                    dtBeneficaryInfo = GetBeneficaryInfo(empid);
                    reportName = "EmployeeBeneficiaryReport.rpt";
                    reportTitle = "Employee Beneficiary Information Report";

                    if (dtBeneficaryInfo.Rows.Count > 0)
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtBeneficaryInfo);
                        objReportViewer.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (cbReportType.Text == "Dependant Information")
                {
                    dtDependantInfo = GetDependantInfo(empid);
                    reportName = "EmployeeDependantReport.rpt";
                    reportTitle = "Employee Dependant Information Report";

                    if (dtDependantInfo.Rows.Count > 0)
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtDependantInfo);
                        objReportViewer.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (cbReportType.Text == "Employee Qualification")
                {
                    dtEmpQualification = GetQualificationInfo(empid);
                    reportName = "EmployeeQualificationReport.rpt";
                    reportTitle = "Employee Qualifications Report";

                    if (dtEmpQualification.Rows.Count > 0)
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtEmpQualification);
                        objReportViewer.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (cbReportType.Text == "Blood Relatives Information")
                {
                    dtBloodRelativeInfo = GetBloodRelativeInfo(empid);
                    reportName = "EmployeeBloodRelativeReport.rpt";
                    reportTitle = "Employee Blood Relatives Information";

                    if (dtBloodRelativeInfo.Rows.Count > 0)
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtBloodRelativeInfo);
                        objReportViewer.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (cbReportType.Text == "Employment History")
                {
                    dtEmpHistory = GetEmploymentHistory(empid);
                    reportName = "EmployeeHistoryReport.rpt";
                    reportTitle = "Employment History of Employee";

                    if (dtEmpHistory.Rows.Count > 0)
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport(reportName, reportTitle, false, "", dtEmpHistory);
                        objReportViewer.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }

               
            }

        }

        public ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt)
        {
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();
            string time = DateTime.Now.ToShortTimeString();

            try
            {

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + reportName);
                //rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";

                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
            }

        }

        public DataTable GetEmpPersonalInfo(object empid = null, object desgination = null, object departmentID = null)
        {
            dtEmployeePersonalInfo.Clear();
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmpStatusAndPersonalInfoReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            if (empid != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@empid", empid);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@empid", System.DBNull.Value);
            }
            if (desgination != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@DesignationID", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DesignationID", System.DBNull.Value);
            }
            if (departmentID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }


            dtEmployeePersonalInfo = new DataTable();

            dbAdapter.Fill(dtEmployeePersonalInfo);

            return dtEmployeePersonalInfo;
        }
        public DataTable GetBeneficaryInfo(object empid = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmployeeBenificiaryReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            
            dbAdapter.SelectCommand.Parameters.Add("@empid", empid);

            dtBeneficaryInfo = new DataTable();

            dbAdapter.Fill(dtBeneficaryInfo);

            return dtBeneficaryInfo;
        }
        public DataTable GetBloodRelativeInfo(object empid = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmployeeBRelativesReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            dbAdapter.SelectCommand.Parameters.Add("@empid", empid);

            dtBloodRelativeInfo = new DataTable();

            dbAdapter.Fill(dtBloodRelativeInfo);

            return dtBloodRelativeInfo;
        }
       
        public DataTable GetDependantInfo(object empid = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmployeeDependantInfoReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            dbAdapter.SelectCommand.Parameters.Add("@empid", empid);

            dtDependantInfo = new DataTable();

            dbAdapter.Fill(dtDependantInfo);

            return dtDependantInfo;
        }
        
        public DataTable GetEmploymentHistory(object empid = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmploymentHistoryReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            dbAdapter.SelectCommand.Parameters.Add("@empid", empid);

            dtEmpHistory = new DataTable();

            dbAdapter.Fill(dtEmpHistory);

            return dtEmpHistory;
        }
        
        public DataTable GetQualificationInfo(object empid = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmployeeQualificationReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            dbAdapter.SelectCommand.Parameters.Add("@empid", empid);

            dtEmpQualification = new DataTable();

            dbAdapter.Fill(dtEmpQualification);

            return dtEmpQualification;
        }

        private void radAllEmp_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (radAllEmp.IsChecked)
            {
                cmbDeparment.Enabled = true;
                cmbDeparment.SelectedIndex = -1;
                cmbDesignation.Enabled = true;
                cmbDesignation.SelectedIndex = -1;

                txtEmployeeCode.Enabled = false;
                txtEmployeeCode.Text = "";
                chkPersonal.Enabled = false;
                chkBeneficiary.Enabled = false;
                chkDependant.Enabled = false;
                chkHistory.Enabled = false;
                chkQualification.Enabled = false;
                cbReportType.Enabled = false;
                cbReportType.Text = "";

                reportName = "EmployeeStatusAndInfoReport.rpt";

            }
            else
            {
                cmbDeparment.Enabled = false;
                cmbDesignation.Enabled = false;

                txtEmployeeCode.Enabled = true;
                txtEmployeeCode.Focus();
                chkPersonal.Enabled = true;
                chkBeneficiary.Enabled = true;
                chkDependant.Enabled = true;
                chkHistory.Enabled = true;
                chkQualification.Enabled = true;
                cbReportType.Enabled = true;

                reportName = "";
            }
        }
        public static void FillCombo(RadDropDownList cb, int type, int thirdParameter)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@thirdParam", thirdParameter);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.SelectedValue != null)
            {
                if (cmbDeparment.SelectedValue.GetType().Name == "Int32")
                {
                    int departmentId = Int32.Parse(cmbDeparment.SelectedValue.ToString());
                    FillCombo(cmbDesignation, 11, departmentId);
                    cmbDesignation.SelectedIndex = -1;
                }
            }
        }
    }
}
