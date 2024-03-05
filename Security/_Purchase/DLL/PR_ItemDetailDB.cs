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
    public class PR_ItemDetailDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public PR_ItemDetailDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertPR_ItemDetail(PR_ItemDetail objPR_ItemDetail)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertPurchaseReqItemDetail", dbConn);
            
			dbCom.CommandType = CommandType.StoredProcedure;

			/*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strPRINo", objPR_ItemDetail.PRINo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objPR_ItemDetail.ItemID);
            dbCom.Parameters.AddWithValue("@p_dRequiredQty", objPR_ItemDetail.PRQty);
			//dbCom.Parameters.AddWithValue("@p_dtRequiredDate", objPR_ItemDetail.RequiredDate);
			dbCom.Parameters.AddWithValue("@p_dRate", objPR_ItemDetail.Rate);
			//dbCom.Parameters.AddWithValue("@p_dPoQty", objPR_ItemDetail.PoQty);
			dbCom.Parameters.AddWithValue("@p_dPoRate", objPR_ItemDetail.PoRate);
            dbCom.Parameters.AddWithValue("@ReqNo", objPR_ItemDetail.ReqNo);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			
			
		}

		public PR_ItemDetail GetPR_ItemDetail(Int32 id, String pRINo, int itemid)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetPurchaseReqItemDetail", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);
			dbCom.Parameters.AddWithValue("@p_strPRINo", pRINo);
			dbCom.Parameters.AddWithValue("@p_strItemCode", itemid);

			/*Output Parameters*/
			SqlParameter pRequiredQty = new SqlParameter();
			pRequiredQty.ParameterName = "@p_dRequiredQty";
			pRequiredQty.SqlDbType = SqlDbType.Decimal;
			pRequiredQty.Precision = 18;
			pRequiredQty.Scale = 2;
			pRequiredQty.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRequiredQty);

			SqlParameter pRequiredDate = new SqlParameter();
			pRequiredDate.ParameterName = "@p_dtRequiredDate";
			pRequiredDate.SqlDbType = SqlDbType.DateTime;
			pRequiredDate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRequiredDate);

			SqlParameter pRate = new SqlParameter();
			pRate.ParameterName = "@p_dRate";
			pRate.SqlDbType = SqlDbType.Decimal;
			pRate.Precision = 24;
			pRate.Scale = 4;
			pRate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRate);

			SqlParameter pPoQty = new SqlParameter();
			pPoQty.ParameterName = "@p_dPoQty";
			pPoQty.SqlDbType = SqlDbType.Decimal;
			pPoQty.Precision = 24;
			pPoQty.Scale = 2;
			pPoQty.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPoQty);

			SqlParameter pPoRate = new SqlParameter();
			pPoRate.ParameterName = "@p_dPoRate";
			pPoRate.SqlDbType = SqlDbType.Decimal;
			pPoRate.Precision = 24;
			pPoRate.Scale = 4;
			pPoRate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPoRate);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			PR_ItemDetail objPR_ItemDetail = new PR_ItemDetail();

			objPR_ItemDetail.RequiredQty = Decimal.Parse(pRequiredQty.Value.ToString());
			objPR_ItemDetail.RequiredDate = DateTime.Parse(pRequiredDate.Value.ToString());
			objPR_ItemDetail.Rate = Decimal.Parse(pRate.Value.ToString());
			objPR_ItemDetail.PoQty = Decimal.Parse(pPoQty.Value.ToString());
			objPR_ItemDetail.PoRate = Decimal.Parse(pPoRate.Value.ToString());
			objPR_ItemDetail.Id = id;
			objPR_ItemDetail.PRINo = pRINo;
			objPR_ItemDetail.ItemID = itemid;

			return objPR_ItemDetail;
		}

		public DataTable GetAllPR_ItemDetail(
            object id=null,
            object pRINo = null,
            object itemCode = null,
			object itemCategory = null,
			object requiredQty = null,
            object requiredDate = null,
            object rate = null,
            object poQty = null,
            object PHODApproves = null,
            object auditApproves = null,
            object auditRejects = null,
			object committeeApproves = null,
            object CFOApproved = null,
            object CFORejects = null,
			object EDApproves = null,
			object EDRejects = null,
			object poRate = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPurchaseReqItemDetail", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			if (pRINo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRINo", pRINo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRINo", System.DBNull.Value);
			}
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}
            if (itemCategory != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode", itemCategory);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode", System.DBNull.Value);
            }
			if (requiredQty != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dRequiredQty", requiredQty);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dRequiredQty", System.DBNull.Value);
			}
			if (requiredDate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtRequiredDate", requiredDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtRequiredDate", System.DBNull.Value);
			}
			if (rate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dRate", rate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dRate", System.DBNull.Value);
			}
			if (poQty != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dPoQty", poQty);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dPoQty", System.DBNull.Value);
			}
			if (poRate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dPoRate", poRate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dPoRate", System.DBNull.Value);
			}
            if (PHODApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PHODApprovesbit", PHODApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PHODApprovesbit", System.DBNull.Value);
            }
        
			if (auditApproves != null)
			{
			    dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproves", auditApproves);
			}
			else
			{
			    dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproves", System.DBNull.Value);
			}
            if (CFOApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CFOApproved", CFOApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CFOApproved", System.DBNull.Value);
            }
            if (CFORejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CFORejects", CFORejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CFORejects", System.DBNull.Value);
            }
			if (committeeApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", committeeApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", System.DBNull.Value);
            }
           
            if (EDApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDApproves", EDApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDApproves", System.DBNull.Value);
            }
            if (EDRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDRejects", EDRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDRejects", System.DBNull.Value);
            }
            if (auditRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditRejects", auditRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditRejects", System.DBNull.Value);
            }

            DataTable dtPR_ItemDetail = new DataTable("PR_ItemDetail");

			dbAdapter.Fill(dtPR_ItemDetail);

			return dtPR_ItemDetail;
		}

		public DataTable GetPurchaseReqItemDetailForCommittee(
			
			object itemCategory1 = null,
            object itemCategory2 = null,
            object itemCategory3 = null,
            object itemCategory4 = null,
            object committeeID = null,
			object auditApproves = null,
			object committeeApproves = null,
        object committeeRejects = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetPurchaseReqItemDetailForCommittee", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@committeeID", committeeID);

			if (itemCategory1 != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode1", itemCategory1);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode1", System.DBNull.Value);
			}

            if (itemCategory2.ToString() != "")
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode2", itemCategory2);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode2", System.DBNull.Value);
            }

            if (itemCategory3.ToString() != "")
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode3", itemCategory3);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode3", System.DBNull.Value);
            }

            if (itemCategory4.ToString() != "")
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode4", itemCategory4);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryCode4", System.DBNull.Value);
            }


            if (auditApproves != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproves", auditApproves);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@AuditApproves", System.DBNull.Value);
			}
			if (committeeApproves != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", committeeApproves);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", System.DBNull.Value);
			}
            if (committeeRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeRejects", committeeRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeRejects", System.DBNull.Value);
            }
			

			DataTable dtPR_ItemDetail = new DataTable("PR_ItemDetail");

			dbAdapter.Fill(dtPR_ItemDetail);

			return dtPR_ItemDetail;
		}

		public void DeletePR_ItemDetail(Int32 id, String pRINo, String itemCode)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeletePR_ItemDetail", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);
			dbCom.Parameters.AddWithValue("@p_strPRINo", pRINo);
			dbCom.Parameters.AddWithValue("@p_strItemCode", itemCode);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void UpdatePODetailInPR(PR_ItemDetail objPurchaseReqItemDetail)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdatePODetailInPR", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            
            dbCom.Parameters.AddWithValue("@p_strPRINo", objPurchaseReqItemDetail.PRINo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objPurchaseReqItemDetail.ItemID);
            dbCom.Parameters.AddWithValue("@p_dPoQty", objPurchaseReqItemDetail.PoQty);
            dbCom.Parameters.AddWithValue("@p_dPoRate", objPurchaseReqItemDetail.PoRate);
            dbCom.Parameters.AddWithValue("@p_strPONumber", objPurchaseReqItemDetail.PurchaseOrderNo);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateItemIDInReqNo(string ReqNo, int genericID,int itemID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePODetailInPR", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            
            dbCom.Parameters.AddWithValue("@p_strReqNo", ReqNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", genericID);
            dbCom.Parameters.AddWithValue("@ItemID", itemID);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable GetAuditPRViewForVerification(string PRINO, int itemid)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_AuditPRViewForVerification", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", PRINO);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemid);

            DataTable dtPR_ItemDetail = new DataTable("PR_ItemDetail");
			dbAdapter.Fill(dtPR_ItemDetail);
			
            return dtPR_ItemDetail;
        }

        public DataTable GetCommitteePRViewForVerification(string PRINO, int itemid)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_CommitteePRViewForVerification", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", PRINO);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", itemid);

            DataTable dtPR_ItemDetail = new DataTable("PR_ItemDetail");
            dbAdapter.Fill(dtPR_ItemDetail);
			
            return dtPR_ItemDetail;
        }

		#endregion

	}
}
