using HRMS.Classes.Employee_Registeration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Telerik.WinControls.UI;

namespace HRMS
{
    public partial class frmEmployeeRoster : MetroFramework.Forms.MetroForm
    {
        public static bool IsLoaded = false;
        private int employeeID;
        int yearnow;
        
        
        SqlConnection conn = Connection.FACEIDConnectionString;


        public static void FillCombo(RadDropDownList cb, int type)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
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

        public frmEmployeeRoster()
        {
            InitializeComponent();
        }
        public frmEmployeeRoster(int menuID)
        {
            InitializeComponent();
        }
        private void GetAllDepartment(int loginuser)
        {
            DataTable dtDepartment = new DataTable();
            DataRow dr;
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
            cmbDeptList.DataSource = dtDepartment;
            cmbDeptList.ValueMember = "DepartmentID";
            cmbDeptList.DisplayMember = "Description";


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

        private void frmProbationScreen_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            
            //FillCombo(cmbDeptList, 12);
            int loginUser = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
            GetAllDepartment(loginUser);
            GetAllLocation(loginUser);

            FillCombo(cbMonth,21);
            FillCombo(cbShiftName, 22);
            cbMonth.SelectedValue = DateTime.Now.Month;
            //Year
            DateTime current = DateTime.Now;
            yearnow = current.Year;

            cbYear.Items.Clear();

            for (int i = yearnow; i <= yearnow+1 ; i++)
            {
                
                cbYear.Items.Add(i.ToString());
            }

            cbYear.SelectedValue = yearnow.ToString();

            cbDays.Items.Add("Monday");
            cbDays.Items.Add("Tuesday");
            cbDays.Items.Add("Wednesday");
            cbDays.Items.Add("Thursday");
            cbDays.Items.Add("Friday");
            cbDays.Items.Add("Saturday");
            cbDays.Items.Add("Sunday");
            cbDays.SelectedValue = "Sunday";
            txtEmpID.Focus();
        
        }
        

        public void GetEmployeeInfo(int loginUser)
        {
            try
            {
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_GetDepartmentForEmpTransferForRoster", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empID", employeeID);
                    cmd.Parameters.AddWithValue("@userid", loginUser);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            radLabel3.Text = reader["DepartmentName"].ToString();
                            radLabel2.Text = reader["Designation"].ToString();
                            radLabel1.Text = reader["EmployeeName"].ToString();

                        }
                    }
                    else
                    {
                        radLabel3.Text = "Data not Updated";
                        radLabel2.Text = "Data not Updated";
                        radLabel1.Text = "Data not Updated";
                        btnSave.Enabled = false;

                    }
                    conn.Close();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InsertEmpRoster()
        {
            {
                DateTime time_in = DateTime.Parse(dtShiftIN.Value.ToString());
                DateTime time_out = DateTime.Parse(dtShiftOUT.Value.ToString());
                DateTime justDate = new DateTime(Convert.ToInt32(cbYear.Text), Convert.ToInt32(cbMonth.SelectedValue), 1);

                try
                {
                    conn.Open();
                    
                    SqlCommand cmd = new SqlCommand("usp_InsertMonthEmployeeRoster", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empid", employeeID);
                    cmd.Parameters.AddWithValue("@month", cbMonth.SelectedValue);
                    cmd.Parameters.AddWithValue("@SHIFT", cbShiftName.Text);
                    cmd.Parameters.AddWithValue("@ShiftID", cbShiftName.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@date", justDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@year", cbYear.Text);
                    cmd.Parameters.AddWithValue("@dayOFF", cbDays.Text);
                    cmd.Parameters.AddWithValue("@in", time_in.ToString("HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@out", time_out.ToString("HH:mm:ss"));

                    cmd.Parameters.AddWithValue("@Terminal", EmpPersonalInfo.pcname);
                    cmd.Parameters.AddWithValue("@TerminalIP", EmpPersonalInfo.ip);
                    cmd.Parameters.AddWithValue("@createdByID", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());

                    cmd.ExecuteNonQuery();
                    conn.Close();
                    myMessageBox msg;
                    msg = new myMessageBox("\nRoster Inserted Successfully!", true);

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

        private void frmProbationScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }


        private void txtEmpId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmpID.Text == "")
                {
                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();
                    btnSave.Enabled = false;
                }
                else
                {
                    lblLastProbation.Text = "";
                    btnSave.Enabled = true;
                    employeeID = Convert.ToInt32(txtEmpID.Text);
                    GetEmployeeInfo(Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]));
                    radLabel1.Visible = true;
                    radLabel2.Visible = true;
                    radLabel3.Visible = true;

                }
            }
        }

        

        private void txtEmpId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

       

        private void switchMode_ValueChanged(object sender, EventArgs e)
        {
            if (switchMode.Value == true )
            {
                lblDept.Visible = false;
                lblLoc.Visible = false;
                cmbDeptList.Visible = false;
                cmbLocationList.Visible = false;
                
                panelEmp.Visible = true;
                gridPanel.Visible = true;
                

            }
            else
            {
                lblDept.Visible = true;
                lblLoc.Visible = true;
                cmbDeptList.Visible = true;
                cmbLocationList.Visible = true;

                panelEmp.Visible = false;
                gridPanel.Visible = false;
                LoadMissingRosterListDept(cmbDeptList.SelectedValue.ToString(), cmbLocationList.SelectedValue.ToString());
                LoadRosterListForDept(cmbDeptList.SelectedValue.ToString(), cmbLocationList.SelectedValue.ToString());
            }
        }

       



        public void LoadMissingRosterListDept(string deptid, string locid)
        {
            dgvDeptEmployeesMissing.DataSource = null;
            dgvDeptEmployeesMissing.Rows.Clear();

            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetMonthlyMissingRosterForDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@deptID", deptid);
                cmd.Parameters.AddWithValue("@locID", locid);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
                dgvDeptEmployeesMissing.AutoGenerateColumns = false;
                dgvDeptEmployeesMissing.DataSource = dt;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadRosterListForDept(string deptid, string locid)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetMonthlyRosterForDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@deptID", deptid);
                cmd.Parameters.AddWithValue("@locID", locid);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
                dgvDeptEmployeesOn.AutoGenerateColumns = false;
                dgvDeptEmployeesOn.DataSource = dt;
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbDeptList_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        
        {
            if (switchMode.Value == false)
            {
                LoadMissingRosterListDept(cmbDeptList.SelectedValue.ToString(), cmbLocationList.SelectedValue.ToString());
                LoadRosterListForDept(cmbDeptList.SelectedValue.ToString(), cmbLocationList.SelectedValue.ToString());
            }
        }

        private void dgvDeptEmployeesMissing_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (panelEmp.Visible ==false)
                {
                    employeeID = Convert.ToInt32(dgvDeptEmployeesMissing.Rows[e.RowIndex].Cells[0].Value);
                    txtEmpID.Text = employeeID.ToString();
                    switchMode.Value = true;
                    btnSave.Enabled = true;
                    GetEmployeeInfo(Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]));
                    radLabel1.Visible = true;
                    radLabel2.Visible = true;
                    radLabel3.Visible = true;
                   
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
        }

        public bool IfRecordExists()
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetIFRosterExistForEmp", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", employeeID);
                cmd.Parameters.AddWithValue("@month", cbMonth.SelectedValue);
                cmd.Parameters.AddWithValue("@year", cbYear.Text);
                
                int result = (int)cmd.ExecuteScalar();
                conn.Close();
                
                if (result < 1)
                {
                    return true;
                }
                else return false;

            }
            finally
            {
                conn.Close();
            }
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           // if ()
            {
                if (IfRecordExists())
                {
                    InsertEmpRoster();
                }
                else
                {
                    myMessageBox msg = new myMessageBox("\nRecord already exists for \nEmployee ID: " + employeeID + " for " + cbMonth.Text + ", " + cbYear.Text, false);
                    msg.ShowDialog();
                    msg.Dispose();
                }
            }
            
        }

        private void cbShiftName_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cbShiftName.SelectedValue.ToString() != "System.Data.DataRowView")
            {
               try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select timein,timeout from shift_name where id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", cbShiftName.SelectedValue);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            dtShiftIN.Value = Convert.ToDateTime(reader["timein"].ToString());
                            dtShiftOUT.Value = Convert.ToDateTime(reader["timeout"].ToString());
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
