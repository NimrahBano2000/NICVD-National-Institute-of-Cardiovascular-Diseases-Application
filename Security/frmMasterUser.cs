using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Telerik.WinControls;
using Utilities;
namespace Security
{
    public partial class frmMasterUser : RadForm
    {
        #region Class Variables
        MasterUserCreation objUser = new MasterUserCreation();
        MasterUserCreationDB objUserDB = new MasterUserCreationDB();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public bool bUpdateMode = false;
        public static bool IsLoaded = false;
        #endregion

        public frmMasterUser()
        {
            InitializeComponent();
        }

        public frmMasterUser(int MenuID)
        {
            InitializeComponent();
        }




        #region UCToolBar_Event

        public bool Save_Document()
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

        public  bool UpdateRecord()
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

        public  void ClearControls()
        {
            //bUpdateMode = false;
            
            //chkIsActive.Visible = false;
            ClearControl();
        }

        public  void PrintRecord()
        {
            MessageBox.Show("Print Click");
        }

        #endregion

        #region Form Events And Methods

        private void frm_Load(object sender, EventArgs e)
        {
             IsLoaded = true;
              BindCombos();
              gbLocal.Visible = false;

        }

       

        public  void BindCombos()
        {
           Utilities.Helper.TelerikFillCombo(cmbUserType, 1, 1, null, 0);
            // Utilities.Helper.TelerikFillCombo(cmbBranch, 2, 1, null, 0);
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("KARACHI", 1);
            dictionary.Add("LIYARI", 2);
            dictionary.Add("HYDERABAD", 3);
            dictionary.Add("TMK", 4);
            dictionary.Add("SUKKUR", 5);
            dictionary.Add("SEHWAN", 6);
            dictionary.Add("NAWABSHAH", 7);
            dictionary.Add("KHAIRPUR", 8);
            dictionary.Add("MITHI", 9);

            // 'Initialize DisplayMember and ValueMember of an existing combobox to be filled with dictionary values

            cmbBranch.DisplayMember = "Key";
            cmbBranch.ValueMember = "Value";
            cmbBranch.DataSource = new BindingSource(dictionary, null);

            Utilities.Helper.TelerikFillCombo(cmbCostCenter, 29, Convert.ToInt32(cmbBranch.SelectedValue), null, 1);

            Utilities.Helper.TelerikFillCombo(cmbCommiteeType, 94, Convert.ToInt32(cmbBranch.SelectedValue), null, 1);
        }

      
       

       

        #endregion

        #region Methods
        private void ClearControl()
        {
            cmbBranch.SelectedIndex = 0;
            cmbUserType.SelectedIndex = 0;
            txtEmployeeID.Text = string.Empty;
            txtUserID.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtLoginName.Text = string.Empty;
            lblDepartment.Text = string.Empty;
            lblDesignation.Text = string.Empty;
            lblEmployee.Text = string.Empty;
            chkIsActive.Checked = false;
            chkIsADU.Checked = true;
            
        }
        public bool Save()
        {
           

            if (bUpdateMode)
            {
                
                    if (Update())
                    {
                        MessageBox.Show("User records has been updated Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        bUpdateMode = false;
                        
                      
                        ClearControl();
                    }

                
            }

            else
            {
               
                    SaveData();
                
            }


            ClearControl();
            return true;

        }
        private void SaveData()
        {
            

            objUser.EmployeeId = Convert.ToInt32(txtEmployeeID.Text);
            objUser.LoginName = txtLoginName.Text;
            objUser.Password = txtPassword.Text;
            objUser.IsActive = chkIsActive.Checked;
            objUser.IsADUser = chkIsADU.Checked;
            objUser.IsHOD = chkIsHOD.Checked;
            objUser.CostCenterID = Convert.ToInt16(cmbCostCenter.SelectedValue);
            objUser.CommitteeTypeID = Convert.ToInt32(cmbCommiteeType.SelectedValue);
            objUser.UserTypeID = Convert.ToInt16(cmbUserType.SelectedValue);
            objUser.EmployeeName = lblEmployee.Text;
            
            //  objUser.BranchId = Convert.ToInt16(cmbBranch.SelectedValue);
            objUser.BranchID = Convert.ToInt16(cmbBranch.SelectedValue);
            objUser.CreatedBy = m_objUser.UserID;
            objUser.UpdatedBy = 0;
            objUser.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objUser.Terminal = Utilities.Helper.Terminal;
            objUser.TerminalIP = Utilities.Helper.TerminalIP;
            int  id = objUserDB.InsertMasterUserCreation(objUser);
             MessageBox.Show("UserID " + id.ToString() + " has been Created Sucessfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
           

        }
        private bool Update()
        {

          

            try
            {
                objUser.UserID = Convert.ToInt32(txtUserID.Text);
                objUser.EmployeeId = Convert.ToInt32(txtEmployeeID.Text);
                objUser.IsHOD = chkIsHOD.Checked;
                objUser.LoginName = txtLoginName.Text;
                objUser.Password = txtPassword.Text;
                objUser.IsActive = chkIsActive.Checked;
                objUser.IsADUser = chkIsADU.Checked;
                objUser.CostCenterID = Convert.ToInt16(cmbCostCenter.SelectedValue);
                objUser.CommitteeTypeID = Convert.ToInt32(cmbCommiteeType.SelectedValue);
                objUser.UserTypeID = Convert.ToInt16(cmbUserType.SelectedValue);
                objUser.EmployeeName = lblEmployee.Text;
                objUser.LoginName = txtLoginName.Text;


                objUser.BranchID = Convert.ToInt16(cmbBranch.SelectedValue);
                // objUser.BranchID = 1;
                objUser.UpdatedBy = m_objUser.UserID;
                objUser.UpdatedTerminal = Utilities.Helper.Terminal;
                objUser.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                objUserDB.UpdateMasterUserCreation(objUser);
                return true;
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }
        private void Search()
        {
            try
            {
                DataTable dt = new DataTable();
                DataTable dtUser = new DataTable();

              

                dt = (new MasterUserCreationDB()).GetAllMasterUserCreation(loginName: txtLoginName.Text);

                if (dt.Rows.Count == 0)
                {

                   

                }
                else
                {
                    txtUserID.Text = dt.Rows[0]["UserID"].ToString();
                    
                    objUser = objUserDB.GetMasterUserCreation(Convert.ToInt32(dt.Rows[0]["UserID"].ToString()));
                    txtEmployeeID.Text = objUser.EmployeeId.ToString();
                    lblEmployee.Text = objUser.EmployeeName;
                    txtPassword.Text = objUser.Password;
                    cmbUserType.SelectedValue = Convert.ToInt32(objUser.UserTypeID);
                    cmbCostCenter.SelectedValue = Convert.ToInt32(objUser.CostCenterID);
                    cmbCommiteeType.SelectedValue = Convert.ToInt32(objUser.CommitteeTypeID);
                    cmbBranch.SelectedValue = Convert.ToInt32(objUser.BranchID);
                    chkIsActive.Checked = objUser.IsActive;
                    chkIsADU.Checked = objUser.IsADUser;
                    bUpdateMode = true;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void SearchEmployee()
        {
            try
            {
                
                DataTable dtEmployee = new DataTable();



                dtEmployee = (new MasterUserCreationDB()).GetAllEmployeeInformation(employeeId: txtEmployeeID.Text);

                if (dtEmployee.Rows.Count > 0)
                {
                    lblEmployee.Text = dtEmployee.Rows[0]["EmployeeName"].ToString();
                    lblDepartment.Text = dtEmployee.Rows[0]["Department"].ToString();
                    lblDesignation.Text = dtEmployee.Rows[0]["Designation"].ToString();
                }
                else
                {
                    
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        #endregion



        private void lblSearch_Click(object sender, EventArgs e)
        {
                frmRecordSearch objRecordSearch = new frmRecordSearch(1);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtEmployeeID.Text = objRecordSearch.ReturnColumn;
                    lblEmployee.Text = objRecordSearch.ReturnColumn1;
                    lblDepartment.Text = objRecordSearch.ReturnColumn2;
                    lblDesignation.Text = objRecordSearch.ReturnColumn3;
                }

                txtEmployeeID_Validated(new object(), new EventArgs());
        }

       

       

      

      
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

      

        private void btnShow_MouseUp(object sender, MouseEventArgs e)
        {
            
          
        }

        private void btnShow_MouseDown(object sender, MouseEventArgs e)
        {
           
        }


        private bool AreRequiredFieldsValid()
        {
            


            if (txtEmployeeID.Text.Trim() == String.Empty || txtEmployeeID.Text.Trim() == "0")
            {
                Helper.CustomMessage("Please Insert Employee ID ! ", "Information", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                txtEmployeeID.Focus();
                return false;
            }


            if (chkIsADU.Checked  && !chkIsActive.Checked && bUpdateMode == false)
            {
                Helper.CustomMessage("Please Enter Active Directory Enable User ! ", "Information", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                txtLoginName.Focus();
                return false;
            }

            ////if (!chkIsADU.Checked && (txtLoginName.Text.Trim() == String.Empty))
            ////{
            ////    MessageBox.Show("Please Enter Login Name ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    txtEmployeeID.Focus();
            ////    return false;
            ////}

            if ((new MasterUserCreationDB().GetAllMasterUserCreation(employeeId: txtEmployeeID.Text).Rows.Count > 0 ) && bUpdateMode == false)
            {

                Helper.CustomMessage("User for this employee already created ! ", "Information", RadMessageIcon.Exclamation); 
                txtEmployeeID.Focus();
                return false;
            }




            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
               if(AreRequiredFieldsValid())
                Save();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void txtLoginName_Validated(object sender, EventArgs e)
        {
            if (txtLoginName.Text != string.Empty)
            { 
                
                if (new ACTDirectory().ValidateUser(txtLoginName.Text))
                    chkIsActive.Checked = true;
                else
                    chkIsActive.Checked = false;

                Search();
                SearchEmployee();
            }
        }

        private void chkIsADU_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            if (chkIsADU.Checked)
            { 
                 txtPassword.Text = string.Empty;
                 gbLocal.Visible = false;
                chkIsActive.Checked = false;
                chkIsActive.ReadOnly = true;
            }
            else
            {
                txtPassword.Text = string.Empty;
                gbLocal.Visible = true;
                chkIsActive.Checked = true;
                chkIsActive.ReadOnly = false;

            }
                
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControl();
        }

        private void txtEmployeeID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtLoginName.Focus();
            }
        }

        private void txtEmployeeID_Validated(object sender, EventArgs e)
        {
            if (!txtEmployeeID.Text.Equals(string.Empty))
            {
                SearchEmployee();
                txtLoginName.Text = string.Empty;
            }
        }

        private void txtLoginName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtUserID.Text = objRecordSearch.ReturnColumn;
                    txtLoginName.Text = objRecordSearch.ReturnColumn1;
                }
            }
                if (e.KeyCode == Keys.Enter)
            {

                txtLoginName_Validated(null,null);
            }
        }

        private void txtEmployeeID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((Telerik.WinControls.UI.RadTextBox)sender).Text.Contains("-"))
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;

            }
            else
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.Equals(e.KeyChar, '-'))
                    e.Handled = true;
            }
        }

        private void frmMasterUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

      
    }
}
