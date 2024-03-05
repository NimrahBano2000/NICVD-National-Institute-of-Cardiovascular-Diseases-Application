using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;
using System.Windows.Forms;
using Telerik.WinControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Security
{
    public class ITNMasterDB
    {
        #region  Constructors 

        public ITNMasterDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public bool InsertMasterItemTransferNote(ITNMaster objMasterItemTransferNote, DataTable dt, string itno)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertMasterItemTransferNote", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strReqNo", objMasterItemTransferNote.ReqNo);
                //dbCom.Parameters.AddWithValue("@p_strITNo", objMasterItemTransferNote.ITNo);
                dbCom.Parameters.AddWithValue("@reqID", objMasterItemTransferNote.ReqID);
                dbCom.Parameters.AddWithValue("@p_nCostCenterID", objMasterItemTransferNote.CostCenterID);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objMasterItemTransferNote.Remarks);
                //dbCom.Parameters.AddWithValue("@p_bhaveBalanceQty", objMasterItemTransferNote.HaveBalanceQty);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemTransferNote.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemTransferNote.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemTransferNote.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemTransferNote.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemTransferNote.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemTransferNote.BranchId);

                /*Output Parameters*/
                SqlParameter pid = new SqlParameter();
                pid.ParameterName = "@p_nid";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                SqlParameter pitnNumber = new SqlParameter();
                pitnNumber.ParameterName = "@ITN";
                pitnNumber.SqlDbType = SqlDbType.VarChar;
                pitnNumber.Size = 20;
                pitnNumber.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pitnNumber);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                objMasterItemTransferNote.Id = Int32.Parse(pid.Value.ToString());
                objMasterItemTransferNote.ITNo = pitnNumber.Value.ToString();

                #region Code For Adding ITN Detail and Stock Table Entries
                //ApprovalCycle cycle = new ApprovalCycle();
                //ApprovalCycleDB cycleDB = new ApprovalCycleDB();
                //ItemRequisitionDetailed reqDetail = new ItemRequisitionDetailed();
                //cycle.DocumentNo= reqDetail.ReqNo = objMasterItemTransferNote.ReqNo;
                //ItemRequisitionDetailedDB reqDetailDB = new ItemRequisitionDetailedDB();

                //StockTable stock = new StockTable();
                
                //stock.TransferTypeID = 1;
                //StockTableDB stockDB = new StockTableDB();
                ITNDetail detailITN = new ITNDetail();
                ITNDetailDB detailITNDb = new ITNDetailDB();
                detailITN.ITNId = objMasterItemTransferNote.Id;
                detailITN.ITNo = objMasterItemTransferNote.ITNo;
                

                foreach (DataRow row in dt.Rows)
                {
                    decimal columnSum = dt.AsEnumerable()
                        .Where(rowValue => Convert.ToInt32(rowValue["column0"]) == Convert.ToInt32(row["column0"])
                        && rowValue["column13"] == row["column13"] && rowValue["column14"] == row["column14"]
                        && rowValue["column15"] == row["column15"]
                        )
                        .Sum(rowValue => Convert.ToDecimal(rowValue["column8"]));


                    /////Commented by Shayan 05-12-2023
                    //int columnSum = dt.AsEnumerable()
                    //    .Where(rowValue => Convert.ToInt32(rowValue["column0"]) == Convert.ToInt32(row["column0"]))
                    //    .Sum(rowValue => Convert.ToInt32(rowValue["column8"]));


                    detailITN.ItemID =Convert.ToInt32(row[5]);
                    detailITN.Quantity = Convert.ToDecimal(row[6]);
                    detailITN.GenericID = Convert.ToInt32(row[0]);
                    detailITN.AvailableQty = row[6].Equals(DBNull.Value) ? 0 : Convert.ToDecimal(row[8]);
                    ////need to change here

                    //detailITN.StockTableId = row[5].Equals(DBNull.Value) ? 0 : Convert.ToDecimal(row[5]);
                    detailITN.IssueQty = Convert.ToDecimal(row[8]);
                    
                    detailITN.BalanceQty = detailITN.Quantity - columnSum;
                    if (detailITN.BalanceQty < 0)
                    {
                        throw new Exception("Issuance is greater than the required value");
                    }

                    if (detailITN.IssueQty == 0)
                    {
                        throw new Exception($"Zero value is not allowed, tried to issue {row["column3"]}");
                    }

                    
                    detailITN.TradePrice = row[10] != DBNull.Value ? Convert.ToDecimal(row[10]) : 0;
                    detailITN.RetailPrice= row[11] != DBNull.Value ? Convert.ToDecimal(row[11]) : 0;
                    detailITN.ExpiryDate  = row[12] != DBNull.Value ? Convert.ToDateTime(row[12]) : DateTime.Today;
                    detailITN.BatchNo = row[13].ToString();
                    detailITN.LotNo = row[14].ToString();
                    detailITN.StockTableId = Convert.ToInt32(row[15]);

                    detailITNDb.InsertItemTransferNoteDetailed(detailITN);
                }

                #endregion

                scope.Complete();
                return true;
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
                
            }

        }

        public ITNMaster GetMasterItemTransferNote(int iTNID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetMasterItemTransferNote", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nId", iTNID);


            /*Output Parameters*/
            SqlParameter pITNO = new SqlParameter();
            pITNO.ParameterName = "@p_strITNo";
            pITNO.SqlDbType = SqlDbType.VarChar;
            pITNO.Size = 25;
            pITNO.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pITNO);

            SqlParameter pReqNo = new SqlParameter();
            pReqNo.ParameterName = "@p_strReqNo";
            pReqNo.SqlDbType = SqlDbType.VarChar;
            pReqNo.Size = 25;
            pReqNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReqNo);

            SqlParameter pReqID = new SqlParameter();
            pReqID.ParameterName = "@p_strReqID";
            pReqID.SqlDbType = SqlDbType.Int;
            pReqID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReqID);

            SqlParameter pCostCenterID = new SqlParameter();
            pCostCenterID.ParameterName = "@p_nCostCenterID";
            pCostCenterID.SqlDbType = SqlDbType.Int;
            pCostCenterID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenterID);

            SqlParameter pRemarks = new SqlParameter();
            pRemarks.ParameterName = "@p_strRemarks";
            pRemarks.SqlDbType = SqlDbType.VarChar;
            pRemarks.Size = 250;
            pRemarks.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRemarks);

            //SqlParameter phaveBalanceQty = new SqlParameter();
            //phaveBalanceQty.ParameterName = "@p_bhaveBalanceQty";
            //phaveBalanceQty.SqlDbType = SqlDbType.Bit;
            //phaveBalanceQty.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(phaveBalanceQty);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            SqlParameter pBranchId = new SqlParameter();
            pBranchId.ParameterName = "@p_nBranchId";
            pBranchId.SqlDbType = SqlDbType.Int;
            pBranchId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            ITNMaster objMasterItemTransferNote = new ITNMaster();

            objMasterItemTransferNote.CostCenterID = Int32.Parse(pCostCenterID.Value.ToString());
            objMasterItemTransferNote.Remarks = pRemarks.Value.ToString();
            objMasterItemTransferNote.ReqNo = pReqNo.Value.ToString();
            objMasterItemTransferNote.ReqID = Int32.Parse(pReqID.Value.ToString());
            //objMasterItemTransferNote.HaveBalanceQty = Boolean.Parse(phaveBalanceQty.Value.ToString());
            objMasterItemTransferNote.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            objMasterItemTransferNote.BranchId = Int32.Parse(pBranchId.Value.ToString());
            objMasterItemTransferNote.ITNo = pITNO.Value.ToString();
            objMasterItemTransferNote.Id = iTNID;
            

            return objMasterItemTransferNote;
        }

        public DataTable GetAllITNReversal()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllITNReversals", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtMasterItemTransferNote = new DataTable("MasterItemTransferNote");

            dbAdapter.Fill(dtMasterItemTransferNote);

            return dtMasterItemTransferNote;
        }

        public DataTable GetAllITNReversal(string itno)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllITNReversalDetailed", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtMasterItemTransferNote = new DataTable("MasterItemTransferNote");
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", itno);
            dbAdapter.Fill(dtMasterItemTransferNote);

            return dtMasterItemTransferNote;
        }

        public DataTable GetAllITNReversal(
            object reverseID = null,
            object reqNo = null,
            object costCenterID = null,
            object isreveresed = null,
            object isActive = null,
            object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("GetAllITNReversal", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (reverseID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", reverseID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", System.DBNull.Value);
            }
            if (reqNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", reqNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", System.DBNull.Value);
            }
            if (costCenterID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", costCenterID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", System.DBNull.Value);
            }

            if (isreveresed != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isReversed", isreveresed);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isReversed", System.DBNull.Value);
            }
            DataTable dtMasterItemTransferNote = new DataTable("MasterItemTransferNote");

            dbAdapter.Fill(dtMasterItemTransferNote);

            return dtMasterItemTransferNote;
        }

        public DataTable GetAllMasterItemTransferNote(
            object iTNo = null,
            object reqNo = null,
            object costCenterID = null, 
            object isPosted = null,
            object isStorePosted = null,
            object isActive = null,
            object branchId = null
            , object isAuditInspected=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterItemTransferNote", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", iTNo ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditInspected", isAuditInspected ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", reqNo ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", costCenterID ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@isPosted", isPosted ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@isStorePosted", isStorePosted ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId ?? System.DBNull.Value);

            DataTable dtMasterItemTransferNote = new DataTable("MasterItemTransferNote");

            dbAdapter.Fill(dtMasterItemTransferNote);

            return dtMasterItemTransferNote;
        }

        
        public void UpdateMasterItemTransferNote(ITNMaster objMasterItemTransferNote)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateMasterItemTransferNote", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nId", objMasterItemTransferNote.Id);
            dbCom.Parameters.AddWithValue("@p_strITNo", objMasterItemTransferNote.ITNo);
            dbCom.Parameters.AddWithValue("@p_strReqNo", objMasterItemTransferNote.ReqNo);
            dbCom.Parameters.AddWithValue("@p_nCostCenterID", objMasterItemTransferNote.CostCenterID);
            dbCom.Parameters.AddWithValue("@p_strRemarks", objMasterItemTransferNote.Remarks);
            dbCom.Parameters.AddWithValue("@p_bhaveBalanceQty", objMasterItemTransferNote.HaveBalanceQty);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemTransferNote.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemTransferNote.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemTransferNote.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemTransferNote.InsertedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterItemTransferNote.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterItemTransferNote.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterItemTransferNote.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterItemTransferNote.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemTransferNote.IsActive);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemTransferNote.BranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        public string GeneratedITN()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateITN", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["ITN"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

      

        public string GeneratedITNReversal()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateITNReverse", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["ITNrev"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        //public void StorePostsReversal(ITNReversal objITNMaster, DataTable dt) commented by Shayan on 05-01-2024
        public bool StorePostsReversal(ITNReversal objITNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_ITNReversalFlagPosted", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@ITNO", objITNMaster.ITNRevNo);
              
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTable stock = new StockTable();
                stock.DeptID = objITNMaster.CostCenterID;
                stock.TransferTypeID = 2;
                stock.RefDocNo = objITNMaster.ITNRevNo;
                
                StockTableDB stockDB = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                { 
                    stock.ItemID = Convert.ToInt32(row["itemID"]);
                    
                    DataTable stockdetail = stockDB.GetRowbyStockIDForITN(row["stocktableid"].ToString());
                    DataRow stockRow = stockdetail.Rows[0];
                    
                    int? balance = stockDB.GetStockBalancePrDeptBatchNLot(stock.ItemID, stock.DeptID,stockRow["BatchNo"].ToString(),stockRow["LotNo"].ToString());
                    
                    
                    stock.Quantity = Convert.ToInt32(row["ReturnQty"]);
                    stock.GenericID = Convert.ToInt32(row["GenericItemID"]);
                    //stock.ExpiryDate = row

                    //if (balance >= stock.Quantity) OLD CODE BY BAQAR

                    if (stock.Quantity <= balance)
                    {
                        stockDB.ReversalFromDepartment(stock,row["stocktableid"].ToString());
                        stockDB.ReversalToStore(stock,row["stocktableid"].ToString());
                    }
                    else
                    {
                        Helper.CustomMessage("Return Quantity can't be greater than Stock Balance Quantity. Kindly check your stock", "Information", RadMessageIcon.Exclamation);
                        return false;
                    }
                    

                    // cycleDB.UpdateIsReferredMarkOnPosting(cycle);
                }

                #endregion
                scope.Complete();
                return true;
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
            }
        }


        public void DepartmentPostsITN(ITNMaster objITNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_ITNPostedFromDepartment", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@ITNO", objITNMaster.ITNo);
                dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objITNMaster.UpdatedBy);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objITNMaster.UpdatedTerminal);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objITNMaster.UpdatedTerminalIP);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTableDB stockDB = new StockTableDB();
                StockTable stock = new StockTable();
                stock.RefDocNo = objITNMaster.ITNo;
                stock.TransferTypeID = 1;

                
                foreach (DataRow row in dt.Rows)
                {
                    stock.ItemID = Convert.ToInt32(row["MasterItemID"]);
                    //int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(stock.ItemID);
                    DataTable stockdetail = stockDB.GetRowbyStockIDForITN(row["stocktableid"].ToString());
                    DataRow stockRow = stockdetail.Rows[0];

                    stock.BatchNo = row["BatchNo"].ToString();
                    stock.LotNo = row["LotNo"].ToString();
                    stock.DeptID = Convert.ToInt32(row["costcenterid"]);
                    stock.GenericID = Convert.ToInt32(row["GenericID"]);
                    stock.Quantity = Convert.ToInt32(row["Issueqty"]);
                    stock.TradePrice = Convert.ToInt32(stockRow["TradePrice"]);
                    stock.RetailPrice = Convert.ToInt32(stockRow["RetailPrice"]);
                    
                    if (row["ExpiryDate"] != DBNull.Value)
                    {
                        stock.ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]);
                    } else stock.ExpiryDate = DateTime.Today;
                 
                    
                    //int? balance = stockDB.GetStockBalancePrDeptBatchNLot(stock.ItemID, storeID, stock.BatchNo, stock.LotNo);
                    if (true)//(balance >= stock.Quantity)
                    {
                        //removing Debit on ITN Post 
                        //stockDB.InsertDebitInStockTable(stock);
                        stockDB.InsertCreditInStockTable(stock);
                        //stockDB.ReversalToStore(stock,row["stocktableid"].ToString());
                    }
                    else
                    {
                        return;
                    }


                    //    int? balance = stockDB.GetStockBalancePrDeptBatchNLot(stock.ItemID, stock.DeptID, stock.BatchNo,stock.LotNo) + stock.Quantity;
                    //    int? totalStockQuantity = stockDB.GetTotalStockQuantity(stock.ItemID, stock.DeptID,stock.Quantity);

                    //    UpdateBalanceBeforeITNPost(stock,balance,totalStockQuantity);

                }

                //PostITNtoStockTableFromTemp(objITNMaster.ITNo);
                
                #endregion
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
        public void UpdateBalanceBeforeITNPost(StockTable stock, int? balance, int? totalQty)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_UpdateQuantityinTempTablePostITN", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.Parameters.AddWithValue("@p_strITNo", stock.RefDocNo);
                dbCom.Parameters.AddWithValue("@deptID", stock.DeptID);
                dbCom.Parameters.AddWithValue("@itemID", stock.ItemID);
                dbCom.Parameters.AddWithValue("@quantity", stock.Quantity);
                dbCom.Parameters.AddWithValue("@Balance", balance);
                dbCom.Parameters.AddWithValue("@TotalQuantity", totalQty);
                dbCom.Parameters.AddWithValue("@batchNo", stock.BatchNo);
                dbCom.Parameters.AddWithValue("@Lotno", stock.LotNo);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                
            }
        }
        public void PostITNtoStockTableFromTemp(string ITNNumber)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_PostITNtoStockTableFromTemp", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.Parameters.AddWithValue("@p_strITNo", ITNNumber);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                
            }
        }
        
        public void MarkITNInspection(ITNMaster objGRNMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ITNAuditInspectionDone", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@ITNO", objGRNMaster.ITNo);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
            


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        public void InsertITNReversal(ITNReversal objITNReversal, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertITNReversal", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                
                dbCom.Parameters.AddWithValue("@p_strITNRevNo", objITNReversal.ITNRevNo);
                dbCom.Parameters.AddWithValue("@p_strITNNo", objITNReversal.ITNNo);
                dbCom.Parameters.AddWithValue("@p_strReqNo", objITNReversal.ReqNo);
                dbCom.Parameters.AddWithValue("@FromDeptID", objITNReversal.CostCenterID);
                dbCom.Parameters.AddWithValue("@Remarks", objITNReversal.Remarks);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objITNReversal.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objITNReversal.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objITNReversal.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objITNReversal.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objITNReversal.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objITNReversal.BranchID);

                /*Output Parameters*/
                SqlParameter pid = new SqlParameter();
                pid.ParameterName = "@p_nid";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                objITNReversal.Id = Int32.Parse(pid.Value.ToString());
                
                #region Code For Adding ITN Detail and Stock Table Entries
                ITNReversalDetail reversal = new ITNReversalDetail();
                reversal.ITNo = objITNReversal.ITNNo;
                reversal.ITNRevNoID = objITNReversal.Id;

                StockTableDB stockTableDb = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                {
                    DataTable stockdetail = stockTableDb.GetRowbyStockIDForITN(row[8].ToString());
                    DataRow stockRow = stockdetail.Rows[0];

                    reversal.ItemID = Convert.ToInt32(row[2]);
                    reversal.GenericItemID = Convert.ToInt32(row[4]);
                    reversal.IssueQty = Convert.ToDecimal(row[6]);
                    reversal.ReturnQty = Convert.ToDecimal(row[7]);
                    reversal.BalanceQty = reversal.IssueQty - reversal.ReturnQty;
                    reversal.LotNo = stockRow["LotNo"].ToString();
                    reversal.Batch= stockRow["BatchNo"].ToString();
                    
                    //int? stockbalance = stockTableDb.GetStockBalancePrDeptOnly(reversal.ItemID, objITNReversal.CostCenterID);
                    int? stockbalance = stockTableDb.GetStockBalancePrDeptBatchNLot(reversal.ItemID, objITNReversal.CostCenterID,reversal.Batch, reversal.LotNo);
                    if (stockbalance >= reversal.ReturnQty)
                    {
                        InsertITNReversalDetail(reversal);
                    }
                    else
                    {
                        Helper.CustomMessage("Returned Quantity can't be greater than the Balance Quantity", "Information", RadMessageIcon.Exclamation);
                        return;
                        
                    }
                   
                    //cycle.ITNBalanceQty = detailITN.BalanceQty = reqDetail.IssueQtyBalance = detailITN.Quantity - detailITN.IssueQty;
                    // stockDB.InsertDebitInStockTable(stock);
                    //stockDB.InsertCreditInStockTable(stock);
                }


                #endregion

                scope.Complete();
                Helper.SaveMessage("Reversal of Internal Transfer Note");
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

        public void InsertITNReversalDetail(ITNReversalDetail objItemTransferNoteDetailed)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("InsertITNReversalDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strITNoRev", objItemTransferNoteDetailed.ITNRevNoID);
            dbCom.Parameters.AddWithValue("@p_strITNo", objItemTransferNoteDetailed.ITNo);
            dbCom.Parameters.AddWithValue("@GenericID", objItemTransferNoteDetailed.GenericItemID);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objItemTransferNoteDetailed.ItemID);
            dbCom.Parameters.AddWithValue("@p_dQuantity", objItemTransferNoteDetailed.ReturnQty);
            dbCom.Parameters.AddWithValue("@IssueQty", objItemTransferNoteDetailed.IssueQty);
            dbCom.Parameters.AddWithValue("@BalanceQty", objItemTransferNoteDetailed.BalanceQty);
            dbCom.Parameters.AddWithValue("@batchNo", objItemTransferNoteDetailed.Batch);
            dbCom.Parameters.AddWithValue("@lotNo", objItemTransferNoteDetailed.LotNo);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable ITNReport(object ITNo = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptITNReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (ITNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", ITNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", System.DBNull.Value);
            }
            DataTable dtITNReport = new DataTable("ITNReport");

            dbAdapter.Fill(dtITNReport);

            return dtITNReport;
        }

        public DataTable ITNRegReport(object fromDate = null, object toDate = null, object ITNNo = null, object genericID = null,
            object itemID = null, object toDeptID = null, object fromDeptID = null, object status = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptITNRegisterReport", dbConn);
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
            if (ITNNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNNo", ITNNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNNo", System.DBNull.Value);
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

            if (toDeptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nToDeptID", toDeptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nToDeptID", System.DBNull.Value);
            }
            if (fromDeptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFromDeptID", fromDeptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFromDeptID", System.DBNull.Value);
            }
            if (status != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nstatus", status);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nstatus", System.DBNull.Value);
            }


            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport;
        }


        public DataTable ItemPricingReport(object itemID = null, object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemPricing", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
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

            DataTable dtItemPricingReport = new DataTable("ItemPricingReport");

            dbAdapter.Fill(dtItemPricingReport);

            return dtItemPricingReport;
        } 

        public DataTable SupWiseItemPricingReport(object itemID = null, object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptSupplierWiseItemPricing", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID", System.DBNull.Value);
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

            DataTable dtItemPricingReport = new DataTable("ItemPricingReport");

            dbAdapter.Fill(dtItemPricingReport);

            return dtItemPricingReport;
        }

        public bool PostITN(DataTable dt, ITNMaster itnMaster)
        {
            //// MOVED SCOPE FROM HERE
            //TransactionScope scope = new TransactionScope();
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                #region Code For Adding ITN Detail and Stock Table Entries

                //ApprovalCycle cycle = new ApprovalCycle();
                //ApprovalCycleDB cycleDB = new ApprovalCycleDB();
                ItemRequisitionDetailed reqDetail = new ItemRequisitionDetailed();
                reqDetail.ReqNo = itnMaster.ReqNo; // cycle.DocumentNo= 
                ItemRequisitionDetailedDB reqDetailDB = new ItemRequisitionDetailedDB();

                StockTable stock = new StockTable();

                stock.TransferTypeID = 1;
                StockTableDB stockDB = new StockTableDB();
                stock.RefDocNo = itnMaster.ITNo;

                foreach (DataRow row in dt.Rows)
                {
                    // int columnSum = dt.AsEnumerable()
                    //     .Where(rowValue => Convert.ToInt32(rowValue["column0"]) == Convert.ToInt32(row["column0"]))
                    //     //.Sum(rowValue => Convert.ToInt32(rowValue["column8"]));
                    //     .Sum(rowValue => Convert.ToInt32(rowValue["column7"]));

                    stock.ItemID = Convert.ToInt32(row[5]); //cycle.ItemID = 
                    stock.GenericID = reqDetail.ItemID = Convert.ToInt32(row[0]); //cycle.ItemGenericID =
                    reqDetail.IssueQtyBalance =
                        stock.Quantity = Convert.ToInt32(Convert.ToDecimal(row[8])); //cycle.ITNBalanceQty = 

                    //cycle.ITNBalanceQty = reqDetail.IssueQtyBalance = columnSum;

                    stock.TradePrice = row[10] != DBNull.Value ? Convert.ToDecimal(row[10]) : 0;
                    stock.RetailPrice = row[11] != DBNull.Value ? Convert.ToDecimal(row[11]) : 0;
                    stock.ExpiryDate = row[12] != DBNull.Value ? Convert.ToDateTime(row[12]) : DateTime.Today;

                    stock.BatchNo = row[13].ToString();
                    stock.LotNo = row[14].ToString();


                    reqDetailDB.UpdateItemRequisitionBalanceQty(reqDetail, stock.Quantity); //columnSum);s
                    //cycleDB.UpdateITNStatusinReferredItemTrack(cycle);


                    if (!stockDB.InsertDebitInStockTable(stock))
                    {
                        return false;
                    }

                }

                MarkStorePostedITN(itnMaster.Id);

                #endregion

                scope.Complete();
                return true;
            }
            catch (Exception e)
            {

                Helper.ErrorMessage(e);

                return false;

            }
            finally
            {
                scope.Dispose();
            }
        }

        public void MarkStorePostedITN(int itnID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_UpdateStorePostsITN", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;
            
            dbCom.Parameters.AddWithValue("@ITNId", itnID);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public bool isPreviousITNStorePosted(int ReqID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_isPreviousITNStorePosted", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@ReqID", ReqID);
            
            DataTable dtTrackUnPosted = new DataTable("ItemPricingReport");

            dbAdapter.Fill(dtTrackUnPosted);

            if (dtTrackUnPosted.Rows.Count > 0)
            {
                DataRow prvrow = dtTrackUnPosted.Rows[0];
                Helper.CustomMessage($"ITN  {prvrow["ITNO"]} was made against selected Req, which was not posted by Store. \nNew ITN is not allowed till previous ITN is posted by Store.", "Information", RadMessageIcon.Exclamation);
                return false;
            }

            return true;

        }

        #endregion

    }
}
