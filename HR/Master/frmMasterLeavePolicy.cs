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

namespace HRMS
{
    public partial class frmMasterLeavePolicy : FormExtention
    {
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        private LeavePolicy policy = new LeavePolicy();
        private LeavePolicyDB _policyDB = new LeavePolicyDB();

        public frmMasterLeavePolicy()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmMasterLeavePolicy(int menuID)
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
            cmbEmpType.SelectedValue = 1;
            cmbLeave.SelectedValue = 1;
            cmbLeaveReset.SelectedValue = 1;
            txtMaxDays.Text = "0";
            txtMinDays.Text = "0";
            txtNoAttendance.Text = "0";
            txtTotalDays.Text = "0";
            txtPolicyName.Text = "";
            txtPolicyID.Text = "0";
            txtBackYear.Text = "1";
            chkFemaleOnly.Checked = false;
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;
           
        }

       
        bool MapDataWithObject()
        {
            try
            {
                policy = new LeavePolicy();
                policy.ID = Convert.ToInt32(txtPolicyID.Text);
                policy.EmployeeTypeID = (int)cmbEmpType.SelectedValue;
                policy.LeaveTypeID = (int)cmbLeave.SelectedValue;
                policy.ResetTypeId = (int)cmbLeaveReset.SelectedValue;
                policy.BackYearAllowed = Convert.ToInt32(txtBackYear.Text);
                policy.MaxDays = Convert.ToInt32(txtMaxDays.Text);
                policy.MinDays =  Convert.ToInt32(txtMinDays.Text);

                if ( policy.MinDays> policy.MaxDays)
                {
                    return false;
                }
                policy.PolicyName = txtPolicyName.Text;
                policy.NoOfAttendanceMax =  Convert.ToInt32(txtNoAttendance.Text) ;
                policy.TotalDays =  Convert.ToInt32(txtTotalDays.Text);
                policy.FemaleOnly = Convert.ToBoolean(chkFemaleOnly.Checked);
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
            if (ValidationChecked())
            {
                if (MapDataWithObject())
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

                

            }
            else
            {
                Helper.CustomMessage("Required fields are Missing, Please Check", "Warning", RadMessageIcon.Error); 
            }
            

            return true;
        }

        private bool ValidationChecked()
        {
            if (
                    txtPolicyName.Text == String.Empty||
                    txtBackYear.Text == "0" ||
                    txtMaxDays.Text =="0" ||
                    txtMinDays.Text == "0" //||
                    //txtNoAttendance.Text == "0" ||
                    //txtTotalDays.Text == "0"

                )
            {
                return false;
            }
            
            if (Convert.ToInt32(txtMinDays.Text) > Convert.ToInt32(txtMaxDays.Text))
            {
                Helper.CustomMessage("Minimum Days cant be Greater than maximum days, Please Check", "Warning", RadMessageIcon.Error); 
                return false;
            }   


            return true;
        }

        private void SaveData()
        {
            //Insert statement
            try
            {

                DataTable duplicate = _policyDB.GetAllLeavePolicy(employeeTypeID:policy.EmployeeTypeID, leaveTypeID: policy.LeaveTypeID);
                if (duplicate.Rows.Count>0)
                {
                    Helper.CustomMessage("Policy for selected Employment Type and Leave Type already Exists!","Duplicate",RadMessageIcon.Exclamation);
                    return;
                }


                _policyDB.InsertLeavePolicy(policy);
                Helper.SaveMessage("Leave Policy");
                bUpdateMode = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        private bool Update()
        {
            try
            {
                //codeDB.UpdateMasterItemCode(code);
                _policyDB.UpdateLeavePolicy(policy);
                Helper.UpdateMessage("Leave Policy");
                return true;
            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }
        }

        #endregion
      

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbEmpType, 115, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbLeave, 146, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbLeaveReset, 300, m_objUser.BranchID);
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            txtBackYear.Text = "1";
            BindCombos();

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            frmRecordSearch objRecordSearch = new frmRecordSearch(136);
            objRecordSearch.ShowDialog();
            ClearControls();

            try
            {
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    bUpdateMode = true;
                    policy = _policyDB.GetLeavePolicyByID(Convert.ToInt32(objRecordSearch.ReturnColumn));
                    txtBackYear.Text = policy.BackYearAllowed.ToString();
                    txtPolicyID.Text = objRecordSearch.ReturnColumn;
                    cmbEmpType.SelectedValue = policy.EmployeeTypeID;
                    cmbLeave.SelectedValue = policy.LeaveTypeID;
                    cmbLeaveReset.SelectedValue = policy.ResetTypeId;
                    txtPolicyName.Text = policy.PolicyName;
                    txtMaxDays.Text = policy.MaxDays.ToString();
                    txtMinDays.Text = policy.MinDays.ToString();
                    txtNoAttendance.Text = policy.NoOfAttendanceMax.ToString();
                    txtTotalDays.Text = policy.TotalDays.ToString();
                    chkFemaleOnly.Checked = Convert.ToBoolean(policy.FemaleOnly);

                    ucToolBar2.btnSave.Enabled = true;
                    ucToolBar2.btnSavenClose.Enabled = false;
                    ucToolBar2.btnDelete.Enabled = true;

                }

            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message); 
            }
        }
    }
}
