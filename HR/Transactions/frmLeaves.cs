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
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;
using static Telerik.WinControls.VirtualKeyboard.VirtualKeyboardNativeMethods;

namespace HRMS.Transactions
{
    public partial class frmLeaves : FormExtention
    { 
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        private bool isPGUser = false;
        Employee employee;// = new Employee();
        EmployeeDB employeeDB = new EmployeeDB();
        Leaves leaves = new Leaves();
        LeavesDB leavesDB = new LeavesDB();
        Dictionary<string, object>LeaveMasterData = new Dictionary<string, object>();
        private int maternityLeaveCount,employeeNumber;
        private DateTime serverDate = Helper.ServerTime();
        private int permanentLeavesCasual;
        private int contractLeavesCasual;
        private int computedLeavesCasual;
        private bool PG_calcLeavefrmJoining;
        private bool HR_calcLeavefrmJoining;
        private bool isLeaveExceed;
        private int leaveBalance;



        
        public frmLeaves()
        { 
            InitializeComponent();

        }

        public frmLeaves(int menuID)
        {
            InitializeComponent();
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
                    SaveData();
                    //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);
                   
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
                //employee.EmployeeID = employeeDB.InsertEmployee(employee);
                Helper.SaveMessage("Employee");
                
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
            IsLoaded = true;
            BindCombos();
            GetLeaveMasterData();
            GetYearAndLeaveType();

            if (m_objUser.CostCenterID == 33)
            {
                isPGUser = true;
            }
            else
            {
                isPGUser = false;
            }

        }

          private void GetYearAndLeaveType()
        {
            try
            {
              
                int atBackYear = Convert.ToInt32(LeaveMasterData["BackYearsAllowed"]);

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
                if (maternityLeaveCount == 0)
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
            if (employeeNumber != 0)
            {
                if (Convert.ToInt32(cbYear.Text) < employee.DateOfJoining.Year && Convert.ToBoolean(LeaveMasterData["HR_CalcLeaveFrmJoinDate"]))
                {

                    Helper.CustomMessage($"{txtEmpName.Text} has joined on {employee.DateOfJoining.Year}. Cant select year before Joining Date", "Information", RadMessageIcon.Exclamation);
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    lblLeaveYear.Text = cbYear.Text;
                    
                    //GetLeaveBalance(employeeNumber);
                    if (cbYear.ValueMember != null && cbYear.ValueMember != "")
                    {
                       // GetLeaveBalance(employeeNumber);
                        if (cbYear.SelectedIndex > 2)
                        {
                            dtLeaveFrom.Enabled = false;
                            dtLeaveTo.Enabled = false;
                        }
                        else if (cbYear.SelectedIndex <= 2)
                        {
                            DateTime datenow = new DateTime(Convert.ToInt32(cbYear.Text), serverDate.Month, serverDate.Day);
                            dtLeaveFrom.Enabled = true;
                            dtLeaveTo.Enabled = true;
                            dtLeaveFrom.Value = datenow;
                            dtLeaveTo.Value = datenow;
                        }
                    }
                }
            }
            
        }

        private void MapEmployee(string empid)
        {
            try
            {
                DataTable employeeTable = employeeDB.GetAllEmployee( employeeID:empid);
                employee = employeeDB.GetEmployee(Convert.ToInt32(empid));
                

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
            catch (Exception e)
            {

                Helper.ErrorMessage(e);
                
            }
        }

        private void searchEmployee_Click(object sender, EventArgs e)
        {
              
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                objRecordSearch.ShowDialog();
                ClearControls();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    MapEmployee(objRecordSearch.ReturnColumn);
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
        }

        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {

                    if (txtEmpID.Text == "")
                    {
                        ClearAllFields();
                        btnSave.Enabled = false;
                        Helper.CustomMessage("Please input Employee Number", "Information", RadMessageIcon.Exclamation);
                        
                    }
                    else

                    {
                        ClearAllFields();
                        MapEmployee(txtEmpID.Text);
                        //GetLeaveBalance(employeeNumber);
                        //Getting Maternity check
                        //areMaternityAvaialble = areMaternetityLeavesAvailable(employeeNumber);
                        //Getting PL Balance
                        //GetPLBalance(employeeNumber);
                        LastLeaveTaken();

                        
                        //cLorPl = cbLeaveType.Text;

                        rbPre.Enabled = false;
                        rbPost.Enabled = false;

                        if (employee.EmployementTypeID < 5)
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

                lblLastLeave.Visible = true;
                lblLastLeave.Text = ($"Last leave taken was {leavetype} for {totaldays} day on {leaveDate}").ToUpper();
                
                        
            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }
        }
        private void GetLeaveMasterData()   
        {
            try
            {
                DataTable dt = new HRHRMasterDataDB().GetAllHRMasterData();
                LeaveMasterData = dt.AsEnumerable()
                    .ToDictionary(row => row.Field<string>("Property"), row => row["Value"]);
                
                HR_calcLeavefrmJoining = Convert.ToBoolean(LeaveMasterData["PG_CalcLeaveFrmJoinDate"]);
                permanentLeavesCasual = Convert.ToInt32(LeaveMasterData["Permanent_TotalCasual"]);
                contractLeavesCasual = Convert.ToInt32(LeaveMasterData["Contract_MaxLeaves"]);
            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveMaster() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

            }
        }

        //private void GetLeaveBalance(int empNo)
        //{
        //    try
        //    {
        //        if (isPGUser && HR_calcLeavefrmJoining)
        //        {

        //        }
        //        else if (!isPGUser && HR_calcLeavefrmJoining)
        //        {
        //            bool isNormalLeaveComputation = false;
        //            DateTime EmployeeYearStarts;

        //            if (employee.Statusdate.Month <= DateTime.Now.Month && employee.Statusdate.Year == Convert.ToInt32(cbYear.Text))
        //            {
        //                EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), employee.Statusdate.Month, employee.Statusdate.Day);
        //            }
        //            else
        //            {
        //                EmployeeYearStarts = new DateTime(Convert.ToInt32(cbYear.Text), employee.Statusdate.Month, employee.Statusdate.Day);
        //                isNormalLeaveComputation = true;
        //            }

        //            int annualLeaves = 0;
        //            int casualBalance = leavesDB.GetCasualLeaveBalance(employee.EmployeeID, EmployeeYearStarts.Year);

        //            /****************************                                    HR                                   *****************************/
        //            //Condition for permanent Employee and DailyWages
        //            if (employee.EmployementTypeID == 1 || employee.EmployementTypeID == 4)
        //            {
        //                //computedLeavesCasual;
        //                if (isNormalLeaveComputation)
        //                {
        //                    annualLeaves = permanentLeavesCasual;
        //                }
        //                else
        //                {
        //                    // double comuteRemainingLBalance = (12.0 - pgYearStarts.Month+1) / 12;
        //                    double LeavesAdded = 12.0 - EmployeeYearStarts.Month;
        //                    double LeavesWithJoiningMonth = LeavesAdded + 1.0;
        //                    double comuteRemainingLBalance = LeavesWithJoiningMonth / 12;
        //                    annualLeaves = Convert.ToInt32(Math.Floor(permanentLeavesCasual * comuteRemainingLBalance));
        //                }
        //            }
        //            //Condition for contract Employee
        //            if (employee.EmployementTypeID == 3)
        //            //Excluding PG and Doctors
        //            //&&!cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text) && txtDeptName.Text!= "PATHOLOGY")
        //            {
        //                if (isNormalLeaveComputation)
        //                {
        //                    annualLeaves = contractLeavesCasual;
        //                }
        //                else
        //                {
        //                    double comuteRemainingLBalance = (12.0 - EmployeeYearStarts.Month) / 12;
        //                    annualLeaves = Convert.ToInt32(Math.Floor(contractLeavesCasual * comuteRemainingLBalance));
        //                }

        //            }

        //            lblLeaveAllowed.Text = annualLeaves.ToString();

        //            //for(int i=DateTime.)

        //            leaveBalance = annualLeaves - casualBalance;
        //            if (leaveBalance < 0)
        //            {
        //                lbBalance.Text = "0";
        //            }
        //            else
        //            {
        //                lbBalance.Text = leaveBalance.ToString();
        //            }

        //            //lbTotLeaves.Text = annualLeaves.ToString();
        //            lbEarnLeave.Text = casualBalance.ToString();

        //            //Showing error if leave balance had exceeded 
        //            if (casualBalance >= annualLeaves && employee.EmployementTypeID == 1 && isLeaveExceed == false
        //                || casualBalance >= annualLeaves && employee.EmployementTypeID == 4 && isLeaveExceed == false
        //                || casualBalance >= contractLeavesCasual && employee.EmployementTypeID == 3 && isLeaveExceed == false && !isPGUser
        //                || casualBalance >= annualLeaves && employee.EmployementTypeID == 3 && isLeaveExceed == false)
        //            {


        //                if (txtEmpName.Text == "")
        //                {

        //                }
        //                else
        //                {

        //                    Helper.CustomMessage(txtEmpName.Text + "\nCL leaves balance have come to\nan end! For additional leave entry for \nthis user" + " Contact IT department.", "Information", RadMessageIcon.Exclamation);
        //                    btnSave.Visible = false;
        //                    cbLeaveType.Text = "WITHOUT PAY";
        //                }

        //            }
        //            else btnSave.Visible = true;
        //        }
        //        else
        //        {
        //            int annualLeaves = 0;

        //            /****************************                                    HR                                   *****************************/

        //            //Condition for permanent Employee and DailyWages
        //            if (employee.EmployementTypeID == 1 || employee.EmployementTypeID == 4) // &&
        //                                                                                    //Excluding PG and Doctors
        //                                                                                    //!cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text))
        //            {
        //                annualLeaves = permanentLeavesCasual; //computedLeavesCasual;
        //            }

        //            //Condition for contract Employee
        //            if (employee.EmployementTypeID == 3) // &&
        //                                                 //Excluding PG and Doctors
        //                                                 //(!cbPostDesignations.Items.Contains(txtDesignation.Text) || !cbTRMODesignations.Items.Contains(txtDesignation.Text)))
        //            {
        //                annualLeaves = contractLeavesCasual;
        //            }


        //            //LEAVE FOR SECURITY AND CONTRACTUAL
        //            annualLeaves = leavesDB.GetSpecialEmployeeLeaveCount(employee.EmployeeID);


        //            /****************************                                    PG                                      *****************************/


        //            //        //Condition for FCPS PG / Post Fellow / Dip.Card.PG
        //            //        if (cbPostDesignations.Items.Contains(txtDesignation.Text))
        //            //        {
        //            //            annualLeaves = FCPSPOSTLeaves;
        //            //        }

        //            //        //Condition for Clinical Fellow / PG Trainee /TRMO

        //            //        if (cbTRMODesignations.Items.Contains(txtDesignation.Text))
        //            //        {
        //            //            annualLeaves = clinicalPGTRMOLeaves;
        //            //        }

        //            //        /****************************                                   END OF  PG                                 *****************************/
        //            //        //if (DateTime.Now.Year > Int32.Parse(cbYear.Text))
        //            //        //{
        //            //        //    annualLeaves = permanentLeavesCasual;
        //            //        //}
        //            //        lblLeaveAllowed.Text = annualLeaves.ToString();
        //            //        int casualBalance = (int)cmd.ExecuteScalar();

        //            //        //for(int i=DateTime.)

        //            //        leaveBalance = annualLeaves - casualBalance;
        //            //        if (leaveBalance < 0)
        //            //        {
        //            //            lbBalance.Text = "0";
        //            //        }
        //            //        else
        //            //        {
        //            //            lbBalance.Text = leaveBalance.ToString();
        //            //        }

        //            //        //lbTotLeaves.Text = annualLeaves.ToString();
        //            //        lbEarnLeave.Text = casualBalance.ToString();

        //            //        //Showing error if leave balance had exceeded 
        //            //        if (casualBalance >= annualLeaves && empStatus == 5 && isLeaveExceed == false
        //            //            || casualBalance >= 20 && empStatus == 6 && isLeaveExceed == false
        //            //            || casualBalance >= contractLeavesCasual && empStatus == 7 && isLeaveExceed == false && userType != "PG"
        //            //            || casualBalance >= annualLeaves && empStatus == 7 && isLeaveExceed == false)
        //            //        {

        //            //            //lbTotLeaves.Text = "0";
        //            //            //lbTotLeaves.BackColor = Color.Crimson;
        //            //            //lbTotLeaves.ForeColor = Color.Yellow;

        //            //            if (txtEmpName.Text == "")
        //            //            {

        //            //            }
        //            //            else
        //            //            {
        //            //                myMessageBox message = new myMessageBox(txtEmpName.Text + "\nCL leaves balance have come to\nan end! For additional leave entry for \nthis user" + " Contact IT department.", false);
        //            //                message.ShowDialog();
        //            //                message.Dispose();
        //            //                btnSave.Visible = false;
        //            //            }

        //            //        }
        //            //        else btnSave.Visible = true;
        //            //        conn.Close();
        //            //    }
        //            //    }
        //            //    Logger("SUCCESS : OK || GetLeaveBalance(" + empNo + ") || frmLeave.cs");
        //            //}
        //            //catch (Exception exception)
        //            //{
        //            //    Logger("ERROR : " + exception.Message.ToString() + " || GetLeaveBalance(" + empNo.ToString() + ") || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());

        //            //    MessageBox.Show(exception.Message.ToString());

        //        }
        //    }
        //}
    }
}
