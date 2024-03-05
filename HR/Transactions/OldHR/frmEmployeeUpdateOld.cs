using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.Windows.Forms;




namespace HRMS
{
 
    public partial class frmEmployeeUpdateOld : Form
    {
        int selectedtrainingid = 0;
        //readonly string cs = ConfigurationManager.ConnectionStrings["TestConnectionString"].ConnectionString;
        readonly string cs = Connection.FACEIDConnectionString.ConnectionString;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["userid"].ToString();
        private string loginUser = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private static string userType = Global.dtUserLoginInfo.Rows[0]["usertype"].ToString();
        private Employee empOldData;
        private PGTrainings OldTrainings;
        string TerminalName = System.Environment.MachineName;
        string pcname = Dns.GetHostName();
        private int trainingCourseUpdateID;
        SqlConnection conn = Connection.FACEIDConnectionString;
        private readonly string ip = frmLeave.GetLocalIPAddress();
        private DateTime joiningDate = new DateTime(2019, 1, 1);
        private string emp_status;
        private int empStatus;
        private SqlCommand cmd;
        private int flag = 0;
        private int empID;
        private int locationID;
        private int courseID;
        private int trainStatusID;
        public static bool IsLoaded = false;
        //string userType = "PoG";
        bool isPGActive;
        int departmentID;
        public int depid { get; set; }
        int designationid;
        private int check;
        private bool trainingcheck;

        enum jobstatus
        {
            RETIRED = 1,
            TERMINATED = 2,
            DEATH = 3,
            RESIGNED = 4,
            PERMANENT = 5,
            DAILYWAGES = 6,
            CONTRACTUAL = 7,
            CONTRACT_END = 8
        }

        public frmEmployeeUpdateOld()
        {
            InitializeComponent();
        }
        public frmEmployeeUpdateOld(int MenuID)
        {
            InitializeComponent();
        }

      

        private bool getEmployeeTraining(int empid)
        {
            dataGridEmpty.Visible = false;
            conn.Open();
            SqlCommand cmd = new SqlCommand("usp_GetEmployeeTrainings", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeID", empid);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            TrainingDataGrid.DataSource = dt;
            TrainingDataGrid.AutoGenerateColumns = false;
            TrainingDataGrid.Columns["TrainingTitle"].DisplayIndex = 0;
            TrainingDataGrid.Columns["Location"].DisplayIndex = 1;
            TrainingDataGrid.Columns["Status"].DisplayIndex = 2;
            TrainingDataGrid.Columns["StartDate"].DisplayIndex = 3;
            TrainingDataGrid.Columns["EndDate"].DisplayIndex = 4;

            SqlDataReader reader = cmd.ExecuteReader();
                
            while (reader.Read())
            {
                //trainingCourseUpdateID = reader["id"];
                //cbTrainLocation.Text = reader["trainingLocation"].ToString();
                //dtTrainStart.Value = Convert.ToDateTime(reader["startdate"]);
                //dtTrainEnd.Value = Convert.ToDateTime(reader["enddate"]);
                //cbTrainTitle.Text = reader["course_name"].ToString();
                // cbTrainStatus.Text = reader["trainingStatus"].ToString(); 
            }



            if (reader.HasRows)
            {
                conn.Close();
                return true;
            }
            else
            {
                conn.Close();
                return false;
            }
     
        }
        private void getTrainingTitleAndStatus()
        {

            //cbTrainTitle.Items.Clear();
            //cbTrainStatus.Items.Clear();
            //cbTrainLocation.Items.Clear();
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("select * from tblcourses", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                   cbTrainTitle.Items.Add( reader["course_name"].ToString().ToUpper());
                   
                }
                cbTrainTitle.Items.Insert(0, "Select Title");
                
                conn.Close();
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            //Populating Training Status for Trainee Employee
            
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select * from tblTrainingStatus", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbTrainStatus.Items.Add(reader["trainingStatus"].ToString().ToUpper());

                }
                cbTrainStatus.Items.Insert(0, "Select Status");

                conn.Close();
            }

            //Population Location for the Trainee Employee
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Location FROM tblLocation where Location!= 'SELECT' order by location asc", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cbTrainLocation.Items.Add(reader["Location"].ToString());

                }
                cbTrainLocation.Items.Insert(0, "Select Location");

               
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }


      private void SaveTraining(int empid)
        {
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_SaveTrainingforEmployee", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeID", empid);
                cmd.Parameters.AddWithValue("@courseid", courseID);
                cmd.Parameters.AddWithValue("@TrainingStatus", trainStatusID);
                cmd.Parameters.AddWithValue("@FromDate", dtTrainStart.Value.Date);
                cmd.Parameters.AddWithValue("@ToDate", dtTrainEnd.Value.Date);
                cmd.Parameters.AddWithValue("@Location", GetLocationIDbyName(cbTrainLocation.Text));
                cmd.Parameters.AddWithValue("@SaveUserid", loginID);
                cmd.Parameters.AddWithValue("@savePC", pcname);
                cmd.Parameters.AddWithValue("@saveIP", ip);

                cmd.ExecuteNonQuery();

            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void UpdateTraining(int empid)
        {
            try
            {
                conn.Open();
                
                SqlCommand cmd = new SqlCommand("usp_UpdateTrainingforEmployee", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                //TrainingLogTable
                //cmd.Parameters.AddWithValue("@TrainingID", OldTrainings.TrainID);
                cmd.Parameters.AddWithValue("@OldCourseId", OldTrainings.CourseId);
                cmd.Parameters.AddWithValue("@OldFromDate", OldTrainings.TrainingStarts);
                cmd.Parameters.AddWithValue("@OldToDate", OldTrainings.TrainingEnds);
                cmd.Parameters.AddWithValue("@OldTrainingStatus", OldTrainings.TrainingStatus);
                cmd.Parameters.AddWithValue("@OldLocation", OldTrainings.TrainLocationID);
                cmd.Parameters.AddWithValue("@OldIsActive", OldTrainings.isActive);
                cmd.Parameters.AddWithValue("@OldTerminal", OldTrainings.Terminal);
                cmd.Parameters.AddWithValue("@OldTerminalIP", OldTrainings.TerminalIP);
                cmd.Parameters.AddWithValue("@OldInsertUser", OldTrainings.insertedBy);
                cmd.Parameters.AddWithValue("@OldInsertOn", OldTrainings.insertedOn);
                
                if(OldTrainings.UpdateTerminal==""){
                    cmd.Parameters.AddWithValue("@OldUpdateTerminal", DBNull.Value);
                    cmd.Parameters.AddWithValue("@OldUpdateTerminalIP", DBNull.Value);
                    cmd.Parameters.AddWithValue("@OldUpdateUser", DBNull.Value);
                    cmd.Parameters.AddWithValue("@OldUpdatetOn", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OldUpdateTerminal", OldTrainings.UpdateTerminal);
                    cmd.Parameters.AddWithValue("@OldUpdateTerminalIP", OldTrainings.UpdateTerminalIP);
                    cmd.Parameters.AddWithValue("@OldUpdateUser", OldTrainings.UpdatedBy);
                    cmd.Parameters.AddWithValue("@OldUpdatetOn", OldTrainings.UpdatedOn);
                }
        
              //TrainingCourse Table
                cmd.Parameters.AddWithValue("@TrainingID", selectedtrainingid);
                cmd.Parameters.AddWithValue("@EmployeeID", empid);
                cmd.Parameters.AddWithValue("@courseid", courseID);
                cmd.Parameters.AddWithValue("@TrainingStatus", trainStatusID);
                cmd.Parameters.AddWithValue("@FromDate", dtTrainStart.Value.Date);
                cmd.Parameters.AddWithValue("@ToDate", dtTrainEnd.Value.Date);
                cmd.Parameters.AddWithValue("@Location", GetLocationIDbyName(cbTrainLocation.Text));
                cmd.Parameters.AddWithValue("@UpdateUserid", loginID);
                cmd.Parameters.AddWithValue("@UpdatePC", pcname);
                cmd.Parameters.AddWithValue("@UpdateIP", ip);

                cmd.ExecuteNonQuery();

            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void GetCourseID(string coursename)
        {
            try
            {
                conn.Open();

                SqlCommand cmd =
                    new SqlCommand("select courseid from tblCourses where course_name='" + coursename + "'", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    courseID = Int32.Parse(reader["courseid"].ToString());
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        private void GetTrainingStatusID(string trainingprogress)
        {
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("select  id from tblTrainingStatus where trainingStatus='" + trainingprogress + "'", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    trainStatusID = Int32.Parse(reader["id"].ToString());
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

        private int GetStatusIDByJobStatus(string jobstatus)
        {
            try
            {

                if (conn.State.ToString() == "Open") 
                {
                    
                    SqlCommand cmd = new SqlCommand("select  id from tblNjobStatus where emp_status='" + jobstatus + "'", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        empStatus = Int32.Parse(reader["id"].ToString());
                    }

                }
                else
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("select  id from tblNjobStatus where emp_status='" + jobstatus + "'", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        empStatus = Int32.Parse(reader["id"].ToString());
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
            return empStatus;
        }
        private int GetDepartmentIDByName(string deptname)
        {
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("select DepartmentID from Department where DepartmentName='"+ deptname + "'", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                
                while (reader.Read())
                {
                    if (reader["DepartmentID"] != DBNull.Value)
                    {
                        departmentID = Int32.Parse(reader["DepartmentID"].ToString());
                    }

                }
                
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return departmentID;
        }

        private int GetDesignationIDByName(string designame)
        {
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("select ID from Designation where DesignationName='" + designame + "'", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader["ID"] != DBNull.Value)
                    {
                        designationid = Int32.Parse(reader["ID"].ToString());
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
            return designationid;
        }

        private int GetLocationIDbyName(string loc)
        {
            try
            {

                conn.Open();
                SqlCommand cmd = new SqlCommand("select locationid from tblLocation where location='" + loc + "'", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader["locationid"] != DBNull.Value)
                    {
                        locationID = Convert.ToInt32(reader["locationid"].ToString());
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
            return locationID;
        }
        private bool GetEmployeeDetailsByID(int empid)
        {
            flag = 0;
            empOldData= new Employee(Int32.Parse(txtEmpID.Text));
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
                            //empOldData.EmployeeName = reader["EmployeeName"].ToString().ToUpper();
                            empOldData.DesignationID = Convert.ToInt32(reader["DesignationId"]);
                            empOldData.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            empOldData.StatusID = Convert.ToInt32(reader["statusid"]);
                            empOldData.Join_Date = reader["statusdate"].ToString();
                            empOldData.LocationID = Convert.ToInt32(reader["locationID"]);
                            empOldData.IsPG = Convert.ToBoolean(reader["isPGActive"]);
                            empOldData.Terminal = reader["Terminal"].ToString();
                            empOldData.TerminalIP = reader["TerminalIP"].ToString();
                            empOldData.UpdateTerminal = reader["UpdatedTerminal"].ToString();
                            empOldData.UpdateTerminalIP = reader["UpdatedTerminalIP"].ToString();
                            empOldData.UpdatedBy = reader["UpdatedBy"].ToString();
                            empOldData.UpdatedOn = reader["UpdatedOn"].ToString();
                            if (reader["UpdatedOnScreen"].Equals(null))
                            {
                                empOldData.UpdateSource = "";
                            }
                            else empOldData.UpdateSource = reader["UpdatedOnScreen"].ToString();


                            txtEmpName.Text = reader["EmployeeName"].ToString().ToUpper();
                            txtDesignation.Text = reader["DesignationName"].ToString().ToUpper();
                            cbDepartment.Text = reader["DepartmentName"].ToString().ToUpper();
                            cmbdesig.Text = reader["DesignationName"].ToString().ToUpper();
                            cmbLocation.Text = reader["Location"].ToString();

                            isPGActive = Convert.ToBoolean(reader["isPGActive"]);
                            empStatus = Convert.ToInt32(reader["statusid"]);
                            designationid = Convert.ToInt32(reader["DesignationId"]);
                            depid = Convert.ToInt32(reader["DepartmentID"]);




                            if (isPGActive == true)
                            {
                                PGCheck.Checked = true;
                            }

                            if (reader["statusdate"] == DBNull.Value)
                            {
                                myMessageBox msg = new myMessageBox("Joining date for \n" + txtEmpName.Text + " \nis not entered in the system!\nSetting up a default value.", false);
                                msg.ShowDialog();
                                msg.Dispose();
                                picNoJoining.Visible = true;
                                dtEmpJoinDate.BackColor = Color.Crimson;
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

                    
                    cbDepartment.SelectedItem = depid;
                    cbEmpStatus.Text = Enum.GetName(typeof(jobstatus), empStatus);
                    
                    
                    if (!reader.HasRows || flag ==1)
                    {
                        //myMessageBox msg = new myMessageBox("User not found!\nOr you dont have permission to view \nthis user. Emp: " + txtEmpID.Text + " belongs to a \ndifferent Location/Department.", false);
                        //msg.ShowDialog();
                        //txtEmpID.Text = "";
                        //clearAllFields();
                        //btnUpdateEmployee.Enabled = false;
                        //btnSaveTraining.Enabled = false;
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
                    //SqlCommand cmd = new SqlCommand("usp_GetEmployeeforUpdate", conn);
                    SqlCommand cmd = new SqlCommand("[usp_GetEmployeeforUpdate]", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employeeID", empid);

                    SqlDataReader reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        if (cbLocation.Items.Contains(reader["Location"]))
                        {
                            //empOldData.EmployeeName = reader["EmployeeName"].ToString().ToUpper();
                            empOldData.DesignationID = Convert.ToInt32(reader["DesignationId"]);
                            empOldData.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                            empOldData.StatusID = Convert.ToInt32(reader["statusid"]);
                            empOldData.Join_Date = reader["statusdate"].ToString();
                            empOldData.LocationID = Convert.ToInt32(reader["locationID"]);
                            empOldData.IsPG = Convert.ToBoolean(reader["isPGActive"]);
                            empOldData.Terminal = reader["Terminal"].ToString();
                            empOldData.TerminalIP = reader["TerminalIP"].ToString();
                            empOldData.UpdateTerminal = reader["UpdatedTerminal"].ToString();
                            empOldData.UpdateTerminalIP = reader["UpdatedTerminalIP"].ToString();
                            empOldData.UpdatedBy = reader["UpdatedBy"].ToString();
                            empOldData.UpdatedOn = reader["UpdatedOn"].ToString();
                            if (reader["UpdatedOnScreen"].Equals(null))
                            {
                                empOldData.UpdateSource = "";
                            }
                            else empOldData.UpdateSource = reader["UpdatedOnScreen"].ToString();


                            txtEmpName.Text = reader["EmployeeName"].ToString().ToUpper();
                            txtDesignation.Text = reader["DesignationName"].ToString().ToUpper();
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
                            }
                            else
                            {
                                myMessageBox msg = new myMessageBox("Joining date for \n" + txtEmpName.Text + " \nis not entered in the system.\nSetting up a default value.", false);
                                msg.ShowDialog();
                                msg.Dispose();
                                dtEmpJoinDate.Value = joiningDate;
                                picNoJoining.Visible = true;
                                dtEmpJoinDate.BackColor = Color.Crimson;

                            }
                            dtEmpJoinDate.Value = joiningDate;
                        }
                        else
                        {
                            flag = 1;
                        }
                    }

                    cbEmpStatus.Text = Enum.GetName(typeof(jobstatus), empStatus);
                    if (!reader.HasRows || flag == 1)
                    {
                        //myMessageBox msg = new myMessageBox("User not found!\nOr you dont have permission to view \nthis user. Emp: " + txtEmpID.Text + " belongs to a \ndifferent Location/Department.", false);
                        //msg.ShowDialog();
                        //txtEmpID.Text = "";
                        //clearAllFields();
                        //btnUpdateEmployee.Enabled = false;
                        //btnSaveTraining.Enabled = false;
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

        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();

            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);

            IPAddress[] addr = ipEntry.AddressList;

            return addr[addr.Length - 1].ToString();

        }

        
        private void UpdateHREmployee(int empid)
        {
            try
            {
                

                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_saveHREmployeeforUpdate",conn);
                cmd.CommandType = CommandType.StoredProcedure;

                //Common Attributes for both queries
                {
                    cmd.Parameters.AddWithValue("@employeeID", empid);
                    cmd.Parameters.AddWithValue("@EMPName", txtEmpName.Text);
                }
                
                //Parameters for EmployeeLogUpdate Table
                cmd.Parameters.AddWithValue("@Old_DesignationID", empOldData.DesignationID);
                cmd.Parameters.AddWithValue("@Old_DepartmentID", empOldData.DepartmentID);
                cmd.Parameters.AddWithValue("@Old_LocationID", empOldData.LocationID);
                cmd.Parameters.AddWithValue("@Old_StatusID", empOldData.StatusID);
                cmd.Parameters.AddWithValue("@Old_Join_Date", empOldData.Join_Date);
                cmd.Parameters.AddWithValue("@Old_IsPG", empOldData.IsPG);
                cmd.Parameters.AddWithValue("@Old_Terminal", empOldData.Terminal);
                cmd.Parameters.AddWithValue("@Old_TerminalIP", empOldData.TerminalIP);
                cmd.Parameters.AddWithValue("@Old_UpdateTerminal", empOldData.UpdateTerminal);
                cmd.Parameters.AddWithValue("@Old_UpdateTerminalIP", empOldData.UpdateTerminalIP);
                cmd.Parameters.AddWithValue("@Old_UpdatedBy", empOldData.UpdatedBy);
                cmd.Parameters.AddWithValue("@UpdateSource", empOldData.UpdateSource);

                //Parameters for Employee Table
                cmd.Parameters.AddWithValue("@Designation",cmbdesig.Text.Trim());
                cmd.Parameters.AddWithValue("@DesignationID", GetDesignationIDByName(cmbdesig.Text.Trim()));
                cmd.Parameters.AddWithValue("@DeptID", GetDepartmentIDByName(cbDepartment.Text.Trim()));
                cmd.Parameters.AddWithValue("@LocationID", cmbLocation.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@EMPStatus", GetStatusIDByJobStatus(emp_status));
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

        private void populateDepartmentName()
        {
            try
            {

                conn.Open();

                DataTable depdt = new DataTable();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                if (userType == "PG")
                {
                    cmd.CommandText = "usp_GetAllPGDepartment";
                }
                else {
                    cmd.CommandText = "usp_GetAllDepartment";                
                }
                SqlDataAdapter sda3 = new SqlDataAdapter(cmd);



                sda3.Fill(depdt);
                conn.Close();

                cbDepartment.DataSource = depdt;
                cbDepartment.ValueMember = "DepartmentID";
                cbDepartment.DisplayMember = "DesignationName";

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

        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char) Keys.Back;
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
                    btnSaveTraining.Enabled = false;
                    btnUpdateEmployee.Enabled = false;
                    btnUpdateTraining.Enabled = false;

                }
                else
                {
                    clearAllFields();
                    
                    empID = Int32.Parse(txtEmpID.Text);
                   //clearAllFields();
                   if (GetEmployeeDetailsByID(empID))
                   {
                       if (userType == "PG")
                       {
                           cbTrainLocation.SelectedIndex = 0;
                           cbTrainStatus.SelectedIndex = 0;
                           cbTrainTitle.SelectedIndex = 0;
                           
                        }
                  
                       btnUpdateEmployee.Enabled = true;
                       if (getEmployeeTraining(empID))
                       {
                           btnUpdateTraining.Enabled = false;
                           btnUpdateTraining.Cursor = Cursors.Hand;
                           btnSaveTraining.Enabled = true;
                           
                       }
                       else
                       {
                          btnSaveTraining.Enabled = true;
                           btnUpdateTraining.Enabled = false;
                        }
                        
                   }
                   else
                   {
                       myMessageBox msg = new myMessageBox("\nYou are not allowed to view this \nEmployee! Contact IT Department.",false);
                       txtEmpID.Text = "";
                       msg.ShowDialog();
                        msg.Dispose();
                    }
                    
                }
            }
        }


        

        private void frmEmployeeUpdate_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetAllAssignLocation();
            GetAllDepartments();
            btnSaveTraining.Enabled = false;
            cbDepartment.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbDepartment.AutoCompleteSource = AutoCompleteSource.ListItems;

            DataTable dtTimeOut = new DataTable();
            try
            {
                conn.Open();
                SqlCommand cmd3 = new SqlCommand();
                cmd3.Connection = conn;

                cmd3.CommandText = "Select LocationID , Location from tblLocation ";
                SqlDataAdapter sda3 = new SqlDataAdapter(cmd3);

                sda3.Fill(dtTimeOut);
                conn.Close();

                cmbLocation.DataSource = dtTimeOut;
                cmbLocation.ValueMember = "LocationID";
                cmbLocation.DisplayMember = "Location";
                cmbLocation.Text = "";

                if (userType == "PG")
                {
                    pictureBox1.Visible = true;
                    getTrainingTitleAndStatus();
                }
                else
                {
                    pictureBox2.Visible = true;
                    this.Size = new Size(618, 340);
                }
                cbEmpStatus.Items.Clear();
                for (int i = 1; i <= 7; i++)
                {
                    cbEmpStatus.Items.Add(Enum.GetName(typeof(jobstatus), i));
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

            
        }

        private void GetAllDepartments()
        {
            try
            {

                conn.Open();

                if (userType != "PG")
                {
                    cmd = new SqlCommand("usp_GetAllDepartment", conn);
                }
                else
                {
                    cmd = new SqlCommand("usp_GetAllPGDepartment", conn);
                }

                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    {
                        cbDepartment.Items.Add(reader["departmentName"].ToString());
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


        private void clearAllFields()
        {
            PGCheck.Checked = false;
            picNoJoining.Visible = false;
            dtEmpJoinDate.Enabled = true;
            txtEmpID.Focus();
            txtEmpName.Text = "";
            cmbdesig.Text= "";
            cbDepartment.Text = "";
            cmbLocation.Text = "";
            
            cbTrainLocation.SelectedIndex = -1;
            cbTrainStatus.SelectedIndex = -1;
            cbEmpStatus.SelectedIndex = -1;
            cbTrainTitle.SelectedIndex = -1;
            //cmbdesig.SelectedIndex = -1;
            dataGridEmpty.Visible = true;



            cbEmpStatus.Items.Clear();

            for (int i = 1; i <= 7; i++)
            {
                cbEmpStatus.Items.Add(Enum.GetName(typeof(jobstatus), i));
            }
        }

        private bool noChangesMadeforUpdate()
        {

            if (empOldData.DesignationID == (designationid=GetDesignationIDByName(cmbdesig.Text))
                && empOldData.DepartmentID == (departmentID=GetDepartmentIDByName(cbDepartment.Text))
                && empOldData.StatusID == empStatus
                && empOldData.Join_Date == dtEmpJoinDate.Value.ToString()
                && empOldData.LocationID == (locationID=GetLocationIDbyName(cmbLocation.Text))
                && empOldData.IsPG == PGCheck.Checked)
            {
                return true;
            }
            else return false;

        }
      
        private void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            if (noChangesMadeforUpdate())
            {
                myMessageBox msg = new myMessageBox("\nNo changes were made!",false);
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
                else if (cmbdesig.Text == "" || !cmbdesig.Items.Contains(cmbdesig.Text))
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

        private void cbEmpStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            emp_status = cbEmpStatus.Text;
            empStatus = GetStatusIDByJobStatus(emp_status);
        }

        private void PGCheck_CheckStateChanged(object sender, EventArgs e)
        {
            //if (PGCheck.Checked == true)
            //{
            //    myMessageBox msg = new myMessageBox("This indicated that, this employee goes \ngoes to PG Section for relevent concerns",true);
            //    msg.ShowDialog();
            //}
            //if (PGCheck.Checked == false)
            //{
            //    myMessageBox msg = new myMessageBox("This makes the current employee no more\nbe maintained by PG Section!", true);
            //    msg.ShowDialog();
            //}

        }

        private void cbDepartment_KeyPress(object sender, KeyPressEventArgs e)
        {
            cbDepartment.DroppedDown = false;
        }

        private void cbDepartment_Leave(object sender, EventArgs e)
        {
            bool item = cbDepartment.Items.Contains(cbDepartment.Text);
            if (!item)
            {
                myMessageBox msg = new myMessageBox("\nInvalid Selection for Department\nPlease select a Valid Department!",false);
                msg.ShowDialog();
                msg.Dispose();
                btnUpdateEmployee.Enabled = false;
            }
            else
            {
                btnUpdateEmployee.Enabled = true;
            }
        }

        private void btnUpdateTraining_Click(object sender, EventArgs e)
        {
            

                    UpdateTraining(Int32.Parse(txtEmpID.Text));
                    myMessageBox msg = new myMessageBox("\nTraining details updated successfully!", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    btnUpdateTraining.Enabled = false;
                    cbTrainLocation.SelectedIndex = -1;
                    cbTrainStatus.SelectedIndex = -1;
                    cbTrainTitle.SelectedIndex = -1;
                    getEmployeeTraining(Int32.Parse(txtEmpID.Text));

               
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (cbTrainLocation.SelectedIndex == 0)
            {
                myMessageBox message = new myMessageBox("\nSelect Training Location before saving", false);
                message.ShowDialog();
                message.Dispose();
            }
            else if (cbTrainTitle.SelectedIndex == 0 || cbTrainTitle.SelectedIndex == -1)
            {
                myMessageBox message = new myMessageBox("\nSelect Training course before saving", false);
                message.ShowDialog();
                message.Dispose();

            }

            else if (cbTrainStatus.SelectedIndex == 0)
            {
                myMessageBox message = new myMessageBox("\nSelect Training Status !", false);
                message.ShowDialog();
                message.Dispose();
              

            }
            else if (cbTrainLocation.SelectedIndex > 0 && cbTrainTitle.SelectedIndex > 0 && cbTrainStatus.SelectedIndex > 0)
            {
                try
                {

                    conn.Open();

                    SqlCommand ccmd = new SqlCommand("usp_checkTrainingforEmployee", conn);
                    ccmd.CommandType = CommandType.StoredProcedure;
                    ccmd.Parameters.AddWithValue("@EmployeeID", txtEmpID.Text);
                    SqlDataReader creader = ccmd.ExecuteReader();

                    while (creader.Read())
                    {
                        check = Int32.Parse(creader["checkcount"].ToString());
                        trainingcheck = Convert.ToBoolean(creader["TrainingCheck"]);

                    }

                    if (check > 0 && trainingcheck == false)
                    {
                        myMessageBox message = new myMessageBox("\nTraining is in Progress", false);
                        message.ShowDialog();
                        message.Dispose();
                        
                    }
                    else
                    {

                        SaveTraining(Int32.Parse(txtEmpID.Text));
                        myMessageBox msg = new myMessageBox("\nTraining details saved successfully!", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        //clearAllFields();
                        cbTrainLocation.SelectedIndex = 0;
                        cbTrainStatus.SelectedIndex = 0;
                        cbTrainTitle.SelectedIndex = 0;
                        getEmployeeTraining(Int32.Parse(txtEmpID.Text));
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

  
        }

        private void cbTrainTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetCourseID(cbTrainTitle.Text);
        }

        private void cbTrainStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTrainingStatusID(cbTrainStatus.Text);
        }

        private void PGCheck_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TrainingDataGrid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow dgvr in TrainingDataGrid.Rows)
            {
                if (dgvr.Cells[4].Value == "Training Incomplete")
                {
                    dgvr.DefaultCellStyle.BackColor = Color.Green;
                }
            }
        }

       

        private void TrainingDataGrid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (TrainingDataGrid.Rows[e.RowIndex].Cells[6].FormattedValue.ToString() != "Incomplete") {
                btnSaveTraining.Enabled = true;
                btnUpdateTraining.Enabled = false;
                myMessageBox message = new myMessageBox("\nFinished Training cant be updated!", false);
                message.ShowDialog();
                message.Dispose();
            }
            else{
                btnSaveTraining.Enabled = false;
                btnUpdateTraining.Enabled = true;
              
                cbTrainLocation.Text = TrainingDataGrid.Rows[e.RowIndex].Cells[8].FormattedValue.ToString();
                cbTrainTitle.Text = TrainingDataGrid.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
                cbTrainStatus.Text = TrainingDataGrid.Rows[e.RowIndex].Cells[6].FormattedValue.ToString();
                dtTrainStart.Value = Convert.ToDateTime(TrainingDataGrid.Rows[e.RowIndex].Cells[3].FormattedValue.ToString()); 
                dtTrainEnd.Value = Convert.ToDateTime(TrainingDataGrid.Rows[e.RowIndex].Cells[4].FormattedValue.ToString());

                selectedtrainingid = Convert.ToInt16(TrainingDataGrid.Rows[e.RowIndex].Cells[0].FormattedValue.ToString());

                //TrainingDataGrid.CurrentRow.Selected = true;
                OldTrainings = new PGTrainings();
                OldTrainings.EmpId = empID;

                OldTrainings.CourseId = Convert.ToInt32(TrainingDataGrid.Rows[e.RowIndex].Cells[1].FormattedValue);
                OldTrainings.TrainingStarts = TrainingDataGrid.Rows[e.RowIndex].Cells[3].FormattedValue.ToString();
                OldTrainings.TrainingEnds = TrainingDataGrid.Rows[e.RowIndex].Cells[4].FormattedValue.ToString();
                OldTrainings.TrainingStatus = TrainingDataGrid.Rows[e.RowIndex].Cells[5].FormattedValue.ToString();
                OldTrainings.TrainLocationID = Convert.ToInt32(TrainingDataGrid.Rows[e.RowIndex].Cells[7].FormattedValue);
                OldTrainings.TrainingLocation = TrainingDataGrid.Rows[e.RowIndex].Cells[8].FormattedValue.ToString();
                OldTrainings.isActive = Convert.ToBoolean(TrainingDataGrid.Rows[e.RowIndex].Cells[9].FormattedValue);
                OldTrainings.insertedBy = Convert.ToInt32(TrainingDataGrid.Rows[e.RowIndex].Cells[10].FormattedValue);
                OldTrainings.insertedOn = TrainingDataGrid.Rows[e.RowIndex].Cells[11].FormattedValue.ToString();
                OldTrainings.Terminal = TrainingDataGrid.Rows[e.RowIndex].Cells[12].FormattedValue.ToString();
                OldTrainings.TerminalIP = TrainingDataGrid.Rows[e.RowIndex].Cells[13].FormattedValue.ToString();
                OldTrainings.UpdatedBy = TrainingDataGrid.Rows[e.RowIndex].Cells[14].FormattedValue.ToString();
                OldTrainings.UpdatedOn = TrainingDataGrid.Rows[e.RowIndex].Cells[15].FormattedValue.ToString();
                OldTrainings.UpdateTerminal = TrainingDataGrid.Rows[e.RowIndex].Cells[16].FormattedValue.ToString();
                OldTrainings.UpdateTerminalIP = TrainingDataGrid.Rows[e.RowIndex].Cells[17].FormattedValue.ToString();

                //MessageBox.Show(id);            
            }


        }

        private void cbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            


        }

        private void cbDepartment_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbDepartment.Text != "")
            {
                cmbdesig.Enabled = true;
                cmbdesig.Text = "";

                if (departmentID != null)
                {
                    try
                    {

                        conn.Open();

                        SqlCommand ccmd = new SqlCommand("select ID, DesignationName from Designation where DepartmentID = " + GetDepartmentIDByName(cbDepartment.Text.Trim()), conn);
                        SqlDataReader creader = ccmd.ExecuteReader();
                        cmbdesig.Items.Clear();

                        while (creader.Read())
                        {
                            if (creader["DesignationName"] != DBNull.Value)
                            {
                                cmbdesig.Items.Add(creader["DesignationName"].ToString().ToUpper());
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
            }
            else
            {
                cmbdesig.Text = "";
                cmbdesig.Enabled = false;
            }
        }

        private void cbDepartment_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void txtEmpName_TextChanged(object sender, EventArgs e)
        {
            if (txtEmpName.Text != "")
            {
                btnUpdateEmployee.Enabled = true;
            }
            else
            {
                btnUpdateEmployee.Enabled = false;
            }
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            clearAllFields();
            frmEmployeeSearch form = new frmEmployeeSearch();
            form.ShowDialog();
            empID = Int32.Parse(form.getPinNumber);

            if (empID != 0)
            {
                txtEmpID.Text = empID.ToString();
                if (GetEmployeeDetailsByID(empID))
                {
                    if (userType == "PG")
                    {
                        cbTrainLocation.SelectedIndex = 0;
                        cbTrainStatus.SelectedIndex = 0;
                        cbTrainTitle.SelectedIndex = 0;
                    }


                    btnUpdateEmployee.Enabled = true;
                    if (getEmployeeTraining(empID))
                    {
                        btnUpdateTraining.Enabled = false;
                        btnUpdateTraining.Cursor = Cursors.Hand;
                        btnSaveTraining.Enabled = true;

                    }
                    else
                    {
                        btnSaveTraining.Enabled = true;
                        btnUpdateTraining.Enabled = false;
                    }

                }
                else
                {
                    myMessageBox msg = new myMessageBox("\nYou are not allowed to view this \nEmployee! Contact IT Department.", false);
                    txtEmpID.Text = "";
                    msg.ShowDialog();
                    msg.Dispose();
                }
            }
            else
            {
                clearAllFields();
            }

        }

        private void dataGridEmpty_SelectionChanged(object sender, EventArgs e)
        {
            MessageBox.Show("This changed");

        }

        private void txtEmpID_TextChanged(object sender, EventArgs e)
        {
            btnUpdateEmployee.Enabled = false;
            btnSaveTraining.Enabled = false;
            btnUpdateTraining.Enabled = false;
            if (txtEmpID.Text == "")
            {
                clearAllFields();
            }
                
            
        }

        private void frmEmployeeUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }

}