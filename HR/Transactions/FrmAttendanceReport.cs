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
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HRMS
{
    public partial class FrmAttendanceReport : FormExtention
    {
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;

        public FrmAttendanceReport()
        {
            InitializeComponent();
        }


        public FrmAttendanceReport(int MenuID)
        {
            InitializeComponent();
        }
        
        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtEmployeeAttendance = new DataTable();
        DataSet dsEmployeeAttendance = new DataSet();
        DataTable dtManager = new DataTable();
        DataTable dtLeave = new DataTable();
        DataRow  dr;
        string oEmployeeCode;
        object oFromDate;
        object oToDate;
        object oDesignation;
        object oOrganization;
        object oDerpartmentID;
        object oInLocationID;
        object oLeaveType;
        object oOutLocationID;
        object oManagerID;
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        public frmReportViewer objReportViewer = new frmReportViewer();
        
        AttendanceDB objAttendance = new AttendanceDB();
        

        public override void BindCombos()
        {
            if (m_objUser.UserTypeID ==1 || m_objUser.UserID==70)
            {
                Helper.TelerikFillCombo(1, cmbDeparment, 109, m_objUser.BranchID,null,1);
                Helper.TelerikFillCombo(1, cmbLocation, 303, m_objUser.BranchID,null,1);
            }
            else
            {
                //Helper.TelerikFillCombo(1, cmbDeparment, 307, m_objUser.BranchID,m_objUser.EmployeeId.ToString(),1);
                //Helper.TelerikFillCombo(1, cmbLocation, 306, m_objUser.BranchID,m_objUser.EmployeeId.ToString(),1);
                Helper.TelerikFillCombo(1, cmbLocation, 19, m_objUser.BranchID);
                Helper.TelerikFillCombo(1, cmbDeparment, 6, m_objUser.BranchID);

            }

            Helper.TelerikFillCombo(1, cmbLeave, 146, m_objUser.BranchID);
            //Helper.TelerikFillCombo(1, cmbDesignation, 146, m_objUser.BranchID);
        }

        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            GetUserOrganizations();
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            //
            //
            // GetAllDesignation();
            // GetAllAssignLocation();
            // GetAllManager();
            // GetAllLeaveType();
            //lblUserName.Text = Global.dtUserLoginInfo.Rows[0]["username"].ToString();

            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("Employee Attendance Report", 1);
            dictionary.Add("Employee Attendance without Location", 14);
            dictionary.Add("Daily Attendance Report", 2);
            dictionary.Add("Summary Report", 3);
            //dictionary.Add("Attendance Register", 4);
            dictionary.Add("Attendance Register", 5);
            dictionary.Add("Employee Leaves Report", 6);
            dictionary.Add("Leaves With Summary", 7);
            dictionary.Add("Absent Report", 8);
            dictionary.Add("Absent List Report", 9);
            dictionary.Add("Missing IN/OUT Report", 10);
            dictionary.Add("Late Coming Detail Report", 11);
            dictionary.Add("Cancel Leaves Report", 12);
            dictionary.Add("Employee Late Summary Report", 13);
            dictionary.Add("Employee In-Out Report", 18);
           // dictionary.Add("Doctors Leaves Report", 15);
            

            cmbReportType.DisplayMember = "Key";
            cmbReportType.ValueMember = "Value";

            // 'Bind the combobox to dictionary

            cmbReportType.DataSource = new BindingSource(dictionary, null);


            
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

        // private void GetAllManager() 
        // {
        //     dtManager = objAttendance.GetITManagers();
        //     dr = dtManager.NewRow();
        //     dr["EmployeeName"] = "SELECT";
        //     dr["EmployeeID"] = "-1";
        //     dtManager.Rows.InsertAt(dr, 0);
        //     cmbMananger.DataSource = dtManager;
        //     cmbMananger.DisplayMember = "EmployeeName";
        //     cmbMananger.ValueMember = "EmployeeID";
        //     cmbMananger.DataSource = dtManager;
        // }
        //
        // private void GetAllDesignation()
        // {
        //     //SqlConnection conn = new SqlConnection();
        //     ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
        //     //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
        //
        //     if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
        //         Connection.FACEIDConnectionString.Close();
        //
        //     SqlConnection conn = Connection.FACEIDConnectionString;
        //     conn.Open();
        //     SqlCommand cmd2 = new SqlCommand();
        //     cmd2.Connection = conn;
        //     dtDesignation.Rows.Clear();
        //     //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
        //     if(cmbDeparment.Text.ToString().Equals("SELECT"))
        //     cmd2.CommandText = "Select Distinct Designation from Employee  Where Designation is not NULL Order by Designation ASC";
        //     else
        //     cmd2.CommandText = "Select Distinct E.Designation from Employee as E INNER JOIN Department as D ON d.DepartmentID=e.fkDepartmentID Where Designation IS NOT NULL AND E.fkDepartmentID= "+ cmbDeparment.SelectedValue +" Order by Designation ASC";
        //     
        //     SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
        //     //dtUserLogin = new DataTable();
        //     sda2.Fill(dtDesignation);
        //     conn.Close();
        //     dr = dtDesignation.NewRow();
        //     dr["Designation"] = "SELECT";
        //     dr["Designation"] = "SELECT";
        //     dtDesignation.Rows.InsertAt(dr, 0);
        //     cmbDesignation.DataSource = dtDesignation;
        //     cmbDesignation.DisplayMember = "Designation";
        //     cmbDesignation.ValueMember = "Designation";
        //    
        // }

        //
        // private void GetAllAssignLocation()
        // {
        //     //SqlConnection conn = new SqlConnection();
        //     ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
        //     //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
        //     SqlConnection conn = Connection.FACEIDConnectionString;
        //     conn.Open();
        //     SqlCommand cmd2 = new SqlCommand();
        //     cmd2.Connection = conn;
        //
        //     //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
        //     cmd2.CommandText = "SELECT L.Location,lA.LocationID From tblLocationAllocated as la inner join tblLocation as l ON LA.LocationID=L.LocationID WHERE LA.UserID = '" + Convert.ToString(Global.dtUserLoginInfo.Rows[0]["userid"].ToString()) + "' order by l.LocationID";
        //     SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
        //     //dtUserLogin = new DataTable();
        //     sda2.Fill(dtLocation);
        //     conn.Close();
        //     //dr = dtLocation.NewRow();
        //     //dr["Location"] = "Select";
        //     //dr["LocationID"] = -1;
        //     //dtLocation.Rows.InsertAt(dr, 0);
        //     cmbLocation.DataSource = dtLocation;
        //     cmbLocation.DisplayMember = "Location";
        //     cmbLocation.ValueMember = "LocationID";
        //
        // }

        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            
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

                // rdc_do.Load(Application.StartupPath + "\\" + "Reports" +"\\" + reportName);
                rdc_do.Load(ConfigurationManager.AppSettings.Get("HRReportPath").ToString() + "\\" + reportName);
               
              
                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";


                if (cmbReportType.SelectedValue.ToString().Equals("3") || cmbReportType.SelectedValue.ToString().Equals("5") )
                {
                    rdc_do.DataDefinition.FormulaFields["FromDate"].Text = "'" + dtFrom.Value.ToString() + "'";
                    rdc_do.DataDefinition.FormulaFields["ToDate"].Text = "'" + dtTo.Value.ToString() + "'";
                }

                // rdc_do.DataDefinition.FormulaFields["ReportHeader"].Text = CompanyName;

                //////if (!string.IsNullOrEmpty(reportTitle))
                //////{
                //////    // rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "\"" + reportTitle + "\"";
                //////    rdc_do.DataDefinition.FormulaFields["ReportTitle"].Text = "'" + reportTitle + "'";
                //////}
                //////if (IsChkPrintCriteria)
                //////{
                //////    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = "'" + ReportCriteria + "'";
                //////}
                //////else
                //////{
                //////    rdc_do.DataDefinition.FormulaFields["ReportCriteria"].Text = string.Empty;
                //////}

                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
            }


        }


        public ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataSet dsRadAppt)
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

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" +"\\" + reportName);
                //rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);

                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";


                if (cmbReportType.SelectedValue.ToString().Equals("3") || cmbReportType.SelectedValue.ToString().Equals("5"))
                {
                    rdc_do.DataDefinition.FormulaFields["FromDate"].Text = "'" + dtFrom.Value.ToString() + "'";
                    rdc_do.DataDefinition.FormulaFields["ToDate"].Text = "'" + dtTo.Value.ToString() + "'";
                }

               

                rdc_do.SetDataSource(dsRadAppt.Tables[0]);

                rdc_do.Subreports["HRSummaryReport.rpt"].SetDataSource(dsRadAppt.Tables[1]);
                
                return rdc_do;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
            }


        }

        private void cmbDeparment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDeparment.SelectedValue != null)
            {
                if (cmbDeparment.SelectedValue.GetType().Name == "Int32")
                {

                    Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID, cmbDeparment.SelectedValue.ToString(), 1);
                }
            }
        }

        // private void llUpdateScreen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        // {
        //     
        //     frmRousterUpdate objfrmRousterUpdate = new frmRousterUpdate();
        //     objfrmRousterUpdate.Show();
        // }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        // {
        //     frmEmployeeLocationInsert objfrmEmployeeLocationUpdate = new frmEmployeeLocationInsert();
        //     objfrmEmployeeLocationUpdate.Show();
        // }

      

        private void radDropDownList1_SelectedIndexChanged_1(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbReportType.SelectedValue.ToString().Equals("6") || cmbReportType.SelectedValue.ToString().Equals("7"))
            {
                cmbLeave.Visible = true;
                lblLeave.Visible = true;
                cmbDesignation.Visible = true;
                lblDesignation.Visible = true;
            }
            else
            {
                cmbLeave.Visible = false;
                lblLeave.Visible = false;
                cmbDesignation.Visible = false;
                lblDesignation.Visible = false;
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                
                IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);


                if (cmbLocation.SelectedValue.ToString().Equals("0"))
                {
                    oInLocationID = System.DBNull.Value.ToString();
                    oOutLocationID = System.DBNull.Value.ToString();
                }
                else
                {
                    oInLocationID = cmbLocation.SelectedValue.ToString();

                    if (dtFrom.Value.Date == DateTime.Now.Date)
                        oOutLocationID = System.DBNull.Value.ToString();
                    else
                        oOutLocationID = cmbLocation.SelectedValue.ToString();
                }
                if (cmbOrganization.SelectedValue != null)
                {
                    oOrganization = cmbOrganization.SelectedValue.ToString();
                }
                else
                {
                    oOrganization = System.DBNull.Value.ToString();
                }
                if (cmbDeparment.SelectedValue.ToString().Equals("0"))
                    oDerpartmentID = System.DBNull.Value;

                else
                    oDerpartmentID = cmbDeparment.SelectedValue.ToString();

                
                if (cmbLeave.SelectedValue.ToString().Equals("0"))
                    oLeaveType = System.DBNull.Value;
                
                else
                    oLeaveType = cmbLeave.SelectedValue.ToString();

                // if (cmbMananger.SelectedValue.ToString().Equals("2606"))
                //     oManagerID = System.DBNull.Value;
                //
                // else
                //     oManagerID = cmbMananger.SelectedValue.ToString();

                //
                if (cmbDesignation.SelectedValue == null|| cmbDesignation.SelectedValue.ToString().Equals("0"))
                    oDesignation = System.DBNull.Value;

                else
                    oDesignation = cmbDesignation.SelectedValue.ToString();


                if (txtEmployeeCode.Text.Trim() == string.Empty)
                    oEmployeeCode = System.DBNull.Value.ToString();
                else
                    oEmployeeCode = txtEmployeeCode.Text.Trim();

                //   if (chkFrom.Checked)
                oFromDate = Convert.ToDateTime(dtFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00");

                //else
                //    oFromDate = System.DBNull.Value;

                //if (chkTo.Checked)
                oToDate = Convert.ToDateTime(dtTo.Value.ToString("yyyy-MM-dd") + " 23:59:59");
                // oToDate = Convert.ToDateTime("2018-10-31 23:59:59 PM");
                //else
                //    oToDate = System.DBNull.Value;

                // Set cursor as hourglass
                Cursor.Current = Cursors.WaitCursor;

                // Execute your time-intensive hashing code here...


                AddReportAudtis();
              
                if (cmbReportType.SelectedValue.ToString().Equals("1"))
                {
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendance.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("2"))
                {
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID,oOutLocationID, oManagerID);
                    dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendanceDetail.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("4"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeAttendanceRegisterReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptEmployeeAttendanceRegister.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }



                if (cmbReportType.SelectedValue.ToString().Equals("5"))
                {

                    dsEmployeeAttendance = objAttendance.GetEmployeeAttendanceCrossTabReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

                    if (dsEmployeeAttendance.Tables[0].Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeHRReport.rpt", "Employee Attendance Report", false, "", dsEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }



                if (cmbReportType.SelectedValue.ToString().Equals("3"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeSummaryReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oOrganization);


                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {

                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeSummaryReport.rpt", "Employee Summary Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {

                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("6"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType, oOrganization);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeave.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeave.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();



                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("7"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeaveSummary.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("8"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeAbsentRegisterReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptEmployeeAbsentRegister.rpt", "Employee Absent Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("9"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeAbsentReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAbsent.rpt", "Employee Absent Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("10"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeMissingINOuTAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeMissingINOutReport.rpt", "Employee MIssing In/Out Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("11"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeLateComingReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateReport.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("12"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeCancelLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType, null);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeCancelLeave.rpt", "Employee Cancel Leave Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("13"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeLateComingReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateSummaryReport.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLateSummaryReportII.rpt", "Employee Late Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("14"))
                {
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    dtEmployeeAttendance = objAttendance.GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendanceWIthoutLocation.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("15"))
                {

                    dtEmployeeAttendance = objAttendance.GetDoctorLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("DoctorsLeaveReport.rpt", "Doctors Leave Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                if (cmbReportType.SelectedValue.ToString().Equals("18"))
                {
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    dtEmployeeAttendance = objAttendance.GetEmployeeInOutReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
                    // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeInOutReport.rpt", "Employee In Out Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }
                // Set cursor as default arrow
                Cursor.Current = Cursors.Default;
            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }

        }

        

        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.SelectedIndex > 0)
            {
                Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID,cmbDeparment.SelectedValue.ToString(),1);
                //cmbDesignation.SelectedIndex = 0;
            }
        }


        private void AddReportAudtis()
        {

            try
            {

                ReportAudits objReportAudits = new ReportAudits();
                ReportAuditsDB objReportAuditsdb = new ReportAuditsDB();

                objReportAudits.LoginID = m_objUser.LoginName;// Global.dtUserLoginInfo.Rows[0]["userlogin"].ToString();
                objReportAudits.UserID = m_objUser.UserID;// Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                objReportAudits.UserName = m_objUser.EmployeeName;// Global.dtUserLoginInfo.Rows[0]["userName"].ToString();
                objReportAudits.EmpID = m_objUser.EmployeeId;//Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["fkemployeeid"].ToString());
                objReportAudits.ActivityTime = System.DBNull.Value;
                objReportAudits.InsertedOn = System.DBNull.Value;

                objReportAudits.ParamEmployee = oEmployeeCode;
                objReportAudits.ParamLocation = oInLocationID;
                if (cmbDeparment.SelectedValue.ToString().Equals("0"))
                    objReportAudits.ParamDepartment = System.DBNull.Value;

                else
                    objReportAudits.ParamDepartment = cmbDeparment.Text;
                objReportAudits.ParamFromDate = oFromDate;
                objReportAudits.ParamToDate = oToDate;
                objReportAudits.ParamDesignation = oDesignation;
                objReportAudits.ParamReport = cmbReportType.Text;
                if (cmbLeave.SelectedValue.ToString().Equals("SELECT"))
                    objReportAudits.ParamLeaveType = System.DBNull.Value;

                else
                    objReportAudits.ParamLeaveType = cmbLeave.Text;
                objReportAuditsdb.InsertReportAudits(objReportAudits);
            }
            catch (Exception ex)
            {

            }
        }
    }
   
}
