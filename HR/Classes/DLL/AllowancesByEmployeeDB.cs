using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class AllowancesByEmployeeDB
    {
        SqlConnection dbConn = Connection.HMSConnection;

        public string InsertDepartmentalAllowance(AllowancesByEmployee objAllowancesByEmployee)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			
			SqlCommand dbCom=new SqlCommand("usp_InsertAllowancesByEmployee", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByEmployee.AllowanceId);
			dbCom.Parameters.Add("@p_nEmployeeId",objAllowancesByEmployee.EmployeeId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByEmployee.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByEmployee.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByEmployee.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByEmployee.AffectedDate);
            if (objAllowancesByEmployee.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByEmployee.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
			dbCom.Parameters.Add("@p_nSessionID_Create",objAllowancesByEmployee.SessionID_Create);
			dbCom.Parameters.Add("@p_dtCreatedOn",objAllowancesByEmployee.CreatedOn);
		

			/*Output Parameters*/
			SqlParameter pMessage=new SqlParameter();
			pMessage.ParameterName="@MessageText";
			pMessage.SqlDbType = SqlDbType.VarChar;
			pMessage.Size = 120;
			pMessage.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMessage);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
			return pMessage.Value.ToString();

		}

		public AllowancesByEmployee GetAllowancesByEmployee(Int32 id)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetAllowancesByEmployee", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pAllowanceId=new SqlParameter();
			pAllowanceId.ParameterName="@p_nAllowanceId";
			pAllowanceId.SqlDbType = SqlDbType.Int;
			pAllowanceId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAllowanceId);

			SqlParameter pEmployeeId=new SqlParameter();
			pEmployeeId.ParameterName="@p_nEmployeeId";
			pEmployeeId.SqlDbType = SqlDbType.Int;
			pEmployeeId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeId);

			SqlParameter pIsPercentage=new SqlParameter();
			pIsPercentage.ParameterName="@p_bIsPercentage";
			pIsPercentage.SqlDbType = SqlDbType.Bit;
			pIsPercentage.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsPercentage);

			SqlParameter pValue=new SqlParameter();
			pValue.ParameterName="@p_nValue";
			pValue.SqlDbType = SqlDbType.Int;
			pValue.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pValue);

			SqlParameter pAffectedDate=new SqlParameter();
			pAffectedDate.ParameterName="@p_dtAffectedDate";
			pAffectedDate.SqlDbType = SqlDbType.DateTime;
			pAffectedDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAffectedDate);

			SqlParameter pExpiryDate=new SqlParameter();
			pExpiryDate.ParameterName="@p_dtExpiryDate";
			pExpiryDate.SqlDbType = SqlDbType.DateTime;
			pExpiryDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAffectedDate);

			
			SqlParameter pIsCalulatedOnGross =new SqlParameter();
			pIsCalulatedOnGross.ParameterName="@p_bIsCalulatedOnGross";
			pIsCalulatedOnGross.SqlDbType = SqlDbType.Bit;
			pIsCalulatedOnGross.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsCalulatedOnGross);



			//SqlParameter pSessionID_Create=new SqlParameter();
			//pSessionID_Create.ParameterName="@p_nSessionID_Create";
			//pSessionID_Create.SqlDbType = SqlDbType.Int;
			//pSessionID_Create.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pSessionID_Create);

			//SqlParameter pCreatedOn=new SqlParameter();
			//pCreatedOn.ParameterName="@p_dtCreatedOn";
			//pCreatedOn.SqlDbType = SqlDbType.DateTime;
			//pCreatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedOn);

			//SqlParameter pSessionID_Update=new SqlParameter();
			//pSessionID_Update.ParameterName="@p_nSessionID_Update";
			//pSessionID_Update.SqlDbType = SqlDbType.Int;
			//pSessionID_Update.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pSessionID_Update);

			//SqlParameter pUpdatedOn=new SqlParameter();
			//pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			//pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			//pUpdatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			AllowancesByEmployee objAllowancesByEmployee = new AllowancesByEmployee();

			objAllowancesByEmployee.AllowanceId = Int32.Parse(pAllowanceId.Value.ToString());
			objAllowancesByEmployee.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString());
			objAllowancesByEmployee.IsPercentage = Boolean.Parse(pIsPercentage.Value.ToString());
			objAllowancesByEmployee.isCalulatedOnGross = Boolean.Parse(pIsCalulatedOnGross.Value.ToString());
			objAllowancesByEmployee.Value = Int32.Parse(pValue.Value.ToString());
			objAllowancesByEmployee.AffectedDate = DateTime.Parse(pAffectedDate.Value.ToString());
			objAllowancesByEmployee.ExpirtyDate = DateTime.Parse(pExpiryDate.Value.ToString());
			//objAllowancesByEmployee.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			//objAllowancesByEmployee.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objAllowancesByEmployee.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objAllowancesByEmployee.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objAllowancesByEmployee.Id = id;

			return objAllowancesByEmployee;
		}

		public DataTable GetAllAllowancesByEmployee(object id = null,
                                           object allowanceId = null,
                                           object EmployeeId = null,
                                           object affectedDate = null,
										   object expiryDate = null,
                                           object fromDate = null,
                                           object toDate = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAllowancesByEmployee", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
			if(allowanceId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAllowanceId",allowanceId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAllowanceId",System.DBNull.Value);
			}
			if(EmployeeId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeId",EmployeeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeId",System.DBNull.Value);
			}
			
			if(affectedDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate",affectedDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate",System.DBNull.Value);
			}
			if(expiryDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate",expiryDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate",System.DBNull.Value);
			}
			
			
			if(fromDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtFromDate",fromDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtFromDate",System.DBNull.Value);
			}

			
			if(toDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtToDate",toDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtToDate",System.DBNull.Value);
			}
			

			DataTable dtAllowancesByEmployee=new DataTable("AllowancesByEmployee");

			dbAdapter.Fill(dtAllowancesByEmployee);

			return dtAllowancesByEmployee;
		}

		public void DeleteAllowancesByEmployee(Int32 id)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteAllowancesByEmployee", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public string UpdateAllowancesByEmployee(AllowancesByEmployee objAllowancesByEmployee)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateAllowancesByEmployee", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objAllowancesByEmployee.Id);
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByEmployee.AllowanceId);
			dbCom.Parameters.Add("@p_nEmployeeId",objAllowancesByEmployee.EmployeeId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByEmployee.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByEmployee.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByEmployee.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByEmployee.AffectedDate);
            if (objAllowancesByEmployee.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByEmployee.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
			dbCom.Parameters.Add("@p_nSessionID_Update",objAllowancesByEmployee.SessionID_Update);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objAllowancesByEmployee.UpdatedOn);

			
			/*Output Parameters*/
			SqlParameter pMessage=new SqlParameter();
			pMessage.ParameterName="@MessageText";
			pMessage.SqlDbType = SqlDbType.VarChar;
			pMessage.Size = 120;
			pMessage.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMessage);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
			return pMessage.Value.ToString();
		}

    }
}
