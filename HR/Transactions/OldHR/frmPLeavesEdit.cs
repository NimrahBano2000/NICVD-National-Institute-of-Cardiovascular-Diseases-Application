using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmPLeavesEdit : MetroFramework.Forms.MetroForm
    {
        SqlConnection conn = Connection.FACEIDConnectionString;
        string leaveID = "";
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private readonly string ip = GetLocalIPAddress();
        string pcname = Dns.GetHostName();
        
        
        public static bool IsLoaded = false;
        string empID = "";
        public frmPLeavesEdit()
        {
            InitializeComponent();
        }

        public frmPLeavesEdit(int menuID)
        {
            InitializeComponent();
        }
        public bool GetEmployeeInfo(string empid)
        {
            try
            {
                bool flag = false;
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_GetEmployeeDetails", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        flag = true;
                        btnUpdate.Enabled = true;
                        while (reader.Read())
                        {
                            lblEmpName.Text = reader["EmployeeName"].ToString();
                            lblEmpDesig.Text = reader["Designation"].ToString();
                            lblEmpDept.Text = reader["description"].ToString();
                        }
                        
                    }
                    else
                    {
                        btnUpdate.Enabled = false;
                        lblEmpName.Text = "Employee not Found";
                        lblEmpDesig.Text = "";
                        lblEmpDept.Text = "";
                        flag = false;
                        
                    }

                    
                    return flag;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return false;
            }
            finally
            {
                conn.Close();
            }
        }
        private void LoadPLeavesBalance(string empid)
        {
            dgvLeavesGrid.DataSource = null;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetEmplooyee_PLBalance", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", empid);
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
                    txtChangePL.Text = "";
                    //lblEmpDept.Text = ""; 
                    //lblEmpDesig.Text = "";
                    //lblEmpName.Text = "";
                    lblModifyLeave.Text = "";
                    leaveID = "";
                    empID = txtEmpID.Text;
                    if (GetEmployeeInfo(empID))
                    {
                        LoadPLeavesBalance(empID);
                        GetPL_Balance(empID);
                        dgvLeavesGrid.Show();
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
            lblEmpDept.Text = "";
            lblEmpDesig.Text = "";
            lblEmpName.Text = "";
            lblModifyLeave.Text = "";
            this.ActiveControl = txtEmpID;
        }

        private void frmDeleteLeaveRemapped_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void UpdatePlBalance(int leave)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_UpdateEmplooyee_PLBalance", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@leaveID", leave);
                cmd.Parameters.AddWithValue("@updatePl", txtChangePL.Text);
                cmd.Parameters.AddWithValue("@updateTerminal", pcname);
                cmd.Parameters.AddWithValue("@updateTerminalIP", ip);
                cmd.Parameters.AddWithValue("@updatedByID", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        private void GetPL_Balance(string empid)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select sum(PL_Earned) from tblEmployeePLBalance where employeeid=" + empid, conn);
                txtPlBal.Text = cmd.ExecuteScalar().ToString();
                cmd.Dispose();

            }
            catch (Exception exception)
            {
                myMessageBox msg = new myMessageBox(exception.Message, false);
                msg.ShowDialog();
                msg.Dispose();
               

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
                leaveID = dgvLeavesGrid.Rows[e.RowIndex].Cells[0].Value.ToString();
                string leaveDays = dgvLeavesGrid.Rows[e.RowIndex].Cells[3].Value.ToString();
                string leaveMonth = dgvLeavesGrid.Rows[e.RowIndex].Cells[1].Value.ToString()+ ", ";
                string leaveYear = dgvLeavesGrid.Rows[e.RowIndex].Cells[2].Value.ToString();
                if (leaveDays == "4")
                {
                    txtChangePL.Text = "0";
                }else txtChangePL.Text = "4";

                lblModifyLeave.Text = "for " + leaveMonth + leaveYear;

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show("This Row is only for sorting, to delete leave double click below");
            }
             
        }

        private void radButton1_Click(object sender, EventArgs e)
        {

            if (txtChangePL.Text != "" && leaveID != "")
            {
                UpdatePlBalance(Convert.ToInt32(leaveID));
                myMessageBox msg = new myMessageBox("\nPL Earned updated succesfully", true);
                msg.ShowDialog();
                msg.Dispose();
                dgvLeavesGrid.DataSource = null;
                LoadPLeavesBalance(empID);
                txtChangePL.Text = "";
                leaveID = "";
            }
            else
            {
                myMessageBox msg = new myMessageBox("\nSelect PL First to continue", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            
        }
    }
}
