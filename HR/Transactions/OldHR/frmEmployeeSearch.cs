using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmEmployeeSearch : MetroFramework.Forms.MetroForm
    {
        
        
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        int departmentID;
        public string getPinNumber = "0";
        public string getEmpName = "";
        public string getEmpDesignation = "";
        public string getEmpDept = "";
        private string deptname;
        public frmEmployeeSearch()
        {
            InitializeComponent();
        }

        private void populateDepartmentName()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetAllDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cbDepartment.Items.Add(reader["DepartmentName"].ToString().ToUpper());

                }
                conn.Close();
                
            }

        }

        private int GetDepartmentIDByName(string dept)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                if (conn.State == ConnectionState.Open)
                {
                    SqlCommand cmd = new SqlCommand("select DepartmentID from Department where DepartmentName='" + dept + "'", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        if (reader["DepartmentID"] != DBNull.Value)
                        {
                            departmentID = Int32.Parse(reader["DepartmentID"].ToString());
                        }

                    }
                    conn.Close();
                }
                else
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select DepartmentID from Department where DepartmentName='" + dept + "'", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        if (reader["DepartmentID"] != DBNull.Value)
                        {
                            departmentID = Int32.Parse(reader["DepartmentID"].ToString());
                        }

                    }
                    conn.Close();
                }
            }
            return departmentID;
        }

        void PopulateEmployeeData()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter da = new SqlDataAdapter();
                DataTable dt = new DataTable();

                if (cbDepartment.Text == "")
                {
                    //OYE ITNI BARI INLINE QUERY xD
                    cmd = new SqlCommand("select empid, EmployeeName, Designation, DepartmentName, isPGActive from Employee join Department on Employee.fkDepartmentID = department.DepartmentID where EmployeeName like '%"+txtEmpName.Text+"%'",conn);
                }
                else
                {
                    cmd = new SqlCommand("usp_SearchEmployees", conn);
                    cmd.Parameters.Add(new SqlParameter("@employeename", txtEmpName.Text));
                    cmd.Parameters.Add(new SqlParameter("@department", GetDepartmentIDByName(deptname)));
                    cmd.CommandType = CommandType.StoredProcedure;
                }
                
                da.SelectCommand = cmd;
                da.Fill(dt);
                EmployeeDataGrid.DataSource = dt;
                EmployeeDataGrid.AutoGenerateColumns = false;
                conn.Close();
            }
        }

        private void frmEmployeeSearch_Load(object sender, EventArgs e)
        {
            populateDepartmentName();
            cbDepartment.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems;
            ActiveControl = txtEmpName;
        }

        private void cbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            deptname = cbDepartment.Text;
            PopulateEmployeeData();
        }

        private void txtEmpName_KeyDown(object sender, KeyEventArgs e)
        {
            PopulateEmployeeData();
        }

        private void EmployeeDataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            getPinNumber = EmployeeDataGrid.Rows[e.RowIndex].Cells[0].Value.ToString();
            getEmpName = EmployeeDataGrid.Rows[e.RowIndex].Cells[1].Value.ToString();
            getEmpDesignation = EmployeeDataGrid.Rows[e.RowIndex].Cells[2].Value.ToString();
            getEmpDept = EmployeeDataGrid.Rows[e.RowIndex].Cells[3].Value.ToString();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
