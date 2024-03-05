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
    public  class IDTDetailDB
    {
        #region  Methods 

		public void InsertMasterInternalDepartmentTransferDetailed(IDTDetail objMasterInternalDepartmentTransferDetailed)
		{ 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertMasterInternalDepartmentTransferDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nITDId",objMasterInternalDepartmentTransferDetailed.ITDId);
			dbCom.Parameters.AddWithValue("@p_nItemID",objMasterInternalDepartmentTransferDetailed.ItemID);
            //dbCom.Parameters.AddWithValue("@p_nItemID", objMasterInternalDepartmentTransferDetailed.ItemID);
            //dbCom.Parameters.AddWithValue("@p_nItemID", objMasterInternalDepartmentTransferDetailed.ItemID);
            dbCom.Parameters.AddWithValue("@p_nStockQty",objMasterInternalDepartmentTransferDetailed.StockQty);
			dbCom.Parameters.AddWithValue("@p_nTransferQty",objMasterInternalDepartmentTransferDetailed.TransferQty);
            dbCom.Parameters.AddWithValue("@StockTableID",objMasterInternalDepartmentTransferDetailed.StockTableID);

          
			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
	
		}


        public void NewInsertMasterInternalDepartmentTransferDetailed(IDTDetail objMasterInternalDepartmentTransferDetailed)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertMasterInternalDepartmentTransferDetailed_New", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nITDId", objMasterInternalDepartmentTransferDetailed.ITDId);
            dbCom.Parameters.AddWithValue("@p_nItemID", objMasterInternalDepartmentTransferDetailed.ItemID);
            dbCom.Parameters.AddWithValue("@batchNo", objMasterInternalDepartmentTransferDetailed.BatchNo);
            dbCom.Parameters.AddWithValue("@LotNo", objMasterInternalDepartmentTransferDetailed.LotNo);
            dbCom.Parameters.AddWithValue("@ExpiryDate", objMasterInternalDepartmentTransferDetailed.ExpiryDate);
            dbCom.Parameters.AddWithValue("@RetailPrice", objMasterInternalDepartmentTransferDetailed.RetailPrice);
            dbCom.Parameters.AddWithValue("@TradePrice", objMasterInternalDepartmentTransferDetailed.TradePrice);
            dbCom.Parameters.AddWithValue("@p_nStockQty", objMasterInternalDepartmentTransferDetailed.StockQty);
            dbCom.Parameters.AddWithValue("@p_nTransferQty", objMasterInternalDepartmentTransferDetailed.TransferQty);

            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterInternalDepartmentTransferDetailed.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterInternalDepartmentTransferDetailed.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterInternalDepartmentTransferDetailed.InsertedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterInternalDepartmentTransferDetailed.IsActive);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterInternalDepartmentTransferDetailed.BranchId);



            //dbCom.Parameters.AddWithValue("@StockTableID", objMasterInternalDepartmentTransferDetailed.StockTableID);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public IDTDetail GetMasterInternalDepartmentTransferDetailed(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMasterInternalDepartmentTransferDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);

            /*Output Parameters*/
			SqlParameter pITDId=new SqlParameter();
			pITDId.ParameterName="@p_nITDId";
			pITDId.SqlDbType = SqlDbType.Int;
			pITDId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pITDId);

			SqlParameter pItemID=new SqlParameter();
			pItemID.ParameterName="@p_nItemID";
			pItemID.SqlDbType = SqlDbType.Int;
			pItemID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pItemID);

			SqlParameter pStockQty=new SqlParameter();
			pStockQty.ParameterName="@p_nStockQty";
			pStockQty.SqlDbType = SqlDbType.Int;
			pStockQty.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pStockQty);

			SqlParameter pTransferQty=new SqlParameter();
			pTransferQty.ParameterName="@p_nTransferQty";
			pTransferQty.SqlDbType = SqlDbType.Int;
			pTransferQty.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTransferQty);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            IDTDetail objMasterInternalDepartmentTransferDetailed = new IDTDetail();

			objMasterInternalDepartmentTransferDetailed.ITDId = Int32.Parse(pITDId.Value.ToString());
			objMasterInternalDepartmentTransferDetailed.ItemID = Int32.Parse(pItemID.Value.ToString());
			objMasterInternalDepartmentTransferDetailed.StockQty = Int32.Parse(pStockQty.Value.ToString());
			objMasterInternalDepartmentTransferDetailed.TransferQty = Int32.Parse(pTransferQty.Value.ToString());
			objMasterInternalDepartmentTransferDetailed.Id = id;

			return objMasterInternalDepartmentTransferDetailed;
		}

		public DataTable GetAllMasterInternalDepartmentTransferDetailed(object id=null, object iTDId=null, object itemID=null)
		{ 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterInternalDepartmentTransferDetailed", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
			}
			if(iTDId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nITDId",iTDId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nITDId",System.DBNull.Value);
			}
			if(itemID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID",itemID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nItemID",System.DBNull.Value);
			}
			

			DataTable dtMasterInternalDepartmentTransferDetailed=new DataTable("MasterInternalDepartmentTransferDetailed");

			dbAdapter.Fill(dtMasterInternalDepartmentTransferDetailed);

			return dtMasterInternalDepartmentTransferDetailed;
		}

		public void DeleteMasterInternalDepartmentTransferDetailed(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteMasterInternalDepartmentTransferDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateMasterInternalDepartmentTransferDetailed(IDTDetail objMasterInternalDepartmentTransferDetailed)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMasterInternalDepartmentTransferDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objMasterInternalDepartmentTransferDetailed.Id);
			dbCom.Parameters.AddWithValue("@p_nITDId",objMasterInternalDepartmentTransferDetailed.ITDId);
			dbCom.Parameters.AddWithValue("@p_nItemID",objMasterInternalDepartmentTransferDetailed.ItemID);
			dbCom.Parameters.AddWithValue("@p_nStockQty",objMasterInternalDepartmentTransferDetailed.StockQty);
			dbCom.Parameters.AddWithValue("@p_nTransferQty",objMasterInternalDepartmentTransferDetailed.TransferQty);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

	#endregion 

    }
}
