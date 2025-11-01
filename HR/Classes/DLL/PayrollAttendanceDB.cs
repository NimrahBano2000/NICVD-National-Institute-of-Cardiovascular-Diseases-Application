using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PayrollAttendanceDB
    {
        #region  Methods 

	//	public Int32 InsertPayrollAttendance(PayrollAttendance objPayrollAttendance)
	//	{

	//		 if (Connection.HMSConnection.State == ConnectionState.Open)
 //                   Connection.HMSConnection.Close();
 //               SqlConnection dbConn = Connection.HMSConnection;
	//		SqlCommand dbCom=new SqlCommand("usp_InsertPayrollAttendance", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nPayrollYear",objPayrollAttendance.PayrollYear);
	//		dbCom.Parameters.Add("@p_byPayrollMonth",objPayrollAttendance.PayrollMonth);
	//		dbCom.Parameters.Add("@p_nOraganizationID",objPayrollAttendance.OraganizationID);
	//		dbCom.Parameters.Add("@p_dtCreatedOn",objPayrollAttendance.CreatedOn);
	//		dbCom.Parameters.Add("@p_dtUpdatedOn",objPayrollAttendance.UpdatedOn);
	//		dbCom.Parameters.Add("@p_byTotalDays",objPayrollAttendance.TotalDays);
	//		dbCom.Parameters.Add("@p_byWorkingDays",objPayrollAttendance.WorkingDays);
	//		dbCom.Parameters.Add("@p_bIsLocked",objPayrollAttendance.IsLocked);

 ///*Output Parameters*/
	//		SqlParameter pId=new SqlParameter();
	//		pId.ParameterName="@p_nId";
	//		pId.SqlDbType = SqlDbType.Int;
	//		pId.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pId);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
	//		objPayrollAttendance.Id = Int32.Parse(pId.Value.ToString());

	//		return Int32.Parse(pId.Value.ToString());
	//	}

		public PayrollAttendance GetPayrollAttendance(Int32 id)
		{

			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetPayrollAttendance", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pPayrollYear=new SqlParameter();
			pPayrollYear.ParameterName="@p_nPayrollYear";
			pPayrollYear.SqlDbType = SqlDbType.SmallInt;
			pPayrollYear.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPayrollYear);

			SqlParameter pPayrollMonth=new SqlParameter();
			pPayrollMonth.ParameterName="@p_byPayrollMonth";
			pPayrollMonth.SqlDbType = SqlDbType.TinyInt;
			pPayrollMonth.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPayrollMonth);

			SqlParameter pOraganizationID=new SqlParameter();
			pOraganizationID.ParameterName="@p_nOraganizationID";
			pOraganizationID.SqlDbType = SqlDbType.Int;
			pOraganizationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pOraganizationID);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pTotalDays=new SqlParameter();
			pTotalDays.ParameterName="@p_byTotalDays";
			pTotalDays.SqlDbType = SqlDbType.TinyInt;
			pTotalDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTotalDays);

			SqlParameter pWorkingDays=new SqlParameter();
			pWorkingDays.ParameterName="@p_byWorkingDays";
			pWorkingDays.SqlDbType = SqlDbType.TinyInt;
			pWorkingDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkingDays);

			SqlParameter pIsLocked=new SqlParameter();
			pIsLocked.ParameterName="@p_bIsLocked";
			pIsLocked.SqlDbType = SqlDbType.Bit;
			pIsLocked.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsLocked);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			PayrollAttendance objPayrollAttendance = new PayrollAttendance();

			objPayrollAttendance.PayrollYear = Int32.Parse(pPayrollYear.Value.ToString());
			objPayrollAttendance.PayrollMonth = Int32.Parse(pPayrollMonth.Value.ToString());
			objPayrollAttendance.OraganizationID = Int32.Parse(pOraganizationID.Value.ToString());
			objPayrollAttendance.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objPayrollAttendance.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objPayrollAttendance.TotalDays = Int32.Parse(pTotalDays.Value.ToString());
			objPayrollAttendance.WorkingDays = Int32.Parse(pWorkingDays.Value.ToString());
			objPayrollAttendance.IsLocked = Boolean.Parse(pIsLocked.Value.ToString());
			objPayrollAttendance.Id = id;

			return objPayrollAttendance;
		}

		public DataTable GetAllPayrollAttendance(object payrollYear=null, object payrollMonth=null, object isLocked=null)
		{

			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPayrollAttendance", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			
			if(payrollYear!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nPayrollYear",payrollYear);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nPayrollYear",System.DBNull.Value);
			}
			if(payrollMonth!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byPayrollMonth",payrollMonth);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byPayrollMonth",System.DBNull.Value);
			}
			
			if(isLocked!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsLocked",isLocked);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsLocked",System.DBNull.Value);
			}

			DataTable dtPayrollAttendance=new DataTable("PayrollAttendance");

			dbAdapter.Fill(dtPayrollAttendance);

			return dtPayrollAttendance;
		}

		public void LockPayrollAttendance(Int32 id)
		{

			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_LockPayrollAttendance", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		
	#endregion 

    }
}
