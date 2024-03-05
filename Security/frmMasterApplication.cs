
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
    public partial class frmMasterApplication : FormExtention
    {
        int _menuID = Utilities.UserMenu.RoleAssignment;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        Menu objMenu = new Menu();
        MenuDB objMenuDB = new MenuDB();
       
        public static bool IsLoaded = false;

        public frmMasterApplication()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }

        public frmMasterApplication(int menuID)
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
            txtApplicationID.Text = new MenuDB().GetAutoGenerateApplicationID().Rows[0][0].ToString();
            txtMenuID.Text = new MenuDB().GetAutoGenerateParentMenuID().Rows[0][0].ToString();
            txtOrderNo.Text = txtMenuID.Text;
            txtFormName.Text = string.Empty;
            txtCaption.Text = string.Empty;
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


            objMenu.MenuID = Convert.ToInt32(txtMenuID.Text);
            objMenu.OrderNo = Convert.ToInt32(txtOrderNo.Text);
            objMenu.ApplicationID = Convert.ToInt32(txtApplicationID.Text);
            objMenu.FormName = txtFormName.Text;
            objMenu.Caption = txtCaption.Text;
            objMenu.BranchId = m_objUser.BranchID;
            objMenu.CreatedBy = Convert.ToInt16(m_objUser.UserID);
            objMenu.CreatedOn = DateTime.Now;
            objMenu.InsertedTerminal = Helper.Terminal;
            objMenu.InsertedTerminalIP = Utilities.Helper.TerminalIP;
            objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objMenu.IsActive = chkIsActive.Checked;
            objMenu.Deleted = false;
            objMenuDB.InsertMenu(objMenu);


            #region Code For Enter Master
            objMenu.MenuID = Convert.ToInt32(txtMenuID.Text)+1;
            objMenu.OrderNo = 1;
            objMenu.ApplicationID = Convert.ToInt32(txtApplicationID.Text);
            objMenu.ParentID = Convert.ToInt32(txtMenuID.Text);
            objMenu.Assembly = txtFormName.Text.ToUpper();
            objMenu.FormName = "MASTER";
            objMenu.Caption = "Master";
            objMenu.BranchId = m_objUser.BranchID;
            objMenu.CreatedBy = Convert.ToInt16(m_objUser.UserID);
            objMenu.CreatedOn = DateTime.Now;
            objMenu.InsertedTerminal = Helper.Terminal;
            objMenu.InsertedTerminalIP = Utilities.Helper.TerminalIP;
            objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objMenu.IsActive = chkIsActive.Checked;
            objMenu.Deleted = false;
            objMenuDB.InsertMenu(objMenu);
            #endregion

            #region Code For Enter Transaction
            objMenu.MenuID = Convert.ToInt32(txtMenuID.Text) + 2;
            objMenu.OrderNo = 2;
            objMenu.ApplicationID = Convert.ToInt32(txtApplicationID.Text);
            objMenu.ParentID = Convert.ToInt32(txtMenuID.Text);
            objMenu.Assembly = txtFormName.Text.ToUpper();
            objMenu.FormName = "TRANSACTION";
            objMenu.Caption = "Transaction";
            objMenu.BranchId = m_objUser.BranchID;
            objMenu.CreatedBy = Convert.ToInt16(m_objUser.UserID);
            objMenu.CreatedOn = DateTime.Now;
            objMenu.InsertedTerminal = Helper.Terminal;
            objMenu.InsertedTerminalIP = Utilities.Helper.TerminalIP;
            objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objMenu.IsActive = chkIsActive.Checked;
            objMenu.Deleted = false;
            objMenuDB.InsertMenu(objMenu);
            #endregion

            #region Code For Enter Reports
            objMenu.MenuID = Convert.ToInt32(txtMenuID.Text) + 3;
            objMenu.OrderNo = 3;
            objMenu.ApplicationID = Convert.ToInt32(txtApplicationID.Text);
            objMenu.ParentID = Convert.ToInt32(txtMenuID.Text);
            objMenu.Assembly = txtFormName.Text.ToUpper();
            objMenu.FormName = "REPORTS";
            objMenu.Caption = "Report";
            objMenu.BranchId = m_objUser.BranchID;
            objMenu.CreatedBy = Convert.ToInt16(m_objUser.UserID);
            objMenu.CreatedOn = DateTime.Now;
            objMenu.InsertedTerminal = Helper.Terminal;
            objMenu.InsertedTerminalIP = Utilities.Helper.TerminalIP;
            objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
            objMenu.IsActive = chkIsActive.Checked;
            objMenu.Deleted = false;
            objMenuDB.InsertMenu(objMenu);
            #endregion

            MessageBox.Show("Record has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

         


        }
        private bool UpdateData()
        {
            try
            {
                objMenu.MenuID = Convert.ToInt32(txtMenuID.Text);
                objMenu.OrderNo = Convert.ToInt32(txtOrderNo.Text);
                objMenu.ApplicationID = Convert.ToInt32(txtApplicationID.Text);
                objMenu.FormName = txtFormName.Text;
                objMenu.Caption = txtCaption.Text;
                objMenu.BranchId = m_objUser.BranchID;
                objMenu.CreatedBy = Convert.ToInt16(m_objUser.UserID);
                objMenu.CreatedOn = DateTime.Now;
                objMenu.UpdatedTerminal = Helper.Terminal;
                objMenu.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
                objMenu.IsActive = chkIsActive.Checked;
                objMenu.Deleted = false;
                objMenuDB.UpdateMenu(objMenu);

                return true;
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }




        #endregion

       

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
                txtOrderNo.Text = objRecordSearch.ReturnColumn;
                txtFormName.Text = objRecordSearch.ReturnColumn1;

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
                txtApplicationID.Text = objRecordSearch.ReturnColumn;
                txtCaption.Text = objRecordSearch.ReturnColumn1;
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
                    txtApplicationID.Text = objRecordSearch.ReturnColumn;
                    txtCaption.Text = objRecordSearch.ReturnColumn1;

                }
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
                    txtMenuID.Text = objRecordSearch.ReturnColumn;
                    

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
           


            return true;
        }
        private void Search()
        {
            try
            {

                DataTable dtAssignRole = new DataTable();



                dtAssignRole = (new MenuRoleAssignmentDB()).GetAllMenuRoleAssignment(iD: txtMenuID.Text,branchID:m_objUser.BranchID);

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

                    objMenu = objMenuDB.GetMenu(Convert.ToInt32(txtMenuID.Text));
                    
                    txtOrderNo.Text = objMenu.OrderNo.ToString();
                    txtApplicationID.Text = objMenu.ApplicationID.ToString();
                    txtFormName.Text = dtAssignRole.Rows[0]["FormName"].ToString();
                    txtCaption.Text = dtAssignRole.Rows[0]["Caption"].ToString();
                    chkIsActive.Checked = objMenu.IsActive;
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

        //private void txtID_Validated(object sender, EventArgs e)
        //{
        //    if(txtMenuID.Text != string.Empty)
        //    {

        //        Search();
        //    }
            
        //}

        private void frmRoleAssignment_Load(object sender, EventArgs e)
        {
                IsLoaded = true;
                 Frm_OnLoad();

            if (!bUpdateMode)
            {
                txtApplicationID.Text = new MenuDB().GetAutoGenerateApplicationID().Rows[0][0].ToString();
                txtMenuID.Text = new MenuDB().GetAutoGenerateParentMenuID().Rows[0][0].ToString();
                txtOrderNo.Text = txtMenuID.Text;
            }

            dgvMenu.DataSource = new MenuDB().GetAllMenu(isScreen: false);

            
        }

        private void frmRoleAssignment_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            Frm_OnClosed();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            foreach (GridViewRowInfo row in dgvMenu.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["dgvSelect"].Value);
                if (isSelected)
                {

                        objMenu.MenuID = Convert.ToInt32(row.Cells["dgvMenuID"].Value);
                        objMenu.OrderNo = Convert.ToInt32(row.Cells["dgvOrder"].Value);
                        objMenu.ApplicationID = Convert.ToInt32(row.Cells["dgvAppID"].Value);
                        objMenu.FormName = row.Cells["dgvFormName"].Value.ToString();
                        objMenu.Caption = row.Cells["dgvCaption"].Value.ToString();
                        objMenu.ParentID = Convert.ToInt32(row.Cells["dgvParentID"].Value.ToString());
                        objMenu.IsActive = Convert.ToBoolean(row.Cells["dgvIsActive"].Value.ToString());
                        objMenu.BranchId = m_objUser.BranchID;
                        objMenu.UpdatedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenu.UpdatedOn = DateTime.Now;
                        objMenu.UpdatedTerminal = Helper.Terminal;
                        objMenu.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                        objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
                        objMenu.IsActive = chkIsActive.Checked;
                        objMenu.Deleted = false;
                        objMenuDB.UpdateMenu(objMenu);

                }
            }



            MessageBox.Show("Records has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}