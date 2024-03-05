using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmModifyPLeaves : MetroFramework.Forms.MetroForm
    {
        SqlConnection conn = Connection.FACEIDConnectionString;
        string leaveID = "";
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private readonly string ip = GetLocalIPAddress();
        string pcname = Dns.GetHostName();
        
        
        public static bool IsLoaded = false;
        string empID = "";
        public frmModifyPLeaves()
        {
            InitializeComponent();
        }

        public frmModifyPLeaves(int menuID)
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
                        
                        while (reader.Read())
                        {
                            lblEmpName.Text = reader["EmployeeName"].ToString();
                            lblEmpDesig.Text = reader["designationname"].ToString();
                            lblEmpDept.Text = reader["departmentname"].ToString();
                        }
                        
                    }
                    else
                    {
                        
                        lblEmpName.Text = "Employee not Found";
                        lblEmpDesig.Text = "";
                        lblEmpDept.Text = "";
                        flag = false;
                        
                    }
                    btnUpdate.Enabled = false;
                    btnPlus.Enabled = false;
                    btnMinus.Enabled = false;
                    lblDays.Text = "";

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
                SqlCommand cmd = new SqlCommand("usp_GetEmplooyee_PL", conn);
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

        private void SaveUpdatePLeaves()
        {
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_UpdatePL_days", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@leaveID", leaveID);
                    cmd.Parameters.AddWithValue("@days", lblDays.Text);

                    //Audit Parameters
                    cmd.Parameters.AddWithValue("@userid", Global.dtUserLoginInfo.Rows[0]["userid"].ToString()); 
                    cmd.Parameters.AddWithValue("@UpdatingUser", loginID);
                    cmd.Parameters.AddWithValue("@UpdatePC", pcname);
                    cmd.Parameters.AddWithValue("@UpdatePC_IP", ip);

                    cmd.ExecuteNonQuery();
                    conn.Close();
                    myMessageBox msg;
                    msg = new myMessageBox("\nPL Updated Successfully!", true);

                    msg.ShowDialog();
                    msg.Dispose();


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
            btnMinus.Enabled = false;
            btnPlus.Enabled = false;
            btnUpdate.Enabled = false;
            this.ActiveControl = txtEmpID;
        }

        private void frmDeleteLeaveRemapped_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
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
                string leaveDays = dgvLeavesGrid.Rows[e.RowIndex].Cells[5].Value.ToString();
                string leaveStarts = dgvLeavesGrid.Rows[e.RowIndex].Cells[3].Value.ToString();
                
                
                lblDays.Text = leaveDays;
                btnMinus.Enabled = true;
                btnPlus.Enabled = true;
                btnUpdate.Enabled = true;


                lblModifyLeave.Text = "on " + leaveStarts;

            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show("This Row is only for sorting");
            }
             
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            int counter = Int32.Parse(lblDays.Text);
            if (counter == 4)
            {
                btnMinus.Enabled = false;
            }
            else
            {
                --counter;
                lblDays.Text = counter.ToString();
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            int counter = Int32.Parse(lblDays.Text);
            if (counter >=4)
            {
                btnMinus.Enabled = true;
            }
            
            ++counter;
            lblDays.Text = counter.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveUpdatePLeaves();
            LoadPLeavesBalance(empID);
            
        }
    }
}
