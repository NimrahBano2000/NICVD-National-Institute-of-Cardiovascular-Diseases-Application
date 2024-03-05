using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
namespace HRMS
{
    public partial class frmPGEmployeeUpdate : Form
    {
        public frmPGEmployeeUpdate()
        {
            InitializeComponent();
        }


        public frmPGEmployeeUpdate(int MenuID)
        {
            InitializeComponent();
        }

        public static bool IsLoaded = false;
        DataTable dtDepartment = new DataTable();
        DataTable dtDesignation = new DataTable();
        DataTable dtLocation = new DataTable();
        DataTable dtEmployeeAttendance = new DataTable();
        DataSet dsEmployeeAttendance = new DataSet();
        DataTable dtManager = new DataTable();
        DataTable dtLeave = new DataTable();
        DataRow  dr;
        string oEmployeeCode;
        string oEmployeeName;
        public frmReportViewer objReportViewer = new frmReportViewer();
        
        Attendance objAttendance = new Attendance();
       
        private void FrmAttandenceReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllDepartment();
            GetAllDesignation();
            GetAllStatus();
           

           

            
        }


        private void GetAllDepartment() 
        {
          
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

           
            cmd2.CommandType = CommandType.StoredProcedure;
            cmd2.CommandText = "usp_GetAllPGDepartment";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            
            sda2.Fill(dtDepartment);
            conn.Close();
         
            cmbDeparment.DataSource = dtDepartment;
            cmbDeparment.DisplayMember = "DepartmentName";
            cmbDeparment.ValueMember = "DepartmentID";
           
        }

        
      

        private void GetAllDesignation()
        {
       
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;
            dtDesignation.Rows.Clear();
            cmd2.CommandText = "usp_GetAllPGDesignation";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            sda2.Fill(dtDesignation);
            conn.Close();
            dr = dtDesignation.NewRow();
            dr["Designation"] = "SELECT";
            dr["Designation"] = "SELECT";
            dtDesignation.Rows.InsertAt(dr, 0);
            cmbDesignation.DataSource = dtDesignation;
            cmbDesignation.DisplayMember = "Designation";
            cmbDesignation.ValueMember = "Designation";
           
        }


        private void GetAllStatus()
        {
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select statusid,  stauts  from  Emp_Status order by stauts";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtLocation);
            conn.Close();
            //dr = dtLocation.NewRow();
            //dr["Location"] = "Select";
            //dr["LocationID"] = -1;
            //dtLocation.Rows.InsertAt(dr, 0);
            cmbStatus.DataSource = dtLocation;
            cmbStatus.DisplayMember = "stauts";
            cmbStatus.ValueMember = "statusid";
            cmbStatus.SelectedIndex = 3;
        }

        private void FrmAttandenceReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtEmployeeCode.Text))
                oEmployeeCode = null;
            else
                oEmployeeCode = txtEmployeeCode.Text;

            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
                oEmployeeName = null;
            else
                oEmployeeName = txtEmployeeName.Text;
                
                   // dtEmployeeAttendance = GetITEmployeeAttandenceReport(oFromDate, oToDate, oEmployeeCode, oDesignation, oDerpartmentID, oInLocationID, oOutLocationID, oManagerID);
                    dtEmployeeAttendance = objAttendance.GetPGEmployee(oEmployeeCode,oEmployeeName);
                   
                    if (dtEmployeeAttendance.Rows.Count > 0)
                    {


                        dgvEmployee.DataSource = dtEmployeeAttendance;
                        dgvEmployee.AutoGenerateColumns = false;
                      

                    }
                    else
                    {
                        MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                


                // Set cursor as default arrow
                Cursor.Current = Cursors.Default;
        }

       



        private void cmbDeparment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDeparment.SelectedIndex != 0)
            {
                GetAllDesignation();
                cmbDesignation.SelectedIndex = 0;
            }
        }

        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtEmployeeCode.Text = dgvEmployee.Rows[e.RowIndex].Cells["EmpID"].Value.ToString();
            txtName.Text = dgvEmployee.Rows[e.RowIndex].Cells["EmpName"].Value.ToString();
            cmbDeparment.SelectedValue= dgvEmployee.Rows[e.RowIndex].Cells["DepartmentID"].Value.ToString();
            cmbDesignation.SelectedValue = dgvEmployee.Rows[e.RowIndex].Cells["Designation"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(objAttendance.UpdateEmployeeInformation(txtEmployeeCode.Text,txtName.Text,cmbDesignation.Text,cmbDeparment.SelectedValue,cmbStatus.SelectedValue,dtpStatus.Value));
            MessageBox.Show("Record Update Sucessfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployeeCode.Text = string.Empty;
            txtEmployeeName.Text = string.Empty;
            txtName.Text = string.Empty;
            dgvEmployee.DataSource = null;
            cmbStatus.SelectedIndex = 3;
        }

      
       
      
       

       

       

      
}
   
}
