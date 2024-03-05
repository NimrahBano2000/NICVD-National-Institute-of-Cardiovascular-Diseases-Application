using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmDeleteLeaveRemapped : MetroFramework.Forms.MetroForm
    {
        SqlConnection conn = Connection.FACEIDConnectionString;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private static int loginUserID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        private readonly string ip = GetLocalIPAddress();
        string pcname = Dns.GetHostName();
        private int flag = 0;
        bool isYes;
        string deleteReason;
        private int monthNumber;
        public static bool IsLoaded = false;
        string empID = "";
        public frmDeleteLeaveRemapped()
        {
            InitializeComponent();
        }

        public frmDeleteLeaveRemapped(int menuID)
        {
            InitializeComponent();
        }

        private void LoadAllLeaves(string empid)
        {
            dgvLeavesGrid.DataSource = null;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select id,leavetype, startdate,enddate,totaldays,DATENAME(month,startdate) as Month,YEAR (startdate) as Year, username from leave where empid=" + empid+"order by id desc", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeavesGrid.AutoGenerateColumns = false;
                dgvLeavesGrid.DataSource = dt;

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        bool GetNameAndDepartment()
        {
            flag = 0;
            try
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                SqlCommand cmd;

                if (userType == "PG")
                {
                    cmd = new SqlCommand("usp_GetEmployeePGSection", conn);
                }
                else
                {
                    cmd = new SqlCommand("usp_GetEmployeeDetails", conn);
                }
                
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", empID);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (cbLocation.Items.Contains(reader["Location"]))
                    {
                        lblEmployee.Text = reader["EmployeeName"].ToString().ToUpper();
                        lblEmployee.Text += " - " + reader["departmentName"].ToString().ToUpper();
                    }
                    else
                    {
                        flag = 1;
                    }
                }

                if (!reader.HasRows || flag == 1)
                {
                    return false;
                }
            }
            finally
            {
                conn.Close();
            }

            return true;
            
        }

        private static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }
        public void GetAllAssignLocation()
        {
            try
            {
                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("SELECT Location FROM tblLocationAllocated left join tblLocation " +
                                                "on tblLocationAllocated.LocationID = tblLocation.LocationID where UserID=64" //+ loginUserID,
                    ,conn);
                reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    cbLocation.Items.Add(reader["Location"]);

                }

                cbLocation.SelectedIndex = 0;
            }
            finally
            {
                conn.Close();
            }

        }
        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (txtEmpID.Text == "")
                {
                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();

                }
                else
                {
                    empID = txtEmpID.Text;
                    if (GetNameAndDepartment())
                    {
                        LoadAllLeaves(empID);
                        dgvLeavesGrid.Show();
                        pictureBox2.Visible = true;
                    }
                    else
                    {
                        myMessageBox msg = new myMessageBox("You are not allowed to view or cancel\n leaves for this Employee", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        txtEmpID.Text = "";
                        dgvLeavesGrid.Hide();
                        lblEmployee.Text = "";
                        pictureBox2.Visible = false;
                    }
                }
            }
        }

        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void frmDeleteLeaveRemapped_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllAssignLocation();
            this.ActiveControl = txtEmpID;
        }

        private void frmDeleteLeaveRemapped_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void LeaveCancellation(int leave)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_LeaveCancellationExecution", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@leaveID", leave);
                cmd.Parameters.AddWithValue("@reason", deleteReason);
                cmd.Parameters.AddWithValue("@CancellingUser", loginID);
                cmd.Parameters.AddWithValue("@CancelPC", pcname);
                cmd.Parameters.AddWithValue("@CancelPC_IP", ip);
                cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvLeavesGrid_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                var leaveID = dgvLeavesGrid.Rows[e.RowIndex].Cells[0].Value;
                var leaveType = dgvLeavesGrid.Rows[e.RowIndex].Cells[1].Value;
                int leaveDays = Convert.ToInt32(dgvLeavesGrid.Rows[e.RowIndex].Cells[6].Value);
                string dayvariable = "Day";
                if (leaveDays > 1)
                {
                    dayvariable = "Days";
                }

                myInputBox input = new myInputBox();
                input.ShowDialog();
                isYes = input.isOK;
                deleteReason = input.reason;
                input.Dispose();

                if (isYes && deleteReason != "")
                {
                    //DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to cancel " + leaveDays + " " + dayvariable + " " + leaveType + " for Employee: " + txtEmpID.Text,
                    //"Confirmation",
                    //MessageBoxButtons.YesNo);
                    //if (confirmSave == DialogResult.Yes)
                    //{

                    LeaveCancellation(Convert.ToInt32(leaveID));
                    myMessageBox msg = new myMessageBox("\nLeave cancelled succesfully", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    dgvLeavesGrid.DataSource = null;
                    LoadAllLeaves(empID);
                    //}
                }

                
  
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show("This Row is only for sorting, to delete leave double click below");
            }
             
        }
    }
}
