using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmDutyTransfer : Form
    {
        private string dutyDoctor;
        object recordFound;
        private readonly string ip = frmLeave.GetLocalIPAddress();
        private DateTime current = DateTime.Now;
        private int yearnow;
        private int noOfLeaves = 0;
        private int doctorID;
        private string fromDate;
        private string toDate;
        string pcname = Dns.GetHostName();
        private int transferID;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();

        string GetNameAndDepartment(int id)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetEmployeePGSection", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", id);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dutyDoctor = reader["EmployeeName"].ToString().ToUpper();
                    dutyDoctor += " - " + reader["Description"].ToString().ToUpper();
                }

                if (reader.HasRows == false)
                {
                    dutyDoctor = null;
                }
                
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return dutyDoctor;
        }
        public bool CheckDuplicateLeaveEntry()
        {
            yearnow = current.Year;
            string lastrecord_totaldays = "";
            DateTime lastRecord_startdate = new DateTime(yearnow - 2, 1, 1);
            DateTime lastRecord_enddate = new DateTime(yearnow - 2, 12, 31);
            string lastrecord_leaveType = "";

            //This checks the entry from the last record from Database
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {

                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("usp_getDuplicateLeaveEntry", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);


                reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    lastrecord_totaldays = reader["totaldays"].ToString();
                    lastrecord_leaveType = reader["leavetype"].ToString();
                    string startDate = reader["startdate"].ToString();
                    lastRecord_startdate = Convert.ToDateTime(startDate);
                    string endDate = reader["enddate"].ToString().ToString();
                    lastRecord_enddate = Convert.ToDateTime(endDate);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }


            if (
                //Checking duplicate entry from last leave
                lastrecord_totaldays == noOfLeaves.ToString() &&
                lastRecord_startdate.Date == dtLeaveFrom.Value.Date &&
                lastRecord_enddate.Date == dtLeaveTo.Value.Date ||

                //Checking in between leaves taken 
                dtLeaveFrom.Value.Date >= lastRecord_startdate.Date &&
                dtLeaveTo.Value.Date <= lastRecord_enddate.Date ||

            //Checking intercepting leaves from last leave
                dtLeaveFrom.Value.Date <= lastRecord_startdate.Date &&
                dtLeaveTo.Value.Date >= lastRecord_enddate.Date)
            {
                return true;
            }

            return false;
        }

        public bool HistoricLeaveEntry()
        {
           
            //This checks the entry from historic leaves

            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("usp_isHistoricLeaveEntry", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartingDate", dtLeaveFrom.Value.Date.ToString());
                cmd.Parameters.AddWithValue("@EndingDate", dtLeaveTo.Value.Date.ToString());
                cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);

                recordFound = cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }


            if (recordFound != null)
            {
                return true;
            }
            else return false;
        }

        public frmDutyTransfer(int empid)
        {
            InitializeComponent();
            doctorID = empid;
        }


        public frmDutyTransfer()
        {
            InitializeComponent();
          
        }

       

        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (txtEmpID.Text == "")
                {
                    myMessageBox message = new myMessageBox("\nPrimary Duty Doctor Employment\nNumber cant be left blank", false);
                    message.ShowDialog();
                    message.Dispose();
                    //lblDutyDoctor.Text = "";
                    lblDutyDoctor.Visible = false;
                }
                else
                {
                    doctorID = Convert.ToInt32(txtEmpID.Text);
                    string docname = GetNameAndDepartment(doctorID);
                    if (dutyDoctor == null)
                    {
                        myMessageBox msg = new myMessageBox("\nNo Record Found",false);
                        msg.ShowDialog();
                        msg.Dispose();
                        lblDutyDoctor.Text = "";
                        txtEmpID.Text = "";
                    }
                    else
                    {
                        lblDutyDoctor.Text = docname;
                        lblDutyDoctor.Visible = true;
                    }
                  
                    
                }
            }

        }
        //354
        private void txtTransferDocID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (txtTransferDocID.Text == "")
                {
                    myMessageBox msg = new myMessageBox("\nPlease input the doctor name\nwho will be doing duty instead", false);
                    msg.ShowDialog();
                    msg.Dispose();
                    //lblTransferDoctor.Text = "";
                    lblTransferDoctor.Visible = false;
                }
                else
                {
                    
                    transferID = Convert.ToInt32(txtTransferDocID.Text);
                    
                    string transfername= GetNameAndDepartment(transferID);
                    if (dutyDoctor == null)
                    {
                        myMessageBox msg = new myMessageBox("\nNo Record Found", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        lblTransferDoctor.Text = "";
                        txtTransferDocID.Text = "";
                    }
                    else
                    {
                        
                        lblTransferDoctor.Text = transfername;
                        lblTransferDoctor.Visible = true;
                    }
                    
                  
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtEmpID.Text == "" || txtTransferDocID.Text == "")
            {
                myMessageBox msg = new myMessageBox("\nCant save blank information",false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                if (CheckDuplicateLeaveEntry() == true || HistoricLeaveEntry() == true)
                {
                    myMessageBox message = new myMessageBox("Leaves for the mentioned dates \nhave already been entered", false);
                    message.ShowDialog();
                    message.Dispose();
                    txtEmpID.Text = "";
                    txtTransferDocID.Text = "";
                    lblDutyDoctor.Visible = false;
                    lblTransferDoctor.Visible = false;
                    txtNotes.Text = "";
                    this.ActiveControl = txtEmpID;
                }
                else
                {
                    if (dtLeaveTo.Value.Date < dtLeaveFrom.Value.Date)
                    {
                        myMessageBox msg = new myMessageBox("\nInvalid date selected \nPlease select proper date!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    else
                    {
                        SaveDutyTransfer();
                        myMessageBox msg = new myMessageBox("\nDoctor Duty Transfer Saved ", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        this.Close();
                    }
                   
                }
            }
    
        }

        private void SaveDutyTransfer()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                fromDate = dtLeaveFrom.Text;
                toDate = dtLeaveTo.Text;
                SqlCommand cmd = new SqlCommand("usp_saveDocDutyTransfer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);
                cmd.Parameters.AddWithValue("@User", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@PCName", pcname);
                cmd.Parameters.AddWithValue("@ip", ip);

                cmd.Parameters.AddWithValue("@TransferEmployeeID", txtTransferDocID.Text);
                cmd.Parameters.AddWithValue("@TransferEmployeeName", lblTransferDoctor.Text);

                if (txtNotes.Text == "")
                {
                    cmd.Parameters.AddWithValue("@transferNotes", "");
                }
                else
                {
                    cmd.Parameters.AddWithValue("@transferNotes", txtNotes.Text);
                }


                cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void frmDutyTransfer_Load(object sender, EventArgs e)
        {
            txtEmpID.Text = doctorID.ToString();
            lblDutyDoctor.Text = GetNameAndDepartment(doctorID);
            lblDutyDoctor.Visible = true;
            this.ActiveControl = txtTransferDocID;

        }
    }
}
