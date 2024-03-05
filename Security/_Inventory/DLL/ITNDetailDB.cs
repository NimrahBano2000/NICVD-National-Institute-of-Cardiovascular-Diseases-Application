using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class ITNDetailDB
    {
        #region  Constructors 

        public ITNDetailDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public void InsertItemTransferNoteDetailed(ITNDetail objItemTransferNoteDetailed)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertItemTransferNoteDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@ITNID", objItemTransferNoteDetailed.ITNId);
            dbCom.Parameters.AddWithValue("@p_strITNo", objItemTransferNoteDetailed.ITNo);
            dbCom.Parameters.AddWithValue("@GenericID", objItemTransferNoteDetailed.GenericID);
            dbCom.Parameters.AddWithValue("@StockID", objItemTransferNoteDetailed.StockTableId);
            dbCom.Parameters.AddWithValue("@ExpiryDate", objItemTransferNoteDetailed.ExpiryDate);
            dbCom.Parameters.AddWithValue("@RetailPrice", objItemTransferNoteDetailed.RetailPrice);
            dbCom.Parameters.AddWithValue("@TradePrice", objItemTransferNoteDetailed.TradePrice);

            dbCom.Parameters.AddWithValue("@p_strItemCode", objItemTransferNoteDetailed.ItemID);
            dbCom.Parameters.AddWithValue("@p_dQuantity", objItemTransferNoteDetailed.Quantity);
            dbCom.Parameters.AddWithValue("@p_dAvailableQty", objItemTransferNoteDetailed.AvailableQty);
            dbCom.Parameters.AddWithValue("@p_dIssueQty", objItemTransferNoteDetailed.IssueQty);
            dbCom.Parameters.AddWithValue("@p_dBalanceQty", objItemTransferNoteDetailed.BalanceQty);
            dbCom.Parameters.AddWithValue("@LotNo", objItemTransferNoteDetailed.LotNo);
            dbCom.Parameters.AddWithValue("@batchNo", objItemTransferNoteDetailed.BatchNo);



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public ITNDetail GetItemTransferNoteDetailed()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetItemTransferNoteDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;



            /*Output Parameters*/
            SqlParameter pId = new SqlParameter();
            pId.ParameterName = "@p_nId";
            pId.SqlDbType = SqlDbType.Int;
            pId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pId);

            SqlParameter pITNo = new SqlParameter();
            pITNo.ParameterName = "@p_strITNo";
            pITNo.SqlDbType = SqlDbType.VarChar;
            pITNo.Size = 25;
            pITNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pITNo);

            SqlParameter pItemCode = new SqlParameter();
            pItemCode.ParameterName = "@p_strItemCode";
            pItemCode.SqlDbType = SqlDbType.VarChar;
            pItemCode.Size = 25;
            pItemCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pItemCode);

            SqlParameter pQuantity = new SqlParameter();
            pQuantity.ParameterName = "@p_dQuantity";
            pQuantity.SqlDbType = SqlDbType.Decimal;
            pQuantity.Precision = 18;
            pQuantity.Scale = 3;
            pQuantity.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pQuantity);

            SqlParameter pAvailableQty = new SqlParameter();
            pAvailableQty.ParameterName = "@p_dAvailableQty";
            pAvailableQty.SqlDbType = SqlDbType.Decimal;
            pAvailableQty.Precision = 18;
            pAvailableQty.Scale = 3;
            pAvailableQty.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pAvailableQty);

            SqlParameter pIssueQty = new SqlParameter();
            pIssueQty.ParameterName = "@p_dIssueQty";
            pIssueQty.SqlDbType = SqlDbType.Decimal;
            pIssueQty.Precision = 18;
            pIssueQty.Scale = 3;
            pIssueQty.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIssueQty);

            SqlParameter pBalanceQty = new SqlParameter();
            pBalanceQty.ParameterName = "@p_dBalanceQty";
            pBalanceQty.SqlDbType = SqlDbType.Decimal;
            pBalanceQty.Precision = 18;
            pBalanceQty.Scale = 3;
            pBalanceQty.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBalanceQty);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            ITNDetail objItemTransferNoteDetailed = new ITNDetail();

            objItemTransferNoteDetailed.Id = Int32.Parse(pId.Value.ToString());
            objItemTransferNoteDetailed.ITNo = pITNo.Value.ToString();
            objItemTransferNoteDetailed.ItemID = Int32.Parse(pItemCode.Value.ToString());
            objItemTransferNoteDetailed.Quantity = Decimal.Parse(pQuantity.Value.ToString());
            objItemTransferNoteDetailed.AvailableQty = Decimal.Parse(pAvailableQty.Value.ToString());
            objItemTransferNoteDetailed.IssueQty = Decimal.Parse(pIssueQty.Value.ToString());
            objItemTransferNoteDetailed.BalanceQty = Decimal.Parse(pBalanceQty.Value.ToString());

            return objItemTransferNoteDetailed;
        }

        public DataTable GetAllItemTransferNoteDetailed(object id=null,object iTNo=null, object balanceQty=null, object stocktableID = null, object issueQty = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllItemTransferNoteDetailed", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            
             if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_ITNID", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_ITNID", System.DBNull.Value);
            }

            if (iTNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", iTNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", System.DBNull.Value);
            }
           
           
            if (balanceQty != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dBalanceQty", balanceQty);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dBalanceQty", System.DBNull.Value);
            }

            if (stocktableID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StockTableID", stocktableID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StockTableID", System.DBNull.Value);
            }

            if (issueQty != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AvailableQty", issueQty);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AvailableQty", System.DBNull.Value);
            }

            DataTable dtItemTransferNoteDetailed = new DataTable("ItemTransferNoteDetailed");

            dbAdapter.Fill(dtItemTransferNoteDetailed);

            return dtItemTransferNoteDetailed;
        }

        public DataTable GetAllItemTransferNoteDetailedforPosting(object id = null, object iTNo = null, object balanceQty = null, object stocktableID = null, object issueQty = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllItemTransferNoteDetailedforPosting", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_ITNID", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_ITNID", System.DBNull.Value);
            }

            if (iTNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", iTNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", System.DBNull.Value);
            }


            if (balanceQty != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dBalanceQty", balanceQty);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dBalanceQty", System.DBNull.Value);
            }

            if (stocktableID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StockTableID", stocktableID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StockTableID", System.DBNull.Value);
            }

            if (issueQty != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AvailableQty", issueQty);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@AvailableQty", System.DBNull.Value);
            }

            DataTable dtItemTransferNoteDetailed = new DataTable("ItemTransferNoteDetailed");

            dbAdapter.Fill(dtItemTransferNoteDetailed);

            return dtItemTransferNoteDetailed;
        }

        public DataTable GetAllITNDetailedForReversal(string iTNo)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllItemTransferNotForReversal", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strITNo", iTNo);
            

            DataTable dtItemTransferNoteDetailed = new DataTable("ItemTransferNoteDetailed");
            dbAdapter.Fill(dtItemTransferNoteDetailed);
            return dtItemTransferNoteDetailed;
        }

        public void UpdateItemTransferNoteDetailed(ITNDetail objItemTransferNoteDetailed)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateItemTransferNoteDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nId", objItemTransferNoteDetailed.Id);
            //dbCom.Parameters.AddWithValue("@p_strITNo", objItemTransferNoteDetailed.ITNo);
            //dbCom.Parameters.AddWithValue("@p_strItemCode", objItemTransferNoteDetailed.ItemID);
            //dbCom.Parameters.AddWithValue("@p_dQuantity", objItemTransferNoteDetailed.Quantity);
            dbCom.Parameters.AddWithValue("@p_dAvailableQty", objItemTransferNoteDetailed.AvailableQty);
            dbCom.Parameters.AddWithValue("@p_dIssueQty", objItemTransferNoteDetailed.IssueQty);
            dbCom.Parameters.AddWithValue("@p_dBalanceQty", objItemTransferNoteDetailed.BalanceQty);
            
            dbCom.Parameters.AddWithValue("@QtyUpdatedBy", objItemTransferNoteDetailed.QtyUpdatedBy);
            dbCom.Parameters.AddWithValue("@QtyUpdatedTerminal", objItemTransferNoteDetailed.QtyUpdatedTerminal);
            dbCom.Parameters.AddWithValue("@QtyUpdatedTerminalIP", objItemTransferNoteDetailed.QtyUpdatedTerminalIP);

            
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            //
            // #region Code For Adding ITN Detail and Stock Table Entries
            // ITNDetail detailITN = new ITNDetail();
            // ITNDetailDB detailITNDb = new ITNDetailDB();
            // detailITN.ITNId = itnID;
            // detailITN.ITNo = itno;
            //
            //
            // foreach (DataRow row in dt.Rows)
            // {
            //     int columnSum = dt.AsEnumerable()
            //         .Where(rowValue => Convert.ToInt32(rowValue["column0"]) == Convert.ToInt32(row["column0"]))
            //
            //         .Sum(rowValue => Convert.ToInt32(rowValue["column7"]));
            //
            //     detailITN.ItemID =Convert.ToInt32(row[5]);
            //     detailITN.Quantity = Convert.ToDecimal(row[6]);
            //     detailITN.GenericID = Convert.ToInt32(row[0]);
            //     detailITN.IssueQty = Convert.ToDecimal(row[8]);
            //     
            // }
        }

        #endregion

    }
}
