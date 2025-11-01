using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;
using System.Security.Cryptography;
using Telerik.WinControls.UI;


namespace HRMS
{
    public class EmployeeRosterDB
    {
        #region  Attributes 

		private SqlConnection dbConn = Connection.HMSConnection;
           

	#endregion 

	    #region  Constructors 

		public EmployeeRosterDB()
		{

		}

	#endregion 

	    #region  Properties 

	#endregion 

	#region  Methods 
		public void InsertEmployeeRoster(EmployeeRoster objEmployeeRoster)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertMonthEmployeeRoster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@empid", objEmployeeRoster.EmpNo);
			dbCom.Parameters.AddWithValue("@year",objEmployeeRoster.Year);
            dbCom.Parameters.AddWithValue("@month",objEmployeeRoster.Month);
            dbCom.Parameters.AddWithValue("@SHIFT", objEmployeeRoster.ShiftName);
            dbCom.Parameters.AddWithValue("@ShiftID",objEmployeeRoster.ShiftId);
            dbCom.Parameters.AddWithValue("@date", objEmployeeRoster.Date.ToString("yyyy-MM-dd"));
            dbCom.Parameters.AddWithValue("@dayOFF", objEmployeeRoster.Dayoff);
            dbCom.Parameters.AddWithValue("@in", objEmployeeRoster.Shifttimein.ToString("HH:mm:ss"));
            dbCom.Parameters.AddWithValue("@out", objEmployeeRoster.Shifttimeout.ToString("HH:mm:ss"));
			dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objEmployeeRoster.SessionID_Create);
			
            dbConn.Open();
			dbCom.ExecuteNonQuery();
            dbConn.Close();
			
		}

		public EmployeeRoster GetEmployeeRoster(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetEmployeeRoster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",id);

 /*Output Parameters*/
			SqlParameter pEmpNo=new SqlParameter();
			pEmpNo.ParameterName="@p_nEmpNo";
			pEmpNo.SqlDbType = SqlDbType.Int;
			pEmpNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmpNo);

			SqlParameter pNameOY=new SqlParameter();
			pNameOY.ParameterName="@p_nNameOY";
			pNameOY.SqlDbType = SqlDbType.Int;
			pNameOY.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pNameOY);

			SqlParameter pNameOM=new SqlParameter();
			pNameOM.ParameterName="@p_nNameOM";
			pNameOM.SqlDbType = SqlDbType.Int;
			pNameOM.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pNameOM);

			SqlParameter pDate=new SqlParameter();
			pDate.ParameterName="@p_dtDate";
			pDate.SqlDbType = SqlDbType.DateTime;
			pDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDate);

			SqlParameter pDayName=new SqlParameter();
			pDayName.ParameterName="@p_strDayName";
			pDayName.SqlDbType = SqlDbType.VarChar;
			pDayName.Size = 50;
			pDayName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDayName);

			SqlParameter pShiftName=new SqlParameter();
			pShiftName.ParameterName="@p_strShiftName";
			pShiftName.SqlDbType = SqlDbType.VarChar;
			pShiftName.Size = 50;
			pShiftName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pShiftName);

			SqlParameter pshiftId=new SqlParameter();
			pshiftId.ParameterName="@p_byshiftId";
			pshiftId.SqlDbType = SqlDbType.TinyInt;
			pshiftId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pshiftId);

			SqlParameter pdayoff=new SqlParameter();
			pdayoff.ParameterName="@p_bdayoff";
			pdayoff.SqlDbType = SqlDbType.Bit;
			pdayoff.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pdayoff);

			SqlParameter pwp=new SqlParameter();
			pwp.ParameterName="@p_strwp";
			pwp.SqlDbType = SqlDbType.VarChar;
			pwp.Size = 1500;
			pwp.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pwp);

			SqlParameter pshifttimein=new SqlParameter();
			pshifttimein.ParameterName="@p_dtshifttimein";
			pshifttimein.SqlDbType = SqlDbType.DateTime;
			pshifttimein.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pshifttimein);

			SqlParameter pshifttimeout=new SqlParameter();
			pshifttimeout.ParameterName="@p_dtshifttimeout";
			pshifttimeout.SqlDbType = SqlDbType.DateTime;
			pshifttimeout.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pshifttimeout);

			SqlParameter pSessionID_Create=new SqlParameter();
			pSessionID_Create.ParameterName="@p_nSessionID_Create";
			pSessionID_Create.SqlDbType = SqlDbType.Int;
			pSessionID_Create.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Create);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pSessionID_Update=new SqlParameter();
			pSessionID_Update.ParameterName="@p_nSessionID_Update";
			pSessionID_Update.SqlDbType = SqlDbType.Int;
			pSessionID_Update.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Update);

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeRoster objEmployeeRoster = new EmployeeRoster();

			objEmployeeRoster.EmpNo = Int32.Parse(pEmpNo.Value.ToString());
			objEmployeeRoster.Year = Int32.Parse(pNameOY.Value.ToString());
			objEmployeeRoster.Month = Int32.Parse(pNameOM.Value.ToString());
			objEmployeeRoster.Date = DateTime.Parse(pDate.Value.ToString());
			objEmployeeRoster.DayName = pDayName.Value.ToString();
			objEmployeeRoster.ShiftName = pShiftName.Value.ToString();
			objEmployeeRoster.ShiftId = Byte.Parse(pshiftId.Value.ToString());
			objEmployeeRoster.Dayoff = Boolean.Parse(pdayoff.Value.ToString());
			objEmployeeRoster.Wp = pwp.Value.ToString();
			objEmployeeRoster.Shifttimein = DateTime.Parse(pshifttimein.Value.ToString());
			objEmployeeRoster.Shifttimeout = DateTime.Parse(pshifttimeout.Value.ToString());
			objEmployeeRoster.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			objEmployeeRoster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objEmployeeRoster.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			objEmployeeRoster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objEmployeeRoster.Id = id;

			return objEmployeeRoster;
		}

		public DataTable GetAllEmployeeRoster(object id, object empNo, object nameOY, object nameOM, object date, object dayName, object shiftName, object shiftId, object dayoff, object wp, object shifttimein, object shifttimeout, object sessionID_Create, object createdOn, object sessionID_Update, object updatedOn)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmployeeRoster", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}
			if(empNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmpNo",empNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmpNo",System.DBNull.Value);
			}
			if(nameOY!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nNameOY",nameOY);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nNameOY",System.DBNull.Value);
			}
			if(nameOM!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nNameOM",nameOM);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nNameOM",System.DBNull.Value);
			}
			if(date!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtDate",date);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtDate",System.DBNull.Value);
			}
			if(dayName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strDayName",dayName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strDayName",System.DBNull.Value);
			}
			if(shiftName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strShiftName",shiftName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strShiftName",System.DBNull.Value);
			}
			if(shiftId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byshiftId",shiftId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byshiftId",System.DBNull.Value);
			}
			if(dayoff!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bdayoff",dayoff);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bdayoff",System.DBNull.Value);
			}
			if(wp!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strwp",wp);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strwp",System.DBNull.Value);
			}
			if(shifttimein!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtshifttimein",shifttimein);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtshifttimein",System.DBNull.Value);
			}
			if(shifttimeout!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtshifttimeout",shifttimeout);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtshifttimeout",System.DBNull.Value);
			}
			if(sessionID_Create!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",sessionID_Create);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",System.DBNull.Value);
			}
			if(createdOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",System.DBNull.Value);
			}
			if(sessionID_Update!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",sessionID_Update);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",System.DBNull.Value);
			}
			if(updatedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",System.DBNull.Value);
			}

			DataTable dtEmployeeRoster=new DataTable("EmployeeRoster");

			dbAdapter.Fill(dtEmployeeRoster);

			return dtEmployeeRoster;
		}

		public void DeleteEmployeeRoster(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteEmployeeRoster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmployeeRoster(EmployeeRoster objEmployeeRoster)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmployeeRoster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",objEmployeeRoster.Id);
			dbCom.Parameters.AddWithValue("@p_nEmpNo",objEmployeeRoster.EmpNo);
			dbCom.Parameters.AddWithValue("@p_nNameOY",objEmployeeRoster.Year);
			dbCom.Parameters.AddWithValue("@p_nNameOM",objEmployeeRoster.Month);
			dbCom.Parameters.AddWithValue("@p_dtDate",objEmployeeRoster.Date);
			dbCom.Parameters.AddWithValue("@p_strDayName",objEmployeeRoster.DayName);
			dbCom.Parameters.AddWithValue("@p_strShiftName",objEmployeeRoster.ShiftName);
			dbCom.Parameters.AddWithValue("@p_byshiftId",objEmployeeRoster.ShiftId);
			dbCom.Parameters.AddWithValue("@p_bdayoff",objEmployeeRoster.Dayoff);
			dbCom.Parameters.AddWithValue("@p_strwp",objEmployeeRoster.Wp);
			dbCom.Parameters.AddWithValue("@p_dtshifttimein",objEmployeeRoster.Shifttimein);
			dbCom.Parameters.AddWithValue("@p_dtshifttimeout",objEmployeeRoster.Shifttimeout);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objEmployeeRoster.SessionID_Create);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployeeRoster.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objEmployeeRoster.SessionID_Update);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployeeRoster.UpdatedOn);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public bool IfRecordExists(int empID, int month, int year)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlCommand cmd = new SqlCommand("usp_GetIFRosterExistForEmp", dbConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", empID);
                cmd.Parameters.AddWithValue("@month", month);
                cmd.Parameters.AddWithValue("@year", year);
                
                int result = (int)cmd.ExecuteScalar();
                dbConn.Close();
                
                if (result < 1)
                {
                    return true;
                }
                else return false;

            }
            finally
            {
                dbConn.Close();
            }
           
        }

        public bool GetEmployeeInfoForRoster(int employeeID, RadLabel lblDept,  RadLabel lblDesign,  RadLabel lblEmpName , int userEmpID)
        {
            try
            {
                {
                    if (Connection.HMSConnection.State == ConnectionState.Open)
                        Connection.HMSConnection.Close();
                    SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetDepartmentForEmpTransferForRoster", dbConn);
                    dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
                    
                    dbAdapter.SelectCommand.Parameters.Add("@empID",employeeID);
					
                    DataTable dtEmployeeRoster=new DataTable("EmployeeRoster");

                    dbAdapter.Fill(dtEmployeeRoster);

                    if (dtEmployeeRoster.Rows.Count == 0)
                    {
                        return false;
                    }

					DataRow row = dtEmployeeRoster.Rows[0];
                    lblDept.Text = row["DepartmentName"].ToString();
					lblDesign.Text = row["Designation"].ToString();
					lblEmpName.Text = row["EmployeeName"].ToString();

                    return true;
                }
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return false;
            }
        }

        public void GetShiftTimings(object shifID, RadTimePicker timeIn, RadTimePicker timeOut)
        {
            try
            {
				
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlCommand dbCom=new SqlCommand("usp_GetShiftTimingsByID", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.Add("@p_nid",shifID);

                // timeIn.Value = Convert.ToDateTime(reader["timein"].ToString());
                // timeOut.Value = Convert.ToDateTime(reader["timeout"].ToString());

                SqlParameter pshifttimein=new SqlParameter();
                pshifttimein.ParameterName="@p_dtshifttimein";
                pshifttimein.SqlDbType = SqlDbType.DateTime;
                pshifttimein.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pshifttimein);

                SqlParameter pshifttimeout=new SqlParameter();
                pshifttimeout.ParameterName="@p_dtshifttimeout";
                pshifttimeout.SqlDbType = SqlDbType.DateTime;
                pshifttimeout.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pshifttimeout);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                timeIn.Value = DateTime.Parse(pshifttimein.Value.ToString());
                timeOut.Value = DateTime.Parse(pshifttimeout.Value.ToString());

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
            finally
            {
                dbConn.Close();
            }
        }

        public void LoadRosterListForDept(object deptid, object locid, RadGridView dgv)
        {
            DataTable dt = new DataTable();
            try
            { 
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlCommand cmd = new SqlCommand("usp_GetMonthlyRosterForDepartment", dbConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@deptID", deptid);
                cmd.Parameters.AddWithValue("@locID", locid);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = dt;
                dbConn.Close();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        public void UpdateEmployeeRouster(EmployeeRoster roster)
        {
            try
            {
                SqlConnection dbConn = Connection.HMSConnection;
                if (dbConn.State == ConnectionState.Open)
                    dbConn.Close();

                SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeRoster", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@empno", roster.EmpNo);
                dbCom.Parameters.AddWithValue("@date", roster.Date.ToString("yyyy-MM-dd"));
                dbCom.Parameters.AddWithValue("@nameoy", roster.Year);
                dbCom.Parameters.AddWithValue("@nameom", roster.Month);
                dbCom.Parameters.AddWithValue("@Shiftname", roster.ShiftName);
                dbCom.Parameters.AddWithValue("@shiftID", roster.ShiftId);
                dbCom.Parameters.AddWithValue("@ShiftTimeIn", roster.Shifttimein.ToString("HH:mm:ss"));
                dbCom.Parameters.AddWithValue("@ShiftTimeOut", roster.Shifttimeout.ToString("HH:mm:ss"));
                dbCom.Parameters.AddWithValue("@SessionIDUpdate", roster.SessionID_Update);
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }

        public void LoadMissingRosterListDept(object deptid, object locid, RadGridView dgv)
        {
            dgv.DataSource = null;
            dgv.Rows.Clear();

            DataTable dt = new DataTable();
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlCommand cmd = new SqlCommand("usp_GetMonthlyMissingRosterForDepartment", dbConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@deptID", deptid);
                cmd.Parameters.AddWithValue("@locID", locid);
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);
                dgv.AutoGenerateColumns = false;
                dgv.DataSource = dt;
               
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        public DataTable GetAllRousterEmployeeDepartmentwise(object monthName = null, object departmentID = null, object LocationID = null, object ManagerId = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.HMSConnection;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlDataAdapter dbAdapter;

            dbAdapter = new SqlDataAdapter("usp_GetSubordinateRousterDepartmentwise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            

            if (ManagerId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@managerid", ManagerId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@managerid", System.DBNull.Value);
            }
            
            if (monthName != "" && monthName != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", monthName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@NameofMonth", System.DBNull.Value);
            }
            
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            
            if (LocationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", LocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", System.DBNull.Value);
            }
            
            
            DataTable dtEmployeeAttandence = new DataTable();
            
            dbAdapter.Fill(dtEmployeeAttandence);
            
            return dtEmployeeAttandence;
        }
        public DataTable GetAllRousterEmployeewise(object monthName = null, object EmpNo = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            SqlConnection dbConn = Connection.HMSConnection;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRousterEmployeewise", dbConn);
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


            if (EmpNo != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", EmpNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", System.DBNull.Value);
            }

            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public void UpdateEmployeeDayOFF(EmployeeRoster roster)
        {
        
            SqlConnection dbConn = Connection.HMSConnection;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlCommand dbCom = new SqlCommand("UpdateEmployeeDayOff", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
        
        
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@empno", roster.EmpNo);
            dbCom.Parameters.AddWithValue("@Shiftname", roster.ShiftName);
            dbCom.Parameters.AddWithValue("@shiftID", roster.ShiftId);
            dbCom.Parameters.AddWithValue("@date", roster.Date.ToString("yyyy-MM-dd"));
            dbCom.Parameters.AddWithValue("@nameoy", roster.Year);
            dbCom.Parameters.AddWithValue("@nameom", roster.Month);
            dbCom.Parameters.AddWithValue("@SessionUpdateID", roster.SessionID_Update);
         
        
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        
        public void ResetEmployeeDayOFF(object empno, object nameoy = null, object nameom = null)
        {
        
            SqlConnection dbConn = Connection.HMSConnection;
            if (dbConn.State == ConnectionState.Open)
                dbConn.Close();
            SqlCommand dbCom = new SqlCommand("ResetEmployeeRosterDayOff", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
        
        
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@empno", empno);
            dbCom.Parameters.AddWithValue("@nameoy", nameoy);
            dbCom.Parameters.AddWithValue("@nameom", nameom);
        
        
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        
        

	#endregion 


    }
}
