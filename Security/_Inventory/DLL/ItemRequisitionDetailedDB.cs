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
    public class ItemRequisitionDetailedDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public ItemRequisitionDetailedDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertItemRequisitionDetailed(ItemRequisitionDetailed objItemRequisitionDetailed)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertItemRequisitionDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;

            
			/*Input Parameters*/
            dbCom.Parameters.AddWithValue("@ReqID", objItemRequisitionDetailed.ReqID);
            dbCom.Parameters.AddWithValue("@p_strReqNo", objItemRequisitionDetailed.ReqNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objItemRequisitionDetailed.ItemID);
			dbCom.Parameters.AddWithValue("@p_dRequiredQty", objItemRequisitionDetailed.RequiredQty);
            dbCom.Parameters.AddWithValue("@p_strRemarks", objItemRequisitionDetailed.Remarks);
			//dbCom.Parameters.AddWithValue("@p_dAuditQty", objItemRequisitionDetailed.AuditQty);
			//dbCom.Parameters.AddWithValue("@p_bisHODApproved", objItemRequisitionDetailed.IsHODApproved);
			//dbCom.Parameters.AddWithValue("@p_bisAuditApproved", objItemRequisitionDetailed.IsAuditApproved);
			//dbCom.Parameters.AddWithValue("@p_bisCOOApproved", objItemRequisitionDetailed.IsCOOApproved);
			//dbCom.Parameters.AddWithValue("@p_bisHODRejected", objItemRequisitionDetailed.IsHODRejected);
			//dbCom.Parameters.AddWithValue("@p_bisAuditRejected", objItemRequisitionDetailed.IsAuditRejected);
			//dbCom.Parameters.AddWithValue("@p_bIsCommitteeRejects", objItemRequisitionDetailed.IsCommitteeRejects);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objItemRequisitionDetailed.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objItemRequisitionDetailed.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objItemRequisitionDetailed.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objItemRequisitionDetailed.InsertedTerminalIP);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public ItemRequisitionDetailed GetItemRequisitionDetailed(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_GetItemRequisitionDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid", id);
			
			/*Output Parameters*/
            SqlParameter pRequisitionNo = new SqlParameter();
            pRequisitionNo.ParameterName = "@p_strReqNo";
            pRequisitionNo.SqlDbType = SqlDbType.VarChar;
            pRequisitionNo.Size = 50;
            pRequisitionNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRequisitionNo);

            SqlParameter pItemCode = new SqlParameter();
            pItemCode.ParameterName = "@p_strItemCode";
            pItemCode.SqlDbType = SqlDbType.Int;
            pItemCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pItemCode);

			SqlParameter pRequiredQty = new SqlParameter();
			pRequiredQty.ParameterName = "@p_dRequiredQty";
			pRequiredQty.SqlDbType = SqlDbType.Decimal;
			pRequiredQty.Precision = 24;
			pRequiredQty.Scale = 2;
			pRequiredQty.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRequiredQty);

			//SqlParameter pAuditQty = new SqlParameter();
			//pAuditQty.ParameterName = "@p_dAuditQty";
			//pAuditQty.SqlDbType = SqlDbType.Decimal;
			//pAuditQty.Precision = 24;
			//pAuditQty.Scale = 2;
			//pAuditQty.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pAuditQty);

			//SqlParameter pisHODApproved = new SqlParameter();
			//pisHODApproved.ParameterName = "@p_bisHODApproved";
			//pisHODApproved.SqlDbType = SqlDbType.Bit;
			//pisHODApproved.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pisHODApproved);

			//SqlParameter pisAuditApproved = new SqlParameter();
			//pisAuditApproved.ParameterName = "@p_bisAuditApproved";
			//pisAuditApproved.SqlDbType = SqlDbType.Bit;
			//pisAuditApproved.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pisAuditApproved);

			//SqlParameter pisCOOApproved = new SqlParameter();
			//pisCOOApproved.ParameterName = "@p_bisCOOApproved";
			//pisCOOApproved.SqlDbType = SqlDbType.Bit;
			//pisCOOApproved.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pisCOOApproved);

			//SqlParameter pisHODRejected = new SqlParameter();
			//pisHODRejected.ParameterName = "@p_bisHODRejected";
			//pisHODRejected.SqlDbType = SqlDbType.Bit;
			//pisHODRejected.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pisHODRejected);

			//SqlParameter pisAuditRejected = new SqlParameter();
			//pisAuditRejected.ParameterName = "@p_bisAuditRejected";
			//pisAuditRejected.SqlDbType = SqlDbType.Bit;
			//pisAuditRejected.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pisAuditRejected);

			//SqlParameter pIsCommitteeRejects = new SqlParameter();
			//pIsCommitteeRejects.ParameterName = "@p_bIsCommitteeRejects";
			//pIsCommitteeRejects.SqlDbType = SqlDbType.Bit;
			//pIsCommitteeRejects.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pIsCommitteeRejects);

			//SqlParameter pCreatedBy = new SqlParameter();
			//pCreatedBy.ParameterName = "@p_nCreatedBy";
			//pCreatedBy.SqlDbType = SqlDbType.Int;
			//pCreatedBy.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedBy);

			//SqlParameter pCreatedOn = new SqlParameter();
			//pCreatedOn.ParameterName = "@p_dtCreatedOn";
			//pCreatedOn.SqlDbType = SqlDbType.DateTime;
			//pCreatedOn.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedOn);

			//SqlParameter pInsertedTerminal = new SqlParameter();
			//pInsertedTerminal.ParameterName = "@p_strInsertedTerminal";
			//pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminal.Size = 50;
			//pInsertedTerminal.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminal);

			//SqlParameter pInsertedTerminalIP = new SqlParameter();
			//pInsertedTerminalIP.ParameterName = "@p_strInsertedTerminalIP";
			//pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminalIP.Size = 50;
			//pInsertedTerminalIP.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			ItemRequisitionDetailed objItemRequisitionDetailed = new ItemRequisitionDetailed();

			objItemRequisitionDetailed.RequiredQty = Decimal.Parse(pRequiredQty.Value.ToString());
			//objItemRequisitionDetailed.AuditQty = Decimal.Parse(pAuditQty.Value.ToString());
			//objItemRequisitionDetailed.IsHODApproved = Boolean.Parse(pisHODApproved.Value.ToString());
			//objItemRequisitionDetailed.IsAuditApproved = Boolean.Parse(pisAuditApproved.Value.ToString());
			//objItemRequisitionDetailed.IsCOOApproved = Boolean.Parse(pisCOOApproved.Value.ToString());
			//objItemRequisitionDetailed.IsHODRejected = Boolean.Parse(pisHODRejected.Value.ToString());
			//objItemRequisitionDetailed.IsAuditRejected = Boolean.Parse(pisAuditRejected.Value.ToString());
			//objItemRequisitionDetailed.IsCommitteeRejects = Boolean.Parse(pIsCommitteeRejects.Value.ToString());
			//objItemRequisitionDetailed.InsertedTerminal = pInsertedTerminal.Value.ToString();
   //         objItemRequisitionDetailed.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objItemRequisitionDetailed.ReqNo = pRequisitionNo.Value.ToString();
			objItemRequisitionDetailed.ItemID = Convert.ToInt32(pItemCode.Value.ToString());
			objItemRequisitionDetailed.Id = id;
			

			return objItemRequisitionDetailed;
		}

		public DataTable GetAllItemRequisitionDetailed(
            object reqNo=null,
            object storeID=null,
            object itemCode = null, object isreferStore = null, object isreferPurchase = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllItemRequisitionDetailed", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			
			if (reqNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", reqNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", System.DBNull.Value);
			}
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}
            if (isreferPurchase != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReferPurchase", isreferPurchase);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReferPurchase", System.DBNull.Value);
            }
            if (isreferStore != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReferStore", isreferStore);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReferStore", System.DBNull.Value);
            }
            if (storeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@storeID", storeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@storeID", System.DBNull.Value);
            }

			DataTable dtItemRequisitionDetailed = new DataTable("ItemRequisitionDetailed");
            dbAdapter.Fill(dtItemRequisitionDetailed);

			return dtItemRequisitionDetailed;
		}

        public DataTable GetItemRequisitionStatus(string reqNo, string genericID)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_ItemRequisitionStatus", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			dbAdapter.SelectCommand.Parameters.AddWithValue("@reqno", reqNo);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@GenericID", genericID);
			

			DataTable dtItemRequisitionDetailed = new DataTable("ItemRequisitionDetailed");
            dbAdapter.Fill(dtItemRequisitionDetailed);

			return dtItemRequisitionDetailed;
		}

        public void UpdateItemRequisitionBalanceQty(ItemRequisitionDetailed objItemRequisitionDetailed, decimal quantity)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionBalanceQty", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            //int previousQty = GetIssueQtyOfDepartment(objItemRequisitionDetailed.ItemID,objItemRequisitionDetailed.ReqNo);

			/*Input Parameters*/

			dbCom.Parameters.AddWithValue("@p_strReqNo", objItemRequisitionDetailed.ReqNo);
			dbCom.Parameters.AddWithValue("@p_strItemCode", objItemRequisitionDetailed.ItemID);
			dbCom.Parameters.AddWithValue("@Quantity", quantity );
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

       

        public void UpdateItemRequisitionBalancePRQty(string ReqNo, int genericID, decimal balance)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionBalancePRQty", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            /*Input Parameters*/
            int previousPRQty = GetPRQtyOfDepartment(genericID,ReqNo);
            dbCom.Parameters.AddWithValue("@p_strReqNo", ReqNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", genericID);
            dbCom.Parameters.AddWithValue("@BalanceQty", previousPRQty+balance);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateItemRequisitionDetailed(ItemRequisitionDetailed objItemRequisitionDetailed)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionDetailed", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nReqID", objItemRequisitionDetailed.ReqID);
			dbCom.Parameters.AddWithValue("@p_strReqNo", objItemRequisitionDetailed.ReqNo);
			dbCom.Parameters.AddWithValue("@p_nGenericID", objItemRequisitionDetailed.ItemID);
            dbCom.Parameters.AddWithValue("@p_strRemarks", objItemRequisitionDetailed.Remarks);
			dbCom.Parameters.AddWithValue("@p_dRequiredQty", objItemRequisitionDetailed.RequiredQty);
			//dbCom.Parameters.AddWithValue("@p_dAuditQty", objItemRequisitionDetailed.AuditQty);
			//dbCom.Parameters.AddWithValue("@p_bisHODApproved", objItemRequisitionDetailed.IsHODApproved);
			//dbCom.Parameters.AddWithValue("@p_bisAuditApproved", objItemRequisitionDetailed.IsAuditApproved);
			//dbCom.Parameters.AddWithValue("@p_bisCOOApproved", objItemRequisitionDetailed.IsCOOApproved);
			//dbCom.Parameters.AddWithValue("@p_bisHODRejected", objItemRequisitionDetailed.IsHODRejected);
			//dbCom.Parameters.AddWithValue("@p_bisAuditRejected", objItemRequisitionDetailed.IsAuditRejected);
			//dbCom.Parameters.AddWithValue("@p_bIsCommitteeRejects", objItemRequisitionDetailed.IsCommitteeRejects);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
        public DataTable GetGenericItemsAgainstRQItem(string itemcode)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGenericItemsAgainstRQItem", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemcode);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;

        }
        public DataTable GetItemRequisitionCreated(object reqNo=null, object ReqID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetItemRequisitionCreated", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@Reqno", reqNo ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ReqID", ReqID ?? System.DBNull.Value);
            
            var dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;

        }



        public int GetApprovalStepForReqFromPR(string reqNo, string itemID)
        {

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;

                SqlCommand dbCom = new SqlCommand("usp_GetApprovalStepForReqFromPR", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
            
                dbCom.Parameters.AddWithValue("@Reqno", reqNo);
                dbCom.Parameters.AddWithValue("@itemID", itemID);

                dbConn.Open();
                int returnValue = (dbCom.ExecuteScalar()==DBNull.Value)? 0 : Convert.ToInt32(dbCom.ExecuteScalar());
                dbConn.Close();

                return returnValue;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
            
        }

        public int GetIssueQtyOfDepartment(object genericID, object reqno)
        { 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_GetIssueQtyOfDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@GenericID", genericID);
            dbCom.Parameters.AddWithValue("@ReqNo", reqno);
            
            dbConn.Open();
            int balance = 0;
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

        public int GetPRQtyOfDepartment(object genericID, object reqno)
        { 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_GetPRQtyOfDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@GenericID", genericID);
            dbCom.Parameters.AddWithValue("@ReqNo", reqno);
            
            dbConn.Open();
            int balance = 0;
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

        public void CancelItemRequisitionDetailed(object reqDetailId, object approvalID, object cancellationReason)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_CancelItemRequisitionDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            
            dbCom.Parameters.AddWithValue("@ReqDetailID", reqDetailId);
            dbCom.Parameters.AddWithValue("@ApprovalCycleID", approvalID);
            dbCom.Parameters.AddWithValue("@CancellationReason", cancellationReason);
			

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
		#endregion

	}
}
