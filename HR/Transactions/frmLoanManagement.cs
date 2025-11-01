using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Telerik.WinControls.VirtualKeyboard;
using Utilities;

namespace HRMS
{
    public partial class frmLoanManagement : FormExtention
    {
        public static bool IsLoaded = false;
        int _menuID = Utilities.UserMenu.LoanManagement;
        int allowedPF = 0;
        private int total = 0;
        int _loanID;
        DataTable PFMasterInfo = new DataTable();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        Loan _loan = new Loan();
        LoanDB loanDB = new LoanDB();
        LoanDetailDB loanDetailDB = new LoanDetailDB();



        public frmLoanManagement()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }
        public frmLoanManagement(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }

        private void frmMasterAdHocAllowance_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            dtLoanDate.Value = DateTime.Now.Date;
            dtLoanDate.MinDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            ClearControls();

        }

        public override void BindCombos()
        {
            //  Helper.TelerikFillCombo(1, cmbDesignation, 123, m_objUser.BranchID,"1",1);

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterAdHocAllowance_FormClosed(object sender, FormClosedEventArgs e)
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

        private void Save()
        {
            var errMsg = "";
            if (txtEmpID.Text == "")
            {
                errMsg += "Employee not selected, ";
            }
            if (txtLoanAmount.Text == "" || Convert.ToInt32(txtLoanAmount.Text) <= 0)
            {
                errMsg += "Invalid Loan Amount, ";
            }
            if (dgvLoanShedule.RowCount <= 0)
            {
                errMsg += "Schedule not entered, ";
            }


            if (errMsg != "")
            {
                Helper.CustomMessage($"{errMsg}, Please Check", "Warning", RadMessageIcon.Error);
                return;
            }

            dgvLoanShedule_RowValidated(null, null);

            if (Convert.ToInt32(txtPaidAmount.Text) >= Convert.ToInt32(txtLoanAmount.Text))
            {
                Helper.CustomMessage($"Loan Amount already Paid!", "Warning", RadMessageIcon.Error);
                return;
            }


            if (txtEmpID.Text == "")
            {
                Helper.CustomMessage("Employee is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else if (txtLoanAmount.Text == "" || Convert.ToInt32(txtLoanAmount.Text) <= 0)
            {
                Helper.CustomMessage("Invalid Loan Amount!", "Blank", RadMessageIcon.Exclamation);
            }
            else
            {

                _loan.EmployeeID = Convert.ToInt32(txtEmpID.Text);
                _loan.LoanName = txtLoanName.Text;
                _loan.LoanDate = dtLoanDate.Value;
                _loan.Amount = Convert.ToInt32(txtLoanAmount.Text);
                _loan.Installment = Convert.ToInt32(txtNoInstallments.Text);
                _loan.Balance = Convert.ToInt32(txtBalanceAmount.Text);
                _loan.Remarks = txtRemarks.Text;
                DataTable dt = Helper.ExportGridViewToTable(dgvLoanShedule);

                if (total < Convert.ToInt32(txtLoanAmount.Text))
                {
                    Helper.CustomMessage("Total Scheduled Loan Amount is less than the Loan Amount", "Mismatched Amount", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                }
                else if (total > Convert.ToInt32(txtLoanAmount.Text))
                {
                    Helper.CustomMessage("Total Scheduled Loan Amount is greater than the Loan Amount", "Mismatched Amount", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                }
                else
                {
                    if (bUpdateMode)
                    {
                        if (loanDB.UpdateLoan(_loan, dt))
                        {
                            Helper.CustomMessage("Loan Updated successfully", "Update Loan", RadMessageIcon.Info, MessageBoxButtons.OK);
                            ClearControls();
                        }
                        else
                        {
                            Helper.CustomMessage("Error Updating Loan", "Loan Management", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                        }
                    }
                    else
                    {
                        if (loanDB.InsertLoan(_loan, dt))
                        {
                            Helper.CustomMessage($"Loan against Employee: {txtEmpID.Text} saved Successfully", "Loan Management", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                            ClearControls();
                        }
                        else
                        {
                            Helper.CustomMessage("Error Saving Loan", "Loan Management", RadMessageIcon.Exclamation, MessageBoxButtons.OK);
                        }
                    }
                }
            }
        }
        #endregion

        private void LoadLoanData(int loanId)
        {
            try
            {

                DataTable dataTable = loanDetailDB.GetAllLoanDetail(loanId: loanId);
                if (dataTable.Rows.Count > 0)
                {
                    dgvLoanShedule.DataSource = dataTable;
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

            ClearControl();
        }

        private void ClearControl()
        {
            txtEmpID.Text = string.Empty;
            txtEmployeeName.Text = string.Empty;
            txtPFAllowed.Text = "0";
            txtPFEarned.Text = "0";
            txtBalanceAmount.Text = "0";
            txtPaidAmount.Text = "0";
            txtTotalAmount.Text = "0";
            txtDesignation.Text = string.Empty;
            txtNoInstallments.Text = "0";
            txtLoanName.Text = string.Empty;
            txtLoanAmount.Text = "0";
            txtInstallment.Text = "0";
            txtInstallment.ReadOnly = false;
            txtRemarks.Text = string.Empty;
            dtLoanDate.Value = DateTime.Now;
            dgvLoanShedule.DataSource = null;
            txtLoanAmount.Enabled = true;
            txtNoInstallments.Enabled = true;
            btnGenerate.Enabled = true;
            txtBalanceAmount.ReadOnly = true;
            txtPaidAmount.ReadOnly = true;
            txtPaidAmount.ReadOnly = true;

            _loanID = 0;
            allowedPF = 0;

            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Visible = false;


            dtLoanDate.ReadOnly = false;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                objRecordSearch.Filter = " where balance > 0 ";

                objRecordSearch.ShowDialog();
                ClearControls();

                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    PFMasterInfo = loanDB.GetAllowedPFDetails(objRecordSearch.ReturnColumn);
                    if (PFMasterInfo.Rows.Count > 0)
                    {
                        DataRow row = PFMasterInfo.Rows[0];
                        var accumulatedPF = Convert.ToInt32(row["AccumulatedPF"]);
                        txtPFAllowed.Text = (accumulatedPF * Convert.ToInt32(row["AllowedPercentage"]) / 100).ToString();
                        txtPFEarned.Text = accumulatedPF.ToString();

                        if (Convert.ToInt32(row["Balance"]) > 0)
                        {
                            Helper.CustomMessage($"Previous Loan is not yet fully paid for Employee: {txtEmpID.Text} ", "Unpaid Loan", RadMessageIcon.Info, MessageBoxButtons.OK);
                            ucToolBar2.btnSave.Enabled = false;
                            ClearControls();
                            return;
                        }
                    }




                    txtEmpID.Text = objRecordSearch.ReturnColumn;
                    txtEmployeeName.Text = objRecordSearch.ReturnColumn2;
                    txtDesignation.Text = objRecordSearch.ReturnColumn3;


                    txtLoanName.Text = $"{txtEmpID.Text}-{dtLoanDate.Value.Month}/{dtLoanDate.Value.Year}";





                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(137);

                objRecordSearch.ShowDialog();
                ClearControls();
                dtLoanDate.ReadOnly = true;

                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    _loanID = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    _loan = loanDB.GetLoan(_loanID);
                    PFMasterInfo = loanDB.GetAllowedPFDetails(_loan.EmployeeID);
                    DataRow row = PFMasterInfo.Rows[0];
                    var accumulatedPF = Convert.ToInt32(row["AccumulatedPF"]);

                    txtEmpID.Text = _loan.EmployeeID.ToString();
                    txtEmployeeName.Text = row["EmployeeName"].ToString();
                    txtDesignation.Text = row["Designation"].ToString();
                    txtPFAllowed.Text = (accumulatedPF * Convert.ToInt32(row["AllowedPercentage"]) / 100).ToString();
                    txtPFEarned.Text = accumulatedPF.ToString(); ;
                    txtLoanName.Text = _loan.LoanName;
                    dtLoanDate.Value = _loan.LoanDate;
                    txtLoanAmount.Enabled = false;
                    txtLoanAmount.Text = _loan.Amount.ToString();
                    txtNoInstallments.Enabled = false;
                    txtNoInstallments.Text = _loan.Installment.ToString();
                    txtBalanceAmount.Text = _loan.Balance.ToString();
                    txtRemarks.Text = _loan.Remarks;
                    btnGenerate.Enabled = false;
                    txtInstallment.ReadOnly = true;

                    LoadLoanData(_loanID);

                    ucToolBar2.btnSave.Enabled = true;
                    ucToolBar2.btnSavenClose.Enabled = false;

                    dgvLoanShedule_RowValidated(null, null);

                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (txtLoanAmount.Text == "0" || txtLoanAmount.Text.All(char.IsDigit) == false)
            {
                MessageBox.Show("Please enter a valid loan Amount.");
                return;
            }

            if (txtNoInstallments.Text == "0" || txtNoInstallments.Text.All(char.IsDigit) == false)
            {
                MessageBox.Show("Please enter valid No. of Installments");
                return;
            }

            try

            {
                if (int.TryParse(txtNoInstallments.Text, out int rowCount))
                {
                    GenerateDataTable(rowCount);
                }
                else
                {
                    MessageBox.Show("Please enter a valid number of installments.");
                }

            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }

        private void GenerateDataTable(int rowCount)
        {

            DataTable dataTable = new DataTable();

            // Add columns to the DataTable
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Amount");
            dataTable.Columns.Add("Month");
            dataTable.Columns.Add("Year");
            dataTable.Columns.Add("IsDeducted");


            for (int i = 0; i < rowCount; i++)
            {

                DataRow row = dataTable.NewRow();
                var dt = dtLoanDate.Value;

                // Populate row data 
                row["id"] = i;
                row["Amount"] = Convert.ToDecimal(txtInstallment.Text);
                row["Month"] = dt.AddMonths(i).Month;
                row["Year"] = dt.AddMonths(i).Year;
                row["IsDeducted"] = false;

                dataTable.Rows.Add(row);
            }

            dgvLoanShedule.DataSource = dataTable;
            dgvLoanShedule_RowValidated(null, null);
        }

        private void txtNoInstallments_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtNoInstallments.Text != "0" && txtLoanAmount.Text != "0")
                {
                    var Installments = Convert.ToDecimal(txtNoInstallments.Text);
                    var Amount = Convert.ToDecimal(txtLoanAmount.Text);
                    if (Amount > allowedPF)
                    {
                        Helper.CustomMessage($"Maximum Amount of Loan Employee: {txtEmpID.Text} can take is Rs. {allowedPF}", "Amount not Allowed", RadMessageIcon.Info, MessageBoxButtons.OK);
                        txtLoanAmount.Text = allowedPF.ToString();
                    }
                    else
                    {
                        txtInstallment.Text = Math.Round(Amount / Installments, 2).ToString();
                    }


                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void dgvLoanShedule_CellValueChanged(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            //try
            //{
            //    var paid = dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
            //        .Where(w => Convert.ToBoolean(w.Cells["IsDeducted"].Value) == true).Sum(t => Convert.ToInt32(t.Cells["Amount"].Value));

            //    var balance = dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
            //        .Where(w => Convert.ToBoolean(w.Cells["IsDeducted"].Value) == false).Sum(t => Convert.ToInt32(t.Cells["Amount"].Value));

            //    //total = dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
            //    //    .Sum(t => Convert.ToInt32(t.Cells["Amount"].Value));

            //    total = paid + balance;
                        
            //    txtBalanceAmount.Text = balance.ToString(); // In order to format as currency);
            //    txtPaidAmount.Text = paid.ToString(); // In order to format as currency);
            //    txtTotalAmount.Text = total.ToString(); // In order to format as currency);

            //}
            //catch (Exception ex)
            //{
            //    Helper.ErrorMessage(ex);
            //}
        }

        private void txtPFAllowed_TextChanged(object sender, EventArgs e)
        {
            if (txtPFAllowed.Text != "0")
            {
                allowedPF = Convert.ToInt32(txtPFAllowed.Text);
            }
        }

        private void dgvLoanShedule_UserAddedRow(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int currentRowIndex = e.Row.Index;

                GridViewRowInfo previousRow = dgvLoanShedule.Rows[currentRowIndex - 1];
                var newMonth = Convert.ToInt32(previousRow.Cells[2].Value) + 1;

                if (newMonth <= 12)
                {
                    e.Row.Cells[2].Value = newMonth;
                    e.Row.Cells[3].Value = previousRow.Cells[3].Value;
                }
                else
                {
                    var addedMonth = newMonth - 12;
                    e.Row.Cells[2].Value = addedMonth;
                    e.Row.Cells[3].Value = Convert.ToInt32(previousRow.Cells[3].Value) + 1;
                }

                e.Row.Cells[4].Value = false;

                dgvLoanShedule_RowValidated(null, null);

            }
            catch
            {

            }


        }

        private void dgvLoanShedule_CellBeginEdit(object sender, GridViewCellCancelEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    if (Convert.ToBoolean(dgvLoanShedule.Rows[e.RowIndex].Cells["Isdeducted"].Value))
                    {
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception)
            {


            }
        }

        private void dgvLoanShedule_UserDeletedRow(object sender, GridViewRowEventArgs e)
        {
            dgvLoanShedule_RowValidated(null, null);

        }

        private void dgvLoanShedule_UserDeletingRow(object sender, GridViewRowCancelEventArgs e)
        {
            try
            {
                if (Convert.ToInt32(dgvLoanShedule.SelectedRows.FirstOrDefault().Cells["id"].Value) > 0)
                {
                    e.Cancel = true;
                }
            }
            catch (Exception)
            {

            }
        }

        private void dgvLoanShedule_RowValidated(object sender, RowValidatedEventArgs e)
        {
            try
            {
                var paid = Math.Round(dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
                    .Where(w => Convert.ToBoolean(w.Cells["IsDeducted"].Value) == true).Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)));

                var balance = Math.Round(dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
                    .Where(w => Convert.ToBoolean(w.Cells["IsDeducted"].Value) == false).Sum(t => Convert.ToDecimal(t.Cells["Amount"].Value)), 0);

                //total = dgvLoanShedule.Rows.Cast<GridViewDataRowInfo>()
                //    .Sum(t => Convert.ToInt32(t.Cells["Amount"].Value));

                total = (int)Math.Round(paid + balance,0);
                        
                txtBalanceAmount.Text = balance.ToString(); // In order to format as currency);
                txtPaidAmount.Text = paid.ToString(); // In order to format as currency);
                txtTotalAmount.Text = total.ToString(); // In order to format as currency);

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void dgvLoanShedule_Validated(object sender, EventArgs e)
        {
            dgvLoanShedule_RowValidated(null, null);
        }

        private void dgvLoanShedule_Leave(object sender, EventArgs e)
        {
            dgvLoanShedule_RowValidated(null, null);
        }
    }
}
