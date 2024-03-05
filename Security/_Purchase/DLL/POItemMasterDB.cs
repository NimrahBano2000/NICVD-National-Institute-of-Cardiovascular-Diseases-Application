using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utilities;

namespace Security
{
    public class POItemMasterDB
    {
		#region  Attributes 
		

		#endregion

		#region  Constructors 

		public POItemMasterDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterPurchaseOrder(POItemMaster objMasterPurchaseOrder, List<DataRow> list, DataTable dt)
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertMasterPurchaseOrder", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", objMasterPurchaseOrder.PurchaseOrderNo);
                dbCom.Parameters.AddWithValue("@p_nPOTypeID", objMasterPurchaseOrder.POTypeID);
                dbCom.Parameters.AddWithValue("@p_nPayTermID", objMasterPurchaseOrder.PayTermID);
                dbCom.Parameters.AddWithValue("@p_nVendorID", objMasterPurchaseOrder.VendorID);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objMasterPurchaseOrder.Remarks);
                dbCom.Parameters.AddWithValue("@p_dTotalAmount", objMasterPurchaseOrder.TotalAmount); 
                dbCom.Parameters.AddWithValue("@p_dDiscountAmount", objMasterPurchaseOrder.DiscountAmount); 
                dbCom.Parameters.AddWithValue("@p_dTaxAmount", objMasterPurchaseOrder.TaxAmount); 

                dbCom.Parameters.AddWithValue("@isAdvancePaid", objMasterPurchaseOrder.IsAdvancePayment);
                if (objMasterPurchaseOrder.IsAdvancePayment)
                {
                    dbCom.Parameters.AddWithValue("@AdvanceAmount", objMasterPurchaseOrder.AdvanceAmount);
                }
                else
                {
                    dbCom.Parameters.AddWithValue("@AdvanceAmount", DBNull.Value);
                }
                //dbCom.Parameters.AddWithValue("@AmountInWords", objMasterPurchaseOrder.AmountInWords);
                dbCom.Parameters.AddWithValue("@FreightCharge", objMasterPurchaseOrder.FreightCharge);
                dbCom.Parameters.AddWithValue("@HandlingCharge", objMasterPurchaseOrder.HandlingCharge);
                dbCom.Parameters.AddWithValue("@OtherCharges", objMasterPurchaseOrder.OtherCharges); 
                dbCom.Parameters.AddWithValue("@IsSalesTaxApplied", objMasterPurchaseOrder.IsSalesTaxApplied);
                dbCom.Parameters.AddWithValue("@IsSEDApplied", objMasterPurchaseOrder.IsSEDApplied);

				dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterPurchaseOrder.IsActive);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterPurchaseOrder.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterPurchaseOrder.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterPurchaseOrder.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterPurchaseOrder.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterPurchaseOrder.BranchId);

                SqlParameter pPOID = new SqlParameter();
                pPOID.ParameterName = "@p_nId";
                pPOID.SqlDbType = SqlDbType.Int;
                pPOID.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pPOID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                objMasterPurchaseOrder.Id = Int32.Parse(pPOID.Value.ToString());

				#region Code For Updating Purchase Requisition Detailed with PO Number
                PR_ItemDetail requisition = new PR_ItemDetail();
                PR_ItemDetailDB requisitionDB = new PR_ItemDetailDB();
                POItemDetail PODetail = new POItemDetail();
                POItemDetailDB PODetailDB = new POItemDetailDB();
                PODetail.PurchaseOrderNo = objMasterPurchaseOrder.PurchaseOrderNo;
				foreach (DataRow row in dt.Rows)
                {
					
					PODetail.ItemCode = row[1].ToString();
                    PODetail.POBalanceQty = PODetail.Quantity = Convert.ToInt32(row[4]);
                    PODetail.POId = objMasterPurchaseOrder.Id;
                    PODetail.UnitPrice = Convert.ToDecimal(row[5]);
                    PODetail.TradePrice = Convert.ToDecimal(row[5]);//row[12].ToString() == string.Empty ? 0 : Convert.ToDecimal(row[12]);
                    PODetail.RetailPrice = row[13].ToString() == string.Empty ? 0 : Convert.ToDecimal(row[13]);
                    PODetail.GST = row[9].ToString() == string.Empty ? 0 : Convert.ToDecimal(row[9]);
                    PODetail.Discount = row[10].ToString() == string.Empty ? 0 : Convert.ToDecimal(row[10]);
                    PODetail.Amount = Convert.ToDecimal(PODetail.UnitPrice * PODetail.Quantity);
					PODetail.ItemID = Convert.ToInt32(row[14]);
                    
					PODetailDB.InsertPurchaseOrderDetailed(PODetail);
				}


				foreach (var item in list)
                {
                    requisition.PRINo = item["prino"].ToString();
                    requisition.PurchaseOrderNo = objMasterPurchaseOrder.PurchaseOrderNo;
                    requisition.ItemID = Convert.ToInt32(item["itemid"].ToString());
                    requisition.PoQty= Convert.ToDecimal(item["AuditQty"]);
                    requisition.PoRate = Convert.ToDecimal(item["rate"]);
                    
					requisitionDB.UpdatePODetailInPR(requisition);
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

		public POItemMaster GetMasterPurchaseOrder(string PONO)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterPurchaseOrder", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", PONO);
			
			SqlParameter pPOTypeID = new SqlParameter();
			pPOTypeID.ParameterName = "@p_nPOTypeID";
			pPOTypeID.SqlDbType = SqlDbType.Int;
			pPOTypeID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPOTypeID);

			SqlParameter pPayTermID = new SqlParameter();
			pPayTermID.ParameterName = "@p_nPayTermID";
			pPayTermID.SqlDbType = SqlDbType.Int;
			pPayTermID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPayTermID);

            //
            // SqlParameter pDeptID = new SqlParameter();
            // pDeptID.ParameterName = "@DeptID";
            // pDeptID.SqlDbType = SqlDbType.Int;
            // pDeptID.Direction = ParameterDirection.Output;
            // dbCom.Parameters.Add(pDeptID);
            
            SqlParameter pisApproved = new SqlParameter();
            pisApproved.ParameterName = "@isApproved";
            pisApproved.SqlDbType = SqlDbType.Bit;
            pisApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisApproved);

            SqlParameter isAuditApproved = new SqlParameter();
            isAuditApproved.ParameterName = "@isAuditApproved";
            isAuditApproved.SqlDbType = SqlDbType.Bit;
            isAuditApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(isAuditApproved);

            SqlParameter pApprovalTime = new SqlParameter();
            pApprovalTime.ParameterName = "@ApprovalTime";
            pApprovalTime.SqlDbType = SqlDbType.DateTime;
            pApprovalTime.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pApprovalTime);

			SqlParameter pVendorID = new SqlParameter();
			pVendorID.ParameterName = "@p_nVendorID";
			pVendorID.SqlDbType = SqlDbType.Int;
			pVendorID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pVendorID);

			SqlParameter pRemarks = new SqlParameter();
			pRemarks.ParameterName = "@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 500;
			pRemarks.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

            SqlParameter pReqNo = new SqlParameter();
            pReqNo.ParameterName = "@ReqNo";
            pReqNo.SqlDbType = SqlDbType.VarChar;
            pReqNo.Size = 30;
            pReqNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReqNo);

			SqlParameter pTotalAmount = new SqlParameter();
			pTotalAmount.ParameterName = "@p_dTotalAmount";
			pTotalAmount.SqlDbType = SqlDbType.Decimal;
			pTotalAmount.Precision = 12;
			pTotalAmount.Scale = 2;
			pTotalAmount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTotalAmount);

   //         SqlParameter pAmtWords = new SqlParameter();
   //         pAmtWords.ParameterName = "@AmountInWords";
   //         pAmtWords.SqlDbType = SqlDbType.VarChar;
   //         pAmtWords.Size = 500;
			//pAmtWords.Direction = ParameterDirection.Output;
   //         dbCom.Parameters.Add(pAmtWords);

            SqlParameter pAdvanceAmount = new SqlParameter();
            pAdvanceAmount.ParameterName = "@AdvanceAmount";
            pAdvanceAmount.SqlDbType = SqlDbType.Decimal;
            pAdvanceAmount.Precision = 12;
            pAdvanceAmount.Scale = 2;
            pAdvanceAmount.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pAdvanceAmount);

            SqlParameter pTax= new SqlParameter();
            pTax.ParameterName = "@Tax";
            pTax.SqlDbType = SqlDbType.Decimal;
            pTax.Precision = 12;
            pTax.Scale = 2;
            pTax.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTax);

            SqlParameter pDiscount = new SqlParameter();
            pDiscount.ParameterName = "@Discount";
            pDiscount.SqlDbType = SqlDbType.Decimal;
            pDiscount.Precision = 12;
            pDiscount.Scale = 2;
            pDiscount.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDiscount);

            SqlParameter pFreightCharge = new SqlParameter();
            pFreightCharge.ParameterName = "@FreightCharge";
            pFreightCharge.SqlDbType = SqlDbType.Decimal;
            pFreightCharge.Precision = 12;
            pFreightCharge.Scale = 2;
            pFreightCharge.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pFreightCharge);

            SqlParameter pHandlingCharge = new SqlParameter();
            pHandlingCharge.ParameterName = "@HandlingCharge";
            pHandlingCharge.SqlDbType = SqlDbType.Decimal;
            pHandlingCharge.Precision = 12;
            pHandlingCharge.Scale = 2;
            pHandlingCharge.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pHandlingCharge);

            SqlParameter pOtherCharges = new SqlParameter();
            pOtherCharges.ParameterName = "@OtherCharges";
            pOtherCharges.SqlDbType = SqlDbType.Decimal;
            pOtherCharges.Precision = 12;
            pOtherCharges.Scale = 2;
            pOtherCharges.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pOtherCharges);

            SqlParameter pIsSalesTaxApplied = new SqlParameter();
            pIsSalesTaxApplied.ParameterName = "@IsSalesTaxApplied";
            pIsSalesTaxApplied.SqlDbType = SqlDbType.Bit;
            pIsSalesTaxApplied.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsSalesTaxApplied);

            SqlParameter pIsSEDApplied = new SqlParameter();
            pIsSEDApplied.ParameterName = "@IsSEDApplied";
            pIsSEDApplied.SqlDbType = SqlDbType.Bit;
            pIsSEDApplied.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsSEDApplied);


            SqlParameter pisAdvance = new SqlParameter();
            pisAdvance.ParameterName = "@pisAdvance";
            pisAdvance.SqlDbType = SqlDbType.Bit;
            pisAdvance.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisAdvance);

            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            POItemMaster objMasterPurchaseOrder = new POItemMaster();

            objMasterPurchaseOrder.PurchaseOrderNo = PONO;
			objMasterPurchaseOrder.POTypeID = Int32.Parse(pPOTypeID.Value.ToString());
            //objMasterPurchaseOrder.ReqCostCenter = Int32.Parse(pDeptID.Value.ToString());
			objMasterPurchaseOrder.PayTermID = Int32.Parse(pPayTermID.Value.ToString());
			objMasterPurchaseOrder.VendorID = Int32.Parse(pVendorID.Value.ToString());
            objMasterPurchaseOrder.Remarks = pRemarks.Value.ToString();
            objMasterPurchaseOrder.ReqNo = pReqNo.Value.ToString();
            
            objMasterPurchaseOrder.isApproved = Convert.ToBoolean(pisApproved.Value.ToString());
            objMasterPurchaseOrder.IsAuditApproved = Convert.ToBoolean(isAuditApproved.Value.ToString());
            objMasterPurchaseOrder.POApprovedOn = pApprovalTime.Value.ToString()==string.Empty? objMasterPurchaseOrder.POApprovedOn : Convert.ToDateTime(pApprovalTime.Value.ToString());
			objMasterPurchaseOrder.TotalAmount = Decimal.Parse(pTotalAmount.Value.ToString());
            //objMasterPurchaseOrder.AmountInWords = pAmtWords.Value.ToString();
            objMasterPurchaseOrder.DiscountAmount = Decimal.Parse(pDiscount.Value.ToString());
            objMasterPurchaseOrder.TaxAmount = Decimal.Parse(pTax.Value.ToString());
            
            objMasterPurchaseOrder.FreightCharge = Decimal.Parse(pFreightCharge.Value.ToString());
            objMasterPurchaseOrder.IsAdvancePayment = Convert.ToBoolean(pisAdvance.Value.ToString());
            if (objMasterPurchaseOrder.IsAdvancePayment)
            {
                objMasterPurchaseOrder.AdvanceAmount = Decimal.Parse(pAdvanceAmount.Value.ToString());
            }
            
            objMasterPurchaseOrder.HandlingCharge = Decimal.Parse(pHandlingCharge.Value.ToString());
            objMasterPurchaseOrder.OtherCharges = Decimal.Parse(pOtherCharges.Value.ToString());
            objMasterPurchaseOrder.IsSEDApplied = Convert.ToBoolean(pIsSEDApplied.Value.ToString());
            
            objMasterPurchaseOrder.IsSalesTaxApplied = Convert.ToBoolean(pIsSalesTaxApplied.Value.ToString());


            return objMasterPurchaseOrder;
		}

        public DataTable GetAllMasterPurchaseOrder(
            object purchaseOrderNo = null,
            object pOTypeID = null,
            object payTermID = null,
            object vendorID = null,
            object isApproved = null,
            object isAuditApproved = null,
           object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterPurchaseOrder", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (purchaseOrderNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", purchaseOrderNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", System.DBNull.Value);
            }
            if (pOTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", pOTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", System.DBNull.Value);
            }
            if (payTermID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", payTermID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", System.DBNull.Value);
            }
            if (isApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", isApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", System.DBNull.Value);
            }
            if (isAuditApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproved", isAuditApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproved", System.DBNull.Value);
            }
            if (vendorID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", vendorID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", System.DBNull.Value);
            }

            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
            }

            DataTable dtMasterPurchaseOrder = new DataTable("MasterPurchaseOrder");

            dbAdapter.Fill(dtMasterPurchaseOrder);

            return dtMasterPurchaseOrder;
        }


     

        public DataTable GetPurchaseOrderDetailReport(
            object purchaseOrderNo = null,
            object pOTypeID = null,
            object payTermID = null,
            object vendorID = null,
            object isApproved = null,
		   object branchId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterPurchaseOrderReport", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			
			if (purchaseOrderNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", purchaseOrderNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", System.DBNull.Value);
			}
			if (pOTypeID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", pOTypeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", System.DBNull.Value);
			}
			if (payTermID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", payTermID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", System.DBNull.Value);
			}
            if (isApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", isApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", System.DBNull.Value);
            }
			if (vendorID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", vendorID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", System.DBNull.Value);
			}
			
			if (branchId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
			}

			DataTable dtMasterPurchaseOrder = new DataTable("MasterPurchaseOrder");

			dbAdapter.Fill(dtMasterPurchaseOrder);

			return dtMasterPurchaseOrder;
		}

        public DataTable GetPurchaseOrderDetailReport(out string ReturnQuery,
            object purchaseOrderNo = null,
            object pOTypeID = null,
            object payTermID = null,
            object vendorID = null,
            object isApproved = null,
           object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterPurchaseOrderReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (purchaseOrderNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", purchaseOrderNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", System.DBNull.Value);
            }
            if (pOTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", pOTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPOTypeID", System.DBNull.Value);
            }
            if (payTermID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", payTermID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", System.DBNull.Value);
            }
            if (isApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", isApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Approved", System.DBNull.Value);
            }
            if (vendorID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", vendorID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nVendorID", System.DBNull.Value);
            }

            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_GetAllMasterPurchaseOrderReport", dbAdapter));

            DataTable dtMasterPurchaseOrder = new DataTable("MasterPurchaseOrder");

            dbAdapter.Fill(dtMasterPurchaseOrder);

            return dtMasterPurchaseOrder;
        }

        public void DeleteMasterPurchaseOrder(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterPurchaseOrder", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
		 public string GenerateItemPONo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedItemPONO", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["PONo"].ToString();

			}
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

		public void UpdatePOApproval(POItemMaster objMasterPurchaseOrder)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdatePOApproval", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@PO", objMasterPurchaseOrder.PurchaseOrderNo);
            dbCom.Parameters.AddWithValue("@Approved", objMasterPurchaseOrder.isApproved);
            dbCom.Parameters.AddWithValue("@Rejected", objMasterPurchaseOrder.isRejected);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void UpdatePOAuditApproval(POItemMaster objMasterPurchaseOrder)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePOAuditApproval", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@PO", objMasterPurchaseOrder.PurchaseOrderNo);
            dbCom.Parameters.AddWithValue("@auditUser", objMasterPurchaseOrder.AuditApprovalBy);
            dbCom.Parameters.AddWithValue("@Approved", objMasterPurchaseOrder.IsAuditApproved);
            dbCom.Parameters.AddWithValue("@Rejected", objMasterPurchaseOrder.IsAuditRejected);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }


        public DataTable POStatusReport(object DocNo = null, object From = null, object To = null, object createdBy = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPOStatusReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (DocNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PONo", DocNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PONo", System.DBNull.Value);
            }
            if (From != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFrom", From);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFrom", System.DBNull.Value);
            }
            if (To != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtTo", To);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtTo", System.DBNull.Value);
            }
            if (createdBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
            }
            DataTable dtPO_ItemMaster = new DataTable("PO_ItemMaster");

            dbAdapter.Fill(dtPO_ItemMaster);

            return dtPO_ItemMaster;

        }


        public DataTable POStatusReport(out string ReturnQuery, object DocNo = null, object From = null, object To = null, object createdBy = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPOStatusReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (DocNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PONo", DocNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PONo", System.DBNull.Value);
            }
            if (From != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFrom", From);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFrom", System.DBNull.Value);
            }
            if (To != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtTo", To);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtTo", System.DBNull.Value);
            }
            if (createdBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
            }
            DataTable dtPO_ItemMaster = new DataTable("PO_ItemMaster");

            dbAdapter.Fill(dtPO_ItemMaster);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPOStatusReport", dbAdapter));

            return dtPO_ItemMaster;

        }

        //usp_rptPORegisterReport
        public DataTable PORegReport(object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPORegisterReport", dbConn);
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
            DataTable dtPORegReport = new DataTable("PORegReport");

            dbAdapter.Fill(dtPORegReport);

            return dtPORegReport;
        }

        public DataTable PORegReport(out string ReturnQuery,object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPORegisterReport", dbConn);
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
            DataTable dtPORegReport = new DataTable("PORegReport");

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPORegisterReport", dbAdapter));

            dbAdapter.Fill(dtPORegReport);

            return dtPORegReport;
        }
        #endregion

    }
}
