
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
    public partial class frmUserwiseMenu : FormExtention
    {
        int _menuID = Utilities.UserMenu.UserwiseMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        MenuRights objMenuInRole = new MenuRights();
        MenuRightsDB objMenuInRoleDB = new MenuRightsDB();
        public static bool IsLoaded = false;

        public UserDB objUserDB = new UserDB();
      
        public frmUserwiseMenu()
        {
            InitializeComponent();
             InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
        }

        public frmUserwiseMenu(int menuID)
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

            if (txtUserName.Text.Trim() == String.Empty)
            {
                MessageBox.Show("Please select a User ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUserName.Focus();
                return false;
            }
            if (cmbModule.SelectedIndex == 0)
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
            txtUserID.Text = "0";
            txtUserName.Text = string.Empty;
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
                        objMenuInRole.EmployeeID = Convert.ToInt32(txtUserID.Text);
                        objMenuInRole.MenuItemId = Convert.ToInt32(row.Cells["dgvMenuID"].Value);
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells["dgvIsActive"].Value);
                        objMenuInRole.RghtView = Convert.ToBoolean(row.Cells["dgvRghtView"].Value);
                        objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells["dgvRghtInsert"].Value);
                        objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells["dgvRghtUpdate"].Value);
                        objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells["dgvRghtDelete"].Value);
                        objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells["dgvRghtPrint"].Value);
                        objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells["dgvRghtPreview"].Value);
                        objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells["dgvRghtExport"].Value);
                        objMenuInRole.BranchID = m_objUser.BranchID;
                        objMenuInRole.InsertedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenuInRole.InsertedOn = DateTime.Now;
                        objMenuInRole.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
                        objMenuInRole.Terminal = Helper.Terminal;
                        objMenuInRole.TerminalIP = Utilities.Helper.TerminalIP;
                        // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                        objMenuInRoleDB.InsertMenuRights(objMenuInRole);
                    }
                    else
                    {
                        objMenuInRole.RightsID = Convert.ToInt32(row.Cells["dgvId"].Value);
                        objMenuInRole.EmployeeID = Convert.ToInt32(txtUserID.Text);
                        objMenuInRole.MenuItemId = Convert.ToInt32(row.Cells["dgvMenuID"].Value);
                        objMenuInRole.RghtView = Convert.ToBoolean(row.Cells["dgvRghtView"].Value);
                        objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells["dgvRghtInsert"].Value);
                        objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells["dgvRghtUpdate"].Value);
                        objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells["dgvRghtDelete"].Value);
                        objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells["dgvRghtPrint"].Value);
                        objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells["dgvRghtPreview"].Value);
                        objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells["dgvRghtExport"].Value);
                        objMenuInRole.BranchID = m_objUser.BranchID;
                        objMenuInRole.UpdatedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenuInRole.UpdatedOn = DateTime.Now;
                        objMenuInRole.UpdatedTerminal = Helper.Terminal;
                        objMenuInRole.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells["dgvIsActive"].Value);
                        // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                        objMenuInRoleDB.UpdateMenuRights(objMenuInRole);    
                    }
                    }
                 }

                MessageBox.Show("Role Rights has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private  void Update()
        {
            try
            {
                MessageBox.Show("Record has been Updated Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }




        #endregion

        private void cmbModule_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbModule.SelectedIndex != -1)
            {
                if (cmbModule.ValueMember != null)
                {
                    dgvMenu.DataSource = new MenuDB().GetMenusRightsAgainstApplicationID(cmbModule.SelectedValue.ToString(), null,txtUserID.Text);
                    ConditionalFormattingObject objMenu = new ConditionalFormattingObject("Menu", ConditionTypes.Contains, "Menu", "", true);
                    objMenu.CellForeColor = Color.DarkGreen;
                    objMenu.CellBackColor = Color.GreenYellow;
                    this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objMenu);
                    ConditionalFormattingObject objScreen = new ConditionalFormattingObject("Screen", ConditionTypes.Contains, "Screen", "", true);
                    objScreen.CellForeColor = Color.AliceBlue;
                    objScreen.CellBackColor = Color.DeepSkyBlue ;
                    this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objScreen);

                    DataTable dtMenuRight = new MenuRightsDB().GetAllMenuRights(employeeID: txtUserID.Text);
                    DataTable dtMenuinRole = new MenuRightsDB().GetAllRolebyUser(UserID:txtUserID.Text,cmbModule.SelectedValue.ToString(),m_objUser.BranchID);
                    if (dtMenuRight.Rows.Count > 0) 
                    {
                        foreach (GridViewRowInfo row in dgvMenu.Rows)
                        {
                            foreach (DataRow dtrow in dtMenuRight.Rows)
                            {
                                if (row.Cells["dgvMenuID"].Value.ToString() == dtrow["MenuItemId"].ToString()) 
                                {
                                    row.Cells["dgvSelect"].Value = true;
                                    row.Cells["dgvIsActive"].Value = Convert.ToBoolean(dtrow["IsActive"].ToString());
                                    row.Cells["dgvRghtView"].Value = Convert.ToBoolean(dtrow["RghtView"].ToString());

                                    row.Cells["dgvRghtInsert"].Value = Convert.ToBoolean(dtrow["RghtInsert"].ToString());
                                    row.Cells["dgvRghtUpdate"].Value = Convert.ToBoolean(dtrow["RghtUpdate"].ToString());
                                    row.Cells["dgvRghtDelete"].Value = Convert.ToBoolean(dtrow["RghtDelete"].ToString());
                                    row.Cells["dgvRghtPrint"].Value = Convert.ToBoolean(dtrow["RghtPrint"].ToString());
                                    row.Cells["dgvRghtPreview"].Value = Convert.ToBoolean(dtrow["RghtPreview"].ToString());
                                    row.Cells["dgvRghtExport"].Value = Convert.ToBoolean(dtrow["RghtExport"].ToString());

                                    row.Cells["dgvId"].Value = Convert.ToInt32(dtrow[0].ToString());
                                    
                                }
                            }
                        }

                
                        // bUpdateMode = true;
                    }


                    foreach (GridViewRowInfo row in dgvMenu.Rows)
                    {
                        foreach (DataRow dtrow in dtMenuinRole.Rows)
                        {
                            if (row.Cells["dgvMenuID"].Value.ToString() == dtrow["MenuID"].ToString())
                            {
                                // row.Cells["dgvSelect"].Value = true;
                                row.Cells["dgvRghtView"].Value = Convert.ToBoolean(dtrow["RghtView"].ToString());
                                row.Cells["dgvIsActive"].Value = Convert.ToBoolean(dtrow["IsActive"].ToString());
                                row.Cells["dgvRghtInsert"].Value = Convert.ToBoolean(dtrow["RghtInsert"].ToString());
                                row.Cells["dgvRghtUpdate"].Value = Convert.ToBoolean(dtrow["RghtUpdate"].ToString());
                                row.Cells["dgvRghtDelete"].Value = Convert.ToBoolean(dtrow["RghtDelete"].ToString());
                                row.Cells["dgvRghtPrint"].Value = Convert.ToBoolean(dtrow["RghtPrint"].ToString());
                                row.Cells["dgvRghtPreview"].Value = Convert.ToBoolean(dtrow["RghtPreview"].ToString());
                                row.Cells["dgvRghtExport"].Value = Convert.ToBoolean(dtrow["RghtExport"].ToString());

                                row.Cells["dgvSelect"].ReadOnly = true;
                                row.Cells["dgvRghtView"].ReadOnly = true;
                                row.Cells["dgvRghtInsert"].ReadOnly = true;
                                row.Cells["dgvRghtUpdate"].ReadOnly = true;
                                row.Cells["dgvRghtDelete"].ReadOnly = true;
                                row.Cells["dgvRghtPrint"].ReadOnly = true;
                                row.Cells["dgvRghtPreview"].ReadOnly = true;
                                row.Cells["dgvRghtExport"].ReadOnly = true;
                                //  row.Cells["dgvId"].Value = Convert.ToInt32(dtrow[0].ToString());

                            }
                        }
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
                    row.Cells["dgvSelect"].Value = true;
                    if (chkSelect.Checked)
                    {
                       
                        row.Cells["dgvRghtView"].Value    = true;
                        row.Cells["dgvRghtInsert"].Value  = true;
                        row.Cells["dgvRghtUpdate"].Value  = true;
                        row.Cells["dgvRghtDelete"].Value = true;
                        row.Cells["dgvRghtPrint"].Value   = true;
                        row.Cells["dgvRghtPreview"].Value = true;
                        row.Cells["dgvRghtExport"].Value  = true;
                        //row.Cells["dgvRghtQuery"].Value = true;
                        //row.Cells["dgvRghtSuperUser"].Value = true;
                        //row.Cells["dgvRghtUser"].Value = true;
                        //row.Cells["dgvRghtAdmin"].Value = true;
                        //row.Cells["dgvRghtSpecial"].Value = true;
                        chkView.Checked    = true;
                        chkInsert.Checked  = true;
                        chkUpdate.Checked  = true;
                        chkDelete.Checked  = true;
                        chkPrint.Checked   = true;
                        chkPreview.Checked = true;
                    //    chkQuery.Checked = true;
                        chkExport.Checked  = true;
                    //    chkAdmin.Checked = true;
                    //    chkSuperUser.Checked = true;
                    //    chkUser.Checked = true;
                   //     chkSpecial.Checked = true;


                    }
                    else if (!chkSelect.Checked)
                    {
                        row.Cells["dgvSelect"].Value = false;
                        row.Cells["dgvRghtView"].Value    = false;
                        row.Cells["dgvRghtInsert"].Value  = false;
                        row.Cells["dgvRghtUpdate"].Value  = false;
                        row.Cells["dgvRghtDelete"].Value = true;
                        row.Cells["dgvRghtPrint"].Value   = false;
                        row.Cells["dgvRghtPreview"].Value = false;
                        row.Cells["dgvRghtExport"].Value  = false;
                       
                        chkView.Checked    = false;
                        chkInsert.Checked  = false;
                        chkUpdate.Checked  = false;
                        chkDelete.Checked  = false;
                        chkPrint.Checked   = false;
                        chkPreview.Checked = false;
                       // chkQuery.Checked = false;
                        chkExport.Checked  = false;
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
                        row.Cells["dgvRghtView"].Value = true;

                    }
                    else if (!chkView.Checked)
                    {
                        row.Cells["dgvRghtView"].Value = false;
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
                        row.Cells["dgvRghtInsert"].Value = true;

                    }
                    else if (!chkInsert.Checked)
                    {
                        row.Cells["dgvRghtInsert"].Value = false;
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
                        row.Cells["dgvRghtUpdate"].Value = true;

                    }
                    else if (!chkUpdate.Checked)
                    {
                        row.Cells["dgvRghtUpdate"].Value = false;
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
                        row.Cells["dgvRghtDelete"].Value = true;

                    }
                    else if (!chkDelete.Checked)
                    {
                        row.Cells["dgvRghtDelete"].Value = false;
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
                        row.Cells["dgvRghtPrint"].Value = true;

                    }
                    else if (!chkPrint.Checked)
                    {
                        row.Cells["dgvRghtPrint"].Value = false;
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
                        row.Cells["dgvRghtPreview"].Value = true;

                    }
                    else if (!chkPreview.Checked)
                    {
                        row.Cells["dgvRghtPreview"].Value = false;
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
                        row.Cells["dgvRghtExport"].Value = true;

                    }
                    else if (!chkExport.Checked)
                    {
                        row.Cells["dgvRghtExport"].Value = false;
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
                frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtUserID.Text = objRecordSearch.ReturnColumn2;
                    txtUserName.Text = objRecordSearch.ReturnColumn1;
                    cmbModule.SelectedIndex = 0;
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
                    cmbModule.SelectedIndex = 0;
                    //cmbDepartment.SelectedIndex = -1;
                    //
                }
            //}
         }

      


    

        }
    }

