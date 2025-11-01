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
using Telerik.WinControls.VirtualKeyboard;

namespace HRMS
{
    public partial class frmHRAttendance : FormExtention
    {
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private PayrollAttendance _payrollAttendance = new PayrollAttendance();
        private PayrollAttendanceDB PayrollAttendanceDB = new PayrollAttendanceDB();
        private PayrollAttendanceDetail _payrollAttendanceDetail = new PayrollAttendanceDetail();
        private PayrollAttendanceDetailDB PayrollAttendanceDetailDB = new PayrollAttendanceDetailDB();
        int AttendanceID = 0;
        int TotalDays = 0;
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;


        public frmHRAttendance()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmHRAttendance(int menuID)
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
            ucToolBar2.btnSavenClose.Visible = false;

            lblMonth.Text = "Month: ";
            lblYear.Text = "Year: ";
            lblOrganistaion.Text = "";
            lblStatus.Text = "Status: ";
            lblStatus.ForeColor = Color.DarkCyan;

            dgvAttendance.DataSource = null;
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
                Helper.SaveMessage("Save not Allowed");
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

        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            //DataTable dt = PayrollAttendanceDB.GetAllPayrollAttendance(DateTime.Now.Year, DateTime.Now.Month, false);
            //if (dt.Rows.Count > 0)
            //{
            //    DataRow row = dt.Rows[0];
            //    AttendanceID = Convert.ToInt32(row["id"]);
            //    TotalDays = Convert.ToInt32(row["TotalDays"]);
            //    DataTable table = PayrollAttendanceDetailDB.GetAllPayrollAttendanceDetail(AttendanceID);
            //    dgvAttendance.DataSource = table;
            //}
            //else
            //{
            //    dgvAttendance.DataSource = null;
            //}

            ClearControls();


            //if (m_objUser.CostCenterID == 33)
            //{
            //    chkIsPGPosition.Checked = true;
            //}
            //else
            //{
            //    chkIsPGPosition.Checked = false;
            //}
        }


        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void dgvAttendance_CellValueChanged(object sender, GridViewCellEventArgs e)

        {
            try
            {
                if (e.Column.Name == "HRDays" || e.Column.Name == "HRRemarks")
                {
                    _payrollAttendanceDetail = new PayrollAttendanceDetail();
                    _payrollAttendanceDetail.Id = Convert.ToInt32(e.Row.Cells["ID"].Value);
                    _payrollAttendanceDetail.EmployeeName = e.Row.Cells["EmployeeName"].Value.ToString();
                    _payrollAttendanceDetail.Designation = e.Row.Cells["Designation"].Value.ToString();
                    _payrollAttendanceDetail.Id = Convert.ToInt32(e.Row.Cells["ID"].Value);
                    _payrollAttendanceDetail.EmployeeID = Convert.ToInt32(e.Row.Cells["EmployeeID"].Value);
                    _payrollAttendanceDetail.HRDays = Convert.ToInt32(e.Row.Cells["HRDays"].Value);
                    _payrollAttendanceDetail.DaysPresent = Convert.ToInt32(e.Row.Cells["DaysPresent"].Value);
                    _payrollAttendanceDetail.DaysAbsent = Convert.ToInt32(e.Row.Cells["DaysAbsent"].Value);
                    _payrollAttendanceDetail.PaidLeaves = Convert.ToInt32(e.Row.Cells["PaidLeaves"].Value);
                    _payrollAttendanceDetail.Holidays = Convert.ToInt32(e.Row.Cells["Holidays"].Value);
                    _payrollAttendanceDetail.HRRemarks = e.Row.Cells["HRRemarks"].Value.ToString();


                    if (TotalDays >= 0 && TotalDays <= _payrollAttendanceDetail.DaysPresent +
                        _payrollAttendanceDetail.PaidLeaves +
                        _payrollAttendanceDetail.Holidays +
                        _payrollAttendanceDetail.HRDays)
                    {

                        Helper.CustomMessage("Salary days cant be greater than the Total days of the month", "Reduce working Days", RadMessageIcon.Exclamation);
                        e.Row.Cells["HRDays"].Value = 0;
                        e.Row.Cells["SalaryDays"].Value = 0;

                    }
                    else
                    {
                        e.Row.Cells["SalaryDays"].Value = _payrollAttendanceDetail.SalaryDays = _payrollAttendanceDetail.DaysPresent +
                        _payrollAttendanceDetail.PaidLeaves +
                        _payrollAttendanceDetail.Holidays +
                        _payrollAttendanceDetail.HRDays;

                        if (e.Row.Cells["HRRemarks"].Value.ToString() != string.Empty)
                        {
                            PayrollAttendanceDetailDB.UpdatePayrollAttendanceDetail(_payrollAttendanceDetail);
                            //Helper.SaveMessage("")

                        }
                        else
                        {
                            // Helper.CustomMessage("Salary days cant be updated unless remarks are inserted","Remarks Required", RadMessageIcon.Exclamation);
                        }

                    }


                }

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(152);
                objRecordSearch.ShowDialog();


                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    ClearControls();
                    bUpdateMode = true;
                    AttendanceID = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    _payrollAttendance = PayrollAttendanceDB.GetPayrollAttendance(AttendanceID);

                    lblMonth.Text = "Month: " +  new DateTime(_payrollAttendance.PayrollYear, _payrollAttendance.PayrollMonth, 1).ToString("MMMM");
                    lblYear.Text = "Year: " + _payrollAttendance.PayrollYear;
                    lblOrganistaion.Text = "Organisation: " + _payrollAttendance.OraganizationID;
                    if (_payrollAttendance.IsLocked)
                    {
                        lblStatus.Text = "Status: Locked";
                        lblStatus.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblStatus.Text = "Status: Unlocked";
                        ucToolBar2.btnSave.Enabled = true;
                        ucToolBar2.btnSavenClose.Enabled = false;
                    }
                    TotalDays = _payrollAttendance.TotalDays;
                    lblTotalDays.Text = "Total Days: " + _payrollAttendance.TotalDays;
                    lblWorkingDays.Text = "Working Days: " + _payrollAttendance.WorkingDays;

                    DataTable table = PayrollAttendanceDetailDB.GetAllPayrollAttendanceDetail(AttendanceID);
                    dgvAttendance.DataSource = table;

                }
            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }
    }
}
