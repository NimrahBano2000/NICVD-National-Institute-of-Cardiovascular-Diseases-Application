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
	public class MenuRightsDB
	{

		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MenuRightsDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public Int32 InsertMenuRights(MenuRights objMenuRights)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertMenuRights", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nEmployeeID", objMenuRights.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuRights.RoleID);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId", objMenuRights.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objMenuRights.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView", objMenuRights.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert", objMenuRights.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objMenuRights.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete", objMenuRights.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint", objMenuRights.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview", objMenuRights.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery", objMenuRights.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport", objMenuRights.RghtExport);
			dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objMenuRights.RghtSuperUser);
			dbCom.Parameters.AddWithValue("@p_bRghtUser", objMenuRights.RghtUser);
			dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objMenuRights.RghtAdmin);
			dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objMenuRights.RghtSpecial);
			dbCom.Parameters.AddWithValue("@p_bIsDragDrop", objMenuRights.IsDragDrop);
			dbCom.Parameters.AddWithValue("@p_strControlLocation", objMenuRights.ControlLocation);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy", objMenuRights.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objMenuRights.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenuRights.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenuRights.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuRights.IsActive);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenuRights.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objMenuRights.Terminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMenuRights.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuRights.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenuRights.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuRights.BranchID);

			/*Output Parameters*/
			SqlParameter pRightsID = new SqlParameter();
			pRightsID.ParameterName = "@p_nRightsID";
			pRightsID.SqlDbType = SqlDbType.Int;
			pRightsID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRightsID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			objMenuRights.RightsID = Int32.Parse(pRightsID.Value.ToString());

			return Int32.Parse(pRightsID.Value.ToString());
		}

		public MenuRights GetMenuRights(Int32 rightsID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMenuRights", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID", rightsID);

			/*Output Parameters*/
			SqlParameter pEmployeeID = new SqlParameter();
			pEmployeeID.ParameterName = "@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.Int;
			pEmployeeID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

			SqlParameter pRoleID = new SqlParameter();
			pRoleID.ParameterName = "@p_nRoleID";
			pRoleID.SqlDbType = SqlDbType.Int;
			pRoleID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRoleID);

			SqlParameter pMenuItemId = new SqlParameter();
			pMenuItemId.ParameterName = "@p_nMenuItemId";
			pMenuItemId.SqlDbType = SqlDbType.Int;
			pMenuItemId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuItemId);

			SqlParameter pComputerRightsID = new SqlParameter();
			pComputerRightsID.ParameterName = "@p_nComputerRightsID";
			pComputerRightsID.SqlDbType = SqlDbType.Int;
			pComputerRightsID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pComputerRightsID);

			SqlParameter pRghtView = new SqlParameter();
			pRghtView.ParameterName = "@p_bRghtView";
			pRghtView.SqlDbType = SqlDbType.Bit;
			pRghtView.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtView);

			SqlParameter pRghtInsert = new SqlParameter();
			pRghtInsert.ParameterName = "@p_bRghtInsert";
			pRghtInsert.SqlDbType = SqlDbType.Bit;
			pRghtInsert.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtInsert);

			SqlParameter pRghtUpdate = new SqlParameter();
			pRghtUpdate.ParameterName = "@p_bRghtUpdate";
			pRghtUpdate.SqlDbType = SqlDbType.Bit;
			pRghtUpdate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtUpdate);

			SqlParameter pRghtDelete = new SqlParameter();
			pRghtDelete.ParameterName = "@p_bRghtDelete";
			pRghtDelete.SqlDbType = SqlDbType.Bit;
			pRghtDelete.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtDelete);

			SqlParameter pRghtPrint = new SqlParameter();
			pRghtPrint.ParameterName = "@p_bRghtPrint";
			pRghtPrint.SqlDbType = SqlDbType.Bit;
			pRghtPrint.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtPrint);

			SqlParameter pRghtPreview = new SqlParameter();
			pRghtPreview.ParameterName = "@p_bRghtPreview";
			pRghtPreview.SqlDbType = SqlDbType.Bit;
			pRghtPreview.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtPreview);

			SqlParameter pRghtQuery = new SqlParameter();
			pRghtQuery.ParameterName = "@p_bRghtQuery";
			pRghtQuery.SqlDbType = SqlDbType.Bit;
			pRghtQuery.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtQuery);

			SqlParameter pRghtExport = new SqlParameter();
			pRghtExport.ParameterName = "@p_bRghtExport";
			pRghtExport.SqlDbType = SqlDbType.Bit;
			pRghtExport.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtExport);

			SqlParameter pRghtSuperUser = new SqlParameter();
			pRghtSuperUser.ParameterName = "@p_bRghtSuperUser";
			pRghtSuperUser.SqlDbType = SqlDbType.Bit;
			pRghtSuperUser.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtSuperUser);

			SqlParameter pRghtUser = new SqlParameter();
			pRghtUser.ParameterName = "@p_bRghtUser";
			pRghtUser.SqlDbType = SqlDbType.Bit;
			pRghtUser.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtUser);

			SqlParameter pRghtAdmin = new SqlParameter();
			pRghtAdmin.ParameterName = "@p_bRghtAdmin";
			pRghtAdmin.SqlDbType = SqlDbType.Bit;
			pRghtAdmin.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtAdmin);

			SqlParameter pRghtSpecial = new SqlParameter();
			pRghtSpecial.ParameterName = "@p_bRghtSpecial";
			pRghtSpecial.SqlDbType = SqlDbType.Bit;
			pRghtSpecial.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtSpecial);

			SqlParameter pIsDragDrop = new SqlParameter();
			pIsDragDrop.ParameterName = "@p_bIsDragDrop";
			pIsDragDrop.SqlDbType = SqlDbType.Bit;
			pIsDragDrop.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsDragDrop);

			SqlParameter pControlLocation = new SqlParameter();
			pControlLocation.ParameterName = "@p_strControlLocation";
			pControlLocation.SqlDbType = SqlDbType.VarChar;
			pControlLocation.Size = 50;
			pControlLocation.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pControlLocation);

			SqlParameter pInsertedBy = new SqlParameter();
			pInsertedBy.ParameterName = "@p_nInsertedBy";
			pInsertedBy.SqlDbType = SqlDbType.Int;
			pInsertedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedBy);

			SqlParameter pInsertedOn = new SqlParameter();
			pInsertedOn.ParameterName = "@p_dtInsertedOn";
			pInsertedOn.SqlDbType = SqlDbType.DateTime;
			pInsertedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedOn);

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

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pApplicationID = new SqlParameter();
			pApplicationID.ParameterName = "@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.Int;
			pApplicationID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

			SqlParameter pTerminal = new SqlParameter();
			pTerminal.ParameterName = "@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.NVarChar;
			pTerminal.Size = 50;
			pTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pTerminalIP = new SqlParameter();
			pTerminalIP.ParameterName = "@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 50;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.SmallInt;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MenuRights objMenuRights = new MenuRights();

			objMenuRights.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
			objMenuRights.RoleID = Int32.Parse(pRoleID.Value.ToString());
			objMenuRights.MenuItemId = Int32.Parse(pMenuItemId.Value.ToString());
			objMenuRights.ComputerRightsID = Int32.Parse(pComputerRightsID.Value.ToString());
			objMenuRights.RghtView = Boolean.Parse(pRghtView.Value.ToString());
			objMenuRights.RghtInsert = Boolean.Parse(pRghtInsert.Value.ToString());
			objMenuRights.RghtUpdate = Boolean.Parse(pRghtUpdate.Value.ToString());
			objMenuRights.RghtDelete = Boolean.Parse(pRghtDelete.Value.ToString());
			objMenuRights.RghtPrint = Boolean.Parse(pRghtPrint.Value.ToString());
			objMenuRights.RghtPreview = Boolean.Parse(pRghtPreview.Value.ToString());
			objMenuRights.RghtQuery = Boolean.Parse(pRghtQuery.Value.ToString());
			objMenuRights.RghtExport = Boolean.Parse(pRghtExport.Value.ToString());
			objMenuRights.RghtSuperUser = Boolean.Parse(pRghtSuperUser.Value.ToString());
			objMenuRights.RghtUser = Boolean.Parse(pRghtUser.Value.ToString());
			objMenuRights.RghtAdmin = Boolean.Parse(pRghtAdmin.Value.ToString());
			objMenuRights.RghtSpecial = Boolean.Parse(pRghtSpecial.Value.ToString());
			objMenuRights.IsDragDrop = Boolean.Parse(pIsDragDrop.Value.ToString());
			objMenuRights.ControlLocation = pControlLocation.Value.ToString();
			objMenuRights.InsertedBy = Int32.Parse(pInsertedBy.Value.ToString());
			objMenuRights.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
			objMenuRights.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMenuRights.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMenuRights.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMenuRights.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
			objMenuRights.Terminal = pTerminal.Value.ToString();
			objMenuRights.TerminalIP = pTerminalIP.Value.ToString();
			objMenuRights.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMenuRights.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMenuRights.BranchID = Int16.Parse(pBranchID.Value.ToString());
			objMenuRights.RightsID = rightsID;

			return objMenuRights;
		}

		public DataTable GetAllMenuRights(object rightsID = null, object employeeID = null, object roleID = null, object menuItemId = null, object computerRightsID = null, object rghtView = null, object rghtInsert = null, object rghtUpdate = null, object rghtDelete = null, object rghtPrint = null, object rghtPreview = null, object rghtQuery = null, object rghtExport = null, object rghtSuperUser = null, object rghtUser = null, object rghtAdmin = null, object rghtSpecial = null, object isDragDrop = null, object controlLocation = null, object insertedBy = null, object insertedOn = null, object updatedBy = null, object updatedOn = null, object isActive = null, object applicationID = null, object terminal = null, object terminalIP = null, object updatedTerminal = null, object updatedTerminalIP = null, object branchID = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenuRights", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (rightsID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
			}
			if (employeeID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
			}
			if (roleID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", roleID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", System.DBNull.Value);
			}
			if (menuItemId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
			}
			if (computerRightsID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", computerRightsID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", System.DBNull.Value);
			}
			if (rghtView != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
			}
			if (rghtInsert != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
			}
			if (rghtUpdate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
			}
			if (rghtDelete != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
			}
			if (rghtPrint != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
			}
			if (rghtPreview != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", rghtPreview);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", System.DBNull.Value);
			}
			if (rghtQuery != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", rghtQuery);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", System.DBNull.Value);
			}
			if (rghtExport != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", rghtExport);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", System.DBNull.Value);
			}
			if (rghtSuperUser != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", rghtSuperUser);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
			}
			if (rghtUser != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", rghtUser);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
			}
			if (rghtAdmin != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", rghtAdmin);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
			}
			if (rghtSpecial != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", rghtSpecial);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
			}
			if (isDragDrop != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDragDrop", isDragDrop);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDragDrop", System.DBNull.Value);
			}
			if (controlLocation != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strControlLocation", controlLocation);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strControlLocation", System.DBNull.Value);
			}
			if (insertedBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", insertedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", System.DBNull.Value);
			}
			if (insertedOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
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
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			if (applicationID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
			}
			if (terminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", terminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", System.DBNull.Value);
			}
			if (terminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
			}
			if (updatedTerminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
			}
			if (updatedTerminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
			}
			if (branchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtMenuRights = new DataTable("MenuRights");

			dbAdapter.Fill(dtMenuRights);

			return dtMenuRights;
		}

		public void DeleteMenuRights(Int32 rightsID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMenuRights", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID", rightsID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMenuRights(MenuRights objMenuRights)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMenuRights", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID", objMenuRights.RightsID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID", objMenuRights.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuRights.RoleID);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId", objMenuRights.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objMenuRights.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView", objMenuRights.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert", objMenuRights.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objMenuRights.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete", objMenuRights.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint", objMenuRights.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview", objMenuRights.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery", objMenuRights.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport", objMenuRights.RghtExport);
			dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objMenuRights.RghtSuperUser);
			dbCom.Parameters.AddWithValue("@p_bRghtUser", objMenuRights.RghtUser);
			dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objMenuRights.RghtAdmin);
			dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objMenuRights.RghtSpecial);
			dbCom.Parameters.AddWithValue("@p_bIsDragDrop", objMenuRights.IsDragDrop);
			dbCom.Parameters.AddWithValue("@p_strControlLocation", objMenuRights.ControlLocation);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy", objMenuRights.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objMenuRights.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenuRights.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenuRights.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuRights.IsActive);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenuRights.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objMenuRights.Terminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMenuRights.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuRights.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenuRights.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuRights.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
		public DataTable Get_MenuRightsandRoleReport(object rolename = null, object departmentid = null, object employeeid = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_Get_UserRightReport", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (rolename != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@roleid", rolename);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@roleid", System.DBNull.Value);
			}
			if (departmentid != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@departmentid", departmentid);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@departmentid", System.DBNull.Value);
			}
			if (employeeid != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeid", employeeid);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeid", System.DBNull.Value);
			}
			
			DataTable dtH_PatientProcedureRegisteration = new DataTable("H_PatientProcedureRegisteration");

			dbAdapter.Fill(dtH_PatientProcedureRegisteration);

			return dtH_PatientProcedureRegisteration;
		}

		public DataTable GetAllRolebyUser(object UserID = null, object ApplicationID = null, object BranchID = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRolebyUserID", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (UserID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", UserID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
			}
			if (ApplicationID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
			}
			if (BranchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", BranchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtRole = new DataTable("RolebyUser");

			dbAdapter.Fill(dtRole);

			return dtRole;
		}
		#endregion


	}
}