using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utilities;

namespace Security
{
    public class ApprovalCycleDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public ApprovalCycleDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertWorkOrderApproveCycle(ApprovalCycle objApprovalCycle,WorkOrder work)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom1 = new SqlCommand("usp_InsertWorkOrderRequest", dbConn);
                dbCom1.CommandType = CommandType.StoredProcedure;
                

                //*Input Parameters*/
                dbCom1.Parameters.AddWithValue("@p_strWorkOrderNo", work.WorkOrderNo);
                dbCom1.Parameters.AddWithValue("@p_nWorkOrderTypeID", work.WorkOrderTypeID);
                dbCom1.Parameters.AddWithValue("@p_strWorkScope", work.WorkScope);
                dbCom1.Parameters.AddWithValue("@p_nCreatedBy", Session.getObject(null).MasterUserCreation.UserID);
                dbCom1.Parameters.AddWithValue("@p_dtCreatedOn", DateTime.Now);
                dbCom1.Parameters.AddWithValue("@p_strInsertedTerminal", Helper.Terminal);
                dbCom1.Parameters.AddWithValue("@p_strInsertedTerminalIP", Helper.TerminalIP);
                dbCom1.Parameters.AddWithValue("@p_bIsActive", objApprovalCycle.IsActive);
                dbCom1.Parameters.AddWithValue("@p_nBranchId", Session.getObject(null).MasterUserCreation.BranchID);
                
                dbConn.Open();
                dbCom1.ExecuteNonQuery();
                dbConn.Close();

                #region

                InsertApprovalCycle(objApprovalCycle);
                #endregion
                //The Transaction will be completed      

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
        

		public void InsertApprovalCycle(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertApprovalCycle", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            dbCom.Parameters.AddWithValue("@GenericID", objApprovalCycle.ItemGenericID);
            dbCom.Parameters.AddWithValue("@p_bisActive", objApprovalCycle.IsActive);
            dbCom.Parameters.AddWithValue("@p_nBranchID", objApprovalCycle.BranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void InsertPRApprovalCycle(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertPRApprovalCycle", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            dbCom.Parameters.AddWithValue("@ReqNo", objApprovalCycle.ReqNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            dbCom.Parameters.AddWithValue("@GenericID", objApprovalCycle.ItemGenericID);
            dbCom.Parameters.AddWithValue("@p_bisActive", objApprovalCycle.IsActive);
            dbCom.Parameters.AddWithValue("@p_nBranchID", objApprovalCycle.BranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
		
        public bool UpdateReferToPurchaseOrStore(ApprovalCycle objApprovalCycle, MasterUserCreation user)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_UpdateReferToStoreOrPurchase", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/

                dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
                //dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
                dbCom.Parameters.AddWithValue("@GenericID", objApprovalCycle.ItemGenericID);
                dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
                dbCom.Parameters.AddWithValue("@ReferToStore", objApprovalCycle.IsReferedToStore);
                dbCom.Parameters.AddWithValue("@referToPurchase", objApprovalCycle.IsReferedToPurchase);
                dbCom.Parameters.AddWithValue("@ReferredBy", user.UserID);
                dbCom.Parameters.AddWithValue("@ReferTerminal", user.Terminal);
                dbCom.Parameters.AddWithValue("@ReferTerminalIP", user.TerminalIP);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }

        }

        public void AddLogToReferItemTable(ApprovalCycle cycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertIntoReferStoreLog", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@GenericID", cycle.ItemGenericID);
            dbCom.Parameters.AddWithValue("@Quantity", cycle.HODQty);
            dbCom.Parameters.AddWithValue("@ReqNo", cycle.DocumentNo);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void UpdatePRBalanceQty(string reqNo,int GenericID, decimal PRBalance)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePRBalanceQty", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
           
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strItemCode", GenericID);
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", reqNo);
            dbCom.Parameters.AddWithValue("@PRQty", PRBalance);
            
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        
        public ApprovalCycle GetApprovalCycle(object id = null,object documentNo = null, object itemcode = null, object genericID = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetApprovalCycle", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			
            if (itemcode != null)
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", itemcode);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
            if (genericID != null)
            {
                dbCom.Parameters.AddWithValue("@GenericID", genericID);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@GenericID", System.DBNull.Value);
            }
            if (documentNo != null)
            {
                dbCom.Parameters.AddWithValue("@p_strDocumentNo", documentNo);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strDocumentNo", System.DBNull.Value);
            }
			if (id != null)
            {
                dbCom.Parameters.AddWithValue("@id", id);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@id", System.DBNull.Value);
            }


			SqlParameter pisHODApproved = new SqlParameter();
			pisHODApproved.ParameterName = "@p_bisHODApproved";
			pisHODApproved.SqlDbType = SqlDbType.Bit;
			pisHODApproved.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisHODApproved);

			SqlParameter pisHODRejected = new SqlParameter();
			pisHODRejected.ParameterName = "@p_bisHODRejected";
			pisHODRejected.SqlDbType = SqlDbType.Bit;
			pisHODRejected.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisHODRejected);

            SqlParameter pdocumentCode = new SqlParameter();
            pdocumentCode.ParameterName = "@p_strDocumentNoOut";	
            pdocumentCode.SqlDbType = SqlDbType.VarChar;
            pdocumentCode.Size = 50;
            pdocumentCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pdocumentCode);

            SqlParameter pItemCode = new SqlParameter();
            pItemCode.ParameterName = "@p_strItemCodeOut";
            pItemCode.SqlDbType = SqlDbType.Int;
            pItemCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pItemCode);

            SqlParameter pGenericID = new SqlParameter();
            pGenericID.ParameterName = "@GenericIDOUT";
            pGenericID.SqlDbType = SqlDbType.Int;
            pGenericID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGenericID);

            SqlParameter pHODTerminal = new SqlParameter();
			pHODTerminal.ParameterName = "@p_strHODTerminal";
			pHODTerminal.SqlDbType = SqlDbType.VarChar;
			pHODTerminal.Size = 50;
			pHODTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pHODTerminal);

			SqlParameter pHODTerminalIP = new SqlParameter();
			pHODTerminalIP.ParameterName = "@p_strHODTerminalIP";
			pHODTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pHODTerminalIP.Size = 50;
			pHODTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pHODTerminalIP);

			SqlParameter pHODApprovalBy = new SqlParameter();
			pHODApprovalBy.ParameterName = "@p_nHODApprovalBy";
			pHODApprovalBy.SqlDbType = SqlDbType.Int;
			pHODApprovalBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pHODApprovalBy);

            SqlParameter pIDOUT= new SqlParameter();
            pIDOUT.ParameterName = "@idOut";
            pIDOUT.SqlDbType = SqlDbType.Int;
            pIDOUT.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIDOUT);

			SqlParameter pisAuditApproved = new SqlParameter();
			pisAuditApproved.ParameterName = "@p_bisAuditApproved";
			pisAuditApproved.SqlDbType = SqlDbType.Bit;
			pisAuditApproved.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisAuditApproved);

			SqlParameter pisAuditRejected = new SqlParameter();
			pisAuditRejected.ParameterName = "@p_bisAuditRejected";
			pisAuditRejected.SqlDbType = SqlDbType.Bit;
			pisAuditRejected.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisAuditRejected);

			SqlParameter pAuditTerminal = new SqlParameter();
			pAuditTerminal.ParameterName = "@p_strAuditTerminal";
			pAuditTerminal.SqlDbType = SqlDbType.VarChar;
			pAuditTerminal.Size = 50;
			pAuditTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAuditTerminal);

			SqlParameter pAuditTerminalIP = new SqlParameter();
			pAuditTerminalIP.ParameterName = "@p_strAuditTerminalIP";
			pAuditTerminalIP.SqlDbType = SqlDbType.VarChar;
			pAuditTerminalIP.Size = 50;
			pAuditTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAuditTerminalIP);

			SqlParameter pAuditedBy = new SqlParameter();
			pAuditedBy.ParameterName = "@p_nAuditedBy";
			pAuditedBy.SqlDbType = SqlDbType.Int;
			pAuditedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAuditedBy);

            SqlParameter pisCOOApproved = new SqlParameter();
            pisCOOApproved.ParameterName = "@p_bisCOOApproved";
            pisCOOApproved.SqlDbType = SqlDbType.Bit;
            pisCOOApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisCOOApproved);

            SqlParameter pIsCommitteeRejects = new SqlParameter();
            pIsCommitteeRejects.ParameterName = "@p_bisCOORejected";
            pIsCommitteeRejects.SqlDbType = SqlDbType.Bit;
            pIsCommitteeRejects.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsCommitteeRejects);

            
            SqlParameter pIsCFOApprove = new SqlParameter();
            pIsCFOApprove.ParameterName = "@p_bisCFOApproved";
            pIsCFOApprove.SqlDbType = SqlDbType.Bit;
            pIsCFOApprove.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsCFOApprove);

            
            SqlParameter pIsCFORejects = new SqlParameter();
            pIsCFORejects.ParameterName = "@p_bisCFORejected";
            pIsCFORejects.SqlDbType = SqlDbType.Bit;
            pIsCFORejects.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsCFORejects);

            
            SqlParameter pIsEDApproves = new SqlParameter();
            pIsEDApproves.ParameterName = "@p_bisEDApproved";
            pIsEDApproves.SqlDbType = SqlDbType.Bit;
            pIsEDApproves.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsEDApproves);

            
            SqlParameter pIsEDRejects = new SqlParameter();
            pIsEDRejects.ParameterName = "@p_bisEDRejected";
            pIsEDRejects.SqlDbType = SqlDbType.Bit;
            pIsEDRejects.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsEDRejects);




            //SqlParameter pHODStatusUpdateOn = new SqlParameter();
            //pHODStatusUpdateOn.ParameterName = "@p_dtHODStatusUpdateOn";
            //pHODStatusUpdateOn.SqlDbType = SqlDbType.DateTime;
            //pHODStatusUpdateOn.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pHODStatusUpdateOn);

            //SqlParameter pAuditStatusUpdateOn = new SqlParameter();
            //pAuditStatusUpdateOn.ParameterName = "@p_dtAuditStatusUpdateOn";
            //pAuditStatusUpdateOn.SqlDbType = SqlDbType.DateTime;
            //pAuditStatusUpdateOn.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pAuditStatusUpdateOn);

            //SqlParameter pCOOStatusUpdateOn = new SqlParameter();
            //pCOOStatusUpdateOn.ParameterName = "@p_dtCOOStatusUpdateOn";
            //pCOOStatusUpdateOn.SqlDbType = SqlDbType.DateTime;
            //pCOOStatusUpdateOn.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pCOOStatusUpdateOn);

            SqlParameter pReferedDeptApproves = new SqlParameter();
            pReferedDeptApproves.ParameterName = "@ReferedDeptApproves";
            pReferedDeptApproves.SqlDbType = SqlDbType.Bit;
            pReferedDeptApproves.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pReferedDeptApproves);

            SqlParameter pReferedDeptRejects = new SqlParameter();
            pReferedDeptRejects.ParameterName = "@ReferedDeptRejects";
            pReferedDeptRejects.SqlDbType = SqlDbType.Bit;
            pReferedDeptRejects.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReferedDeptRejects);

            SqlParameter pisReferedToDept = new SqlParameter();
            pisReferedToDept.ParameterName = "@p_bisReferedToDept";
            pisReferedToDept.SqlDbType = SqlDbType.Bit;
            pisReferedToDept.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisReferedToDept);

			SqlParameter pDeptComment = new SqlParameter();
			pDeptComment.ParameterName = "@p_strDeptComment";
			pDeptComment.SqlDbType = SqlDbType.NVarChar;
			pDeptComment.Size = 500;
			pDeptComment.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDeptComment);

			SqlParameter pisActive = new SqlParameter();
			pisActive.ParameterName = "@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			ApprovalCycle objApprovalCycle = new ApprovalCycle();

           
			if (documentNo != null)
            {
				objApprovalCycle.DocumentNo = documentNo.ToString();
			}
            else
            {
                objApprovalCycle.DocumentNo = pdocumentCode.Value.ToString();
			}

			if (itemcode != null)
            {
				objApprovalCycle.ItemID = Convert.ToInt32(itemcode.ToString());
			}
            else
            {
                objApprovalCycle.ItemID = 0;
			}
            if (id != null)
            {
                objApprovalCycle.Id = Int32.Parse(pIDOUT.Value.ToString());
            }
            else
            {
                objApprovalCycle.ItemID = Int32.Parse(pItemCode.Value.ToString());
            }
            if (genericID != null)
            {
                objApprovalCycle.ItemGenericID = Int32.Parse(pGenericID.Value.ToString());
            }
            else
            {
                objApprovalCycle.ItemGenericID = 0;
            }

            objApprovalCycle.IsPHODApproves = Boolean.Parse(pisHODApproved.Value.ToString());
			objApprovalCycle.IsPHODRejects = Boolean.Parse(pisHODRejected.Value.ToString());
			objApprovalCycle.PHODTerminal = pHODTerminal.Value.ToString();
			objApprovalCycle.PHODTerminalIP = pHODTerminalIP.Value.ToString();
            if (pHODApprovalBy.Value.ToString() == string.Empty)
            {
                objApprovalCycle.PHODApproveBy = 0;
            }
            else
            {
                objApprovalCycle.PHODApproveBy = Int32.Parse(pHODApprovalBy.Value.ToString());
            }
			
			objApprovalCycle.IsAuditApproved = Boolean.Parse(pisAuditApproved.Value.ToString());
			objApprovalCycle.IsAuditRejected = Boolean.Parse(pisAuditRejected.Value.ToString());
			objApprovalCycle.AuditTerminal = pAuditTerminal.Value.ToString();
			objApprovalCycle.AuditTerminalIP = pAuditTerminalIP.Value.ToString();
			objApprovalCycle.AuditedBy = Int32.Parse(pAuditedBy.Value.ToString());
            objApprovalCycle.ReferDeptApproves = Boolean.Parse(pReferedDeptApproves.Value.ToString());
			objApprovalCycle.ReferDeptRejects = Boolean.Parse(pReferedDeptRejects.Value.ToString());
            objApprovalCycle.IsCommitteeApproves = Boolean.Parse(pisCOOApproved.Value.ToString());
            objApprovalCycle.IsCommitteeRejects = Boolean.Parse(pIsCommitteeRejects.Value.ToString());

            objApprovalCycle.IsCFOApproves = Boolean.Parse(pIsCFOApprove.Value.ToString());
            objApprovalCycle.IsCFORejects = Boolean.Parse(pIsCFORejects.Value.ToString());
            objApprovalCycle.IsEDApproves = Boolean.Parse(pIsEDApproves.Value.ToString());
            objApprovalCycle.IsEDRejects = Boolean.Parse(pIsEDRejects.Value.ToString());

            //objApprovalCycle.HODStatusUpdateOn = DateTime.Parse(pHODStatusUpdateOn.Value.ToString());
            //objApprovalCycle.AuditStatusUpdateOn = DateTime.Parse(pAuditStatusUpdateOn.Value.ToString());
            //objApprovalCycle.COOStatusUpdateOn = DateTime.Parse(pCOOStatusUpdateOn.Value.ToString());
            objApprovalCycle.IsReferedToDept = Boolean.Parse(pisReferedToDept.Value.ToString());
			objApprovalCycle.DeptComment = pDeptComment.Value.ToString();
			objApprovalCycle.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objApprovalCycle.BranchID = Int32.Parse(pBranchID.Value.ToString());
			

			return objApprovalCycle;
		}

		public DataTable GetAllApprovalCycle(
            object documentNo = null,
            object itemCode = null,
            object isHODApproved = null,
            object isHODRejected = null,
            object isAuditApproved = null,
            object isAuditRejected = null,
            object isCOOApproved = null,
            object IsCommitteeRejects = null,
            object isReferedToDept = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllApprovalCycle", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			
			if (documentNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDocumentNo", documentNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDocumentNo", System.DBNull.Value);
			}
			if (itemCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", itemCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
			}
			if (isHODApproved != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisHODApproved", isHODApproved);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisHODApproved", System.DBNull.Value);
			}
			if (isHODRejected != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisHODRejected", isHODRejected);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisHODRejected", System.DBNull.Value);
			}
			
			if (isAuditApproved != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisAuditApproved", isAuditApproved);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisAuditApproved", System.DBNull.Value);
			}
			if (isAuditRejected != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisAuditRejected", isAuditRejected);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisAuditRejected", System.DBNull.Value);
			}
			
			if (isCOOApproved != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCOOApproved", isCOOApproved);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisCOOApproved", System.DBNull.Value);
			}
			if (IsCommitteeRejects != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCommitteeRejects", IsCommitteeRejects);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCommitteeRejects", System.DBNull.Value);
			}
			
			if (isReferedToDept != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisReferedToDept", isReferedToDept);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisReferedToDept", System.DBNull.Value);
			}
			

			DataTable dtApprovalCycle = new DataTable("ApprovalCycle");

			dbAdapter.Fill(dtApprovalCycle);

			return dtApprovalCycle;
		}

		public void ApprovalByHOD(ApprovalCycle objApprovalCycle)
		{
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_ApprovalByHOD", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                ItemRequisitionDetailed item = new ItemRequisitionDetailed();
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
                item.ReqNo = objApprovalCycle.DocumentNo;
                dbCom.Parameters.AddWithValue("@p_nIGenericID", objApprovalCycle.ItemGenericID);
                item.ItemID = objApprovalCycle.ItemGenericID;
                dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
			
                dbCom.Parameters.AddWithValue("@HODQty", objApprovalCycle.HODQty);
                item.RequiredQty = objApprovalCycle.HODQty;
                dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
                dbCom.Parameters.AddWithValue("@p_nHODApprovalBy", Security.Session.getObject(null).MasterUserCreation.UserID);
                dbCom.Parameters.AddWithValue("@p_bisHODApproved", objApprovalCycle.IsHODApproved);
                dbCom.Parameters.AddWithValue("@p_bisHODRejected", objApprovalCycle.IsHODRejected);
                dbCom.Parameters.AddWithValue("@p_strHODTerminal", Helper.Terminal);
                dbCom.Parameters.AddWithValue("@p_strHODTerminalIP", Helper.TerminalIP);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            
               // new ItemRequisitionDetailedDB().UpdateItemRequisitionBalancePRQty(item);
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
            
        }

        public void ApprovalByPHOD(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByPHOD", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            if (objApprovalCycle.ItemID != 0)
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
            dbCom.Parameters.AddWithValue("@p_nHODApprovalBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@p_bisHODApproved", objApprovalCycle.IsPHODApproves);
            dbCom.Parameters.AddWithValue("@p_bisHODRejected", objApprovalCycle.IsPHODRejects);
            dbCom.Parameters.AddWithValue("@p_strHODTerminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@p_strHODTerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

		public void ApprovalByAudit(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByAudit", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            if (objApprovalCycle.ItemID != 0)
			{
                dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value); 

			}
            dbCom.Parameters.AddWithValue("@p_nAuditedBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@AuditQty", objApprovalCycle.AuditQty);
            dbCom.Parameters.AddWithValue("@AuditRemarks", objApprovalCycle.AuditRemarks);
			dbCom.Parameters.AddWithValue("@p_bisAuditApproved", objApprovalCycle.IsAuditApproved);
            dbCom.Parameters.AddWithValue("@p_bisAuditRejected", objApprovalCycle.IsAuditRejected);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }

        public void ApprovalByAuditWOR(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByAuditWOR", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
         
            dbCom.Parameters.AddWithValue("@p_nAuditedBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            
            dbCom.Parameters.AddWithValue("@p_bisAuditApproved", objApprovalCycle.IsAuditApproved);
            dbCom.Parameters.AddWithValue("@p_bisAuditRejected", objApprovalCycle.IsAuditRejected);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void ReferToDepartment(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ReferToDeptByAudit", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            if (objApprovalCycle.ItemID != 0)
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
            dbCom.Parameters.AddWithValue("@p_bisReferedToDept", objApprovalCycle.IsReferedToDept);
            dbCom.Parameters.AddWithValue("@ReferedToDeptID", objApprovalCycle.ReferDeptID);

			dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }

        public void ApprovalByPurchaseCommittee(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByPurchaseCommittee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            
            dbCom.Parameters.AddWithValue("@approvedBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@p_bisCommitteeApproved", objApprovalCycle.IsCommitteeApproves);
            dbCom.Parameters.AddWithValue("@p_bIsCommitteeRejects", objApprovalCycle.IsCommitteeRejects);
            if (objApprovalCycle.IsCommitteeApproves)
            {
                dbCom.Parameters.AddWithValue("@step", 10);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@step", 11);
            }
            dbCom.Parameters.AddWithValue("@TerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@Terminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@ID", objApprovalCycle.Id);



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void ApprovalByED(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByED", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.Parameters.AddWithValue("@approvedBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@p_bisEDApproved", objApprovalCycle.IsEDApproves);
            dbCom.Parameters.AddWithValue("@p_bisEDRejected", objApprovalCycle.IsEDRejects);
            dbCom.Parameters.AddWithValue("@TerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@Terminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@ID", objApprovalCycle.Id);

            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void ApprovalByCFO(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByCFO", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
            dbCom.Parameters.AddWithValue("@approvedBy", Security.Session.getObject(null).MasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@p_bisCOOApproved", objApprovalCycle.IsCFOApproves);
            dbCom.Parameters.AddWithValue("@p_bisCOORejected", objApprovalCycle.IsCFORejects);
            dbCom.Parameters.AddWithValue("@TerminalIP", Helper.TerminalIP);
            dbCom.Parameters.AddWithValue("@Terminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@ID", objApprovalCycle.Id);



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        public void WorkOrderApprovalByReferDepartment(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_WorkOrderApprovalByReferDept", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@approvalID", objApprovalCycle.Id);
            //dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
            dbCom.Parameters.AddWithValue("@Remarks", objApprovalCycle.DeptComment);
            dbCom.Parameters.AddWithValue("@Approves", objApprovalCycle.ReferDeptApproves);
            dbCom.Parameters.AddWithValue("@Rejects", objApprovalCycle.ReferDeptRejects);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        public void ApprovalByReferDepartment(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ApprovalByReferDept", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            if (objApprovalCycle.ItemID != 0)
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemID);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strItemCode", System.DBNull.Value);
            }
            //dbCom.Parameters.AddWithValue("@ID", objApprovalCycle.Id);

            dbCom.Parameters.AddWithValue("@step", objApprovalCycle.ApprovalStepID);
            dbCom.Parameters.AddWithValue("@Remarks", objApprovalCycle.DeptComment);
            dbCom.Parameters.AddWithValue("@Approves", objApprovalCycle.ReferDeptApproves);
            dbCom.Parameters.AddWithValue("@Rejects", objApprovalCycle.ReferDeptRejects);


			dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        
		public DataTable GetReferedReqItems()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetReferedReqItems", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            //dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        public void ReferStorePostGRN(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ReferReqPostGRN", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            dbCom.Parameters.AddWithValue("@ItemID", objApprovalCycle.ItemID);
            dbCom.Parameters.AddWithValue("@GenericID", objApprovalCycle.ItemGenericID);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public void UpdateITNStatusinReferredItemTrack(ApprovalCycle objApprovalCycle)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateITNStatusinReferredItemTrack", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strDocumentNo", objApprovalCycle.DocumentNo);
            dbCom.Parameters.AddWithValue("@p_strItemCode", objApprovalCycle.ItemGenericID);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        
        public DataTable GetItemRequisitionRefferedToPurchase()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetItemRequisitionRefferedToPurchase", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            
            var dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);
            return dtMasterItemSetup;

        }

        public DataTable GetItemRequisitionRefferedToStore()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetItemRequisitionRefferedToStore", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            var dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);
            return dtMasterItemSetup;
        }

        public void UpdateItemRequisitionRefferedToPurchase(int approvalID, MasterUserCreation user)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionRefferedToPurchase", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@ApprovalID", approvalID);
            dbCom.Parameters.AddWithValue("@UserID", user.UserID);
            dbCom.Parameters.AddWithValue("@Terminal", user.Terminal);
            dbCom.Parameters.AddWithValue("@TerminalIP", user.TerminalIP);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        
        public void UpdateItemRequisitionRefferedToStore(int approvalID, MasterUserCreation user)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionRefferedToStore", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@ApprovalID", approvalID);
            dbCom.Parameters.AddWithValue("@UserID", user.UserID);
            dbCom.Parameters.AddWithValue("@Terminal", user.Terminal);
            dbCom.Parameters.AddWithValue("@TerminalIP", user.TerminalIP);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
        public void UpdateItemRequisitionOnGRNCreation(string reqno, int genericid)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateItemRequisitionOnGRNCreation", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.CommandTimeout = 0;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@reqno", reqno);
            dbCom.Parameters.AddWithValue("@genericID", genericid);
       


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        #endregion


    }
}
