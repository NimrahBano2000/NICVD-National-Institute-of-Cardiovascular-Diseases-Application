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
using DBOperations;
namespace HRMS
{
    public partial class frmEmployeeDepartmentUpdate : Form
    {
        DataTable dtDepartment = new DataTable();
        DataTable dtCurrentDepartment = new DataTable();
        DataTable dtEmployee = new DataTable();
        DataTable dtRouster = new DataTable();
        DataTable dtTimeIn = new DataTable();
        DataTable dtTimeOut = new DataTable();
        DataRow dr;
        DataRow drTime;
        public static bool IsLoaded = false;
        public frmEmployeeDepartmentUpdate()
        {
            InitializeComponent();
        }


        public frmEmployeeDepartmentUpdate(int MenuID)
        {
            InitializeComponent();
        }

        private void GetAllDepartment()
        {
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Order by DepartmentName ASC";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtDepartment);
            conn.Close();
            dr = dtDepartment.NewRow();
            dr["DepartmentName"] = "SELECT";
            dr["DepartmentID"] = -1;
            dtDepartment.Rows.InsertAt(dr, 0);
            cmbDeparment.DataSource = dtDepartment;
            cmbDeparment.DisplayMember = "DepartmentName";
            cmbDeparment.ValueMember = "DepartmentID";



            cmbChangedDepartment.DataSource = dtDepartment;
            cmbChangedDepartment.DisplayMember = "DepartmentName";
            cmbChangedDepartment.ValueMember = "DepartmentID";

        }


        private void GetAllCurrentDepartment()
        {
            //SqlConnection conn = new SqlConnection();
            ////conn.ConnectionString = ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString();
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select DepartmentID, DepartmentName from Department Order by DepartmentName ASC";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtCurrentDepartment);
            conn.Close();
            dr = dtCurrentDepartment.NewRow();
            dr["DepartmentName"] = "SELECT";
            dr["DepartmentID"] = -1;
            dtCurrentDepartment.Rows.InsertAt(dr, 0);
            cmbChangedDepartment.DataSource = dtCurrentDepartment;
            cmbChangedDepartment.DisplayMember = "DepartmentName";
            cmbChangedDepartment.ValueMember = "DepartmentID";

        }

        private void GetAllEmployeesDepartmentwise()
        {
            dtEmployee = GetAllEmployeeDepartmentwise(cmbDeparment.SelectedValue);
            dgvEmployee.AutoGenerateColumns = false;
            dgvEmployee.DataSource = dtEmployee;
            

        }



        private void FillReportTypeCombobox(ComboBox comboBox)
        {
            List<KeyValuePair<string, string>> comboBoxData = new List<KeyValuePair<string, string>>();
            string item = string.Empty;
            string itemValue = string.Empty;
            item = "1";
            itemValue = "January";
            KeyValuePair<string, string> comboBoxItem1 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem1);


            item = "2";
            itemValue = "February";
            KeyValuePair<string, string> comboBoxItem2 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem2);



            item = "3";
            itemValue = "March";
            KeyValuePair<string, string> comboBoxItem3 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem3);



            item = "4";
            itemValue = "April";
            KeyValuePair<string, string> comboBoxItem4 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem4);


            item = "5";
            itemValue = "May";
            KeyValuePair<string, string> comboBoxItem5 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem5);


            item = "6";
            itemValue = "June";
            KeyValuePair<string, string> comboBoxItem6 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem6);



            item = "7";
            itemValue = "July";
            KeyValuePair<string, string> comboBoxItem7 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem7);



            item = "8";
            itemValue = "August";
            KeyValuePair<string, string> comboBoxItem8 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem8);



            item = "9";
            itemValue = "September";
            KeyValuePair<string, string> comboBoxItem9 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem9);



            item = "10";
            itemValue = "October";
            KeyValuePair<string, string> comboBoxItem10 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem10);


            item = "11";
            itemValue = "November";
            KeyValuePair<string, string> comboBoxItem11 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem11);



            item = "12";
            itemValue = "December";
            KeyValuePair<string, string> comboBoxItem12 = new KeyValuePair<string, string>(item, itemValue);
            comboBoxData.Add(comboBoxItem12);


            comboBox.ValueMember = "Key";
            comboBox.DisplayMember = "Value";
            comboBox.DataSource = comboBoxData;
        }

        private void GetAllRousterMonthwise()
        {
            //dtRouster = GetAllRousterMonthwise(cmbMonth.SelectedValue);
            //dgvRouster.AutoGenerateColumns = false;
            //dgvRouster.DataSource = dtRouster;

            //////SqlConnection conn = new SqlConnection();
            //////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            //////conn.Open();
            //////SqlCommand cmd2 = new SqlCommand();
            //////cmd2.Connection = conn;


            //////cmd2.CommandText = "Select DutyTime from Shift_Time where DutyTime is not NULL ";
            //////SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
           
            //////sda2.Fill(dtTimeIn);
            //////conn.Close();

            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimein"]).DataSource = dtTimeIn;
            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimein"]).ValueMember = "DutyTime";
            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimein"]).DisplayMember = "DutyTime";

            //////conn.Open();
            //////SqlCommand cmd3= new SqlCommand();
            //////cmd3.Connection = conn;


            //////cmd3.CommandText = "Select DutyoffTime from Shift_Time where DutyoffTime is not NULL ";
            //////SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);

            //////sda3.Fill(dtTimeOut);
            //////conn.Close();

            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimeout"]).DataSource = dtTimeOut;
            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimeout"]).ValueMember = "DutyoffTime";
            //////((DataGridViewComboBoxColumn)dgvRouster.Columns["shifttimeout"]).DisplayMember = "DutyoffTime";
        }


        private void GetAllRousterEmployeehwise(object MonthNo,object EmpNo)
        {
            //dtRouster = GetAllRousterEmployeewise(MonthNo, EmpNo);
            //dgvRouster.AutoGenerateColumns = false;
            //dgvRouster.DataSource = dtRouster;

        

          
        }

        public DataTable GetAllEmployeeDepartmentwise( object departmentID = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeDepartmentwise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
         

           

            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetAllRousterMonthwise(object monthName = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRousterMonthwise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;


            if (monthName != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", monthName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", System.DBNull.Value);
            }



            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetAllRousterEmployeewise(object monthName = null,object EmpNo= null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRousterEmployeewise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;


            if (monthName != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", monthName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", System.DBNull.Value);
            }


            if (EmpNo != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", EmpNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", System.DBNull.Value);
            }

            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        private void cmbDeparment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDeparment.ValueMember != string.Empty)
            {
                GetAllEmployeesDepartmentwise();


               
            }
        }


        public void UpdateEmployeeLocation(object empno = null, object LocationID = null, object LocationUpdatedBy = null, object Terminal = null)
        {

            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeLocation", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@LocationId", LocationID);
            dbCom.Parameters.Add("@LocationUpdatedBy", LocationUpdatedBy);
            dbCom.Parameters.Add("@Terminal", Terminal);
            
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }


        public void UpdateEmployeeDepartment(object empno = null, object DepartmentID = null, object DepartmentUpdatedBy = null, object Terminal = null)
        {

            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@DepartmentId", DepartmentID);
            dbCom.Parameters.Add("@DepartmentUpdatedBy", DepartmentUpdatedBy);
            dbCom.Parameters.Add("@Terminal", Terminal);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateEmployeeDayOFF(object empno = null, object date = null, object nameoy = null, object nameom = null, object Shiftname = null, object ShiftTimeIn = null, object ShiftTimeOut = null, object dayoff = null)
        {

            SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            SqlCommand dbCom = new SqlCommand("UpdateEmployeeDayOff", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@date", date);
            dbCom.Parameters.Add("@nameoy", nameoy);
            dbCom.Parameters.Add("@nameom", nameom);
            dbCom.Parameters.Add("@Shiftname", Shiftname);
            dbCom.Parameters.Add("@ShiftTimeIn", ShiftTimeIn);
            dbCom.Parameters.Add("@ShiftTimeOut", ShiftTimeOut);
            if (dayoff == string.Empty)
                dbCom.Parameters.Add("@dayoff", "0");
            else
                dbCom.Parameters.Add("@dayoff", dayoff);
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
            ////foreach (DataGridViewRow dgve in dgvEmployee.Rows)
            ////{
            ////    if (dgve.Cells["chkSelect"].Value.ToString() == "True" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
            ////    {
            ////        UpdateEmployeeDepartment(dgve.Cells["EmpNo"].Value.ToString(), cmbChangedDepartment.SelectedValue, Global.dtUserLoginInfo.Rows[0]["username"].ToString(), SystemInformation.ComputerName);
            ////    }

            ////}

            ////MessageBox.Show("Rouster has been Updated");
            ////Clear();
        }

        private void dgvEmployee_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() == "True" && dgvEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() != string.Empty)
            {
                //GetAllRousterEmployeehwise(cmbMonth.SelectedValue, dgvEmployee.Rows[e.RowIndex].Cells["EmpNo"].Value.ToString());
            }
        }

        private void bthClear_Click(object sender, EventArgs e)
        {
            Clear();
        }


        private void Clear() 
        {
            
           
            
            cmbChangedDepartment.SelectedIndex = 0;
            
            chk_AllEmployee.Checked = false;
           



            foreach (DataGridViewRow dgvr in dgvEmployee.Rows)
            {
                dgvr.Cells["chkSelect"].Value = false;
            }

            GetAllEmployeesDepartmentwise();
        }
        private void btnDayOff_Click(object sender, EventArgs e)
        {
            
           
          
            foreach (DataGridViewRow dgve in dgvEmployee.Rows)
            {
                if (dgve.Cells["chkSelect"].Value.ToString() == "True" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                {
                    
                }

            }

            MessageBox.Show("Employee Location has been Updated");
        }

        private void frmEmployeeLocationUpdate_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllDepartment();
            GetAllCurrentDepartment();
            //FillReportTypeCombobox(cmbMonth);

           

           
        }

        private void chk_AllEmployee_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_AllEmployee.Checked)
            {
                foreach (DataGridViewRow dgvr in dgvEmployee.Rows)
                {
                    
                        dgvr.Cells["chkSelect"].Value = true;
                    
                }
            }
            if (chk_AllEmployee.Checked == false)
            {
                foreach (DataGridViewRow dgvr in dgvEmployee.Rows)
                {
                    
                        dgvr.Cells["chkSelect"].Value = false;
                    
                }
            }
        }

        private void frmEmployeeLocationUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

       


       
       
    }
}
