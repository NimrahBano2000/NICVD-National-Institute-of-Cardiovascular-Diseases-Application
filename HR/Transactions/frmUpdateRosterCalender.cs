
using Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS
{
    public partial class frmUpdateRosterCalender : FormExtention
    {
        int _menuID = Utilities.UserMenu.RosterCalander;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        private EmployeeRoster employeeRoster;
        private EmployeeRosterDB db = new EmployeeRosterDB();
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
        public frmReportViewer objReportViewer = new frmReportViewer();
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
            if (m_objUser.UserTypeID == 1 || m_objUser.UserID == 70)
            {
                Helper.TelerikFillCombo(1, cmbDeparment, 109, m_objUser.BranchID, null, 1);
                Helper.TelerikFillCombo(1, cmbLocationList, 303, m_objUser.BranchID, null, 1);
            }
            else
            {
                Helper.TelerikFillCombo(1, cmbDeparment, 307, m_objUser.BranchID, m_objUser.EmployeeId.ToString(), 1);
                Helper.TelerikFillCombo(1, cmbLocationList, 306, m_objUser.BranchID, m_objUser.EmployeeId.ToString(), 1);
            }

            //GetAllDepartment(m_objUser.UserID);
            //GetAllLocation(m_objUser.UserID);
            Helper.TelerikFillCombo(1, cmbMonth, 304, m_objUser.BranchID);

            Helper.TelerikFillCombo(1, cmbShift, 305, m_objUser.BranchID);

            //GetAllShifts();
            //FillReportTypeCombobox(cmbMonth);
            cmbMonth.SelectedValue = DateTime.Now.Month;




        }



        private void GetAllEmployeesDepartmentwise()
        {
            //if (m_objUser.CostCenterID == 12)
            //{
            //    dtEmployee = db.GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue, cmbLocationList.SelectedValue, m_objUser.EmployeeId);

            //}
            //else
            {
                dtEmployee = db.GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue, cmbLocationList.SelectedValue, null);
            }

            radGridEmployee.AutoGenerateColumns = false;
            radGridEmployee.DataSource = dtEmployee;

        }

        private void GetSubordinateEmployeesOnly(string empid)
        {
            // dtEmployee = db.GetAllRousterEmployeeDepartmentwise(cmbMonth.SelectedValue, cmbDeparment.SelectedValue, cmbLocationList.SelectedValue);
            // radGridEmployee.AutoGenerateColumns = false;
            // radGridEmployee.DataSource = dtEmployee;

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

        // private void GetAllRousterMonthwise()
        // {
        //     dtRouster = GetAllRousterMonthwise(cmbMonth.SelectedValue);
        //     radGridRoster.AutoGenerateColumns = false;
        //     radGridRoster.DataSource = dtRouster;
        //
        //     SqlConnection conn = new SqlConnection();
        //     conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
        //     conn.Open();
        //     SqlCommand cmd2 = new SqlCommand();
        //     cmd2.Connection = conn;
        //
        //
        //     cmd2.CommandText = "Select DutyTime from Shift_Time where DutyTime is not NULL ";
        //     SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
        //
        //     sda2.Fill(dtTimeIn);
        //     conn.Close();
        //
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).DataSource = dtTimeIn;
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).ValueMember = "DutyTime";
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimein"]).DisplayMember = "DutyTime";
        //
        //     conn.Open();
        //     SqlCommand cmd3 = new SqlCommand();
        //     cmd3.Connection = conn;
        //
        //
        //     cmd3.CommandText = "Select DutyoffTime from Shift_Time where DutyoffTime is not NULL ";
        //     SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);
        //
        //     sda3.Fill(dtTimeOut);
        //     conn.Close();
        //
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).DataSource = dtTimeOut;
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).ValueMember = "DutyoffTime";
        //     ((DataGridViewComboBoxColumn)radGridRoster.Columns["shifttimeout"]).DisplayMember = "DutyoffTime";
        // }


        private void GetAllRousterEmployeehwise(object MonthNo, object EmpNo)
        {
            dtRouster = db.GetAllRousterEmployeewise(MonthNo, EmpNo);
            if (dtRouster.Rows.Count > 0)
            {
                radGridRoster.AutoGenerateColumns = false;
                radGridRoster.DataSource = dtRouster;
            }
            else
            {
                radGridRoster.DataSource = null;
            }

        }

        public DataTable GetAllRousterMonthwise(object monthName = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.HMSConnection;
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



        private void cmbDeparment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //

        //
        //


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

        private void frmRousterUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
        //
        private void radGridEmployee_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            if (radGridEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() == "On" && radGridEmployee.Rows[e.RowIndex].Cells["chkSelect"].Value.ToString() != string.Empty)
            {
                selectedEmpID = radGridEmployee.Rows[e.RowIndex].Cells["EmpNo"].Value.ToString();
                GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            }
        }


        //
        private void cmbDeparment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDeparment.ValueMember != string.Empty && cmbLocationList.ValueMember != string.Empty)
            {
                cmbLocationList.Enabled = true;
                GetAllEmployeesDepartmentwise();
                //GetAllRousterMonthwise();
            }
            if (cmbDeparment.Text == "Please Select an Option")
            {
                cmbLocationList.Enabled = false;
            }
        }

        private void checkIfNightShift()
        {
            GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            string shift_name = "";
            bool isDayOff = false;
            bool isNightShift = false;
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


                if (isDayOff == true && i < radGridRoster.Rows.Count - 1 && shift_name != "DAY OFF")
                {
                    radGridRoster.Rows[i + 1].Cells["Shift"].Value = shift_name;
                }

                if (isDayOff == true && i < radGridRoster.Rows.Count - 1 && isNightShift == true)
                {
                    NightBeforedayOffList.Add(Convert.ToDateTime(radGridRoster.Rows[i + 1].Cells["date"].Value), shift_name);
                }


            }


        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            employeeRoster = new EmployeeRoster();
            employeeRoster.ShiftName = cmbShift.Text;
            employeeRoster.ShiftId = Convert.ToInt32(cmbShift.SelectedValue);
            employeeRoster.Shifttimein = Convert.ToDateTime(cmbTimeIn.Value);
            employeeRoster.Shifttimeout = Convert.ToDateTime(cmbTimeOut.Value);

            if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.SelectedIndex <= 0)
            {
                Helper.CustomMessage("Please select Department\\nTo update the roster", "Department not Selected", RadMessageIcon.Exclamation);
                return;
            }
            else if (cmbShift.SelectedIndex == -1 || cmbShift.Text == "Select" || cmbShift.Text == "SELECT")
            {
                Helper.CustomMessage("Please select Roster Shift\\nTo update the roster", "Shift not Selected", RadMessageIcon.Exclamation);

            }
            else if (radCalendar.SelectedDates.Count <= 1)
            {
                DialogResult res = MessageBox.Show("Are you sure you want to update roster for a single day?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (res != DialogResult.OK) return;
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    employeeRoster.EmpNo = Convert.ToInt32(dgve.Cells["EmpNo"].Value);

                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        foreach (DateTime dateTime in radCalendar.SelectedDates)
                        {
                            employeeRoster.Date = Convert.ToDateTime(dateTime.Date);
                            employeeRoster.Month = Convert.ToInt32(dateTime.Date.Month);
                            employeeRoster.Year = Convert.ToInt32(dateTime.Date.Year);

                            db.UpdateEmployeeRouster(employeeRoster);
                            selectedEmpID = dgve.Cells["EmpNo"].Value.ToString();
                        }
                    }
                }



            }
            else
            {
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    employeeRoster.EmpNo = Convert.ToInt32(dgve.Cells["EmpNo"].Value);

                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        foreach (DateTime dateTime in radCalendar.SelectedDates)
                        {
                            employeeRoster.Date = Convert.ToDateTime(dateTime.Date);
                            employeeRoster.Month = Convert.ToInt32(dateTime.Date.Month);
                            employeeRoster.Year = Convert.ToInt32(dateTime.Date.Year);

                            db.UpdateEmployeeRouster(employeeRoster);
                            selectedEmpID = dgve.Cells["EmpNo"].Value.ToString();
                        }
                    }
                }

            }

            Helper.UpdateMessage("Roster");
            Clear();
            GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
        }

        private void cmbShift_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

            if (cmbShift.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                db.GetShiftTimings(cmbShift.SelectedValue, cmbTimeIn, cmbTimeOut);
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
            checkIfNightShift();
            employeeRoster = new EmployeeRoster
            {
                ShiftName = cmbShift.Text,
                ShiftId = Convert.ToInt32(cmbShift.SelectedValue),
                Shifttimein = Convert.ToDateTime(cmbTimeIn.Value),
                Shifttimeout = Convert.ToDateTime(cmbTimeOut.Value)
            };

            if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
            {
                Helper.CustomMessage("Please select Department\\nTo update the roster", "Department not Selected", RadMessageIcon.Exclamation);

            }
            else if (radCalendar.SelectedDates.Count <= 1)
            {
                DialogResult res = MessageBox.Show("Are you sure you want to update roster for a single day?",
                    "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (res == DialogResult.OK)
                {
                    foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                    {
                        employeeRoster.EmpNo = Convert.ToInt32(dgve.Cells["EmpNo"].Value);

                        if (dgve.Cells["chkSelect"].Value.ToString() == "On" &&
                            dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                        {
                            foreach (DateTime dateTime in radCalendar.SelectedDates)
                            {
                                employeeRoster.Date = Convert.ToDateTime(dateTime.Date);
                                employeeRoster.Month = Convert.ToInt32(dateTime.Date.Month);
                                employeeRoster.Year = Convert.ToInt32(dateTime.Date.Year);

                                db.UpdateEmployeeDayOFF(employeeRoster);
                                checkIfNightShift();
                                if (NightBeforedayOffList.ContainsKey(dateTime))
                                {
                                    db.UpdateEmployeeDayOFF(employeeRoster);
                                }

                            }
                        }
                    }

                    Helper.UpdateMessage("Roster");
                    Clear();
                    GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
                }
            }
            else
            {
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    employeeRoster.EmpNo = Convert.ToInt32(dgve.Cells["EmpNo"].Value);

                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        foreach (DateTime dateTime in radCalendar.SelectedDates)
                        {
                            employeeRoster.Date = Convert.ToDateTime(dateTime.Date);
                            employeeRoster.Month = Convert.ToInt32(dateTime.Date.Month);
                            employeeRoster.Year = Convert.ToInt32(dateTime.Date.Year);

                            db.UpdateEmployeeDayOFF(employeeRoster);
                            checkIfNightShift();
                            if (NightBeforedayOffList.ContainsKey(dateTime))
                            {
                                db.UpdateEmployeeDayOFF(employeeRoster);
                            }

                        }
                    }
                }

                Helper.UpdateMessage("Roster");
                Clear();
                GetAllRousterEmployeehwise(cmbMonth.SelectedValue, selectedEmpID);
            }

        }
        private void btnResetDayOFF_Click(object sender, EventArgs e)
        {

            if (cmbDeparment.SelectedIndex == -1 || cmbDeparment.Text == "Select" || cmbDeparment.Text == "SELECT")
            {
                Helper.CustomMessage("Please select Department\\nTo update the roster", "Department not Selected", RadMessageIcon.Exclamation);

            }
            else if (cmbLocationList.SelectedIndex == -1 || cmbLocationList.Text == "Select" || cmbLocationList.Text == "SELECT")
            {
                Helper.CustomMessage("Please select Location\\nTo update the roster", "Location not Selected", RadMessageIcon.Exclamation);

            }
            else
            {
                foreach (GridViewRowInfo dgve in radGridEmployee.Rows)
                {
                    if (dgve.Cells["chkSelect"].Value.ToString() == "On" && dgve.Cells["chkSelect"].Value.ToString() != string.Empty)
                    {
                        db.ResetEmployeeDayOFF(dgve.Cells["EmpNo"].Value.ToString(), DateTime.Now.Year, cmbMonth.SelectedValue);
                        Helper.CustomMessage("Day Off for the Roster has been Reset", "Sucess!", RadMessageIcon.Info);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbDeparment.SelectedValue.ToString() != "-1")
            {
                Print();
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Please select the Department");
            }

        }

        private void Print()
        {

            // System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            // ReportDocument rdc_do = new ReportDocument();
            // string time = DateTime.Now.ToShortTimeString();
            //
            // DataTable dtRoster = new DataTable();
            // DataTable dtShift = new DataTable();
            //
            // dtRoster = new Attendance().GetEmployeeRosterReport(MonthID:cmbMonth.SelectedValue.ToString(),departmentID:cmbDeparment.SelectedValue).Tables[0];
            // dtShift = new Attendance().GetEmployeeRosterReport(MonthID: cmbMonth.SelectedValue.ToString(), departmentID: cmbDeparment.SelectedValue).Tables[1];
            //
            // rdc_do = new ReportDocument();
            // try
            // {
            //
            //     rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + "rptEmployeeMonthlyRoster.rpt");
            //     rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";
            //
            //     rdc_do.SetDataSource(dtRoster);
            //     rdc_do.DataDefinition.FormulaFields["PrintedBy"].Text = "'" + Global.dtUserLoginInfo.Rows[0]["username"].ToString() + "'";
            //     rdc_do.Subreports["rptShift.rpt"].SetDataSource(dtShift);
            //     objReportViewer.crystalReportViewer1.ReportSource = rdc_do;
            //
            //     objReportViewer.ShowDialog();
            // }
            // catch (Exception ex)
            // {
            //     System.Windows.Forms.MessageBox.Show(ex.Message);
            //    
            // }
        }
    }
}
