
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Utilities;

namespace Security
{
    public partial class frmRoleAssignment : FormExtention
    {
        int _menuID = Utilities.UserMenu.RoleAssignment;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        MenuRoleAssignment objMenuRoleAssignment = new MenuRoleAssignment();
        MenuRoleAssignmentDB objMenuRoleAssignmentDB = new MenuRoleAssignmentDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;

        public frmRoleAssignment()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }

        public frmRoleAssignment(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }








        private void _setDataTable()
        {
            //dtMedicines.Rows.Clear();
            //dtMedicines = new DataTable();

            //dtMedicines.Columns.Add("Select", typeof(bool));
            //dtMedicines.Columns.Add("Id", typeof(int));
            //dtMedicines.Columns.Add("PatientID", typeof(int));
            //dtMedicines.Columns.Add("MedicineTakenFrom", typeof(string));
            //dtMedicines.Columns.Add("GenericID", typeof(int));
            //dtMedicines.Columns.Add("BrandID", typeof(int));
            //dtMedicines.Columns.Add("Generic", typeof(string));
            //dtMedicines.Columns.Add("Brand", typeof(string));
            //dtMedicines.Columns.Add("Strength", typeof(string));
            //dtMedicines.Columns.Add("TPO", typeof(string));
            //dtMedicines.Columns.Add("RamdanTPO", typeof(string));
            //dtMedicines.Columns.Add("IsUsing", typeof(bool));

        }
       

        public override void BindCombos()
        {



        }


        private void ClearControl()
        {
            txtID.Text = string.Empty;
            txtRoleID.Text = string.Empty;
            txtUserID.Text = string.Empty;
            txtUserName.Text = string.Empty;
            txtRoleName.Text = string.Empty;
            chkIsActive.Checked = true;
            //txtPatientName.Text = string.Empty;
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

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
                if(AreRequiredFieldsValid())
                    Save();
                   

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        public override void ClearControls()
        {
            bUpdateMode = false;
            ClearControl();
        }

        public bool Save()
        {

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID, m_objUser.BranchID))
                {
                    UpdateData();
                    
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
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID, m_objUser.BranchID))
                {
                    SaveData();

                }
                else
                {
                    return false;
                }
            }

            
            ClearControl();
            return true;


        }
        private void SaveData()
        {


            objMenuRoleAssignment.RoleID = Convert.ToInt32(txtRoleID.Text);
            objMenuRoleAssignment.UserID = Convert.ToInt32(txtUserID.Text);
            objMenuRoleAssignment.BranchID = m_objUser.BranchID;
            objMenuRoleAssignment.CreatedBy = Convert.ToInt16(m_objUser.UserID);
            objMenuRoleAssignment.CreatedOn = DateTime.Now;
            objMenuRoleAssignment.Terminal = Helper.Terminal;
            objMenuRoleAssignment.TerminalIP = Utilities.Helper.TerminalIP;
            objMenuRoleAssignment.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objMenuRoleAssignment.IsActive = chkIsActive.Checked;
            objMenuRoleAssignmentDB.InsertMenuRoleAssignment(objMenuRoleAssignment);
            objMenuRoleAssignmentDB.DeleteUserWiseMenuAfterAssigntoRole(Convert.ToInt32(txtUserID.Text), m_objUser.BranchID);
            MessageBox.Show("Record has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

         


        }
        private bool UpdateData()
        {
            try
            {
                objMenuRoleAssignment.ID = Convert.ToInt32(txtID.Text);
                objMenuRoleAssignment.RoleID = Convert.ToInt32(txtRoleID.Text);
                objMenuRoleAssignment.UserID = Convert.ToInt32(txtUserID.Text);
                objMenuRoleAssignment.BranchID = m_objUser.BranchID;
                objMenuRoleAssignment.CreatedBy = Convert.ToInt16(m_objUser.UserID);
                objMenuRoleAssignment.CreatedOn = DateTime.Now;
                objMenuRoleAssignment.Terminal = Helper.Terminal;
                objMenuRoleAssignment.TerminalIP = Utilities.Helper.TerminalIP;
                objMenuRoleAssignment.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
                objMenuRoleAssignment.IsActive = chkIsActive.Checked;
                objMenuRoleAssignmentDB.UpdateMenuRoleAssignment(objMenuRoleAssignment);

                objMenuRoleAssignmentDB.DeleteUserWiseMenuAfterAssigntoRole(Convert.ToInt32(txtUserID.Text), m_objUser.BranchID);
                return true;
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }




        #endregion

        private void lblSearch_Click(object sender, EventArgs e)
        {
            //if (objSecManagerDB.CanQuery(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            //{
                frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                 objRecordSearch.ShowDialog();
                 if (objRecordSearch.ReturnColumn != string.Empty)
                 {
                    txtUserID.Text = objRecordSearch.ReturnColumn2;
                    txtUserName.Text = objRecordSearch.ReturnColumn1;

                 }
            // }
        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {

            //if (objSecManagerDB.CanQuery(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            //{
            if (e.KeyCode == Keys.F11)
            {
                ClearControls();
                ((Telerik.WinControls.UI.RadTextBox)sender).Focus();
                frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                objRecordSearch.ShowDialog();
                txtUserID.Text = objRecordSearch.ReturnColumn2;
                txtUserName.Text = objRecordSearch.ReturnColumn1;

                //cmbDepartment.SelectedIndex = -1;
                //}
            }

        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            frmRecordSearch objRecordSearch = new frmRecordSearch(3);
            objRecordSearch.ShowDialog();
            if (objRecordSearch.ReturnColumn != string.Empty)
            {
                txtRoleID.Text = objRecordSearch.ReturnColumn;
                txtRoleName.Text = objRecordSearch.ReturnColumn1;
            }
        }

        private void txtRoleName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(3);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtRoleID.Text = objRecordSearch.ReturnColumn;
                    txtRoleName.Text = objRecordSearch.ReturnColumn1;

                }
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            frmRecordSearch objRecordSearch = new frmRecordSearch(4);
            objRecordSearch.ShowDialog();
            if (objRecordSearch.ReturnColumn != string.Empty)
            {
                txtID.Text = objRecordSearch.ReturnColumn.ToString();

                txtID_Validated(new object(), new EventArgs());
            }
        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(4);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtID.Text = objRecordSearch.ReturnColumn;
                    txtID_Validated(new object(), new EventArgs());

                }

            }
        }

        private bool AreRequiredFieldsValid()
        {

            //if (txtAccountType.Text.Trim() == String.Empty)
            //{
            //    MessageBox.Show("Please Enter Account Type ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtAccountType.Focus();
            //    return false;
            //}
            ////if (txtIPAddress.Text.Trim() == String.Empty)
            ////{
            ////    MessageBox.Show("Please Enter IP Address ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    txtIPAddress.Focus();
            ////    return false;
            ////}
            if (objMenuRoleAssignmentDB.GetAllMenuRoleAssignment(userID: txtUserID.Text,roleID:txtRoleID.Text).Rows.Count > 0)
            {
                MessageBox.Show("Role Already Assigned to User ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUserName.Focus();
                return false;
            }


            return true;
        }
        private void Search()
        {
            try
            {

                DataTable dtAssignRole = new DataTable();



                dtAssignRole = (new MenuRoleAssignmentDB()).GetAllMenuRoleAssignment(iD: txtID.Text,branchID:m_objUser.BranchID);

                if (dtAssignRole.Rows.Count == 0)
                {

                    DialogResult dResult = MessageBox.Show("Record doesn't exist!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dResult == DialogResult.OK)
                    {
                        ClearControl();
                        return;
                    }

                }
                else
                {

                    objMenuRoleAssignment = objMenuRoleAssignmentDB.GetMenuRoleAssignment(Convert.ToInt32(txtID.Text));
                    txtRoleID.Text = objMenuRoleAssignment.RoleID.ToString();
                    txtUserID.Text = objMenuRoleAssignment.UserID.ToString();
                    txtUserName.Text = dtAssignRole.Rows[0]["UserName"].ToString();
                    txtRoleName.Text = dtAssignRole.Rows[0]["Role"].ToString();
                    chkIsActive.Checked = objMenuRoleAssignment.IsActive;
                    bUpdateMode = true;
                    ucToolBar2.btnSave.Enabled = true;
                    ucToolBar2.btnSavenClose.Enabled = false;
                    ucToolBar2.btnDelete.Enabled = true;
                    // chkIsActive.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void txtID_Validated(object sender, EventArgs e)
        {
            if(txtID.Text != string.Empty)
            {

                Search();
            }
            
        }

        private void frmRoleAssignment_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Frm_OnLoad();
           
        }

        private void frmRoleAssignment_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            Frm_OnClosed();
        }

       
    }
}