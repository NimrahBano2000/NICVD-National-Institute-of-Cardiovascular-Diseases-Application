using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utilities;

namespace Security
{
    public class MasterItemSetupDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MasterItemSetupDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterItemSetup(MasterItemSetup objMasterItemSetup)
		{
            try
            {
                //char[] delimiterChars = { '-'};
                //string[] words = objMasterItemSetup.ItemCode.Split(delimiterChars);
                //string itemcategory = "";

                //for (int i = 1; i < words.Length; i++)
                //{
                //    if (i != words.Length - 1)
                //    {
                //        itemcategory += $"{words[i]}-";

                //    }
                //}

                //itemcategory = itemcategory.Remove(itemcategory.Length - 1, 1);
				//string itemcategory = $"{words[1]}-{words[2]}-{words[3]}";

				using (TransactionScope scope = new TransactionScope())
                {
                    if (Connection.HMSConnection.State == ConnectionState.Open)
                        Connection.HMSConnection.Close();
                    SqlConnection dbConn = Connection.HMSConnection;
					
					SqlCommand dbCom1 = new SqlCommand("usp_InsertMasterItemSetup", dbConn);
                        dbCom1.CommandType = CommandType.StoredProcedure;

                        //*Input Parameters*/
                        dbCom1.Parameters.AddWithValue("@p_strItemCode", objMasterItemSetup.ItemID);
                        dbCom1.Parameters.AddWithValue("@ItemCategory", objMasterItemSetup.CategoryID);
					    dbCom1.Parameters.AddWithValue("@p_nUoMID", objMasterItemSetup.UoMID);
                        dbCom1.Parameters.AddWithValue("@p_nBranchId", objMasterItemSetup.BranchId);
                        dbCom1.Parameters.AddWithValue("@p_nPackSizeID", objMasterItemSetup.PackSizeID);
                        dbCom1.Parameters.AddWithValue("@p_nGenericID", objMasterItemSetup.GenericID);
                        dbCom1.Parameters.AddWithValue("@p_nRouteID", objMasterItemSetup.RouteID);
                        dbCom1.Parameters.AddWithValue("@p_nClassID", objMasterItemSetup.ClassID);
                        dbCom1.Parameters.AddWithValue("@DepartmentID", objMasterItemSetup.DepartmentID);
                        dbCom1.Parameters.AddWithValue("@p_strReorderLevel", objMasterItemSetup.ReorderLevel);
                        dbCom1.Parameters.AddWithValue("@p_strBarcode", objMasterItemSetup.Barcode);
                    //dbCom1.Parameters.AddWithValue("@p_strLotNumber", objMasterItemSetup.LotNumber);
                    //dbCom1.Parameters.AddWithValue("@p_strBatchNumber", objMasterItemSetup.BatchNumber);
                    //dbCom1.Parameters.AddWithValue("@p_strShelfNumber", objMasterItemSetup.ShelfNumber);
                    //dbCom1.Parameters.AddWithValue("@p_dtExpiryDate", objMasterItemSetup.ExpiryDate);
                        dbCom1.Parameters.AddWithValue("@p_nManufacturerID", objMasterItemSetup.ManufacturerID);
                        dbCom1.Parameters.AddWithValue("@p_bisFixedAsset", objMasterItemSetup.IsFixedAsset);
                        dbCom1.Parameters.AddWithValue("@p_bisCompund", objMasterItemSetup.IsCompund);
                        dbCom1.Parameters.AddWithValue("@p_bisStock", objMasterItemSetup.IsStock);
                        dbCom1.Parameters.AddWithValue("@p_bisCritical", objMasterItemSetup.IsCritical);
                        dbCom1.Parameters.AddWithValue("@p_bisRefrigirationItem",objMasterItemSetup.IsRefrigirationItem);
                        dbCom1.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemSetup.CreatedBy);
                        dbCom1.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemSetup.CreatedOn);
                        dbCom1.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemSetup.InsertedTerminal);
                        dbCom1.Parameters.AddWithValue("@p_strInsertedTerminalIP",objMasterItemSetup.InsertedTerminalIP);
                        dbCom1.Parameters.AddWithValue("@p_bIsActive", objMasterItemSetup.IsActive);

                        dbConn.Open();
                        dbCom1.ExecuteNonQuery();
                        dbConn.Close();

                    //}

                    //using (SqlConnection dbConn2 = Connection.HMSConnection)
                    //{
                        // Creating Select command
                        SqlCommand dbCom2 = new SqlCommand("usp_UpdateItemIsMappedWithSetup", dbConn);
                        dbCom2.CommandType = CommandType.StoredProcedure;

                        //*Input Parameters*/
                        dbCom2.Parameters.AddWithValue("@p_strItemCode", objMasterItemSetup.ItemCode);

                        dbConn.Open();
                        dbCom2.ExecuteNonQuery();
                        dbConn.Close();

                    //}

                    scope.Complete();
                }
            }
            catch (TransactionAbortedException ex)
            {
                string ErrorString = String.Format("Error Message: {0}", ex.Message);
                Console.WriteLine(ErrorString);
            }
        }

		public MasterItemSetup GetMasterItemSetup(int itemCode)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterItemSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid", itemCode);

			/*Output Parameters*/
			SqlParameter pitemCode= new SqlParameter();
			pitemCode.ParameterName = "@p_strItemCode";
            pitemCode.SqlDbType = SqlDbType.VarChar;
            pitemCode.Size = 50;
            pitemCode.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pitemCode);

            SqlParameter pitemID = new SqlParameter();
            pitemID.ParameterName = "@p_strItemID";
            pitemID.SqlDbType = SqlDbType.Int;
            pitemID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pitemID);

            SqlParameter pitemCategoryCode = new SqlParameter();
            pitemCategoryCode.ParameterName = "@p_strItemCategoryCode";
            pitemCategoryCode.SqlDbType = SqlDbType.Int;
            pitemCategoryCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pitemCategoryCode);

            SqlParameter pUoMID = new SqlParameter();
            pUoMID.ParameterName = "@p_nUoMID";
            pUoMID.SqlDbType = SqlDbType.Int;
            pUoMID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUoMID);


            SqlParameter pDeptID = new SqlParameter();
            pDeptID.ParameterName = "@departmentID";
            pDeptID.SqlDbType = SqlDbType.Int;
            pDeptID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDeptID);

            SqlParameter pBranchId = new SqlParameter();
            pBranchId.ParameterName = "@p_nBranchId";
            pBranchId.SqlDbType = SqlDbType.Int;
            pBranchId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchId);

            SqlParameter pPackSizeID = new SqlParameter();
            pPackSizeID.ParameterName = "@p_nPackSizeID";
            pPackSizeID.SqlDbType = SqlDbType.Int;
            pPackSizeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPackSizeID);

            SqlParameter pGenericID = new SqlParameter();
            pGenericID.ParameterName = "@p_nGenericID";
            pGenericID.SqlDbType = SqlDbType.Int;
            pGenericID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGenericID);

            SqlParameter pRouteID = new SqlParameter();
            pRouteID.ParameterName = "@p_nRouteID";
            pRouteID.SqlDbType = SqlDbType.Int;
            pRouteID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRouteID);

            SqlParameter pClassID = new SqlParameter();
            pClassID.ParameterName = "@p_nClassID";
            pClassID.SqlDbType = SqlDbType.Int;
            pClassID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pClassID);

            SqlParameter pReorderLevel = new SqlParameter();
            pReorderLevel.ParameterName = "@p_strReorderLevel";
            pReorderLevel.SqlDbType = SqlDbType.VarChar;
            pReorderLevel.Size = 25;
            pReorderLevel.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReorderLevel);

            SqlParameter pBarcode = new SqlParameter();
            pBarcode.ParameterName = "@p_strBarcode";
            pBarcode.SqlDbType = SqlDbType.VarChar;
            pBarcode.Size = 50;
            pBarcode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBarcode);

            //SqlParameter pLotNumber = new SqlParameter();
            //pLotNumber.ParameterName = "@p_strLotNumber";
            //pLotNumber.SqlDbType = SqlDbType.VarChar;
            //pLotNumber.Size = 25;
            //pLotNumber.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pLotNumber);

            //SqlParameter pBatchNumber = new SqlParameter();
            //pBatchNumber.ParameterName = "@p_strBatchNumber";
            //pBatchNumber.SqlDbType = SqlDbType.VarChar;
            //pBatchNumber.Size = 25;
            //pBatchNumber.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pBatchNumber);

            //SqlParameter pShelfNumber = new SqlParameter();
            //pShelfNumber.ParameterName = "@p_strShelfNumber";
            //pShelfNumber.SqlDbType = SqlDbType.VarChar;
            //pShelfNumber.Size = 25;
            //pShelfNumber.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pShelfNumber);

            //SqlParameter pExpiryDate = new SqlParameter();
            //pExpiryDate.ParameterName = "@p_dtExpiryDate";
            //pExpiryDate.SqlDbType = SqlDbType.Date;
            //pExpiryDate.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pExpiryDate);

            SqlParameter pManufacturerID = new SqlParameter();
            pManufacturerID.ParameterName = "@p_nManufacturerID";
            pManufacturerID.SqlDbType = SqlDbType.Int;
            pManufacturerID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pManufacturerID);

            SqlParameter pisFixedAsset = new SqlParameter();
            pisFixedAsset.ParameterName = "@p_bisFixedAsset";
            pisFixedAsset.SqlDbType = SqlDbType.Bit;
            pisFixedAsset.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisFixedAsset);

            SqlParameter pisCompund = new SqlParameter();
            pisCompund.ParameterName = "@p_bisCompund";
            pisCompund.SqlDbType = SqlDbType.Bit;
            pisCompund.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisCompund);

            SqlParameter pisStock = new SqlParameter();
            pisStock.ParameterName = "@p_bisStock";
            pisStock.SqlDbType = SqlDbType.Bit;
            pisStock.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisStock);

            SqlParameter pisCritical = new SqlParameter();
            pisCritical.ParameterName = "@p_bisCritical";
            pisCritical.SqlDbType = SqlDbType.Bit;
            pisCritical.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisCritical);

            SqlParameter pisRefrigirationItem = new SqlParameter();
            pisRefrigirationItem.ParameterName = "@p_bisRefrigirationItem";
            pisRefrigirationItem.SqlDbType = SqlDbType.Bit;
            pisRefrigirationItem.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisRefrigirationItem);

            SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MasterItemSetup objMasterItemSetup = new MasterItemSetup();

			objMasterItemSetup.ItemCode = pitemCode.Value.ToString();
            objMasterItemSetup.ItemID = Int32.Parse(pitemID.Value.ToString());
            objMasterItemSetup.UoMID = Int32.Parse(pUoMID.Value.ToString());
            objMasterItemSetup.CategoryID = Int32.Parse(pitemCategoryCode.Value.ToString());
            objMasterItemSetup.DepartmentID = Int32.Parse(pDeptID.Value.ToString());
            objMasterItemSetup.BranchId = Int32.Parse(pBranchId.Value.ToString());
            objMasterItemSetup.PackSizeID = Int32.Parse(pPackSizeID.Value.ToString());
            objMasterItemSetup.GenericID = Int32.Parse(pGenericID.Value.ToString());
            objMasterItemSetup.RouteID = Int32.Parse(pRouteID.Value.ToString());
            objMasterItemSetup.ClassID = Int32.Parse(pClassID.Value.ToString());
            objMasterItemSetup.ReorderLevel = pReorderLevel.Value.ToString();
            objMasterItemSetup.Barcode = pBarcode.Value.ToString();
            //objMasterItemSetup.LotNumber = pLotNumber.Value.ToString();
            //objMasterItemSetup.BatchNumber = pBatchNumber.Value.ToString();
            //objMasterItemSetup.ShelfNumber = pShelfNumber.Value.ToString();
            //objMasterItemSetup.ExpiryDate = DateTime.Parse(pExpiryDate.Value.ToString());
            objMasterItemSetup.ManufacturerID = Int32.Parse(pManufacturerID.Value.ToString());
            objMasterItemSetup.IsFixedAsset = Boolean.Parse(pisFixedAsset.Value.ToString());
            objMasterItemSetup.IsCompund = Boolean.Parse(pisCompund.Value.ToString());
            objMasterItemSetup.IsStock = Boolean.Parse(pisStock.Value.ToString());
            objMasterItemSetup.IsCritical = Boolean.Parse(pisCritical.Value.ToString());
            objMasterItemSetup.IsRefrigirationItem = Boolean.Parse(pisRefrigirationItem.Value.ToString());

            objMasterItemSetup.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterItemSetup.Id= itemCode;

			return objMasterItemSetup;
		}

		public DataTable GetAllMasterItemSetup(
            object id = null,
            object itemCode = null,
            object genericID = null,
			object departmentID = null,
            object routeID = null,
            object classID = null,
            object manufacturerID = null,
            object barcode = null,
            object isFixedAsset = null,
            object isCompund = null,
            object isStock = null,
            object isCritical = null,
            object isRefrigirationItem = null,
            object isActive = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterItemSetup", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nid", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nid", System.DBNull.Value);
			}
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}
			
			if (genericID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
			}
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", System.DBNull.Value);
            }
			if (routeID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRouteID", routeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRouteID", System.DBNull.Value);
			}
			if (classID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nClassID", classID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nClassID", System.DBNull.Value);
			}
			
			if (manufacturerID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nManufacturerID", manufacturerID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nManufacturerID", System.DBNull.Value);
			}
            if (barcode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strBarcode", barcode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strBarcode", System.DBNull.Value);
            }

            if (isFixedAsset != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisFixedAsset", isFixedAsset);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisFixedAsset", System.DBNull.Value);
			}
			if (isCompund != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCompund", isCompund);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCompund", System.DBNull.Value);
			}
			if (isStock != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisStock", isStock);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisStock", System.DBNull.Value);
			}
			if (isCritical != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCritical", isCritical);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCritical", System.DBNull.Value);
			}
			if (isRefrigirationItem != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisRefrigirationItem", isRefrigirationItem);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisRefrigirationItem", System.DBNull.Value);
			}
			
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}

			DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

			dbAdapter.Fill(dtMasterItemSetup);

			return dtMasterItemSetup;
		}

		public void UpdateMasterItemSetup(MasterItemSetup objMasterItemSetup)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterItemSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strItemCode", objMasterItemSetup.ItemID);
			dbCom.Parameters.AddWithValue("@p_nUoMID", objMasterItemSetup.UoMID);
            dbCom.Parameters.AddWithValue("@DepartmentID", objMasterItemSetup.DepartmentID);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemSetup.BranchId);
			dbCom.Parameters.AddWithValue("@p_nPackSizeID", objMasterItemSetup.PackSizeID);
			dbCom.Parameters.AddWithValue("@p_nGenericID", objMasterItemSetup.GenericID);
			dbCom.Parameters.AddWithValue("@p_nRouteID", objMasterItemSetup.RouteID);
			dbCom.Parameters.AddWithValue("@p_nClassID", objMasterItemSetup.ClassID);
			dbCom.Parameters.AddWithValue("@p_strReorderLevel", objMasterItemSetup.ReorderLevel);
            dbCom.Parameters.AddWithValue("@p_strBarcode", objMasterItemSetup.Barcode);
            //dbCom.Parameters.AddWithValue("@p_strLotNumber", objMasterItemSetup.LotNumber);
            //dbCom.Parameters.AddWithValue("@p_strBatchNumber", objMasterItemSetup.BatchNumber);
            //dbCom.Parameters.AddWithValue("@p_strShelfNumber", objMasterItemSetup.ShelfNumber);
            //dbCom.Parameters.AddWithValue("@p_dtExpiryDate", objMasterItemSetup.ExpiryDate);
            dbCom.Parameters.AddWithValue("@p_nManufacturerID", objMasterItemSetup.ManufacturerID);
			dbCom.Parameters.AddWithValue("@p_bisFixedAsset", objMasterItemSetup.IsFixedAsset);
			dbCom.Parameters.AddWithValue("@p_bisCompund", objMasterItemSetup.IsCompund);
			dbCom.Parameters.AddWithValue("@p_bisStock", objMasterItemSetup.IsStock);
			dbCom.Parameters.AddWithValue("@p_bisCritical", objMasterItemSetup.IsCritical);
			dbCom.Parameters.AddWithValue("@p_bisRefrigirationItem", objMasterItemSetup.IsRefrigirationItem);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterItemSetup.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterItemSetup.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterItemSetup.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterItemSetup.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemSetup.IsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public int GetItemStoreByItemCategory(object itemCode)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetItemStoreByItemCategory", dbConn);
            dbCom.Parameters.AddWithValue("@itemID", itemCode);
            dbCom.CommandType = CommandType.StoredProcedure;

            dbConn.Open();
            int StoreID = Convert.ToInt32(dbCom.ExecuteScalar());
            dbConn.Close();

            return StoreID;
        }

        #endregion


        #region Other Methods

        public DataTable ItemReport(object itemCategoryID = null, object genericID = null,
         object itemID = null, object isActive = null, object BranchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (itemCategoryID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", itemCategoryID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (BranchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", BranchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }



            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

        public DataTable ItemDetailReport(object itemCategoryID = null, object genericID = null,
        object itemID = null, object isActive = null, object BranchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemDetailReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (itemCategoryID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", itemCategoryID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (BranchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", BranchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }



            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }
        public DataTable GenericReport(object itemCategoryID = null, object genericID = null,
            object itemID = null, object isActive = null, object BranchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptGenericReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (itemCategoryID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", itemCategoryID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (BranchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", BranchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }



            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }


        public DataTable GenericItemReport(object itemCategoryID = null, object genericID = null,
          object itemID = null, object isActive = null, object BranchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptGenericItemReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (itemCategoryID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", itemCategoryID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCategoryID", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (BranchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", BranchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }



            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

     
        #endregion

    }
}
