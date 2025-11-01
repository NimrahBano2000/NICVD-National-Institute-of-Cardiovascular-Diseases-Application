using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class MasterGradeDB
    {
        #region  Methods 

		public Int32 InsertMasterGrade(MasterGrade objMasterGrade)
		{
			
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertMasterGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_strgrade",objMasterGrade.Grade);
			dbCom.Parameters.Add("@p_nSessionID",objMasterGrade.SessionID_Create);
			dbCom.Parameters.Add("@p_dtCreatedOn",objMasterGrade.CreatedOn);

			dbCom.Parameters.Add("@p_nBranchId",objMasterGrade.BranchID);
			dbCom.Parameters.Add("@p_bIsActive",objMasterGrade.IsActive);

 ///*Output Parameters*/
	//		SqlParameter pid=new SqlParameter();
	//		pid.ParameterName="@p_nid";
	//		pid.SqlDbType = SqlDbType.Int;
	//		pid.Direction=ParameterDirection.Output;
 //           dbCom.Parameters.Add(pid);
            dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			//objMasterGrade.Id = Int32.Parse(pid.Value.ToString());

			return 0;
		}

		public MasterGrade GetMasterGrade(Int32 id)
		{
			
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMasterGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",id);

 /*Output Parameters*/
			SqlParameter pgrade=new SqlParameter();
			pgrade.ParameterName="@p_strgrade";
			pgrade.SqlDbType = SqlDbType.VarChar;
			pgrade.Size = 50;
			pgrade.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pgrade);

			SqlParameter pSessionID=new SqlParameter();
			pSessionID.ParameterName="@p_nSessionID";
			pSessionID.SqlDbType = SqlDbType.Int;
			pSessionID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.SmallInt;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MasterGrade objMasterGrade = new MasterGrade();

			objMasterGrade.Grade = pgrade.Value.ToString();
			objMasterGrade.SessionID_Create = Int32.Parse(pSessionID.Value.ToString());
			objMasterGrade.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMasterGrade.BranchID = Int16.Parse(pBranchId.Value.ToString());
			objMasterGrade.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterGrade.Id = id;

			return objMasterGrade;
		}

		public DataTable GetAllMasterGrade(object id=null, object grade=null, object isActive=null)
		{
			
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterGrade", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}

			if(grade!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@Grade",grade);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@Grade",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
			}

			DataTable dtMasterGrade=new DataTable("MasterGrade");

			dbAdapter.Fill(dtMasterGrade);

			return dtMasterGrade;
		}

		public void ToggleGradeStatus(int gradeId, bool status, int sessionid)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
            Connection.HMSConnection.Close();
			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_ToggleGradeStatus", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_strgrade",gradeId);
			dbCom.Parameters.Add("@p_bIsActive",status);
            dbCom.Parameters.Add("@p_nSessionID_Update",sessionid);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMasterGrade(MasterGrade objMasterGrade)
		{
			
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMasterGrade", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",objMasterGrade.Id);
			dbCom.Parameters.Add("@p_strgrade",objMasterGrade.Grade);
			dbCom.Parameters.Add("@p_nSessionID",objMasterGrade.SessionID_Update);
			dbCom.Parameters.Add("@p_nBranchId",objMasterGrade.BranchID);
			dbCom.Parameters.Add("@p_bIsActive",objMasterGrade.IsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
