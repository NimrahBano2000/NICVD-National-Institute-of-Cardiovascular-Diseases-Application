using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.Shared.Json;
using Telerik.WinControls;
using Utilities;
using static Telerik.WinControls.VirtualKeyboard.VirtualKeyboardNativeMethods;

namespace HRMS.Transactions
{
    public partial class frmLeaves : FormExtention
    {
        int _menuID = Utilities.UserMenu.Leaves;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        private bool isPGUser = false;
        private DataTable previousLeaves;
        LeavePolicy policy = new LeavePolicy();
        LeavePolicyDB _policyDB = new LeavePolicyDB();
        int employeeNumber = 0;
        Employee employee;// = new Employee();
        EmployeeDB employeeDB = new EmployeeDB();
        LeaveRequests leaves = new LeaveRequests();
        LeavesDB leavesDB = new LeavesDB();
        DataTable policyTable = new DataTable();
        private DateTime serverDate = Helper.ServerTime();
        //TimeSpan leavedays;
        int leavedays = 0;
        List<int> orgList = new List<int>();


        private void GetUserOrganizations()
        {
            orgList = employeeDB.GetEmployeeOrganizations(m_objUser.EmployeeId);
            
        }

        public frmLeaves()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }

        public frmLeaves(int menuID)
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
                if (employee.EmployeeID > 0)
                {
                    if (!CheckOverLappingLeaves(dtLeaveFrom.Value, dtLeaveTo.Value))
                    {
                        if (!CheckExtendingLeaves(dtLeaveFrom.Value))
                        {
                            Save();
                        }
                        else
                        {
                            Helper.CustomMessage($"Can not create new leave on next day after ending previous leave.", "Extending Leave!", RadMessageIcon.Exclamation);
                        }
                    }
                    else
                    {
                        Helper.CustomMessage($"Leave dates overlap with existing leave requests. Please choose different dates.", "Overlapping Leave Dates!", RadMessageIcon.Exclamation);
                    }
                }
                else
                {
                    Helper.CustomMessage($"Select Employee before Saving any leaves.", "Employee not Selected!", RadMessageIcon.Exclamation);
                }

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
            ClearAllFields();
            cbLeaveType.SelectedIndex = 0;
            cbYear.Text = DateTime.Now.Year.ToString();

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
                leaves.Enddate = dtLeaveTo.Value.Date.ToString();
                leaves.LeaveTypeID = (int)cbLeaveType.SelectedValue;
                //leaves.TotalDays = (int)leavedays.TotalDays;
                leaves.TotalDays = leavedays;
                leaves.Remarks = txtRemark.Text;
                leaves.EmpID = employee.EmployeeID;

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }

        }

        private bool CheckOverLappingLeaves(DateTime from, DateTime to)
        {
            try
            {
                var rows = previousLeaves.AsEnumerable();
                // Check if any existing leave request overlaps with the new leave request
                bool overlap = rows.Any(row =>
                {
                    DateTime existingFromDate = row.Field<DateTime>("Startdate");
                    DateTime existingToDate = row.Field<DateTime>("Enddate");

                    return (from >= existingFromDate && from <= existingToDate) ||
                           (to >= existingFromDate && to <= existingToDate) ||
                           (from <= existingFromDate && to >= existingToDate);
                });

                return overlap;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return false;
            }


            //foreach (DataRow row in previousLeaves.Rows)
            //{
            //    DateTime existingFromDate = DateTime.Parse(row["Startdate"].ToString());
            //    DateTime existingToDate = DateTime.Parse(row["Enddate"].ToString());

            //    // Check for overlap
            //    if ((from >= existingFromDate && from <= existingToDate) ||
            //        (to >= existingFromDate && to <= existingToDate) ||
            //        (from <= existingFromDate && to >= existingToDate))
            //    {
            //        return true; // Overlap found
            //    }
            //}

            return false; // No overlap
        }

        private bool CheckExtendingLeaves(DateTime from)
        {
            try
            {
                var rows = previousLeaves.AsEnumerable();
                // Check if any existing leave request overlaps with the new leave request
                // only check for PL as requested by NICVD team on Sep 2, 2024
                if(cbLeaveType.SelectedValue.ToString() == "1")
                {
                    bool overlap = rows.Where(w => w.Field<string>("LeaveType") == "PL").Any(row =>
                    {
                        DateTime existingToDate = row.Field<DateTime>("Enddate").AddDays(1);

                        return from == existingToDate;
                    });

                    return overlap;
                }

                return false;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return false;
            }


            //foreach (DataRow row in previousLeaves.Rows)
            //{
            //    DateTime existingFromDate = DateTime.Parse(row["Startdate"].ToString());
            //    DateTime existingToDate = DateTime.Parse(row["Enddate"].ToString());

            //    // Check for overlap
            //    if ((from >= existingFromDate && from <= existingToDate) ||
            //        (to >= existingFromDate && to <= existingToDate) ||
            //        (from <= existingFromDate && to >= existingToDate))
            //    {
            //        return true; // Overlap found
            //    }
            //}

            return false; // No overlap
        }

        private void ClearAllFields()
        {
            txtEmpID.Text = "";
            txtEmpName.Text = "";
            txtEmpStatus.Text = "";
            txtDesignation.Text = "";
            txtDeptName.Text = "";
            txtLocation.Text = "";
            lbCLTaken.Text = "";
            txtRemark.Text = "";
            txtTotalDays.Text = "1";
            txtJoiningDate.Text = "";

            dgvPreviousLeaves.DataSource = null;

            //lblLastRecord.Text = "";

            //btnSave.Enabled = false;
            lbBalance.Text = "";
            lblLeaveAllowed.Text = "";
            dtLeaveTo.Value = serverDate;
            dtLeaveFrom.Value = serverDate;
            this.ActiveControl = txtEmpID;


            //pictureBox2.Visible = false;
        }

        public bool Save()
        {
            if (MappDataWithObject())
            {


                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                        m_objUser.BranchID))
                {
                    if (LeavePolicyCheck())
                    {
                        SaveData();
                        previousLeaves = leavesDB.GetAllLeavesRequest(empID: employeeNumber, isactive: true);
                        dgvPreviousLeaves.DataSource = previousLeaves;
                        //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);

                        ClearControls();
                    }


                }
                else
                {
                    return false;
                }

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
                Helper.SaveMessage($"{policy.PolicyName}");

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }


        #endregion


        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cbLeaveType, 146, m_objUser.BranchID);
        }

        private void frmLeaves_Load(object sender, EventArgs e)
        {
            ClearControls();
            IsLoaded = true;
            BindCombos();
            GetLeavePolicyData();
            GetYearAndLeaveType();
            GetUserOrganizations();

            if (m_objUser.CostCenterID == 33)
            {
                isPGUser = true;
            }
            else
            {
                isPGUser = false;
            }

            dtLeaveFrom.Value = dtLeaveTo.Value = DateTime.Now;

        }

        private bool LeavePolicyCheck()
        {
            //Testing Casual Leave Policy
            //if (Convert.ToInt32(cbLeaveType.SelectedValue) == 1)
            //{
            //    //if (leavedays.TotalDays < policy.MinDays || leavedays.TotalDays >= policy.MaxDays)
            //    if (leavedays < policy.MinDays || leavedays > policy.MaxDays)
            //    {
            //        Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Maximum Days allowed for {policy.PolicyName}", "Max Days", RadMessageIcon.Exclamation);
            //        return false;
            //    }
            //    //if (leavedays.TotalDays > Convert.ToInt32(lbBalance.Text))                
            //    if (leavedays > Convert.ToInt32(lbBalance.Text))
            //    {
            //        Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Leave Balance he has", "Leave Balance", RadMessageIcon.Exclamation);
            //        return false;
            //    }

            //    return true;
            //}

            if (policy.FemaleOnly == true && employee.GenderId != 2)
            {
                Helper.CustomMessage($"Policy is applicable to Females Only", "Female Only Policy", RadMessageIcon.Exclamation);
                return false;
            }

            if(cbLeaveType.SelectedValue.ToString() == "6")
            {
                var rows = previousLeaves.AsEnumerable();
            
                bool overlap = rows.Where(w => w.Field<string>("LeaveType") == "PRE").Any();
                if (overlap == false)
                {
                    Helper.CustomMessage($"PRE-NATAL Leaves are not exist in system, please assign those first", "No PRE-NATAL Leaves", RadMessageIcon.Exclamation);
                    return false;
                }
            }


            if (leavedays < policy.MinDays)
            {
                Helper.CustomMessage($"Applicant is asking for less days of leaves compared to the Minimum Days allowed for {policy.PolicyName}", "Minimum Days ", RadMessageIcon.Exclamation);
                return false;

            }

            //if (leavedays.TotalDays > policy.MaxDays)
            if (leavedays > policy.MaxDays)
            {
                Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Maximum Days allowed for {policy.PolicyName}", "Max Days", RadMessageIcon.Exclamation);
                return false;
            }

            //Testing Previledge Leave Policy
            if (Convert.ToInt32(cbLeaveType.SelectedValue) == 2)
            {
                ////if (leavedays.TotalDays < policy.MinDays)
                //if (leavedays < policy.MinDays)
                //{
                //    Helper.CustomMessage($"Applicant is asking for Minimum Day allowed for {policy.PolicyName}", "Minimum Leave Days ", RadMessageIcon.Exclamation);
                //    return false;

                //}

                ////if (leavedays.TotalDays > policy.MaxDays)
                //if (leavedays > policy.MaxDays)
                //{
                //    Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Maximum Days allowed for {policy.PolicyName}", "Max Days", RadMessageIcon.Exclamation);
                //    return false;
                //}

                //if (leavedays.TotalDays > Convert.ToInt32(lblPLBalance.Text))
                if (leavedays > Convert.ToInt32(lblPLBalance.Text))
                {
                    Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Leave Balance he has", "Leave Balance", RadMessageIcon.Exclamation);
                    return false;
                }

                return true;
            }
            else
            {
                if (leavedays > Convert.ToInt32(lbBalance.Text))
                {
                    Helper.CustomMessage($"Applicant is asking for more days of leaves compared to the Leave Balance he has", "Leave Balance", RadMessageIcon.Exclamation);
                    return false;
                }

                return true;
            }


            return false;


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
        private void picInformation_Click(object sender, EventArgs e)
        {

            try
            {
                if (true)//maternityLeaveCount == 0)
                {
                    if (txtEmpID.Text == "")
                    {
                        Helper.CustomMessage("Select an Employee first to proceed", "Information", RadMessageIcon.Exclamation);
                    }
                    else
                    {
                        Helper.CustomMessage($"{txtEmpName.Text} havent taken any Maternity Leaves before", "Information", RadMessageIcon.Exclamation);
                        rbPost.Enabled = false;
                        rbPre.Enabled = true;
                        rbPre.IsChecked = true;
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
                        rbPost.IsChecked = true;
                    }
                    if (PreoPost == "POST NETAL")
                    {
                        rbPost.Enabled = false;
                        rbPre.Enabled = true;
                        rbPre.IsChecked = true;
                    }
                }
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || picInformation_Click() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                //throw exception;
            }
        }

        private void cbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (employeeNumber != 0)
            //{
            //    if (Convert.ToInt32(cbYear.Text) < employee.DateOfJoining.Year && Convert.ToBoolean(LeaveMasterData["HR_CalcLeaveFrmJoinDate"]))
            //    {

            //        Helper.CustomMessage($"{txtEmpName.Text} has joined on {employee.DateOfJoining.Year}. Cant select year before Joining Date", "Information", RadMessageIcon.Exclamation);
            //        btnSave.Enabled = false;
            //    }
            //    else
            //    {
            //        btnSave.Enabled = true;
            //        lblLeaveYear.Text = cbYear.Text;

            //        //GetLeaveBalance(employeeNumber);
            //        if (cbYear.ValueMember != null && cbYear.ValueMember != "")
            //        {
            //           // GetLeaveBalance(employeeNumber);
            //            if (cbYear.SelectedIndex > 2)
            //            {
            //                dtLeaveFrom.Enabled = false;
            //                dtLeaveTo.Enabled = false;
            //            }
            //            else if (cbYear.SelectedIndex <= 2)
            //            {
            //                DateTime datenow = new DateTime(Convert.ToInt32(cbYear.Text), serverDate.Month, serverDate.Day);
            //                dtLeaveFrom.Enabled = true;
            //                dtLeaveTo.Enabled = true;
            //                dtLeaveFrom.Value = datenow;
            //                dtLeaveTo.Value = datenow;
            //            }
            //        }
            //    }
            //}

        }

        private void MapEmployee(string empid)
        {
            try
            {
                DataTable employeeTable = employeeDB.GetAllEmployee(employeeID: empid);
                employee = employeeDB.GetEmployee(Convert.ToInt32(empid));

                if (employeeTable.Rows.Count > 0)
                {

                    DataRow row = employeeTable.Rows[0];
                    txtEmpID.Text = empid;
                    employeeNumber = Convert.ToInt32(txtEmpID.Text);
                    txtEmpName.Text = row["EmployeeName"].ToString();
                    txtEmpStatus.Text = row["EmpStatus"].ToString();
                    txtDesignation.Text = row["Designation"].ToString();
                    txtDeptName.Text = row["DepartmentName"].ToString();
                    txtJoiningDate.Text = row["DateOfJoining"].ToString();
                    txtLocation.Text = row["LocationName"].ToString();

                }
            }
            catch (Exception e)
            {

                Helper.ErrorMessage(e);

            }
        }



        // private void txtEmpID_TextChanged(object sender, EventArgs e)
        // {
        //     btnSave.Enabled = false;
        // }

        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {

                    if (txtEmpID.Text == "")
                    {
                        ClearAllFields();
                        //btnSave.Enabled = false;
                        Helper.CustomMessage("Please input Employee Number", "Information", RadMessageIcon.Exclamation);

                    }
                    else

                    {
                        employeeNumber = Convert.ToInt32(txtEmpID.Text);
                        GetEmployeeInformation(employeeNumber);

                    }
                }
            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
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



            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }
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

        private void GetEmployeeInformation(int empid)
        {
            MapEmployee(empid.ToString());
            previousLeaves = leavesDB.GetAllLeavesRequest(empID: employeeNumber, isactive: true);
            if (previousLeaves.Rows.Count > 0)
            {
                dgvPreviousLeaves.DataSource = previousLeaves;
            }
            else
            {
                dgvPreviousLeaves.DataSource = null;
            }



            //btnSave.Enabled = true;
        }
        private void searchEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                var filter = " where isactive=1 and OrganizationID in (";
                foreach (var l in orgList)
                {
                    filter += l.ToString() + ",";
                }
                filter = filter.TrimEnd(',');
                filter += ") ";

                objRecordSearch.Filter = filter;

                objSecManagerDB.UpdateLov(93, filter);


                objRecordSearch.ShowDialog();
                objSecManagerDB.UpdateLov(93, $" where isactive=1");
                
                ClearControls();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    employeeNumber = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    GetEmployeeInformation(employeeNumber);

                    cbLeaveType_SelectedIndexChanged(null, null);
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void cbLeaveType_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cbLeaveType.SelectedIndex >= 0 && employeeNumber != 0)
            {

                policy = _policyDB.GetLeavePolicyByTypes(employee.EmployementTypeID, (int)cbLeaveType.SelectedValue);
                //lbCLTaken.Text = leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text).ToString();
                if (policy != null)
                {
                    lblLeaveAllowed.Text = policy.TotalDays.ToString();
                    //lbBalance.Text = (policy.TotalDays - Convert.ToInt32(lbCLTaken.Text)).ToString();

                }


                PLData pLData = leavesDB.GetTotalAvailablePLBalance(employeeNumber);
                lblPLBalance.Text = pLData.PLBalance.ToString();
                lblPLEarned.Text = pLData.TotalPL.ToString();
                lblPLTaken.Text = pLData.PLTaken.ToString();

                var pl = leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text, (int)cbLeaveType.SelectedValue);
                if (pl != null)
                {
                    if ((int)cbLeaveType.SelectedValue == 2)
                    {
                        lbCLTaken.Text = "0";
                        lbBalance.Text = "0";
                        lblLeaveAllowed.Text = "0";
                        lblLeaveType.Text = "";
                    }
                    else
                    { 
                        lbCLTaken.Text = pl.PLTaken.ToString();
                        lbBalance.Text = pl.PLBalance.ToString();
                        lblLeaveAllowed.Text = pl.TotalPL.ToString();
                        lblLeaveType.Text = cbLeaveType.Text;
                    }
                }



            }
        }

        private void cbYear_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            //if (cbYear.SelectedIndex > -1 && employeeNumber != 0 && cbLeaveType.SelectedValue == (object)1)
            //{
            //    //lbCLTaken.Text = leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text).ToString();
            //    //lbBalance.Text = (policy.TotalDays - Convert.ToInt32(lbCLTaken.Text)).ToString();
            //    var pl = leavesDB.GetCasualLeaveBalance(employeeNumber, cbYear.Text, (int)cbLeaveType.SelectedValue);
            //    if (pl != null)
            //    {
            //        lbCLTaken.Text = pl.PLTaken.ToString();
            //        lbBalance.Text = pl.PLBalance.ToString();
            //        lblLeaveAllowed.Text = pl.TotalPL.ToString();
            //    }

            //}
            cbLeaveType_SelectedIndexChanged(null, null);
        }


        private void dtLeaveTo_ValueChanged(object sender, EventArgs e)
        {

            SelectedDateChange();


        }

        private void SelectedDateChange()
        {
            // var fromDate= dtLeaveFrom.Value.Date;
            // var toDate= dtLeaveTo.Value.Date.AddDays(1);
            //
            // // Get the difference of two dates
            // leavedays = (toDate-fromDate);
            //
            //
            //
            // if (dtLeaveTo.Value < dtLeaveFrom.Value)
            // {
            //     lblLeaveDays.Text = "SELECT A VALID DATE PLEASE";
            //     btnSave.Enabled = false;
            // }
            // else
            // {
            //     if (leavedays.Days <= 1)
            //     {
            //         lblLeaveDays.Text = "SYSTEM WILL SAVE " + Math.Abs(leavedays.Days) + " DAY OF LEAVE";
            //     }
            //     else
            //     {
            //         lblLeaveDays.Text = "SYSTEM WILL SAVE " + Math.Abs(leavedays.Days) + " DAYS OF LEAVES";
            //     }
            //     btnSave.Enabled = true;
            // }
        }

        private void dtLeaveFrom_ValueChanged(object sender, EventArgs e)
        {
            // SelectedDateChange();
            dtLeaveTo.Value = dtLeaveFrom.Value;
            txtTotalDays_TextChanged(null, null);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {



        }

        private void dgvPreviousLeaves_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                int leaveId = Convert.ToInt32(dgvPreviousLeaves.Rows[e.RowIndex].Cells["id"].Value);

                DialogResult dResult = MessageBox.Show("Are you sure that you want to delete this Leave Record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (dResult == DialogResult.Yes)
                {
                    leavesDB.DeleteLeaves(leaveId, m_objUser.SesssionId);
                    MessageBox.Show("Record has been deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //picInformation_Click(null, null);
                    //ClearControls();
                    GetEmployeeInformation(employeeNumber);

                    cbLeaveType_SelectedIndexChanged(null, null);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtTotalDays_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Get the text in the textbox including the character being typed
            string currentText = txtTotalDays.Text + e.KeyChar;

            // Check if the current text matches the pattern
            string pattern = @"^(?:[1-9]\d?|[12]\d{2}|3[0-5]\d|36[0-5])$";
            if (!Regex.IsMatch(currentText, pattern) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

        }

        private void txtTotalDays_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtTotalDays.Text != string.Empty)
                {
                    if (txtTotalDays.Text == "0")
                    {
                        txtTotalDays.Text = "1";
                        leavedays = 1;
                        dtLeaveTo.Value = dtLeaveFrom.Value.AddDays(leavedays - 1);
                    }
                    else
                    {
                        leavedays = Convert.ToInt32(txtTotalDays.Text);
                        dtLeaveTo.Value = dtLeaveFrom.Value.AddDays(leavedays - 1);
                    }

                }
                else
                {
                    dtLeaveTo.Value = dtLeaveFrom.Value;
                }


            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }
        }
    }
}
