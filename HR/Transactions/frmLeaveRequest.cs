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
        LeaveRequests leaves = new LeaveRequests();
        LeavesDB leavesDB = new LeavesDB();
        HRHRMasterDataDB masterdataDB = new HRHRMasterDataDB();
        Dictionary<string, object> LeaveMasterData = new Dictionary<string, object>();

        public UserDB objUserDB = new UserDB();
        private Employee employee = new Employee();
        public static bool IsLoaded = false;
          private bool isPGUser = false;
        LeavePolicy policy = new LeavePolicy();
        LeavePolicyDB _policyDB = new LeavePolicyDB();
        int employeeNumber =0;
        EmployeeDB employeeDB = new EmployeeDB();
       
        DataTable policyTable = new DataTable();
        private DateTime serverDate = Helper.ServerTime();
        TimeSpan leavedays;
       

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
                leaves = new LeaveRequests();
                leaves.Startdate = dtLeaveFrom.Value.Date.ToString();
                leaves.Enddate = dtLeaveTo.Value.Date.ToString();;
                leaves.LeaveTypeID = (int)cbLeaveType.SelectedValue;
                leaves.TotalDays = (int)leavedays.TotalDays;
                leaves.EmpID = employee.EmployeeID;
               
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
               return false;
            }

        }
          private bool LeavePolicyCheck()
        {
            //Testing Casual Leave Policy
            if (cbLeaveType.SelectedValue == (object)1)
            {
                if (leavedays.TotalDays > policy.MaxDays)
                {
                    Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Maximum Days allowed for {policy.PolicyName}","Max Days",RadMessageIcon.Exclamation);
                    return false ;

                }else if (leavedays.TotalDays > Convert.ToInt32(lbBalance.Text))
                {
                     Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Leave Balance he has","Leave Balance",RadMessageIcon.Exclamation);
                    return false ;
                }

                return true;
            }

            //Testing Previledge Leave Policy
            if (cbLeaveType.SelectedValue == (object)2)
            {
                if (leavedays.TotalDays > Convert.ToInt32(lblPLBalance.Text))
                {
                    Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Leave Balance he has","Leave Balance",RadMessageIcon.Exclamation);
                    return false ;
                }

                return true;
            }
            

            return false ;


        }
        public bool Save()
        {
             if (MappDataWithObject())
            {


                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                        m_objUser.BranchID))
                {
                    if(LeavePolicyCheck())
                    {
                        SaveData();
                        //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);
                    }
                    
                   
                }
                else
                {
                    return false;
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
               leavesDB.InsertLeaveRequest(leaves, m_objUser);
                Helper.SaveMessage($"{policy.PolicyName} Requests");
                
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
            GetLeavePolicyData();
            GetYearAndLeaveType();

          
            policy = _policyDB.GetLeavePolicyByTypes(employee.EmployementTypeID, (int)cbLeaveType.SelectedValue);
            lblLeaveAllowed.Text =policy.TotalDays.ToString();
            //lbCLTaken.Text =leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text).ToString();
            lbBalance.Text = (policy.TotalDays - Convert.ToInt32(lbCLTaken.Text)).ToString();
            PLData pLData = leavesDB.GetTotalAvailablePLBalance(employeeNumber);
            lblPLBalance.Text = pLData.PLBalance.ToString();
            lblPLEarned.Text = pLData.TotalPL.ToString();
            lblPLTaken.Text = pLData.PLTaken.ToString();

            if (m_objUser.CostCenterID == 33)
            {
                isPGUser = true;
            }
            else
            {
                isPGUser = false;
            }

             dtLeaveFrom.Value  =dtLeaveTo.Value = DateTime.Now;
        }
        
        private void GetLeavePolicyData()   
        {
            try
            {
               policyTable = _policyDB.GetAllLeavePolicy(isActive: true);
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveMaster() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

            }
        }

        private void GetYearAndLeaveType()
        {
            try
            {
              
                 var atBackYear = Convert.ToInt32(
                    policyTable.AsEnumerable()
                    .Where(x => x.Field<int>("Id") == 1)
                    .Select(row => row.Field<byte>("BackYearsAllowed"))
                    .FirstOrDefault());
       

                for (int i = serverDate.Year + 1; i >= serverDate.Year - atBackYear; i--)
                {
                    cbYear.Items.Add(i.ToString());
                }
                cbYear.SelectedIndex = 1;

                dtLeaveFrom.MinDate = new DateTime(serverDate.Year - atBackYear, 1, 1);
                dtLeaveFrom.MaxDate = new DateTime(serverDate.Year + 1, 12, 31);
                dtLeaveTo.MinDate = new DateTime(serverDate.Year - atBackYear, 1, 1);
                dtLeaveTo.MaxDate = new DateTime(serverDate.Year + 1, 12, 31);
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || GetYearAndLeaveType() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                Helper.CustomMessage("No location allocated to User", "Information", RadMessageIcon.Exclamation);
               
            }
        }

              

        private void dtLeaveFrom_ValueChanged(object sender, EventArgs e)
        {
             SelectedDateChange();
        }

        private void dtLeaveTo_ValueChanged(object sender, EventArgs e)
        {
             
            SelectedDateChange();
        }

        private void cbLeaveType_SelectedIndexChanged(object sender,
            Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
             if (cbLeaveType.SelectedIndex > -1 && employeeNumber!=0)
            {
                if (cbLeaveType.SelectedValue != (object)1)
                {
                    policy = _policyDB.GetLeavePolicyByTypes(employee.EmployementTypeID, (int)cbLeaveType.SelectedValue);
                }
                else
                {
                    policy = _policyDB.GetLeavePolicyByTypes(employee.EmployementTypeID, (int)cbLeaveType.SelectedValue);
                     lblLeaveAllowed.Text =policy.TotalDays.ToString();
                    //lbCLTaken.Text =leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text).ToString();//, cbYear.Text).ToString();
                    lbBalance.Text = (policy.TotalDays - Convert.ToInt32(lbCLTaken.Text)).ToString();
                }
                
                
            }
        }

         private void SelectedDateChange()
        {
            var fromDate= dtLeaveFrom.Value.Date;
            var toDate= dtLeaveTo.Value.Date.AddDays(1);

            // Get the difference of two dates
            leavedays = (toDate-fromDate);


           
            if (dtLeaveTo.Value < dtLeaveFrom.Value)
            {
                lblLeaveDays.Text = "SELECT A VALID DATE PLEASE";
            }
            else
            {
                if (leavedays.Days <= 1)
                {
                    lblLeaveDays.Text = "SYSTEM WILL SAVE " + Math.Abs(leavedays.Days) + " DAY OF LEAVE";
                }
                else
                {
                    lblLeaveDays.Text = "SYSTEM WILL SAVE " + Math.Abs(leavedays.Days) + " DAYS OF LEAVES";
                }
            }
        }
        
       
    }
}