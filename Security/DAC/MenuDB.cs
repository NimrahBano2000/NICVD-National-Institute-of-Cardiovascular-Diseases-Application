using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;
using Utilities;

namespace Security
{
    public class MenuDB
    {


		public Int64 InsertMenu(Menu objMenu)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertMenu", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuID", objMenu.MenuID);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenu.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strAssembly", objMenu.Assembly);
			dbCom.Parameters.AddWithValue("@p_strFormName", objMenu.FormName);
			dbCom.Parameters.AddWithValue("@p_strCaption", objMenu.Caption);
			dbCom.Parameters.AddWithValue("@p_nParentID", objMenu.ParentID);
			dbCom.Parameters.AddWithValue("@p_bIsScreen", objMenu.IsScreen);
			dbCom.Parameters.AddWithValue("@p_nOrderNo", objMenu.OrderNo);
			dbCom.Parameters.AddWithValue("@p_bDeleted", objMenu.Deleted);
			dbCom.Parameters.AddWithValue("@p_strHelpFilePath", objMenu.HelpFilePath);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMenu.BranchId);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMenu.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMenu.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenu.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenu.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMenu.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenu.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMenu.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenu.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenu.IsActive);

			

			dbConn.Open();
			int  a= dbCom.ExecuteNonQuery();
			dbConn.Close();


			return a;
		}

		public Menu GetMenu(Int64 menuID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_GetMenu", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuID", menuID);

			/*Output Parameters*/
			SqlParameter pApplicationID = new SqlParameter();
			pApplicationID.ParameterName = "@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.Int;
			pApplicationID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

			SqlParameter pAssembly = new SqlParameter();
			pAssembly.ParameterName = "@p_strAssembly";
			pAssembly.SqlDbType = SqlDbType.VarChar;
			pAssembly.Size = 50;
			pAssembly.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAssembly);

			SqlParameter pFormName = new SqlParameter();
			pFormName.ParameterName = "@p_strFormName";
			pFormName.SqlDbType = SqlDbType.VarChar;
			pFormName.Size = 50;
			pFormName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pFormName);

			SqlParameter pCaption = new SqlParameter();
			pCaption.ParameterName = "@p_strCaption";
			pCaption.SqlDbType = SqlDbType.VarChar;
			pCaption.Size = 50;
			pCaption.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCaption);

			SqlParameter pParentID = new SqlParameter();
			pParentID.ParameterName = "@p_nParentID";
			pParentID.SqlDbType = SqlDbType.Int;
			pParentID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pParentID);

			SqlParameter pIsScreen = new SqlParameter();
			pIsScreen.ParameterName = "@p_bIsScreen";
			pIsScreen.SqlDbType = SqlDbType.Bit;
			pIsScreen.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsScreen);

			SqlParameter pOrderNo = new SqlParameter();
			pOrderNo.ParameterName = "@p_nOrderNo";
			pOrderNo.SqlDbType = SqlDbType.Int;
			pOrderNo.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pOrderNo);

			SqlParameter pDeleted = new SqlParameter();
			pDeleted.ParameterName = "@p_bDeleted";
			pDeleted.SqlDbType = SqlDbType.Bit;
			pDeleted.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDeleted);

			SqlParameter pHelpFilePath = new SqlParameter();
			pHelpFilePath.ParameterName = "@p_strHelpFilePath";
			pHelpFilePath.SqlDbType = SqlDbType.NVarChar;
			pHelpFilePath.Size = 100;
			pHelpFilePath.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pHelpFilePath);

			SqlParameter pBranchId = new SqlParameter();
			pBranchId.ParameterName = "@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.SmallInt;
			pBranchId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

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

			SqlParameter pInsertedTerminal = new SqlParameter();
			pInsertedTerminal.ParameterName = "@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pInsertedTerminalIP = new SqlParameter();
			pInsertedTerminalIP.ParameterName = "@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminalIP.Size = 25;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			Menu objMenu = new Menu();

			objMenu.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
			objMenu.Assembly = pAssembly.Value.ToString();
			objMenu.FormName = pFormName.Value.ToString();
			objMenu.Caption = pCaption.Value.ToString();
			objMenu.ParentID = Int32.Parse(pParentID.Value.ToString());
			objMenu.IsScreen = Boolean.Parse(pIsScreen.Value.ToString());
			objMenu.OrderNo = Int32.Parse(pOrderNo.Value.ToString());
			objMenu.Deleted = Boolean.Parse(pDeleted.Value.ToString());
			objMenu.HelpFilePath = pHelpFilePath.Value.ToString();
			objMenu.BranchId = Int16.Parse(pBranchId.Value.ToString());
			objMenu.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMenu.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMenu.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMenu.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMenu.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objMenu.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMenu.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objMenu.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMenu.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMenu.MenuID = menuID;

			return objMenu;
		}

		public DataTable GetAllMenu(object menuID = null, object applicationID = null, object assembly = null, object formName = null, object caption = null, object parentID = null, object isScreen = null, object orderNo = null, object deleted = null, object helpFilePath=null, object branchId = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object insertedTerminal = null, object updatedTerminal = null, object insertedTerminalIP = null, object updatedTerminalIP = null, object isActive = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenu", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (menuID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuID", menuID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuID", System.DBNull.Value);
			}
			if (applicationID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
			}
			if (assembly != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strAssembly", assembly);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strAssembly", System.DBNull.Value);
			}
			if (formName != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFormName", formName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFormName", System.DBNull.Value);
			}
			if (caption != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCaption", caption);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCaption", System.DBNull.Value);
			}
			if (parentID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentID", parentID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentID", System.DBNull.Value);
			}
			if (isScreen != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsScreen", isScreen);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsScreen", System.DBNull.Value);
			}
			if (orderNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nOrderNo", orderNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nOrderNo", System.DBNull.Value);
			}
			if (deleted != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
			}
			if (helpFilePath != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strHelpFilePath", helpFilePath);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strHelpFilePath", System.DBNull.Value);
			}
			if (branchId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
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
			if (insertedTerminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedTerminalIP", insertedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedTerminalIP", System.DBNull.Value);
			}
			if (updatedTerminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
			}
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}

			DataTable dtMenu = new DataTable("Menu");

			dbAdapter.Fill(dtMenu);

			return dtMenu;
		}

		public void DeleteMenu(Int64 menuID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMenu", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuID", menuID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMenu(Menu objMenu)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMenu", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuID", objMenu.MenuID);
			dbCom.Parameters.AddWithValue("@p_nApplicationID", objMenu.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strAssembly", objMenu.Assembly);
			dbCom.Parameters.AddWithValue("@p_strFormName", objMenu.FormName);
			dbCom.Parameters.AddWithValue("@p_strCaption", objMenu.Caption);
			dbCom.Parameters.AddWithValue("@p_nParentID", objMenu.ParentID);
			dbCom.Parameters.AddWithValue("@p_bIsScreen", objMenu.IsScreen);
			dbCom.Parameters.AddWithValue("@p_nOrderNo", objMenu.OrderNo);
			dbCom.Parameters.AddWithValue("@p_bDeleted", objMenu.Deleted);
			dbCom.Parameters.AddWithValue("@p_strHelpFilePath", objMenu.HelpFilePath);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMenu.BranchId);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMenu.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMenu.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMenu.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMenu.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMenu.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMenu.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMenu.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMenu.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMenu.IsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public static int GetDefaultApplicationID(Int32 EmployeeID)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_getDefaultAppliationID", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", EmployeeID);
            SqlDataAdapter da = new SqlDataAdapter(dbCom);
            DataTable dt = new DataTable("GT");
            da.Fill(dt);

            return Convert.ToInt32(dt.Rows[0]["DefaultApplicationID"].ToString());

        }

        public static DataTable GetApplicationName_Against_ID(long nApplicationID)
        {
            try
            {
                 SqlConnection objConn = Connection.HMSConnection;
                SqlCommand cmdEmployeeMenuGroup = new SqlCommand("usp_GetApplicationName_Against_ID", objConn);
                cmdEmployeeMenuGroup.CommandType = CommandType.StoredProcedure;

                //Adding Input Parameters for the Stored Procedure
                cmdEmployeeMenuGroup.Parameters.AddWithValue("@ApplicationID", nApplicationID);

                //Defining the Adapter for the Command, DataTable
                SqlDataAdapter daEmployeeMenuGroup = new SqlDataAdapter(cmdEmployeeMenuGroup);
                DataTable dtEmployeeMenuGroup = new DataTable("EmployeeMenuGroup");

                //Fill the DataTable
                daEmployeeMenuGroup.Fill(dtEmployeeMenuGroup);

                //Returning the DataTable
                return dtEmployeeMenuGroup;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message.ToString());
            }

            //INSTANT C# NOTE: Inserted the following 'return' since all code paths must return a value in C#:
            return null;
        }

        public static DataTable GetEmployeeMenuGroupItems(int nEmployeeId, byte byMenuGroupId)
        {

             SqlConnection objConn = Connection.HMSConnection;
            SqlCommand cmdEmployeeMenuGroupItems = new SqlCommand("usp_GetEmployeeMenuGroupItems", objConn);
            cmdEmployeeMenuGroupItems.CommandType = CommandType.StoredProcedure;

            //Adding Input Parameters for the Stored Procedure

            cmdEmployeeMenuGroupItems.Parameters.AddWithValue("@p_EmployeeId", nEmployeeId);
            cmdEmployeeMenuGroupItems.Parameters.AddWithValue("@p_ApplicationId", byMenuGroupId);


            //Defining the Adapter for the Command, DataTable
            SqlDataAdapter daEmployeeMenuGroupItems = new SqlDataAdapter(cmdEmployeeMenuGroupItems);
            DataTable dtEmployeeMenuGroupItems = new DataTable("EmployeeMenuGroupItems");

            //Fill the DataTable
            daEmployeeMenuGroupItems.Fill(dtEmployeeMenuGroupItems);

            //Returning the DataTable
            return dtEmployeeMenuGroupItems;

        }

        public static DataTable GetAllMenusNew()
        {

            SqlConnection objConn = Utilities.Connection.HMSConnection;
            SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAllMenusNew", objConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
            DataTable dtMenuGroup = new DataTable("MenuItem");
            daMenuGroup.Fill(dtMenuGroup);

            return dtMenuGroup;

        }

        public static DataTable GetMenusNew(int EmployeeID, int ComputerID, int BranchID)
        {

             SqlConnection objConn = Connection.HMSConnection;
            SqlCommand cmdMenuGroup = new SqlCommand("usp_GetMenusNew", objConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;
            if (EmployeeID != 0)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_EmployeeId", EmployeeID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_EmployeeId", DBNull.Value);
            }
            if (ComputerID != 0)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_ComputerId", ComputerID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_ComputerId", DBNull.Value);
            }

            if (BranchID != 0)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_BranchId ", BranchID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_BranchId ", DBNull.Value);
            }
            SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
            DataTable dtMenuGroup = new DataTable("MenuItem");
            daMenuGroup.Fill(dtMenuGroup);

            return dtMenuGroup;

        }
        public static DataTable GetAllMenusNew(int BranchID)
        {

             SqlConnection objConn = Connection.HMSConnection;
            SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAllMenusNew", objConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;


            if (BranchID != 0)
            {
                cmdMenuGroup.Parameters.AddWithValue("@BranchID", BranchID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@BranchID", DBNull.Value);
            }

            SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
            DataTable dtMenuGroup = new DataTable("MenuItem");
            daMenuGroup.Fill(dtMenuGroup);

            return dtMenuGroup;

        }

        public DataTable GetRoleMenusRightsAgainstApplicationID(object ApplicationID, object ParentID)
        {

            SqlConnection objConn = Connection.HMSConnection;
            SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAll_MenuRoleAgainstApplicationID", objConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;


            if (ApplicationID != null)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", DBNull.Value);

            }

		

			//if (ParentID != "0")
			//{
			//    cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", ParentID);
			//}
			//else
			//{
			cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", DBNull.Value);

            //  }




            SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
            DataTable dtMenuGroup = new DataTable("MenuItem");
            daMenuGroup.Fill(dtMenuGroup);

            return dtMenuGroup;

        }


		public DataTable GetRoleMenusRightsAgainstApplicationSelfReference(object ApplicationID, object ParentID)
		{

			SqlConnection objConn = Connection.HMSConnection;
			SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAll_MenuRoleAgainstApplicationSelfReference", objConn);
			cmdMenuGroup.CommandType = CommandType.StoredProcedure;


			if (ApplicationID != null)
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
			}
			else
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", DBNull.Value);

			}

			

			//if (ParentID != "0")
			//{
			//    cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", ParentID);
			//}
			//else
			//{
			cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", DBNull.Value);

			//  }




			SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
			DataTable dtMenuGroup = new DataTable("MenuItem");
			daMenuGroup.Fill(dtMenuGroup);

			return dtMenuGroup;

		}
		public  DataTable GetMenusRightsAgainstApplicationID(object ApplicationID, object ParentID,object EmployeeID)
        {

            SqlConnection objConn = Connection.HMSConnection;
            SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAll_MenuAgainstApplicationID", objConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;
           

            if (ApplicationID != null)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", DBNull.Value);
           
            }

            //if (ParentID != "0")
            //{
            //    cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", ParentID);
            //}
            //else
            //{
                cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", DBNull.Value);

            //  }

            if (EmployeeID != null)
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nEmployeeID", EmployeeID);
            }
            else
            {
                cmdMenuGroup.Parameters.AddWithValue("@p_nEmployeeID", DBNull.Value);

            }


            SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
            DataTable dtMenuGroup = new DataTable("MenuItem");
            daMenuGroup.Fill(dtMenuGroup);

            return dtMenuGroup;

        }

		public DataTable GetMenusSelfReference(object ApplicationID, object ParentID, object EmployeeID)
		{

			SqlConnection objConn = Connection.HMSConnection;
			SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAll_MenuSelfReference", objConn);
			cmdMenuGroup.CommandType = CommandType.StoredProcedure;


			if (ApplicationID != null)
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
			}
			else
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nApplicationID", DBNull.Value);

			}

			//if (ParentID != "0")
			//{
			//    cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", ParentID);
			//}
			//else
			//{
			cmdMenuGroup.Parameters.AddWithValue("@p_nParentID", DBNull.Value);

			//  }

			if (EmployeeID != null)
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nEmployeeID", EmployeeID);
			}
			else
			{
				cmdMenuGroup.Parameters.AddWithValue("@p_nEmployeeID", DBNull.Value);

			}


			SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
			DataTable dtMenuGroup = new DataTable("MenuItem");
			daMenuGroup.Fill(dtMenuGroup);

			return dtMenuGroup;

		}

		public DataTable GetAutoGenerateApplicationID()
		{

			SqlConnection objConn = Connection.HMSConnection;
			SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAutoGenerateApplicationID", objConn);
			cmdMenuGroup.CommandType = CommandType.StoredProcedure;

			SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
			DataTable dtApplication = new DataTable("MenuItem");
			daMenuGroup.Fill(dtApplication);

			return dtApplication;

		}

		
		public DataTable GetAutoGenerateParentMenuID()
		{

			SqlConnection objConn = Connection.HMSConnection;
			SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAutoGenerateIDForParentMenu", objConn);
			cmdMenuGroup.CommandType = CommandType.StoredProcedure;

			SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
			DataTable dtApplication = new DataTable("MenuItem");
			daMenuGroup.Fill(dtApplication);

			return dtApplication;

		}

		public DataTable GetAutoGenerateChildMenuID()
		{

			SqlConnection objConn = Connection.HMSConnection;
			SqlCommand cmdMenuGroup = new SqlCommand("usp_GetAutoGenerateIDForChildMenu", objConn);
			cmdMenuGroup.CommandType = CommandType.StoredProcedure;

			SqlDataAdapter daMenuGroup = new SqlDataAdapter(cmdMenuGroup);
			DataTable dtApplication = new DataTable("MenuItem");
			daMenuGroup.Fill(dtApplication);

			return dtApplication;

		}

	}
}
