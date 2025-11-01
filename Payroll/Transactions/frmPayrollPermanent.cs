
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Utilities;
using Security;

namespace Payroll
{
    public partial class frmPayrollPermanent : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        
        HeadsMaster HMaster = new HeadsMaster();
        HeadsMasterDB HMasterDB = new HeadsMasterDB();
        public static bool IsLoaded = false;
        bool isValidated = false;
        public UserDB objUserDB = new UserDB();
        DataTable dtRecords = new DataTable();
        DataTable dtEmpDetails = new DataTable();
        object oDept, oReligion, oGrade;
        public frmPayrollPermanent()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }

        public frmPayrollPermanent(int menuID)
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
        private void frmCurrentMedicineChart_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Frm_OnLoad();


            dtRecords = HMasterDB.GetAllSalaryHeads();
            dgvSalary.DataSource = dtRecords;
        }

        public override void BindCombos()
        {
            
            Utilities.Helper.TelerikFillCombo(cmbDepartment, 215, m_objUser.BranchID, null, 1);
            Utilities.Helper.TelerikFillCombo(cmbReligion, 216, m_objUser.BranchID, null, 1);
            Utilities.Helper.TelerikFillCombo(cmbGrade, 217, m_objUser.BranchID, null, 1);
            Utilities.Helper.TelerikFillCombo(cmbMonth, 218, m_objUser.BranchID, null, 1);

        }

        private bool AreRequiredFieldsValid()
        {


            if (cmbDepartment.SelectedIndex==0)
            {
                MessageBox.Show("Please select a Module ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbDepartment.Focus();
                return false;
            }
            ////if (txtIPAddress.Text.Trim() == String.Empty)
            ////{
            ////    MessageBox.Show("Please Enter IP Address ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    txtIPAddress.Focus();
            ////    return false;
            ////}



            return true;
        }
        private void ClearControl()
        {
          
            //txtPatientName.Text = string.Empty;
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

        }


        private void frmCurrentMedicineChart_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            Frm_OnClosed();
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
                //_masterRecord.Deleted = false;
                //_masterRecord.EditedBy = m_objUser.LoginId;
                //_masterRecord.EditedOn = DateTime.Now;
                //_masterRecord.ApplicationID = Security.Session.GetApplicationID();
                //_masterRecord.ComputerID = _computerID;
                //CODE = _masterRecord.SellingItemSetupID;

                //MessageBox.Show("Selling Price No.:" + CODE.ToString() + Environment.NewLine + DISUtility.M1_RecordUpdated, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        public bool Save()
        {

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID, m_objUser.BranchID))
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
           

                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {
                bool isSelected = Convert.ToBoolean(row.Cells["dgvSelect"].Value);
                if (isSelected)
                    {

                    ////if (row.Cells["dgvId"].Value == DBNull.Value)
                    ////{

                  
                    //// //}
                    ////  //else
                    ////  //{
                    ////      objMenuInRole.ID = Convert.ToInt32(row.Cells["dgvId"].Value);
                    ////      objMenuInRole.RoleID = Convert.ToInt32(txtRoleID.Text);
                    ////      objMenuInRole.MenuId = Convert.ToInt32(row.Cells["dgvMenuID"].Value);
                    ////      objMenuInRole.RghtView = Convert.ToBoolean(row.Cells["dgvRghtView"].Value);
                    ////      objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells["dgvRghtInsert"].Value);
                    ////      objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells["dgvRghtUpdate"].Value);
                    ////      objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells["dgvRghtDelete"].Value);
                    ////      objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells["dgvRghtPrint"].Value);
                    ////      objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells["dgvRghtPreview"].Value);
                    ////      objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells["dgvRghtExport"].Value);
                    ////      objMenuInRole.BranchID = m_objUser.BranchID;
                    ////      objMenuInRole.EditedBy = Convert.ToInt16(m_objUser.UserID);
                    ////      objMenuInRole.EditedOn = DateTime.Now;
                    ////      objMenuInRole.UpdatedTerminal = Helper.Terminal;
                    ////      objMenuInRole.IsActive = Convert.ToBoolean(row.Cells["dgvIsActive"].Value);

                    ////      // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                    ////      objMenuInRoleDB.UpdateMenuInRole(objMenuInRole);
                    ////      objMenuInRoleDB.DeleteUserWiseMenuAfterAssignMenutoRole(Convert.ToInt32(txtRoleID.Text), m_objUser.BranchID);

                    //////  }



                }
                 }
           

            
                MessageBox.Show("Role Rights has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //objMedicine.RamadanTPO = txtPatientName.Text;
                //objMedicine.TPO = txtPatientName.Text;
                //objMedicine.Strength = txtPatientName.Text;
                //objMedicine.CreatedBy = Convert.ToInt16(m_objUser.UserID);
                //objMedicine.CreatedOn = DateTime.Now;
                //objMedicine.CreatedTerminalName= Helper.Terminal;
                //objMedicine.CreatedTerminalIP = Helper.TerminalIP;

                //////////Insert statement
                //objMedicineDB.Insert_CurrentMedicines(objMedicine);

                //MessageBox.Show("Medicine by Brand Name has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
        }
        private  bool Update()
        {
            try
            {
         
                MessageBox.Show("Record has been Updated Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;    
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }




        #endregion

        private void cmbModule_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDepartment.SelectedIndex != -1)
            {
                if (cmbDepartment.ValueMember != null)
                {
                }
            }
        }

        private void chkSelect_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {
                    row.Cells["dgvSelect"].Value = true;
                  

                }
            }
            catch (Exception )
            {

            }
        }

        private void chkView_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {


                }
            }
            catch (Exception )
            {

            }
        }

        private void chkInsert_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {


                }
            }
            catch (Exception )
            {

            }
        }

        private void chkUpdate_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {

                }
            }
            catch (Exception )
            {

            }
        }

        private void chkDelete_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {


                }
            }
            catch (Exception )
            {

            }
        }

        private void chkPrint_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {

                }
            }
            catch (Exception )
            {

            }
        }

        private void chkPreview_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {


                }
            }
            catch (Exception )
            {

            }
        }

        private void chkExport_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {


                }
            }
            catch (Exception )
            {

            }
        }

        private void btnCalculateSalary_Click(object sender, EventArgs e)
        {

        }

        private void txtRoleName_KeyDown(object sender, KeyEventArgs e)
        {
           
                //if (objSecManagerDB.CanQuery(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                //{
                if (e.KeyCode == Keys.F11)
                {
                    ClearControls();
                    ((Telerik.WinControls.UI.RadTextBox)sender).Focus();
                    frmRecordSearch objRecordSearch = new frmRecordSearch(3);
                    objRecordSearch.ShowDialog();
                    cmbDepartment.SelectedIndex = 0;
                    //cmbDepartment.SelectedIndex = -1;
                }
                //}
            
        }

        private void btnLoadRecords_Click(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedIndex == 0) { oDept = null; } else { oDept = cmbDepartment.SelectedValue.ToString(); }
            if (cmbReligion.SelectedIndex == 0) { oReligion = null; } else { oReligion = cmbReligion.SelectedValue.ToString(); }
            if (cmbGrade.SelectedIndex == 0) { oGrade = null; } else { oGrade = cmbGrade.SelectedValue.ToString(); }


            dtEmpDetails = HMasterDB.GetAllEmpDetails(DepartmentID: oDept, 
                ReligionID: oReligion, GradeID: oGrade);

            if (dtEmpDetails.Rows.Count > 0 )
            {
                dgvEmployee.DataSource = dtEmpDetails;
            }
        }
    }
}
