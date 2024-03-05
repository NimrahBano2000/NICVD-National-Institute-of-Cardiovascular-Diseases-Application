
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
    public partial class frmAddMenuinRole : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        MenuInRole objMenuInRole = new MenuInRole();
        MenuInRoleDB objMenuInRoleDB = new MenuInRoleDB();
        public static bool IsLoaded = false;
        bool isValidated = false;
        public UserDB objUserDB = new UserDB();
        bool IsSelfReferenced = false;
        DataTable dtMedicines = new DataTable("ParameterSetting");
        
        public frmAddMenuinRole()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }

        public frmAddMenuinRole(int menuID)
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
           


        }

        public override void BindCombos()
        {
            
            Utilities.Helper.TelerikFillCombo(cmbModule, 4, m_objUser.BranchID, null, 1);
           
        }

        private bool AreRequiredFieldsValid()
        {

            if (txtRoleName.Text.Trim() == String.Empty)
            {
                MessageBox.Show("Please select a Role ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRoleName.Focus();
                return false;
            }

            if (cmbModule.SelectedIndex==0)
            {
                MessageBox.Show("Please select a Module ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbModule.Focus();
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
            txtRoleID.Text = "0";
            txtRoleName.Text = string.Empty;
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

                    if (row.Cells["dgvId"].Value == DBNull.Value)
                    {
                      
                        objMenuInRole.RoleID = Convert.ToInt32(txtRoleID.Text);
                        objMenuInRole.MenuId = Convert.ToInt32(row.Cells[7].Value);
                        objMenuInRole.RghtView = Convert.ToBoolean(row.Cells[9].Value);
                        objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells[10].Value);
                        objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells[11].Value);
                        objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells[12].Value);
                        objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells[13].Value);
                        objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells[14].Value);
                        objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells[15].Value);
                        objMenuInRole.BranchID = m_objUser.BranchID;
                        objMenuInRole.InsertedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenuInRole.InsertedOn = DateTime.Now;
                        objMenuInRole.InsertedTerminal = Helper.Terminal;
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells[4].Value);

                        // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                        objMenuInRoleDB.InsertMenuInRole(objMenuInRole);
                        objMenuInRoleDB.DeleteUserWiseMenuAfterAssignMenutoRole(Convert.ToInt32(txtRoleID.Text),m_objUser.BranchID);
                    }
                    else
                    {
                        objMenuInRole.ID = Convert.ToInt32(row.Cells[5].Value);
                        objMenuInRole.RoleID = Convert.ToInt32(txtRoleID.Text);
                        objMenuInRole.MenuId = Convert.ToInt32(row.Cells[7].Value);
                        objMenuInRole.RghtView = Convert.ToBoolean(row.Cells[9].Value);
                        objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells[10].Value);
                        objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells[11].Value);
                        objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells[12].Value);
                        objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells[13].Value);
                        objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells[14].Value);
                        objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells[15].Value);
                        objMenuInRole.BranchID = m_objUser.BranchID;
                        objMenuInRole.EditedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenuInRole.EditedOn = DateTime.Now;
                        objMenuInRole.UpdatedTerminal = Helper.Terminal;
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells[4].Value);

                        // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                        objMenuInRoleDB.UpdateMenuInRole(objMenuInRole);
                        objMenuInRoleDB.DeleteUserWiseMenuAfterAssignMenutoRole(Convert.ToInt32(txtRoleID.Text), m_objUser.BranchID);

                    }
                   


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
            if (cmbModule.SelectedIndex != -1 )
            {
                if (cmbModule.ValueMember != null)
                {
                    
                    

                    DataTable dt = new DataTable();
                    dt = new MenuDB().GetRoleMenusRightsAgainstApplicationSelfReference(cmbModule.SelectedValue.ToString(), null);
                    this.dgvMenu.AllowAddNewRow = false;
                    this.dgvMenu.TableElement.RowHeight = 40;

                    //this.g2.ReadOnly = true;
                    this.dgvMenu.MasterTemplate.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill;
                    this.dgvMenu.DataSource = dt;
                    if (!IsSelfReferenced)
                    {
                        this.dgvMenu.Relations.AddSelfReference(this.dgvMenu.MasterTemplate, "MenuID", "ParentID");
                        IsSelfReferenced = true;
                    }
                    this.dgvMenu.Columns["ID"].IsVisible = false;
                    this.dgvMenu.Columns["ParentID"].IsVisible = false;
                    this.dgvMenu.Columns["MenuID"].IsVisible = false;
                    this.dgvMenu.Columns["Assembly"].IsVisible = false;
                    this.dgvMenu.Columns["ApplicationID"].IsVisible = false;
                    this.dgvMenu.Columns["RoleID"].IsVisible = false;
                    //ConditionalFormattingObject objMenu = new ConditionalFormattingObject("Menu", ConditionTypes.Contains, "Menu", "", true);
                    //objMenu.CellForeColor = Color.DarkGreen;
                    //objMenu.CellBackColor = Color.GreenYellow;
                    //this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objMenu);
                    //ConditionalFormattingObject objScreen = new ConditionalFormattingObject("Screen", ConditionTypes.Contains, "Screen", "", true);
                    //objScreen.CellForeColor = Color.AliceBlue;
                    //objScreen.CellBackColor = Color.DeepSkyBlue ;
                    //this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objScreen);

                    DataTable dtMenuRight = new MenuInRoleDB().GetAllMenuInRole(roleID: txtRoleID.Text);

                    if (dtMenuRight.Rows.Count > 0) 
                    {
                        foreach (GridViewRowInfo row in dgvMenu.Rows)
                        {
                            foreach (DataRow dtrow in dtMenuRight.Rows)
                            {
                                if (row.Cells[7].Value.ToString() == dtrow["MenuID"].ToString()) 
                                {
                                    row.Cells[0].Value = true;
                                    row.Cells[9].Value = Convert.ToBoolean(dtrow[9].ToString());
                                    row.Cells[10].Value = Convert.ToBoolean(dtrow[10].ToString());
                                    row.Cells[11].Value = Convert.ToBoolean(dtrow[11].ToString());
                                    row.Cells[12].Value = Convert.ToBoolean(dtrow[12].ToString());
                                    row.Cells[13].Value = Convert.ToBoolean(dtrow[13].ToString());
                                    row.Cells[14].Value = Convert.ToBoolean(dtrow[14].ToString());
                                    row.Cells[15].Value = Convert.ToBoolean(dtrow[15].ToString());

                                    row.Cells[5].Value = Convert.ToInt32(dtrow["ID"].ToString());

                                }
                            }
                        }
                       // bUpdateMode = true;
                    }
                }

            }
        }

        private void chkSelect_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {
                foreach (GridViewRowInfo row in dgvMenu.Rows)
                {
                    row.Cells[0].Value = true;
                    if (chkSelect.Checked)
                    {

                        row.Cells[9].Value = true;
                        row.Cells[10].Value = true;
                        row.Cells[11].Value = true;
                        row.Cells[12].Value = true;
                        row.Cells[13].Value = true;
                        row.Cells[14].Value = true;
                        row.Cells[15].Value = true;
                        //row.Cells["dgvRghtQuery"].Value = true;
                        //row.Cells["dgvRghtSuperUser"].Value = true;
                        //row.Cells["dgvRghtUser"].Value = true;
                        //row.Cells["dgvRghtAdmin"].Value = true;
                        //row.Cells["dgvRghtSpecial"].Value = true;
                        chkView.Checked = true;
                        chkInsert.Checked = true;
                        chkUpdate.Checked = true;
                        chkDelete.Checked = true;
                        chkPrint.Checked = true;
                        chkPreview.Checked = true;
                        //    chkQuery.Checked = true;
                        chkExport.Checked = true;
                        //    chkAdmin.Checked = true;
                        //    chkSuperUser.Checked = true;
                        //    chkUser.Checked = true;
                        //     chkSpecial.Checked = true;


                    }
                    else if (!chkSelect.Checked)
                    {
                        row.Cells[0].Value = false;
                        row.Cells[9].Value = false;
                        row.Cells[10].Value = false;
                        row.Cells[11].Value = false;
                        row.Cells[12].Value = true;
                        row.Cells[13].Value = false;
                        row.Cells[14].Value = false;
                        row.Cells[15].Value = false;

                        chkView.Checked = false;
                        chkInsert.Checked = false;
                        chkUpdate.Checked = false;
                        chkDelete.Checked = false;
                        chkPrint.Checked = false;
                        chkPreview.Checked = false;
                        // chkQuery.Checked = false;
                        chkExport.Checked = false;
                        //   chkAdmin.Checked = false;
                        //    chkSuperUser.Checked = false;
                        //    chkUser.Checked = false;
                        //    chkSpecial.Checked = false;
                    }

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

                    if (chkView.Checked)
                    {
                        row.Cells[9].Value = true;

                    }
                    else if (!chkView.Checked)
                    {
                        row.Cells[9].Value = false;
                    }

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

                    if (chkInsert.Checked)
                    {
                        row.Cells[10].Value = true;

                    }
                    else if (!chkInsert.Checked)
                    {
                        row.Cells[10].Value = false;
                    }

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

                    if (chkUpdate.Checked)
                    {
                        row.Cells[11].Value = true;

                    }
                    else if (!chkUpdate.Checked)
                    {
                        row.Cells[11].Value = false;
                    }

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

                    if (chkDelete.Checked)
                    {
                        row.Cells[12].Value = true;

                    }
                    else if (!chkDelete.Checked)
                    {
                        row.Cells[12].Value = false;
                    }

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

                    if (chkPrint.Checked)
                    {
                        row.Cells[13].Value = true;

                    }
                    else if (!chkPrint.Checked)
                    {
                        row.Cells[13].Value = false;
                    }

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

                    if (chkPreview.Checked)
                    {
                        row.Cells[14].Value = true;

                    }
                    else if (!chkPreview.Checked)
                    {
                        row.Cells[14].Value = false;
                    }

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

                    if (chkExport.Checked)
                    {
                        row.Cells[15].Value = true;

                    }
                    else if (!chkExport.Checked)
                    {
                        row.Cells[15].Value = false;
                    }

                }
            }
            catch (Exception )
            {

            }
        }



        private void lblSearch_Click(object sender, EventArgs e)
        {
            //if (objSecManagerDB.CanQuery(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            //{
                frmRecordSearch objRecordSearch = new frmRecordSearch(3);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtRoleID.Text = objRecordSearch.ReturnColumn;
                    txtRoleName.Text = objRecordSearch.ReturnColumn1;
                    cmbModule.SelectedIndex = 0;
                //}
            }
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
                    txtRoleID.Text = objRecordSearch.ReturnColumn;
                    txtRoleName.Text = objRecordSearch.ReturnColumn1;
                    cmbModule.SelectedIndex = 0;
                    //cmbDepartment.SelectedIndex = -1;
                }
                //}
            
        }
    }
}
