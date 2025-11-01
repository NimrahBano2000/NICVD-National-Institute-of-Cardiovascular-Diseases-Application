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
    public class PayrollAttendanceDetailDB
    {
        #region  Methods 

	//	public Int32 InsertPayrollAttendanceDetail(PayrollAttendanceDetail objPayrollAttendanceDetail)
	//	{
			
	//		 if (Connection.HMSConnection.State == ConnectionState.Open)
 //                   Connection.HMSConnection.Close();
 //               SqlConnection dbConn = Connection.HMSConnection;
	//		SqlCommand dbCom=new SqlCommand("usp_InsertPayrollAttendanceDetail", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nSessionID_Create",objPayrollAttendanceDetail.SessionID_Create);
	//		dbCom.Parameters.Add("@p_dtCreatedOn",objPayrollAttendanceDetail.CreatedOn);
	//		dbCom.Parameters.Add("@p_nSessionID_Update",objPayrollAttendanceDetail.SessionID_Update);
	//		dbCom.Parameters.Add("@p_dtUpdatedOn",objPayrollAttendanceDetail.UpdatedOn);
	//		dbCom.Parameters.Add("@p_byDaysPresent",objPayrollAttendanceDetail.DaysPresent);
	//		dbCom.Parameters.Add("@p_byDaysAbsent",objPayrollAttendanceDetail.DaysAbsent);
	//		dbCom.Parameters.Add("@p_byPaidLeaves",objPayrollAttendanceDetail.PaidLeaves);
	//		dbCom.Parameters.Add("@p_byUnPaidLeaves",objPayrollAttendanceDetail.UnPaidLeaves);
	//		dbCom.Parameters.Add("@p_byHRDays",objPayrollAttendanceDetail.HRDays);
	//		dbCom.Parameters.Add("@p_strHRRemarks",objPayrollAttendanceDetail.HRRemarks);
	//		dbCom.Parameters.Add("@p_bySalaryDays",objPayrollAttendanceDetail.SalaryDays);
	//		dbCom.Parameters.Add("@p_byHolidays",objPayrollAttendanceDetail.Holidays);

 ///*Output Parameters*/
	//		SqlParameter pId=new SqlParameter();
	//		pId.ParameterName="@p_nId";
	//		pId.SqlDbType = SqlDbType.Int;
	//		pId.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pId);

	//		SqlParameter pEmployeeID=new SqlParameter();
	//		pEmployeeID.ParameterName="@p_nEmployeeID";
	//		pEmployeeID.SqlDbType = SqlDbType.Int;
	//		pEmployeeID.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pEmployeeID);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
	//		objPayrollAttendanceDetail.Id = Int32.Parse(pId.Value.ToString());
	//		objPayrollAttendanceDetail.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());

	//		return Int32.Parse(pId.Value.ToString());
	//	}

		public PayrollAttendanceDetail GetPayrollAttendanceDetail(Int32 id, Int32 employeeID)
		{
			
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetPayrollAttendanceDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);
			dbCom.Parameters.Add("@p_nEmployeeID",employeeID);

			/*Output Parameters*/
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

			SqlParameter pDaysPresent=new SqlParameter();
			pDaysPresent.ParameterName="@p_byDaysPresent";
			pDaysPresent.SqlDbType = SqlDbType.TinyInt;
			pDaysPresent.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDaysPresent);

			SqlParameter pDaysAbsent=new SqlParameter();
			pDaysAbsent.ParameterName="@p_byDaysAbsent";
			pDaysAbsent.SqlDbType = SqlDbType.TinyInt;
			pDaysAbsent.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDaysAbsent);

			SqlParameter pPaidLeaves=new SqlParameter();
			pPaidLeaves.ParameterName="@p_byPaidLeaves";
			pPaidLeaves.SqlDbType = SqlDbType.TinyInt;
			pPaidLeaves.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPaidLeaves);

			SqlParameter pUnPaidLeaves=new SqlParameter();
			pUnPaidLeaves.ParameterName="@p_byUnPaidLeaves";
			pUnPaidLeaves.SqlDbType = SqlDbType.TinyInt;
			pUnPaidLeaves.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUnPaidLeaves);

			SqlParameter pHRDays=new SqlParameter();
			pHRDays.ParameterName="@p_byHRDays";
			pHRDays.SqlDbType = SqlDbType.SmallInt;
			pHRDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHRDays);

			SqlParameter pHRRemarks=new SqlParameter();
			pHRRemarks.ParameterName="@p_strHRRemarks";
			pHRRemarks.SqlDbType = SqlDbType.VarChar;
			pHRRemarks.Size = 100;
			pHRRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHRRemarks);

			SqlParameter pSalaryDays=new SqlParameter();
			pSalaryDays.ParameterName="@p_bySalaryDays";
			pSalaryDays.SqlDbType = SqlDbType.TinyInt;
			pSalaryDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSalaryDays);

			SqlParameter pHolidays=new SqlParameter();
			pHolidays.ParameterName="@p_byHolidays";
			pHolidays.SqlDbType = SqlDbType.TinyInt;
			pHolidays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHolidays);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			PayrollAttendanceDetail objPayrollAttendanceDetail = new PayrollAttendanceDetail();

			objPayrollAttendanceDetail.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			objPayrollAttendanceDetail.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objPayrollAttendanceDetail.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			objPayrollAttendanceDetail.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objPayrollAttendanceDetail.DaysPresent = Byte.Parse(pDaysPresent.Value.ToString());
			objPayrollAttendanceDetail.DaysAbsent = Byte.Parse(pDaysAbsent.Value.ToString());
			objPayrollAttendanceDetail.PaidLeaves = Byte.Parse(pPaidLeaves.Value.ToString());
			objPayrollAttendanceDetail.UnPaidLeaves = Byte.Parse(pUnPaidLeaves.Value.ToString());
			objPayrollAttendanceDetail.HRDays = Byte.Parse(pHRDays.Value.ToString());
			objPayrollAttendanceDetail.HRRemarks = pHRRemarks.Value.ToString();
			objPayrollAttendanceDetail.SalaryDays = Byte.Parse(pSalaryDays.Value.ToString());
			objPayrollAttendanceDetail.Holidays = Byte.Parse(pHolidays.Value.ToString());
			objPayrollAttendanceDetail.Id = id;
			objPayrollAttendanceDetail.EmployeeID = employeeID;

			return objPayrollAttendanceDetail;
		}

		public DataTable GetAllPayrollAttendanceDetail(object id)
		{
			try
			{
				
				 if (Connection.HMSConnection.State == ConnectionState.Open)
						Connection.HMSConnection.Close();
					SqlConnection dbConn = Connection.HMSConnection;
				SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPayrollAttendanceDetail", dbConn);
				dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			

				DataTable dtPayrollAttendanceDetail=new DataTable("PayrollAttendanceDetail");

				dbAdapter.Fill(dtPayrollAttendanceDetail);

				return dtPayrollAttendanceDetail;
			}
			catch (Exception ex)
			{
				Helper.ErrorMessage(ex)	;
				return null ;
			}
		}

	//	public void DeletePayrollAttendanceDetail(Int32 id, Int32 employeeID)
	//	{
			
	//		 if (Connection.HMSConnection.State == ConnectionState.Open)
 //                   Connection.HMSConnection.Close();
 //               SqlConnection dbConn = Connection.HMSConnection;
	//		SqlCommand dbCom=new SqlCommand("usp_DeletePayrollAttendanceDetail", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nId",id);
	//		dbCom.Parameters.Add("@p_nEmployeeID",employeeID);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
	//	}

		public void UpdatePayrollAttendanceDetail(PayrollAttendanceDetail objPayrollAttendanceDetail)
		{
			
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdatePayrollAttendanceDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objPayrollAttendanceDetail.Id);
			dbCom.Parameters.Add("@p_nEmployeeID",objPayrollAttendanceDetail.EmployeeID);
			dbCom.Parameters.Add("@p_nSessionID_Update",objPayrollAttendanceDetail.SessionID_Update);
			dbCom.Parameters.Add("@p_byHRDays",objPayrollAttendanceDetail.HRDays);
			dbCom.Parameters.Add("@p_strHRRemarks",objPayrollAttendanceDetail.HRRemarks);
			dbCom.Parameters.Add("@p_bySalaryDays",objPayrollAttendanceDetail.SalaryDays);
			

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
