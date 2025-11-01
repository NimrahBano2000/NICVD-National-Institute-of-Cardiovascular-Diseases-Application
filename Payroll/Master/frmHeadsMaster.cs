using System;
using System.Windows.Forms;
using Security;
using Utilities;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.Data;
using Telerik.WinControls.UI;

namespace Payroll
{
    public partial class frmHeadsMaster : FormExtention
    {
        public static bool IsLoaded = false;
        private readonly int _menuID = UserMenu.MasterItem;
        public HeadsMaster HMaster = new HeadsMaster();
        public HeadsMasterDB HMasterDB = new HeadsMasterDB();
        public MasterUserCreation m_objUser = Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        private int categoryID = 0;
        private int itemID = 0;
        frmReportViewer objReportViewer = new frmReportViewer();
        DataTable dtRecords = new DataTable();
        public frmHeadsMaster()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar); //Also Set the Form Default Setting
            
        }

        public frmHeadsMaster(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar); //Also Set the Form Default Setting
           
        }

        

        

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbHeadSection, 213, m_objUser.BranchID, null, 1);
        }

     


        private void SetItemDetails()
        {
            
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
                Helper.ErrorMessage(ex);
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

        private bool canUpdate()
        {
            return true;
        }

        public override void ClearControls()
        {
            bUpdateMode = false;
  

            txtHeadName.Text = txtHeadDescription.Text = txtSeqNo.Text = string.Empty;
            chkIsTax.Checked = chkPSlip.Checked = false;
            cmbHeadSection.SelectedIndex = 0;
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            LoadRecords();
        }

        public bool Save()
        {
            SetItemDetails();

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                        m_objUser.BranchID))
                {
                    Update();

                    bUpdateMode = false;
                    ClearControls();
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                        m_objUser.BranchID))
                {
                    SaveData();
                    ClearControls();
                }
                else
                    return false;
            }


            ClearControl();
            return true;
        }

        private void SaveData()
        {
            //Insert statement
                    HMaster.HeadName = txtHeadName.Text;
                    HMaster.HeadDescription = txtHeadDescription.Text;
                    HMaster.SeqNo = Convert.ToInt32(txtSeqNo.Text);
                    HMaster.HeadSectionID = Convert.ToInt32(cmbHeadSection.SelectedValue.ToString());
                    HMaster.ShowOnPSlip = chkPSlip.Checked;
                    HMaster.IsTaxable = chkIsTax.Checked;
                    HMaster.IsActive = true;
                    HMaster.CreatedBy = Convert.ToInt16(m_objUser.UserID);
                    HMaster.InsertedTerminal = Helper.Terminal;
                    HMaster.InsertedTerminalIP = Utilities.Helper.TerminalIP;
                    HMaster.BranchId = m_objUser.BranchID;

                    HMasterDB.InsertHeadsMaster(HMaster);


            Helper.SaveMessage("Master Heads");
        }

        private void Update()
        {
            try
            {
                HMaster.ID = Convert.ToInt32(txtHID.Text);
                HMaster.HeadName = txtHeadName.Text;
                HMaster.HeadDescription = txtHeadDescription.Text;
                HMaster.SeqNo = Convert.ToInt32(txtSeqNo.Text);
                HMaster.HeadSectionID = Convert.ToInt32(cmbHeadSection.SelectedValue.ToString());
                HMaster.ShowOnPSlip = chkPSlip.Checked;
                HMaster.IsTaxable = chkIsTax.Checked;
                HMaster.IsActive = true;
                HMaster.UpdatedBy = Convert.ToInt16(m_objUser.UserID);
                HMaster.UpdatedTerminal = Helper.Terminal;
                HMaster.UpdatedTerminalIP = Utilities.Helper.TerminalIP;
                HMaster.BranchId = m_objUser.BranchID;

                HMasterDB.UpdateHeadsMaster(HMaster);



                Helper.UpdateMessage("Master Heads");
            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion

        private void frmItemMaster_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
            ClearControls();
        }
        private void LoadRecords()
        {
            dtRecords = HMasterDB.GetAllHeadsMaster(isActive: true, branchId: m_objUser.BranchID);
            dgvRecords.DataSource = dtRecords;
        }

            private void frmItemMaster_Load_1(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            LoadRecords();
            //ucToolBar2.btnSavenClose.Visible = true;
            //ucToolBar2.btnDelete.Visible = false;
            //ucToolBar2.btnSavenClose.Enabled = false;
            //ucToolBar2.btnDelete.Enabled = false;

            ucToolBar2.btnDelete.Visible = false;
        }

        private void btnAddtoGrid_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    var row = dgvRecords.CurrentRow;
            //    var rowInfo = new GridViewDataRowInfo(this.dgvRecords.MasterView);
            //    var index = dgvRecords.Rows.IndexOf(row);

            //    rowInfo.Cells["dgv_HName"].Value = txtHeadName.Text;
            //    rowInfo.Cells["dgv_HDesc"].Value = txtHeadDescription.Text;
            //    rowInfo.Cells["dgv_SeqNo"].Value = Convert.ToInt32(txtSeqNo.Text);
            //    rowInfo.Cells["dgv_HSection"].Value = cmbHeadSection.SelectedItem.ToString();
            //    rowInfo.Cells["dgv_HSectionID"].Value = Convert.ToInt32(cmbHeadSection.SelectedValue.ToString());
            //    rowInfo.Cells["dgv_ShowPay"].Value = chkPSlip.Checked;
            //    rowInfo.Cells["dgv_IsTax"].Value = chkIsTax.Checked;
            //    dgvRecords.Rows.Insert(index + 1, rowInfo);
            //}
            //catch (Exception ex)
            //{
            //    Helper.ErrorMessage(ex);
            //}
        }

        private void dgvRecords_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvRecords.Rows.Count)
            {
                //if (txtHID.Text != string.Empty || txtHID.Text != "")
                //{
                    

                    txtHID.Text = dgvRecords.CurrentRow.Cells["dgv_ID"].Value.ToString();
                    txtHeadName.Text = dgvRecords.CurrentRow.Cells["dgv_HName"].Value.ToString();
                    txtHeadDescription.Text = dgvRecords.CurrentRow.Cells["dgv_HDesc"].Value.ToString();
                    txtSeqNo.Text = dgvRecords.CurrentRow.Cells["dgv_SeqNo"].Value.ToString();
                    cmbHeadSection.SelectedValue = Convert.ToInt32(dgvRecords.CurrentRow.Cells["dgv_HSectionID"].Value.ToString());
                    chkPSlip.Checked = Convert.ToBoolean(dgvRecords.CurrentRow.Cells["dgv_ShowPay"].Value);
                    chkIsTax.Checked = Convert.ToBoolean(dgvRecords.CurrentRow.Cells["dgv_IsTax"].Value);

                    //dgvRecords.Rows.RemoveAt(e.RowIndex);

                    //LoadRecords();

                    ucToolBar2.btnSavenClose.Enabled = false;
                    ucToolBar2.btnSave.Enabled = true;
                //}
                //else
                //{
                //    txtHID.Text = dgvRecords.CurrentRow.Cells["dgv_ID"].Value.ToString();
                //    txtHeadName.Text = dgvRecords.CurrentRow.Cells["dgv_HName"].Value.ToString();
                //    txtHeadDescription.Text = dgvRecords.CurrentRow.Cells["dgv_HDesc"].Value.ToString();
                //    txtSeqNo.Text = dgvRecords.CurrentRow.Cells["dgv_SeqNo"].Value.ToString();
                //    cmbHeadSection.SelectedValue = Convert.ToInt32(dgvRecords.CurrentRow.Cells["dgv_HSectionID"].Value.ToString());
                //    chkPSlip.Checked = Convert.ToBoolean(dgvRecords.CurrentRow.Cells["dgv_ShowPay"].Value);
                //    chkIsTax.Checked = Convert.ToBoolean(dgvRecords.CurrentRow.Cells["dgv_IsTax"].Value);

                //    dgvRecords.Rows.RemoveAt(e.RowIndex);
                //    ucToolBar2.btnSavenClose.Enabled = false;
                //    ucToolBar2.btnSave.Enabled = true;
                //}
            }
        }
    }
}