/***************************************************************************************
'*
'*      Class Name         :    MenuInRoleDB
'*      Class Description  :    Provides the Entity Level Functionality of table MenuInRoleDB
'*      Task Owned By      :    PC-3019
'*      Creation Date      : 08/15/2022 11:57:55 AM   08/15/2022 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;

namespace Security
{
	public class MenuRoleAssignmentDB
	{
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MenuRoleAssignmentDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public Int32 InsertMenuRoleAssignment(MenuRoleAssignment objMenuRoleAssignment)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertMenuRoleAssignment", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUserID", objMenuRoleAssignment.UserID);
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuRoleAssignment.RoleID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuRoleAssignment.IsActive);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objMenuRoleAssignment.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuRoleAssignment.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMenuRoleAssignment.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenuRoleAssignment.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMenuRoleAssignment.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMenuRoleAssignment.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenuRoleAssignment.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenuRoleAssignment.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuRoleAssignment.BranchID);

			/*Output Parameters*/
			SqlParameter pID = new SqlParameter();
			pID.ParameterName = "@p_nID";
			pID.SqlDbType = SqlDbType.Int;
			pID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			objMenuRoleAssignment.ID = Int32.Parse(pID.Value.ToString());

			return Int32.Parse(pID.Value.ToString());
		}

		public MenuRoleAssignment GetMenuRoleAssignment(Int32 iD)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMenuRoleAssignment", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", iD);

			/*Output Parameters*/
			SqlParameter pUserID = new SqlParameter();
			pUserID.ParameterName = "@p_nUserID";
			pUserID.SqlDbType = SqlDbType.Int;
			pUserID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUserID);

			SqlParameter pRoleID = new SqlParameter();
			pRoleID.ParameterName = "@p_nRoleID";
			pRoleID.SqlDbType = SqlDbType.Int;
			pRoleID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRoleID);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pTerminal = new SqlParameter();
			pTerminal.ParameterName = "@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.NVarChar;
			pTerminal.Size = 50;
			pTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP = new SqlParameter();
			pTerminalIP.ParameterName = "@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 50;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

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

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.SmallInt;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MenuRoleAssignment objMenuRoleAssignment = new MenuRoleAssignment();

			objMenuRoleAssignment.UserID = Int32.Parse(pUserID.Value.ToString());
			objMenuRoleAssignment.RoleID = Int32.Parse(pRoleID.Value.ToString());
			objMenuRoleAssignment.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMenuRoleAssignment.Terminal = pTerminal.Value.ToString();
			objMenuRoleAssignment.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMenuRoleAssignment.TerminalIP = pTerminalIP.Value.ToString();
			objMenuRoleAssignment.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMenuRoleAssignment.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMenuRoleAssignment.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMenuRoleAssignment.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMenuRoleAssignment.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMenuRoleAssignment.BranchID = Int16.Parse(pBranchID.Value.ToString());
			objMenuRoleAssignment.ID = iD;

			return objMenuRoleAssignment;
		}

		public DataTable GetAllMenuRoleAssignment(object iD=null, object userID = null, object roleID = null, object isActive = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object branchID = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenuRoleAssignment", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (iD != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", iD);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", System.DBNull.Value);
			}
			if (userID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
			}
			if (roleID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", roleID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", System.DBNull.Value);
			}
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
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
			if (branchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtMenuRoleAssignment = new DataTable("MenuRoleAssignment");

			dbAdapter.Fill(dtMenuRoleAssignment);

			return dtMenuRoleAssignment;
		}

		public void DeleteMenuRoleAssignment(Int32 iD)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMenuRoleAssignment", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", iD);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void DeleteUserWiseMenuAfterAssigntoRole(Int32 UserID, Int32 BranchID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteUserWiseMenuAfterAssigntoRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUserID", UserID);
			dbCom.Parameters.AddWithValue("@p_nBranchID", BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
		public void UpdateMenuRoleAssignment(MenuRoleAssignment objMenuRoleAssignment)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMenuRoleAssignment", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", objMenuRoleAssignment.ID);
			dbCom.Parameters.AddWithValue("@p_nUserID", objMenuRoleAssignment.UserID);
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuRoleAssignment.RoleID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuRoleAssignment.IsActive);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objMenuRoleAssignment.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuRoleAssignment.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMenuRoleAssignment.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenuRoleAssignment.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMenuRoleAssignment.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMenuRoleAssignment.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenuRoleAssignment.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenuRoleAssignment.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuRoleAssignment.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion


	}
}