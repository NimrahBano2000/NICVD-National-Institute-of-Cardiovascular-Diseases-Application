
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
    public partial class frmUserwiseMenuCreation : FormExtention
    {
        int _menuID = Utilities.UserMenu.UserwiseMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        MenuRights objMenuInRole = new MenuRights();
        MenuRightsDB objMenuInRoleDB = new MenuRightsDB();
        public static bool IsLoaded = false;
        bool IsSelfReferenced = false;
        public UserDB objUserDB = new UserDB();
      
        public frmUserwiseMenuCreation()
        {
            InitializeComponent();
             InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
            _setDataGrid();
        }

        public frmUserwiseMenuCreation(int menuID)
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
            this.dgvMenu.Columns.Add(select);

            GridViewTextBoxColumn ApplicationID = new GridViewTextBoxColumn();
            ApplicationID.FieldName = "ApplicationID";
            ApplicationID.Name = "ApplicationID";
            ApplicationID.HeaderText = "ApplicationID";
            ApplicationID.Width = 40;
            ApplicationID.IsVisible = false;
            this.dgvMenu.Columns.Add(ApplicationID);

            GridViewTextBoxColumn Assembly = new GridViewTextBoxColumn();
            Assembly.FieldName = "Assembly";
            Assembly.Name = "Assembly";
            Assembly.HeaderText = "Assembly";
            Assembly.Width = 40;
            Assembly.IsVisible = false;
            this.dgvMenu.Columns.Add(Assembly);

            GridViewTextBoxColumn FormName = new GridViewTextBoxColumn();
            FormName.FieldName = "FormName";
            FormName.Name = "FormName";
            FormName.HeaderText = "FormName";
            FormName.Width = 130;
            FormName.IsVisible = true;
            this.dgvMenu.Columns.Add(FormName);

            GridViewCheckBoxColumn IsActive = new GridViewCheckBoxColumn();
            IsActive.FieldName = "IsActive";
            IsActive.Name = "Active";
            IsActive.HeaderText = "Active";
            IsActive.Width = 55;
            IsActive.IsVisible = true;
            IsActive.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(IsActive);

            GridViewTextBoxColumn ID = new GridViewTextBoxColumn();
            ID.FieldName = "ID";
            ID.Name = "ID";
            ID.HeaderText = "ID";
            ID.Width = 40;
            ID.IsVisible = false;
            this.dgvMenu.Columns.Add(ID);

            GridViewTextBoxColumn RoleID = new GridViewTextBoxColumn();
            RoleID.FieldName = "RoleID";
            RoleID.Name = "RoleID";
            RoleID.HeaderText = "RoleID";
            RoleID.Width = 40;
            RoleID.IsVisible = false;
            this.dgvMenu.Columns.Add(RoleID);

            GridViewTextBoxColumn MenuID = new GridViewTextBoxColumn();
            MenuID.FieldName = "MenuID";
            MenuID.Name = "MenuID";
            MenuID.HeaderText = "MenuID";
            MenuID.Width = 40;
            MenuID.IsVisible = false;
            this.dgvMenu.Columns.Add(MenuID);

            GridViewTextBoxColumn ParentID = new GridViewTextBoxColumn();
            ParentID.FieldName = "ParentID";
            ParentID.Name = "ParentID";
            ParentID.HeaderText = "ParentID";
            ParentID.Width = 130;
            ParentID.IsVisible = true;
            this.dgvMenu.Columns.Add(ParentID);

            GridViewCheckBoxColumn View = new GridViewCheckBoxColumn();
            View.FieldName = "View";
            View.Name = "View";
            View.HeaderText = "View";
            View.Width = 45;
            View.IsVisible = true;
            View.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(View);

            GridViewCheckBoxColumn Insert = new GridViewCheckBoxColumn();
            Insert.FieldName = "Insert";
            Insert.Name = "Insert";
            Insert.HeaderText = "Insert";
            Insert.Width = 50;
            Insert.IsVisible = true;
            Insert.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Insert);

            GridViewCheckBoxColumn Update = new GridViewCheckBoxColumn();
            Update.FieldName = "Update";
            Update.Name = "Update";
            Update.HeaderText = "Update";
            Update.Width = 50;
            Update.IsVisible = true;
            Update.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Update);


            GridViewCheckBoxColumn Delete = new GridViewCheckBoxColumn();
            Delete.FieldName = "Delete";
            Delete.Name = "Delete";
            Delete.HeaderText = "Delete";
            Delete.Width = 45;
            Delete.IsVisible = true;
            Delete.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Delete);

            GridViewCheckBoxColumn Print = new GridViewCheckBoxColumn();
            Print.FieldName = "Print";
            Print.Name = "Print";
            Print.HeaderText = "Print";
            Print.Width = 50;
            Print.IsVisible = true;
            Print.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Print);

            GridViewCheckBoxColumn Preview = new GridViewCheckBoxColumn();
            Preview.FieldName = "Preview";
            Preview.Name = "Preview";
            Preview.HeaderText = "Preview";
            Preview.Width = 50;
            Preview.IsVisible = true;
            Preview.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Preview);

            GridViewCheckBoxColumn Export = new GridViewCheckBoxColumn();
            Export.FieldName = "Export";
            Export.Name = "Export";
            Export.HeaderText = "Export";
            Export.Width = 50;
            Export.IsVisible = true;
            Export.EnableHeaderCheckBox = true;
            this.dgvMenu.Columns.Add(Export);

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
                bool isSelected = Convert.ToBoolean(row.Cells[0].Value);
                if (isSelected)
                    {
                    if (row.Cells[5].Value == DBNull.Value)
                    {
                        objMenuInRole.EmployeeID = Convert.ToInt32(txtUserID.Text);
                        objMenuInRole.MenuItemId = Convert.ToInt32(row.Cells[7].Value);
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells[4].Value);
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
                        objMenuInRole.UpdatedOn = Utilities.Helper.DEFAULT_DATE;
                        objMenuInRole.Terminal = Helper.Terminal;
                        objMenuInRole.TerminalIP = Utilities.Helper.TerminalIP;
                        // objMenuInRole.CreatedTerminalIP = Helper.TerminalIP;
                        objMenuInRoleDB.InsertMenuRights(objMenuInRole);
                    }
                    else
                    {
                        objMenuInRole.RightsID = Convert.ToInt32(row.Cells[0].Value);
                        objMenuInRole.EmployeeID = Convert.ToInt32(txtUserID.Text);
                        objMenuInRole.MenuItemId = Convert.ToInt32(row.Cells[7].Value);
                        objMenuInRole.RghtView = Convert.ToBoolean(row.Cells[9].Value);
                        objMenuInRole.RghtInsert = Convert.ToBoolean(row.Cells[10].Value);
                        objMenuInRole.RghtUpdate = Convert.ToBoolean(row.Cells[11].Value);
                        objMenuInRole.RghtDelete = Convert.ToBoolean(row.Cells[12].Value);
                        objMenuInRole.RghtPrint = Convert.ToBoolean(row.Cells[13].Value);
                        objMenuInRole.RghtPreview = Convert.ToBoolean(row.Cells[14].Value);
                        objMenuInRole.RghtExport = Convert.ToBoolean(row.Cells[15].Value);
                        objMenuInRole.BranchID = m_objUser.BranchID;
                        objMenuInRole.UpdatedBy = Convert.ToInt16(m_objUser.UserID);
                        objMenuInRole.UpdatedOn = DateTime.Now;
                        objMenuInRole.UpdatedTerminal = Helper.Terminal;
                        objMenuInRole.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                        objMenuInRole.IsActive = Convert.ToBoolean(row.Cells[4].Value);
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
                    ////dgvMenu.DataSource = new MenuDB().GetMenusRightsAgainstApplicationID(cmbModule.SelectedValue.ToString(), null,txtUserID.Text);
                    ////ConditionalFormattingObject objMenu = new ConditionalFormattingObject("Menu", ConditionTypes.Contains, "Menu", "", true);
                    ////objMenu.CellForeColor = Color.DarkGreen;
                    ////objMenu.CellBackColor = Color.GreenYellow;
                    ////this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objMenu);
                    ////ConditionalFormattingObject objScreen = new ConditionalFormattingObject("Screen", ConditionTypes.Contains, "Screen", "", true);
                    ////objScreen.CellForeColor = Color.AliceBlue;
                    ////objScreen.CellBackColor = Color.DeepSkyBlue ;
                    ////this.dgvMenu.Columns["dgvMenuName"].ConditionalFormattingObjectList.Add(objScreen);
                    DataTable dt = new DataTable();
                    dt = new MenuDB().GetMenusSelfReference(cmbModule.SelectedValue.ToString(), null, txtUserID.Text);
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

                    DataTable dtMenuRight = new MenuRightsDB().GetAllMenuRights(employeeID: txtUserID.Text);
                    DataTable dtMenuinRole = new MenuRightsDB().GetAllRolebyUser(UserID: txtUserID.Text, cmbModule.SelectedValue.ToString(), m_objUser.BranchID);
                    if (dtMenuRight.Rows.Count > 0)
                    {
                        foreach (GridViewRowInfo row in dgvMenu.Rows)
                        {
                            foreach (DataRow dtrow in dtMenuRight.Rows)
                            {
                                if (row.Cells[7].Value.ToString() == dtrow["MenuItemId"].ToString())
                                {
                                    row.Cells[0].Value = true;
                                    row.Cells[4].Value = Convert.ToBoolean(dtrow["IsActive"].ToString());
                                    row.Cells[9].Value = Convert.ToBoolean(dtrow["RghtView"].ToString());

                                    row.Cells[10].Value = Convert.ToBoolean(dtrow["RghtInsert"].ToString());
                                    row.Cells[11].Value = Convert.ToBoolean(dtrow["RghtUpdate"].ToString());
                                    row.Cells[12].Value = Convert.ToBoolean(dtrow["RghtDelete"].ToString());
                                    row.Cells[13].Value = Convert.ToBoolean(dtrow["RghtPrint"].ToString());
                                    row.Cells[14].Value = Convert.ToBoolean(dtrow["RghtPreview"].ToString());
                                    row.Cells[15].Value = Convert.ToBoolean(dtrow["RghtExport"].ToString());

                                    row.Cells[5].Value = Convert.ToInt32(dtrow[0].ToString());

                                }
                            }
                        }


                        // bUpdateMode = true;
                    }


                    foreach (GridViewRowInfo row in dgvMenu.Rows)
                    {
                        foreach (DataRow dtrow in dtMenuinRole.Rows)
                        {
                            if (row.Cells[7].Value.ToString() == dtrow["MenuID"].ToString())
                            {
                                // row.Cells["dgvSelect"].Value = true;
                                row.Cells[9].Value = Convert.ToBoolean(dtrow["RghtView"].ToString());
                                row.Cells[4].Value = Convert.ToBoolean(dtrow["IsActive"].ToString());
                                row.Cells[10].Value = Convert.ToBoolean(dtrow["RghtInsert"].ToString());
                                row.Cells[11].Value = Convert.ToBoolean(dtrow["RghtUpdate"].ToString());
                                row.Cells[12].Value = Convert.ToBoolean(dtrow["RghtDelete"].ToString());
                                row.Cells[13].Value = Convert.ToBoolean(dtrow["RghtPrint"].ToString());
                                row.Cells[14].Value = Convert.ToBoolean(dtrow["RghtPreview"].ToString());
                                row.Cells[15].Value = Convert.ToBoolean(dtrow["RghtExport"].ToString());
                               
                                row.Cells[0].ReadOnly = true;
                                row.Cells[9].ReadOnly = true;
                                row.Cells[4].ReadOnly = true;
                                row.Cells[10].ReadOnly = true;
                                row.Cells[11].ReadOnly = true;
                                row.Cells[12].ReadOnly = true;
                                row.Cells[13].ReadOnly = true;
                                row.Cells[14].ReadOnly = true;
                                row.Cells[15].ReadOnly = true;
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
                    row.Cells[0].Value = true;
                    if (chkSelect.Checked)
                    {
                       
                        row.Cells[9].Value    = true;
                        row.Cells[10].Value  = true;
                        row.Cells[11].Value = true;
                        row.Cells[12].Value  = true;
                        row.Cells[13].Value   = true;
                        row.Cells[14].Value = true;
                        row.Cells[15].Value  = true;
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
                        row.Cells[0].Value = false;
                        row.Cells[9].Value    = false;
                        row.Cells[10].Value  = false;
                        row.Cells[11].Value  = false;
                        row.Cells[12].Value = false;
                        row.Cells[13].Value   = false;
                        row.Cells[14].Value = false;
                        row.Cells[15].Value  = false;
                       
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
                if (e.KeyCode == Keys.F1)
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

