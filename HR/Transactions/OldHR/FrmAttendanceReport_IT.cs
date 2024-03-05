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
namespace HRMS
{
    public partial class FrmAttendanceReport_IT : Form
    {
        public FrmAttendanceReport_IT()
        {
            InitializeComponent();
        }


        public FrmAttendanceReport_IT(int MenuID)
        {
            InitializeComponent();
        }
        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtEmployeeAttendance = new DataTable();
        DataTable dtManager = new DataTable();
        DataRow  dr;
        string oEmployeeCode;
        object oFromDate;
        object oToDate;
        object oDesignation;
        object oDerpartmentID;
        object oInLocationID;
        object oOutLocationID;
        object oManagerID;
        public frmReportViewer objReportViewer = new frmReportViewer();
        Attendance objAttendance = new Attendance();
        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllDepartment();
            GetAllDesignation();
            GetAllAssignLocation();
            GetAllManager();
            lblUserName.Text = Global.dtUserLoginInfo.Rows[0]["username"].ToString();

            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("Employee Attendance", 1);
            dictionary.Add("Daily Attendance", 2);
            if (Global.dtUserLoginInfo.Rows[0]["username"].ToString() == "MIR KHAN BROHI")
            {
                dictionary.Add("Employee Summary", 3);
            }
           // dictionary.Add("Summary Report", 4);
            if (Global.dtUserLoginInfo.Rows[0]["username"].ToString() == "MUHAMMAD TARIQ")
            {
                dictionary.Add("Comparison Report", 5);
            }
            // 'Initialize DisplayMember and ValueMember of an existing combobox to be filled with dictionary values

            cmbReportType.DisplayMember = "Key";
            cmbReportType.ValueMember = "Value";

            // 'Bind the combobox to dictionary

            cmbReportType.DataSource = new BindingSource(dictionary, null);

            //if (lblUserName.Text == "BAQAR NAQVI" || lblUserName.Text == "HYDER ALI")
            //{
            //    cmbDeparment.SelectedValue == 24;
            //}
        }


        private void GetAllDepartment() 
        {
            //////SqlConnection conn = new SqlConnection();
            ////////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Where DepartmentID = 24 Order by DepartmentName ASC";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtDepartment);
            conn.Close();
            //dr = dtDepartment.NewRow();
            //dr["DepartmentName"] = "SELECT";
            //dr["DepartmentID"] = -1;
            //dtDepartment.Rows.InsertAt(dr, 0);
            cmbDeparment.DataSource = dtDepartment;
            cmbDeparment.DisplayMember = "DepartmentName";
            cmbDeparment.ValueMember = "DepartmentID";
           
        }

        private void GetAllManager() 
        {
            dtManager = objAttendance.GetITManagers();

            dr = dtManager.NewRow();
            //dtManager.DefaultView.RowFilter = "EmployeeName = '" + Global.dtUserLoginInfo.Rows[0]["username"].ToString() + "'";

            dr["EmployeeName"] = "SELECT";
            dr["EmployeeID"] = "-1";
            dtManager.Rows.InsertAt(dr, 0);

            //cmbMananger.DataSource = dtManager;
            cmbMananger.DisplayMember = "EmployeeName";
            cmbMananger.ValueMember = "EmployeeID";
            cmbMananger.DataSource = dtManager;
            if (Global.dtUserLoginInfo.Rows[0]["username"].ToString() == "SYED MUHAMMAD RAZA ABBAS")
            {
                cmbMananger.Enabled = true;
            }
            else 
            {
                cmbMananger.Enabled = false;
                cmbMananger.SelectedIndex = cmbMananger.FindStringExact(Global.dtUserLoginInfo.Rows[0]["username"].ToString());
            }
            
           
        }

        private void GetAllDesignation()
        {
            ////SqlConnection conn = new SqlConnection();
            //////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            ////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            if(cmbDeparment.Text.ToString().Equals("Select"))
            cmd2.CommandText = "Select Distinct Designation from Employee  Where Designation is not NULL Order by Designation ASC";
            else
            cmd2.CommandText = "Select Distinct E.Designation from Employee as E INNER JOIN Department as D ON d.DepartmentID=e.fkDepartmentID Where Designation IS NOT NULL AND E.fkDepartmentID= "+ cmbDeparment.SelectedValue +"Order by Designation ASC";
            
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtDesignation);
            conn.Close();
            dr = dtDesignation.NewRow();
            dr["Designation"] = "SELECT";
            dr["Designation"] = "SELECT";
            dtDesignation.Rows.InsertAt(dr, 0);
            cmbDesignation.DataSource = dtDesignation;
            cmbDesignation.DisplayMember = "Designation";
            cmbDesignation.ValueMember = "Designation";
           
        }


        private void GetAllAssignLocation()
        {
            //////SqlConnection conn = new SqlConnection();
            ////////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "SELECT L.Location,lA.LocationID From tblLocationAllocated as la inner join tblLocation as l ON LA.LocationID=L.LocationID WHERE LA.UserID = '" + Convert.ToString(Global.dtUserLoginInfo.Rows[0]["userid"].ToString()) + "' order by l.LocationID";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtLocation);
            conn.Close();
            //dr = dtLocation.NewRow();
            //dr["Location"] = "Select";
            //dr["LocationID"] = -1;
            //dtLocation.Rows.InsertAt(dr, 0);
            cmbLocation.DataSource = dtLocation;
            cmbLocation.DisplayMember = "Location";
            cmbLocation.ValueMember = "LocationID";

        }

        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);


            if (cmbLocation.SelectedValue.ToString().Equals("-1"))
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

            if (cmbDeparment.SelectedValue.ToString().Equals("-1"))
                oDerpartmentID = System.DBNull.Value;

            else
                oDerpartmentID = cmbDeparment.SelectedValue.ToString();



            if (cmbMananger.SelectedValue.ToString().Equals("-1"))
                oManagerID = System.DBNull.Value;

            else
                oManagerID = cmbMananger.SelectedValue.ToString();


            if (cmbDesignation.SelectedValue.ToString().Equals("SELECT"))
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
                    if (Global.dtUserLoginInfo.Rows[0]["username"].ToString() == "MUHAMMAD SIRAJ MUNEER")
                    {
                        dtEmployeeAttendance = objAttendance.GetNetworkEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                        ////dtEmployeeAttendance = GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    }
                    else if (cmbMananger.SelectedValue.ToString() == "2606")
                    {
                        dtEmployeeAttendance = objAttendance.GetUnderHODITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                        ////dtEmployeeAttendance = GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    }
                    else 
                    
                    {
                        dtEmployeeAttendance = objAttendance.GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    
                    }
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {

                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendance_IT.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

                        objReportViewer.ShowDialog();

                    }
                    else
                    {
                    System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }


                if (cmbReportType.SelectedValue.ToString().Equals("2"))
                {
                    if (Global.dtUserLoginInfo.Rows[0]["username"].ToString() == "MUHAMMAD SIRAJ MUNEER")
                    {
                        dtEmployeeAttendance = objAttendance.GetNetworkEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                        ////dtEmployeeAttendance = GetEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                    }
                     else if(cmbMananger.SelectedValue.ToString() == "2606")
                    {
                        dtEmployeeAttendance = objAttendance.GetUnderHODITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    }
                    else
                    {
                        dtEmployeeAttendance = objAttendance.GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    }
                   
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


                if (cmbReportType.SelectedValue.ToString().Equals("3"))
                {

                    dtEmployeeAttendance = objAttendance.GetEmployeeSummaryReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, null, null);

                    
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

                    dtEmployeeAttendance = objAttendance.GetAttendanceComparisonReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);

                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {



                        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("AttendanceComparison.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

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


        public void GetITReport()
        {
            //object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object locationID = null, object MananagerID = null
            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            DataSet ds = new DataSet();
            string SQL = "EXEC	 [dbo].[usp_GetITEmployeeAttandence] @FromDate = N'2018-11-01 00:00:00', @ToDate = N'2018-11-01 23:59:59',@EmployeeCode = NULL,@DepartmentID = NULL,@Designation = NULL,@LocationID = NULL,@ManagerID = 2953";

            // string SQL = "EXEC usp_GetITEmployeeAttandence '2018-11-01 00:00:00','2018-11-01 23:59:59',Null,NULL,NULL,NULL,2953";
            SqlCommand cmd = new SqlCommand(SQL, dbConn);
            //cmd.CommandType = CommandType.StoredProcedure;
            dbConn.Open();
            cmd.CommandTimeout = 0;
            SqlDataAdapter dbAdapter = new SqlDataAdapter(cmd);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                System.Windows.Forms.MessageBox.Show(string.Format("{0}", reader[0]));
            }


        }




        public  ReportDocument LoadReport(string reportName, string reportTitle, bool IsChkPrintCriteria, string ReportCriteria, DataTable dtRadAppt)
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

                if (cmbReportType.SelectedValue.ToString().Equals("3"))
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

    

        private void cmbDeparment_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cmbDeparment.SelectedIndex != 0 )
            //{
            //    SqlConnection conn = new SqlConnection();
            //    conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();

            //    conn.Open();
            //    SqlCommand cmd2 = new SqlCommand();
            //    cmd2.Connection = conn;

            //    //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";



            //    cmd2.CommandText = "Select Distinct E.Designation from Employee as E INNER JOIN Department as D ON d.DepartmentID=e.fkDepartmentID Where Designation IS NOT NULL AND E.fkDepartmentID= " + cmbDeparment.SelectedValue + "Order by Designation ASC";
            //    dtDesignation.Clear();
            //    SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //    //dtUserLogin = new DataTable();
            //    sda2.Fill(dtDesignation);
            //    conn.Close();
            //    dr = dtDesignation.NewRow();
            //    dr["Designation"] = "Select";
            //    dr["Designation"] = "Select";
            //    dtDesignation.Rows.InsertAt(dr, 0);
            //    cmbDesignation.DataSource = dtDesignation;
            //    cmbDesignation.DisplayMember = "Designation";
            //    cmbDesignation.ValueMember = "Designation";
            //}
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void AddReportAudtis()
        {

            try
            {

                ReportAudits objReportAudits = new ReportAudits();
                ReportAuditsDB objReportAuditsdb = new ReportAuditsDB();

                objReportAudits.LoginID = Global.dtUserLoginInfo.Rows[0]["userlogin"].ToString();
                objReportAudits.UserID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                objReportAudits.UserName = Global.dtUserLoginInfo.Rows[0]["userName"].ToString();
                objReportAudits.EmpID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["fkemployeeid"].ToString());
                objReportAudits.Terminal = System.Windows.Forms.SystemInformation.ComputerName;
                objReportAudits.TerminalIP = Global.GetLocalIPAddress();
                objReportAudits.ActivityTime = System.DBNull.Value;
                objReportAudits.InsertedOn = System.DBNull.Value;

                objReportAudits.ParamEmployee = oEmployeeCode;
                objReportAudits.ParamLocation = oInLocationID;
                if (cmbDeparment.SelectedValue.ToString().Equals("-1"))
                    objReportAudits.ParamDepartment = System.DBNull.Value;

                else
                    objReportAudits.ParamDepartment = cmbDeparment.Text;
                objReportAudits.ParamFromDate = oFromDate;
                objReportAudits.ParamToDate = oToDate;
                objReportAudits.ParamDesignation = oDesignation;
                objReportAudits.ParamReport = cmbReportType.Text;
                
                objReportAudits.ParamLeaveType = System.DBNull.Value;

                
                objReportAuditsdb.InsertReportAudits(objReportAudits);
            }
            catch (Exception ex)
            {

            }
        }
       

        
}
   
}
