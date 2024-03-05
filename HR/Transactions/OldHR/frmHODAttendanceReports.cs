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
using System.Net;

namespace HRMS
{
    public partial class frmHODAttendanceReports : MetroFramework.Forms.MetroForm
    {
        public frmHODAttendanceReports()
        {
            InitializeComponent();
        }


        public frmHODAttendanceReports(int MenuID)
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
        object oDerpartmentID;
        object oInLocationID;
        object oLeaveType;
        object oOutLocationID;
        object oManagerID;
        public frmReportViewer objReportViewer = new frmReportViewer();
        
        Attendance objAttendance = new Attendance();
       
        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            GetAllDepartment();
            //    GetAllDesignation();
            GetAllDepartmentHOD();
            GetAllAssignLocation();
            GetAllManager();
            GetAllLeaveType();
            lblUserName.Text = Global.dtUserLoginInfo.Rows[0]["username"].ToString();

            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("Employee Attendance Report", 1);
            //////////dictionary.Add("Employee Attendance without Location", 14);
            //////////dictionary.Add("Daily Attendance Report", 2);
            //////////dictionary.Add("Summary Report", 3);
            ////////////dictionary.Add("Attendance Register", 4);
            //////////dictionary.Add("Attendance Register", 5);
            //////////dictionary.Add("Employee Leaves Report", 6);
            //////////dictionary.Add("Leaves With Summary", 7);
            //////////dictionary.Add("Absent Report", 8);
            //////////dictionary.Add("Absent List Report", 9);
            //////////dictionary.Add("Missing IN/OUT Report", 10);
            //////////dictionary.Add("Late Coming Detail Report", 11);
            //////////dictionary.Add("Cancel Leaves Report", 12);
            //////////dictionary.Add("Employee Late Summary Report", 13);
            //////////dictionary.Add("Employee In-Out Report", 18);
           // dictionary.Add("Doctors Leaves Report", 15);
            // 'Initialize DisplayMember and ValueMember of an existing combobox to be filled with dictionary values

            cmbReportType.DisplayMember = "Key";
            cmbReportType.ValueMember = "Value";

            // 'Bind the combobox to dictionary

            cmbReportType.DataSource = new BindingSource(dictionary, null);

            //if (lblUserName.Text == "BAQAR NAQVI" || lblUserName.Text == "HYDER ALI")
            //{
            //    cmbDeparment.SelectedValue == 24;
            //}
            //DataTable dtb = objAttendance.GetControlVisible(this.Name, "llUpdateScreen", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());

            //if(dtb.Rows.Count>0)
            //{
            //bool visible = Convert.ToBoolean(dtb.Rows[0][0]);
            //llUpdateScreen.Visible = visible;
            //}

            
        }


        private void GetAllDepartment() 
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;

            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;


            
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 12);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = -1;
            dr["Key"] = "SELECT";
            dt.Rows.InsertAt(dr, 0);
            cmbDeparment.DataSource = dt;
            cmbDeparment.ValueMember = "Value";
            cmbDeparment.DisplayMember = "Key";

           

            //////////cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            ////////cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Order by DepartmentName ASC";
            ////////SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //////////dtUserLogin = new DataTable();
            ////////sda2.Fill(dtDepartment);
            ////////conn.Close();
            ////////dr = dtDepartment.NewRow();
            ////////dr["DepartmentName"] = "SELECT";
            ////////dr["DepartmentID"] = -1;
            ////////dtDepartment.Rows.InsertAt(dr, 0);
            ////////cmbDeparment.DataSource = dtDepartment;
            ////////cmbDeparment.DisplayMember = "DepartmentName";
            ////////cmbDeparment.ValueMember = "DepartmentID";
           
        }



        private void GetAllDepartmentHOD()
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;

            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;



            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 31);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = -1;
            dr["Key"] = "SELECT";
            dt.Rows.InsertAt(dr, 0);
            cmbHOD.DataSource = dt;
            cmbHOD.ValueMember = "Value";
            cmbHOD.DisplayMember = "Key";



            //////////cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            ////////cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Order by DepartmentName ASC";
            ////////SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //////////dtUserLogin = new DataTable();
            ////////sda2.Fill(dtDepartment);
            ////////conn.Close();
            ////////dr = dtDepartment.NewRow();
            ////////dr["DepartmentName"] = "SELECT";
            ////////dr["DepartmentID"] = -1;
            ////////dtDepartment.Rows.InsertAt(dr, 0);
            ////////cmbDeparment.DataSource = dtDepartment;
            ////////cmbDeparment.DisplayMember = "DepartmentName";
            ////////cmbDeparment.ValueMember = "DepartmentID";

        }
        private void GetAllDepartmentWiseHOD(int thirdParameter)
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;

            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;



            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 30);
            cmd2.Parameters.AddWithValue("@thirdParam", thirdParameter);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = -1;
            dr["Key"] = "SELECT";
            dt.Rows.InsertAt(dr, 0);
            cmbHOD.DataSource = dt;
            cmbHOD.ValueMember = "Value";
            cmbHOD.DisplayMember = "Key";



            //////////cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            ////////cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Order by DepartmentName ASC";
            ////////SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //////////dtUserLogin = new DataTable();
            ////////sda2.Fill(dtDepartment);
            ////////conn.Close();
            ////////dr = dtDepartment.NewRow();
            ////////dr["DepartmentName"] = "SELECT";
            ////////dr["DepartmentID"] = -1;
            ////////dtDepartment.Rows.InsertAt(dr, 0);
            ////////cmbDeparment.DataSource = dtDepartment;
            ////////cmbDeparment.DisplayMember = "DepartmentName";
            ////////cmbDeparment.ValueMember = "DepartmentID";

        }

      
        private void GetAllLeaveType()
        {
            try
            {
                ////SqlConnection conn = new SqlConnection();
                //////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
                ////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
                SqlConnection conn = Connection.FACEIDConnectionString;
                conn.Open();
                SqlCommand cmd2 = new SqlCommand();
                cmd2.Connection = conn;

                //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
                cmd2.CommandText = "Select LeaveType from tblLeaveType Where IsActive = 'true' ";
                SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
                //dtUserLogin = new DataTable();
                sda2.Fill(dtLeave);
                conn.Close();
                dr = dtLeave.NewRow();
                dr["LeaveType"] = "SELECT";

                dtLeave.Rows.InsertAt(dr, 0);
                cmbLeave.DataSource = dtLeave;
                cmbLeave.DisplayMember = "LeaveType";
                cmbLeave.ValueMember = "LeaveType";
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
            }

        }

        private void GetAllManager() 
        {
            dtManager = objAttendance.GetITManagers();
            dr = dtManager.NewRow();
            dr["EmployeeName"] = "SELECT";
            dr["EmployeeID"] = "-1";
            dtManager.Rows.InsertAt(dr, 0);
            cmbMananger.DataSource = dtManager;
            cmbMananger.DisplayMember = "EmployeeName";
            cmbMananger.ValueMember = "EmployeeID";
            cmbMananger.DataSource = dtManager;
        }

        private void GetAllDesignation()
        {
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;

            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;
            dtDesignation.Rows.Clear();
            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            if(cmbDeparment.Text.ToString().Equals("SELECT"))
            cmd2.CommandText = "Select Distinct Designation from Employee  Where Designation is not NULL Order by Designation ASC";
            else
            cmd2.CommandText = "Select Distinct E.Designation from Employee as E INNER JOIN Department as D ON d.DepartmentID=e.fkDepartmentID Where Designation IS NOT NULL AND E.fkDepartmentID= "+ cmbDeparment.SelectedValue +" Order by Designation ASC";
            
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
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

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

        
        public void GetITReport()
        {
            //object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object locationID = null, object ManagerID = null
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

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" +"\\" + reportName);
               //rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);
              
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
            
        }

        private void llUpdateScreen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            frmRousterUpdate objfrmRousterUpdate = new frmRousterUpdate();
            objfrmRousterUpdate.Show();
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmEmployeeLocationInsert objfrmEmployeeLocationUpdate = new frmEmployeeLocationInsert();
            objfrmEmployeeLocationUpdate.Show();
        }

      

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
           


            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);

            if (cmbLocation.ValueMember != string.Empty)
            {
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
            }

            if (cmbDeparment.SelectedValue.ToString().Equals("-1"))
                oDerpartmentID = System.DBNull.Value;

            else
                oDerpartmentID = cmbDeparment.SelectedValue.ToString();


            if (cmbLeave.SelectedValue.ToString().Equals("SELECT"))
                oLeaveType = System.DBNull.Value;

            else
                oLeaveType = cmbLeave.SelectedValue.ToString();

            if (cmbMananger.SelectedValue.ToString().Equals("2606"))
                oManagerID = System.DBNull.Value;

            else
                oManagerID = cmbMananger.SelectedValue.ToString();


            if (cmbDesignation.ValueMember != string.Empty)
            {
                if (cmbDesignation.SelectedValue.ToString().Equals("-1"))
                    oDesignation = System.DBNull.Value;

                else
                    oDesignation = cmbDesignation.SelectedValue.ToString();

            }
            else
            {
                oDesignation = System.DBNull.Value;
            }

            ////if (txtEmployeeCode.Text.Trim() == string.Empty)
            ////    oEmployeeCode = System.DBNull.Value.ToString();
            ////else
            ////    oEmployeeCode = txtEmployeeCode.Text.Trim();


            if (cmbHOD.SelectedValue.ToString().Equals("-1"))
                oEmployeeCode = System.DBNull.Value.ToString();
            else
                oEmployeeCode = cmbHOD.SelectedValue.ToString();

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
                dtEmployeeAttendance = objAttendance.GetEmployeeHODAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID);
                // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLocationID);
                // dtEmployeeAttendance = GetITEmployeeAttandenceReport();
                if (dtEmployeeAttendance.Rows.Count > 0)
                {



                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeAttendanceHOD.rpt", "Employee Attendance Report", false, "", dtEmployeeAttendance);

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

                dtEmployeeAttendance = objAttendance.GetEmployeeSummaryReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, null);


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

                dtEmployeeAttendance = objAttendance.GetEmployeeLeaveReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oLeaveType);

                if (dtEmployeeAttendance.Rows.Count > 0)
                {



                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport("EmployeeLeave.rpt", "Employee Leave Report", false, "", dtEmployeeAttendance);

                    objReportViewer.ShowDialog();

                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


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

        private void cmbDesignation_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
           
        }

        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.SelectedValue != null)
            {
                if (cmbDeparment.SelectedValue.GetType().Name == "Int32" && cmbDeparment.SelectedValue.ToString() != "-1")
                {
                    int departmentId = Int32.Parse(cmbDeparment.SelectedValue.ToString());
                    FillCombo(cmbDesignation, 11, departmentId);
                    GetAllDepartmentWiseHOD(departmentId);
                }
                else 
                {
                    GetAllDepartmentHOD();
                }
            }
        }

        public void FillCombo(Telerik.WinControls.UI.RadDropDownList cb, int type, int thirdParameter)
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
                dr = dt.NewRow();
                dr["Value"] = -1;
                dr["Key"] = "SELECT";
                dt.Rows.InsertAt(dr, 0);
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
