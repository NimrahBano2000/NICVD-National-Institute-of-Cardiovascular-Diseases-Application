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
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterDepartment : FormExtention
    {
        int deptID;
        public static bool IsLoaded = false;
        Department _department = null;
        DepartmentDB DepartmentDB = new DepartmentDB();
        bool departmentUpdate = false;
        bool isDeptActive;



        public frmMasterDepartment()
        {
            InitializeComponent();
        }
        public frmMasterDepartment(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterDepartment_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            LoadAllDepartments();
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void frmMasterDepartment_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            txtDept.Text = "";
            txtDeptCode.Text = "";
            txtDept.Focus();
            departmentUpdate = false;
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtDept.Text == "")
            {
                Helper.CustomMessage("Department is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else
            {
                _department = new Department();
                MapDepartmentData(_department);

                DataTable duplicate = DepartmentDB.GetAllDepartments(departmentName: txtDept.Text);
                if (duplicate.Rows.Count > 0)
                {
                    if (duplicate.Rows[0]["DepartmentId"].ToString() != _department.DepartmentID.ToString())
                    {
                        Helper.CustomMessage("Department with defined name already Exists!", "Duplicate Record", RadMessageIcon.Exclamation);
                        return;
                    }
                }
                if (string.IsNullOrWhiteSpace(txtDeptCode.Text) == false)
                {
                    duplicate = DepartmentDB.GetAllDepartments(code: txtDeptCode.Text);
                    if (duplicate.Rows.Count > 0)
                    {
                        if (duplicate.Rows[0]["DepartmentId"].ToString() != _department.DepartmentID.ToString())
                        {
                            Helper.CustomMessage("Department with defined code already Exists!", "Duplicate Record", RadMessageIcon.Exclamation);
                            return;
                        }
                    }
                }

                if (departmentUpdate)
                {
                    DepartmentDB.UpdateDepartment(_department);
                    Helper.UpdateMessage("Department");
                }
                else
                {
                    DepartmentDB.InsertDepartment(_department);
                    Helper.SaveMessage("Department");                    
                }

                LoadAllDepartments();
                txtDeptCode.Text = "";
                //checkDeptActive.Checked = false;

                btnSave.Text = "Save";
                txtDept.Text = "";
                txtDept.Focus();
                departmentUpdate = false;

            }

        }

        private void LoadAllDepartments()
        {
            DataTable dt = DepartmentDB.GetAllDepartments();
            dgvMasterDepartment.AutoGenerateColumns = false;
            dgvMasterDepartment.DataSource = dt;

        }

        private void MapDepartmentData(Department dept)
        {
            dept.DepartmentID = deptID;
            dept.Code = txtDeptCode.Text;
            dept.DepartmentName = txtDept.Text;
        }

        private void dtMasterDepartment_CellContentClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (dgvMasterDepartment.Columns[e.ColumnIndex].Name == "IsActive")
            {
                isDeptActive = false;
                try
                {
                    _department = new Department();

                    deptID = Convert.ToInt32(dgvMasterDepartment.Rows[e.RowIndex].Cells[0].Value);
                    isDeptActive = Convert.ToBoolean(dgvMasterDepartment.Rows[e.RowIndex].Cells[3].Value);
                    DataTable table = new HRMS.EmployeeDB().GetAllEmployee(departmentID: deptID);

                    MapDepartmentData(_department);

                    if (table.Rows.Count == 0)
                    {
                        if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Department", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            DepartmentDB.ToggleDepartmentStatus(_department, !isDeptActive);
                            LoadAllDepartments();
                        }
                        else
                        {
                            dgvMasterDepartment.Rows[e.RowIndex].Cells["IsActive"].Value = !isDeptActive;
                        }
                    }
                    else
                    {
                        dgvMasterDepartment.Rows[e.RowIndex].Cells["IsActive"].Value = !isDeptActive;
                        Helper.CustomMessage("Cannot Mark this Department InActive\nEmployee Exist under this Department", "Department In Use", RadMessageIcon.Exclamation);

                    }
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void dgvDivisons_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                deptID = Convert.ToInt32(dgvMasterDepartment.Rows[e.RowIndex].Cells[0].Value);
                txtDept.Text = dgvMasterDepartment.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDeptCode.Text = dgvMasterDepartment.Rows[e.RowIndex].Cells[2].Value.ToString();
                //checkDeptActive.Checked = Convert.ToBoolean(dgvMasterDepartment.Rows[e.RowIndex].Cells[3].Value);

                btnSave.Text = "Update";
                departmentUpdate = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
