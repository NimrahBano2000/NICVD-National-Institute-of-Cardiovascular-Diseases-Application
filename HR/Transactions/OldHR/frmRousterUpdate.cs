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
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmRousterUpdate : MetroFramework.Forms.MetroForm
    {
        DataTable dtDepartment = new DataTable();
        DataTable dtShift = new DataTable();
        DataTable dtEmployee = new DataTable();
        DataTable dtRouster = new DataTable();
        DataTable dtTimeIn = new DataTable();
        DataTable dtTimeOut = new DataTable();
        DataRow dr;
        DataRow drTime;
        public static bool IsLoaded = false;
        public frmRousterUpdate()
        {
            InitializeComponent();
        }


        public frmRousterUpdate(int MenuID)
        {
            InitializeComponent();
        }

        private void frmRousterUpdate_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            int loginUser = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
            
            GetAllDepartment(loginUser);
            GetAllLocation(loginUser);

            GetAllShifts();
            FillReportTypeCombobox(cmbMonth);

            

        }

        private void GetAllLocation(int loginuser)
        {
            DataTable dtDepartment = new DataTable();
            DataRow dr;
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd = new SqlCommand("usp_GetRosterUserAllocatedLocation", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userid", loginuser);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtDepartment);
            conn.Close();
            dr = dtDepartment.NewRow();
            dr["Location"] = "SELECT";
            dr["LocationID"] = -1;
            dtDepartment.Rows.InsertAt(dr, 0);
            cmbLocationList.DataSource = dtDepartment;
            cmbLocationList.ValueMember = "LocationID";
            cmbLocationList.DisplayMember = "Location";


        }

        private void GetAllDepartment(int loginuser)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd = new SqlCommand("usp_GetRosterUserAllocatedDepartment", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@userid", loginuser);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dtDepartment);
            conn.Close(); 
            dr = dtDepartment.NewRow();
            dr["Description"] = "SELECT";
            dr["DepartmentID"] = -1;
            dtDepartment.Rows.InsertAt(dr, 0);
            cmbDeparment.DataSource = dtDepartment;
            cmbDeparment.ValueMember = "DepartmentID";
            cmbDeparment.DisplayMember = "Description";


        }

        private void GetAllShifts()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select [id],[shiftname],[shifttime] from [Shift_Name] where isactive=1 order by shiftname asc";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(dtShift);
            conn.Close();
            dr = dtShift.NewRow();
            dr["shiftname"] = "SELECT";
            //dr["shiftname"] = "-1";
            dtShift.Rows.InsertAt(dr, 0);
            cmbShift.DataSource = dtShift;
            cmbShift.DisplayMember = "shiftname";
            cmbShift.ValueMember = "id";

        }

        private void GetAllEmployeesDepartmentwise()
        {
            dtEmployee = GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue,cmbLocationList.SelectedValue);
            radGridEmployee.AutoGenerateColumns = false;
            radGridEmployee.DataSource = dtEmployee;

        }



        private void FillReportTypeCombobox(RadDropDownList comboBox)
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
            dtRouster = GetAllRousterMonthwise(cmbMonth.SelectedValue);
            radGridRoster.AutoGenerateColumns = false;
            radGridRoster.DataSource = dtRouster;

            //////SqlConnection conn = new SqlConnection();
            //////conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            //////conn.Open();
            //////SqlCommand cmd2 = new SqlCommand();
            //////cmd2.Connection = conn;


            //////cmd2.CommandText = "Select DutyTime from Shift_Time where DutyTime is not NULL ";
            //////SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
           
            //////sda2.Fill(dtTimeIn);
            //////conn.Close();

            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).DataSource = dtTimeIn;
            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).ValueMember = "DutyTime";
            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).DisplayMember = "DutyTime";

            //////conn.Open();
            //////SqlCommand cmd3= new SqlCommand();
            //////cmd3.Connection = conn;


            //////cmd3.CommandText = "Select DutyoffTime from Shift_Time where DutyoffTime is not NULL ";
            //////SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);

            //////sda3.Fill(dtTimeOut);
            //////conn.Close();

            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).DataSource = dtTimeOut;
            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).ValueMember = "DutyoffTime";
            //////((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).DisplayMember = "DutyoffTime";
        }


        private void GetAllRousterEmployeehwise(object MonthNo,object EmpNo)
        {
            dtRouster = GetAllRousterEmployeewise(MonthNo, EmpNo);
            radGridRoster.AutoGenerateColumns = false;
            radGridRoster.DataSource = dtRouster;

        

          
        }

        public DataTable GetAllRousterEmployeeDepartmentwise(object monthName = null, object departmentID = null, object LocationID = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRousterEmployeeDepartmentwise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
         

            if (monthName != "" && monthName != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", monthName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", System.DBNull.Value);
            }

            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }

            if (LocationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", LocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetAllRousterMonthwise(object monthName = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.FACEIDConnectionString;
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
            SqlConnection dbConn = Connection.FACEIDConnectionString;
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
            
        }


        public void UpdateEmployeeRouster(object empno = null, object date = null, object nameoy = null, object nameom = null, object Shiftname = null, object ShiftTimeIn = null, object ShiftTimeOut = null, object dayoff = null)
        {

            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeRouster", dbConn);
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


        public void UpdateEmployeeDayOFF(object empno = null, object date = null, object nameoy = null, object nameom = null, object Shiftname = null, object ShiftTimeIn = null, object ShiftTimeOut = null, object dayoff = null)
        {

            SqlConnection dbConn = Connection.FACEIDConnectionString;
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

       

        private void dgvEmployee_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void bthClear_Click(object sender, EventArgs e)
        {
            Clear();
        }


        private void Clear() 
        {
            cmbShift.SelectedIndex = 0;
            //cmbDayOff.SelectedIndex = 0;
            chk_AllRouster.Checked = false;
            chk_AllEmployee.Checked = false;
            foreach (GridViewRowInfo dgvr in radGridRoster.Rows)
            {
                dgvr.Cells["Select"].Value = false;
            }



            foreach (GridViewRowInfo dgvr in radGridEmployee.Rows)
            {
                dgvr.Cells["chkSelect"].Value = false;
            }
        }
        private void btnDayOff_Click(object sender, EventArgs e)
        {
            // string qry;
            object DayOff;
           
          
            foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
            {
                if (dgve.Cells["chkSelect"].Value.ToString() == "True" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                {
                    foreach (GridViewRowInfo dgvr in radGridRoster.Rows)
                    {
                        if (dgvr.Cells["Select"].Value.ToString() == "True" && dgvr.Cells["Select"].Value.ToString() != string.Empty)
                        {

                            DayOff = dgvr.Cells["dayoff"].Value.ToString();
                            UpdateEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), dgvr.Cells["Date"].Value.ToString(), dgvr.Cells["nameoy"].Value.ToString(), dgvr.Cells["nameom"].Value.ToString(),"", cmbTimeIn.Text, cmbTimeOut.Text, DayOff);
                           

                        }
                    }
                }

            }

            System.Windows.Forms.MessageBox.Show("Rouster has been Updated");
        }

        private void chk_AllRouster_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void chk_AllEmployee_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void frmRousterUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void radGridEmployee_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            if (radGridEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() == "On" && radGridEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() != string.Empty)
            {
                GetAllRousterEmployeehwise(cmbMonth.SelectedValue, radGridEmployee.Rows[e.RowIndex].Cells["EmpNo"].Value.ToString());
            }
        }

        private void radCheckBox1_CheckStateChanged(object sender, EventArgs e)
        {
            if (chk_AllEmployee.Checked)
            {
                foreach (GridViewRowInfo dgvr in radGridEmployee.Rows)
                {
                    dgvr.Cells["chkSelect"].Value = true;
                }
            }
            if (chk_AllEmployee.Checked == false)
            {
                foreach (GridViewRowInfo dgvr in radGridEmployee.Rows)
                {
                    dgvr.Cells["chkSelect"].Value = false;
                }
            }
        }

        private void radDropDownList2_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.ValueMember != string.Empty && cmbLocationList.ValueMember != string.Empty)
            {
                GetAllEmployeesDepartmentwise();
                GetAllRousterMonthwise();
            }
        }

        private void radCheckBox1_CheckStateChanged_1(object sender, EventArgs e)
        {
            if (chk_AllRouster.Checked)
            {
                foreach (GridViewRowInfo dgvr in radGridRoster.Rows)
                {
                    dgvr.Cells["Select"].Value = true;
                }
            }
            if (chk_AllRouster.Checked == false)
            {
                foreach (GridViewRowInfo dgvr in radGridRoster.Rows)
                {
                    dgvr.Cells["Select"].Value = false;
                }
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (cmbShift.SelectedIndex == 0 || cmbShift.Text == "Select")
            {
                myMessageBox msg = new myMessageBox("\nPlease select Roster Shift\nTo update the roster",false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                // string qry;
                object DayOff;
                object Shift;
                object TimeIn;
                object TimeOut;
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        foreach (GridViewRowInfo dgvr in radGridRoster.Rows)
                        {
                            if (dgvr.Cells["Select"].Value.ToString() == "True" && dgvr.Cells["Select"].Value.ToString() != string.Empty)
                            {

                                //if (cmbDayOff.Text != "SELECT")
                                //{
                                //    DayOff = cmbDayOff.Text;
                                //}
                                //else
                                //{
                                DayOff = dgvr.Cells["dayoff"].Value.ToString();
                                //  }


                                if (cmbShift.Text != "SELECT")
                                {
                                    Shift = cmbShift.Text;
                                }
                                else
                                {
                                    Shift = dgvr.Cells["Shift"].Value.ToString();
                                }

                                UpdateEmployeeRouster(dgve.Cells["EmpNo"].Value.ToString(), dgvr.Cells["Date"].Value.ToString(), dgvr.Cells["nameoy"].Value.ToString(), dgvr.Cells["nameom"].Value.ToString(), Shift, cmbTimeIn.Value, cmbTimeOut.Value, DayOff);
                                //qry = "Update EmpRouster2 Set shiftname = '" + dgvr.Cells["Shift"].Value.ToString() + "'";
                                //qry += " dayoff = " + dgvr.Cells["dayoff"].Value.ToString();
                                //qry += " shifttimein = '" + dgvr.Cells["shifttimein"].Value.ToString() + "'";
                                //qry += " shifttimeout = '" + dgvr.Cells["shifttimeout"].Value.ToString() + "'";
                                //qry += " Where nameom = " + dgvr.Cells["nameom"].Value.ToString();
                                //qry += " AND nameoy = " + dgvr.Cells["nameoy"].Value.ToString();
                                //qry += " AND empno = " + dgve.Cells["EmpNo"].Value.ToString();
                                //qry += " AND Date = " + dgvr.Cells["Date"].Value.ToString();
                                // MessageBox.Show(dgve.Cells["EmpNo"].Value.ToString() + "-" + dgvr.Cells["Date"].Value.ToString() + "-" + dgvr.Cells["Shift"].Value.ToString());

                            }
                        }
                    }

                }

                myMessageBox msg = new myMessageBox("\nRoster has been Updated", true);
                msg.ShowDialog();
                msg.Dispose();
                Clear();
            }
        }

        private void cmbShift_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbShift.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                try
                {
                    
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select timein,timeout from shift_name where id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", cmbShift.SelectedValue);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            cmbTimeIn.Value = Convert.ToDateTime(reader["timein"].ToString());
                            cmbTimeOut.Value = Convert.ToDateTime(reader["timeout"].ToString());
                        }
                    }
                    else
                    {
                        Console.WriteLine("No rows found.");
                    }
                    reader.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    conn.Close();
                }
            }

        }
    }
}
