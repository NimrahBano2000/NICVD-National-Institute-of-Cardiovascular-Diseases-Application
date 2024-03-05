using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utilities;
using System.Windows.Forms;

namespace Security
{
    public class StockTableDB
    {
        #region  Constructors 

        public StockTableDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public void InsertCreditInStockTable(StockTable objStockTable)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, objStockTable.DeptID, objStockTable.BatchNo, objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, objStockTable.DeptID,objStockTable.Quantity);
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockTable.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);
                //dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance + (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);//+  objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
           
        }
         public void InsertCreditInPendingPostStockTable(StockTable objStockTable)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertPendingPostStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, objStockTable.DeptID, objStockTable.BatchNo, objStockTable.LotNo);
                int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, objStockTable.DeptID,objStockTable.Quantity);

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockTable.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);
                dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance + (objStockTable.Quantity));
                dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// +  objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception)
            {
            }
           
        }

        public bool InsertDebitInStockTable(StockTable objStockTable)
        {
            try
            {

                int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, storeID, objStockTable.BatchNo, objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, storeID,objStockTable.Quantity*-1);

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", storeID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);
                
                //dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// - objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                
                return true;

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }

        }

        public void ReversalFromDepartment(StockTable objStockTable, string StockTableID)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockTable.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                DataTable stockdetail = GetRowbyStockIDForITN(StockTableID);
                foreach (DataRow row in stockdetail.Rows)
                {
                    objStockTable.TradePrice = Convert.ToDecimal(row["TradePrice"]);
                    objStockTable.RetailPrice = Convert.ToDecimal(row["RetailPrice"]);
                    objStockTable.ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]);
                    objStockTable.BatchNo = row["BatchNo"].ToString();
                    objStockTable.LotNo = row["LotNo"].ToString();
                }

                dbCom.Parameters.AddWithValue("@p_dTradePrice",   objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice",  objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo",    objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo",      objStockTable.LotNo);

                
                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, objStockTable.DeptID, objStockTable.BatchNo, objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, objStockTable.DeptID,objStockTable.Quantity*-1);

                //dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// 
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception)
            {
            }

        }
        public void ReversalToStore(StockTable objStockTable, string StocktableID)
        {
            try
            {
                int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", storeID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);
                
                DataTable stockdetail = GetRowbyStockIDForITN(StocktableID);
                foreach (DataRow row in stockdetail.Rows)
                {
                    objStockTable.TradePrice = Convert.ToDecimal(row["TradePrice"]);
                    objStockTable.RetailPrice = Convert.ToDecimal(row["RetailPrice"]);
                    objStockTable.ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]);
                    objStockTable.BatchNo = row["BatchNo"].ToString();
                    objStockTable.LotNo = row["LotNo"].ToString();
                }

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                
                // int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, storeID, objStockTable.BatchNo, objStockTable.LotNo);
                // int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, storeID,objStockTable.Quantity);

                // dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance + (objStockTable.Quantity));
                // dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// 
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception)
            {
            }

        }
       
        public void InsertItemTransferDebitInStockTable(StockTable objStockTable, int DeptID)
        {
            try
            {
                //int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertDepartmentTransferStock", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, DeptID,objStockTable.BatchNo,objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, DeptID,objStockTable.Quantity * -1); 
          
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", DeptID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

               // dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// - totalStockQuantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }

        }

        public bool NewInsertItemTransferDebitInStockTable(StockTable objStockTable, int DeptID)
        {
            try
            {
                //int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertDepartmentTransferStock", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, DeptID,objStockTable.BatchNo,objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, DeptID,objStockTable.Quantity * -1); 

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", DeptID);
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                // dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// - totalStockQuantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                return true;
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
                return false;
            }

        }
        public void InsertItemTransferCreditInStockTable(StockTable objStockTable, int DeptID)
        {
            try
            {
                //int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertDepartmentTransferStock", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, DeptID, objStockTable.BatchNo, objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, DeptID,objStockTable.Quantity);

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", DeptID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                //dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance + (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// + objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }

        }
        public void InsertDebitInPendingPostStockTable(StockTable objStockTable)
        {
            try
            {
                int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(objStockTable.ItemID);
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertPendingPostStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                
                
                int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, storeID,objStockTable.BatchNo,objStockTable.LotNo);
                int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, storeID,objStockTable.Quantity*-1);
                
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", storeID); 
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID); 
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", objStockTable.TransferTypeID);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// - objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }

        }
        public void AdjustmentsInStockTable(StockAdjustment objStockAdjustment)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockAdjustmentInStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                int? totalStockQuantity = GetTotalStockQuantity(objStockAdjustment.ItemID, objStockAdjustment.DeptID,objStockAdjustment.Quantity);
                objStockAdjustment.AdjustedBalance = (int)totalStockQuantity;
                int? genericID = new GRNMasterDB().GetGenericIDofItem(objStockAdjustment.ItemID);

               /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockAdjustment.ItemID);
                dbCom.Parameters.AddWithValue("@GenericID", genericID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockAdjustment.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockAdjustment.Quantity); 
                dbCom.Parameters.AddWithValue("@ExpiryDate", objStockAdjustment.ExpiryDate); 
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", 6);
                dbCom.Parameters.AddWithValue("@p_nBalance", objStockAdjustment.OldBalance + objStockAdjustment.Quantity);
                dbCom.Parameters.AddWithValue("@LotNo", objStockAdjustment.LotNo);//
                dbCom.Parameters.AddWithValue("@BatchNo", objStockAdjustment.BatchNo);
                dbCom.Parameters.AddWithValue("@totalStockQuantity",objStockAdjustment.AdjustedBalance);// + objStockAdjustment.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockAdjustment.AdjustmentNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockAdjustment.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockAdjustment.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockAdjustment.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockAdjustment.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockAdjustment.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockAdjustment.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }

        }

        public void ReversalToDepartment(StockTable objStockTable)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                int? balance = GetStockBalancePrDeptOnly(objStockTable.ItemID, objStockTable.DeptID);
                
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockTable.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity );
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID", 5);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance + (objStockTable.Quantity));
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception)
            {
            }

        }

        public void ConsumptionInDepartment(StockTable objStockTable)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockTable", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                //int? balance = GetStockBalancePrDeptBatchNLot(objStockTable.ItemID, objStockTable.DeptID,objStockTable.BatchNo,objStockTable.LotNo);
                //int? totalStockQuantity = GetTotalStockQuantity(objStockTable.ItemID, objStockTable.DeptID,objStockTable.Quantity * -1);
                
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemCode", objStockTable.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockTable.DeptID);
                dbCom.Parameters.AddWithValue("@p_nGenericID", objStockTable.GenericID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockTable.Quantity * -1);
                dbCom.Parameters.AddWithValue("@p_nTransferTypeID",5);

                dbCom.Parameters.AddWithValue("@p_dTradePrice", objStockTable.TradePrice);
                dbCom.Parameters.AddWithValue("@p_dRetailPrice", objStockTable.RetailPrice);
                dbCom.Parameters.AddWithValue("@p_strExpiryDate", objStockTable.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strBatchNo", objStockTable.BatchNo);
                dbCom.Parameters.AddWithValue("@p_strLotNo", objStockTable.LotNo);

                //dbCom.Parameters.AddWithValue("@p_nBalance", balance.Equals(DBNull.Value) ? 0 : balance - (objStockTable.Quantity));
                //dbCom.Parameters.AddWithValue("@totalStockQuantity", totalStockQuantity);// - objStockTable.Quantity);
                dbCom.Parameters.AddWithValue("@p_strRefDocNo", objStockTable.RefDocNo);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockTable.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockTable.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockTable.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockTable.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockTable.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objStockTable.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }

        }

        public string GenerateStockAdjustmentNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateStockAdjustNumber", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["AdjNo"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public int? GetStockBalancePrDeptOnly(int itemcode, int deptid)
        { 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_GetItemBalancePerDepartmentOnly", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strItemCode", itemcode);
            dbCom.Parameters.AddWithValue("@p_nDeptID", deptid);
            
            dbConn.Open();
            int? balance = 0;
            if (dbCom.ExecuteScalar() == null || dbCom.ExecuteScalar().Equals(DBNull.Value))
            {
                balance = 0;
            }
            else
            {
                balance = Convert.ToInt32(dbCom.ExecuteScalar());
            }
            
            dbConn.Close();

            return balance;

        }

        public int? GetTotalStockQuantity(int itemcode, int deptid,int quantity)
        { 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_SetTotalStockQuantity", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strItemCode", itemcode);
            dbCom.Parameters.AddWithValue("@p_nDeptID", deptid);
            dbCom.Parameters.AddWithValue("@p_nQuantity", quantity);
            /*Output Parameters*/
            SqlParameter totalQuantity = new SqlParameter();
            totalQuantity.ParameterName = "@totalStockQuantity";
            totalQuantity.SqlDbType = SqlDbType.Int;
            totalQuantity.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(totalQuantity);
            
            int? balance = 0;
            dbConn.Open();
            
            //if (dbCom.ExecuteScalar() == null || dbCom.ExecuteScalar().Equals(DBNull.Value))
            //{
            //    balance = 0;
            //}
            //else
            //{
            //    balance = Convert.ToInt32(dbCom.ExecuteScalar());
            //}
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
            balance = Int32.Parse(totalQuantity.Value.ToString());
            return balance;

        }
        public int? GetStockBalancePrDeptBatchNLot(object itemcode, object deptid, object batchNo, object LotNo)
        { 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_GetItemBalancePerDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strItemCode", itemcode);
            dbCom.Parameters.AddWithValue("@p_nDeptID", deptid);
            
            if (batchNo != null)
            {
                dbCom.Parameters.AddWithValue("@BatchNo", batchNo);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@BatchNo", System.DBNull.Value);
            }
            if (LotNo != null)
            {
                dbCom.Parameters.AddWithValue("@LotNo", LotNo);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@LotNo", System.DBNull.Value);
            }
            
            dbConn.Open();
            int? balance = 0;
            if (dbCom.ExecuteScalar() == null || dbCom.ExecuteScalar().Equals(DBNull.Value))
            {
                balance = 0;
            }
            else
            {
                balance = Convert.ToInt32(dbCom.ExecuteScalar());
            }
            
            dbConn.Close();

            return balance;

        }

        public DataTable GetLatestRates(object itemcode=null, object deptid=null, object batchNo = null, object LotNo = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetLatestRates", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/


            if (itemcode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCode", itemcode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemCode", System.DBNull.Value);
            }
            if (deptid != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptid);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }

            if (batchNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strBatchNo", batchNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strBatchNo", System.DBNull.Value);
            }
            if (LotNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLotNo", LotNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLotNo", System.DBNull.Value);
            }

  

            DataTable dtStockTable = new DataTable("StockTable");

            dbAdapter.Fill(dtStockTable);

            return dtStockTable;

        }
        public DataTable GetStockTableItemDeptWise(object itemCode=null, object deptID =null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllStockTable", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            
            if (itemCode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }


            DataTable dtStockTable = new DataTable("StockTable");

            dbAdapter.Fill(dtStockTable);

            return dtStockTable;
        }

        public DataTable GetItemsBatchWise(object deptID=null, object itemID=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetItemsBatchWiseByDepartmentAndItemID", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", deptID ?? System.DBNull.Value);

            DataTable dtStockTable = new DataTable("StockTable");

            dbAdapter.Fill(dtStockTable);

            return dtStockTable;
        }

        public void InsertStockAdjustment(StockAdjustment objStockAdjustment)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertStockAdjustment", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                
                dbCom.Parameters.AddWithValue("@adjustType", objStockAdjustment.AdjustID);
                dbCom.Parameters.AddWithValue("@adjustment", objStockAdjustment.AdjustmentNo);
                dbCom.Parameters.AddWithValue("@p_nItemID", objStockAdjustment.ItemID);
                dbCom.Parameters.AddWithValue("@p_nDeptID", objStockAdjustment.DeptID);
                dbCom.Parameters.AddWithValue("@p_nQuantity", objStockAdjustment.Quantity);
                dbCom.Parameters.AddWithValue("@oldBalance", objStockAdjustment.OldBalance);
                dbCom.Parameters.AddWithValue("@newBalance", objStockAdjustment.AdjustedBalance);
                dbCom.Parameters.AddWithValue("@LotNo", objStockAdjustment.LotNo);//
                dbCom.Parameters.AddWithValue("@BatchNo", objStockAdjustment.BatchNo);
                dbCom.Parameters.AddWithValue("@ExpiryDate", objStockAdjustment.ExpiryDate);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objStockAdjustment.Remarks);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objStockAdjustment.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objStockAdjustment.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objStockAdjustment.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objStockAdjustment.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objStockAdjustment.IsActive);
                dbCom.Parameters.AddWithValue("@p_byBranchID", objStockAdjustment.BranchID);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Inserting in Stock Adjustment in StockTable
                //******************
                AdjustmentsInStockTable(objStockAdjustment);
                //******************
                #endregion Code For Inserting in Stock Adjustment 

                scope.Complete();

            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
            finally
            {
                scope.Dispose();
            }
        }

        public DataTable GetRowbyStockIDForITN(string stockID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetRowbyStockIDForITN", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nStockID", stockID);
            

            DataTable dtStockTable = new DataTable("StockTable");
            dbAdapter.Fill(dtStockTable);
            
            return dtStockTable;
        }

        public DataTable GetDetailedStockReport(object fromDate = null, object toDate = null, object categoryID = null,
            object costcenterID = null, object genericID = null, object itemid = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_DetailedStockReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@fromDate", fromDate);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@toDate", toDate);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", costcenterID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CategoryID", categoryID ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@GenericID", genericID ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemid ?? System.DBNull.Value);


            DataTable dtStockTable = new DataTable("StockTable");
            dbAdapter.Fill(dtStockTable);
            
            return dtStockTable;
        }

        public DataTable GetStockReport( object deptID = null,
            object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptStockReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

           
            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }
            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", System.DBNull.Value);
            }
            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", System.DBNull.Value);
            }



            DataTable dtStockTable = new DataTable("StockTable");

            dbAdapter.Fill(dtStockTable);

            return dtStockTable;
        }

        public DataTable ReorderLevelReport(object deptID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptReorderLevel", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }

            DataTable dtReorderLevel = new DataTable("ReorderLevel");

            dbAdapter.Fill(dtReorderLevel);

            return dtReorderLevel;
        }

        public DataTable ReorderLevelReport(out string ReturnQuery, object deptID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptReorderLevel", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptReorderLevel", dbAdapter));

            DataTable dtReorderLevel = new DataTable("ReorderLevel");

            dbAdapter.Fill(dtReorderLevel);

            return dtReorderLevel;
        }

        
        public DataTable TopBrandItemSelection( object genericID, object costcenterID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_TopBrandItemSelectionForITN", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

           
            
            dbAdapter.SelectCommand.Parameters.AddWithValue("@GenericID", genericID);
            
            if (costcenterID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CostcenterID", costcenterID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CostcenterID", System.DBNull.Value);
            }

            DataTable dtStockTable = new DataTable("StockTable");

            dbAdapter.Fill(dtStockTable);

            return dtStockTable;
        }

        public DataTable StockAdjustmentReport(object fromDate = null, object toDate = null, object deptID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptStockAdjustmentReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", System.DBNull.Value);
            }
            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", System.DBNull.Value);
            }
            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }



            DataTable dtStockAdjustment = new DataTable("StockAdjustment");

            dbAdapter.Fill(dtStockAdjustment);

            return dtStockAdjustment;
        }


        public DataTable StockAdjustmentReport(out string ReturnQuery,object fromDate = null, object toDate = null, object deptID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptStockAdjustmentReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", System.DBNull.Value);
            }
            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", System.DBNull.Value);
            }
            if (deptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", deptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptStockAdjustmentReport", dbAdapter));

            DataTable dtStockAdjustment = new DataTable("StockAdjustment");

            dbAdapter.Fill(dtStockAdjustment);

            return dtStockAdjustment;
        }

        public DataTable GetAllUnPostedStockAdjustment()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllUnPostedStockAdjustment", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dtStockAdjustment = new DataTable("StockAdjustment");

            dbAdapter.Fill(dtStockAdjustment);

            return dtStockAdjustment;
        }



        #endregion

    }
}
