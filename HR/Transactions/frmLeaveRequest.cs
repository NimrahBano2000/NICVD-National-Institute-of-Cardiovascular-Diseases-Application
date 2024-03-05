using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Security;
using Utilities;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HRMS
{
    public partial class frmLeaveRequest : FormExtention
    {
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        Leaves leaves = new Leaves();
        LeavesDB leavesDB = new LeavesDB();
        HRHRMasterDataDB masterdataDB = new HRHRMasterDataDB();
        Dictionary<string, object> LeaveMasterData = new Dictionary<string, object>();

        public UserDB objUserDB = new UserDB();
        private Employee employee = new Employee();
        public static bool IsLoaded = false;
        private DateTime toDatetime = DateTime.Today;
        private DateTime fromDatetime = DateTime.Today;
        private string fromDate;
        private string toDate;
        private int atSpouseDeath;
        private int atKhula;
        private int employmentType;
        private bool areMaternityAvaialble;
        private List<int> SeniorDocList;
        private List<int> JuniorDocList;
        private DateTime serverDate = Helper.ServerTime();
        private int permanentLeavesCasual;
        private int contractLeavesCasual;
        private int computedLeavesCasual;
        private bool PG_calcLeavefrmJoining;
        private bool HR_calcLeavefrmJoining;

        private bool isLeaveExceed;
        private int leaveBalance;

        public frmLeaveRequest()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmLeaveRequest(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }


        private void frmBinCard_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }

        #region UCToolBar_Event

        public override bool Save_Document()
        {
            try
            {
                //if (isValidated)
                Save();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }

            return true;
        }

        public override bool UpdateRecord()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }

        private bool canUpdate()
        {
            return true;
        }

        public override void ClearControls()
        {
            bUpdateMode = false;
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

        }


        bool MappDataWithObject()
        {
            try
            {


                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }

        }

        public bool Save()
        {
            if (MappDataWithObject())
            {

                if (bUpdateMode)
                {
                    if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                            m_objUser.BranchID))
                    {
                        Update();

                        bUpdateMode = false;
                        ClearControl();
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                            m_objUser.BranchID))
                    {
                        SaveData();
                        //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);

                    }
                    else
                    {
                        return false;
                    }
                }


                ClearControls();
                return true;
            }
            else
            {
                Helper.CustomMessage("Required fields are Missing, Please Check", "Warning", RadMessageIcon.Error);
            }

            return true;
        }

        private void SaveData()
        {
            //Insert statement
            try
            {
                // positionDB.InsertPositionRequirements(position,cmbQualification,cmbDiploma,cmbCertification);
                Helper.SaveMessage("Position Requirement");
                bUpdateMode = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        private void Update()
        {
            try
            {
                //codeDB.UpdateMasterItemCode(code);
                //sitionDB.UpdatePositionRequirements(position);
                Helper.UpdateMessage("Position Requirement");

            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion


        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cbLeaveType, 146, m_objUser.BranchID);
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            GetYearAndLeaveType();
            txtEmpID.Text = m_objUser.EmployeeId.ToString();
            employee = new EmployeeDB().GetEmployee(m_objUser.EmployeeId);
            employmentType = employee.EmployementTypeID;
            LastLeaveTaken();
            GetLeaveMasterData();
            GetLeaveBalance(employee.EmployeeID);

            lblEmpName.Text = employee.EmployeeName;
            areMaternityAvaialble = leavesDB.AreMaternetityLeavesAvailable(employee.EmployeeID);
            DataTable dt = leavesDB.GetAllLeaves(employee.EmployeeID);
            dgvLeaves.DataSource = dt;

            if (employee.IsPG)
            {
                SeniorDocList = masterdataDB.GetSeniorDocDesignations();
                JuniorDocList = masterdataDB.GetJuniorDocDesignations();
            }
        }
        
        private void GetYearAndLeaveType()
        {
            try
            {
              
                int atBackYear =  atBackYear = 1;//Convert.ToInt32(LeaveMasterData["BackYearsAllowed"]);
                //Restricting user for 1 year back leave only
               


                for (int i = serverDate.Year + 1; i >= serverDate.Year - atBackYear; i--)
                {
                    cbYear.Items.Add(i.ToString());
                }
                cbYear.SelectedIndex = 1;

                dtLeaveFrom.MinDate = new DateTime(serverDate.Year - atBackYear, 1, 1);
                dtLeaveFrom.MaxDate = new DateTime(serverDate.Year + 1, 12, 31);
                dtLeaveTo.MinDate = new DateTime(serverDate.Year - atBackYear, 1, 1);
                dtLeaveTo.MaxDate = new DateTime(serverDate.Year + 1, 12, 31);

                ////Leave Type Section
                //SqlConnection conn = Connection.FACEIDConnectionString;
                //{
                //    conn.Open();
                //    SqlCommand cmd = new SqlCommand("select leavetype from tblLeaveType where LeaveTypeID not in (4,5,6)", conn);
                //    SqlDataReader reader = cmd.ExecuteReader();
                //    cbLeaveType.Items.Clear();
                //    while (reader.Read())
                //    {
                //        cbLeaveType.Items.Add(reader["leavetype"].ToString());
                //    }

                //    cbLeaveType.Items.Add("MATERNITY");
                //    if (isPGUser)
                //    {
                //        cbLeaveType.Items.Add("DUTY TRANSFER");
                //        //cbLeaveType.Items.Remove("P-LEAVE");
                //        cbLeaveType.SelectedIndex = 0;

                //    }

                //    conn.Close();

                    //Logger("SUCCESS : OK || GetYearAndLeaveType() || frmLeave.cs");
                //}
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || GetYearAndLeaveType() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                Helper.CustomMessage("No location allocated to User", "Information", RadMessageIcon.Exclamation);
               
            }
        }

        private void GetLeaveMasterData()
        {
            try
            {
                DataTable dt = new HRHRMasterDataDB().GetAllHRMasterData();
                LeaveMasterData = dt.AsEnumerable()
                    .ToDictionary(row => row.Field<string>("Property"), row => row["Value"]);

                HR_calcLeavefrmJoining = Convert.ToBoolean(LeaveMasterData["HR_CalcLeaveFrmJoinDate"]);
                PG_calcLeavefrmJoining = Convert.ToBoolean(LeaveMasterData["PG_CalcLeaveFrmJoinDate"]);
                permanentLeavesCasual = Convert.ToInt32(LeaveMasterData["Permanent_TotalCasual"]);
                contractLeavesCasual = Convert.ToInt32(LeaveMasterData["Contract_MaxLeaves"]);
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveMaster() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

            }
        }

        private void LastLeaveTaken()
        {
            try
            {
                DataRow row = leavesDB.LastLeaveTaken(txtEmpID.Text);
                var totaldays = row["totaldays"].ToString();
                var leaveDate = Convert.ToDateTime(row["startdate"]).ToString("dddd, dd MMMM yyyy");
                var leavetype = "";

                switch (Convert.ToInt32(row["LeaveTypeID"]))
                {
                    case 1:
                        leavetype = "Casual Leave";
                        break;

                    case 2:
                        leavetype = "Day-Off";
                        break;
                    case 3:
                        leavetype = "Due Rest";
                        break;
                    case 4:
                        leavetype = "Excess C-Leave";
                        break;
                    case 5:
                        leavetype = "Excess P-Leave";
                        break;
                    case 6:
                        leavetype = "IDDAH";
                        break;
                    case 8:
                        leavetype = "Not Recommended C-Leave";
                        break;
                    case 9:
                        leavetype = "Not Recommended P-Leave";
                        break;
                    case 11:
                        leavetype = "P-LEAVE";
                        break;
                    case 12:
                        leavetype = "Post Netal Maternity";
                        break;
                    case 13:
                        leavetype = "Pre Netal Maternity";
                        break;
                    case 14:
                        leavetype = "Without Pay";
                        break;

                }

                lblLastLeave.Visible = true;
                lblLastLeave.Text = ($"Last leave taken was {leavetype} for {totaldays} day on {leaveDate}").ToUpper();
            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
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

            if (cbLeaveType.Text == "IDDAH")
            {

                if (rbDeathSpouce.IsChecked)
                {
                    DateTime set = dtLeaveFrom.Value;
                    dtLeaveTo.Value = set.AddDays(atSpouseDeath - 1);

                }
                else if (rbKhula.IsChecked)
                {
                    DateTime set = dtLeaveFrom.Value;
                    dtLeaveTo.Value = set.AddDays(atKhula - 1);
                }
            }
        }

        private void cbLeaveType_SelectedIndexChanged(object sender,
            Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cbLeaveType.SelectedIndex != -1)
            {
                //btnSave.Enabled = true;
                noPLforContractEmployee();
                if (cbLeaveType.Text == "C-LEAVE" && leaveBalance > 0)
                {

                    ucToolBar2.btnSave.Enabled = false;
                    ucToolBar2.btnSavenClose.Enabled = true;
                    ucToolBar2.btnDelete.Enabled = false;
                }
                else if (cbLeaveType.Text != "C-LEAVE")
                {
                    ucToolBar2.btnSave.Enabled = false;
                    ucToolBar2.btnSavenClose.Enabled = true;
                    ucToolBar2.btnDelete.Enabled = false;
                }
                else
                {
                    ucToolBar2.btnSave.Enabled = false;
                    ucToolBar2.btnSavenClose.Enabled = false;
                    ucToolBar2.btnDelete.Enabled = false;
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

                        Helper.CustomMessage(lblEmpName.Text + "  has already \\ntaken 3 Maternity Leaves. ",
                            "Information", RadMessageIcon.Exclamation);

                        ucToolBar2.btnSave.Enabled = false;
                        ucToolBar2.btnSavenClose.Enabled = false;
                        ucToolBar2.btnDelete.Enabled = false;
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

                //if (cbLeaveType.Text == "DUTY TRANSFER")
                //{
                //    frmDutyTransfer transfer = new frmDutyTransfer(Int32.Parse(txtEmpID.Text));
                //    transfer.ShowDialog();
                //}
            }
            else
            {
                ucToolBar2.btnSave.Enabled = false;
                ucToolBar2.btnSavenClose.Enabled = false;
                ucToolBar2.btnDelete.Enabled = false;
            }



            if (cbLeaveType.Text == "IDDAH")
            {
                rbDeathSpouce.IsChecked = true;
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
                rbDeathSpouce.IsChecked = false;
                rbKhula.IsChecked = false;
                dtLeaveTo.Enabled = true;
                rbDeathSpouce.Visible = false;
                rbKhula.Visible = false;
                rbDeathSpouce.Enabled = false;
                rbKhula.Enabled = false;
            }
        }

        private void noPLforContractEmployee()
        {
            try
            {
                if (cbLeaveType.Text == "P-LEAVE" && (employmentType == 3 || employmentType == 4))
                {
                    //btnSave.Visible = false;

                    Helper.CustomMessage("Employees \nare not allowed any P-Leaves".ToUpper(), "Information",
                        RadMessageIcon.Exclamation);
                    cbLeaveType.Text = "C-LEAVE";

                }
                //Logger("SUCCESS : OK || noPLforContractEmployee() || frmLeave.cs");
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || noPLforContractEmployee() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                throw exception;
            }
        }

        private void GetLeaveBalance(int empNo)
        {
            try
            {
                DateTime EmployeeYearStarts;
                
                if (employee.IsPG)
                {
                    if (PG_calcLeavefrmJoining)
                    {
                        EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), employee.Statusdate.Month, employee.Statusdate.Day);
                        
                        if (employmentType == 1)
                        {

                        }
                        else if (employmentType == 3)
                        {


                        }
                    }
                    else
                    {
                        EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), 1, 1);

                        if (employmentType == 1)
                        {

                        }
                        else if (employmentType == 3)
                        {


                        }
                    }
                    
                }
                else
                {
                    if (HR_calcLeavefrmJoining)
                    {
                        EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), employee.Statusdate.Month, employee.Statusdate.Day);

                        if (employmentType == 1)
                        {


                        }
                        else if (employmentType == 3 || employmentType == 4)
                        {

                        }
                    }
                    else
                    {
                        EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), 1, 1);

                        if (employmentType == 1)
                        {


                        }
                        else if (employmentType == 3 || employmentType == 4)
                        {

                        }
                    }


                   
                }
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }
    }
}