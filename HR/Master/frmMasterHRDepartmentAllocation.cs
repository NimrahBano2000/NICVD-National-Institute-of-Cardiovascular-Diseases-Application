using HRMS;
using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Telerik.WinControls;
using Telerik.WinControls.Extensions;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterHRDepartmentAllocation : FormExtention
    {
        int _menuID = Utilities.UserMenu.HRDepartmentAllocation;
        int employeeID;
        private SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private RosterAllocationDB allocationDb = new RosterAllocationDB();
        private DepartmentAllocated departmentAllocated;
        private DepartmentDB _deptDb = new DepartmentDB();
        public static bool IsLoaded = false;
        private List<string> itemList = new List<string>();
      
        

        public frmMasterHRDepartmentAllocation()
        {
            InitializeComponent();
        }
        public frmMasterHRDepartmentAllocation(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterHRDepartmentAllocation_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            LoadAllDepartments();
        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        
        //public override void ClearControls()
        //{
            // employeeID = 0;
            // txtEmployeeName.Text = string.Empty;
            // txtEmployeeName.Focus();
            // dgvMappedDepartments.DataSource = null;
            
        //}


        private void frmMasterHRDepartmentAllocation_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            employeeID = 0;
            btnSave.Enabled = false;
            txtEmployeeName.Text = string.Empty;
            txtEmployeeName.Focus();
            dgvSelectedItems.DataSource = null;
            dgvSelectedItems.Rows.Clear();
            itemList.Clear();
        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvSelectedItems.Rows.Count == 0)
            {
                Helper.CustomMessage("Department is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else
            {
                try
                {

                departmentAllocated = new DepartmentAllocated();
                departmentAllocated.EmployeeId = employeeID;
                allocationDb.DeleteDepartmentAllocated(departmentAllocated.EmployeeId);
                foreach (GridViewRowInfo dgve in dgvSelectedItems.Rows)
                {
                    
                    departmentAllocated.DepartmentId = Convert.ToInt32(dgve.Cells["DepartmentID"].Value);
                    allocationDb.InsertDepartmentAllocated(departmentAllocated);

                }
                
                Helper.SaveMessage("Department Allocated");
                btnClear_Click(null,null);
                }
                catch (Exception ex)
                {
                    Helper.ErrorMessage(ex);
                }


            }

        }
        
        private void LoadAllDepartments()
        {
            DataTable dt = _deptDb.GetAllDepartments(isActive:true);
            dgvMasterDepartment.AutoGenerateColumns = false;
            dgvMasterDepartment.DataSource = dt;

        }

        private void dtMasterDepartment_CellContentClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                var row = dgvSelectedItems.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);
                string deptID = dgvMasterDepartment.Rows[e.RowIndex].Cells["DepartmentID"].Value.ToString();

                if (!itemList.Contains(deptID))
                {
                    rowInfo.Cells[0].Value = deptID;
                    rowInfo.Cells[1].Value = dgvMasterDepartment.Rows[e.RowIndex].Cells["DeptName"].Value.ToString();
                
                    var index = dgvSelectedItems.Rows.IndexOf(row);
                    dgvSelectedItems.Rows.Insert(index + 1, rowInfo);
                    itemList.Add(deptID);
                }
            }
            
            
        }

        private bool GetMappedDepartmentAgainstUser(int empid)
        {
            DataTable table = allocationDb.GetAllDepartmentAllocated(empID: empid, isActive:true );
            if (table.Rows.Count > 0)
            {
                //DataRow allocatedRow = table.Rows[0];
                foreach (DataRow allocatedRow in table.Rows)
                {
                    var row = dgvSelectedItems.CurrentRow;
                    var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);

                
                    rowInfo.Cells[0].Value = allocatedRow["DepartmentId"];
                    rowInfo.Cells[1].Value = allocatedRow["DepartmentName"];
                    var index = dgvSelectedItems.Rows.IndexOf(row);
                    dgvSelectedItems.Rows.Insert(index + 1, rowInfo);
                    itemList.Add(rowInfo.Cells[0].Value.ToString());

                }
                
                //dgvSelectedItems.DataSource = table;
                return true;
            }

            return false;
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
                    GetMappedDepartmentAgainstUser(employeeID);
                    

                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        
        }

        private void txtEmployeeName_TextChanged(object sender, EventArgs e)
        {
            if (txtEmployeeName.Text == string.Empty)
            {
                btnSave.Enabled = false;
            }
        }

        private void dgvSelectedItems_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                var row = dgvSelectedItems.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);
                string deptID = dgvSelectedItems.Rows[e.RowIndex].Cells["DepartmentID"].Value.ToString();

                var index = dgvSelectedItems.Rows.IndexOf(row);
                dgvSelectedItems.Rows.RemoveAt(index);
                itemList.Remove(deptID);
            }

        }
    }
}
