using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterDesignationAllowance : FormExtention
    {

        int _menuID = 0;
        public static bool IsLoaded = false;
        int allowanceID = 0;
        private DataTable allowanceTable = new DataTable();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        AllowancesByDesignation _allowance = new AllowancesByDesignation();
        AllowancesByDesignationDB allowanceDB = new AllowancesByDesignationDB();
        DateTime _lastPayrollDate = DateTime.MinValue;
        AllowanceMasterDB allowanceMasterDB = new AllowanceMasterDB();

        public frmMasterDesignationAllowance()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }
        public frmMasterDesignationAllowance(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }

        private void frmMasterDesignationAllowance_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            LoadAllowanceData();
            dtAffectedDate.Value = DateTime.Now;
            dtExpiryDate.Value = DateTime.Now;
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ClearControls();

            _lastPayrollDate = allowanceMasterDB.GetLastPayrollDate();

        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbAllowType, 302, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbDepartment, 6, m_objUser.BranchID, null, 1);


        }

        #region UCToolBar_Event

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }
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

        public override void ClearControls()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            bUpdateMode = false;
            ClearControl();
            LoadAllowanceData();

        }

        private void ClearControl()
        {
            cmbDepartment.SelectedValue = 0;
            cmbDesignation.SelectedValue = 0;

            cmbAllowType.SelectedValue = 0;
            chkExpiryEnable.IsChecked = false;
            txtValue.Text = "0";
            chkPercentage.Checked = false;
            chkIsGross.Checked = false;
            dtAffectedDate.Value = DateTime.Now;
            dtExpiryDate.Value = DateTime.Now;
            allowanceID = 0;
            dgvAllowances.DataSource = allowanceTable;
            dtAffectedDate.ReadOnly = false;
            
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;


            dtAffectedDate.MinDate = _lastPayrollDate.AddDays(1);
            dtExpiryDate.MinDate = _lastPayrollDate.AddDays(1);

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

        private void Save()
        {
            if (chkExpiryEnable.Checked && dtExpiryDate.Value <= dtAffectedDate.Value)
            {
                Helper.CustomMessage("Expiry Date must be greater than Affected Date!", "Invalid Expiry Date", RadMessageIcon.Exclamation);
                return;
            }

            if (cmbDepartment.SelectedIndex <= 0)
            {
                Helper.CustomMessage("Department is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else if (cmbDesignation.SelectedIndex <= 0)
            {
                Helper.CustomMessage("Designation is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else if (cmbAllowType.SelectedIndex <= 0)
            {
                Helper.CustomMessage("Allowance is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else if (string.IsNullOrWhiteSpace(txtValue.Text) || Convert.ToDecimal(txtValue.Text) <= 0)
            {
                Helper.CustomMessage("Value is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else
            {
                _allowance.Id = allowanceID;
                _allowance.DesignationId = Convert.ToInt32(cmbDesignation.SelectedValue);
                _allowance.AllowanceId = Convert.ToInt32(cmbAllowType.SelectedValue);
                _allowance.Value = Convert.ToDecimal(txtValue.Text);
                _allowance.IsPercentage = chkPercentage.Checked;
                _allowance.isCalulatedOnGross = chkIsGross.Checked;
                _allowance.AffectedDate = dtAffectedDate.Value;
                if (chkExpiryEnable.Checked)
                {
                    _allowance.ExpirtyDate = dtExpiryDate.Value;
                }
                else
                {
                    _allowance.ExpirtyDate = null;
                }


                if (bUpdateMode)
                {
                    Helper.CustomMessage(allowanceDB.UpdateAllowancesByDesignation(_allowance), "Update Allowance", RadMessageIcon.Info, MessageBoxButtons.OK);
                }
                else
                {
                    Helper.CustomMessage(allowanceDB.InsertDesignationAllowance(_allowance), "Add Allowance", RadMessageIcon.Info, MessageBoxButtons.OK);
                }

                LoadAllowanceData();
                ClearControls();

            }
        }
        #endregion

        private void LoadAllowanceData()
        {
            try
            {

                allowanceTable = allowanceDB.GetAllAllowancesByDesignation();
                if (allowanceTable.Rows.Count > 0)
                {
                    dgvAllowances.DataSource = allowanceTable;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterDesignationAllowance_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }




        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & e.KeyChar != '.')
            {
                e.Handled = true;
            }

            base.OnKeyPress(e);

        }


        private void dgvAllowances_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {

                    // reset Date min values to Affected date
                    dtAffectedDate.MinDate = dtExpiryDate.MinDate = Convert.ToDateTime(dgvAllowances.Rows[e.RowIndex].Cells["AffectedDate"].Value);


                    cmbDepartment.SelectedValue = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["DepartmentId"].Value);
                    cmbDesignation.SelectedValue = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["DesignationId"].Value);
                    cmbAllowType.SelectedValue = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["AllowanceId"].Value);
                    txtValue.Text = dgvAllowances.Rows[e.RowIndex].Cells["Value"].Value.ToString();
                    chkPercentage.Checked = Convert.ToBoolean(dgvAllowances.Rows[e.RowIndex].Cells["IsPercentage"].Value);
                    chkIsGross.Checked = Convert.ToBoolean(dgvAllowances.Rows[e.RowIndex].Cells["IsCalulatedOnGross"].Value);
                    dtAffectedDate.Value = Convert.ToDateTime(dgvAllowances.Rows[e.RowIndex].Cells["AffectedDate"].Value);
                    if (dgvAllowances.Rows[e.RowIndex].Cells["ExpiryDate"].Value.ToString() != string.Empty)
                    {
                        dtExpiryDate.Value = Convert.ToDateTime(dgvAllowances.Rows[e.RowIndex].Cells["ExpiryDate"].Value);
                        chkExpiryEnable.Checked = true;
                    }
                    else
                    {
                        chkExpiryEnable.Checked = false;
                    }
                    allowanceID = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["id"].Value);

                    dtAffectedDate.ReadOnly = true;

                    bUpdateMode = true;
                    ucToolBar2.btnSave.Enabled = true;
                    ucToolBar2.btnSavenClose.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                //Helper.AllowanceFilter(dtFrom.Value.Date,dtTo.Value.Date.AddDays(1).AddTicks(-1),allowanceTable, dgvAllowances);
                allowanceTable = allowanceDB.GetAllAllowancesByDesignation(fromDate: dtFrom.Value.Date, toDate: dtTo.Value.Date);
                if (allowanceTable.Rows.Count > 0)
                {
                    dgvAllowances.DataSource = allowanceTable;
                }
                else
                {
                    dgvAllowances.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkPercentage_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (chkPercentage.Checked)
            {
                chkIsGross.Enabled = true;
            }
            else
            {
                chkIsGross.Enabled = false;
                chkIsGross.Checked = false;
            }
        }

        private void cmbDepartment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {
                if (cmbDepartment.SelectedIndex > 0)
                {
                    Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID, cmbDepartment.SelectedValue.ToString(), 1);
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void chkExpiryEnable_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (chkExpiryEnable.Checked)
            {
                dtExpiryDate.Enabled = true;
            }
            else
            {
                dtExpiryDate.Enabled = false;
            }
        }

        private void dtAffectedDate_ValueChanged(object sender, EventArgs e)
        {
            //if (chkExpiryEnable.IsChecked)
            //{
            //    var startDate = dtAffectedDate.Value;
            //    var endDate = dtExpiryDate.Value;

            //    if (startDate > endDate)
            //    {
            //        dtAffectedDate.Value = dtExpiryDate.Value;
            //    }
            //}
        }

        private void dtExpiryDate_ValueChanged(object sender, EventArgs e)
        {
            //if (chkExpiryEnable.IsChecked)
            //{
            //    var startDate = dtAffectedDate.Value;
            //    var endDate = dtExpiryDate.Value;

            //    if (endDate < startDate)
            //    {
            //        dtExpiryDate.Value = dtAffectedDate.Value;
            //    }
            //}
        }
    }
}
