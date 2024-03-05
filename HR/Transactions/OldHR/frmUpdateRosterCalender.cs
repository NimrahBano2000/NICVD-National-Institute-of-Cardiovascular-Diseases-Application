using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmUpdateRosterCalender : FormExtention
    {
        string loginEmpId = dtUserLoginInfo.Rows[0]["fkemployeeid"].ToString();
        string userid = Global.dtUserLoginInfo.Rows[0]["userid"].ToString();
        bool isITUser = Convert.ToBoolean(Global.dtUserLoginInfo.Rows[0]["isITUser"]);
        DataTable dtDepartment = new DataTable();
        DataTable dtShift = new DataTable();
        DataTable dtEmployee = new DataTable();
        DataTable dtRouster = new DataTable();
        IDictionary<DateTime, string> NightBeforedayOffList = new Dictionary<DateTime, string>();
        DataTable dtTimeIn = new DataTable();
        DataTable dtTimeOut = new DataTable();
        DataRow dr;
        DataRow drTime;
        string selectedEmpID;
        public static bool IsLoaded = false;
        public frmUpdateRosterCalender()
        {
            InitializeComponent();
        }


        public frmUpdateRosterCalender(int MenuID)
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
            cmbMonth.SelectedValue = DateTime.Now.Month.ToString();




        }

        private void GetAllLocation(int loginuser)
        {
            DataTable dtDepartment = new DataTable();
            DataRow dr;
            SqlConnection conn = Connection.FACEIDConnectionString;
            if (conn.State == ConnectionState.Open)
                conn.Close();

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
            if (conn.State == ConnectionState.Open)
                conn.Close();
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
            if (conn.State == ConnectionState.Open)
                conn.Close();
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
            dtEmployee = GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue, cmbLocationList.SelectedValue);
            radGridEmployee.AutoGenerateColumns = false;
            radGridEmployee.DataSource = dtEmployee;

        }

        private void GetSubordinateEmployeesOnly(string empid)
        {
            dtEmployee = GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue, cmbLocationList.SelectedValue);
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


        private void GetAllRousterEmployeehwise(object MonthNo, object EmpNo)
        {
            dtRouster = GetAllRousterEmployeewise(MonthNo, EmpNo);
            radGridRoster.AutoGenerateColumns = false;
            radGridRoster.DataSource = dtRouster;
        }

        public DataTable GetAllRousterEmployeeDepartmentwise(object monthName = null, object departmentID = null, object LocationID = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlDataAdapter dbAdapter;

            if (isITUser)
            {
                dbAdapter = new SqlDataAdapter("usp_GetSubordinateRousterDepartmentwise", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                dbAdapter.SelectCommand.CommandTimeout = 0;
                dbAdapter.SelectCommand.Parameters.Add("@managerid", loginEmpId);
            }
            else
            {
                dbAdapter = new SqlDataAdapter("usp_GetAllRousterEmployeeDepartmentwise", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                dbAdapter.SelectCommand.CommandTimeout = 0;
                
            }
                
            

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
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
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

        public DataTable GetAllRousterEmployeewise(object monthName = null, object EmpNo = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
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


        public void UpdateEmployeeRouster(object empno = null, object date = null, object nameoy = null, object nameom = null, object Shiftname = null, object ShiftTimeIn = null, object ShiftTimeOut = null)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();

            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeRouster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@date", date);
            dbCom.Parameters.Add("@nameoy", nameoy);
            dbCom.Parameters.Add("@nameom", nameom);
            dbCom.Parameters.Add("@Shiftname", Shiftname);
            dbCom.Parameters.Add("@shiftID", cmbShift.SelectedValue.ToString());
            dbCom.Parameters.Add("@ShiftTimeIn", ShiftTimeIn);
            dbCom.Parameters.Add("@ShiftTimeOut", ShiftTimeOut);
            dbCom.Parameters.Add("@updateT", Dns.GetHostName());
            dbCom.Parameters.Add("@updateTIP",Global.GetLocalIPAddress() );
            dbCom.Parameters.Add("@updatedBy", userid);
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }


        public void UpdateEmployeeDayOFF(object empno, object shiftname, object date = null, object nameoy = null, object nameom = null)
        {

            SqlConnection dbConn = Connection.FACEIDConnectionString;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlCommand dbCom = new SqlCommand("UpdateEmployeeDayOff", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@Shiftname", shiftname);
            dbCom.Parameters.Add("@date", date);
            dbCom.Parameters.Add("@nameoy", nameoy);
            dbCom.Parameters.Add("@nameom", nameom);
            dbCom.Parameters.Add("@updateT", Dns.GetHostName());
            dbCom.Parameters.Add("@updateTIP", Global.GetLocalIPAddress());
            dbCom.Parameters.Add("@updatedBy", userid);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void ResetEmployeeDayOFF(object empno, object nameoy = null, object nameom = null)
        {

            SqlConnection dbConn = Connection.FACEIDConnectionString;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlCommand dbCom = new SqlCommand("ResetEmployeeRosterDayOff", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@empno", empno);
            dbCom.Parameters.Add("@nameoy", nameoy);
            dbCom.Parameters.Add("@nameom", nameom);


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
            radCalendar.SelectedDates.Clear();

            foreach (GridViewRowInfo dgvr in radGridEmployee.Rows)
            {
                dgvr.Cells["chkSelect"].Value = false;
            }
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
                selectedEmpID = radGridEmployee.Rows[e.RowIndex].Cells["EmpNo"].Value.ToString();
                GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            }
        }

       

        private void radDropDownList2_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.ValueMember != string.Empty && cmbLocationList.ValueMember != string.Empty)
            {
                cmbLocationList.Enabled = true;
                GetAllEmployeesDepartmentwise();
                GetAllRousterMonthwise();
            }
            if (cmbDeparment.Text == "SELECT")
            {
                cmbLocationList.Enabled = false;
            }
        }

        private void checkIfNightShift()
        {
            GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            string shift_name = "";
            bool isDayOff = false;
            bool isNightShift = false ;
            NightBeforedayOffList.Clear();

            for (int i = 0; i < radGridRoster.Rows.Count; i++)
            {
                shift_name = radGridRoster.Rows[i].Cells["Shift"].Value.ToString();
               
                if (i == 0 && Convert.ToBoolean(radGridRoster.Rows[i].Cells["dayoff"].Value))
                {
                    isDayOff = Convert.ToBoolean(radGridRoster.Rows[i].Cells["dayoff"].Value);
                    
                }
                else if (i < radGridRoster.Rows.Count - 1)
                {
                    isDayOff = Convert.ToBoolean(radGridRoster.Rows[i + 1].Cells["dayoff"].Value);
                }

                if (!(radGridRoster.Rows[i].Cells["isNight"].Value is DBNull))
                {
                    isNightShift = Convert.ToBoolean(radGridRoster.Rows[i].Cells["isNight"].Value);
                }

                
                if (isDayOff == true && i < radGridRoster.Rows.Count - 1 && shift_name != "DAY OFF")                    {
                    radGridRoster.Rows[i + 1].Cells["Shift"].Value = shift_name;
                }

                if (isDayOff == true && i < radGridRoster.Rows.Count - 1 && isNightShift == true)
                {
                    NightBeforedayOffList.Add(Convert.ToDateTime(radGridRoster.Rows[i + 1].Cells["date"].Value),shift_name);   
                }
                

            }
            //foreach (var day in NightBeforedayOffList)
            //{
            //    MessageBox.Show(day.ToString());
            //}


        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (radCalendar.SelectedDates.Count <= 1)
            {
                DialogResult res = MessageBox.Show("Are you sure you want to update roster for a single day?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (res == DialogResult.OK)
                {
                    if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
                    {
                        msg = new myMessageBox("\nPlease select Department\nTo update the roster", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    else if (cmbShift.SelectedIndex == -1 || cmbShift.Text == "Select" || cmbShift.Text == "SELECT")
                    {
                        msg = new myMessageBox("\nPlease select Roster Shift\nTo update the roster", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }

                    else
                    {
                        object Shift = cmbShift.Text;
                        object TimeIn = cmbTimeIn.Value; ;
                        object TimeOut = cmbTimeOut.Value; ;
                        //string shift_name = "";
                        //bool isDayOff;
                        //bool isNightShift;


                        foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                        {
                            if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                            {
                                foreach (DateTime dateTime in radCalendar.SelectedDates)
                                {
                                    UpdateEmployeeRouster(dgve.Cells["EmpNo"].Value.ToString(), dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString(), Shift, TimeIn, TimeOut);
                                    selectedEmpID = dgve.Cells["EmpNo"].Value.ToString();
                                }
                            }
                        }


                        msg = new myMessageBox("\nRoster has been Updated", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        Clear();
                        GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
                    }
                }
            }
            else
            {
                if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
                {
                    msg = new myMessageBox("\nPlease select Department\nTo update the roster", false);
                    msg.ShowDialog();
                    msg.Dispose();
                }
                else if (cmbShift.SelectedIndex == -1 || cmbShift.Text == "Select" || cmbShift.Text == "SELECT")
                {
                    msg = new myMessageBox("\nPlease select Roster Shift\nTo update the roster", false);
                    msg.ShowDialog();
                    msg.Dispose();
                }
                else
                {
                    object Shift = cmbShift.Text;
                    object TimeIn = cmbTimeIn.Value; ;
                    object TimeOut = cmbTimeOut.Value; ;

                    foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                    {
                        if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                        {
                            foreach (DateTime dateTime in radCalendar.SelectedDates)
                            {
                                UpdateEmployeeRouster(dgve.Cells["EmpNo"].Value.ToString(), dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString(), Shift, TimeIn, TimeOut);
                                selectedEmpID = dgve.Cells["EmpNo"].Value.ToString();
                            }
                        }
                    }



                    msg = new myMessageBox("\nRoster has been Updated", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    Clear();
                    GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
                }
            }


        }

        private void cmbShift_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbShift.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                if (conn.State == ConnectionState.Open)
                    conn.Close();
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

        private void cmbMonth_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            int month = Int32.Parse(cmbMonth.SelectedValue.ToString());

            radCalendar.FocusedDate = new DateTime(DateTime.Now.Year, month, 1);

        }



        private void btnClearcalender_Click(object sender, EventArgs e)
        {
            if (radCalendar.SelectedDates.Count != 1)
            {
                radCalendar.SelectedDates.Clear();
            }
        }

        private void btnUpdateDayOff_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            checkIfNightShift();
            if (radCalendar.SelectedDates.Count <= 1)
            {
                DialogResult res = MessageBox.Show("Are you sure you want to update roster for a single day?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (res == DialogResult.OK)
                {
                    if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
                    {
                        msg = new myMessageBox("\nPlease select Department\nTo update the roster", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    //else if (cmbShift.SelectedIndex == -1 || cmbShift.Text == "Select" || cmbShift.Text == "SELECT")
                    //{
                    //    msg = new myMessageBox("\nPlease select Roster Shift\nTo update the roster", false);
                    //    msg.ShowDialog();
                    //    msg.Dispose();
                    //}

                    else
                    {
                        object Shift = cmbShift.Text;
                        object TimeIn = cmbTimeIn.Value; ;
                        object TimeOut = cmbTimeOut.Value; ;
                        string shift_name = "";
                        

                        foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                        {
                            if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                            {
                                foreach (DateTime dateTime in radCalendar.SelectedDates)
                                {
                                    UpdateEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), Shift, dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString());
                                    checkIfNightShift();
                                    if (NightBeforedayOffList.ContainsKey(dateTime))
                                    {
                                        UpdateEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), NightBeforedayOffList[dateTime], dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString());
                                    }
                                    
                                }
                            }
                        }



                        msg = new myMessageBox("\nRoster has been Updated", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        Clear();
                        GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);

                    }
                }
            }
            else
            {
                if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
                {
                    msg = new myMessageBox("\nPlease select Department\nTo update the roster", false);
                    msg.ShowDialog();
                    msg.Dispose();
                }
                else
                {
                    object Shift = cmbShift.Text;
                    
                    foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                    {
                        if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                        {
                            foreach (DateTime dateTime in radCalendar.SelectedDates)
                            {
                                UpdateEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), Shift, dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString());
                                checkIfNightShift();
                                if (NightBeforedayOffList.ContainsKey(dateTime))
                                {
                                    UpdateEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), NightBeforedayOffList[dateTime], dateTime.Date.ToString("yyyy-MM-dd"), dateTime.Date.Year.ToString(), dateTime.Date.Month.ToString());
                                }

                            }
                        }
                    }

                    msg = new myMessageBox("\nDay Off for the Roster has been Updated", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    Clear();
                    GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);

                }
            }
        }

        private void btnResetDayOFF_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
            {
                msg = new myMessageBox("\nPlease select Department\nTo update the roster", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else if (cmbLocationList.SelectedIndex == -1 || cmbLocationList.Text == "Select" || cmbLocationList.Text == "SELECT")
            {
                msg = new myMessageBox("\nPlease select Location\nTo update the roster", false);
                msg.ShowDialog();
                msg.Dispose();
            }

            else
            {
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        ResetEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), DateTime.Now.Year, cmbMonth.SelectedValue);
                        msg = new myMessageBox("\nDay Off for the Roster has been Reset", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        Clear();
                    }
                  
                }
                
            }
        }

        private void radGridEmployee_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                selectedEmpID = radGridEmployee.Rows[e.RowIndex].Cells["EmpNo"].Value.ToString();
                GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            }
            
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            frmEmployeeRoster form = new frmEmployeeRoster();
            form.ShowDialog();
        }

        private void chk_AllEmployee_CheckStateChanged(object sender, EventArgs e)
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
    }
}
