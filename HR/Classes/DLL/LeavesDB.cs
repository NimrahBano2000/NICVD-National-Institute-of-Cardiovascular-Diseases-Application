using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    internal class LeavesDB
    {
        public DataRow LastLeaveTaken(String empid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetLastLeaveTaken", dbConn);
            dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
			
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmpID",empid);
            DataTable dtLeaves=new DataTable("Leaves");
			dbAdapter.Fill(dtLeaves);
            DataRow row = dtLeaves.Rows[0];
            return row;
        }

        public DataTable MaternityLoadGrid(int empNo)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter data = new SqlDataAdapter("usp_getMaternetityLeavesGrid", dbConn);
                data.SelectCommand.CommandType = CommandType.StoredProcedure;
                data.SelectCommand.Parameters.AddWithValue("@employeeID", empNo);
                DataTable dt = new DataTable();
                data.Fill(dt);

                return dt;

                //dataGridView1.DataSource = dt;

                //lastLeaveType = dataGridView1.Rows[0].Cells[1].Value.ToString();
                //HRUserlast = dataGridView1.Rows[0].Cells[5].Value.ToString().Trim();
                //lastLeaveEndDate = Convert.ToDateTime(dataGridView1.Rows[0].Cells[3].Value);

            }
            catch (Exception e)
            {
				Helper.ErrorMessage(e);
				return null;
            }
        }

        public bool AreMaternetityLeavesAvailable(int empNo)
        {

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;

                SqlCommand cmd = new SqlCommand("usp_getMaternetityLeaveCount", dbConn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", empNo);

                int maternityLeaveCount = (int)cmd.ExecuteScalar();
                dbConn.Close();
                
                if (maternityLeaveCount >= 6)
                {
                    //Logger("SUCCESS : OK || areMaternetityLeavesAvailable() || frmLeave.cs");
                    return false;
                }
                else
                {
                   // Logger("SUCCESS : OK || areMaternetityLeavesAvailable() || frmLeave.cs");
                    return true;
                }
                

            }
            catch (Exception exception)
            {
                //Logger("ERROR : " + exception.Message.ToString() + " || areMaternetityLeavesAvailable() || frmLeave.cs || " + (new System.Diagnostics.StackFrame(0, true)).GetFileLineNumber().ToString());
                //MessageBox.Show(exception.Message);
                //throw exception;
                return false;
            }
        }

        #region  Methods 

		public void InsertLeaves(Leaves objLeaves)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertLeaves", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nEmpID",objLeaves.EmpID);
			dbCom.Parameters.AddWithValue("@p_byLeaveID",objLeaves.LeaveID);
			dbCom.Parameters.AddWithValue("@p_dtStartdate",objLeaves.Startdate);
			dbCom.Parameters.AddWithValue("@p_dtEnddate",objLeaves.Enddate);
			dbCom.Parameters.AddWithValue("@p_byTotalDays",objLeaves.TotalDays);
			dbCom.Parameters.AddWithValue("@p_strRemarks",objLeaves.Remarks);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objLeaves.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objLeaves.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strTerminal",objLeaves.Terminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP",objLeaves.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objLeaves.IsActive);
			dbCom.Parameters.AddWithValue("@p_byBranchID",objLeaves.BranchID);

 			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

		public Leaves GetLeaves(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetLeaves", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

 /*Output Parameters*/
			SqlParameter pEmpID=new SqlParameter();
			pEmpID.ParameterName="@p_nEmpID";
			pEmpID.SqlDbType = SqlDbType.Int;
			pEmpID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmpID);

			SqlParameter pLeaveID=new SqlParameter();
			pLeaveID.ParameterName="@p_byLeaveID";
			pLeaveID.SqlDbType = SqlDbType.TinyInt;
			pLeaveID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLeaveID);

			SqlParameter pStartdate=new SqlParameter();
			pStartdate.ParameterName="@p_dtStartdate";
			pStartdate.SqlDbType = SqlDbType.DateTime;
			pStartdate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pStartdate);

			SqlParameter pEnddate=new SqlParameter();
			pEnddate.ParameterName="@p_dtEnddate";
			pEnddate.SqlDbType = SqlDbType.DateTime;
			pEnddate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEnddate);

			SqlParameter pTotalDays=new SqlParameter();
			pTotalDays.ParameterName="@p_byTotalDays";
			pTotalDays.SqlDbType = SqlDbType.TinyInt;
			pTotalDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTotalDays);

			SqlParameter pRemarks=new SqlParameter();
			pRemarks.ParameterName="@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 150;
			pRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			Leaves objLeaves = new Leaves();

			objLeaves.EmpID = Int32.Parse(pEmpID.Value.ToString());
			objLeaves.LeaveID = Byte.Parse(pLeaveID.Value.ToString());
			objLeaves.Startdate = DateTime.Parse(pStartdate.Value.ToString());
			objLeaves.Enddate = DateTime.Parse(pEnddate.Value.ToString());
			objLeaves.TotalDays = Byte.Parse(pTotalDays.Value.ToString());
			objLeaves.Remarks = pRemarks.Value.ToString();
			objLeaves.Id = id;

			return objLeaves;
		}

		public DataTable GetAllLeaves(object empID=null, object leaveID=null, object createdBy = null, object branchID = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLeaves", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			
			if(empID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmpID",empID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmpID",System.DBNull.Value);
			}
			if(leaveID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byLeaveID",leaveID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byLeaveID",System.DBNull.Value);
			}
			
			if(createdBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy",createdBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy",System.DBNull.Value);
			}
			
			if(branchID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBranchID",branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBranchID",System.DBNull.Value);
			}

			DataTable dtLeaves=new DataTable("Leaves");

			dbAdapter.Fill(dtLeaves);

			return dtLeaves;
		}

		public void DeleteLeaves(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteLeaves", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		//public void UpdateLeaves(Leaves objLeaves)
		//{
  //          if (Connection.HMSConnection.State == ConnectionState.Open)
  //              Connection.HMSConnection.Close();
  //          SqlConnection dbConn = Connection.HMSConnection;
		//	SqlCommand dbCom=new SqlCommand("usp_UpdateLeaves", dbConn);
		//	dbCom.CommandType=CommandType.StoredProcedure;


  //          /*Input Parameters*/
		//	dbCom.Parameters.AddWithValue("@p_nid",objLeaves.Id);
		//	dbCom.Parameters.AddWithValue("@p_nEmpID",objLeaves.EmpID);
		//	dbCom.Parameters.AddWithValue("@p_byLeaveID",objLeaves.LeaveID);
		//	dbCom.Parameters.AddWithValue("@p_dtStartdate",objLeaves.Startdate);
		//	dbCom.Parameters.AddWithValue("@p_dtEnddate",objLeaves.Enddate);
		//	dbCom.Parameters.AddWithValue("@p_byTotalDays",objLeaves.TotalDays);
		//	dbCom.Parameters.AddWithValue("@p_strRemarks",objLeaves.Remarks);
		//	dbCom.Parameters.AddWithValue("@p_nCreatedBy",objLeaves.CreatedBy);
		//	dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objLeaves.CreatedOn);
		//	dbCom.Parameters.AddWithValue("@p_strTerminal",objLeaves.Terminal);
		//	dbCom.Parameters.AddWithValue("@p_strTerminalIP",objLeaves.TerminalIP);
		//	dbCom.Parameters.AddWithValue("@p_bIsActive",objLeaves.IsActive);
		//	dbCom.Parameters.AddWithValue("@p_byBranchID",objLeaves.BranchID);

		//		dbConn.Open();
		//		dbCom.ExecuteNonQuery();
		//		dbConn.Close();
		//}

        public int GetCasualLeaveBalance(Int32 employeeID, int year)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_GetLeaveBalance", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;
			
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@employeeID", employeeID);
                dbCom.Parameters.AddWithValue("@ForYear", year);

                dbConn.Open();
                int casualBalance = (int)dbCom.ExecuteScalar();
                dbConn.Close();

                return casualBalance;
            }
            catch (Exception e)
            {
				Helper.ErrorMessage(e);
                return -1;
            }
        }

        public int GetSpecialEmployeeLeaveCount(Int32 employeeID)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_GetLeaveCount", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;

                int annualLeaves = 0;
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@employeeID", employeeID);
                
                SqlDataAdapter cda = new SqlDataAdapter(dbCom);
                DataTable cdt = new DataTable();
                cda.Fill(cdt);
                if (cdt.Rows.Count > 0) 
                {
                    annualLeaves = Convert.ToInt32(cdt.Rows[0]["LeaveCount"].ToString());
                }
				return annualLeaves;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return -1;
            }
        }

	#endregion 

    }
}
