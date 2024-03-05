using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Security
{
    public partial class frmMasterRoles : FormExtention
    {
        int _menuID = Utilities.UserMenu.MasterRoles;
        bool isValidated = false;
        bool isActive = true;
        int RoleID;
        public static bool IsLoaded = false;
        public UserRoles role = new UserRoles();
        public UserRolesDB rolesDB = new UserRolesDB();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public frmMasterRoles()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
        }

        public frmMasterRoles(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
        }

        private void frmCreateLocalUser_FormClosed(object sender, FormClosedEventArgs e)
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

        private void ClearControl()
        {
            //txtPatientName.Text = string.Empty;
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;
            txtRoleName.Text = string.Empty;
            chkIsActive.Checked = true;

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
            role.IsActive = isActive;
            role.RoleName = txtRoleName.Text;
            //Insert statement
            rolesDB.InsertRole(role);

            MessageBox.Show("User new Role is saved Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void Update()
        {
            try
            {
                role.RoleID = RoleID;
                role.BranchId = m_objUser.BranchID;
                role.Deleted = false;
                role.IsActive = isActive;
                role.RoleName = txtRoleName.Text;
                rolesDB.UpdateRole(role);
                MessageBox.Show("Record has been Updated Successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMasterRolesGrid();
                ClearControl();
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occured while updating information.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }


        #endregion
        public override void BindCombos()
        {
        }
        private void LoadMasterRolesGrid()
        {
            dgvMenu.DataSource = rolesDB.GetAllRole();
        }

        private void frmCreateLocalUser_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            LoadMasterRolesGrid();
        }

        private void dgvMenu_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                RoleID = Convert.ToInt32(dgvMenu.Rows[e.RowIndex].Cells[0].Value);
                string name = dgvMenu.Rows[e.RowIndex].Cells[1].Value.ToString();
                chkIsActive.Checked = Convert.ToBoolean(dgvMenu.Rows[e.RowIndex].Cells[2].Value);
                txtRoleName.Text = name;
                ucToolBar2.btnSave.Enabled = true;
                ucToolBar2.btnSavenClose.Enabled = false;
            }
            catch (Exception ex)
            {

            }
            
            
        }

        private void radCheckBox1_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            isActive = chkIsActive.Checked;
        }
    }
}
