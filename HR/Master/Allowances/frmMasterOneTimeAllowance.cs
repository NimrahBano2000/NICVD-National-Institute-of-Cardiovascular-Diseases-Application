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
    public partial class frmMasterOneTimeAllowance : FormExtention
    {
        public static bool IsLoaded = false;
        int _menuID = 0;
        int allowanceID;
        private DataTable allowanceTable = new DataTable();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        OneTimeAllowances _allowance = new OneTimeAllowances();
        OneTimeAllowancesDB allowanceDB = new OneTimeAllowancesDB();
        bool companyUpdate = false;
        bool isGradeActive;
        List<string> existingValues = new List<string>();
        DateTime _lastPayrollDate = DateTime.MinValue;
        AllowanceMasterDB allowanceMasterDB = new AllowanceMasterDB();


        public frmMasterOneTimeAllowance()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }
        public frmMasterOneTimeAllowance(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }

        private void frmMasterAdHocAllowance_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();

            dtFrom.Value = DateTime.Now.Date;
            dtTo.Value = DateTime.Now.Date;
            LoadAllowanceData();
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ClearControls();

            _lastPayrollDate = allowanceMasterDB.GetLastPayrollDate();
        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbAllowType, 302, m_objUser.BranchID, "1", 1);

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterAdHocAllowance_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {


            companyUpdate = false;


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

        private void Save()
        {

            if (txtEmpID.Text == "")
            {
                Helper.CustomMessage("Employee is not selected!", "Blank", RadMessageIcon.Exclamation);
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

                _allowance.EmployeeId = Convert.ToInt32(txtEmpID.Text);
                _allowance.AllowanceId = Convert.ToInt32(cmbAllowType.SelectedValue);
                _allowance.Value = Convert.ToDecimal(txtValue.Text);
                _allowance.IsPercentage = chkPercentage.Checked;
                _allowance.isCalulatedOnGross = chkIsGross.Checked;
                _allowance.AffectedDate = dtAffectedDate.Value;

                if (bUpdateMode)
                {
                    _allowance.Id = allowanceID;
                    Helper.CustomMessage(allowanceDB.UpdateOneTimeAllowances(_allowance), "Update Allowance", RadMessageIcon.Info, MessageBoxButtons.OK);
                }
                else
                {
                    Helper.CustomMessage(allowanceDB.InsertOneTimeAllowances(_allowance), "Add Allowance", RadMessageIcon.Info, MessageBoxButtons.OK);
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

                allowanceTable = allowanceDB.GetAllOneTimeAllowances();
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

        public override void ClearControls()
        {
            bUpdateMode = false;
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ClearControl();
            LoadAllowanceData();

        }

        private void ClearControl()
        {
            txtEmpID.Text = string.Empty;
            cmbAllowType.SelectedValue = null;
            txtValue.Text = string.Empty;
            chkPercentage.Checked = false;
            chkIsGross.Checked = false;
            dtAffectedDate.Value = DateTime.Now;
            allowanceID = 0;
            dgvAllowances.DataSource = allowanceTable;
            dtAffectedDate.ReadOnly = false;
            
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;


            dtAffectedDate.MinDate = _lastPayrollDate.AddDays(1);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                objSecManagerDB.UpdateLov(93, $" where isactive=1");
                objRecordSearch.ShowDialog();
                //ClearControls();

                if (objRecordSearch.ReturnColumn != string.Empty)
                {

                    txtEmpID.Text = objRecordSearch.ReturnColumn;

                }
                else
                {
                    ClearControls();
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                //Helper.AllowanceFilter(dtFrom.Value.Date, dtTo.Value.Date.AddDays(1).AddTicks(-1), allowanceTable, dgvAllowances);
                allowanceTable = allowanceDB.GetAllOneTimeAllowances(fromDate: dtFrom.Value.Date, toDate: dtTo.Value.Date);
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

        private void dgvAllowances_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {

                    // reset Date min values to Affected date
                    dtAffectedDate.MinDate = Convert.ToDateTime(dgvAllowances.Rows[e.RowIndex].Cells["AffectedDate"].Value);


                    txtEmpID.Text = dgvAllowances.Rows[e.RowIndex].Cells["EmployeeId"].Value.ToString();
                    cmbAllowType.SelectedValue = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["AllowanceId"].Value);
                    txtValue.Text = dgvAllowances.Rows[e.RowIndex].Cells["Value"].Value.ToString();
                    chkPercentage.Checked = Convert.ToBoolean(dgvAllowances.Rows[e.RowIndex].Cells["IsPercentage"].Value);
                    chkIsGross.Checked = Convert.ToBoolean(dgvAllowances.Rows[e.RowIndex].Cells["IsCalulatedOnGross"].Value);
                    dtAffectedDate.Value = Convert.ToDateTime(dgvAllowances.Rows[e.RowIndex].Cells["AffectedDate"].Value);

                    allowanceID = Convert.ToInt32(dgvAllowances.Rows[e.RowIndex].Cells["id"].Value);

                    //cmbAllowType.Text = dgvAllowances.Rows[e.RowIndex].Cells["AllowanceName"].Value.ToString();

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

        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
            var startDate = dtFrom.Value;
            var endDate = dtTo.Value;

            if (startDate > endDate)
            {
                dtFrom.Value = dtTo.Value;
            }

        }

        private void dtTo_ValueChanged(object sender, EventArgs e)
        {

            var startDate = dtFrom.Value;
            var endDate = dtTo.Value;

            if (endDate < startDate)
            {
                dtTo.Value = dtFrom.Value;
            }
        }
    }
}
