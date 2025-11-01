using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Security;
using Utilities;

namespace HRMS
{
    public partial class frmSatelliteStaffReport : FormExtention
    {
        public frmSatelliteStaffReport()
        {
            InitializeComponent();
        }


        public frmSatelliteStaffReport(int MenuID)
        {
            InitializeComponent();
        }
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtSatelliteEmployee = new DataTable();
        DataSet dsEmployeeAttendance = new DataSet();
        DataTable dtManager = new DataTable();
        DataTable dtLeave = new DataTable();
        DataRow dr;
        string oEmployeeCode;
        object oJobType;
        object oGrade;
        object oDesignation;
        object oDerpartmentID;
        object oInLocationID;
        object oOutLocationID;
        object oJobStatus;

        public frmReportViewer objReportViewer = new frmReportViewer();

        AttendanceDB objAttendance = new AttendanceDB();


        private void ClearSatelliteInputFields()
        {
            cmbLocation.SelectedIndex = -1;
            cmbDeparment.SelectedIndex = -1;
            cmbDesignation.SelectedIndex = -1;
            txtEmployeeCode.Text = "";
            cmbJobType.SelectedIndex = -1;
            cmbGrade.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
        }

        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Helper.TelerikFillCombo(1, cmbLocation, 19, m_objUser.BranchID,null,1);
            
            Helper.TelerikFillCombo(1, cmbDeparment, 6, m_objUser.BranchID,null,1);
            
            Helper.TelerikFillCombo(1, cmbGrade, 111, m_objUser.BranchID,null,1);
            
            Helper.TelerikFillCombo(1, cmbJobType, 115, m_objUser.BranchID,null,1);
            
            Helper.TelerikFillCombo(1, cmbStatus, 144, m_objUser.BranchID,null,1);
            


        }



        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }


        //private void llUpdateScreen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{

        //    frmRousterUpdate objfrmRousterUpdate = new frmRousterUpdate();
        //    objfrmRousterUpdate.Show();
        //}



        //private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        //{
        //    frmEmployeeLocationInsert objfrmEmployeeLocationUpdate = new frmEmployeeLocationInsert();
        //    objfrmEmployeeLocationUpdate.Show();

        //}

        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.SelectedValue != null && cmbDeparment.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                object deptid = cmbDeparment.SelectedValue;
                Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID,deptid.ToString(),1);
                cmbDesignation.SelectedIndex = -1;
            }
        }

        private void btnShow_Click_1(object sender, EventArgs e)
        {
            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);



            //Location Setup
            if (cmbLocation.SelectedIndex.ToString().Equals("-1"))
            {
                oInLocationID = System.DBNull.Value.ToString();
                oOutLocationID = System.DBNull.Value.ToString();
            }
            else
            {
                oInLocationID = cmbLocation.SelectedValue.ToString();
                oOutLocationID = cmbLocation.SelectedValue.ToString();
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
                oDesignation = System.DBNull.Value.ToString();

            else
                oDesignation = cmbDesignation.SelectedValue.ToString();

            //EMPID Setup
            if (txtEmployeeCode.Text.Trim() == string.Empty)
                oEmployeeCode = System.DBNull.Value.ToString();
            else
                oEmployeeCode = txtEmployeeCode.Text.Trim();

            //Job Type Setup
            if (cmbJobType.SelectedIndex == -1)
                oJobType = System.DBNull.Value.ToString();
            else
                oJobType = cmbJobType.SelectedValue.ToString();

            //Job Status Setup
            if (cmbStatus.SelectedIndex == -1)
                oJobStatus = System.DBNull.Value.ToString();
            else
                oJobStatus = cmbStatus.SelectedValue.ToString();

            //Grade Setup
            if (cmbGrade.SelectedIndex == -1)
                oGrade = System.DBNull.Value.ToString();
            else
                oGrade = cmbGrade.SelectedValue.ToString();

            dtSatelliteEmployee = objAttendance.GetSatelliteStaffReport(oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oGrade, oJobType,oJobStatus);
            if (dtSatelliteEmployee.Rows.Count > 0)
            {
                objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptSatteliteStaffReport.rpt", "Satellite Staff Report", false, "", dtSatelliteEmployee);
                objReportViewer.ShowDialog();
                ClearSatelliteInputFields();
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            //  rdc_do.Load(@"C:\NewReportCache\V101\" + reportName);
            try
            {

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + reportName);
                //rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);

                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";


                //if (cmbReportType.SelectedValue.ToString().Equals("3") || cmbReportType.SelectedValue.ToString().Equals("5"))
                //{
                //    rdc_do.DataDefinition.FormulaFields["FromDate"].Text = "'" + dtFrom.Value.ToString() + "'";
                //    rdc_do.DataDefinition.FormulaFields["ToDate"].Text = "'" + dtTo.Value.ToString() + "'";
                //}

                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
            }


            //}




            //private void radDropDownList1_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
            //{
            //    if (cmbDeparment.SelectedIndex != 0)
            //    {
            //        GetAllDesignation();
            //        cmbDesignation.SelectedIndex = 0;
            //    }
            //}

            //private void radDropDownList1_SelectedIndexChanged_1(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
            //{
            //    if (cmbReportType.SelectedValue.ToString().Equals("6") || cmbReportType.SelectedValue.ToString().Equals("7"))
            //    {
            //        cmbLeave.Visible = true;
            //        lblLeave.Visible = true;
            //        cmbDesignation.Visible = true;
            //        lblDesignation.Visible = true;
            //    }
            //    else
            //    {
            //        cmbLeave.Visible = false;
            //        lblLeave.Visible = false;
            //        cmbDesignation.Visible = false;
            //        lblDesignation.Visible = false;
            //    }
            //}

            //private void radButton1_Click(object sender, EventArgs e)
            //{
            //    IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);


            //    if (cmbLocation.SelectedValue.ToString().Equals("-1"))
            //    {
            //        oInLocationID = System.DBNull.Value.ToString();
            //        oOutLocationID = System.DBNull.Value.ToString();
            //    }
            //    else
            //    {
            //        oInLocationID = cmbLocation.SelectedValue.ToString();

            //        if (dtFrom.Value.Date == DateTime.Now.Date)
            //            oOutLocationID = System.DBNull.Value.ToString();
            //        else
            //            oOutLocationID = cmbLocation.SelectedValue.ToString();
            //    }

            //    if (cmbDeparment.SelectedValue.ToString().Equals("-1"))
            //        oDerpartmentID = System.DBNull.Value;

            //    else
            //        oDerpartmentID = cmbDeparment.SelectedValue.ToString();


            //    if (cmbLeave.SelectedValue.ToString().Equals("SELECT"))
            //        oLeaveType = System.DBNull.Value;

            //    else
            //        oLeaveType = cmbLeave.SelectedValue.ToString();

            //    if (cmbMananger.SelectedValue.ToString().Equals("2606"))
            //        oManagerID = System.DBNull.Value;

            //    else
            //        oManagerID = cmbMananger.SelectedValue.ToString();


            //    if (cmbDesignation.SelectedValue.ToString().Equals("SELECT"))
            //        oDesignation = System.DBNull.Value;

            //    else
            //        oDesignation = cmbDesignation.SelectedValue.ToString();


            //    if (txtEmployeeCode.Text.Trim() == string.Empty)
            //        oEmployeeCode = System.DBNull.Value.ToString();
            //    else
            //        oEmployeeCode = txtEmployeeCode.Text.Trim();

            //    //   if (chkFrom.Checked)
            //    oFromDate = Convert.ToDateTime(dtFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00");

            //    //else
            //    //    oFromDate = System.DBNull.Value;

            //    //if (chkTo.Checked)
            //    oToDate = Convert.ToDateTime(dtTo.Value.ToString("yyyy-MM-dd") + " 23:59:59");
            //    // oToDate = Convert.ToDateTime("2018-10-31 23:59:59 PM");
            //    //else
            //    //    oToDate = System.DBNull.Value;

            //    // Set cursor as hourglass
            //    Cursor.Current = Cursors.WaitCursor;

            //    // Execute your time-intensive hashing code here...


            //    if (cmbReportType.SelectedValue.ToString().Equals("1"))
            //    {
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
            //        dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendance.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("2"))
            //    {
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID,oOutLocationID, oManagerID);
            //        dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendanceDetail.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("4"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeAttendanceRegisterReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptEmployeeAttendanceRegister.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }



            //    if (cmbReportType.SelectedValue.ToString().Equals("5"))
            //    {

            //        dsEmployeeAttendance = objAttendance.GetEmployeeAttendanceCrossTabReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

            //        if (dsEmployeeAttendance.Tables[0].Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeHRReport.rpt", "Employee Attendance Report", false, "", dsEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }



            //    if (cmbReportType.SelectedValue.ToString().Equals("3"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeSummaryReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);


            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {

            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeSummaryReport.rpt", "Employee Summary Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("6"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeave.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("7"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeaveSummary.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("8"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeAbsentRegisterReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptEmployeeAbsentRegister.rpt", "Employee Absent Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("9"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeAbsentReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAbsent.rpt", "Employee Absent Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("10"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeMissingINOuTAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeMissingINOutReport.rpt", "Employee MIssing In/Out Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("11"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeLateComingReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateReport.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("12"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeCancelLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType, null);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeCancelLeave.rpt", "Employee Cancel Leave Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("13"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetEmployeeLateComingReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateSummaryReport.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateSummaryReportII.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }


            //    if (cmbReportType.SelectedValue.ToString().Equals("14"))
            //    {
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
            //        dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
            //        // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendanceWIthoutLocation.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }

            //    if (cmbReportType.SelectedValue.ToString().Equals("15"))
            //    {

            //        dtEmployeeAttendance = objAttendance.GetDoctorLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

            //        if (dtEmployeeAttendance.Rows.Count > 0)
            //        {



            //            objReportViewer.crystalReportViewer1.ReportSource = LoadReport("DoctorsLeaveReport.rpt", "Doctors Leave Report", false, "", dtEmployeeAttendance);

            //            objReportViewer.ShowDialog();

            //        }
            //        else
            //        {
            //            System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //        }
            //    }
            //    // Set cursor as default arrow
            //    Cursor.Current = Cursors.Default;
            //}
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSatelliteInputFields();
        }

        private void chkAllEmp_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (chkAllEmp.Checked)
            {
                ClearSatelliteInputFields();
                cmbLocation.Enabled = false;
                cmbDeparment.Enabled = false;
                cmbDesignation.Enabled = false;
                txtEmployeeCode.Enabled = false;
                cmbJobType.Enabled = false;
                cmbGrade.Enabled = false;
                cmbStatus.Enabled = false;
            }
            else
            {
                cmbLocation.Enabled = true;
                cmbDeparment.Enabled = true;
                cmbDesignation.Enabled = true;
                txtEmployeeCode.Enabled = true;
                cmbJobType.Enabled = true;
                cmbGrade.Enabled = true;
                cmbStatus.Enabled = true;
            }
        }
    }
}