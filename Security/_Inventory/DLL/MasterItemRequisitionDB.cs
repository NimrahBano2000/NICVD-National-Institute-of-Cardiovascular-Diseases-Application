using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Telerik.WinControls;
using Telerik.WinControls.Data;
using Utilities;

namespace Security
{
    public class MasterItemRequisitionDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MasterItemRequisitionDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterItemRequisition(MasterItemRequisition objMasterItemRequisition, DataTable ItemDetails)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertMasterItemRequisition", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                objMasterItemRequisition.ReqNo = GenerateItemRequisitionNo();
                
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strReqNo", objMasterItemRequisition.ReqNo);
                dbCom.Parameters.AddWithValue("@CostcenterID", objMasterItemRequisition.CostCenterID);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemRequisition.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemRequisition.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemRequisition.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemRequisition.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemRequisition.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemRequisition.BranchId);


                /*Output Parameters*/
                SqlParameter pid = new SqlParameter();
                pid.ParameterName = "@ReqID";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                
                objMasterItemRequisition.Id = Int32.Parse(pid.Value.ToString());

                #region Code For Saving Requisition Detailed Items with Approval Cycle entries

                ApprovalCycle cycle = new ApprovalCycle();
                ApprovalCycleDB cycleDB = new ApprovalCycleDB();
                ItemRequisitionDetailed requisition = new ItemRequisitionDetailed();
                ItemRequisitionDetailedDB requisitionDB = new ItemRequisitionDetailedDB();

                cycle.DocumentNo = requisition.ReqNo = objMasterItemRequisition.ReqNo;
                requisition.ReqID = objMasterItemRequisition.Id;

                foreach (DataRow row in ItemDetails.Rows)
                {
                    cycle.ItemGenericID = requisition.ItemID = Convert.ToInt32(row[3]);
                    requisition.RequiredQty = Convert.ToDecimal(row[7]);
                    requisition.Remarks = row[8].ToString();
                    requisitionDB.InsertItemRequisitionDetailed(requisition);
                    cycleDB.InsertApprovalCycle(cycle);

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

        public MasterItemRequisition GetMasterItemRequisition(String reqNo)
        {

                  if (Connection.HMSConnection.State == ConnectionState.Open)
                      Connection.HMSConnection.Close();
                  SqlConnection dbConn = Utilities.Connection.HMSConnection;
        	SqlCommand dbCom = new SqlCommand("usp_GetMasterItemRequisition", dbConn);
        	dbCom.CommandType = CommandType.StoredProcedure;


        	/*Input Parameters*/
        	dbCom.Parameters.AddWithValue("@p_strReqNo", reqNo);

        	/*Output Parameters*/
        	SqlParameter pid = new SqlParameter();
        	pid.ParameterName = "@p_nid";
        	pid.SqlDbType = SqlDbType.Int;
        	pid.Direction = ParameterDirection.Output;
        	dbCom.Parameters.Add(pid);

            SqlParameter pCostCenterID=new SqlParameter();
            pCostCenterID.ParameterName="@p_nCostCenterID";
            pCostCenterID.SqlDbType = SqlDbType.Int;
            pCostCenterID.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenterID);

        	SqlParameter pCreatedBy = new SqlParameter();
        	pCreatedBy.ParameterName = "@p_nCreatedBy";
        	pCreatedBy.SqlDbType = SqlDbType.Int;
        	pCreatedBy.Direction = ParameterDirection.Output;
        	dbCom.Parameters.Add(pCreatedBy);

        	SqlParameter pCreatedOn = new SqlParameter();
        	pCreatedOn.ParameterName = "@p_dtCreatedOn";
        	pCreatedOn.SqlDbType = SqlDbType.DateTime;
        	pCreatedOn.Direction = ParameterDirection.Output;
        	dbCom.Parameters.Add(pCreatedOn);
            

        	dbConn.Open();
        	dbCom.ExecuteNonQuery();
        	dbConn.Close();

        	MasterItemRequisition objMasterItemRequisition = new MasterItemRequisition();

        	objMasterItemRequisition.Id = Int32.Parse(pid.Value.ToString());
            objMasterItemRequisition.CostCenterID = Int32.Parse(pCostCenterID.Value.ToString());
        	objMasterItemRequisition.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
        	objMasterItemRequisition.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
        	
        	objMasterItemRequisition.ReqNo = reqNo;

        	return objMasterItemRequisition;
        }

        public string GenerateItemRequisitionNo()
        {
            try
            {
            
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedItemRequisitionNo", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                
                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["Reqno"].ToString();
                
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public bool IsPreviousReqITNPosted(int costcenter)
		{
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_IsPreviousReqITNPosted", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@CostCenter", costcenter);

                dbConn.Open();
                var Result = dbCom.ExecuteScalar();
                dbConn.Close();

                if (Result == null)
                {
                    return true;
                }
                else
                {
                    return Convert.ToBoolean(Result);
                }
                
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

		public void UpdateMasterItemRequisition(MasterItemRequisition objMasterItemRequisition)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterItemRequisition", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strReqNo", objMasterItemRequisition.ReqNo);
			//dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemRequisition.CreatedBy);
			//dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemRequisition.CreatedOn);
			//dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemRequisition.InsertedTerminal);
			//dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemRequisition.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterItemRequisition.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterItemRequisition.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterItemRequisition.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterItemRequisition.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemRequisition.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemRequisition.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}
        public DataTable GetAllRequisitionforHODs(int costcenterID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRequisitionItemForHODApproval", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }
        public DataTable GetRequisitionToRefer()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("GetRequisitionToRefer", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            //dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable GetRequisitionToReferByDepartments(int costcenterID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("GetRequisitionToReferByCostCenter", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", costcenterID);
            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable GetAllPendingRequisitionPerDepartment(int costcenterID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPendingRequisitionPerDepartment", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", costcenterID);
            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable CheckPreviousItemInRequestTunnel(int costcenterID, string genericID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_CheckPreviousItemInRequestTunnel", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", costcenterID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@GenericID", genericID);
            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable GetRequisitionToAuditApprove()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetRequisitionToAuditByCostCenter", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            //dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable GetRequisitionForCOOApproval()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetRequisitionForCOOApproval", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            //dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public DataTable ItemReqRegReport(object fromDate = null, object toDate = null, object reqNo = null,
            object genericID = null, object reqFrom = null, object IsReftoStore = null, object IsReftoPurchase = null, object Iscancel = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemReqRegisterReport", dbConn);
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
            if (reqNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", reqNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }
            if (reqFrom != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", reqFrom);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", System.DBNull.Value);
            }
            if (IsReftoPurchase != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoPurchase", IsReftoPurchase);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoPurchase", System.DBNull.Value);
            }
            if (IsReftoStore != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoStore", IsReftoStore);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoStore", System.DBNull.Value);
            }
            if (Iscancel != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_IsCancel", Iscancel);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_IsCancel", System.DBNull.Value);
            }

            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport; //usp_rptPendingItemReqReport
        }


        public DataTable ItemReqRegReport(out string ReturnQuery,object fromDate = null, object toDate = null, object reqNo = null,
            object genericID = null, object reqFrom = null, object IsReftoStore = null, object IsReftoPurchase = null, object Iscancel = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemReqRegisterReport", dbConn);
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
            if (reqNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", reqNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReqNo", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }
            if (reqFrom != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", reqFrom);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", System.DBNull.Value);
            }
            if (IsReftoPurchase != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoPurchase", IsReftoPurchase);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoPurchase", System.DBNull.Value);
            }
            if (IsReftoStore != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoStore", IsReftoStore);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_ReftoStore", System.DBNull.Value);
            }
            if (Iscancel != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_IsCancel", Iscancel);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@b_IsCancel", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptItemReqRegisterReport", dbAdapter));

            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport; //usp_rptPendingItemReqReport
        }

        public DataTable PendingItemReqReport(object fromDate = null, object toDate = null, object reqFrom = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPendingItemReqReport", dbConn);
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
            if (reqFrom != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", reqFrom);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", System.DBNull.Value);
            }

            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport; 
        }



        public DataTable PendingItemReqReport(out string ReturnQuery,object fromDate = null, object toDate = null, object reqFrom = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPendingItemReqReport", dbConn);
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
            if (reqFrom != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", reqFrom);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPendingItemReqReport", dbAdapter));

            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport;
        }
        public DataTable ItemReqStatusReport(object fromDate = null, object toDate = null, object reqFrom = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemReqStatusReport", dbConn);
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
            if (reqFrom != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", reqFrom);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReqFromDeptID", System.DBNull.Value);
            }

            DataTable dtITNRegReport = new DataTable("ITNRegReport");

            dbAdapter.Fill(dtITNRegReport);

            return dtITNRegReport;
        }


        public DataTable ItemForecastReport(object fromDate = null, object toDate = null, object storeID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemForecastingReport", dbConn);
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
            if (storeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nStoreID", storeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nStoreID", System.DBNull.Value);
            }
            DataTable dtItemForecastReport = new DataTable("ItemForecastReport");

            dbAdapter.Fill(dtItemForecastReport);

            return dtItemForecastReport;
        }


        public DataTable ItemForecastReport(out string ReturnQuery, object fromDate = null, object toDate = null, object storeID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemForecastingReport", dbConn);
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
            if (storeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nStoreID", storeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nStoreID", System.DBNull.Value);
            }
            DataTable dtItemForecastReport = new DataTable("ItemForecastReport");

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptItemForecastingReport", dbAdapter));

            dbAdapter.Fill(dtItemForecastReport);

            

            return dtItemForecastReport;
        }
        public DataTable ApprovedRequests(object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemRequestApproved", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtApprovedRequestsReport = new DataTable("ApprovedRequestsReport");

            dbAdapter.Fill(dtApprovedRequestsReport);

            return dtApprovedRequestsReport;
        }


        public DataTable ApprovedRequests(out string ReturnQuery, object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemRequestApproved", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtApprovedRequestsReport = new DataTable("ApprovedRequestsReport");

            dbAdapter.Fill(dtApprovedRequestsReport);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptItemRequestApproved ", dbAdapter));

            return dtApprovedRequestsReport;
        }
        public DataTable RejectedRequests(object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemRequestRejected", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtRejectedRequestsReport = new DataTable("RejectedRequestsReport");

            dbAdapter.Fill(dtRejectedRequestsReport);

            return dtRejectedRequestsReport;
        }


        public DataTable RejectedRequests(out string ReturnQuery, object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptItemRequestRejected", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtRejectedRequestsReport = new DataTable("RejectedRequestsReport");

            dbAdapter.Fill(dtRejectedRequestsReport);


            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptItemRequestRejected ", dbAdapter));

            return dtRejectedRequestsReport;
        }

        public DataTable ApprovedPR(object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRCommitteeApproved", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtApprovedPRReport = new DataTable("ApprovedPRReport");

            dbAdapter.Fill(dtApprovedPRReport);

            return dtApprovedPRReport;
        }

        public DataTable ApprovedPR(out string ReturnQuery, object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRCommitteeApproved", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPRCommitteeApproved", dbAdapter));

            DataTable dtApprovedPRReport = new DataTable("ApprovedPRReport");

            dbAdapter.Fill(dtApprovedPRReport);

            return dtApprovedPRReport;
        }

        public DataTable RejectedPR(object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRCommitteeRejected", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }
            DataTable dtRejectedPRReport = new DataTable("RejectedPRReport");

            dbAdapter.Fill(dtRejectedPRReport);

            return dtRejectedPRReport;
        }


        public DataTable RejectedPR(out string ReturnQuery, object fromDate = null, object toDate = null, object userID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRCommitteeRejected", dbConn);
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
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUserID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPRCommitteeRejected", dbAdapter));

            DataTable dtRejectedPRReport = new DataTable("RejectedPRReport");

            dbAdapter.Fill(dtRejectedPRReport);

            return dtRejectedPRReport;
        }

        #endregion

    }
}
