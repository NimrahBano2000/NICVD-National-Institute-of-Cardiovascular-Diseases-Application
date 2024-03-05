/***************************************************************************************
'*
'*      Class Name         :    MenuGroupItemDB
'*      Class Description  :    Provides the Entity Level Functionality of table MenuGroupItemDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/3/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class MenuGroupItemDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public MenuGroupItemDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public Int64 InsertMenuGroupItem(MenuGroupItem objMenuGroupItem)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertMenuGroupItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuGroupId",objMenuGroupItem.MenuGroupId);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",objMenuGroupItem.MenuItemId);

 /*Output Parameters*/
			SqlParameter pMenuGroupItemId=new SqlParameter();
			pMenuGroupItemId.ParameterName="@p_nMenuGroupItemId";
			pMenuGroupItemId.SqlDbType = SqlDbType.BigInt;
			pMenuGroupItemId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuGroupItemId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			return Int64.Parse(pMenuGroupItemId.Value.ToString());
		}

		public MenuGroupItem GetMenuGroupItem(Int64 menuGroupItemId)
		{

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMenuGroupItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuGroupItemId",menuGroupItemId);

 /*Output Parameters*/
			SqlParameter pMenuGroupId=new SqlParameter();
			pMenuGroupId.ParameterName="@p_nMenuGroupId";
			pMenuGroupId.SqlDbType = SqlDbType.BigInt;
			pMenuGroupId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuGroupId);

			SqlParameter pMenuItemId=new SqlParameter();
			pMenuItemId.ParameterName="@p_nMenuItemId";
			pMenuItemId.SqlDbType = SqlDbType.Int;
			pMenuItemId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuItemId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MenuGroupItem objMenuGroupItem = new MenuGroupItem();

			objMenuGroupItem.MenuGroupId = Int64.Parse(pMenuGroupId.Value.ToString());
			objMenuGroupItem.MenuItemId = Int32.Parse(pMenuItemId.Value.ToString());
			objMenuGroupItem.MenuGroupItemId = menuGroupItemId;

			return objMenuGroupItem;
		}

		public DataTable GetAllMenuGroupItem(object menuGroupItemId, object menuGroupId, object menuItemId)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMenuGroupItem", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(menuGroupItemId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuGroupItemId",menuGroupItemId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuGroupItemId",System.DBNull.Value);
			}
			if(menuGroupId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuGroupId",menuGroupId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuGroupId",System.DBNull.Value);
			}
			if(menuItemId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",menuItemId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",System.DBNull.Value);
			}

			DataTable dtMenuGroupItem=new DataTable("MenuGroupItem");

			dbAdapter.Fill(dtMenuGroupItem);

			return dtMenuGroupItem;
		}

		public void DeleteMenuGroupItem(Int64 menuGroupItemId)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteMenuGroupItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuGroupItemId",menuGroupItemId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateMenuGroupItem(MenuGroupItem objMenuGroupItem)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMenuGroupItem", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nMenuGroupItemId",objMenuGroupItem.MenuGroupItemId);
			dbCom.Parameters.AddWithValue("@p_nMenuGroupId",objMenuGroupItem.MenuGroupId);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",objMenuGroupItem.MenuItemId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}


        public void UpdateMenuGroupItemV2(MenuGroupItem objMenuGroupItem)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateMenuGroupItemV2", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nMenuGroupId", objMenuGroupItem.MenuGroupId);
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", objMenuGroupItem.MenuItemId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

	#endregion 

	}
}