using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Security;
using Telerik.WinControls;
using Telerik.WinControls.Enumerations;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS
{
    public partial class frmAuditPositionsApproval : FormExtention
    {
        int _menuID = Utilities.UserMenu.AuditPositionApproval;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        
        private PositionApprovalCycle cycle = new PositionApprovalCycle();
        private PositionApprovalCycleDB cycleDB = new PositionApprovalCycleDB();

        public static bool IsLoaded = false;
        public frmAuditPositionsApproval()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
           
        }
        
        public frmAuditPositionsApproval(int ItemCode)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);//Also Set the Form Default Setting
            _setDataTable();
          
        }

        private void _setDataTable()
        {

        }

       
        private void frmPurchaseCommitteeApproval_FormClosed(object sender, FormClosedEventArgs e)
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
            dgvPR.DataSource = null;
            ClearControl();
        }

        private void ClearControl()
        {
            LoadGridforCommittee();

            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

        }

        public bool Save()
        {
            SaveData();
            ClearControl();
            return true;
        }
        private void SaveData()
        {
            try
            {
                if (dgvPR.Rows.Count > 0)
                {
                    HODUpdatesPurchaseRequisitions();
                    Helper.UpdateMessage("Purchase Requisition Approved By Audit");
                    ClearControls();
                }
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
                
        }
        private void Update()
        {
            try
            {
                //
            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion

        public override void BindCombos()
        {
            //Helper.TelerikFillCombo(1,cmbCostCenter, 50, m_objUser.BranchID, null, 1);
        }

        private void frmPurchaseCommitteeApproval_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            
            LoadGridforCommittee();
            BindCombos();
        }
      
        private void LoadGridforCommittee()
        {
            try
            {
                DataTable dtPR = new DataTable();
                dtPR = cycleDB.GetAllNewPositionApprovalCycle(
                    isHRApproved: 1,
                    isHRRejected: 0,
                    isAuditApproved: 0,
                    isAuditRejected: 0,
                    isCOOApproves: 0,
                    isCOORejects: 0,
                    isCFOApproves: 0,
                    isCFORejects: 0,
                    isEDApproves: 0,
                    isEDRejects: 0);
                
                if (dtPR.Rows.Count > 0)
                {
                    dgvPR.DataSource = dtPR;

                }

                
                if (dtPR.Rows.Count > 0)
                {
                    dgvPR.DataSource = dtPR;

                }
                

            }
            catch (Exception e)
            {

                Helper.ErrorMessage(e);
            }
        }
        private void HODUpdatesPurchaseRequisitions()
        {
            try
            {
                foreach (GridViewRowInfo dgve in dgvPR.Rows)
                {
                    if (!(Convert.ToBoolean(dgve.Cells["IsAuditApproved"].Value) && Convert.ToBoolean(dgve.Cells["IsAuditRejected"].Value)))
                    {
                        if (Convert.ToBoolean(dgve.Cells["IsAuditApproved"].Value) || Convert.ToBoolean(dgve.Cells["IsAuditRejected"].Value))
                        {
                            if (Convert.ToBoolean(dgve.Cells["IsAuditApproved"].Value) &&
                               (dgve.Cells["ApprovedPositions"].Value == null || dgve.Cells["ApprovedPositions"].Value.ToString() == string.Empty))
                            {
                                dgve.Cells["ApprovedPositions"].Value = dgve.Cells["HRQty"].Value;
                            }else if (Convert.ToBoolean(dgve.Cells["IsAuditRejected"].Value))
                            {
                                dgve.Cells["ApprovedPositions"].Value = 0;
                                dgve.Cells["Remarks"].Value = string.Empty;
                            }
                            
                            cycle.PosReqID = (int) dgve.Cells["PosReqID"].Value;
                            cycle.AuditQty = Convert.ToInt32(dgve.Cells["ApprovedPositions"].Value);
                            cycle.AuditComment = dgve.Cells["Remarks"].Value == null ? "" : dgve.Cells["Remarks"].Value.ToString();//dgve.Cells["Remarks"].Value.ToString();
                            cycle.IsAuditApproved= Convert.ToBoolean(dgve.Cells["IsAuditApproved"].Value);
                            cycle.IsAuditRejected= Convert.ToBoolean(dgve.Cells["IsAuditRejected"].Value);
                            
                            cycleDB.UpdateAuditApprovalCycle(cycle);
                        }
                    }
                    else
                    { 
                        if (Convert.ToBoolean(dgve.Cells["IsAuditApproved"].Value) && Convert.ToBoolean(dgve.Cells["IsAuditRejected"].Value))
                        {
                            Helper.CustomMessage($"Position {dgve.Cells["Designation"].Value} was approved and rejected at the same time, select one option", "Information", RadMessageIcon.Exclamation);
                        }
                    }
                    
                }
                

            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);

            }
        }

       
        private void dgvWorkOrder_HeaderCellToggleStateChanged(object sender, GridViewHeaderCellEventArgs e)
        {
            if (Convert.ToBoolean(dgvPR.CurrentRow.Cells["IsAuditApproved"].Value))
            {
                foreach (GridViewDataRowInfo row in dgvPR.Rows)
                {
                    var value = Convert.ToBoolean(row.Cells["IsAuditApproved"].Value);
                    if (value)
                    {
                        row.Cells["IsAuditApproved"].Value = !(bool)row.Cells["IsAuditApproved"].Value;
                    }
                }
            }else if (Convert.ToBoolean(dgvPR.CurrentRow.Cells["IsAuditRejected"].Value))
            {
                foreach (GridViewDataRowInfo row in dgvPR.Rows)
                {
                    var value = Convert.ToBoolean(row.Cells["IsAuditRejected"].Value);
                    if (value)
                    {
                        row.Cells["IsAuditRejected"].Value = !(bool)row.Cells["IsAuditRejected"].Value;
                    }
                }
            }

        }

        private void dgvWorkOrder_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                //Helper.CustomMessage(dgvPR.Rows[e.RowIndex].Cells["WorkScope"].Value.ToString(), "Job Order Work Scope", RadMessageIcon.Info);
                
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }

        private void dgvPR_CellMouseMove(object sender, MouseEventArgs e)
        {
            dgvPR.EndEdit();
        }
    }
}
