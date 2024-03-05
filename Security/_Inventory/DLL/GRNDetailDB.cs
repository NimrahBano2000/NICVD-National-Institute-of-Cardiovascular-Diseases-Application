using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class GRNDetailDB
    {
        
        #region  Constructors 

        public GRNDetailDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public void InsertGRNDetail(GRNDetail objGRNDetail)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertGRNDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNDetail.GrNO);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objGRNDetail.ItemCode);
            dbCom.Parameters.AddWithValue("@p_nPOQuantity", objGRNDetail.POQuantity);
            dbCom.Parameters.AddWithValue("@p_nGRNQuantity", objGRNDetail.GRNQuantity);
            dbCom.Parameters.AddWithValue("@p_dRate", objGRNDetail.Rate);
            dbCom.Parameters.AddWithValue("@p_dRetailPrice", objGRNDetail.RetailPrice);
            //dbCom.Parameters.AddWithValue("@p_dTradePrice", objGRNDetail.TradePrice);
            //dbCom.Parameters.AddWithValue("@p_dRetailPrice", objGRNDetail.RetailPrice);
            //dbCom.Parameters.AddWithValue("@p_dGST", objGRNDetail.GST);
            dbCom.Parameters.AddWithValue("@p_dDiscount", objGRNDetail.Discount);
            dbCom.Parameters.AddWithValue("@batchNo", objGRNDetail.BatchNo);
            dbCom.Parameters.AddWithValue("@lotno", objGRNDetail.LotNo);
            dbCom.Parameters.AddWithValue("@expiry", objGRNDetail.ExpiryDate);
         
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
           
        }


        public GRNDetail GetGRNDetail(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetGRNDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nid", id);

            /*Output Parameters*/
            SqlParameter pGrNO = new SqlParameter();
            pGrNO.ParameterName = "@p_strGrNO";
            pGrNO.SqlDbType = SqlDbType.VarChar;
            pGrNO.Size = 25;
            pGrNO.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGrNO);

            SqlParameter pItemCode = new SqlParameter();
            pItemCode.ParameterName = "@p_strItemCode";
            pItemCode.SqlDbType = SqlDbType.VarChar;
            pItemCode.Size = 25;
            pItemCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pItemCode);

            SqlParameter pPOQuantity = new SqlParameter();
            pPOQuantity.ParameterName = "@p_nPOQuantity";
            pPOQuantity.SqlDbType = SqlDbType.Int;
            pPOQuantity.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPOQuantity);

            SqlParameter pGRNQuantity = new SqlParameter();
            pGRNQuantity.ParameterName = "@p_nGRNQuantity";
            pGRNQuantity.SqlDbType = SqlDbType.Int;
            pGRNQuantity.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGRNQuantity);

            SqlParameter pRate = new SqlParameter();
            pRate.ParameterName = "@p_dRate";
            pRate.SqlDbType = SqlDbType.Decimal;
            pRate.Precision = 18;
            pRate.Scale = 3;
            pRate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRate);

            //SqlParameter pTradePrice = new SqlParameter();
            //pTradePrice.ParameterName = "@p_dTradePrice";
            //pTradePrice.SqlDbType = SqlDbType.Decimal;
            //pTradePrice.Precision = 18;
            //pTradePrice.Scale = 3;
            //pTradePrice.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pTradePrice);

            //SqlParameter pRetailPrice = new SqlParameter();
            //pRetailPrice.ParameterName = "@p_dRetailPrice";
            //pRetailPrice.SqlDbType = SqlDbType.Decimal;
            //pRetailPrice.Precision = 18;
            //pRetailPrice.Scale = 3;
            //pRetailPrice.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pRetailPrice);

            //SqlParameter pGST = new SqlParameter();
            //pGST.ParameterName = "@p_dGST";
            //pGST.SqlDbType = SqlDbType.Decimal;
            //pGST.Precision = 9;
            //pGST.Scale = 3;
            //pGST.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pGST);

            //SqlParameter pDiscount = new SqlParameter();
            //pDiscount.ParameterName = "@p_dDiscount";
            //pDiscount.SqlDbType = SqlDbType.Decimal;
            //pDiscount.Precision = 9;
            //pDiscount.Scale = 3;
            //pDiscount.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pDiscount);

            SqlParameter pBatchNo = new SqlParameter();
            pItemCode.ParameterName = "@batchNo";
            pBatchNo.SqlDbType = SqlDbType.VarChar;
            pBatchNo.Size = 25;
            pBatchNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBatchNo);

            SqlParameter pLotNo = new SqlParameter();
            pLotNo.ParameterName = "@lotno";
            pLotNo.SqlDbType = SqlDbType.VarChar;
            pLotNo.Size = 25;
            pItemCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pLotNo);

            SqlParameter pExpDate = new SqlParameter();
            pExpDate.ParameterName = "@expiry";
            pExpDate.SqlDbType = SqlDbType.Date;
            pExpDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pExpDate);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            GRNDetail objGRNDetail = new GRNDetail();

            objGRNDetail.GrNO = pGrNO.Value.ToString();
            objGRNDetail.ItemCode = pItemCode.Value.ToString();
            objGRNDetail.POQuantity = Int32.Parse(pPOQuantity.Value.ToString());
            objGRNDetail.GRNQuantity = Int32.Parse(pGRNQuantity.Value.ToString());
            objGRNDetail.Rate = Decimal.Parse(pRate.Value.ToString());
            //objGRNDetail.TradePrice = Decimal.Parse(pTradePrice.Value.ToString());
            //objGRNDetail.RetailPrice = Decimal.Parse(pRetailPrice.Value.ToString());
            //objGRNDetail.GST = Decimal.Parse(pGST.Value.ToString());
            //objGRNDetail.Discount = Decimal.Parse(pDiscount.Value.ToString());
            objGRNDetail.BatchNo = pBatchNo.Value.ToString();
            objGRNDetail.LotNo = pLotNo.Value.ToString();
            objGRNDetail.ExpiryDate = Convert.ToDateTime(pExpDate.Value).Date;
            objGRNDetail.Id = id;

            return objGRNDetail;
        }

        public DataTable GetAllGRNDetail(object grNO = null, object itemID=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllGRNDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

           
            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }
            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }

            DataTable dtGRNDetail = new DataTable("GRNDetail");

            dbAdapter.Fill(dtGRNDetail);

            return dtGRNDetail;
        }

        public void DeleteGRNDetail(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteGRNDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nid", id);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateGRNDetail(GRNDetail objGRNDetail)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateGRNDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNDetail.GrNO);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objGRNDetail.ItemCode);
            dbCom.Parameters.AddWithValue("@p_nGRNQuantity", objGRNDetail.GRNQuantity);
            dbCom.Parameters.AddWithValue("@batchNo", objGRNDetail.BatchNo);
            dbCom.Parameters.AddWithValue("@lotno", objGRNDetail.LotNo);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }



        public DataTable GetAllDirectGRNDetail(object grNO = null, object itemID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDirectGRNDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }
            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }

            DataTable dtGRNDetail = new DataTable("GRNDetail");

            dbAdapter.Fill(dtGRNDetail);

            return dtGRNDetail;
        }

        public DataTable GetDirectGRNReturnMaster(object grNO = null, object poNumber = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetDirectGRNReturnMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@PONO", poNumber ??  System.DBNull.Value);

            DataTable dtGRNDetail = new DataTable("GRNDetail");

            dbAdapter.Fill(dtGRNDetail);

            return dtGRNDetail;
        }

        public DataTable GetAllDirectGRNReturnDetail(object grNO = null, object itemID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDirectGRNReturnDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }
            if (itemID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }

            DataTable dtGRNDetail = new DataTable("GRNDetail");

            dbAdapter.Fill(dtGRNDetail);

            return dtGRNDetail;
        }


        #endregion

    }
}
