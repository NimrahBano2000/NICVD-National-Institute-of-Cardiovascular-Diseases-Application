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
    public partial class frmBasicSalary :FormExtention
    {
        int _menuID = 1;//Utilities.UserMenu.BasicSalary;
        public static bool IsLoaded = false;
        private bool salaryUpdate = false;
        private BasicSalaryDB salaryDB = new BasicSalaryDB();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private BasicSalary salary;
        private int employeeID = 0;
        
        

        public frmBasicSalary()
        {
            InitializeComponent();
        }
        public frmBasicSalary(int menuID)
        {
            InitializeComponent();
        }

        private void frmBasicSalary_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            dtEffectedDate.Value = DateTime.Now;
            //dtExpiryDate.Value = DateTime.Now;
            BindCombos();
            
        }

        public override void BindCombos()
        {
            
        }

        private void LoadSalaryData(int empid)
        {
            DataTable dataTable = salaryDB.GetAllPayroll_BasicSalary(employeeID:empid);
            dgvSalayData.DataSource = dataTable;
        }

        private void frmBasicSalary_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            btnSave.Enabled = true;
            txtEmployeeName.Text = "";
            txtSalary.Text = "0";
            dgvSalayData.DataSource = null;
            dgvSalayData.Rows.Clear();
            dtEffectedDate.Value = DateTime.Now;
           // dtExpiryDate.Value = DateTime.Now;
            employeeID = 0;
            salaryUpdate = false;
        }

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtSalary.Text == "0" || txtEmployeeName.Text ==string.Empty)
            {
                Helper.CustomMessage("Employee or Salary is not selected!","Blank",RadMessageIcon.Exclamation);
            }
            else
            {
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                        m_objUser.BranchID))
                {
                    salary = new BasicSalary();
                    salary.EmployeeId = employeeID;
                    salary.BaseSalary = Convert.ToInt32(txtSalary.Text);
                    salary.EffectedDate = dtEffectedDate.Value;
                    //salary.ExpiryDate = dtExpiryDate.Value;
                
                    if (salaryUpdate)
                    {
                        // salaryDB.UpdatePayroll_BasicSalary(salary);
                        // Helper.UpdateMessage("Salary");
                    }
                    else
                    {
                        DataTable duplicate = salaryDB.GetAllPayroll_BasicSalary(employeeID:salary.EmployeeId, basicSalary:salary.BaseSalary);
                        if (duplicate.Rows.Count>0)
                        {
                            Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                        }
                        else
                        {
                            salaryDB.InsertPayroll_BasicSalary(salary);
                            Helper.SaveMessage("Salary");
                        }
                    }
                    LoadSalaryData(salary.EmployeeId);
                }

                
            }

            
        }


        private void dgvSalaryData_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                employeeID =  Convert.ToInt32(dgvSalayData.Rows[e.RowIndex].Cells["EmployeeID"].Value);
                txtEmployeeName.Text = dgvSalayData.Rows[e.RowIndex].Cells["EmployeeName"].Value.ToString();
                txtSalary.Text = dgvSalayData.Rows[e.RowIndex].Cells["BasicSalary"].Value.ToString();
                dtEffectedDate.Value = Convert.ToDateTime( dgvSalayData.Rows[e.RowIndex].Cells["EffectedDate"].Value);;
                //dtExpiryDate.Value = Convert.ToDateTime(dgvSalayData.Rows[e.RowIndex].Cells["ExpiryDate"].Value);;
                btnSave.Enabled = false;
                salaryUpdate = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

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
