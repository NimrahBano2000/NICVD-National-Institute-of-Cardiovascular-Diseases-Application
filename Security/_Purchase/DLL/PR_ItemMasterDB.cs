using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using Security;
using Utilities;
using static Telerik.WinControls.UI.ValueMapper;

namespace Security
{
    public class PR_ItemMasterDB
    {
		#region  Attributes 

		
		#endregion

		#region  Constructors 

		public PR_ItemMasterDB()
		{

		}

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        //public void InsertPR_ItemMaster(PR_ItemMaster objPR_ItemMaster , DataTable ItemDetails)
        public bool InsertPR_ItemMaster(PR_ItemMaster objPR_ItemMaster, DataTable ItemDetails)
        {
            
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
				
				SqlCommand dbCom0 = new SqlCommand("usp_InsertPurchaseReqItemMaster", dbConn);
				dbCom0.CommandType = CommandType.StoredProcedure;

				/*Input Parameters*/
				dbCom0.Parameters.AddWithValue("@p_strPRINo", objPR_ItemMaster.PRINo);
				//dbCom0.Parameters.AddWithValue("@p_strItemReqNo", objPR_ItemMaster.ItemReqNo);
				dbCom0.Parameters.AddWithValue("@p_nPRPayCategory", objPR_ItemMaster.PRPayCategory);
                dbCom0.Parameters.AddWithValue("@SupplierID", objPR_ItemMaster.SupplierID);
                dbCom0.Parameters.AddWithValue("@Document", objPR_ItemMaster.DocumentNo);
                dbCom0.Parameters.AddWithValue("@DocumentDate", objPR_ItemMaster.DocumentDate);

				//dbCom0.Parameters.AddWithValue("@p_nCostCenterID", objPR_ItemMaster.CostCenterID);
				dbCom0.Parameters.AddWithValue("@p_strRemarks", objPR_ItemMaster.Remarks);
				dbCom0.Parameters.AddWithValue("@p_nCreatedBy", objPR_ItemMaster.CreatedBy);
				dbCom0.Parameters.AddWithValue("@p_strInsertedTerminal", objPR_ItemMaster.InsertedTerminal);
				dbCom0.Parameters.AddWithValue("@p_strInsertedTerminalIP", objPR_ItemMaster.InsertedTerminalIP);
				dbCom0.Parameters.AddWithValue("@p_bisActive", objPR_ItemMaster.IsActive);
				dbCom0.Parameters.AddWithValue("@p_nBranchID", objPR_ItemMaster.BranchID);

				dbConn.Open();
				dbCom0.ExecuteNonQuery();
				dbConn.Close();

				#region Code For Saving Requisition Detailed Items with Approval Cycle entries

				ApprovalCycle cycle = new ApprovalCycle();
				ApprovalCycleDB cycleDB = new ApprovalCycleDB();
				PR_ItemDetail requisition = new PR_ItemDetail();
				PR_ItemDetailDB requisitionDB = new PR_ItemDetailDB();
                ItemRequisitionDetailedDB reqDetailDB = new ItemRequisitionDetailedDB();

				cycle.DocumentNo = requisition.PRINo = objPR_ItemMaster.PRINo;

				foreach (DataRow row in ItemDetails.Rows)
                {
                    cycle.ItemGenericID = Convert.ToInt32(row[0]);
                    cycle.ItemID = requisition.ItemID =Convert.ToInt32(row[12]);
                    cycle.ReqNo= requisition.ReqNo = row[13].ToString();
                    requisition.RequiredQty = Convert.ToDecimal(row[5]);
					requisition.PRQty = Convert.ToDecimal(row[6]);
                    //requisition.RequiredDate = Convert.ToDateTime(row[4]);
                    cycle.PRBalance = requisition.RequiredQty - requisition.PRQty;
					requisition.Rate = Convert.ToDecimal(row[7]);
					requisition.PoRate = Convert.ToDecimal(row[9]);
                    requisitionDB.InsertPR_ItemDetail(requisition);
                   // requisitionDB.UpdateItemIDInReqNo(requisition.ReqNo,Convert.ToInt32(row[0]),cycle.ItemID );
                    reqDetailDB.UpdateItemRequisitionBalancePRQty(requisition.ReqNo,Convert.ToInt32(row[0]),requisition.PRQty);
                    cycleDB.UpdatePRBalanceQty(requisition.ReqNo,cycle.ItemGenericID,cycle.PRBalance);
					cycleDB.InsertPRApprovalCycle(cycle);
				}

				//Updating the flag that PR is created against that requisition
                //PRFlagRaised(objPR_ItemMaster.ItemReqNo);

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
        public string GenerateItemPRNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedItemPRNo", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["PRINo"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public string GetItemRateFromGRN(object itemid)
        {
            try
            {
                string result = String.Empty;
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GetItemRateFromGRN", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

				
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strItemID", itemid);

				
                /*Output Parameters*/     
                SqlParameter pItemRate = new SqlParameter();
                pItemRate.ParameterName = "@p_strItemRate";
                pItemRate.SqlDbType = SqlDbType.VarChar;
                pItemRate.Size = 50;
                pItemRate.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pItemRate);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                result =pItemRate.Value.ToString();
				result = result == String.Empty? "0": result;
                return result;
               
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "0";
            }
        }
		public PR_ItemMaster GetPR_ItemMaster(string pRINo)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetPurchaseReqItemMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strPRINo", pRINo);

            /*Output Parameters*/
            SqlParameter pId = new SqlParameter();
            pId.ParameterName = "@p_nId";
            pId.SqlDbType = SqlDbType.Int;
            pId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pId);

            //SqlParameter pItemReqNo = new SqlParameter();
            //pItemReqNo.ParameterName = "@p_strItemReqNo";
            //pItemReqNo.SqlDbType = SqlDbType.VarChar;
            //pItemReqNo.Size = 50;
            //pItemReqNo.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pItemReqNo);

			SqlParameter pPRPayCategory = new SqlParameter();
			pPRPayCategory.ParameterName = "@p_nPRPayCategory";
			pPRPayCategory.SqlDbType = SqlDbType.Int;
			pPRPayCategory.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPRPayCategory);

			SqlParameter pSupplierID = new SqlParameter();
			pSupplierID.ParameterName = "@SupplierID";
			pSupplierID.SqlDbType = SqlDbType.Int;
			pSupplierID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pSupplierID);

            SqlParameter pDocumentNo = new SqlParameter();
            pDocumentNo.ParameterName = "@DocumentNo";
            pDocumentNo.SqlDbType = SqlDbType.VarChar;
            pDocumentNo.Size = 50;
            pDocumentNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDocumentNo);

            SqlParameter pDocumentDate = new SqlParameter();
            pDocumentDate.ParameterName = "@DocumentDate";
            pDocumentDate.SqlDbType = SqlDbType.VarChar;
            pDocumentDate.Size = 50;
            pDocumentDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDocumentDate);

			SqlParameter pRemarks = new SqlParameter();
			pRemarks.ParameterName = "@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.NVarChar;
			pRemarks.Size = 200;
			pRemarks.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			SqlParameter pisActive = new SqlParameter();
			pisActive.ParameterName = "@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

            SqlParameter pisHODApproved = new SqlParameter();
            pisHODApproved.ParameterName = "@p_bisHODApproved";
            pisHODApproved.SqlDbType = SqlDbType.Bit;
            pisHODApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisHODApproved);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			PR_ItemMaster objPR_ItemMaster = new PR_ItemMaster();

			objPR_ItemMaster.PRPayCategory = Int32.Parse(pPRPayCategory.Value.ToString());
			objPR_ItemMaster.SupplierID = Int32.Parse(pSupplierID.Value.ToString());
            if (pDocumentDate.Value != DBNull.Value)
            {
                objPR_ItemMaster.DocumentDate = Convert.ToDateTime(pDocumentDate.Value.ToString());
            }
            else
            {
                objPR_ItemMaster.DocumentDate =  new DateTime(1980,1,1) ;
            }

            objPR_ItemMaster.DocumentNo = pDocumentNo.Value.ToString();
			objPR_ItemMaster.Remarks = pRemarks.Value.ToString();
			
			objPR_ItemMaster.IsActive = Boolean.Parse(pisActive.Value.ToString());
            objPR_ItemMaster.IsHODApproved = Boolean.Parse(pisHODApproved.Value.ToString());
			objPR_ItemMaster.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objPR_ItemMaster.Id = Int32.Parse(pId.Value.ToString()); 
			objPR_ItemMaster.PRINo = pRINo;
			//objPR_ItemMaster.ItemReqNo = pItemReqNo.Value.ToString();

			return objPR_ItemMaster;
		}

		public DataTable GetAllPR_ItemMaster(object cancel=null, object id=null, object pRINo=null, object pRPayCategory=null, object isHODApproved=null, object createdBy=null, object isActive=null, object branchID=null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPR_ItemMaster", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			
            if (cancel != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Cancel", cancel);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Cancel", System.DBNull.Value);
            }
            if (isHODApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@HODApproved", isHODApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@HODApproved", System.DBNull.Value);
            }
			if (pRINo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRINo", pRINo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRINo", System.DBNull.Value);
			}
			
			if (pRPayCategory != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRPayCategory", pRPayCategory);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRPayCategory", System.DBNull.Value);
			}
			
		
			if (createdBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
			}
		
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", System.DBNull.Value);
			}
			if (branchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtPR_ItemMaster = new DataTable("PR_ItemMaster");

			dbAdapter.Fill(dtPR_ItemMaster);

			return dtPR_ItemMaster;
		}

		public void PRFlagRaised(string documentno)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_PRisMadeAgainstItemReq", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strReqNo", documentno);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdatePR_ItemMaster(PR_ItemMaster objPR_ItemMaster)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdatePR_ItemMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objPR_ItemMaster.Id);
			dbCom.Parameters.AddWithValue("@p_strPRINo", objPR_ItemMaster.PRINo);
			//dbCom.Parameters.AddWithValue("@p_strItemReqNo", objPR_ItemMaster.ItemReqNo);
			dbCom.Parameters.AddWithValue("@p_nPRPayCategory", objPR_ItemMaster.PRPayCategory);
			//dbCom.Parameters.AddWithValue("@p_nCostCenterID", objPR_ItemMaster.CostCenterID);
			dbCom.Parameters.AddWithValue("@p_strRemarks", objPR_ItemMaster.Remarks);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objPR_ItemMaster.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objPR_ItemMaster.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objPR_ItemMaster.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objPR_ItemMaster.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objPR_ItemMaster.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objPR_ItemMaster.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objPR_ItemMaster.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objPR_ItemMaster.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bisActive", objPR_ItemMaster.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objPR_ItemMaster.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void ReturnRequisition_QuantityAgainstCancelledPR(ItemRequisitionDetailed requisitionDetailed)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_Req_QuantityAgainstCancelledPR", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@Reqno", requisitionDetailed.ReqNo);
            dbCom.Parameters.AddWithValue("@CancelledPRQty", requisitionDetailed.PRQty);
            dbCom.Parameters.AddWithValue("@GenericID", requisitionDetailed.ItemID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

		public void CancelPurchaseRequisition (PR_ItemMaster objPR_ItemMaster)
        {
            
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
				
				SqlCommand dbCom = new SqlCommand("usp_CancelPurchaseRequisition", dbConn);
				dbCom.CommandType = CommandType.StoredProcedure;

				/*Input Parameters*/
				dbCom.Parameters.AddWithValue("@PRIID", objPR_ItemMaster.Id);
                dbCom.Parameters.AddWithValue("@CancelRemarks", objPR_ItemMaster.CancellationReason);
                

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
				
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

        public void CancelPurchaseRequisitionApproval (PR_ItemMaster objPR_ItemMaster,DataTable ItemDetails)
        {
            
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
				
                SqlCommand dbCom = new SqlCommand("usp_CancelPurchaseRequisitionApproval", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@PRIID", objPR_ItemMaster.Id);
                dbCom.Parameters.AddWithValue("@ApprovalBy",  Security.Session.getObject(null).MasterUserCreation.UserID);
                dbCom.Parameters.AddWithValue("@ApprovalTerminal", Helper.Terminal);
                

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Saving Requisition Detailed Items with Approval Cycle entries

                ItemRequisitionDetailed requisition = new ItemRequisitionDetailed();
                
                foreach (DataRow row in ItemDetails.Rows)
                {
                 
                    requisition.ItemID =Convert.ToInt32(row[8]);
                    requisition.ReqNo = row[9].ToString();
                    requisition.PRQty = Convert.ToInt32(Convert.ToDouble(row[4]));
                    
                    ReturnRequisition_QuantityAgainstCancelledPR(requisition);
                    
                }

                //Updating the flag that PR is created against that requisition
                //PRFlagRaised(objPR_ItemMaster.ItemReqNo);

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

        public DataTable PRStatusReport(object DocNo = null, object From = null, object To = null, object createdBy = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRStatusReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (DocNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", DocNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", System.DBNull.Value);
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
            DataTable dtPR_ItemMaster = new DataTable("PR_ItemMaster");

            dbAdapter.Fill(dtPR_ItemMaster);

            return dtPR_ItemMaster;

        }

        public DataTable PRStatusReport(out string ReturnQuery,object DocNo = null, object From = null, object To = null, object createdBy = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRStatusReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (DocNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", DocNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@PRINO", System.DBNull.Value);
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
            DataTable dtPR_ItemMaster = new DataTable("PR_ItemMaster");

            dbAdapter.Fill(dtPR_ItemMaster);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPRStatusReport", dbAdapter));

            return dtPR_ItemMaster;

        }

        public DataTable PRRegReport(object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRRegisterReport", dbConn);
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

            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

        public DataTable PRRegReport(out string ReturnQuery, object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPRRegisterReport", dbConn);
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

            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPRRegisterReport", dbAdapter));

            return dtIDTRegReport;
        }

        public DataTable PendingPORegReport(object fromDate = null, object toDate = null, object supplierID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPendingPRRegisterReport", dbConn);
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

            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_supplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_supplierID", System.DBNull.Value);
            }

            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

        public DataTable PendingPORegReport(out string ReturnQuery, object fromDate = null, object toDate = null, object supplierID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptPendingPRRegisterReport", dbConn);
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

            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_supplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_supplierID", System.DBNull.Value);
            }

            DataTable dtIDTRegReport = new DataTable("IDTRegReport");

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptPendingPRRegisterReport", dbAdapter));

            dbAdapter.Fill(dtIDTRegReport);

            return dtIDTRegReport;
        }

        #endregion

    }
}
