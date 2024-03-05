
using Security;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmEmployeeTransfer : FormExtention
    {
        SqlConnection conn = new SqlConnection() ;
        public static bool IsLoaded = false;
     

        private int employeeID = 0;
        public frmEmployeeTransfer()
        {
            InitializeComponent();
        }
        public frmEmployeeTransfer(int MenuID)
        {
            InitializeComponent();
        }

        private void frmEmployeeTransfer_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
        public static void FillCombo(RadDropDownList cb, int type)
        {
            ;//Connection.FACEIDConnectionString;
            try
            {  SqlConnection conn = new SqlConnection() ;
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void GetDepartment_Location()
        {
            try
            {
                conn.Open();
                {
                    
                    SqlCommand cmd = new SqlCommand("usp_GetDepartmentForEmpTransfer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empID", employeeID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lblHiringDept.Text = reader["DepartmentName"].ToString();
                        lblHiringLocation.Text = reader["Location"].ToString() + "  |";
                        lblEmpName.Text = reader["EmployeeName"].ToString();
                        if (lblOldDeptID.Text == "000")
                        {
                            lblOldDeptID.Text = reader["DepartmentID"].ToString();
                            lblOldLocationID.Text = reader["LocationID"].ToString();
                        }
                        
                    }
                    
                    
                }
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
        public void LoadTransferHistory(int emp)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetEmployeeTransfer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpID",emp);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
                dtTransferHistory.AutoGenerateColumns = false;
                dtTransferHistory.DataSource = dt;
                if (dt.Rows.Count != 0)
                {
                    lblOldDeptID.Text = dtTransferHistory.Rows[0].Cells[4].Value.ToString();
                    lblOldLocationID.Text = dtTransferHistory.Rows[0].Cells[5].Value.ToString();
                }
                else
                {
                    lblOldDeptID.Text = "000";
                }
                
                GetDepartment_Location();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void frmEmployeeTransfer_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            dtTransferDate.Value = DateTime.Today;
            FillCombo(cbTransferLocation,13); // Filling Locations
            cbTransferLocation.SelectedIndex = -1;
            FillCombo(cbTransferDept, 12); //FilingDepartments
            cbTransferDept.SelectedIndex = -1;
            txtEmpID.Focus();
        }
        private void SaveEmployeeTransfer(int emp)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_SaveEmployeeTransfer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empID", emp);
                
                cmd.Parameters.AddWithValue("@old_deptID",lblOldDeptID.Text );
                cmd.Parameters.AddWithValue("@old_locationID", lblOldLocationID.Text);
                cmd.Parameters.AddWithValue("@transfer_deptID", cbTransferDept.SelectedValue);
                cmd.Parameters.AddWithValue("@transfer_locationID", cbTransferLocation.SelectedValue);
                cmd.Parameters.AddWithValue("@transfer_date", dtTransferDate.Value.Date);


                //Audit Parameters
                //cmd.Parameters.AddWithValue("@Terminal", EmpPersonalInfo.pcname);
                //cmd.Parameters.AddWithValue("@TerminalIP", EmpPersonalInfo.ip);
                //cmd.Parameters.AddWithValue("@createdBy", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());

                cmd.ExecuteNonQuery();
                conn.Close();
                //myMessageBox msg;
                //msg = new myMessageBox("\nEmployee Transferred Successfully!", true);

                //msg.ShowDialog();
                //msg.Dispose();
                LoadTransferHistory(emp);
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message);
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
                    //myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    //message.ShowDialog();
                    //message.Dispose();
                    lblHiringDept.Text = "";
                    lblHiringLocation.Text = "";
                    lblEmpName.Text = "";
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    employeeID = Convert.ToInt32(txtEmpID.Text);
                    lblHiringDept.Text = "";
                    lblHiringLocation.Text = "";
                    lblEmpName.Text = "";
                    LoadTransferHistory(employeeID);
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

        private void metroButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (employeeID == 0)
            {
                //myMessageBox msg = new myMessageBox("\n\nSelect Employee First !", false);
                //msg.ShowDialog();
                //msg.Dispose();
            }
            else
            {
               if (cbTransferDept.SelectedIndex == -1 || cbTransferLocation.SelectedIndex ==-1)
                {
                    //myMessageBox msg = new myMessageBox("\n\nSelect Department and Location !", false);
                    //msg.ShowDialog();
                    //msg.Dispose();
                }
                else
                {
                    if (cbTransferDept.SelectedValue.ToString() == lblOldDeptID.Text
               && cbTransferLocation.SelectedValue.ToString() == lblOldLocationID.Text)
                    {
                        //myMessageBox msg = new myMessageBox("\n\nNo Changes were made !", false);
                        //msg.ShowDialog();
                        //msg.Dispose();
                    }
                    else
                    {
                        SaveEmployeeTransfer(employeeID);
                    }
                }
            }
            
        }
    }
}
