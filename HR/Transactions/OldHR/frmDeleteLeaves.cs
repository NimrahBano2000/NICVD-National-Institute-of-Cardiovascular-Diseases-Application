using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmDeleteLeaves : Form
    {
        SqlConnection conn = Connection.FACEIDConnectionString;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        private static int loginUserID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
        private readonly string ip = GetLocalIPAddress();
        string pcname = Dns.GetHostName();
        private int flag = 0;
        private int monthNumber;
        public static bool IsLoaded = false;

        public enum Month
        {
            January = 1,
            February = 2,
            March = 3,
            April = 4,
            May = 5,
            June = 6,
            July = 7,
            August = 8,
            September = 9,
            October = 10,
            November = 11,
            December = 12
        }


        public frmDeleteLeaves()
        {
            InitializeComponent();
        }
        public frmDeleteLeaves(int MenuID)
        {
            InitializeComponent();
        }

        public static string GetLocalIPAddress()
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

        private void GetYearMonthAndLeaveType()
        {
            //Year Section
            DateTime current = DateTime.Now;
            var yearnow = current.Year;

            cbYear.Items.Clear();

            for (int i = yearnow; i >= yearnow - 1; i--)
            {
                cbYear.Items.Add(i);
            }
            cbYear.Items.Add("ALL");
            cbYear.SelectedIndex = 0;

            //Month Section
            cbMonth.DataSource = Enum.GetValues(typeof(Month));


            //Leave Type Section
            try
            {
                conn.Open();
                SqlCommand cmd =
                    new SqlCommand(
                        "select leavetype from tblLeaveType",
                        conn);
                SqlDataReader reader = cmd.ExecuteReader();
                cbLeaveType.Items.Clear();
                while (reader.Read())
                {
                    cbLeaveType.Items.Add(reader["leavetype"]);
                }

                cbLeaveType.Items.Remove("HUSBAND DEATH");
                cbLeaveType.Items.Add("ALL");
                cbLeaveType.SelectedIndex = 6;

                if (userType == "PG")
                {
                    cbLeaveType.Items.Remove("P-LEAVE");
                    cbLeaveType.SelectedIndex = 5;
                }
            }
            finally
            {
                conn.Close();
            }
            
        }

        private void frmDeleteLeaves_Load(object sender, EventArgs e)
        {
            GetYearMonthAndLeaveType();
            GetAllAssignLocation();
            IsLoaded = true;
            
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
                    if (GetNameAndDepartment(userType))
                    {
                        PopulateLeaveData();
                        pictureBox2.Visible = true;
                    }
                    else
                    {
                        myMessageBox msg = new myMessageBox("You are not allowed to view or cancel\n leaves for this Employee",false);
                        msg.ShowDialog();
                        msg.Dispose();
                        txtEmpID.Text = "";
                        dataGridView1.Hide();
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

        void PopulateLeaveData()
        {
           try
            {
                lblEmpty.Visible = false;
                dataGridView1.Show();
                conn.Open();
                SqlDataAdapter data = new SqlDataAdapter("usp_GetLeaveForCancel", conn);
                data.SelectCommand.CommandType = CommandType.StoredProcedure;
                data.SelectCommand.Parameters.Add("@EmployeeID", txtEmpID.Text);
                data.SelectCommand.Parameters.Add("@LeaveType", cbLeaveType.Text);

                Array enumValueArray = Enum.GetValues(typeof(Month));
                foreach (int enumValue in enumValueArray)
                {
                    if (Enum.GetName(typeof(Month), enumValue) == cbMonth.Text)
                        monthNumber = enumValue;
                }

                
                if (cbMonth.Enabled == false)
                {
                   
                    data.SelectCommand.Parameters.Add("@Year", 1947);
                    data.SelectCommand.Parameters.Add("@Month", 13);
                }
                else
                {
                    data.SelectCommand.Parameters.Add("@Year", cbYear.Text);
                    data.SelectCommand.Parameters.Add("@Month", monthNumber);
                }
                
                DataTable dt = new DataTable();
                data.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.AutoGenerateColumns = false;
                

                if (dataGridView1.Rows == null || dataGridView1.Rows.Count == 0)
                {
                    lblEmpty.Visible = true;
                }

            }
            finally
            {
                conn.Close();
            }
        }

        private void LeaveCancellation(int leave)
        {
            try 
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_LeaveCancellationExecution", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@leaveID", leave);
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

        public void GetAllAssignLocation()
        {
            try
            {
                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("SELECT Location FROM tblLocationAllocated left join tblLocation " +
                                                "on tblLocationAllocated.LocationID = tblLocation.LocationID where UserID=" + loginUserID,
                    conn);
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
        bool GetNameAndDepartment(string usertype)
        {
            flag = 0;
            if (usertype == "PG")
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("[usp_GetEmployeePGSection]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        if (cbLocation.Items.Contains(reader["Location"]))
                        {
                            lblEmployee.Text = reader["EmployeeName"].ToString().ToUpper();
                            lblEmployee.Text += " - " + reader["DepartmentName"].ToString().ToUpper();
                        }
                        else
                        {
                            flag = 1;
                        }
                    }

                    if (!reader.HasRows || flag==1)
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
            else
            {
                try
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("[usp_GetEmployeeDetails]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", txtEmpID.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        if (cbLocation.Items.Contains(reader["Location"]))
                        {
                            lblEmployee.Text = reader["EmployeeName"].ToString().ToUpper();
                            lblEmployee.Text += " - " + reader["DepartmentName"].ToString().ToUpper();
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
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (cbYear.Text != "ALL")
            {
                
                var leaveID = dataGridView1.Rows[e.RowIndex].Cells[0].Value;
                var leaveType = dataGridView1.Rows[e.RowIndex].Cells[2].Value;
                int leaveDays = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[5].Value);
                string dayvariable = "Day";
                if (leaveDays > 1)
                {
                    dayvariable = "Days";
                }

                DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to cancel " + leaveDays + " " + dayvariable + " " + leaveType + " for Employee: " + txtEmpID.Text,
                    "Confirmation",
                    MessageBoxButtons.YesNo);
                if (confirmSave == DialogResult.Yes)
                {
                    LeaveCancellation(Convert.ToInt32(leaveID));
                    myMessageBox msg = new myMessageBox("\nLeave cancelled succesfully", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    dataGridView1.DataSource = null;
                    PopulateLeaveData();
                }
            }
            
        }

        private void cbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateUserCheck();
        }

        private void cbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbYear.Text == "ALL")
            {
                cbMonth.Enabled = false;
                lblReadonly.Visible = true;
                cbLeaveType.Text = "P-LEAVE";
                dataGridView1.ScrollBars = ScrollBars.Vertical;
                ValidateUserCheck();
            }
            else
            {
                cbMonth.Enabled = true;
               lblReadonly.Visible = false;
                dataGridView1.ScrollBars = ScrollBars.None;
                ValidateUserCheck();
            }
            
        }

        private void cbLeaveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateUserCheck();
        }

        private void frmDeleteLeaves_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void ValidateUserCheck()
        {
            if (GetNameAndDepartment(userType))
            {
                PopulateLeaveData();
                pictureBox2.Visible = true;
            }
            else
            {
                txtEmpID.Text = "";
                dataGridView1.Hide();
                lblEmployee.Text = "";
                pictureBox2.Visible = false;
            }
            
        }
    }
}
