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
    public partial class frmCandidateReport : MetroFramework.Forms.MetroForm
    {
        public frmCandidateReport()
        {
            InitializeComponent();
        }


        public frmCandidateReport(int MenuID)
        {
            InitializeComponent();
        }
        
        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtReports = new DataTable();
        DataSet dsEmployeeAttendance = new DataSet();
        DataTable dtManager = new DataTable();
        DataTable dtLeave = new DataTable();
        DataRow  dr;
        
        object oFromDate;
        object oToDate;
        object oSubmissionMode;
        object oPositionID;
        object oCandidate;
        object oCNIC;
        object oFromApply;
        object oToApply;
        object oDomicileID;
        public frmReportViewer objReportViewer = new frmReportViewer();

        CandidateDB objCandidateDB = new CandidateDB();
       
        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            GetAllPosition();
            GetAllSubmission();
            FillCombo(cmbDomicile, 29, 0);
            GetAllAppliedDate();

           chkFrom.Checked = chkTo.Checked = false;
           dtTo.Enabled = dtFrom.Enabled = false;
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("Candidate Report", 1);
            dictionary.Add("Candidate Report Enter by", 2);
           

            cmbReportType.DisplayMember = "Key";
            cmbReportType.ValueMember = "Value";


            cmbReportType.DataSource = new BindingSource(dictionary, null);

           

            
        }


        private void GetAllPosition()
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;



            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 27);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = -1;
            dr["Key"] = "SELECT";
            dt.Rows.InsertAt(dr, 0);
            cmbPosition.DataSource = dt;
            cmbPosition.ValueMember = "Value";
            cmbPosition.DisplayMember = "Key";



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


        private void GetAllSubmission()
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;



            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 25);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = -1;
            dr["Key"] = "SELECT";
            dt.Rows.InsertAt(dr, 0);
            cmbSubmission.DataSource = dt;
            cmbSubmission.ValueMember = "Value";
            cmbSubmission.DisplayMember = "Key";



           

        }



        private void GetAllAppliedDate()
        {
            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
            cmd2.Connection = conn;



            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.Parameters.AddWithValue("@type", 28);
            SqlDataAdapter da = new SqlDataAdapter(cmd2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dr = dt.NewRow();
            dr["Value"] = System.DBNull.Value;
            dr["Key"] = System.DBNull.Value;
            dt.Rows.InsertAt(dr, 0);
            cmbAppliedAgainst.DataSource = dt;
            cmbAppliedAgainst.ValueMember = "Value";
            cmbAppliedAgainst.DisplayMember = "Key";



           

        }


   


      

        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            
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

        //
        // private void llUpdateScreen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        // {
        //     
        //     frmRousterUpdate objfrmRousterUpdate = new frmRousterUpdate();
        //     objfrmRousterUpdate.Show();
        // }

        


        private void radButton1_Click(object sender, EventArgs e)
        {
           


            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);




            if (cmbPosition.SelectedValue.ToString().Equals("-1"))
                oPositionID = null;

            else
                oPositionID = cmbPosition.SelectedValue.ToString();






            if (cmbSubmission.SelectedValue.ToString().Equals("-1"))
                oSubmissionMode = null;

            else
                oSubmissionMode = cmbSubmission.SelectedValue.ToString();


            if (txtName.Text.Trim() == string.Empty)
                oCandidate = null;
            else
                oCandidate = txtName.Text.Trim();


            if (txtCNIC.Text.Trim() == string.Empty)
                oCNIC = null;
            else
                oCNIC = txtCNIC.Text.Trim();

               if (chkFrom.Checked)
            oFromDate = Convert.ToDateTime(dtFrom.Value.ToString("yyyy-MM-dd") + " 00:00:00");

            else
               oFromDate = System.DBNull.Value;

            if (chkTo.Checked)
                 oToDate = Convert.ToDateTime(dtTo.Value.ToString("yyyy-MM-dd") + " 23:59:59");
            //oToDate = Convert.ToDateTime("2018-10-31 23:59:59 PM");
            else
                 oToDate = System.DBNull.Value;



            if (cmbAppliedAgainst.SelectedValue == System.DBNull.Value)
            {
                oFromApply = null;
               
            }
            else
            {
                oFromApply = cmbAppliedAgainst.SelectedValue;
               
            }
            if (cmbDomicile.SelectedValue.ToString().Equals("-1"))
            {
                oDomicileID = null;

            }
            else
            {
                oDomicileID = cmbDomicile.SelectedValue;

            }
            // Set cursor as hourglass
            Cursor.Current = Cursors.WaitCursor;

            // Execute your time-intensive hashing code here...


           // AddReportAudtis();
          
            if (cmbReportType.SelectedValue.ToString().Equals("1"))
            {

                dtReports = objCandidateDB.GetAllCandidateReport(null, oCandidate, null, oFromDate, oToDate, null, oCNIC, null, oPositionID, oSubmissionMode, null,null,null,oFromApply, oDomicileID);

                if (dtReports.Rows.Count > 0)
                {



                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptCandidateReport.rpt", "Candidate Report",false,"", dtReports);

                    objReportViewer.ShowDialog();

                }
                else
                {
                    System.Windows.Forms.MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
            }


            if (cmbReportType.SelectedValue.ToString().Equals("2"))
            {

                dtReports = objCandidateDB.GetAllCandidateReport(null, oCandidate, null, oFromDate, oToDate, null, oCNIC, null, oPositionID, oSubmissionMode, null, null, null, oFromApply, oDomicileID);

                if (dtReports.Rows.Count > 0)
                {



                    objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptCandidateReportEnterby.rpt", "Candidate Report", false, "", dtReports);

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

                objReportAudits.ParamEmployee = oCandidate;
                objReportAudits.ParamLocation = oCNIC;
                
                 objReportAudits.ParamDepartment = System.DBNull.Value;

                
                objReportAudits.ParamFromDate = oFromDate;
                objReportAudits.ParamToDate = oToDate;
                objReportAudits.ParamDesignation = oSubmissionMode;
                objReportAudits.ParamReport = cmbReportType.Text;
               
                objReportAudits.ParamLeaveType = System.DBNull.Value;

                
                objReportAuditsdb.InsertReportAudits(objReportAudits);
            }
            catch (Exception ex)
            {

            }
        }

      

        public static void FillCombo(Telerik.WinControls.UI.RadDropDownList cb, int type, int thirdParameter)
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

                DataRow dr;
                dr = dt.NewRow();
                dr["Value"] = -1;
                dr["Key"] = "Please Select an Option";
                dt.Rows.InsertAt(dr, 0);

                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkFrom_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkFrom.Checked)
            {
                dtFrom.Enabled = true;

            }
            else
            {
                dtFrom.Enabled = false;
                dtFrom.ResetText();

            }
        }

        private void chkTo_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkTo.Checked)
            {
                dtTo.Enabled = true;

            }
            else
            {
                dtTo.Enabled = false;
                dtTo.ResetText();

            }
        }

      
    }
   
}
