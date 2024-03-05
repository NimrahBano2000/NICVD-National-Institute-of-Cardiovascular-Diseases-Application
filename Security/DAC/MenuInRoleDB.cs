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
	public class MenuInRoleDB
	{
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MenuInRoleDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public Int32 InsertMenuInRole(MenuInRole objMenuInRole)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_InsertMenuInRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuInRole.RoleID);
			dbCom.Parameters.AddWithValue("@p_nMenuId", objMenuInRole.MenuId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objMenuInRole.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView", objMenuInRole.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert", objMenuInRole.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objMenuInRole.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete", objMenuInRole.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint", objMenuInRole.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview", objMenuInRole.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery", objMenuInRole.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport", objMenuInRole.RghtExport);
			dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objMenuInRole.RghtSuperUser);
			dbCom.Parameters.AddWithValue("@p_bRghtUser", objMenuInRole.RghtUser);
			dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objMenuInRole.RghtAdmin);
			dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objMenuInRole.RghtSpecial);
			dbCom.Parameters.AddWithValue("@p_bIsDragDrop", objMenuInRole.IsDragDrop);
			dbCom.Parameters.AddWithValue("@p_strControlLocation", objMenuInRole.ControlLocation);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy", objMenuInRole.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objMenuInRole.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy", objMenuInRole.EditedBy);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn", objMenuInRole.EditedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuInRole.IsActive);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenuInRole.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMenuInRole.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuInRole.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuInRole.BranchID);

			/*Output Parameters*/
			SqlParameter pID = new SqlParameter();
			pID.ParameterName = "@p_nID";
			pID.SqlDbType = SqlDbType.Int;
			pID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			objMenuInRole.ID = Int32.Parse(pID.Value.ToString());

			return Int32.Parse(pID.Value.ToString());
		}

		public MenuInRole GetMenuInRole(Int32 iD)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_GetMenuInRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", iD);

			/*Output Parameters*/
			SqlParameter pRoleID = new SqlParameter();
			pRoleID.ParameterName = "@p_nRoleID";
			pRoleID.SqlDbType = SqlDbType.Int;
			pRoleID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRoleID);

			SqlParameter pMenuId = new SqlParameter();
			pMenuId.ParameterName = "@p_nMenuId";
			pMenuId.SqlDbType = SqlDbType.Int;
			pMenuId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuId);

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

			SqlParameter pEditedBy = new SqlParameter();
			pEditedBy.ParameterName = "@p_nEditedBy";
			pEditedBy.SqlDbType = SqlDbType.Int;
			pEditedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedBy);

			SqlParameter pEditedOn = new SqlParameter();
			pEditedOn.ParameterName = "@p_dtEditedOn";
			pEditedOn.SqlDbType = SqlDbType.DateTime;
			pEditedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedOn);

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

			SqlParameter pInsertedTerminal = new SqlParameter();
			pInsertedTerminal.ParameterName = "@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.NVarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.SmallInt;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MenuInRole objMenuInRole = new MenuInRole();

			objMenuInRole.RoleID = Int32.Parse(pRoleID.Value.ToString());
			objMenuInRole.MenuId = Int32.Parse(pMenuId.Value.ToString());
			objMenuInRole.ComputerRightsID = Int32.Parse(pComputerRightsID.Value.ToString());
			objMenuInRole.RghtView = Boolean.Parse(pRghtView.Value.ToString());
			objMenuInRole.RghtInsert = Boolean.Parse(pRghtInsert.Value.ToString());
			objMenuInRole.RghtUpdate = Boolean.Parse(pRghtUpdate.Value.ToString());
			objMenuInRole.RghtDelete = Boolean.Parse(pRghtDelete.Value.ToString());
			objMenuInRole.RghtPrint = Boolean.Parse(pRghtPrint.Value.ToString());
			objMenuInRole.RghtPreview = Boolean.Parse(pRghtPreview.Value.ToString());
			objMenuInRole.RghtQuery = Boolean.Parse(pRghtQuery.Value.ToString());
			objMenuInRole.RghtExport = Boolean.Parse(pRghtExport.Value.ToString());
			objMenuInRole.RghtSuperUser = Boolean.Parse(pRghtSuperUser.Value.ToString());
			objMenuInRole.RghtUser = Boolean.Parse(pRghtUser.Value.ToString());
			objMenuInRole.RghtAdmin = Boolean.Parse(pRghtAdmin.Value.ToString());
			objMenuInRole.RghtSpecial = Boolean.Parse(pRghtSpecial.Value.ToString());
			objMenuInRole.IsDragDrop = Boolean.Parse(pIsDragDrop.Value.ToString());
			objMenuInRole.ControlLocation = pControlLocation.Value.ToString();
			objMenuInRole.InsertedBy = Int32.Parse(pInsertedBy.Value.ToString());
			objMenuInRole.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
			objMenuInRole.EditedBy = Int32.Parse(pEditedBy.Value.ToString());
			objMenuInRole.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
			objMenuInRole.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMenuInRole.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
			objMenuInRole.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objMenuInRole.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMenuInRole.BranchID = Int16.Parse(pBranchID.Value.ToString());
			objMenuInRole.ID = iD;

			return objMenuInRole;
		}

		public DataTable GetAllMenuInRole(object iD=null, object roleID = null, object menuId = null, object computerRightsID = null, object rghtView = null, object rghtInsert = null, object rghtUpdate = null, object rghtDelete = null, object rghtPrint = null, object rghtPreview = null, object rghtQuery = null, object rghtExport = null, object rghtSuperUser = null, object rghtUser = null, object rghtAdmin = null, object rghtSpecial = null, object isDragDrop = null, object controlLocation  = null, object insertedBy = null, object insertedOn = null, object editedBy = null, object editedOn = null, object isActive = null, object applicationID = null, object insertedTerminal = null, object updatedTerminal = null, object branchID = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenuInRole", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (iD != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", iD);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", System.DBNull.Value);
			}
			if (roleID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", roleID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", System.DBNull.Value);
			}
			if (menuId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuId", menuId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuId", System.DBNull.Value);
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
			if (editedBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", editedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", System.DBNull.Value);
			}
			if (editedOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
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
			if (insertedTerminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedTerminal", insertedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedTerminal", System.DBNull.Value);
			}
			if (updatedTerminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
			}
			if (branchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtMenuInRole = new DataTable("MenuInRole");

			dbAdapter.Fill(dtMenuInRole);

			return dtMenuInRole;
		}

		public void DeleteMenuInRole(Int32 iD)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMenuInRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", iD);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}


		public void DeleteUserWiseMenuAfterAssignMenutoRole(Int32 MenuID, Int32 BranchID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			
			SqlCommand dbCom = new SqlCommand("usp_DeleteUserWiseMenuAfterAssignMenutoRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRoleID", MenuID);
			dbCom.Parameters.AddWithValue("@p_nBranchID", BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
		public void UpdateMenuInRole(MenuInRole objMenuInRole)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMenuInRole", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nID", objMenuInRole.ID);
			dbCom.Parameters.AddWithValue("@p_nRoleID", objMenuInRole.RoleID);
			dbCom.Parameters.AddWithValue("@p_nMenuId", objMenuInRole.MenuId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objMenuInRole.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView", objMenuInRole.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert", objMenuInRole.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objMenuInRole.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete", objMenuInRole.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint", objMenuInRole.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview", objMenuInRole.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery", objMenuInRole.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport", objMenuInRole.RghtExport);
			dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objMenuInRole.RghtSuperUser);
			dbCom.Parameters.AddWithValue("@p_bRghtUser", objMenuInRole.RghtUser);
			dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objMenuInRole.RghtAdmin);
			dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objMenuInRole.RghtSpecial);
			dbCom.Parameters.AddWithValue("@p_bIsDragDrop", objMenuInRole.IsDragDrop);
			dbCom.Parameters.AddWithValue("@p_strControlLocation", objMenuInRole.ControlLocation);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy", objMenuInRole.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objMenuInRole.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy", objMenuInRole.EditedBy);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn", objMenuInRole.EditedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenuInRole.IsActive);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenuInRole.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMenuInRole.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenuInRole.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objMenuInRole.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion


	}
}