using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;
using IsolationLevel = System.Transactions.IsolationLevel;

namespace Security
{ 
    public class IDTMasterDB
    {

        #region  Methods 
        // Old code by Baqar
        //public void InsertMasterInternalDepartmentTransfer(IDTMaster objMasterInternalDepartmentTransfer, DataTable dt)
        // New code updated by Shayan to restrict save msg --20-11-2023
        public bool InsertMasterInternalDepartmentTransfer(IDTMaster objMasterInternalDepartmentTransfer, DataTable dt)
        {   
            // Create a TransactionOptions object and set the isolation level
            TransactionOptions option = new TransactionOptions();

            //var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertMasterInternalDepartmentTransfer", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;


                //objMasterInternalDepartmentTransfer.IDTNo = GenerateDepartmentTransferNo();
                
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nFromCostCenterID", objMasterInternalDepartmentTransfer.FromCostCenterID);
                dbCom.Parameters.AddWithValue("@p_nToCostCenterID", objMasterInternalDepartmentTransfer.ToCostCenterID);
                //dbCom.Parameters.AddWithValue("@p_strIDTNo", objMasterInternalDepartmentTransfer.IDTNo);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objMasterInternalDepartmentTransfer.Remarks);
                dbCom.Parameters.AddWithValue("@p_bisPosted", objMasterInternalDepartmentTransfer.IsPosted);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterInternalDepartmentTransfer.CreatedBy);
                //dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterInternalDepartmentTransfer.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterInternalDepartmentTransfer.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterInternalDepartmentTransfer.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterInternalDepartmentTransfer.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterInternalDepartmentTransfer.BranchId);

                /*Output Parameters*/
                SqlParameter pId = new SqlParameter();
                pId.ParameterName = "@p_nId";
                pId.SqlDbType = SqlDbType.Int;
                pId.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pId);

                SqlParameter pitdNumber = new SqlParameter();
                pitdNumber.ParameterName = "@p_strIDTNo";
                pitdNumber.SqlDbType = SqlDbType.VarChar;
                pitdNumber.Size = 20;
                pitdNumber.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pitdNumber);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                objMasterInternalDepartmentTransfer.Id = Int32.Parse(pId.Value.ToString());
                objMasterInternalDepartmentTransfer.IDTNo = pitdNumber.Value.ToString();

                #region Code For Adding ITN Detail and Stock Table Entries

                StockTable stock = new StockTable();
                //stock.DeptID = Helper.StoreDepartmentID;
                StockTableDB stockDB = new StockTableDB();
                IDTDetail detailITN = new IDTDetail();
                IDTDetailDB detailITNDb = new IDTDetailDB();
                detailITN.ITDId = objMasterInternalDepartmentTransfer.Id;
                int transferTypeID = 8;
                string RefDocNo = objMasterInternalDepartmentTransfer.IDTNo;
                

                foreach (DataRow row in dt.Rows)
                {
                    //detailITN.StockQty = Convert.ToInt32(row[3]);
                    //stock.Id = detailITN.StockTableID = Convert.ToInt32(row[5]);

                    detailITN.StockQty = Convert.ToInt32(row[8]);

                    //stock.Id = detailITN.StockTableID = Convert.ToInt32(row[5]);

                    //DataTable stockdetail = stockDB.GetRowbyStockIDForITN(detailITN.StockTableID.ToString());
                    //DataRow dr = stockdetail.Rows[0];
                    //stock.BatchNo = detailITN.BatchNo = dr["BatchNo"].ToString();
                    //stock.TradePrice = detailITN.TradePrice=  Convert.ToDecimal( dr["TradePrice"]);
                    //stock.RetailPrice = detailITN.RetailPrice = Convert.ToDecimal(dr["RetailPrice"]);
                    //stock.LotNo = detailITN.LotNo= dr["LotNo"].ToString();
                    //stock.ExpiryDate = detailITN.ExpiryDate = dr["ExpiryDate"].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(dr["ExpiryDate"]) ;
                    //stock.Quantity = detailITN.TransferQty = row[4].Equals(DBNull.Value) ? 0 : Convert.ToInt32(row[4]);
                    //stock.ItemID = detailITN.ItemID = Convert.ToInt32(row[1]);
                    //stock.GenericID = new GRNMasterDB().GetGenericIDofItem(stock.ItemID);
                    //stock.RefDocNo = RefDocNo;
                    //stock.TransferTypeID = transferTypeID;

                    //DataTable stockdetail = stockDB.GetRowbyStockIDForITN(detailITN.StockTableID.ToString());
                    //DataRow dr = stockdetail.Rows[0];
                    stock.BatchNo = detailITN.BatchNo = row[3].ToString();
                    stock.TradePrice = detailITN.TradePrice = Convert.ToDecimal(row[5]);
                    stock.RetailPrice = detailITN.RetailPrice = Convert.ToDecimal(row[6]);
                    stock.LotNo = detailITN.LotNo = row[4].ToString();
                    stock.ExpiryDate = detailITN.ExpiryDate = row[7].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(row[7]);
                    stock.Quantity = detailITN.TransferQty = row[9].Equals(DBNull.Value) ? 0 : Convert.ToInt32(row[9]);
                    stock.ItemID = detailITN.ItemID = Convert.ToInt32(row[1]);
                    stock.GenericID = new GRNMasterDB().GetGenericIDofItem(stock.ItemID);
                    stock.RefDocNo = RefDocNo;
                    stock.TransferTypeID = transferTypeID;

                    //detailITN.CreatedBy = objMasterInternalDepartmentTransfer.CreatedBy;
                    //detailITN.InsertedTerminal = objMasterInternalDepartmentTransfer.InsertedTerminal;
                    //detailITN.InsertedTerminalIP = objMasterInternalDepartmentTransfer.InsertedTerminalIP;
                    //detailITN.IsActive = true;
                    //detailITN.BranchId = objMasterInternalDepartmentTransfer.BranchId;
                    //cycleDB.UpdateITNBalanceQty(cycle);

                    //detailITNDb.InsertMasterInternalDepartmentTransferDetailed(detailITN);
                    detailITNDb.NewInsertMasterInternalDepartmentTransferDetailed(detailITN);


                   // stockDB.InsertItemTransferDebitInStockTableNew(stock, objMasterInternalDepartmentTransfer.FromCostCenterID);
                    if (!stockDB.NewInsertItemTransferDebitInStockTable(stock, objMasterInternalDepartmentTransfer.FromCostCenterID))
                    {
                        return false;
                    }

                }
                #endregion

                scope.Complete();
                return true;
            }
            catch (Exception ex)
            {
                scope.Dispose();
                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
            }
		}

		public IDTMaster GetMasterInternalDepartmentTransfer(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMasterInternalDepartmentTransfer", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);
			//dbCom.Parameters.AddWithValue("@p_strIDTNo",iDTNo);

            /*Output Parameters*/
			SqlParameter pFromCostCenterID=new SqlParameter();
			pFromCostCenterID.ParameterName="@p_nFromCostCenterID";
			pFromCostCenterID.SqlDbType = SqlDbType.Int;
			pFromCostCenterID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pFromCostCenterID);

			SqlParameter pToCostCenterID=new SqlParameter();
			pToCostCenterID.ParameterName="@p_nToCostCenterID";
			pToCostCenterID.SqlDbType = SqlDbType.Int;
			pToCostCenterID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pToCostCenterID);

            SqlParameter piDTNo=new SqlParameter();
            piDTNo.ParameterName="@p_strIDTNo";
            piDTNo.SqlDbType = SqlDbType.VarChar;
            piDTNo.Size = 250;
            piDTNo.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(piDTNo);

			SqlParameter pRemarks=new SqlParameter();
			pRemarks.ParameterName="@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 250;
			pRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			SqlParameter pisPosted=new SqlParameter();
			pisPosted.ParameterName="@p_bisPosted";
			pisPosted.SqlDbType = SqlDbType.Bit;
			pisPosted.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisPosted);

            SqlParameter pisAudited=new SqlParameter();
            pisAudited.ParameterName="@p_bisAudited";
            pisAudited.SqlDbType = SqlDbType.Bit;
            pisAudited.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pisAudited);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            IDTMaster objMasterInternalDepartmentTransfer = new IDTMaster();

			objMasterInternalDepartmentTransfer.FromCostCenterID = Int32.Parse(pFromCostCenterID.Value.ToString());
			objMasterInternalDepartmentTransfer.ToCostCenterID = Int32.Parse(pToCostCenterID.Value.ToString());
			objMasterInternalDepartmentTransfer.Remarks = pRemarks.Value.ToString();
            objMasterInternalDepartmentTransfer.IDTNo = piDTNo.Value.ToString();
			objMasterInternalDepartmentTransfer.IsPosted = Boolean.Parse(pisPosted.Value.ToString());
            objMasterInternalDepartmentTransfer.IsAudited = Boolean.Parse(pisAudited.Value.ToString());
			objMasterInternalDepartmentTransfer.Id = id;

			return objMasterInternalDepartmentTransfer;
		}

		public DataTable GetAllMasterInternalDepartmentTransfer(object IDTId=null, object isAudited=null, object iDTNo=null, object fromCostCenterID=null, object toCostCenterID=null,  object isPosted=null, object createdBy = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterInternalDepartmentTransfer", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

            if(IDTId!=null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",IDTId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
            }
            if(createdBy!=null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@createdBy",createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@createdBy",System.DBNull.Value);
            }
			if(iDTNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo",iDTNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo",System.DBNull.Value);
			}
            if(isAudited!=null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@IsAudited",isAudited);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@IsAudited",System.DBNull.Value);
            }
			if(fromCostCenterID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFromCostCenterID",fromCostCenterID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFromCostCenterID",System.DBNull.Value);
			}
			if(toCostCenterID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nToCostCenterID",toCostCenterID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nToCostCenterID",System.DBNull.Value);
			}
			
			if(isPosted!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisPosted",isPosted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisPosted",System.DBNull.Value);
			}
			
			DataTable dtMasterInternalDepartmentTransfer=new DataTable("MasterInternalDepartmentTransfer");

			dbAdapter.Fill(dtMasterInternalDepartmentTransfer);

			return dtMasterInternalDepartmentTransfer;
		}
        public DataTable GetAllStoresInternalDepartmentTransfer(object createdBy)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllStoresInternalDepartmentTransfer", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
            
            DataTable dtMasterInternalDepartmentTransfer = new DataTable("MasterInternalDepartmentTransfer");

            dbAdapter.Fill(dtMasterInternalDepartmentTransfer);

            return dtMasterInternalDepartmentTransfer;
        }
        public void DeleteMasterInternalDepartmentTransfer(Int32 id, String iDTNo)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteMasterInternalDepartmentTransfer", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);
			dbCom.Parameters.AddWithValue("@p_strIDTNo",iDTNo);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateMasterInternalDepartmentTransfer(IDTMaster objMasterInternalDepartmentTransfer)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMasterInternalDepartmentTransfer", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objMasterInternalDepartmentTransfer.Id);
			//dbCom.Parameters.AddWithValue("@p_strIDTNo",objMasterInternalDepartmentTransfer.IDTNo);
			dbCom.Parameters.AddWithValue("@p_nFromCostCenterID",objMasterInternalDepartmentTransfer.FromCostCenterID);
			dbCom.Parameters.AddWithValue("@p_nToCostCenterID",objMasterInternalDepartmentTransfer.ToCostCenterID);
			dbCom.Parameters.AddWithValue("@p_strRemarks",objMasterInternalDepartmentTransfer.Remarks);
			dbCom.Parameters.AddWithValue("@p_bisPosted",objMasterInternalDepartmentTransfer.IsPosted);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objMasterInternalDepartmentTransfer.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objMasterInternalDepartmentTransfer.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objMasterInternalDepartmentTransfer.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objMasterInternalDepartmentTransfer.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objMasterInternalDepartmentTransfer.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objMasterInternalDepartmentTransfer.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public string GenerateDepartmentTransferNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateDepartmentTransferNo", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                dbAdapter.SelectCommand.CommandTimeout = 0;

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



         public void DepartmentPostsIDT(IDTMaster IDTMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_IDTPostedFromDepartment", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@IDTNo", IDTMaster.Id);
                dbCom.Parameters.AddWithValue("@p_nUpdatedBy", Session.getObject(null).MasterUserCreation.UserID);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", Helper.Terminal);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", Helper.TerminalIP);

                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting Department Transfer To Stock Table

                StockTable stock = new StockTable();
                StockTableDB stockDB = new StockTableDB();

                IDTDetail objIDTDetail = new IDTDetail();
                IDTDetailDB objIDTDetailDB = new IDTDetailDB();

                //stock.DeptID = Helper.StoreDepartmentID;
                stock.TransferTypeID = 8;


                foreach (DataRow row in dt.Rows)
                {

                    //OLD CODE BAQAR... Commented by Shayan on 09-01-2024 
                    string stocktableID = row["StocktableID"].ToString();
                    if (stocktableID != "0")
                    {
                        DataTable stockdetail = stockDB.GetRowbyStockIDForITN(stocktableID);
                        DataRow dr = stockdetail.Rows[0];
                        stock.BatchNo = dr["BatchNo"].ToString();
                        stock.LotNo = dr["LotNo"].ToString();
                        stock.ExpiryDate = dr["ExpiryDate"].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(dr["ExpiryDate"]);
                        stock.TradePrice = Convert.ToInt32(dr["TradePrice"]);
                        stock.RetailPrice = Convert.ToInt32(dr["RetailPrice"]);
                        stock.Quantity = Convert.ToInt32(row["TransferQty"]);
                        stock.ItemID = Convert.ToInt32(row["ItemID"]);
                        stock.GenericID = new GRNMasterDB().GetGenericIDofItem(stock.ItemID);
                        stock.RefDocNo = IDTMaster.IDTNo;
                        //stockDB.InsertItemTransferDebitInStockTable(stock,IDTMaster.FromCostCenterID);
                        stockDB.InsertItemTransferCreditInStockTable(stock, IDTMaster.ToCostCenterID);
                    }
                    else ///NEW CODE BY SHAYAN 09-01-2024
                    {
                        stock.BatchNo = row["BatchNo"].ToString();
                        stock.LotNo = row["LotNo"].ToString();
                        stock.ExpiryDate = row["ExpiryDate"].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(row["ExpiryDate"].ToString());
                        stock.TradePrice = Convert.ToDecimal(row["TradePrice"].ToString());
                        stock.RetailPrice = Convert.ToDecimal(row["RetailPrice"].ToString());
                        stock.Quantity = Convert.ToInt32(row["TransferQty"].ToString());
                        stock.ItemID = Convert.ToInt32(row["ItemID"].ToString());
                        stock.GenericID = new GRNMasterDB().GetGenericIDofItem(stock.ItemID);
                        stock.RefDocNo = IDTMaster.IDTNo;

                        stockDB.InsertItemTransferCreditInStockTable(stock, IDTMaster.ToCostCenterID);
                    }
                    

                }
                
                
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

        public DataTable IDTReport(object IDTNo = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptIDTReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (IDTNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", IDTNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", System.DBNull.Value);
            }
            DataTable dtIDTReport = new DataTable("IDTReport");

            dbAdapter.Fill(dtIDTReport);

            return dtIDTReport;
        }

        public DataTable IDTRegReport(object fromDate = null, object toDate = null, object IDTNo = null, object genericID = null,
            object itemID = null, object toDeptID = null, object fromDeptID = null, object status = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptIDTRegisterReport", dbConn);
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

            if (IDTNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", IDTNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", System.DBNull.Value);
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


            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }


        public DataTable IDTRegReport(out string ReturnQuery,object fromDate = null, object toDate = null, object IDTNo = null, object genericID = null,
           object itemID = null, object toDeptID = null, object fromDeptID = null, object status = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptIDTRegisterReport", dbConn);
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

            if (IDTNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", IDTNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIDTNo", System.DBNull.Value);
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

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptIDTRegisterReport", dbAdapter));


            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }


        public DataTable ItemStockDepartmentwiseReport(out string ReturnQuery, object itemCategoryID = null, object genericID = null,
          object itemID = null, object departmentID = null, object branchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptDepartmentWiseStockReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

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

            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", System.DBNull.Value);
            }
           

            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptDepartmentWiseStockReport", dbAdapter));


            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

        public void MarkAuditInspection(int IDTId, IDTMaster objIDT)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_UpdateAuditForInternalDeptTransfer", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nId",IDTId);
                dbCom.Parameters.AddWithValue("@AuditedBy", objIDT.AuditedBy);
                dbCom.Parameters.AddWithValue("@AuditedTerminal", objIDT.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@AuditedTerminalIP", objIDT.InsertedTerminalIP);


                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public DataTable ItemPricingReport(object itemID = null, object fromDate = null, object toDate = null )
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

        public DataTable DeptWiseItemStockReport(object itemID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptDeptWiseItemStock", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }

            DataTable dtDeptWiseItemStockReport = new DataTable("DeptWiseItemStockReport");

            dbAdapter.Fill(dtDeptWiseItemStockReport);

            return dtDeptWiseItemStockReport;
        }

        public DataTable DeptWiseItemStockReport(out string ReturnQuery, object itemID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptDeptWiseItemStock", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }

            DataTable dtDeptWiseItemStockReport = new DataTable("DeptWiseItemStockReport");

            dbAdapter.Fill(dtDeptWiseItemStockReport);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptDeptWiseItemStock", dbAdapter));

            return dtDeptWiseItemStockReport;
        }



        #endregion

    }
}
