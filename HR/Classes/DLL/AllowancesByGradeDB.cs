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
    public class AllowancesByGradeDB
    {
        SqlConnection dbConn = Connection.HMSConnection;

        public string InsertDepartmentalAllowance(AllowancesByGrade objAllowancesByGrade)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			
			SqlCommand dbCom=new SqlCommand("usp_InsertAllowancesByGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByGrade.AllowanceId);
			dbCom.Parameters.Add("@p_nGradeId",objAllowancesByGrade.GradeId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByGrade.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByGrade.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByGrade.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByGrade.AffectedDate);
            if (objAllowancesByGrade.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByGrade.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }

            dbCom.Parameters.Add("@p_nSessionID_Create",objAllowancesByGrade.SessionID_Create);
			dbCom.Parameters.Add("@p_dtCreatedOn",objAllowancesByGrade.CreatedOn);
		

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

		public AllowancesByGrade GetAllowancesByGrade(Int32 id)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetAllowancesByGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pAllowanceId=new SqlParameter();
			pAllowanceId.ParameterName="@p_nAllowanceId";
			pAllowanceId.SqlDbType = SqlDbType.Int;
			pAllowanceId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAllowanceId);

			SqlParameter pGradeID=new SqlParameter();
			pGradeID.ParameterName="@p_nGradeId";
			pGradeID.SqlDbType = SqlDbType.Int;
			pGradeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGradeID);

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

			AllowancesByGrade objAllowancesByGrade = new AllowancesByGrade();

			objAllowancesByGrade.AllowanceId = Int32.Parse(pAllowanceId.Value.ToString());
			objAllowancesByGrade.GradeId = Int32.Parse(pGradeID.Value.ToString());
			objAllowancesByGrade.IsPercentage = Boolean.Parse(pIsPercentage.Value.ToString());
			objAllowancesByGrade.Value = Int32.Parse(pValue.Value.ToString());
			objAllowancesByGrade.AffectedDate = DateTime.Parse(pAffectedDate.Value.ToString());
			objAllowancesByGrade.isCalulatedOnGross = Boolean.Parse(pIsCalulatedOnGross.Value.ToString());
			objAllowancesByGrade.ExpirtyDate = DateTime.Parse(pExpiryDate.Value.ToString());
			//objAllowancesByGrade.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			//objAllowancesByGrade.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objAllowancesByGrade.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objAllowancesByGrade.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objAllowancesByGrade.Id = id;

			return objAllowancesByGrade;
		}

		public DataTable GetAllAllowancesByGrade(object id = null,
                                           object allowanceId = null,
                                           object gradeID = null,
                                           object affectedDate = null,
										   object expiryDate = null,
                                           object fromDate = null,
                                           object toDate = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAllowancesByGrade", dbConn);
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
			if(gradeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nGradeId",gradeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nGradeId",System.DBNull.Value);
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
			

			DataTable dtAllowancesByGrade=new DataTable("AllowancesByGrade");

			dbAdapter.Fill(dtAllowancesByGrade);

			return dtAllowancesByGrade;
		}

		public void DeleteAllowancesByGrade(Int32 id)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteAllowancesByGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public string UpdateAllowancesByGrade(AllowancesByGrade objAllowancesByGrade)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateAllowancesByGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objAllowancesByGrade.Id);
			dbCom.Parameters.Add("@p_nAllowanceId",objAllowancesByGrade.AllowanceId);
			dbCom.Parameters.Add("@p_nGradeId",objAllowancesByGrade.GradeId);
			dbCom.Parameters.Add("@p_bIsPercentage",objAllowancesByGrade.IsPercentage);
			dbCom.Parameters.Add("@p_bIsCalulatedOnGross",objAllowancesByGrade.isCalulatedOnGross);
			dbCom.Parameters.Add("@p_nValue",objAllowancesByGrade.Value);
			dbCom.Parameters.Add("@p_dtAffectedDate",objAllowancesByGrade.AffectedDate);
            if (objAllowancesByGrade.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByGrade.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
			dbCom.Parameters.Add("@p_nSessionID_Update",objAllowancesByGrade.SessionID_Update);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objAllowancesByGrade.UpdatedOn);

			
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
