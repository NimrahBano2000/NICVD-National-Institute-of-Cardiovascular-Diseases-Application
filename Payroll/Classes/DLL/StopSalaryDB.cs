using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Payroll
{
    public class StopSalaryDB
    {
        SqlConnection dbConn = Connection.HMSConnection;
        
        #region  Methods 
		
		public void InsertPayroll_StopSalary(StopSalary objPayroll_StopSalary)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertPayroll_StopSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objPayroll_StopSalary.EmployeeId);
			dbCom.Parameters.AddWithValue("@p_byMonth",objPayroll_StopSalary.Month);
			dbCom.Parameters.AddWithValue("@p_nYear",objPayroll_StopSalary.Year);
			dbCom.Parameters.AddWithValue("@p_strReason",objPayroll_StopSalary.Reason);
			dbCom.Parameters.AddWithValue("@p_dtStopDate",objPayroll_StopSalary.StopDate);
			//dbCom.Parameters.AddWithValue("@p_dtReleaseDate",objPayroll_StopSalary.ReleaseDate);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objPayroll_StopSalary.SessionID_Created);
		

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		
		}

		public StopSalary GetPayroll_StopSalary(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetPayroll_StopSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pEmployeeID=new SqlParameter();
			pEmployeeID.ParameterName="@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.Int;
			pEmployeeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

			SqlParameter pMonth=new SqlParameter();
			pMonth.ParameterName="@p_byMonth";
			pMonth.SqlDbType = SqlDbType.TinyInt;
			pMonth.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMonth);

			SqlParameter pYear=new SqlParameter();
			pYear.ParameterName="@p_nYear";
			pYear.SqlDbType = SqlDbType.SmallInt;
			pYear.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pYear);

			SqlParameter pReason=new SqlParameter();
			pReason.ParameterName="@p_strReason";
			pReason.SqlDbType = SqlDbType.VarChar;
			pReason.Size = 200;
			pReason.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pReason);

			SqlParameter pStopDate=new SqlParameter();
			pStopDate.ParameterName="@p_dtStopDate";
			pStopDate.SqlDbType = SqlDbType.DateTime;
			pStopDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pStopDate);

			SqlParameter pReleaseDate=new SqlParameter();
			pReleaseDate.ParameterName="@p_dtReleaseDate";
			pReleaseDate.SqlDbType = SqlDbType.DateTime;
			pReleaseDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pReleaseDate);

			SqlParameter pSessionID_Create=new SqlParameter();
			pSessionID_Create.ParameterName="@p_nSessionID_Create";
			pSessionID_Create.SqlDbType = SqlDbType.Int;
			pSessionID_Create.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Create);

			SqlParameter pSessionID_Update=new SqlParameter();
			pSessionID_Update.ParameterName="@p_nSessionID_Update";
			pSessionID_Update.SqlDbType = SqlDbType.Int;
			pSessionID_Update.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Update);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

                StopSalary objPayroll_StopSalary = new StopSalary();

			objPayroll_StopSalary.EmployeeId = Int32.Parse(pEmployeeID.Value.ToString());
			objPayroll_StopSalary.Month = Byte.Parse(pMonth.Value.ToString());
			objPayroll_StopSalary.Year = Int16.Parse(pYear.Value.ToString());
			objPayroll_StopSalary.Reason = pReason.Value.ToString();
			objPayroll_StopSalary.StopDate = DateTime.Parse(pStopDate.Value.ToString());
			objPayroll_StopSalary.ReleaseDate = DateTime.Parse(pReleaseDate.Value.ToString());
			objPayroll_StopSalary.SessionID_Created = Int32.Parse(pSessionID_Create.Value.ToString());
			objPayroll_StopSalary.SessionID_Updated = Int32.Parse(pSessionID_Update.Value.ToString());
			objPayroll_StopSalary.Id = id;

			return objPayroll_StopSalary;
		}

		public DataTable GetAllPayroll_StopSalary(
            object id=null,
            object employeeID=null,
            object month=null,
            object year=null,
            object reason=null,
            object stopDate=null,
            object releaseDate=null,
            object sessionID_Create=null,
            object sessionID_Update=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPayroll_StopSalary", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",System.DBNull.Value);
			}
			if(month!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byMonth",month);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byMonth",System.DBNull.Value);
			}
			if(year!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nYear",year);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nYear",System.DBNull.Value);
			}
			if(reason!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strReason",reason);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strReason",System.DBNull.Value);
			}
			if(stopDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtStopDate",stopDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtStopDate",System.DBNull.Value);
			}
			if(releaseDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtReleaseDate",releaseDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtReleaseDate",System.DBNull.Value);
			}
			if(sessionID_Create!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",sessionID_Create);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",System.DBNull.Value);
			}
			if(sessionID_Update!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",sessionID_Update);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",System.DBNull.Value);
			}

			DataTable dtPayroll_StopSalary=new DataTable("Payroll_StopSalary");

			dbAdapter.Fill(dtPayroll_StopSalary);

			return dtPayroll_StopSalary;
		}

		public void DeletePayroll_StopSalary(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeletePayroll_StopSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdatePayroll_StopSalary(StopSalary objPayroll_StopSalary)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdatePayroll_StopSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objPayroll_StopSalary.Id);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objPayroll_StopSalary.EmployeeId);
			dbCom.Parameters.AddWithValue("@p_byMonth",objPayroll_StopSalary.Month);
			dbCom.Parameters.AddWithValue("@p_nYear",objPayroll_StopSalary.Year);
			dbCom.Parameters.AddWithValue("@p_strReason",objPayroll_StopSalary.Reason);
			dbCom.Parameters.AddWithValue("@p_dtStopDate",objPayroll_StopSalary.StopDate);
			//dbCom.Parameters.AddWithValue("@p_dtReleaseDate",objPayroll_StopSalary.ReleaseDate);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objPayroll_StopSalary.SessionID_Updated);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
