
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS
{
    public partial class frmEmployeeRoster :FormExtention
    {
        public static bool IsLoaded = false;
        private int employeeID;
        int yearnow;
        private EmployeeRoster employeeRoster;
        private EmployeeRosterDB db = new EmployeeRosterDB();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;

        
        public frmEmployeeRoster()
        {
            InitializeComponent();
        }
        public frmEmployeeRoster(int menuID)
        {
            InitializeComponent();
        }
       

        private void frmProbationScreen_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            if (m_objUser.UserTypeID ==1 || m_objUser.UserID==70)
            {
                Helper.TelerikFillCombo(1, cmbDeptList, 109, m_objUser.BranchID);
                Helper.TelerikFillCombo(1, cmbLocationList, 303, m_objUser.BranchID);
            }
            else
            {
                Helper.TelerikFillCombo(1, cmbDeptList, 307, m_objUser.BranchID, m_objUser.EmployeeId.ToString());
                Helper.TelerikFillCombo(1, cmbLocationList, 306, m_objUser.BranchID, m_objUser.EmployeeId.ToString());
            }
            
            //GetAllDepartment(m_objUser.UserID);
            //GetAllLocation(m_objUser.UserID);
            Helper.TelerikFillCombo(1, cbMonth, 304,m_objUser.BranchID );
            Helper.TelerikFillCombo(1, cbShiftName, 305, m_objUser.BranchID);
            
           
            cbMonth.SelectedValue = DateTime.Now.Month;
            //Year
            DateTime current = DateTime.Now;
            yearnow = current.Year;

            cbYear.Items.Clear();

            for (int i = yearnow; i <= yearnow+1 ; i++)
            {
                
                cbYear.Items.Add(i.ToString());
            }

            cbYear.SelectedValue = yearnow.ToString();
            cbShiftName.SelectedValue = 1;
            cbDays.Items.Add("Monday");
            cbDays.Items.Add("Tuesday");
            cbDays.Items.Add("Wednesday");
            cbDays.Items.Add("Thursday");
            cbDays.Items.Add("Friday");
            cbDays.Items.Add("Saturday");
            cbDays.Items.Add("Sunday");
            cbDays.SelectedValue = "Sunday";
            txtEmpID.Focus();
        
        }
        
        // private void GetAllShifts()
        // {
        //     SqlConnection conn = Connection.HMSConnection;
        //     if (conn.State == ConnectionState.Open)
        //         conn.Close();
        //     conn.Open();
        //     SqlCommand cmd2 = new SqlCommand();
        //     cmd2.Connection = conn;
        //     DataTable dtShift = new DataTable();
        //     DataRow dr;
        //     //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
        //     cmd2.CommandText = "Select [id],[shiftname],[shifttime] from [HR_MasterRosterShifts] where isactive=1 order by shiftname asc";
        //     SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
        //     //dtUserLogin = new DataTable();
        //     sda2.Fill(dtShift);
        //     conn.Close();
        //     dr = dtShift.NewRow();
        //     dr["shiftname"] = "SELECT";
        //     //dr["shiftname"] = "-1";
        //     dtShift.Rows.InsertAt(dr, 0);
        //     cbShiftName.DataSource = dtShift;
        //     cbShiftName.DisplayMember = "shiftname";
        //     cbShiftName.ValueMember = "id";
        //
        // }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InsertEmpRoster()
        {
            try
            {

                EmployeeRoster empRoster = new EmployeeRoster
                {
                    EmpNo = employeeID,
                    ShiftId = Convert.ToInt32(cbShiftName.SelectedValue),
                    ShiftName = cbShiftName.Text,
                    Month = Convert.ToInt32(cbMonth.SelectedValue),
                    Year = Convert.ToInt32(cbYear.Text),
                    Shifttimein = DateTime.Parse(dtShiftIN.Value.ToString()),
                    Shifttimeout = DateTime.Parse(dtShiftOUT.Value.ToString()),
                    Date = new DateTime(Convert.ToInt32(cbYear.Text), Convert.ToInt32(cbMonth.SelectedValue), 1)
                };

                db.InsertEmployeeRoster(empRoster);
                Helper.SaveMessage($"Roster of {radLabel1.Text} for the month of {cbMonth.Text} added.");
                
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

        }

        private void frmProbationScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }


        private void txtEmpId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmpID.Text == "")
                {
                    Helper.CustomMessage("Please input Employee Number", "Missing EmployeeID",RadMessageIcon.Error,MessageBoxButtons.OK);
                    btnSave.Enabled = false;
                }
                else
                {
                    radLabel1.Text= string.Empty;
                    radLabel2.Text= string.Empty;
                    radLabel3.Text= string.Empty;
                    //lblLastProbation.Text = "";
                    btnSave.Enabled = true;
                    employeeID = Convert.ToInt32(txtEmpID.Text);
                    btnSave.Enabled = db.GetEmployeeInfoForRoster(employeeID,radLabel3,radLabel2,radLabel1,m_objUser.EmployeeId);
                    radLabel1.Visible = true;
                    radLabel2.Visible = true;
                    radLabel3.Visible = true;

                }
            }
        }

        

        private void txtEmpId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

       

        private void switchMode_ValueChanged(object sender, EventArgs e)
        {
            if (switchMode.Value == true )
            {
                lblDept.Visible = false;
                lblLoc.Visible = false;
                cmbDeptList.Visible = false;
                cmbLocationList.Visible = false;
                
                panelEmp.Visible = true;
                gridPanel.Visible = true;
                

            }
            else
            {
                lblDept.Visible = true;
                lblLoc.Visible = true;
                cmbDeptList.Visible = true;
                cmbLocationList.Visible = true;

                panelEmp.Visible = false;
                gridPanel.Visible = false;
                db.LoadMissingRosterListDept(cmbDeptList.SelectedValue, cmbLocationList.SelectedValue,dgvDeptEmployeesMissing);
                db.LoadRosterListForDept(cmbDeptList.SelectedValue, cmbLocationList.SelectedValue,dgvDeptEmployeesOn);
            }
        }

       



       

       
        private void cmbDeptList_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        
        {
            if (switchMode.Value == false)
            {
                db.LoadMissingRosterListDept(cmbDeptList.SelectedValue, cmbLocationList.SelectedValue,dgvDeptEmployeesMissing);
                db.LoadRosterListForDept(cmbDeptList.SelectedValue, cmbLocationList.SelectedValue,dgvDeptEmployeesOn);
            }
        }

        private void dgvDeptEmployeesMissing_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (panelEmp.Visible ==false)
                {
                    
                    employeeID = Convert.ToInt32(dgvDeptEmployeesMissing.Rows[e.RowIndex].Cells[0].Value);
                    txtEmpID.Text = employeeID.ToString();
                    switchMode.Value = true;
                    btnSave.Enabled = db.GetEmployeeInfoForRoster(employeeID,radLabel3,radLabel2,radLabel1,m_objUser.EmployeeId);
                    radLabel1.Visible = true;
                    radLabel2.Visible = true;
                    radLabel3.Visible = true;
                   
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {

            InsertEmpRoster();
            employeeID = 0;
            txtEmpID.Text = string.Empty;
            lblDept.Visible = false;
            //lblLastProbation.Visible = false;
            lblLoc.Visible = false;
            //Helper.CustomMessage($"Record already exists for Employee ID: {employeeID} for {cbMonth.Text} , {cbYear.Text}", "Record already Exists",RadMessageIcon.Exclamation);

        }

        
        private void cbShiftName_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cbShiftName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                db.GetShiftTimings(cbShiftName.SelectedValue, dtShiftIN,dtShiftOUT);
            }
           
        }        
    }
}
