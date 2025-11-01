using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Utilities;

namespace HRMS
{
	public class PositionAgainstAdvertisementDB
	{

		#region  Attributes 

		private SqlConnection m_strconnection = null;

		#endregion

		#region  Constructors 

		public PositionAgainstAdvertisementDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion`

		#region  Methods 

		public Int32 InsertPositionAgainstAdvertisement(PositionAgainstAdvertisement objPositionAgainstAdvertisement)
		{ 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertPositionAgainstAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nAdvertisementID", objPositionAgainstAdvertisement.AdvertisementID);
			dbCom.Parameters.AddWithValue("@p_nApplyPositionID", objPositionAgainstAdvertisement.ApplyPositionID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objPositionAgainstAdvertisement.IsActive);
			dbCom.Parameters.AddWithValue("@p_bIsDeleted", objPositionAgainstAdvertisement.IsDeleted);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objPositionAgainstAdvertisement.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objPositionAgainstAdvertisement.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objPositionAgainstAdvertisement.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objPositionAgainstAdvertisement.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objPositionAgainstAdvertisement.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objPositionAgainstAdvertisement.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objPositionAgainstAdvertisement.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objPositionAgainstAdvertisement.UpdatedTerminalIP);

			/*Output Parameters*/
			//SqlParameter pId = new SqlParameter();
			//pId.ParameterName = "@p_nId";
			//pId.SqlDbType = SqlDbType.Int;
			//pId.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			//objPositionAgainstAdvertisement.Id = Int32.Parse(pId.Value.ToString());

			//return Int32.Parse(pId.Value.ToString());
			return 1;
		}

		public PositionAgainstAdvertisement GetPositionAgainstAdvertisement(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetPositionAgainstAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			/*Output Parameters*/
			SqlParameter pAdvertisementID = new SqlParameter();
			pAdvertisementID.ParameterName = "@p_nAdvertisementID";
			pAdvertisementID.SqlDbType = SqlDbType.Int;
			pAdvertisementID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvertisementID);

			SqlParameter pApplyPositionID = new SqlParameter();
			pApplyPositionID.ParameterName = "@p_nApplyPositionID";
			pApplyPositionID.SqlDbType = SqlDbType.Int;
			pApplyPositionID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pApplyPositionID);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pIsDeleted = new SqlParameter();
			pIsDeleted.ParameterName = "@p_bIsDeleted";
			pIsDeleted.SqlDbType = SqlDbType.Bit;
			pIsDeleted.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsDeleted);

			SqlParameter pCreatedBy = new SqlParameter();
			pCreatedBy.ParameterName = "@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn = new SqlParameter();
			pCreatedOn.ParameterName = "@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedBy = new SqlParameter();
			pUpdatedBy.ParameterName = "@p_nUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.Int;
			pUpdatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

			SqlParameter pUpdatedOn = new SqlParameter();
			pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pTerminal = new SqlParameter();
			pTerminal.ParameterName = "@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.VarChar;
			pTerminal.Size = 50;
			pTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP = new SqlParameter();
			pTerminalIP.ParameterName = "@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.VarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminalIP.Size = 25;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			PositionAgainstAdvertisement objPositionAgainstAdvertisement = new PositionAgainstAdvertisement();

			objPositionAgainstAdvertisement.AdvertisementID = Int32.Parse(pAdvertisementID.Value.ToString());
			objPositionAgainstAdvertisement.ApplyPositionID = Int32.Parse(pApplyPositionID.Value.ToString());
			objPositionAgainstAdvertisement.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objPositionAgainstAdvertisement.IsDeleted = Boolean.Parse(pIsDeleted.Value.ToString());
			objPositionAgainstAdvertisement.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objPositionAgainstAdvertisement.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objPositionAgainstAdvertisement.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objPositionAgainstAdvertisement.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objPositionAgainstAdvertisement.Terminal = pTerminal.Value.ToString();
			objPositionAgainstAdvertisement.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objPositionAgainstAdvertisement.TerminalIP = pTerminalIP.Value.ToString();
			objPositionAgainstAdvertisement.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objPositionAgainstAdvertisement.Id = id;

			return objPositionAgainstAdvertisement;
		}

		public DataTable GetAllPositionAgainstAdvertisement(object id=null, object advertisementID = null, object applyPositionID = null, object isActive = null, object isDeleted = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPositionAgainstAdvertisement", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			if (advertisementID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvertisementID", advertisementID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvertisementID", System.DBNull.Value);
			}
			if (applyPositionID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplyPositionID", applyPositionID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplyPositionID", System.DBNull.Value);
			}
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			if (isDeleted != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDeleted", isDeleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDeleted", System.DBNull.Value);
			}
			if (createdBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
			}
			if (createdOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", System.DBNull.Value);
			}
			if (updatedBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", updatedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", System.DBNull.Value);
			}
			if (updatedOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", System.DBNull.Value);
			}
			if (terminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", terminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", System.DBNull.Value);
			}
			if (updatedTerminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
			}
			if (terminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
			}
			if (updatedTerminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
			}

			DataTable dtPositionAgainstAdvertisement = new DataTable("PositionAgainstAdvertisement");

			dbAdapter.Fill(dtPositionAgainstAdvertisement);

			return dtPositionAgainstAdvertisement;
		}

		public void DeletePositionAgainstAdvertisement(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeletePositionAgainstAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdatePositionAgainstAdvertisement(PositionAgainstAdvertisement objPositionAgainstAdvertisement)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_UpdatePositionAgainstAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objPositionAgainstAdvertisement.Id);
			dbCom.Parameters.AddWithValue("@p_nAdvertisementID", objPositionAgainstAdvertisement.AdvertisementID);
			dbCom.Parameters.AddWithValue("@p_nApplyPositionID", objPositionAgainstAdvertisement.ApplyPositionID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objPositionAgainstAdvertisement.IsActive);
			dbCom.Parameters.AddWithValue("@p_bIsDeleted", objPositionAgainstAdvertisement.IsDeleted);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objPositionAgainstAdvertisement.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objPositionAgainstAdvertisement.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objPositionAgainstAdvertisement.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objPositionAgainstAdvertisement.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objPositionAgainstAdvertisement.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objPositionAgainstAdvertisement.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objPositionAgainstAdvertisement.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objPositionAgainstAdvertisement.UpdatedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion


	}
}
