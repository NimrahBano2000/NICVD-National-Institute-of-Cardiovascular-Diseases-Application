using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class MasterItemCodeDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MasterItemCodeDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterItemCode(MasterItemCode objMasterItemCode)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			
			SqlCommand dbCom = new SqlCommand("usp_InsertMasterItemCode", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;

			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strItemName", objMasterItemCode.ItemName);
            dbCom.Parameters.AddWithValue("@StoreID", objMasterItemCode.StoreID);
			dbCom.Parameters.AddWithValue("@p_strItemCode", objMasterItemCode.ItemCode + ItemCodetoAppend(objMasterItemCode.ParentCategory));
			dbCom.Parameters.AddWithValue("@parentCategory", objMasterItemCode.ParentCategory);
            dbCom.Parameters.AddWithValue("@parentCategoryID", objMasterItemCode.CategoryID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemCode.IsActive);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemCode.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemCode.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemCode.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemCode.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemCode.BranchId);

            /*Output Parameters*/
            //SqlParameter pItemID = new SqlParameter();
            //pItemID.ParameterName = "@p_nItemID";
            //pItemID.SqlDbType = SqlDbType.Int;
            //pItemID.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pItemID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            //objMasterItemCode.ItemID = Int32.Parse(pItemID.Value.ToString());

            //return Int32.Parse(pItemID.Value.ToString());
        }
		
		public MasterItemCode GetMasterItemCode(Int32 itemID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_GetMasterItemCode", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nItemID", itemID);

			/*Output Parameters*/
			SqlParameter pItemName = new SqlParameter();
			pItemName.ParameterName = "@p_strItemName";
			pItemName.SqlDbType = SqlDbType.NVarChar;
			pItemName.Size = 150;
			pItemName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pItemName);

            SqlParameter pCategoryID = new SqlParameter();
            pCategoryID.ParameterName = "@parentCategoryID";
            pCategoryID.SqlDbType = SqlDbType.Int;
            pCategoryID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCategoryID);

            SqlParameter pStoreID = new SqlParameter();
            pStoreID.ParameterName = "@StoreID";
            pStoreID.SqlDbType = SqlDbType.Int;
			pStoreID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pStoreID);

			SqlParameter pItemCode = new SqlParameter();
			pItemCode.ParameterName = "@p_strItemCode";
			pItemCode.SqlDbType = SqlDbType.NVarChar;
			pItemCode.Size = 100;
			pItemCode.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pItemCode);

			SqlParameter pParentCategory = new SqlParameter();
			pParentCategory.ParameterName = "@parentCategory";
			pParentCategory.SqlDbType = SqlDbType.NVarChar;
			pParentCategory.Size = 100;
			pParentCategory.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pParentCategory);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);


			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MasterItemCode objMasterItemCode = new MasterItemCode();

			objMasterItemCode.ItemName = pItemName.Value.ToString();
			objMasterItemCode.ItemCode = pItemCode.Value.ToString();
            objMasterItemCode.CategoryID = Convert.ToInt32(pCategoryID.Value.ToString());
            objMasterItemCode.StoreID = Convert.ToInt32(pStoreID.Value.ToString());
			objMasterItemCode.ParentCategory = pParentCategory.Value.ToString();
			objMasterItemCode.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			
			objMasterItemCode.ItemID = itemID;

			return objMasterItemCode;
		}

		public DataTable GetAllMasterItemCode(object itemID=null, object itemCode = null, object storeid=null, object itemName = null, object parentCategory = null, object categoryID = null, object isActive = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterItemCode", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (itemID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
			}
            if (storeid != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StoreID", storeid);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StoreID", System.DBNull.Value);
            }
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}
			if (itemName != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemName", itemName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemName", System.DBNull.Value);
			}
			if (parentCategory != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@parentCategory", parentCategory);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@parentCategory", System.DBNull.Value);
			}
            if (categoryID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@parentCategoryID", categoryID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@parentCategoryID", System.DBNull.Value);
            }
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}

			DataTable dtMasterItemCode = new DataTable("MasterItemCode");
			dbAdapter.Fill(dtMasterItemCode);
			return dtMasterItemCode;
		}

		public void DeleteMasterItemCode(Int32 itemID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterItemCode", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nItemID", itemID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public DataTable GetStoreIDs()
        {
           
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllStoreID", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dtStoreID = new DataTable("GetAllStoreID");
            dbAdapter.Fill(dtStoreID);
            return dtStoreID;
			
        }
		public void UpdateMasterItemCode(MasterItemCode objMasterItemCode)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterItemCode", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nItemID", objMasterItemCode.ItemID); 
            dbCom.Parameters.AddWithValue("@storeID", objMasterItemCode.StoreID); 
			dbCom.Parameters.AddWithValue("@p_strItemName", objMasterItemCode.ItemName);
			dbCom.Parameters.AddWithValue("@p_strItemCode", objMasterItemCode.ItemCode);
            dbCom.Parameters.AddWithValue("@CategoryID", objMasterItemCode.CategoryID);
			dbCom.Parameters.AddWithValue("@parentCategory", objMasterItemCode.ParentCategory);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemCode.IsActive);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterItemCode.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterItemCode.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterItemCode.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterItemCode.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemCode.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
		private string ItemCodetoAppend(string parentcode)
		{
			DataTable dt = GetAllMasterItemCode(parentCategory: parentcode);
			string code ="";
			//if (dt.Rows.Count < 9)
			//{
			//	return code = $"-0000{ dt.Rows.Count + 1}";
			//}
			//else if (dt.Rows.Count >= 9 && dt.Rows.Count < 99)
			//{
			//	return code = $"-000{ dt.Rows.Count + 1}";
			//}
			//else if (dt.Rows.Count >= 99 && dt.Rows.Count < 999)
			//{
			//	return code = $"-00{ dt.Rows.Count + 1}";
			//}
			//else if (dt.Rows.Count >= 999 && dt.Rows.Count < 9999)
			//{
			//	return code = $"-0{ dt.Rows.Count + 1}";
			//}
			//else
			//{
			//	return code = $"-{ dt.Rows.Count + 1}";
			//}

            if (dt.Rows.Count < 9)
            {
                return code = $"-00{dt.Rows.Count + 1}";
            }
            else if (dt.Rows.Count >= 9 && dt.Rows.Count < 99)
            {
                return code = $"-0{dt.Rows.Count + 1}";
            }
            else
            {
                return code = $"-{dt.Rows.Count + 1}";
            }

        }

        public void GenerateItemBarcode(object ItemID, object ImageLoaction, object Barcode, object BranchId)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GenerateItemBarcode", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nItemID", ItemID);
            dbCom.Parameters.AddWithValue("@p_str@ImageLoaction", ImageLoaction);
            dbCom.Parameters.AddWithValue("@p_str@Barcode", Barcode);
            dbCom.Parameters.AddWithValue("@p_nBranchId", BranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        #endregion

    }
}
