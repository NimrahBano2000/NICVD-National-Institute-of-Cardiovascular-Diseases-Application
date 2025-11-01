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
    public class AllowancesByDesignationDB
    {
        SqlConnection dbConn = Connection.HMSConnection;

        public string InsertDesignationAllowance(AllowancesByDesignation objAllowancesByDesignation)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			
			SqlCommand dbCom=new SqlCommand("usp_InsertAllowancesByDesignation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByDesignation.AllowanceId);
			dbCom.Parameters.Add("@p_nDesignationId",objAllowancesByDesignation.DesignationId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByDesignation.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByDesignation.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByDesignation.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByDesignation.AffectedDate);
            if (objAllowancesByDesignation.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByDesignation.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
			dbCom.Parameters.Add("@p_nSessionID_Create",objAllowancesByDesignation.SessionID_Create);
			dbCom.Parameters.Add("@p_dtCreatedOn",objAllowancesByDesignation.CreatedOn);
		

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

		public AllowancesByDesignation GetAllowancesByDesignation(Int32 id)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetAllowancesByDesignation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pAllowanceId=new SqlParameter();
			pAllowanceId.ParameterName="@p_nAllowanceId";
			pAllowanceId.SqlDbType = SqlDbType.Int;
			pAllowanceId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAllowanceId);

			SqlParameter pDesignationID=new SqlParameter();
			pDesignationID.ParameterName="@p_nDesignationId";
			pDesignationID.SqlDbType = SqlDbType.Int;
			pDesignationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDesignationID);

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

			AllowancesByDesignation objAllowancesByDesignation = new AllowancesByDesignation();

			objAllowancesByDesignation.AllowanceId = Int32.Parse(pAllowanceId.Value.ToString());
			objAllowancesByDesignation.DesignationId = Int32.Parse(pDesignationID.Value.ToString());
			objAllowancesByDesignation.IsPercentage = Boolean.Parse(pIsPercentage.Value.ToString());
			objAllowancesByDesignation.isCalulatedOnGross = Boolean.Parse(pIsCalulatedOnGross.Value.ToString());
			objAllowancesByDesignation.Value = Int32.Parse(pValue.Value.ToString());
			objAllowancesByDesignation.AffectedDate = DateTime.Parse(pAffectedDate.Value.ToString());
			objAllowancesByDesignation.ExpirtyDate = DateTime.Parse(pExpiryDate.Value.ToString());
			//objAllowancesByDesignation.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			//objAllowancesByDesignation.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objAllowancesByDesignation.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objAllowancesByDesignation.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objAllowancesByDesignation.Id = id;

			return objAllowancesByDesignation;
		}

		public DataTable GetAllAllowancesByDesignation(object id = null,
                                           object allowanceId = null,
                                           object designationID = null,
                                           object affectedDate = null,
										   object expiryDate = null,
                                           object fromDate = null,
                                           object toDate = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAllowancesByDesignation", dbConn);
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
			if(designationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationId",designationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationId",System.DBNull.Value);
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
			

			DataTable dtAllowancesByDesignation=new DataTable("AllowancesByDesignation");

			dbAdapter.Fill(dtAllowancesByDesignation);

			return dtAllowancesByDesignation;
		}

		public void DeleteAllowancesByDesignation(Int32 id)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteAllowancesByDesignation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public string UpdateAllowancesByDesignation(AllowancesByDesignation objAllowancesByDesignation)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateAllowancesByDesignation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objAllowancesByDesignation.Id);
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByDesignation.AllowanceId);
			dbCom.Parameters.Add("@p_nDesignationId",objAllowancesByDesignation.DesignationId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByDesignation.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByDesignation.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByDesignation.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByDesignation.AffectedDate);
            if (objAllowancesByDesignation.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByDesignation.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
			dbCom.Parameters.Add("@p_nSessionID_Update",objAllowancesByDesignation.SessionID_Update);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objAllowancesByDesignation.UpdatedOn);

			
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
