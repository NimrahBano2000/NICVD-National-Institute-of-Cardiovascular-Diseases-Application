using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;

namespace Payroll
{
    public partial class frmStopSalary :FormExtention
    {
        int _menuID = 2;//Utilities.UserMenu.StopSalary;
        public static bool IsLoaded = false;
        private bool salaryUpdate = false;
        private StopSalaryDB salaryDB = new StopSalaryDB();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private StopSalary salary;
        private int employeeID = 0;
        
        

        public frmStopSalary()
        {
            InitializeComponent();
        }
        public frmStopSalary(int menuID)
        {
            InitializeComponent();
        }

        private void frmStopSalary_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            for (int i = DateTime.Now.Year + 1; i >= DateTime.Now.Year; i--)
            {
                cbYear.Items.Add(i.ToString());
            }

            cbYear.Text = DateTime.Now.Year.ToString() ;
            cmbMonth.SelectedValue = DateTime.Now.Month;
            
        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbMonth, 304,m_objUser.BranchID );
        }

        private void LoadSalaryData(int empid)
        {
            DataTable dataTable = salaryDB.GetAllPayroll_StopSalary(employeeID:empid);
            dgvSalayData.DataSource = dataTable;
        }

        private void frmStopSalary_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            btnSave.Enabled = true;
            txtEmployeeName.Text = "";
            cbYear.Text = DateTime.Now.Year.ToString();
            cmbMonth.SelectedValue = DateTime.Now.Month;
            dgvSalayData.DataSource = null;
            dgvSalayData.Rows.Clear();
            txtReason.Text = string.Empty;
           // dtExpiryDate.Value = DateTime.Now;
            employeeID = 0;
            salaryUpdate = false;
        }

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if ( txtEmployeeName.Text ==string.Empty)
                {
                    Helper.CustomMessage("Employee is not selected!","Blank",RadMessageIcon.Exclamation);
                }
                else
                {
                    if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                            m_objUser.BranchID))
                    {
                        salary = new StopSalary();
                        salary.EmployeeId = employeeID;
                        salary.Month = Convert.ToInt32(cmbMonth.SelectedValue);
                        salary.Year = Convert.ToInt32(cbYear.Text);
                        salary.Reason = txtReason.Text;
                
                
                        if (salaryUpdate)
                        {
                            // salaryDB.UpdatePayroll_BasicSalary(salary);
                            // Helper.UpdateMessage("Salary");
                        }
                        else
                        {
                            DataTable duplicate = salaryDB.GetAllPayroll_StopSalary(employeeID:salary.EmployeeId, month:salary.Month,year:salary.Year);
                            if (duplicate.Rows.Count>0)
                            {
                                Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                            }
                            else
                            {
                                salaryDB.InsertPayroll_StopSalary(salary);
                                Helper.SaveMessage("Salary Stopped");
                            }
                        }
                        LoadSalaryData(salary.EmployeeId);
                    }

                }
            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }
            

        }


        // private void dgvSalaryData_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        // {
        //     try
        //     {
        //         employeeID =  Convert.ToInt32(dgvSalayData.Rows[e.RowIndex].Cells["EmployeeID"].Value);
        //         txtEmployeeName.Text = dgvSalayData.Rows[e.RowIndex].Cells["EmployeeName"].Value.ToString();
        //         txtSalary.Text = dgvSalayData.Rows[e.RowIndex].Cells["BasicSalary"].Value.ToString();
        //         dtEffectedDate.Value = Convert.ToDateTime( dgvSalayData.Rows[e.RowIndex].Cells["EffectedDate"].Value);;
        //         //dtExpiryDate.Value = Convert.ToDateTime(dgvSalayData.Rows[e.RowIndex].Cells["ExpiryDate"].Value);;
        //         btnSave.Enabled = false;
        //         salaryUpdate = true;
        //
        //     }
        //     catch (Exception ex)
        //     {
        //         MessageBox.Show(ex.Message);
        //     }
        // }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                objSecManagerDB.UpdateLov(93,$" where isactive=1");
                objRecordSearch.ShowDialog();
                btnClear_Click(null,null);
                
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    employeeID = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    txtEmployeeName.Text = objRecordSearch.ReturnColumn2;
                    LoadSalaryData(employeeID);
                    

                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }

        }
    }
}
