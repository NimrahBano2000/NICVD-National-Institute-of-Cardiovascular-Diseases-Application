using HRMS.MasterSetup;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmEmployeeUpdate : MetroFramework.Forms.MetroForm
    {
        public static bool IsLoaded = false;
        int empID;
        List<string> SearchRetrievedValues = new List<string>();
        readonly string cs = Connection.FACEIDConnectionString.ConnectionString;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["userid"].ToString();
        private string loginUser = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        private Employee employee;
        private int flag = 0;
        private SqlCommand cmd;
        string TerminalName = System.Environment.MachineName;
        string pcname = Dns.GetHostName();
        SqlConnection conn = Connection.FACEIDConnectionString;
        private readonly string ip = frmLeave.GetLocalIPAddress();
        private DateTime joiningDate = new DateTime(2019, 1, 1);
        private string emp_status;
        private int empStatus;
        bool isPGActive;

        public frmEmployeeUpdate()
        {
            InitializeComponent();
        }
        public frmEmployeeUpdate(int menuID)
        {
            InitializeComponent();
        }

        private void frmEmployeeUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void clearAllFields()
        {
            PGCheck.Checked = false;
            picNoJoining.Visible = false;
            dtEmpJoinDate.Enabled = true;
            txtEmpID.Focus();
            txtEmpName.Text = "";
            cbEmpStatus.SelectedIndex = -1;
            cbDepartment.SelectedValue = -1;
            cmbLocation.SelectedValue = -1;
            cmbdesig.SelectedIndex = -1;
            cbEmpStatus.Text = "";
            cbDepartment.Text = "";
            cmbLocation.Text = "";
            cmbdesig.Text = "";

        }
        public void GetAllAssignLocation()
        {
            try
            {
                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("SELECT Location FROM tblLocationAllocated left join tblLocation " +
                                                "on tblLocationAllocated.LocationID = tblLocation.LocationID where UserID=" + loginID,
                    conn);
                reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    cbLocation.Items.Add(reader["Location"]);

                }

                cbLocation.SelectedIndex = 0;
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
        private void GetSatelliteLocation()
        {
            try
            {
                cmd = new SqlCommand("SELECT LocationID as [Value],Location AS [Key] from tblLocation Where IsActive = 1 and LocationID  != -1 order by [Location] asc", conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbLocation.DataSource = dt;
                cmbLocation.ValueMember = "Value";
                cmbLocation.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GetAllDepartments()
        {
            try
            {
                conn.Open();

                if (userType != "PG")
                {
                    try
                    {
                        cmd = new SqlCommand("usp_GetAllDepartment", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cbDepartment.DataSource = dt;
                        cbDepartment.ValueMember = "DepartmentID";
                        cbDepartment.DisplayMember = "DepartmentName";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    try
                    {
                        cmd = new SqlCommand("usp_GetAllPGDepartment", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        System.Data.DataTable dt = new System.Data.DataTable();
                        da.Fill(dt);
                        cbDepartment.DataSource = dt;
                        cbDepartment.ValueMember = "Value";
                        cbDepartment.DisplayMember = "Key";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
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
        }
        private void GetEmployeeStatus()
        {
            try
            {
                cmd = new SqlCommand("select  stauts as [Key],statusid AS [Value] from Emp_Status", conn);
                
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbEmpStatus.DataSource = dt;
                cbEmpStatus.ValueMember = "Value";
                cbEmpStatus.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void frmEmployeeUpdate_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllAssignLocation();
            GetEmployeeStatus();
            GetAllDepartments();
            GetSatelliteLocation();
            cbEmpStatus.SelectedIndex = -1;
            cbDepartment.SelectedValue = -1;
            cmbLocation.SelectedValue = -1;
            cmbdesig.SelectedIndex = -1;


        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnUpdateEmployee.Enabled = false;

            if (txtEmpID.Text == "")
            {
                clearAllFields();
            }
        }

        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (txtEmpID.Text == "")
                {
                    clearAllFields();
                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();
                    btnUpdateEmployee.Enabled = false;
                   
                }
                else
                {
                    empID = Int32.Parse(txtEmpID.Text);
                    if (DoEmployeeExists(empID))
                    {
                        clearAllFields();
                        btnUpdateEmployee.Enabled = true;
                        GetEmployeeDetailsByID(empID);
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
        private bool DoEmployeeExists(int empid)
        {
            try
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_GetEmployeeExists", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_nEmployeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        myMessageBox msg = new myMessageBox("Employee ID: " + txtEmpID.Text + " does not \nexists in the system.", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        clearAllFields();
                        flag = 0;

                        //txtLocation.Text = "Please update the location".ToUpper();
                    }
                    else
                    {
                        flag = 1;
                    }
                    conn.Close();
                }

                if (flag == 0)
                {
                    return false;
                }
                else return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return false;
            }

        }
        private bool GetEmployeeDetailsByID(int empid)
        {
            flag = 0;
            employee = new Employee(Int32.Parse(txtEmpID.Text));
            if (userType == "PG")
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("[usp_GetEmployeePGSection]", conn);

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();
                    cmbdesig.SelectedIndex = -1;

                    while (reader.Read())
                    {
                        if (cbLocation.Items.Contains(reader["Location"]))

                        {
                            employee.EmployeeName = reader["EmployeeName"].ToString().ToUpper();
                            employee.DesignationID = Convert.ToInt32(reader["DesignationId"]);
                            employee.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            employee.StatusID = Convert.ToInt32(reader["statusid"]);
                            employee.Join_Date = reader["statusdate"].ToString();
                            employee.LocationID = Convert.ToInt32(reader["locationID"]);
                            employee.IsPG = Convert.ToBoolean(reader["isPGActive"]);
                            employee.Terminal = reader["Terminal"].ToString();
                            employee.TerminalIP = reader["TerminalIP"].ToString();
                            employee.UpdateTerminal = reader["UpdatedTerminal"].ToString();
                            employee.UpdateTerminalIP = reader["UpdatedTerminalIP"].ToString();
                            employee.UpdatedBy = reader["UpdatedBy"].ToString();
                            employee.UpdatedOn = reader["UpdatedOn"].ToString();
                            if (reader["UpdatedOnScreen"].Equals(null))
                            {
                                employee.UpdateSource = "";
                            }
                            else employee.UpdateSource = reader["UpdatedOnScreen"].ToString();


                            txtEmpName.Text = employee.EmployeeName;
                            
                            if (isPGActive)
                            {
                                PGCheck.Checked = true;
                            }

                            if (reader["statusdate"] == DBNull.Value)
                            {
                                myMessageBox msg = new myMessageBox("Joining date for \n" + txtEmpName.Text + " \nis not entered in the system!\nSetting up a default value.", false);
                                msg.ShowDialog();
                                msg.Dispose();
                                picNoJoining.Visible = true;
                               dtEmpJoinDate.Value = joiningDate;
                            }
                            else
                            {
                                joiningDate = Convert.ToDateTime(reader["statusdate"]);
                                dtEmpJoinDate.Value = joiningDate;
                                dtEmpJoinDate.Enabled = false;
                            }
                        }
                        else
                        {
                            flag = 1;
                        }
                    }

                    cbDepartment.SelectedValue = employee.DepartmentID;
                    cbEmpStatus.SelectedValue = employee.StatusID;


                    if (!reader.HasRows || flag == 1)
                    {
                        return false;
                    }


                    conn.Close();


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }

                return true;
            }

            if (userType != "PG")
            {
                try
                {

                    conn.Open();
                    SqlCommand cmd = new SqlCommand("[usp_GetEmployeeforUpdate]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        if (cbLocation.Items.Contains(reader["Location"]))
                        {
                            employee.EmployeeName = reader["EmployeeName"].ToString().ToUpper();
                            employee.DesignationID = Convert.ToInt32(reader["DesignationId"]);
                            employee.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            employee.StatusID = Convert.ToInt32(reader["statusid"]);
                            employee.Join_Date = reader["statusdate"].ToString();
                            employee.LocationID = Convert.ToInt32(reader["locationID"]);
                            if (reader["isPGActive"] != null)
                            {
                                employee.IsPG = Convert.ToBoolean(reader["isPGActive"]);
                            }
                            employee.Terminal = reader["Terminal"].ToString();
                            employee.TerminalIP = reader["TerminalIP"].ToString();
                            employee.UpdateTerminal = reader["UpdatedTerminal"].ToString();
                            employee.UpdateTerminalIP = reader["UpdatedTerminalIP"].ToString();
                            employee.UpdatedBy = reader["UpdatedBy"].ToString();
                            employee.UpdatedOn = reader["UpdatedOn"].ToString();
                            if (reader["UpdatedOnScreen"].Equals(null))
                            {
                                employee.UpdateSource = "";
                            }
                            else employee.UpdateSource = reader["UpdatedOnScreen"].ToString();


                            txtEmpName.Text = reader["EmployeeName"].ToString().ToUpper();
                            cbDepartment.Text = reader["DepartmentName"].ToString().ToUpper();
                            cmbLocation.Text = reader["Location"].ToString();
                            cmbdesig.Text = reader["DesignationName"].ToString().ToUpper();
                            isPGActive = Convert.ToBoolean(reader["isPGActive"]);
                            empStatus = Convert.ToInt32(reader["statusid"]);
                            if (isPGActive == true)
                            {
                                PGCheck.Checked = true;
                            }

                            if (reader["statusdate"] != DBNull.Value)
                            {
                                joiningDate = Convert.ToDateTime(reader["statusdate"]);
                                dtEmpJoinDate.Enabled = false;
                                dtEmpJoinDate.Value = joiningDate;
                                picNoJoining.Visible = false;
                            }
                            else
                            {
                                myMessageBox msg = new myMessageBox("Joining date for \n" + txtEmpName.Text + " \nis not entered in the system.\nSetting up a default value.", false);
                                msg.ShowDialog();
                                msg.Dispose();
                                dtEmpJoinDate.Enabled = true;
                                dtEmpJoinDate.Value = joiningDate;
                                picNoJoining.Visible = true;
                                

                            }
                           
                        }
                        else
                        {
                            flag = 1;
                        }
                    }

                    cbEmpStatus.SelectedValue = empStatus;
                    if (!reader.HasRows || flag == 1)
                    {
                        myMessageBox msg = new myMessageBox("You dont have permission to view this \nuser. Emp: " + txtEmpID.Text + " belongs to a \ndifferent Location/Department.", false);
                        msg.ShowDialog();
                        txtEmpID.Text = "";
                        clearAllFields();
                        btnUpdateEmployee.Enabled = false;
                        return false;
                    }

                    conn.Close();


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
            return true;
        }
        private bool noChangesMadeforUpdate()
        {

            if (employee.DesignationID == Convert.ToInt32(cmbdesig.SelectedValue)
                && employee.DepartmentID == Convert.ToInt32(cbDepartment.SelectedValue)
                && employee.StatusID == empStatus
                && employee.Join_Date == dtEmpJoinDate.Value.ToString()
                && employee.LocationID == Convert.ToInt32(cmbLocation.SelectedValue)
                && employee.IsPG == PGCheck.Checked)
            {
                return true;
            }
            else return false;

        }

        private void UpdateHREmployee(int empid)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_saveHREmployeeforUpdate", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                //Common Attributes for both queries
                {
                    cmd.Parameters.AddWithValue("@employeeID", empid);
                    cmd.Parameters.AddWithValue("@EMPName", txtEmpName.Text);
                }

                //Parameters for EmployeeLogUpdate Table
                cmd.Parameters.AddWithValue("@Old_DesignationID", employee.DesignationID);
                cmd.Parameters.AddWithValue("@Old_DepartmentID", employee.DepartmentID);
                cmd.Parameters.AddWithValue("@Old_LocationID", employee.LocationID);
                cmd.Parameters.AddWithValue("@Old_StatusID", employee.StatusID);
                cmd.Parameters.AddWithValue("@Old_Join_Date", employee.Join_Date);
                cmd.Parameters.AddWithValue("@Old_IsPG", employee.IsPG);
                cmd.Parameters.AddWithValue("@Old_Terminal", employee.Terminal);
                cmd.Parameters.AddWithValue("@Old_TerminalIP", employee.TerminalIP);
                cmd.Parameters.AddWithValue("@Old_UpdateTerminal", employee.UpdateTerminal);
                cmd.Parameters.AddWithValue("@Old_UpdateTerminalIP", employee.UpdateTerminalIP);
                cmd.Parameters.AddWithValue("@Old_UpdatedBy", employee.UpdatedBy);
                cmd.Parameters.AddWithValue("@UpdateSource", employee.UpdateSource);

                //Parameters for Employee Table
                cmd.Parameters.AddWithValue("@Designation", cmbdesig.Text.Trim());

                //Adding Designation ID
                if (cmbdesig.SelectedValue == null)
                {
                    cmd.Parameters.AddWithValue("@DesignationID", employee.DesignationID);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DesignationID", cmbdesig.SelectedValue);
                }

                //Adding Department ID
                if (cbDepartment.SelectedValue == null)
                {
                    cmd.Parameters.AddWithValue("@DeptID", employee.DepartmentID);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DeptID", cbDepartment.SelectedValue);
                }
                //Adding Location ID
                if (cmbLocation.SelectedValue == null)
                {
                    cmd.Parameters.AddWithValue("@LocationID", employee.LocationID);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@LocationID", cmbLocation.SelectedValue.ToString());
                }
                
                cmd.Parameters.AddWithValue("@EMPStatus", cbEmpStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@JoinDate", dtEmpJoinDate.Value.Date);
                cmd.Parameters.AddWithValue("@TerminalName", TerminalName);
                cmd.Parameters.AddWithValue("@TerminalIP", GetIP());
                cmd.Parameters.AddWithValue("@UID", loginID);


                if (PGCheck.Checked == true)
                {
                    cmd.Parameters.AddWithValue("@PGStatus", 1);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PGStatus", 0);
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
        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();

            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);

            IPAddress[] addr = ipEntry.AddressList;

            return addr[addr.Length - 1].ToString();

        }
        private void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            if (noChangesMadeforUpdate())
            {
                myMessageBox msg = new myMessageBox("\nNo changes were made!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                if (cbDepartment.Text == "")
                {
                    myMessageBox depmsg = new myMessageBox("\nSelect Department", false);
                    depmsg.ShowDialog();
                    depmsg.Dispose();
                }
                else if (cmbdesig.Text == "" )//|| !cmbdesig.Items.Contains(cmbdesig.Text))
                {
                    myMessageBox desigmsg = new myMessageBox("\nSelect a valid Designation", false);
                    desigmsg.ShowDialog();
                    desigmsg.Dispose();
                    cmbdesig.Text = "";
                }
                else
                {
                    UpdateHREmployee(Int32.Parse(txtEmpID.Text));
                    myMessageBox msg = new myMessageBox("\nEmployee successfully Updated!", true);
                    msg.ShowDialog();
                    msg.Dispose();

                    clearAllFields();
                    txtEmpID.Text = "";
                    btnUpdateEmployee.Enabled = false;
                }
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cbDepartment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cbDepartment.Text != "System.Data.DataRowView")
            {
                GetDesignation(Convert.ToInt32(cbDepartment.SelectedValue));
            }
            
        }

        private void GetDesignation(int deptid)
        {
            try
            {
                cmd = new SqlCommand("select  DesignationName as [Value],id AS [Key] from Designation Where DepartmentID="+deptid, conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbdesig.DataSource = dt;
                cmbdesig.ValueMember = "Key";
                cmbdesig.DisplayMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            frmHelperSearch search = new frmHelperSearch("Search Employees", "select EmployeeID,empid as ID, EmployeeName as Name,DesignationName as Designation, DepartmentName as Department, Statusdate as [Joining Date] from Employee join Designation on Designation.id = DesignationId join Department on Department.DepartmentID = DepartmentID order by EmpID desc", conn);
            search.ShowDialog();
            if (search.searchValues != null)
            {
                if (search.searchValues.Count > 0)
                {
                    SearchRetrievedValues.Clear();
                    SearchRetrievedValues = search.searchValues;
                    empID= Convert.ToInt32(SearchRetrievedValues[0]);
                    txtEmpID.Text = empID.ToString();

                    clearAllFields();
                    btnUpdateEmployee.Enabled = true;
                    GetEmployeeDetailsByID(empID);
                }
                
            }

            search.Dispose();
        }
    }
}
