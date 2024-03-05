using Security;
using System;
using System.Data;
using System.Windows.Forms;
namespace HMS
{
    public partial class frmChangePassword : FormExtention
    {
        # region Class Variables
        public static bool IsLoaded = false;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public MasterUserCreationDB objUserDB = new MasterUserCreationDB();
        private int _menuID = 11;/*From Name Menu*/
        long CODE = 0;
        MasterUserCreation objUser = new MasterUserCreation();

        #endregion

        public frmChangePassword()
        {
            InitializeComponent();

            #region Register Events
            this.Load += new EventHandler(frm_Load);
            this.KeyDown += new KeyEventHandler(frm_KeyDown);
            this.FormClosed += new FormClosedEventHandler(frm_FormClosed);
            #endregion

            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting

            ucToolBar2.btnSavenClose.Visible = false;
            ucToolBar2.btnSave.Text = "Change Password";
            ucToolBar2.btnDelete.Visible = false;
            ucToolBar2.btnClose.Visible = false;
            ucToolBar2.btnPrint.Visible = false;
            _setDataTable();
            _setDataGrid();
        }

        public frmChangePassword(int MenuID)
        {
            InitializeComponent();

            #region Register Events
            this.Load += new EventHandler(frm_Load);
            this.KeyDown += new KeyEventHandler(frm_KeyDown);
            this.FormClosed += new FormClosedEventHandler(frm_FormClosed);
            #endregion

            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting

            ucToolBar2.btnSavenClose.Visible = false;
            ucToolBar2.btnSave.Text = "Change Password";
            ucToolBar2.btnDelete.Visible = false;
            ucToolBar2.btnClose.Visible = false;
            ucToolBar2.btnPrint.Visible = false;
            _setDataTable();
            _setDataGrid();
        }

        private void _setDataGrid()
        {

        }

        private void _setDataTable()
        {

        }


        #region UCToolBar_Event

        public override bool Save_Document()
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

        public override bool DeleteRecord()
        {
            try
            {
                Delete();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + Environment.NewLine + "Deletion Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        public override void PrintRecord()
        {
            //MessageBox.Show("Print Click");
        }

        #endregion

        #region Form Events And Methods

        private void frm_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Frm_OnLoad();
        }

        private void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            Frm_OnClosed();
        }

        public override void BindCombos()
        {

        }

        private void frm_KeyDown(object sender, KeyEventArgs e)
        {
            Frm_KeyDownShortcut(sender, e);
        }

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }

        #endregion

        #region Methods
        private void ClearControl()
        {
            txtNewPassword.Text = string.Empty;
            txtOldPassword.Text = string.Empty;
            txtRetypePassword.Text = string.Empty;
        }
        public bool Save()
        {
            //if (cmbDepartment.SelectedIndex == -1)
            //{
            //    MessageBox.Show("Must select department.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    cmbDepartment.Focus();
            //    return false;
            //}


            //if (txtMachineName.Text.Trim().Equals(string.Empty))
            //{
            //    MessageBox.Show("Machine name must be specified.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtMachineName.Focus();
            //    return false;
            //}

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID, m_objUser.BranchID))
                {


                    if (Update())
                    {
                        //bUpdateMode = false;
                        MessageBox.Show("Your Password has been change successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearControl();
                    }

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
            //DepartmentMachineSetup objSetup = new DepartmentMachineSetup();
            //DepartmentMachineSetupDB objSetupDB = new DepartmentMachineSetupDB();

            //objSetup.DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
            //objSetup.MachineName = txtMachineName.Text.ToUpper().Trim();

            //if (objSetupDB.IsMachineExisits(Convert.ToInt32(cmbDepartment.SelectedValue), txtMachineName.Text.Trim()))
            //{
            //    MessageBox.Show("Machine Name already exsist in this department.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtMachineName.Focus();
            //    return;
            //}



            //Insert statement
            //////int id = objSetupDB.InsertDepartmentMachineSetup((objSetup));
            //////MessageBox.Show("Record No " + id.ToString() + " has been Saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private  bool Update()
        {
            if (txtOldPassword.Text.Equals(string.Empty))
            {
                MessageBox.Show("Must specify old password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtOldPassword.Focus();
                return false;
            }

            if (txtNewPassword.Text.Equals(string.Empty))
            {
                MessageBox.Show("Must specify new password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtOldPassword.Focus();
                return false;
            }


            if (!txtNewPassword.Text.Equals(txtRetypePassword.Text))
            {
                MessageBox.Show("New Password And Retype Password should be same", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNewPassword.Focus();
                return false;
            }

            try
            {
                if (VeriftyOldPassword())
                {
                    objUser.UserID = m_objUser.UserID;
                    objUser.LoginName = lblUserName.Text;
                    objUser.Password = txtNewPassword.Text;
                    objUser.UpdatedBy = m_objUser.UserID;
                    objUser.UpdatedTerminal = Utilities.Helper.Terminal;
                    objUser.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                    objUser.BranchID = m_objUser.BranchID;
                    objUserDB.ChangePaswword(objUser);
                    return true;
                }
                else
                {
                    MessageBox.Show("Correct Old Password Required", "Authentication Issue", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }
        private void Search()
        {

            DataTable dt = new DataTable();

            dt = null;

            if (dt.Rows.Count == 0)
            {

            }
            else
            {

                bUpdateMode = true;
            }
        }
        private void Delete()
        {


            try
            {
                if (objSecManagerDB.CanDelete(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID, m_objUser.BranchID))
                {
                    DialogResult dResult = MessageBox.Show("Are you sure that you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                    if (dResult == DialogResult.Yes)
                    {

                        MessageBox.Show("Record has been deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearControl();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured while deleting record.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        #endregion

        private void Digit_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressDigit(sender, e);
        }

        private void Decimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyPressDecimal(sender, e);
        }

        private void lblSearch_Click(object sender, EventArgs e)
        {
            if (objSecManagerDB.CanQuery(m_objUser.UserID, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            {
                SecurityManagerDB objSMDB = new SecurityManagerDB();

                frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                objRecordSearch.ShowDialog();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtOldPassword.Text = objRecordSearch.ReturnColumn;

                }
            }
        }

        private void mtxtComputerID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                if (objSecManagerDB.CanQuery(m_objUser.UserID, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                    ClearControls();
                   
                    frmRecordSearch objRecordSearch = new frmRecordSearch(2);
                    objRecordSearch.ShowDialog();

                    txtOldPassword.Text = objRecordSearch.ReturnColumn;
                    //cmbDepartment.SelectedIndex = -1;
                }
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            if (objSecManagerDB.CanViewMenus(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            {
                DataTable dtLogin = new MasterUserCreationDB().GetAllMasterUserCreation(userID: m_objUser.UserID, branchID: m_objUser.BranchID);
                if (dtLogin.Rows.Count > 0)
                {
                    lblUserName.Text = dtLogin.Rows[0]["LoginName"].ToString();
                }
                else
                {
                    MessageBox.Show("Employees does't exist", "Information", MessageBoxButtons.OK);
                }
            }
        }


        private bool VeriftyOldPassword()
        {
            DataTable dtUser = objUserDB.VerifyOldPassword(loginName: lblUserName.Text, password: txtOldPassword.Text, isActive: true);
            if (dtUser.Rows.Count == 0)
            {

                // txtOldPassword.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }




    }


}
