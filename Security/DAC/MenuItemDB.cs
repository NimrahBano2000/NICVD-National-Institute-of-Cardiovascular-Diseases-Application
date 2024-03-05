/***************************************************************************************
'*
'*      Class Name         :    MenuItemDB
'*      Class Description  :    Provides the Entity Level Functionality of table MenuItemDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   11/7/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class MenuItemDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public MenuItemDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public int InsertMenuItem(MenuItemBLL objMenuItem)
		{

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertMenuItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			//dbCom.Parameters.AddWithValue("@p_nMenuItemId",objMenuItem.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_strName",objMenuItem.Name);
            dbCom.Parameters.AddWithValue("@p_strParentAssembly", objMenuItem.ParentAssembly);
			dbCom.Parameters.AddWithValue("@p_strDescription",objMenuItem.Description);
			dbCom.Parameters.AddWithValue("@p_nSequenceOrder",objMenuItem.SequenceOrder);
			dbCom.Parameters.AddWithValue("@p_nIconNo",objMenuItem.IconNo);
			dbCom.Parameters.AddWithValue("@p_bIsAssignable",objMenuItem.IsAssignable);
			dbCom.Parameters.AddWithValue("@p_strMenuName",objMenuItem.MenuName);
			dbCom.Parameters.AddWithValue("@p_strShortcutKey",objMenuItem.ShortcutKey);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objMenuItem.Deleted);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy",objMenuItem.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objMenuItem.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy",DBNull.Value);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn",DBNull.Value);
			dbCom.Parameters.AddWithValue("@p_nApplicationID",objMenuItem.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_nComputerID",objMenuItem.ComputerID);

            /*Output Parameters*/
            SqlParameter pMenuItemID = new SqlParameter();
            pMenuItemID.ParameterName = "@p_nMenuItemID";
            pMenuItemID.SqlDbType = SqlDbType.Int;
            pMenuItemID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMenuItemID);


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

                return int.Parse(pMenuItemID.Value.ToString());
		}

		public MenuItemBLL GetMenuItem(Int32 menuItemId)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMenuItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",menuItemId);

 /*Output Parameters*/
			SqlParameter pName=new SqlParameter();
			pName.ParameterName="@p_strName";
			pName.SqlDbType = SqlDbType.VarChar;
			pName.Size = 50;
			pName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pName);

			SqlParameter pDescription=new SqlParameter();
			pDescription.ParameterName="@p_strDescription";
			pDescription.SqlDbType = SqlDbType.VarChar;
			pDescription.Size = 60;
			pDescription.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDescription);

			SqlParameter pSequenceOrder=new SqlParameter();
			pSequenceOrder.ParameterName="@p_nSequenceOrder";
			pSequenceOrder.SqlDbType = SqlDbType.SmallInt;
			pSequenceOrder.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSequenceOrder);

			SqlParameter pIconNo=new SqlParameter();
			pIconNo.ParameterName="@p_nIconNo";
			pIconNo.SqlDbType = SqlDbType.Int;
			pIconNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIconNo);

			SqlParameter pIsAssignable=new SqlParameter();
			pIsAssignable.ParameterName="@p_bIsAssignable";
			pIsAssignable.SqlDbType = SqlDbType.Bit;
			pIsAssignable.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsAssignable);

			SqlParameter pMenuName=new SqlParameter();
			pMenuName.ParameterName="@p_strMenuName";
			pMenuName.SqlDbType = SqlDbType.VarChar;
			pMenuName.Size = 30;
			pMenuName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuName);

			SqlParameter pShortcutKey=new SqlParameter();
			pShortcutKey.ParameterName="@p_strShortcutKey";
			pShortcutKey.SqlDbType = SqlDbType.VarChar;
			pShortcutKey.Size = 30;
			pShortcutKey.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pShortcutKey);

			SqlParameter pDeleted=new SqlParameter();
			pDeleted.ParameterName="@p_bDeleted";
			pDeleted.SqlDbType = SqlDbType.Bit;
			pDeleted.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDeleted);

			SqlParameter pInsertedBy=new SqlParameter();
			pInsertedBy.ParameterName="@p_nInsertedBy";
			pInsertedBy.SqlDbType = SqlDbType.Int;
			pInsertedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedBy);

			SqlParameter pInsertedOn=new SqlParameter();
			pInsertedOn.ParameterName="@p_dtInsertedOn";
			pInsertedOn.SqlDbType = SqlDbType.DateTime;
			pInsertedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedOn);

			SqlParameter pEditedBy=new SqlParameter();
			pEditedBy.ParameterName="@p_nEditedBy";
			pEditedBy.SqlDbType = SqlDbType.Int;
			pEditedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedBy);

			SqlParameter pEditedOn=new SqlParameter();
			pEditedOn.ParameterName="@p_dtEditedOn";
			pEditedOn.SqlDbType = SqlDbType.DateTime;
			pEditedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedOn);

			SqlParameter pApplicationID=new SqlParameter();
			pApplicationID.ParameterName="@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.Int;
			pApplicationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

			SqlParameter pComputerID=new SqlParameter();
			pComputerID.ParameterName="@p_nComputerID";
			pComputerID.SqlDbType = SqlDbType.Int;
			pComputerID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pComputerID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MenuItemBLL objMenuItem = new MenuItemBLL();

			objMenuItem.Name = pName.Value.ToString();
			objMenuItem.Description = pDescription.Value.ToString();
            if (pSequenceOrder.Value != DBNull.Value)
			    objMenuItem.SequenceOrder = Int16.Parse(pSequenceOrder.Value.ToString());
            if(pIconNo.Value != DBNull.Value)
			    objMenuItem.IconNo = Int32.Parse(pIconNo.Value.ToString());
            if(pIsAssignable.Value != DBNull.Value)
			    objMenuItem.IsAssignable = Boolean.Parse(pIsAssignable.Value.ToString());
			objMenuItem.MenuName = pMenuName.Value.ToString();
			objMenuItem.ShortcutKey = pShortcutKey.Value.ToString();
            if(pDeleted.Value != DBNull.Value)
			    objMenuItem.Deleted = Boolean.Parse(pDeleted.Value.ToString());
            if(pInsertedBy.Value != DBNull.Value)
			    objMenuItem.InsertedBy = Int32.Parse(pInsertedBy.Value.ToString());
            if(pInsertedOn.Value != DBNull.Value)
			    objMenuItem.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            if(pEditedBy.Value != DBNull.Value)
			    objMenuItem.EditedBy = Int32.Parse(pEditedBy.Value.ToString());
            if(pEditedOn.Value != DBNull.Value)
			    objMenuItem.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
            if(pApplicationID.Value != DBNull.Value)
			    objMenuItem.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
            if(pComputerID.Value != DBNull.Value)
			    objMenuItem.ComputerID = Int32.Parse(pComputerID.Value.ToString());
			objMenuItem.MenuItemId = menuItemId;

			return objMenuItem;
		}

		public DataTable GetAllMenuItem(object menuItemId, object name, object description, object sequenceOrder, object iconNo, object isAssignable, object menuName, object shortcutKey, object deleted, object insertedBy, object insertedOn, object editedBy, object editedOn, object applicationID, object computerID)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMenuItem", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(menuItemId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",menuItemId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",System.DBNull.Value);
			}
			if(name!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName",name);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName",System.DBNull.Value);
			}
			if(description!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription",description);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription",System.DBNull.Value);
			}
			if(sequenceOrder!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder",sequenceOrder);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder",System.DBNull.Value);
			}
			if(iconNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo",iconNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo",System.DBNull.Value);
			}
			if(isAssignable!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable",isAssignable);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable",System.DBNull.Value);
			}
			if(menuName!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName",menuName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName",System.DBNull.Value);
			}
			if(shortcutKey!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey",shortcutKey);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey",System.DBNull.Value);
			}
			if(deleted!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",deleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",System.DBNull.Value);
			}
			if(insertedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy",insertedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy",System.DBNull.Value);
			}
			if(insertedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn",insertedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn",System.DBNull.Value);
			}
			if(editedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy",editedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy",System.DBNull.Value);
			}
			if(editedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn",editedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn",System.DBNull.Value);
			}
			if(applicationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",applicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",System.DBNull.Value);
			}
			if(computerID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID",computerID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID",System.DBNull.Value);
			}

			DataTable dtMenuItem=new DataTable("MenuItem");

			dbAdapter.Fill(dtMenuItem);

			return dtMenuItem;
		}

        public DataTable GetAllMenuItemAgainstEmployee(object menuItemId, object name, object description, object sequenceOrder, object iconNo, object isAssignable, object menuName, object shortcutKey, object deleted, object insertedBy, object insertedOn, object editedBy, object editedOn, object applicationID, object computerID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetMenuItemAgainstEmployee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (name != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName", name);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName", System.DBNull.Value);
            }
            if (description != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", description);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", System.DBNull.Value);
            }
            if (sequenceOrder != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder", sequenceOrder);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder", System.DBNull.Value);
            }
            if (iconNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo", iconNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo", System.DBNull.Value);
            }
            if (isAssignable != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable", isAssignable);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable", System.DBNull.Value);
            }
            if (menuName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName", menuName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName", System.DBNull.Value);
            }
            if (shortcutKey != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey", shortcutKey);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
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
            if (applicationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
            }
            if (computerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }

            DataTable dtMenuItem = new DataTable("MenuItem");

            dbAdapter.Fill(dtMenuItem);

            return dtMenuItem;
        }

		public void DeleteMenuItem(Int32 menuItemId)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteMenuItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",menuItemId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateMenuItem(MenuItemBLL objMenuItem)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMenuItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",objMenuItem.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_strName",objMenuItem.Name);
            dbCom.Parameters.AddWithValue("@p_strParentAssembly", objMenuItem.ParentAssembly);
			dbCom.Parameters.AddWithValue("@p_strDescription",objMenuItem.Description);
			dbCom.Parameters.AddWithValue("@p_nSequenceOrder",objMenuItem.SequenceOrder);
			dbCom.Parameters.AddWithValue("@p_nIconNo",objMenuItem.IconNo);
			dbCom.Parameters.AddWithValue("@p_bIsAssignable",objMenuItem.IsAssignable);
			dbCom.Parameters.AddWithValue("@p_strMenuName",objMenuItem.MenuName);
			dbCom.Parameters.AddWithValue("@p_strShortcutKey",objMenuItem.ShortcutKey);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objMenuItem.Deleted);
			dbCom.Parameters.AddWithValue("@p_nInsertedBy",objMenuItem.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objMenuItem.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy",objMenuItem.EditedBy);
            if (!objMenuItem.EditedOn.ToString().Equals("01/01/1980 12:00:00 AM"))
			    dbCom.Parameters.AddWithValue("@p_dtEditedOn",objMenuItem.EditedOn);
            else
                dbCom.Parameters.AddWithValue("@p_dtEditedOn", DBNull.Value);
			dbCom.Parameters.AddWithValue("@p_nApplicationID",objMenuItem.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_nComputerID",objMenuItem.ComputerID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    public DataTable GetApplicationMenuItems(Int64 applicationID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetApplicationMenuItems", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);

            DataTable dtMenuItem = new DataTable("ApplicationMenuItems");

            dbAdapter.Fill(dtMenuItem);

            return dtMenuItem;
            
        }
        public DataTable GetApplicationMenuItemswithoutgroupwise(object applicationID)
        {                

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetApplicationMenuItemswithoutGroupwise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            if (applicationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
                
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
                
            }
                                            
            
            //dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);

            DataTable dtMenuItem = new DataTable("ApplicationMenuItems");

            dbAdapter.Fill(dtMenuItem);

            return dtMenuItem;

        }
        public DataTable GetApplicationMenuAgainstEmployeeID(Int64 applicationID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetApplicationMenuAgainstEmployee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);

            DataTable dtMenuItem = new DataTable("ApplicationMenuItems");

            dbAdapter.Fill(dtMenuItem);

            return dtMenuItem;

        }
	

    #region UserDefinedFunctions
        public DataTable GetUserGridData(object EmployeeID,object ApplicationID,object ComputerID)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetUserGrid", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (EmployeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", EmployeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (ApplicationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", ApplicationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
            }
            if (ComputerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", ComputerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }
            

            DataTable dtUserGrid = new DataTable("UserGrid");

            dbAdapter.Fill(dtUserGrid);

            return dtUserGrid;
        }
        public int GetMaxSequenceOrder(int applicationID)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetMaxSequenceOrder", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
            DataTable dtLatestDocumentNo = new DataTable("Max");
            dbAdapter.Fill(dtLatestDocumentNo);
            if (dtLatestDocumentNo.Rows.Count > 0)
                if (dtLatestDocumentNo.Rows[0]["MaxSequenceOrder"].ToString() != string.Empty)
                    return int.Parse(dtLatestDocumentNo.Rows[0]["MaxSequenceOrder"].ToString());
                else
                    return 0;
            else
                return 0;
        }
        public void DeleteMenuGroupItem(int menuItemID, int menuGroupID)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteMenuGroupItem", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", menuItemID);
            dbCom.Parameters.AddWithValue("@p_nMenuGroupID", menuGroupID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        public DataTable GetAllMenuItem_Unique(object menuItemId, object name, object description, object sequenceOrder, object iconNo, object isAssignable, object menuName, object shortcutKey, object deleted, object insertedBy, object insertedOn, object editedBy, object editedOn, object applicationID, object computerID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenuItem_Unique", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (name != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName", name);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName", System.DBNull.Value);
            }
            if (description != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", description);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", System.DBNull.Value);
            }
            if (sequenceOrder != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder", sequenceOrder);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSequenceOrder", System.DBNull.Value);
            }
            if (iconNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo", iconNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nIconNo", System.DBNull.Value);
            }
            if (isAssignable != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable", isAssignable);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAssignable", System.DBNull.Value);
            }
            if (menuName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName", menuName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMenuName", System.DBNull.Value);
            }
            if (shortcutKey != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey", shortcutKey);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strShortcutKey", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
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
            if (applicationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
            }
            if (computerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }

            DataTable dtMenuItem = new DataTable("MenuItem");

            dbAdapter.Fill(dtMenuItem);

            return dtMenuItem;
        }
#endregion


	}
}