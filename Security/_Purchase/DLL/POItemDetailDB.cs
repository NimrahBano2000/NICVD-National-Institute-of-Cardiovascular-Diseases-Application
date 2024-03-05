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
    public class POItemDetailDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public POItemDetailDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertPurchaseOrderDetailed(POItemDetail objPurchaseOrderDetailed)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertPurchaseOrderDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
            dbCom.Parameters.AddWithValue("@poId", objPurchaseOrderDetailed.POId);
			dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", objPurchaseOrderDetailed.PurchaseOrderNo);
			dbCom.Parameters.AddWithValue("@p_strItemCode", objPurchaseOrderDetailed.ItemCode);
            dbCom.Parameters.AddWithValue("@p_strItemID", objPurchaseOrderDetailed.ItemID);
			dbCom.Parameters.AddWithValue("@p_nQuantity", objPurchaseOrderDetailed.Quantity);
			dbCom.Parameters.AddWithValue("@p_dUnitPrice", objPurchaseOrderDetailed.UnitPrice);
			dbCom.Parameters.AddWithValue("@p_dAmount", objPurchaseOrderDetailed.Amount);
			dbCom.Parameters.AddWithValue("@p_dTradePrice", objPurchaseOrderDetailed.TradePrice);
			dbCom.Parameters.AddWithValue("@p_dRetailPrice", objPurchaseOrderDetailed.RetailPrice);
			dbCom.Parameters.AddWithValue("@p_dGST", objPurchaseOrderDetailed.GST);
			dbCom.Parameters.AddWithValue("@p_dDiscount", objPurchaseOrderDetailed.Discount);



			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		
		}

		public POItemDetail GetPurchaseOrderDetailed(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetPurchaseOrderDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			/*Output Parameters*/
			SqlParameter pPurchaseOrderNo = new SqlParameter();
			pPurchaseOrderNo.ParameterName = "@p_strPurchaseOrderNo";
			pPurchaseOrderNo.SqlDbType = SqlDbType.VarChar;
			pPurchaseOrderNo.Size = 25;
			pPurchaseOrderNo.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPurchaseOrderNo);
			

			SqlParameter pItemCode = new SqlParameter();
			pItemCode.ParameterName = "@p_strItemCode";
			pItemCode.SqlDbType = SqlDbType.VarChar;
			pItemCode.Size = 25;
			pItemCode.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pItemCode);

			SqlParameter pQuantity = new SqlParameter();
			pQuantity.ParameterName = "@p_nQuantity";
			pQuantity.SqlDbType = SqlDbType.Int;
			pQuantity.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pQuantity);

			SqlParameter pUnitPrice = new SqlParameter();
			pUnitPrice.ParameterName = "@p_dUnitPrice";
			pUnitPrice.SqlDbType = SqlDbType.Decimal;
			pUnitPrice.Precision = 12;
			pUnitPrice.Scale = 2;
			pUnitPrice.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUnitPrice);


			SqlParameter pTradePrice = new SqlParameter();
			pTradePrice.ParameterName = "@p_dTradePrice";
			pTradePrice.SqlDbType = SqlDbType.Decimal;
			pTradePrice.Precision = 18;
			pTradePrice.Scale = 3;
			pTradePrice.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTradePrice);

			SqlParameter pRetailPrice = new SqlParameter();
			pRetailPrice.ParameterName = "@p_dRetailPrice";
			pRetailPrice.SqlDbType = SqlDbType.Decimal;
			pRetailPrice.Precision = 18;
			pRetailPrice.Scale = 3;
			pRetailPrice.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRetailPrice);

			SqlParameter pGST = new SqlParameter();
			pGST.ParameterName = "@p_dGST";
			pGST.SqlDbType = SqlDbType.Decimal;
			pGST.Precision = 9;
			pGST.Scale = 3;
			pGST.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pGST);

			SqlParameter pDiscount = new SqlParameter();
			pDiscount.ParameterName = "@p_dDiscount";
			pDiscount.SqlDbType = SqlDbType.Decimal;
			pDiscount.Precision = 9;
			pDiscount.Scale = 3;
			pDiscount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDiscount);

			SqlParameter pAmount = new SqlParameter();
			pAmount.ParameterName = "@p_dAmount";
			pAmount.SqlDbType = SqlDbType.Decimal;
			pAmount.Precision = 12;
			pAmount.Scale = 2;
			pAmount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAmount);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            POItemDetail objPurchaseOrderDetailed = new POItemDetail();

			objPurchaseOrderDetailed.PurchaseOrderNo = pPurchaseOrderNo.Value.ToString();
			objPurchaseOrderDetailed.ItemCode = pItemCode.Value.ToString();
			objPurchaseOrderDetailed.Quantity = Int32.Parse(pQuantity.Value.ToString());
			objPurchaseOrderDetailed.UnitPrice = Decimal.Parse(pUnitPrice.Value.ToString());
			objPurchaseOrderDetailed.Amount = Decimal.Parse(pAmount.Value.ToString());
            objPurchaseOrderDetailed.TradePrice = Decimal.Parse(pTradePrice.Value.ToString());
            objPurchaseOrderDetailed.RetailPrice = Decimal.Parse(pRetailPrice.Value.ToString());
            objPurchaseOrderDetailed.GST = Decimal.Parse(pGST.Value.ToString());
            objPurchaseOrderDetailed.Discount = Decimal.Parse(pDiscount.Value.ToString());
			objPurchaseOrderDetailed.Id = id;

			return objPurchaseOrderDetailed;
		}

		public DataTable GetAllPurchaseOrderDetailed(object purchaseOrderNo=null, object itemCode=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPurchaseOrderDetailed", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			
			if (purchaseOrderNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", purchaseOrderNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", System.DBNull.Value);
			}
			
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}

			

			DataTable dtPurchaseOrderDetailed = new DataTable("PurchaseOrderDetailed");
            dbAdapter.Fill(dtPurchaseOrderDetailed);
            return dtPurchaseOrderDetailed;
		}

        public DataTable usp_GetPartialPurchaseOrderForGRN(object purchaseOrderNo=null, object itemCode=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetPartialPurchaseOrderForGRN", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			
            if (purchaseOrderNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", purchaseOrderNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPurchaseOrderNo", System.DBNull.Value);
            }
			
            if (itemCode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
			

            DataTable dtPurchaseOrderDetailed = new DataTable("PurchaseOrderDetailed");
            dbAdapter.Fill(dtPurchaseOrderDetailed);
            return dtPurchaseOrderDetailed;
        }

		public void DeletePurchaseOrderDetailed(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeletePurchaseOrderDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdatePurchaseOrderDetailed(POItemDetail objPurchaseOrderDetailed)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdatePurchaseOrderDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objPurchaseOrderDetailed.Id);
			dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", objPurchaseOrderDetailed.PurchaseOrderNo);
			dbCom.Parameters.AddWithValue("@p_strItemCode", objPurchaseOrderDetailed.ItemCode);
			dbCom.Parameters.AddWithValue("@p_nQuantity", objPurchaseOrderDetailed.Quantity);
			dbCom.Parameters.AddWithValue("@p_dUnitPrice", objPurchaseOrderDetailed.UnitPrice);
			dbCom.Parameters.AddWithValue("@p_dAmount", objPurchaseOrderDetailed.Amount);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void UpdatePOBalanceAgainstGRN(POItemDetail objPurchaseOrderDetailed)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePOBalanceAgainstGRN", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", objPurchaseOrderDetailed.PurchaseOrderNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objPurchaseOrderDetailed.ItemCode);
            dbCom.Parameters.AddWithValue("@BalanceQty", objPurchaseOrderDetailed.POBalanceQty);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
		
        public void UpdatePOBalanceOnAuditRejection(POItemDetail objPurchaseOrderDetailed)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePOBalanceOnAuditReject", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strPurchaseOrderNo", objPurchaseOrderDetailed.PurchaseOrderNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objPurchaseOrderDetailed.ItemCode);
            dbCom.Parameters.AddWithValue("@BalanceQty", objPurchaseOrderDetailed.POBalanceQty);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }


        public DataTable GetAuditedPR(object isapproved=null, object isrejected=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAuditedPR", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            //dbAdapter.SelectCommand.Parameters.AddWithValue("@DocumentNo", document);
            //dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
            
            if (isapproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isapproved", isapproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isapproved", System.DBNull.Value);
            }

            if (isrejected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isrejected", isrejected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isrejected", System.DBNull.Value);
            }
           
			

            DataTable dtPurchaseOrderDetailed = new DataTable("PurchaseOrderDetailed");
            dbAdapter.Fill(dtPurchaseOrderDetailed);
            return dtPurchaseOrderDetailed;
        }


        #endregion

    }
}
