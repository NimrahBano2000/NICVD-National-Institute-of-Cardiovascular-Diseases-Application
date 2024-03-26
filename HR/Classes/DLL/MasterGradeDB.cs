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
			dbCom.Parameters.Add("@p_strTerminal",objMasterGrade.Terminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objMasterGrade.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strTerminalIP",objMasterGrade.TerminalIP);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objMasterGrade.UpdatedTerminalIP);
			dbCom.Parameters.Add("@p_strCreatedBy",objMasterGrade.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objMasterGrade.CreatedOn);
			dbCom.Parameters.Add("@p_strUpdatedBy",objMasterGrade.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objMasterGrade.UpdatedOn);
			dbCom.Parameters.Add("@p_nBranchId",objMasterGrade.BranchID);
			dbCom.Parameters.Add("@p_bIsActive",objMasterGrade.IsActive);

 /*Output Parameters*/
			SqlParameter pid=new SqlParameter();
			pid.ParameterName="@p_nid";
			pid.SqlDbType = SqlDbType.Int;
			pid.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pid);
            dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			objMasterGrade.Id = Int32.Parse(pid.Value.ToString());

			return Int32.Parse(pid.Value.ToString());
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

			SqlParameter pTerminal=new SqlParameter();
			pTerminal.ParameterName="@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.NVarChar;
			pTerminal.Size = 50;
			pTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal=new SqlParameter();
			pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP=new SqlParameter();
			pTerminalIP.ParameterName="@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP=new SqlParameter();
			pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 50;
			pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_strCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.NVarChar;
			pCreatedBy.Size = 50;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedBy=new SqlParameter();
			pUpdatedBy.ParameterName="@p_strUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.NVarChar;
			pUpdatedBy.Size = 50;
			pUpdatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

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
			objMasterGrade.Terminal = pTerminal.Value.ToString();
			objMasterGrade.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMasterGrade.TerminalIP = pTerminalIP.Value.ToString();
			objMasterGrade.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMasterGrade.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMasterGrade.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMasterGrade.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMasterGrade.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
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

		public void ToggleGradeStatus(int gradeId, bool status)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
            Connection.HMSConnection.Close();
			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_ToggleGradeStatus", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_strgrade",gradeId);
			dbCom.Parameters.Add("@p_bIsActive",status);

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
			
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objMasterGrade.UpdatedTerminal);
			
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objMasterGrade.UpdatedTerminalIP);
			
			dbCom.Parameters.Add("@p_strUpdatedBy",objMasterGrade.UpdatedBy);
			
			dbCom.Parameters.Add("@p_nBranchId",objMasterGrade.BranchID);
			dbCom.Parameters.Add("@p_bIsActive",objMasterGrade.IsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
