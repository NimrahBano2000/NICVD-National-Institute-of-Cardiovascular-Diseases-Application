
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
    public partial class frmMasterMenu : FormExtention
    {
        int _menuID = Utilities.UserMenu.RoleAssignment;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        Menu objMenu = new Menu();
        MenuDB objMenuDB = new MenuDB();
       
        public static bool IsLoaded = false;

        public frmMasterMenu()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
            _setDataGrid();
        }

        public frmMasterMenu(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
            _setDataGrid();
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

        private void _setDataGrid()
        {
            

            GridViewCheckBoxColumn select = new GridViewCheckBoxColumn();
            select.FieldName = "";
            select.Name = "Select";
            select.HeaderText = "Select";
            select.Width = 55;
            select.IsVisible = true;
            select.EnableHeaderCheckBox = true;
            this.dgvMenuC.Columns.Add(select);

            GridViewTextBoxColumn MenuID = new GridViewTextBoxColumn();
            MenuID.FieldName = "MenuID";
            MenuID.Name = "MenuID";
            MenuID.HeaderText = "MenuID";
            MenuID.Width = 40;
            MenuID.IsVisible = false;
            this.dgvMenuC.Columns.Add(MenuID);

            GridViewTextBoxColumn ApplicationID = new GridViewTextBoxColumn();
            ApplicationID.FieldName = "ApplicationID";
            ApplicationID.Name = "ApplicationID";
            ApplicationID.HeaderText = "ApplicationID";
            ApplicationID.Width = 40;
            ApplicationID.IsVisible = false;
            this.dgvMenuC.Columns.Add(ApplicationID);


            GridViewTextBoxColumn Assembly = new GridViewTextBoxColumn();
            Assembly.FieldName = "Assembly";
            Assembly.Name = "Assembly";
            Assembly.HeaderText = "Assembly";
            Assembly.Width = 40;
            Assembly.IsVisible = false;
            this.dgvMenuC.Columns.Add(Assembly);

            GridViewTextBoxColumn FormName = new GridViewTextBoxColumn();
            FormName.FieldName = "FormName";
            FormName.Name = "FormName";
            FormName.HeaderText = "FormName";
            FormName.Width = 130;
            FormName.IsVisible = true;
            this.dgvMenuC.Columns.Add(FormName);

            GridViewTextBoxColumn Caption = new GridViewTextBoxColumn();
            Caption.FieldName = "Caption";
            Caption.Name = "Caption";
            Caption.HeaderText = "Caption";
            Caption.Width = 130;
            Caption.IsVisible = true;
            this.dgvMenuC.Columns.Add(Caption);

            DataTable dtParent = new MenuDB().GetAllMenu(isScreen:0);
            GridViewComboBoxColumn ParentID = new GridViewComboBoxColumn();
            ParentID.FieldName = "ParentID";
            ParentID.Name = "Parent";
            ParentID.HeaderText = "Parent";
            ParentID.DataSource = dtParent;
            ParentID.DisplayMember = "FormName";
            ParentID.ValueMember = "MenuID";
            ParentID.Width = 100;
            ParentID.IsVisible = true;
            this.dgvMenuC.Columns.Add(ParentID);

            GridViewTextBoxColumn OrderNo = new GridViewTextBoxColumn();
            OrderNo.FieldName = "OrderNo";
            OrderNo.Name = "OrderNo";
            OrderNo.HeaderText = "OrderNo";
            OrderNo.Width = 60;
            OrderNo.IsVisible = true;
            this.dgvMenuC.Columns.Add(OrderNo);

            GridViewCheckBoxColumn Active = new GridViewCheckBoxColumn();
            Active.FieldName = "IsActive";
            Active.Name = "Active";
            Active.HeaderText = "Active";
            Active.Width = 55;
            Active.IsVisible = true;
            Active.EnableHeaderCheckBox = true;
            this.dgvMenuC.Columns.Add(Active);

            GridViewCheckBoxColumn Screen = new GridViewCheckBoxColumn();
            Screen.FieldName = "IsScreen";
            Screen.Name = "IsScreen";
            Screen.HeaderText = "IsScreen";
            Screen.Width = 50;
            Screen.IsVisible = false;
            Screen.EnableHeaderCheckBox = false;
            this.dgvMenuC.Columns.Add(Screen);

            //GridViewImageColumn imageColumn = new GridViewImageColumn();
            //imageColumn.FieldName = "Photo";
            //imageColumn.Name = "Photo";
            //imageColumn.HeaderText = "Image";
            //imageColumn.ImageLayout = ImageLayout.Zoom;
            //imageColumn.Width = 54;
            //this.radGridView1.Columns.Add(imageColumn);

            //GridViewComboBoxColumn lookUpColumn = new GridViewComboBoxColumn();
            //lookUpColumn.FieldName = "TitleOfCourtesy";
            //lookUpColumn.Name = "LookUp";
            //lookUpColumn.HeaderText = "LookUp";
            //lookUpColumn.DataSource = new string[] { "Mr.", "Mrs.", "Dr.", "Ms." };
            //lookUpColumn.Width = 100;
            //lookUpColumn.IsVisible = false;
            //this.radGridView1.Columns.Add(lookUpColumn);

            //GridViewMaskBoxColumn maskBoxColumn = new GridViewMaskBoxColumn();
            //maskBoxColumn.FieldName = "HomePhone";
            //maskBoxColumn.Name = "MaskBox";
            //maskBoxColumn.HeaderText = "MaskBox";
            //maskBoxColumn.MaskType = MaskType.Standard;
            //maskBoxColumn.Mask = "(###) ###-####";
            //maskBoxColumn.Width = 200;
            //maskBoxColumn.IsVisible = false;
            //this.radGridView1.Columns.Add(maskBoxColumn);

            //GridViewHyperlinkColumn hyperlinkColumn = new GridViewHyperlinkColumn("Hyperlink");
            //hyperlinkColumn.ReadOnly = true;
            //hyperlinkColumn.Width = 200;
            //this.radGridView1.Columns.Add(hyperlinkColumn);

            //GridViewColorColumn colorColumn = new GridViewColorColumn("Color");
            //colorColumn.Width = 100;
            //this.radGridView1.Columns.Add(colorColumn);

            //GridViewCalculatorColumn calculatorColumn = new GridViewCalculatorColumn("Calculator");
            //calculatorColumn.Width = 80;
            //this.radGridView1.Columns.Add(calculatorColumn);

            //GridViewBrowseColumn browseColumn = new GridViewBrowseColumn("Browse");
            //browseColumn.Width = 180;
            //browseColumn.IsVisible = false;
            //this.radGridView1.Columns.Add(browseColumn);

            //GridViewSparklineColumn sparklineColumn = new GridViewSparklineColumn("Sparkline");
            //sparklineColumn.Width = 180;
            //sparklineColumn.SeriesType = SparkSeriesType.Line;
            //sparklineColumn.ShowTooltip = true;
            //sparklineColumn.ShowHighPointIndicator = true;
            //sparklineColumn.ShowLowPointIndicator = true;
            //sparklineColumn.ShowFirstPointIndicator = true;
            //sparklineColumn.ShowLastPointIndicator = true;
            //this.radGridView1.Columns.Add(sparklineColumn);

            //GridViewCheckBoxColumn checkBoxColumn = new GridViewCheckBoxColumn();
            //checkBoxColumn.HeaderText = "CheckBox";
            //checkBoxColumn.Name = "CheckBox";
            //checkBoxColumn.Width = 100;
            //checkBoxColumn.EnableHeaderCheckBox = true;
            //this.radGridView1.Columns.Add(checkBoxColumn);

            //GridViewRatingColumn ratingColumn = new GridViewRatingColumn();
            //ratingColumn.HeaderText = "Rating";
            //ratingColumn.Name = "Rating";
            //ratingColumn.Width = 150;
            //ratingColumn.IsVisible = false;
            //this.radGridView1.Columns.Add(ratingColumn);

            //GridViewDataColumn commandColumn = new GridViewTextBoxColumn();
            //commandColumn.HeaderText = "Custom";
            //commandColumn.Name = "ProgressBar";
            //commandColumn.DataType = typeof(int);
            //commandColumn.ReadOnly = true;
            //commandColumn.Width = 100;
            //this.radGridView1.Columns.Add(commandColumn);

            //GridViewCommandColumn commandCol = new GridViewCommandColumn("Command");
            //commandCol.FieldName = "FirstName";
            //commandCol.Name = "FirstName";
            //commandCol.UseDefaultText = false;
            //commandCol.Width = 100;
            //commandCol.IsVisible = false;
            //this.radGridView1.MasterTemplate.Columns.Add(commandCol);

            //GridViewDateTimeColumn dateTimeColumn = new GridViewDateTimeColumn("DateTime");
            //dateTimeColumn.Width = 100;
            //dateTimeColumn.FormatString = "{0:D}";
            //dateTimeColumn.IsVisible = false;
            //this.radGridView1.Columns.Add(dateTimeColumn);

            //DataTable dt = new DataTable();
            //dt.Columns.Add("Id", typeof(int));
            //dt.Columns.Add("Name", typeof(string));

            //for (int i = 0; i < 10; i++)
            //{
            //    dt.Rows.Add(i, "Item" + i);
            //}

            //GridViewMultiComboBoxColumn mccbCol = new GridViewMultiComboBoxColumn("MultiComboBox");
            //mccbCol.DataSource = dt;
            //mccbCol.DisplayMember = "Name";
            //mccbCol.ValueMember = "Id";
            //mccbCol.Width = 80;
            //mccbCol.IsVisible = false;
            //this.radGridView1.Columns.Add(mccbCol);

            //GridViewTimeSpanColumn timeSpanColumn = new GridViewTimeSpanColumn("TimeSpan");
            //timeSpanColumn.Width = 130;
            //timeSpanColumn.FormatString = "dd:hh:mm:ss";
            //timeSpanColumn.Format = "dd:hh:mm:ss";
            //this.radGridView1.Columns.Add(timeSpanColumn);

            // this.PopulateUnboundColumns();
        }


        public override void BindCombos()
        {

            Utilities.Helper.TelerikFillCombo(cmbModule, 9, m_objUser.BranchID, null, 1);

        }


        private void ClearControl()
        {
            txtMenuID.Text = string.Empty;
            
            txtOrderNo.Text = "1";
            txtFormName.Text = string.Empty;
            txtCaption.Text = string.Empty;
            chkIsScreen.Checked = false;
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
            objMenu.Assembly = cmbModule.Text;
            objMenu.IsScreen = chkIsScreen.Checked;
            objMenu.ApplicationID = Convert.ToInt32(cmbModule.SelectedValue);
            objMenu.ParentID = Convert.ToInt32(cmbParent.SelectedValue);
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
           
            MessageBox.Show("Record has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

         


        }
        private bool UpdateData()
        {
            try
            {
                objMenu.MenuID = Convert.ToInt32(txtMenuID.Text);
               
                objMenu.OrderNo = Convert.ToInt32(txtOrderNo.Text);
                objMenu.Assembly = cmbModule.Text;
                objMenu.IsScreen = chkIsScreen.Checked;
                objMenu.ApplicationID =  Convert.ToInt32(cmbModule.SelectedValue);
                objMenu.ParentID = Convert.ToInt32(cmbParent.SelectedValue);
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
               
                txtCaption.Text = objRecordSearch.ReturnColumn1;
            }
        }

        private void txtRoleName_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.F11)
            //{
            //    frmRecordSearch objRecordSearch = new frmRecordSearch(3);
            //    objRecordSearch.ShowDialog();
            //    if (objRecordSearch.ReturnColumn != string.Empty)
            //    {
            //        txtApplicationID.Text = objRecordSearch.ReturnColumn;
            //        txtCaption.Text = objRecordSearch.ReturnColumn1;

            //    }
            //}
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
            ////if (objMenuDB.GetAllMenu(menuID: txtMenuID.Text,branchId:m_objUser.BranchID).Rows.Count > 0)
            ////{
            ////    MessageBox.Show("Role already assigned to User ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////    txtFormName.Focus();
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

        

        private void frmRoleAssignment_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Frm_OnLoad();
            
        }

        private void frmRoleAssignment_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            Frm_OnClosed();
            chkIsScreen_ToggleStateChanged(null, null);
        }

       

        private void chkIsScreen_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            if (chkIsScreen.Checked)
            {
                txtMenuID.Text = new MenuDB().GetAutoGenerateChildMenuID().Rows[0][0].ToString();
            }
            else
            {
                txtMenuID.Text = new MenuDB().GetAutoGenerateParentMenuID().Rows[0][0].ToString();
            }
        }

        private void cmbModule_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbModule.ValueMember != string.Empty) 
            {
                if (cmbModule.SelectedValue.ToString() != null)
                {
                    Utilities.Helper.TelerikFillCombo(cmbParent, 8, m_objUser.BranchID, cmbModule.SelectedValue.ToString(), 1);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            foreach (GridViewRowInfo row in dgvMenuC.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["Select"].Value);
                if (isSelected)
                {
                    objMenu.MenuID = Convert.ToInt32(row.Cells["MenuID"].Value);
                    objMenu.OrderNo = Convert.ToInt32(row.Cells["OrderNo"].Value);
                    objMenu.ApplicationID = Convert.ToInt32(row.Cells["ApplicationID"].Value);
                    objMenu.Assembly = row.Cells["Assembly"].Value.ToString();
                    objMenu.FormName = row.Cells["FormName"].Value.ToString();
                    objMenu.Caption = row.Cells["Caption"].Value.ToString();
                    objMenu.ParentID = Convert.ToInt32(row.Cells["Parent"].Value.ToString());
                    objMenu.IsActive = Convert.ToBoolean(row.Cells["Active"].Value.ToString());
                    objMenu.IsScreen = Convert.ToBoolean(row.Cells["IsScreen"].Value.ToString());
                    objMenu.BranchId = m_objUser.BranchID;
                    objMenu.UpdatedBy = Convert.ToInt16(m_objUser.UserID);
                    objMenu.UpdatedOn = DateTime.Now;
                    objMenu.UpdatedTerminal = Helper.Terminal;
                    objMenu.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                    objMenu.UpdatedOn = Utilities.Helper.DEFAULT_DATE;

                    objMenu.Deleted = false;
                    objMenuDB.UpdateMenu(objMenu);
                }
            }
            MessageBox.Show("Records has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            object applicationID;
            object parentID;
            if (cmbModule.SelectedValue.ToString() == "0")
            {
                applicationID = null;
            }
            else 
            {
                applicationID = cmbModule.SelectedValue;
            }
            if (cmbParent.SelectedValue.ToString() == "0")
            {
                parentID = null;
            }
            else
            {
                parentID = cmbParent.SelectedValue;
            }
            DataTable dt;
           dt = new MenuDB().GetAllMenu(applicationID: applicationID, parentID:parentID,isScreen: true);
            
            dgvMenuC.DataSource = dt;
        }

        
    }
}