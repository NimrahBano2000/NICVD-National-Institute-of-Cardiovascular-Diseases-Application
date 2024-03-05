using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

#region Comment Section

/*
SP used
*******************************
usp_GetEmployeeDetails
usp_GetEmployeePGSection
usp_GetLeaveBalance 
usp_GetMasterLeaveInfo
usp_SaveEmployeeLeave
usp_SaveMaternityLeave
usp_getMaternetityLeaveCount
usp_getMaternetityLeavesGrid
usp_GetLeaveForCancel
usp_SearchEmployees
usp_LeaveCancellationExecution
usp_isHistoricLeaveEntry
usp_getDuplicateLeaveEntry *
usp_getAttendanceOnLeaveEntry*
usp_checkTrainingforEmployee*
usp_GetAllDepartment*
usp_UpdateEmployeeTrainings
************************9******
columns added to Leave table => ApplicationID , TerminalID ,TerminalIP, isDeleted, cancelledBy, cancelledOn, cancelTerminal
column added to attUser table => userof
column added to Employee table => isPGActive(bit),employeeUpdateLog(varchar500)
Master Table created additional to the database
*******************************
tblLeaveMaster
tblDoctorDutyTransfer
*******************************
MenuTable rights - tblLocationAllocated for users
*/

#endregion

namespace HRMS
{
    public partial class frmLeave : MetroFramework.Forms.MetroForm
    {
        #region Global Variables

        //readonly string cs = ConfigurationManager.ConnectionStrings["TestConnectionString"].ConnectionString;
        readonly string cs = Connection.FACEIDConnectionString.ConnectionString;

        // SqlConnection conn = Connection.FACEIDConnectionString;

        private int empStatus;
        private int flag;
        string items;
        int maternityLeaveCount = 0;
        private int maternityMaxDays;
        public string EMPID
        {
            get { return txtEmpID.Text; }
        }
        int yearnow;
        private int employeeNumber;
        private DateTime joiningDate = new DateTime(2010, 1, 1);
        string FortyFiveDaysDate;
        private int leaveBalance;
        private bool areMaternityAvaialble;
        private bool PG_calcLeavefrmJoining;
        private bool HR_calcLeavefrmJoining;
        private string cLorPl;
        private bool attendanceCheck;
        private int atMaxCasual;
        private int permanentLeavesCasual;
        private int computedLeavesCasual;

        private int contractLeavesCasual;
        private int FCPSPOSTLeaves;
        private int clinicalPGTRMOLeaves;
        private int Counter_DecLeaves;
        private int Counter_JanLeaves;
        private bool leaveGreaterthanBalance;
        string xFlag = "[Speacial Flag 'ON' as per HR Request]  - ";
        private int permanentLeavesPrivilege;
        private bool isLeaveExceed;
        string pcname = Dns.GetHostName();
        private readonly string ip = GetLocalIPAddress();
        private DateTime toDatetime = DateTime.Today;
        private DateTime fromDatetime = DateTime.Today;
        private string fromDate;
        private string toDate;
        private int noOfLeaves = 0;
        private DateTime pgYearStarts;
        private DateTime pgYearEnds;

        private int atBackYear;
        private int atSpouseDeath;
        private int atKhula;

        private string[] PGDesignations = new[]
            {"FCPS PG", "POST FELLOW", "DIP. CARD. PG", "CLINICAL FELLOW", "PG TRAINEE", "TRMO"};

        public static bool IsLoaded = false;
        DataRow dr;

        //private string userlocation = Global.dtUserLoginInfo.Rows[0]["userof"].ToString();
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        private static int loginID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);


        enum jobstatus
        {
            RETIRED = 1,
            TERMINATED = 2,
            DEATH = 3,
            RESIGNED = 4,
            PERMANENT = 5,
            DAILYWAGES = 6,
            CONTRACT = 7
        }

        #endregion


        public frmLeave()
        {
            InitializeComponent();

        }
        public frmLeave(int MenuID)
        {
            InitializeComponent();
        }

        #region CustomFunctions

        public void GetAllAssignLocation()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("SELECT Location FROM tblLocationAllocated left join tblLocation " +
                                                    "on tblLocationAllocated.LocationID = tblLocation.LocationID where UserID=" + loginID,
                        conn);
                    reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        cbLocation.Items.Add(reader["Location"]);

                    }
                    cbLocation.Items.Remove("SELECT");

                    if (cbLocation.Items.Count == 10)
                    {
                        cbLocation.Text = "KARACHI";
                    }
                    else
                    {
                        cbLocation.SelectedIndex = 0;
                    }
                    conn.Close();
                    Logger("SUCCESS : OK || GetAllAssignLocation() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || GetAllAssignLocation() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

                }

            }

        }

        public void getPGDesignationPOSTandTRMO()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("select Designation from tblPGDesignationTRMO", conn);
                    reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        cbTRMODesignations.Items.Add(reader["Designation"]);

                    }
                    conn.Close();
                    Logger("SUCCESS : OK || getPGDesignationPOSTandTRMO() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || getPGDesignationPOSTandTRMO() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }
            }

            {
                try
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("select Designation from tblPGDesignationPOST", conn);
                    reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        cbPostDesignations.Items.Add(reader["Designation"]);

                    }
                    conn.Close();
                    Logger("SUCCESS : OK || getPGDesignationPOSTandTRMO(2) || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || getPGDesignationPOSTandTRMO(2) || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }
            }

        }
        private void GetLeaveMaster()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("usp_GetMasterLeaveInfo", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        permanentLeavesCasual = (int)reader["permanent_maxleave_cl"];
                        permanentLeavesPrivilege = (int)reader["permanent_maxleave_pl"];
                        contractLeavesCasual = (int)reader["contract_maxleave"];
                        atMaxCasual = (int)reader["atMaxCl"];
                        isLeaveExceed = (bool)reader["isLeaveexceeded"];
                        maternityMaxDays = (int)reader["maternitydays"];
                        FCPSPOSTLeaves = (int)reader["FCP_POST_DIP_leaves"];
                        clinicalPGTRMOLeaves = (int)reader["clinicPGnTRMO_leaves"];
                        attendanceCheck = (bool)reader["attendanceCheck"];
                        PG_calcLeavefrmJoining = (bool)reader["PG_CalcLeaveFrmJoinDate"];
                        HR_calcLeavefrmJoining = (bool)reader["HR_CalcLeaveFrmJoinDate"];
                        atBackYear = (Int16)reader["BackYearsAllowed"];
                        atSpouseDeath = (Int16)reader["SpouseDeathLeaveDays"];
                        atKhula = (Int16)reader["KhulaLeaveDays"];


                    }
                    conn.Close();
                    Logger("SUCCESS : OK || GetLeaveMaster() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveMaster() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

                }
            }
        }
        private void SaveEmployeeLeave()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_SaveEmployeeLeave", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                    cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    //cmd.Parameters.AddWithValue("@TotalDays", noOfLeaves);
                    cmd.Parameters.AddWithValue("@PCName", pcname);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());

                    if (isLeaveExceed)
                    {
                        xFlag += txtRemark.Text;
                        cmd.Parameters.AddWithValue("@Comments", xFlag);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", txtRemark.Text);
                    }

                    if (cbLeaveType.Text == "Excess C-Leave" || cbLeaveType.Text == "Excess P-Leave" 
                        || cbLeaveType.Text == "Not Recommended C-Leave" || cbLeaveType.Text == "Not Recommended P-Leave")
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", cbLeaveType.Text);
                    }
                    else if (noOfLeaves > atMaxCasual && userType != "PG" && empStatus <= 5 &&
                        (cbLeaveType.Text != "DAY OFF" && cbLeaveType.Text != "WITHOUT PAY")  )
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "P-LEAVE");
                    }
                    else if (noOfLeaves <= atMaxCasual && cbLeaveType.Text == "P-LEAVE")
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "C-LEAVE");
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", cbLeaveType.Text);
                    }
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Logger("SUCCESS : OK || SaveEmployeeLeave() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || SaveEmployeeLeave() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }
            }

        }

        private void SaveMaternityLeave()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_SaveMaternityLeave", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                    cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                    cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    //string FortyFiveDaysDate = fromDatetime.AddDays(maternityMaxDays-1).ToString();
                    cmd.Parameters.AddWithValue("@ToDate", FortyFiveDaysDate);
                    //cmd.Parameters.AddWithValue("@TotalDays", noOfLeaves);
                    cmd.Parameters.AddWithValue("@PCName", pcname);
                    cmd.Parameters.AddWithValue("@ip", ip);

                    if (isLeaveExceed)
                    {
                        xFlag += txtRemark.Text;
                        cmd.Parameters.AddWithValue("@Comments", xFlag);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", txtRemark.Text);
                    }

                    if (rbPre.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "PRE NETAL");
                    }
                    if (rbPost.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "POST NETAL");
                    }

                    if (rbDeathSpouce.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "DEATH OF SPOUSE");
                    }
                    if (rbKhula.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "DIVORCE / KHULA");
                    }

                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Logger("SUCCESS : OK || SaveMaternityLeave() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || SaveMaternityLeave() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }

            }
        }

        private void SaveIddahLeave()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_SaveMaternityLeave", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                    cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                    cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@PCName", pcname);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@Comments", txtRemark.Text);
                    if (rbDeathSpouce.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "DEATH OF SPOUSE");
                    }
                    if (rbKhula.Checked)
                    {
                        cmd.Parameters.AddWithValue("@LeaveType", "DIVORCE / KHULA");
                    }

                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Logger("SUCCESS : OK || SaveIddahLeave() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || SaveIddahLeave() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }

            }
        }

        public bool HistoricLeaveEntry()
        {
            object recordFound;
            //This checks the entry from historic leaves
            try
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                {

                    conn.Open();

                    SqlCommand cmd = new SqlCommand("usp_isHistoricLeaveEntry", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartingDate", dtLeaveFrom.Value.Date.ToString());

                    if (cbLeaveType.Text == "MATERNITY")
                    {
                        cmd.Parameters.AddWithValue("@EndingDate", toDatetime.ToString());
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EndingDate", dtLeaveTo.Value.Date.ToString());
                    }
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);

                    recordFound = cmd.ExecuteScalar();
                    conn.Close();
                }
                if (recordFound != null)
                {
                    Logger("SUCCESS : OK || HistoricLeaveEntry() || frmLeave.cs");
                    return true;
                }

                else
                {
                    Logger("SUCCESS : OK || HistoricLeaveEntry() || frmLeave.cs");
                    return false;
                }
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || HistoricLeaveEntry() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }

        public bool CheckAttendanceonLeaveDate()
        {
            try
            {
                bool recordFound;
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("usp_getAttendanceOnLeaveEntry", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                    cmd.Parameters.AddWithValue("@FromDate", dtLeaveFrom.Text);
                    cmd.Parameters.AddWithValue("@ToDate", dtLeaveTo.Text);


                    recordFound = cmd.ExecuteReader().HasRows;
                    conn.Close();
                    if (recordFound && attendanceCheck)
                    {
                        Logger("SUCCESS : OK || CheckAttendanceonLeaveDate() || frmLeave.cs");
                        return false;
                    }
                    else
                    {
                        Logger("SUCCESS : OK || CheckAttendanceonLeaveDate() || frmLeave.cs");
                        return true;

                    }
                }
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || CheckAttendanceonLeaveDate() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }

        }

        public bool CheckDuplicateLeaveEntry()
        {
            try
            {
                if (cbLeaveType.Text == "MATERNITY")
                {
                   // return false;
                }

                string lastrecord_totaldays = "";
                DateTime lastRecord_startdate = new DateTime(yearnow - 2, 1, 1);
                DateTime lastRecord_enddate = new DateTime(yearnow - 2, 12, 31);
                string lastrecord_leaveType = "";

                //This checks the entry from the last record from Database
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("usp_getDuplicateLeaveEntry", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);


                    reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        lastrecord_totaldays = reader["totaldays"].ToString();
                        lastrecord_leaveType = reader["leavetype"].ToString();
                        string startDate = reader["startdate"].ToString();
                        lastRecord_startdate = Convert.ToDateTime(startDate);
                        string endDate = reader["enddate"].ToString().ToString();
                        lastRecord_enddate = Convert.ToDateTime(endDate);

                    }
                    conn.Close();


                    if (
                        //Checking duplicate entry from last leave
                        lastrecord_totaldays == noOfLeaves.ToString() &&
                        lastRecord_startdate.Date == dtLeaveFrom.Value.Date &&
                        lastRecord_enddate.Date == dtLeaveTo.Value.Date ||

                        //Checking in between leaves taken 
                        dtLeaveFrom.Value.Date >= lastRecord_startdate.Date &&
                        dtLeaveTo.Value.Date <= lastRecord_enddate.Date ||

                        //Checking intercepting leaves from last leave
                        dtLeaveFrom.Value.Date <= lastRecord_startdate.Date &&
                        lastRecord_enddate.Date <= dtLeaveTo.Value.Date ||
                        
                        //Checking Between Start Date leaves from last leave
                        dtLeaveFrom.Value.Date >= lastRecord_startdate.Date &&
                        dtLeaveFrom.Value.Date <= lastRecord_enddate.Date &&
                        dtLeaveTo.Value.Date >= lastRecord_enddate.Date ||

                        //Checking Between End Date leaves from last leave
                        dtLeaveTo.Value.Date >= lastRecord_startdate.Date &&
                        dtLeaveTo.Value.Date <= lastRecord_enddate.Date &&
                        dtLeaveFrom.Value.Date <= lastRecord_startdate.Date)


                    {
                        Logger("SUCCESS : OK || CheckDuplicateLeaveEntry() || frmLeave.cs");
                        return true;
                    }
                    Logger("SUCCESS : OK || CheckDuplicateLeaveEntry() || frmLeave.cs");
                    return false;
                }

            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || CheckDuplicateLeaveEntry() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }


        }
        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }
        private void GetYearAndLeaveType()
        {
            try
            {
                //Year Section
                DateTime current = DateTime.Now;
                yearnow = current.Year;

                cbYear.Items.Clear();

                for (int i = yearnow + 1; i >= yearnow - atBackYear; i--)
                {
                    cbYear.Items.Add(i);
                }
                cbYear.SelectedIndex = 1;

                dtLeaveFrom.MinDate = new DateTime(yearnow - atBackYear, 1, 1);
                dtLeaveFrom.MaxDate = new DateTime(yearnow + 1, 12, 31);
                dtLeaveTo.MinDate = new DateTime(yearnow - atBackYear, 1, 1);
                dtLeaveTo.MaxDate = new DateTime(yearnow + 1, 12, 31);

                //Leave Type Section
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select leavetype from tblLeaveType where LeaveTypeID not in (4,5,6)", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    cbLeaveType.Items.Clear();
                    while (reader.Read())
                    {
                        cbLeaveType.Items.Add(reader["leavetype"].ToString());
                    }

                    cbLeaveType.Items.Add("MATERNITY");
                    if (userType == "PG")
                    {
                        cbLeaveType.Items.Add("DUTY TRANSFER");
                        cbLeaveType.Items.Remove("P-LEAVE");
                        cbLeaveType.SelectedIndex = 0;

                    }

                    conn.Close();

                    Logger("SUCCESS : OK || GetYearAndLeaveType() || frmLeave.cs");
                }
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || GetYearAndLeaveType() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                myMessageBox message = new myMessageBox("\nNo location allocated to User", false);
                message.ShowDialog();
                message.Dispose();
                throw exception;
            }
        }

        private bool DoEmployeeExists(int empid)
        {
            try
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_GetEmployeeExists", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_nEmployeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        myMessageBox msg = new myMessageBox("Emp: " + txtEmpID.Text + " does not \nexists in the system.", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        txtEmpID.Text = "";
                        ClearAllFields();
                        btnSave.Visible = false;
                        txtLocation.ForeColor = Color.Yellow;
                        txtLocation.BackColor = Color.Crimson;
                        flag = 0;

                        //txtLocation.Text = "Please update the location".ToUpper();
                    }
                    else
                    {
                        flag = 1;
                    }
                    conn.Close();
                }

                if (flag == 0)
                {
                    return false;
                }
                else return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return false;
            }

        }

        private bool GetEmployeeDetailsByID(int empid)
        {
            try
            {
                if (userType == "PG")
                {
                    SqlConnection conn = Connection.FACEIDConnectionString;
                    {

                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_GetEmployeePGSection", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", empid);

                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            if (cbLocation.Items.Contains(reader["Location"]))
                            {
                                txtEmpName.Text = reader["EmployeeName"].ToString().ToUpper();
                                txtDesignation.Text = reader["Designation"].ToString().ToUpper();
                                txtDeptName.Text = reader["Description"].ToString().ToUpper();
                                txtLocation.Text = reader["Location"].ToString().ToUpper();
                                empStatus = Convert.ToInt32(reader["statusid"]);
                                if (reader["statusdate"] != DBNull.Value)
                                {
                                    joiningDate = Convert.ToDateTime(reader["statusdate"]);
                                    txtJoiningDate.Text = joiningDate.ToString("dddd, dd MMMM yyyy").ToUpper();
                                    txtJoiningDate.BackColor = Color.SeaShell;
                                    txtJoiningDate.ForeColor = Color.RoyalBlue;
                                }
                                else
                                {
                                    txtJoiningDate.Text = "Missing Joining Date".ToUpper(); ;
                                    txtJoiningDate.BackColor = Color.Crimson;
                                    txtJoiningDate.ForeColor = Color.White;
                                }
                                flag = 0;
                            }
                            else
                            {
                                flag = 1;
                            }

                        }




                        txtEmpStatus.Text = Enum.GetName(typeof(jobstatus), empStatus);

                        if (flag == 1 || !reader.HasRows)
                        {

                            myMessageBox msg = new myMessageBox("You dont have permission to view \nthis user. Emp: " + txtEmpID.Text + " belongs to a \ndifferent Location/Department.", false);
                            msg.ShowDialog();
                            msg.Dispose();
                            txtEmpID.Text = "";
                            ClearAllFields();
                            btnSave.Visible = false;
                            txtLocation.ForeColor = Color.Yellow;
                            txtLocation.BackColor = Color.Crimson;
                            conn.Close();
                            return false;

                            //txtLocation.Text = "Please update the location".ToUpper();
                        }
                        else
                        {
                            txtLocation.ForeColor = Color.RoyalBlue;
                            txtLocation.BackColor = Color.SeaShell;
                            conn.Close();
                            Logger("SUCCESS : OK || GetEmployeeDetailsByID(" + empid + ") || frmLeave.cs");
                            return true;

                        }



                    }

                }

                else if (userType != "PG")
                {
                    SqlConnection conn = Connection.FACEIDConnectionString;
                    {

                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_GetEmployeeDetails", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", empid);

                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            if (cbLocation.Items.Contains(reader["Location"]))
                            {
                                flag = 0;
                                txtEmpName.Text = reader["EmployeeName"].ToString().ToUpper();
                                txtDesignation.Text = reader["DesignationName"].ToString().ToUpper();
                                txtDeptName.Text = reader["DepartmentName"].ToString().ToUpper();
                                txtLocation.Text = reader["Location"].ToString().ToUpper();
                                empStatus = Convert.ToInt32(reader["statusid"]);
                                if (reader["statusdate"] != DBNull.Value)
                                {
                                    joiningDate = Convert.ToDateTime(reader["statusdate"]);
                                    txtJoiningDate.Text = joiningDate.ToString("dddd, dd MMMM yyyy").ToUpper();
                                    txtJoiningDate.BackColor = Color.SeaShell;
                                    txtJoiningDate.ForeColor = Color.RoyalBlue;
                                }
                                else
                                {
                                    txtJoiningDate.Text = "Missing Joining Date".ToUpper(); ;
                                    txtJoiningDate.BackColor = Color.Crimson;
                                    txtJoiningDate.ForeColor = Color.White;
                                }
                            }
                            else
                            {
                                flag = 1;
                            }


                        }



                        //                          Removing computational Leave again
                        //if (joiningDate.Year.Equals(DateTime.Now.Year))
                        //{
                        //    computedLeavesCasual = 0;
                        //    for (int i = joiningDate.Month; i <= DateTime.Today.Month; i++)
                        //    {
                        //        if (computedLeavesCasual != permanentLeavesCasual)
                        //        {
                        //            computedLeavesCasual += 2;
                        //        }
                        //    }
                        //}
                        //else
                        //{
                        //    computedLeavesCasual = 0;
                        //    for (int i = 1; i <= DateTime.Today.Month; i++)
                        //    {
                        //        if (computedLeavesCasual != permanentLeavesCasual)
                        //        {
                        //            computedLeavesCasual += 2;
                        //        }
                        //    }
                        //}


                        txtEmpStatus.Text = Enum.GetName(typeof(jobstatus), empStatus);

                        if (flag == 1 || !reader.HasRows)
                        {

                            //myMessageBox msg = new myMessageBox($"\t\tUser not found!\nOr you dont have permission to view \nthis user. Emp: {txtEmpID.Text} belongs to a \ndifferent Location/Department.",false);
                            myMessageBox msg = new myMessageBox("You dont have permission to view \nthis user. Emp: " + txtEmpID.Text + " belongs to a \ndifferent Location/Department.", false);
                            msg.ShowDialog();
                            msg.Dispose();
                            txtEmpID.Text = "";
                            ClearAllFields();
                            btnSave.Visible = false;
                            txtLocation.ForeColor = Color.Yellow;
                            txtLocation.BackColor = Color.Crimson;
                            conn.Close();
                            Logger("SUCCESS : OK || GetEmployeeDetailsByID(" + empid + ") || frmLeave.cs");
                            return false;

                            //txtLocation.Text = "Please update the location".ToUpper();
                        }
                        else
                        {
                            txtLocation.ForeColor = Color.RoyalBlue;
                            txtLocation.BackColor = Color.SeaShell;
                            conn.Close();
                            Logger("SUCCESS : OK || GetEmployeeDetailsByID(" + empid + ") || frmLeave.cs");
                            return true;
                        }


                    }

                }
                else
                {
                    Logger("SUCCESS : OK || GetEmployeeDetailsByID(" + empid + ") || frmLeave.cs");
                    return false;
                }

            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || GetEmployeeDetailsByID() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }
        private void LastLeaveTaken()
        {
            try
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlDataReader reader = null;
                    SqlCommand cmd = new SqlCommand("SELECT TOP 1  leavetype, startdate, totaldays FROM [FACEID].[dbo].[Leave] where EmpID=" + employeeNumber + " order by id desc", conn);
                    reader = cmd.ExecuteReader();
                    lblLastLeave.Text = "";
                    //lblLastLeave.Location = new Point(58, 194);

                    while (reader.Read())
                    {
                        var totaldays = reader["totaldays"].ToString();
                        var leaveDate = Convert.ToDateTime(reader["startdate"]).ToString("dddd, dd MMMM yyyy");


                        if (reader["leavetype"].ToString().Trim() == "C-LEAVE")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            lblLastLeave.Text = ("Last leave taken was casual leave for " + totaldays + " day on " + leaveDate).ToUpper();
                        }
                        if (reader["leavetype"].ToString().Trim() == "P-LEAVE" && userType != "PG")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            //lblLastLeave.Text = ($"Last leave taken was Privilege leave for {totaldays} day on {date}").ToUpper();
                            lblLastLeave.Text = ("Last leave taken was Privilege leave for " + totaldays + " day on " + leaveDate).ToUpper();
                        }

                        if (reader["leavetype"].ToString().Trim() == "POST NETAL")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            lblLastLeave.Text = ("Last leave taken was POST-NETAL MATERNITY leave on " + leaveDate).ToUpper();
                        }
                        else if (reader["leavetype"].ToString().Trim() == "PRE NETAL")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            lblLastLeave.Text = ("Last leave taken was PRE NETAL MATERNITY leave on " + leaveDate).ToUpper();
                        }

                        if (reader["leavetype"].ToString().Trim() == "WITHOUT PAY")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            //lblLastLeave.Text = ($"Last leave was without pay for {totaldays} day on {date}").ToUpper();
                            lblLastLeave.Text = ("Last leave was without pay for " + totaldays + " day on " + leaveDate).ToUpper();
                            //lblLastLeave.Location = new Point(85, 194);


                        }
                        if (reader["leavetype"].ToString().Trim() == "DAY OFF")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            //lblLastLeave.Text = ($"Last leave taken was due rest for {totaldays} day on {date}").ToUpper();
                            lblLastLeave.Text = ("Last leave taken was due rest for " + totaldays + " day on " + leaveDate).ToUpper();
                        }
                        if (reader["leavetype"].ToString().Trim() == "OFFICIAL VISIT")
                        {
                            //pictureBox2.Visible = true;
                            lblLastLeave.Visible = true;
                            //lblLastLeave.Text = ($"Last leave taken was due rest for {totaldays} day on {date}").ToUpper();
                            lblLastLeave.Text = ("Last leave taken was Official Visit for " + totaldays + " days from " + leaveDate).ToUpper();
                        }

                    }
                    conn.Close();
                    Logger("SUCCESS : OK || LastLeaveTaken() || frmLeave.cs");
                }
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || LastLeaveTaken()() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }

        private bool areMaternetityLeavesAvailable(int empNo)
        {

            try
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_getMaternetityLeaveCount", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", empNo);

                    maternityLeaveCount = (int)cmd.ExecuteScalar();
                    conn.Close();
                    if (maternityLeaveCount >= 6)
                    {
                        Logger("SUCCESS : OK || areMaternetityLeavesAvailable() || frmLeave.cs");
                        return false;
                    }
                    else
                    {
                        Logger("SUCCESS : OK || areMaternetityLeavesAvailable() || frmLeave.cs");
                        return true;
                    }
                }

            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || areMaternetityLeavesAvailable() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                MessageBox.Show(exception.Message);
                throw exception;
            }
        }
        private void GetLeaveBalance(int empNo)
        {
            try
            {
                pgYearStarts = joiningDate;
                if (userType == "PG" && PG_calcLeavefrmJoining)
                {
                    //cbYear.Enabled = false;

                    if (pgYearStarts.Month <= DateTime.Now.Month && pgYearStarts.Year <= Convert.ToInt32(cbYear.Text) && pgYearStarts.Day <= DateTime.Now.Day)
                    {
                        pgYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), pgYearStarts.Month, pgYearStarts.Day);
                    }
                    else
                    {
                        int dayforYearStart = 1;
                        if (pgYearStarts.Month == 2)
                        {
                            if (pgYearStarts.Day == 29)
                            {
                                dayforYearStart = 28;
                                pgYearStarts = new DateTime(Convert.ToInt32(cbYear.Text) - 1, pgYearStarts.Month, dayforYearStart);
                            }
                        }
                        else
                        {
                            pgYearStarts = new DateTime(Convert.ToInt32(cbYear.Text) - 1, pgYearStarts.Month, pgYearStarts.Day);
                        }
                    }

                    pgYearEnds = pgYearStarts.AddYears(1);
                    pgYearEnds = pgYearEnds.Subtract(TimeSpan.FromDays(1));
                    lblPGYearEnd.Text = ("PG Year begins on " + pgYearStarts.Date.ToShortDateString() + " and ends on " + pgYearEnds.Date.ToShortDateString()).ToUpper();
                    lblPGYearEnd.Visible = true;
                    SqlConnection conn = Connection.FACEIDConnectionString;
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_GetPGLeaveBalance", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", empNo);
                        cmd.Parameters.AddWithValue("@YearStarts", pgYearStarts);
                        cmd.Parameters.AddWithValue("@YearEnds", pgYearEnds);

                        int annualLeaves = 0;


                        /****************************                                    PG                                      *****************************/


                        //Condition for FCPS PG / Post Fellow / Dip.Card.PG
                        if (cbPostDesignations.Items.Contains(txtDesignation.Text))
                        {
                            annualLeaves = FCPSPOSTLeaves;
                        }

                        //Condition for Clinical Fellow / PG Trainee /TRMO

                        if (cbTRMODesignations.Items.Contains(txtDesignation.Text))
                        {
                            annualLeaves = clinicalPGTRMOLeaves;
                        }

                        /****************************                                   END OF  PG                                 *****************************/
                        //if (DateTime.Now.Year > Int32.Parse(cbYear.Text))
                        //{
                        //    annualLeaves = permanentLeavesCasual;
                        //}
                        lblLeaveAllowed.Text = annualLeaves.ToString();
                        int casualBalance = (int)cmd.ExecuteScalar();

                        //for(int i=DateTime.)

                        leaveBalance = annualLeaves - casualBalance;
                        if (leaveBalance < 0)
                        {
                            lbBalance.Text = "0";
                        }
                        else
                        {
                            lbBalance.Text = leaveBalance.ToString();
                        }

                        //lbTotLeaves.Text = annualLeaves.ToString();
                        lbEarnLeave.Text = casualBalance.ToString();

                        //Showing error if leave balance had exceeded 
                        if (casualBalance >= annualLeaves && empStatus == 5 && isLeaveExceed == false
                            || casualBalance >= 20 && empStatus == 6 && isLeaveExceed == false
                            || casualBalance >= contractLeavesCasual && empStatus == 7 && isLeaveExceed == false && userType != "PG"
                            || casualBalance >= annualLeaves && empStatus == 7 && isLeaveExceed == false)
                        {

                            //lbTotLeaves.Text = "0";
                            //lbTotLeaves.BackColor = Color.Crimson;
                            //lbTotLeaves.ForeColor = Color.Yellow;

                            if (txtEmpName.Text == "")
                            {

                            }
                            else
                            {
                                myMessageBox message = new myMessageBox(txtEmpName.Text + "\nCL leaves balance have come to\nan end! For additional leave entry for \nthis user" + " Contact IT department.", false);
                                message.ShowDialog();
                                message.Dispose();
                                btnSave.Visible = false;
                                conn.Close();
                            }

                        }
                        else
                        {
                            btnSave.Visible = true;
                            conn.Close();
                        }
                    }
                }
                else if (userType != "PG" && HR_calcLeavefrmJoining)
                {
                    bool isNormalLeaveComputation = false;
                    //if (pgYearStarts.Month <= DateTime.Now.Month && pgYearStarts.Year <= Convert.ToInt32(cbYear.Text) && pgYearStarts.Day <= DateTime.Now.Day)
                    if (pgYearStarts.Month <= DateTime.Now.Month && pgYearStarts.Year == Convert.ToInt32(cbYear.Text))
                    {
                        pgYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), pgYearStarts.Month, pgYearStarts.Day);
                    }
                    else
                    {
                        pgYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), pgYearStarts.Month, pgYearStarts.Day);
                        isNormalLeaveComputation = true;
                    }

                    SqlConnection conn = Connection.FACEIDConnectionString;
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_GetLeaveBalance", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", empNo);
                        cmd.Parameters.AddWithValue("@ForYear", pgYearStarts.Year);
                          
                        int annualLeaves = 0;



                        /****************************                                    HR                                   *****************************/

                        //Condition for permanent Employee and DailyWages
                        if (empStatus == 5 || empStatus == 6 &&
                            //Excluding PG and Doctors
                            cbPostDesignations.Items.Contains(txtDesignation.Text) || cbTRMODesignations.Items.Contains(txtDesignation.Text))
                        {
                            //computedLeavesCasual;
                            if (isNormalLeaveComputation)
                            {
                                annualLeaves = permanentLeavesCasual;
                            } 
                            else
                            {
                                // double comuteRemainingLBalance = (12.0 - pgYearStarts.Month+1) / 12;
                                double LeavesAdded = 12.0 - pgYearStarts.Month;
                                double LeavesWithJoiningMonth = LeavesAdded + 1.0;
                                double comuteRemainingLBalance = LeavesWithJoiningMonth / 12;
                                annualLeaves = Convert.ToInt32(Math.Floor(permanentLeavesCasual * comuteRemainingLBalance));
                            }
                                               

                        }
                        //Condition for contract Employee
                        //////////if (empStatus == 7 &&
                        //////////     //Excluding PG and Doctors
                        //////////     !cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text))
                        if (empStatus == 7 &&
                        //Excluding PG and Doctors
                        !cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text) && txtDeptName.Text!= "PATHOLOGY")
                        {
                            if (isNormalLeaveComputation)
                            {
                                annualLeaves = contractLeavesCasual;
                            }
                            else
                            {
                                double comuteRemainingLBalance = (12.0 - pgYearStarts.Month) / 12;
                                annualLeaves = Convert.ToInt32(Math.Floor(contractLeavesCasual * comuteRemainingLBalance));
                            }
                            
                        }
                        //if (DateTime.Now.Year > Int32.Parse(cbYear.Text))
                        //{
                        //    annualLeaves = permanentLeavesCasual;
                        //}
                        lblLeaveAllowed.Text = annualLeaves.ToString();
                        int casualBalance = (int)cmd.ExecuteScalar();

                        //for(int i=DateTime.)

                        leaveBalance = annualLeaves - casualBalance;
                        if (leaveBalance < 0)
                        {
                            lbBalance.Text = "0";
                        }
                        else
                        {
                            lbBalance.Text = leaveBalance.ToString();
                        }

                        //lbTotLeaves.Text = annualLeaves.ToString();
                        lbEarnLeave.Text = casualBalance.ToString();

                        //Showing error if leave balance had exceeded 
                        if (casualBalance >= annualLeaves && empStatus == 5 && isLeaveExceed == false
                            || casualBalance >= 20 && empStatus == 6 && isLeaveExceed == false
                            || casualBalance >= contractLeavesCasual && empStatus == 7 && isLeaveExceed == false && userType != "PG"
                            || casualBalance >= annualLeaves && empStatus == 7 && isLeaveExceed == false)
                        {

                            //lbTotLeaves.Text = "0";
                            //lbTotLeaves.BackColor = Color.Crimson;
                            //lbTotLeaves.ForeColor = Color.Yellow;

                            if (txtEmpName.Text == "")
                            {

                            }
                            else
                            {
                                myMessageBox message = new myMessageBox(txtEmpName.Text + "\nCL leaves balance have come to\nan end! For additional leave entry for \nthis user" + " Contact IT department.", false);
                                message.ShowDialog();
                                message.Dispose();
                                btnSave.Visible = false;
                                cbLeaveType.Text = "WITHOUT PAY";
                            }

                        }
                        else btnSave.Visible = true;
                        conn.Close();
                    }
                }
                else
                {
                    SqlConnection conn = Connection.FACEIDConnectionString;
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_GetLeaveBalance", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", empNo);
                        cmd.Parameters.AddWithValue("@ForYear", cbYear.Text);

                        int annualLeaves = 0;



                        /****************************                                    HR                                   *****************************/

                        //Condition for permanent Employee and DailyWages
                        if (empStatus == 5 || empStatus == 6 &&
                            //Excluding PG and Doctors
                            !cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text))
                        {
                            annualLeaves = permanentLeavesCasual;                   //computedLeavesCasual;
                        }
                        //Condition for contract Employee
                        if (empStatus == 7 &&
                             //Excluding PG and Doctors
                             (!cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text)))
                        {
                            annualLeaves = contractLeavesCasual;
                        }


                        //LEAVE FOR SECURITY AND CONTRACTUAL

                        SqlCommand countcmd = new SqlCommand("usp_GetLeaveCount", conn);
                        countcmd.CommandType = CommandType.StoredProcedure;
                        countcmd.Parameters.AddWithValue("@EmpNo", empNo);
                        SqlDataAdapter cda = new SqlDataAdapter(countcmd);
                        DataTable cdt = new DataTable();
                        cda.Fill(cdt);
                        if (cdt.Rows.Count > 0) {
                            annualLeaves = Convert.ToInt32(cdt.Rows[0]["LeaveCount"].ToString());
                        }


                        /****************************                                    PG                                      *****************************/


                        //Condition for FCPS PG / Post Fellow / Dip.Card.PG
                        if (cbPostDesignations.Items.Contains(txtDesignation.Text))
                        {
                            annualLeaves = FCPSPOSTLeaves;
                        }

                        //Condition for Clinical Fellow / PG Trainee /TRMO

                        if (cbTRMODesignations.Items.Contains(txtDesignation.Text))
                        {
                            annualLeaves = clinicalPGTRMOLeaves;
                        }

                        /****************************                                   END OF  PG                                 *****************************/
                        //if (DateTime.Now.Year > Int32.Parse(cbYear.Text))
                        //{
                        //    annualLeaves = permanentLeavesCasual;
                        //}
                        lblLeaveAllowed.Text = annualLeaves.ToString();
                        int casualBalance = (int)cmd.ExecuteScalar();

                        //for(int i=DateTime.)

                        leaveBalance = annualLeaves - casualBalance;
                        if (leaveBalance < 0)
                        {
                            lbBalance.Text = "0";
                        }
                        else
                        {
                            lbBalance.Text = leaveBalance.ToString();
                        }

                        //lbTotLeaves.Text = annualLeaves.ToString();
                        lbEarnLeave.Text = casualBalance.ToString();

                        //Showing error if leave balance had exceeded 
                        if (casualBalance >= annualLeaves && empStatus == 5 && isLeaveExceed == false
                            || casualBalance >= 20 && empStatus == 6 && isLeaveExceed == false
                            || casualBalance >= contractLeavesCasual && empStatus == 7 && isLeaveExceed == false && userType != "PG"
                            || casualBalance >= annualLeaves && empStatus == 7 && isLeaveExceed == false)
                        {

                            //lbTotLeaves.Text = "0";
                            //lbTotLeaves.BackColor = Color.Crimson;
                            //lbTotLeaves.ForeColor = Color.Yellow;

                            if (txtEmpName.Text == "")
                            {

                            }
                            else
                            {
                                myMessageBox message = new myMessageBox(txtEmpName.Text + "\nCL leaves balance have come to\nan end! For additional leave entry for \nthis user" + " Contact IT department.", false);
                                message.ShowDialog();
                                message.Dispose();
                                btnSave.Visible = false;
                            }

                        }
                        else btnSave.Visible = true;
                        conn.Close();
                    }
                }
                Logger("SUCCESS : OK || GetLeaveBalance(" + empNo + ") || frmLeave.cs");
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveBalance(" + empNo.ToString() + ") || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

                MessageBox.Show(exception.Message.ToString());

            }
        }


        private void noPLforContractEmployee()
        {
            try
            {
                if (cbLeaveType.Text == "P-LEAVE" && (empStatus == 6 || empStatus == 7))
                {
                    //btnSave.Visible = false;
                    myMessageBox msg = new myMessageBox("\n" + Enum.GetName(typeof(jobstatus), empStatus) + " Employees \nare not allowed any P-Leaves".ToUpper(), false);
                    msg.ShowDialog();
                    msg.Dispose();
                    //System.Windows.Forms.MessageBox.Show($"{Enum.GetName(typeof(jobstatus), empStatus)} Employees are not allowed any P-Leaves".ToUpper(), "PL NOT ALLOWED");
                    cbLeaveType.Text = "C-LEAVE";

                }
                Logger("SUCCESS : OK || noPLforContractEmployee() || frmLeave.cs");
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || noPLforContractEmployee() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }
        private void ExecutionLeaveTypeClauses()
        {
            try
            {
                //Employees taking more than 3 days as Casual leaves are checked here
                if (noOfLeaves > atMaxCasual && cbLeaveType.Text == "C-LEAVE" && empStatus == 5 && userType != "PG")
                {
                    cLorPl = "P-LEAVE";
                    myMessageBox msg = new myMessageBox("Maximum CL are allowed for " + atMaxCasual + " days! \nEmployee leaves are saved as PL", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    SaveEmployeeLeave();
                    //System.Windows.Forms.MessageBox.Show($"Maximum CL are allowed for {atMaxCasual} days! Employee leaves are saved as PL. ", "CL Limit Exceeded");
                    lblLastRecord.Text = "Last leave record was saved for " + items + "\nEmployeeNo: " + txtEmpID.Text + " for " + noOfLeaves + 1 + " days on " + DateTime.Now.ToString();
                    ClearAllFields();
                    txtEmpID.Text = "";
                    lblLastRecord.Visible = true;
                    pictureBox3.Visible = true;
                }
                //Employees taking less than 3 days as Previlidged leaves are checked here
                else if (noOfLeaves <= atMaxCasual && cbLeaveType.Text == "P-LEAVE" && userType != "PG")
                {
                    cLorPl = "C-LEAVE";
                    myMessageBox msg = new myMessageBox("CL Leaves Entered\nMinimum number of PL taken should \nbe atleast " + (atMaxCasual + 1) + ", Employee leaves are \nsaved as Casual Leaves", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    SaveEmployeeLeave();
                    //System.Windows.Forms.MessageBox.Show(", "Minimum PL Entry");
                    lblLastRecord.Text = "Last leave record was saved for " + items + "\nEmployeeNo: " + txtEmpID.Text + " for " + noOfLeaves + " days on " + DateTime.Now.ToString();
                    ClearAllFields();
                    txtEmpID.Text = "";
                    lblLastRecord.Visible = true;
                    pictureBox3.Visible = true;
                }
                //Year End overlapping Leaves Issue
                else if (dtLeaveFrom.Value.Month == 12 && dtLeaveTo.Value.Month == 1 && cbLeaveType.Text == "C-LEAVE")
                {
                    SaveYearEndLeaveBalanceConflict();
                    if (leaveGreaterthanBalance)
                    {
                        lblLastRecord.ForeColor = Color.WhiteSmoke;
                        lblLastRecord.Left = 400;
                        pictureBox3.Left = 370;
                        lblLastRecord.BackColor = Color.Red;
                        lblLastRecord.Font = new Font("Microsoft PhagsPa", 10, FontStyle.Bold);
                        lblLastRecord.Padding = new Padding(5);


                        lblLastRecord.Text = "No leave record is saved for " + items + " \nplease check leave balance before entering the leaves";
                    }
                    else
                    {
                        lblLastRecord.Text = "Last leave record was saved for " + items + " \nin two separate records, his Leaves for December were " + Counter_DecLeaves + "\nand January were " + Counter_JanLeaves + " that is deducting from new year balance";
                        txtEmpID.Text = "";
                        ClearAllFields();
                    }


                    if (lblLastRecord.Visible == false)
                    {
                        lblLastRecord.Visible = true;
                        pictureBox3.Visible = true;
                    }
                }
                //Employees taking less than 3 days as Previlidged leaves are checked here
                else
                {
                    //Maternity Section
                    if (cbLeaveType.Text == "MATERNITY")
                    {
                        SaveMaternityLeave();
                        lblLastRecord.Text = "Last leave record was saved for " + items + "\nEmployeeNo: " + txtEmpID.Text + " for " + maternityMaxDays + " days on " + DateTime.Now.ToString();
                        txtEmpID.Text = "";
                        ClearAllFields();

                        if (lblLastRecord.Visible == false)
                        {
                            lblLastRecord.Visible = true;
                            pictureBox3.Visible = true;
                        }

                    }
                    else if (cbLeaveType.Text == "IDDAH") {
                        SaveIddahLeave();
                        lblLastRecord.Text = "Last leave record was saved for " + items + "\nEmployeeNo: " + txtEmpID.Text + " for " + noOfLeaves + " days on " + DateTime.Now.ToString();
                        txtEmpID.Text = "";
                        ClearAllFields();

                        if (lblLastRecord.Visible == false)
                        {
                            lblLastRecord.Visible = true;
                            pictureBox3.Visible = true;
                        }
                    }
                    else
                    {
                        SaveEmployeeLeave();
                        lblLastRecord.Text = "Last leave record was saved for " + items + "\nEmployeeNo: " + txtEmpID.Text + " for " + noOfLeaves + " days on " + DateTime.Now.ToString();
                        txtEmpID.Text = "";
                        ClearAllFields();

                        if (lblLastRecord.Visible == false)
                        {
                            lblLastRecord.Visible = true;
                            pictureBox3.Visible = true;
                        }

                    }

                    //btnSave.Enabled = false;
                }
                Logger("SUCCESS : OK || ExecutionLeaveTypeClauses() || frmLeave.cs");
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || ExecutionLeaveTypeClauses() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }

        private void SaveYearEndLeaveBalanceConflict()
        {
            try
            {
                Counter_JanLeaves = dtLeaveTo.Value.Day;
                for (int i = dtLeaveFrom.Value.Day; i <= 31; i++)
                {
                    Counter_DecLeaves++;
                }
                leaveGreaterthanBalance = Convert.ToInt32(lblLeaveAllowed.Text) < Counter_DecLeaves;

                //Execution of December Leaves

                SqlConnection conn = Connection.FACEIDConnectionString;
                {

                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_SaveEmployeeLeave", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                    cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    //cmd.Parameters.AddWithValue("@TotalDays", Counter_DecLeaves);
                    cmd.Parameters.AddWithValue("@ToDate", new DateTime(dtLeaveFrom.Value.Year, 12, 31));
                    cmd.Parameters.AddWithValue("@PCName", pcname);
                    cmd.Parameters.AddWithValue("@ip", ip);
                    cmd.Parameters.AddWithValue("@LeaveType", cbLeaveType.Text);
                    cmd.Parameters.AddWithValue("@Comments", txtRemark.Text);
                    cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());


                    if (leaveGreaterthanBalance)
                    {
                        myMessageBox message = new myMessageBox("\nSystem cannot enter leaves more than\ncurrent leave balance. \nOnly " + lbBalance.Text + " more leaves are allowed", false);
                        message.ShowDialog();
                        message.Dispose();
                    }
                    else
                    {
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();

                }

                if (!leaveGreaterthanBalance)
                {
                    //Execution of January Leaves
                    conn = Connection.FACEIDConnectionString;
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("usp_SaveEmployeeLeave", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                        cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                        cmd.Parameters.AddWithValue("@FromDate", new DateTime(dtLeaveFrom.Value.Year + 1, 1, 1));
                        //cmd.Parameters.AddWithValue("@TotalDays", Counter_JanLeaves);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@PCName", pcname);
                        cmd.Parameters.AddWithValue("@ip", ip);
                        cmd.Parameters.AddWithValue("@LeaveType", cbLeaveType.Text);
                        cmd.Parameters.AddWithValue("@Comments", txtRemark.Text);
                        cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());

                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                Logger("SUCCESS : OK || SaveYearEndLeaveBalanceConflict() || frmLeave.cs");
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || SaveYearEndLeaveBalanceConflict() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }

        }

        private void ClearAllFields()
        {

            txtEmpName.Text = "";
            txtEmpStatus.Text = "";
            txtDesignation.Text = "";
            txtDeptName.Text = "";
            txtLocation.Text = "";
            lbEarnLeave.Text = "";
            txtRemark.Text = "";

            //lblLastRecord.Text = "";
            lblLastLeave.Text = "";
            lblPGYearEnd.Visible = false;
            btnSave.Enabled = false;
            lbBalance.Text = "";
            lblLeaveAllowed.Text = "";
            dtLeaveTo.Value = DateTime.Now;
            dtLeaveFrom.Value = DateTime.Now;
            this.ActiveControl = txtEmpID;


            //pictureBox2.Visible = false;
        }
        #endregion

        #region OnEventFunctions
        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult confirmExit = System.Windows.Forms.MessageBox.Show("Are you sure you want to Exit?",
                "NICVD Leave Management",
                MessageBoxButtons.YesNo);
            if (confirmExit == DialogResult.Yes)
            {
                this.Close();
            }

        }


        private void frmLeave_Load(object sender, EventArgs e)
        {
            getPGDesignationPOSTandTRMO();
            if (userType == "PG")
            {
                lblPG.Visible = true;

            }

            lblLeaveYear.Text = DateTime.Now.Year.ToString();
            GetAllAssignLocation();
            GetLeaveMaster();
            GetYearAndLeaveType();
            IsLoaded = true;

        }
        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }


        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {

                if (txtEmpID.Text == "")
                {
                    ClearAllFields();
                    btnSave.Enabled = false;

                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();

                    //System.Windows.Forms.MessageBox.Show("Please input Employee Number", "Missing Details");
                }
                else

                {
                    ClearAllFields();
                    //GetYearAndLeaveType();
                    employeeNumber = Convert.ToInt32(txtEmpID.Text);
                    dtLeaveFrom.Text = fromDatetime.ToString();
                    dtLeaveTo.Text = toDatetime.ToString();
                    flag = 0;
                    empStatus = 0;

                    //First Check if the Employee Exists in the system
                    
                    if (DoEmployeeExists(employeeNumber))
                    {
                        //Second Check if the Employee is allowed to be viewed
                        if (GetEmployeeDetailsByID(employeeNumber))
                        {
                            if (Convert.ToInt32(cbYear.Text) < joiningDate.Year && HR_calcLeavefrmJoining)
                            {
                                myMessageBox msg =
                          new myMessageBox("\n" + txtEmpName.Text + "  has joined on " + joiningDate.Year + " \ncant select year before Joining Date", false);
                                msg.ShowDialog();
                                msg.Dispose();
                            }
                            else
                            {
                                GetLeaveBalance(employeeNumber);
                                //Getting Maternity check
                                areMaternityAvaialble = areMaternetityLeavesAvailable(employeeNumber);
                                //Getting PL Balance
                                GetPLBalance(employeeNumber);
                                LastLeaveTaken();
                                var WordsArray = txtEmpName.Text.Split();

                                if (WordsArray.Length == 1)
                                {
                                    items = WordsArray[0];
                                }
                                else
                                {
                                    items = WordsArray[0] + " " + WordsArray[1];
                                }
                            }
                            
                        }

                        cLorPl = cbLeaveType.Text;

                        rbPre.Enabled = false;
                        rbPost.Enabled = false;

                        if (empStatus < 5)
                        {
                            btnSave.Enabled = false;
                            cbYear.Enabled = false;
                            cbLeaveType.Enabled = false;
                        }
                        else
                        {
                            btnSave.Enabled = true;
                            cbYear.Enabled = true;
                            cbLeaveType.Enabled = true;
                        }
                    }
                }
            }
        }

        private void dtLeaveFrom_ValueChanged(object sender, EventArgs e)
        {
            fromDatetime = dtLeaveFrom.Value;
            fromDate = fromDatetime.ToString("yyyy-MM-dd");
            dtLeaveTo.Value = dtLeaveFrom.Value;
        }

        private void dtLeaveTo_ValueChanged(object sender, EventArgs e)
        {
            toDatetime = dtLeaveTo.Value;
            toDate = toDatetime.ToString("yyyy-MM-dd");

            lblLeaveDays.Visible = true;
            int leavedays = (toDatetime.Subtract(fromDatetime)).Days + 1;
            if (dtLeaveTo.Value < dtLeaveFrom.Value)
            {
                lblLeaveDays.Text = "SELECT A VALID DATE PLEASE";
            }
            else
            {
                if (leavedays <= 1)
                {
                    lblLeaveDays.Text = "SYSTEM WILL SAVE " + leavedays + " DAY OF LEAVE";
                }
                else
                {
                    lblLeaveDays.Text = "SYSTEM WILL SAVE " + leavedays + " DAYS OF LEAVES";
                }
            }

            if (cbLeaveType.Text == "IDDAH") {
                
                if (rbDeathSpouce.Checked == true)
                {
                    DateTime set = dtLeaveFrom.Value;
                    dtLeaveTo.Value = set.AddDays(atSpouseDeath - 1);
  
                }
                else if (rbKhula.Checked == true)
                {
                    DateTime set = dtLeaveFrom.Value;
                    dtLeaveTo.Value = set.AddDays(atKhula - 1);
                }
            }
        }


        private void cbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (employeeNumber == 0)
            {

            }
            else
            {
                if (Convert.ToInt32(cbYear.Text) < joiningDate.Year && HR_calcLeavefrmJoining)
                {
                    myMessageBox msg =
              new myMessageBox("\n" + txtEmpName.Text + "  has joined on " + joiningDate.Year + " \ncant select year before Joining Date", false);
                    msg.ShowDialog();
                    msg.Dispose();
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    lblLeaveYear.Text = cbYear.Text;
                    GetLeaveBalance(employeeNumber);
                    if (cbYear.ValueMember != null && cbYear.ValueMember != "")
                    {
                        GetLeaveBalance(employeeNumber);
                        if (cbYear.SelectedIndex > 2)
                        {
                            dtLeaveFrom.Enabled = false;
                            dtLeaveTo.Enabled = false;
                        }
                        else if (cbYear.SelectedIndex <= 2)
                        {
                            DateTime datenow = new DateTime(Convert.ToInt32(cbYear.Text), DateTime.Now.Month, DateTime.Now.Day);
                            dtLeaveFrom.Enabled = true;
                            dtLeaveTo.Enabled = true;
                            dtLeaveFrom.Value = datenow;
                            dtLeaveTo.Value = datenow;
                        }
                    }
                }
                
            }
        }

        private void cbLeaveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLeaveType.SelectedIndex != -1)
            {
                btnSave.Enabled = true;
                noPLforContractEmployee();
                if (cbLeaveType.Text == "C-LEAVE" && leaveBalance > 0)
                {
                    btnSave.Visible = true;
                }
                else if (cbLeaveType.Text != "C-LEAVE")
                {
                    btnSave.Visible = true;
                }
                else
                {
                    btnSave.Visible = false;
                }

                if (cbLeaveType.Text == "MATERNITY")
                {
                    lblLeaveDays.Visible = false;

                    if (areMaternityAvaialble)
                    {
                        dtLeaveTo.Visible = false;
                        dtLeaveFrom.Location = new Point(136, 188);
                        label11.Visible = false;
                        label10.Location = new Point(16, 188);
                        rbPost.Visible = true;
                        rbPre.Visible = true;
                        picInformation.Visible = true;
                    }
                    else
                    {
                        myMessageBox msg =
                            new myMessageBox("\n" + txtEmpName.Text + "  has already \ntaken 3 Maternity Leaves. ", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        btnSave.Visible = false;
                    }
                }
                else
                {
                    dtLeaveTo.Visible = true;
                    dtLeaveFrom.Location = new Point(136, 150);
                    label11.Visible = true;
                    label10.Location = new Point(16, 155);
                    rbPost.Visible = false;
                    rbPre.Visible = false;
                    picInformation.Visible = false;

                }

                if (cbLeaveType.Text == "DUTY TRANSFER")
                {
                    frmDutyTransfer transfer = new frmDutyTransfer(Int32.Parse(txtEmpID.Text));
                    transfer.ShowDialog();
                }
            }
            else
            {
                btnSave.Enabled = false;
            }



            if (cbLeaveType.Text == "IDDAH")
            {
                rbDeathSpouce.Checked = true;
                dtLeaveTo.Enabled = false;
                dtLeaveFrom.Location = new Point(136, 178);
                label10.Location = new Point(21, 178);
                rbDeathSpouce.Visible = true;
                rbKhula.Visible = true;
                rbDeathSpouce.Enabled = true;
                rbKhula.Enabled = true;
            }
            else
            {
                dtLeaveFrom.Value = DateTime.Now;
                dtLeaveTo.Value = DateTime.Now;
                rbDeathSpouce.Checked = false;
                rbKhula.Checked = false;
                dtLeaveTo.Enabled = true;
                rbDeathSpouce.Visible = false;
                rbKhula.Visible = false;
                rbDeathSpouce.Enabled = false;
                rbKhula.Enabled = false;
            }
        }

        private void GetPLBalance(int empid)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                int pl_earned, pl_taken, pl_balance;

                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select sum(PL_Earned) from tblEmployeePLBalance where employeeid=" + empid, conn);

                    pl_earned = Convert.ToInt32(cmd.ExecuteScalar());
                    lblPLEarned.Text = pl_earned.ToString();
                    cmd.Dispose();

                    cmd = new SqlCommand("select sum(totaldays) from Leave where leavetype='P-LEAVE' and empid=" + empid, conn);

                    pl_taken = Convert.ToInt32(cmd.ExecuteScalar());
                    lblPLTaken.Text = pl_taken.ToString();
                    cmd.Dispose();

                    if (pl_earned < pl_taken)
                    {
                        lblPLBalance.Text = "0";
                    }
                    else
                    {
                        pl_balance = pl_earned - pl_taken;
                        lblPLBalance.Text = pl_balance.ToString();
                    }


                    Logger("SUCCESS : OK || GetPLBalance() || frmLeave.cs");

                }
                catch (Exception exception)
                {
                    if (userType != "PG")
                    {
                        Logger("ERROR : " + exception.Message.ToString() + " || GetPLBalance() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                        myMessageBox msg = new myMessageBox("\nOpening PL Balance Unavailable\n Insert PL Balance ", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        lblPLBalance.Text = "0";
                        lblPLEarned.Text = "0";
                        lblPLTaken.Text = "0";
                    }

                }
                finally
                {
                    conn.Close();
                }

            }

        }



        private void frmLeave_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        #endregion

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtLeaveFrom.Enabled == false && dtLeaveTo.Enabled == false)
            {
                System.Windows.Forms.MessageBox.Show("Only leaves for the years " + yearnow + " and " + yearnow + 1 + " are allowed", "Year Disabled");
            }
            else
            {
                try
                {
                    if (cbLeaveType.Text == "MATERNITY")
                    {
                        toDatetime = fromDatetime.AddDays(maternityMaxDays - 1);
                    }
                    noOfLeaves = (toDatetime - fromDatetime).Days + 1;
                    FortyFiveDaysDate = fromDatetime.AddDays(maternityMaxDays - 1).ToString();
                    if (txtEmpID.Text == "")
                    {
                        System.Windows.Forms.MessageBox.Show("Employee ID Missing, please check");
                    }
                    else
                    {
                        if (CheckAttendanceonLeaveDate())
                        {

                            if (noOfLeaves > atMaxCasual && cbLeaveType.Text == "C-LEAVE" && empStatus == 5)
                            {
                                cLorPl = "P-LEAVE";
                            }

                            if (CheckDuplicateLeaveEntry() == true || HistoricLeaveEntry() == true)
                            {
                                myMessageBox message =
                                    new myMessageBox("\nLeaves for the mentioned dates \nhave already been entered", false);
                                message.ShowDialog();
                                message.Dispose();
                                ClearAllFields();
                                txtEmpID.Text = "";
                            }
                            else if (noOfLeaves > atMaxCasual && (empStatus == 5) &&
                                     cbLeaveType.Text == "C-LEAVE" && userType != "PG")
                            {
                                myMessageBox message = new myMessageBox(
                                    "CL Limit Exceeded\nMaximum CL are allowed for " + atMaxCasual + " days!", false);
                                message.ShowDialog();
                                message.Dispose();
                            }
                            else
                            {
                                {
                                    if (rbPre.Checked == false && rbPost.Checked == false && cbLeaveType.Text == "MATERNITY")
                                    {
                                        myMessageBox msg =
                                            new myMessageBox("\nPlease use <!>  to mark \nPost or Pre Netal Leaves", false);
                                        msg.ShowDialog();
                                        msg.Dispose();
                                    }
                                    else
                                    {

                                        if (cbLeaveType.Text != "MATERNITY" && dtLeaveTo.Value.Date < dtLeaveFrom.Value.Date)
                                        {
                                            myMessageBox msg =
                                                new myMessageBox("\nInvalid date selected \nPlease select proper date!", false);
                                            msg.ShowDialog();
                                            msg.Dispose();
                                            ClearAllFields();
                                        }
                                        else
                                        {
                                            int diff = (dtLeaveTo.Value.Date - dtLeaveFrom.Value.Date).Days + 1;
                                            if (diff > Int32.Parse(lbBalance.Text) && cbLeaveType.Text == "C-LEAVE" && isLeaveExceed == false)
                                            {
                                                myMessageBox msg = new myMessageBox(
                                                    "You cannot take more leaves than \nyour leave balance for the year",
                                                    false);
                                                msg.ShowDialog();
                                                msg.Dispose();
                                                ClearAllFields();
                                            }
                                            else
                                            {
                                                DialogResult confirmSave = System.Windows.Forms.MessageBox.Show(
                                                    "Are you sure you want to save this record for " + txtEmpName.Text,
                                                    "Confirmation",
                                                    MessageBoxButtons.YesNo);
                                                if (confirmSave == DialogResult.Yes)
                                                {
                                                    ExecutionLeaveTypeClauses();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            myMessageBox msg = new myMessageBox("\nLeave can not be entered for the \nEmployee who is marked present \nbetween the selected days!", false);
                            msg.ShowDialog();
                            msg.Dispose();
                        }
                    }

                    Logger("SUCCESS : OK || btnSave_Click() || frmLeave.cs");
                }
                catch (Exception exception)
                {
                    Logger("ERROR : " + exception.Message.ToString() + " || btnSave_Click() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                    throw exception;
                }
            }

        }

        private void picInformation_Click(object sender, EventArgs e)
        {
            try
            {
                if (maternityLeaveCount == 0)
                {
                    if (txtEmpID.Text == "")
                    {
                        myMessageBox msg = new myMessageBox("\n" + "Select an Employee first to proceed", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    else
                    {
                        myMessageBox msg = new myMessageBox("\n" + txtEmpName.Text + " havent \ntaken any Maternity Leaves before", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        rbPost.Enabled = false;
                        rbPre.Enabled = true;
                        rbPre.Checked = true;
                    }

                }
                else
                {
                    frmMaternityLeavesTable maternity = new frmMaternityLeavesTable(Convert.ToInt32(txtEmpID.Text));
                    maternity.Show();
                    string PreoPost = frmMaternityLeavesTable.lastLeaveType.Trim();
                    DateTime MaternityEndDate = frmMaternityLeavesTable.lastLeaveEndDate;
                    int durationBetweenPrePost = (DateTime.Today - MaternityEndDate).Days;

                    if (PreoPost == "PRE NETAL" && durationBetweenPrePost <= 180)
                    {
                        rbPre.Enabled = false;
                        rbPost.Enabled = true;
                        rbPost.Checked = true;
                    }
                    if (PreoPost == "POST NETAL")
                    {
                        rbPost.Enabled = false;
                        rbPre.Enabled = true;
                        rbPre.Checked = true;
                    }
                }
            }
            catch (Exception exception)
            {
                Logger("ERROR : " + exception.Message.ToString() + " || picInformation_Click() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }

        private void test_Click(object sender, EventArgs e)
        {
            frmDeleteLeaves del = new frmDeleteLeaves();
            del.ShowDialog();
        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
        }

        private void btnSave_Enter(object sender, EventArgs e)
        {
            btnSave.ForeColor = Color.DarkGreen;
            btnSave.Size = new Size(150, 44);
        }

        private void btnSave_Leave(object sender, EventArgs e)
        {
            btnSave.ForeColor = Color.Black;
            btnSave.Size = new Size(147, 38);
        }

        private void btnClose_Enter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
            btnClose.Size = new Size(150, 44);
        }

        private void btnClose_Leave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Black;
            btnClose.Size = new Size(147, 38);
        }


        public static void VerifyDir(string path)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                if (!dir.Exists)
                {
                    dir.Create();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        public static void Logger(string lines)
        {
            string path = Application.StartupPath + "\\Log\\";
            VerifyDir(path);
            string fileName = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + "_Logs.txt";
            try
            {
                System.IO.StreamWriter file = new System.IO.StreamWriter(path + fileName, true);
                file.WriteLine(DateTime.Now.ToString() + ": " + lines);
                file.Close();
            }
            catch (Exception) { }

        }


        private void rbDeathSpouce_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDeathSpouce.Checked == true)
            {
                DateTime set = dtLeaveFrom.Value;
                dtLeaveTo.Value = set.AddDays(atSpouseDeath - 1);
            }
            else if (rbKhula.Checked == true)
            {
                DateTime set = dtLeaveFrom.Value;
                dtLeaveTo.Value = set.AddDays(atKhula - 1);
            }
        }

        private void cbLeaveType_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

        }
    }
}


