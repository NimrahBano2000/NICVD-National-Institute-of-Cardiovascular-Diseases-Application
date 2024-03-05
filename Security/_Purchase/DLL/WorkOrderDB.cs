using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Telerik.Barcode;
using Utilities;

namespace Security
{
    public class WorkOrderDB
    {
		#region  Attributes 

	

		#endregion

		#region  Constructors 

		public WorkOrderDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertWorkOrderRequest(WorkRequest objWorkOrderRequest)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			
			SqlCommand dbCom = new SqlCommand("usp_InsertWorkRequest", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", objWorkOrderRequest.WorkRequestNo);
			dbCom.Parameters.AddWithValue("@p_nWorkOrderTypeID", objWorkOrderRequest.WorkOrderType);
			dbCom.Parameters.AddWithValue("@p_strWorkScope", objWorkOrderRequest.WorkScope);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objWorkOrderRequest.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objWorkOrderRequest.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objWorkOrderRequest.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objWorkOrderRequest.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_bisActive", objWorkOrderRequest.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objWorkOrderRequest.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}


		public WorkRequest GetInitialWorkOrderRequest(int  requestid)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetInitialWorkOrderRequest", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", requestid);
			//dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", workOrderNo);

			/*Output Parameters*/
			SqlParameter PworkOrderNo = new SqlParameter();
            PworkOrderNo.ParameterName = "@p_strWorkOrderNo";
            PworkOrderNo.SqlDbType = SqlDbType.NVarChar;
            PworkOrderNo.Size = 25;
			PworkOrderNo.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(PworkOrderNo);
			

			SqlParameter pWorkOrderTypeID = new SqlParameter();
			pWorkOrderTypeID.ParameterName = "@p_nWorkOrderTypeID";
			pWorkOrderTypeID.SqlDbType = SqlDbType.Int;
			pWorkOrderTypeID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkOrderTypeID);


            SqlParameter pCostCenterID = new SqlParameter();
            pCostCenterID.ParameterName = "@costcenterID";
            pCostCenterID.SqlDbType = SqlDbType.Int;
			pCostCenterID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenterID);

			SqlParameter pWorkScope = new SqlParameter();
			pWorkScope.ParameterName = "@p_strWorkScope";
			pWorkScope.SqlDbType = SqlDbType.NVarChar;
			pWorkScope.Size = 1500;
			pWorkScope.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkScope);
			

            SqlParameter pisHODApproved = new SqlParameter();
            pisHODApproved.ParameterName = "@isHODApproved";
            pisHODApproved.SqlDbType = SqlDbType.Bit;
            pisHODApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisHODApproved);

            SqlParameter pisHODRejected = new SqlParameter();
            pisHODRejected.ParameterName = "@isHODRejected";
            pisHODRejected.SqlDbType = SqlDbType.Bit;
            pisHODRejected.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisHODRejected);

            SqlParameter pisDeptSatisfied= new SqlParameter();
            pisDeptSatisfied.ParameterName = "@isDeptSatisfied";
            pisDeptSatisfied.SqlDbType = SqlDbType.Bit;
            pisDeptSatisfied.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisDeptSatisfied);

            SqlParameter pisDeptNotSatisfied= new SqlParameter();
            pisDeptNotSatisfied.ParameterName = "@isDeptNotSatisfied";
            pisDeptNotSatisfied.SqlDbType = SqlDbType.Bit;
            pisDeptNotSatisfied.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisDeptNotSatisfied);

            SqlParameter pisInHouse= new SqlParameter();
            pisInHouse.ParameterName = "@isInHouse";
            pisInHouse.SqlDbType = SqlDbType.Bit;
            pisInHouse.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisInHouse);

            SqlParameter pisByVendor= new SqlParameter();
            pisByVendor.ParameterName = "@isByVendor";
            pisByVendor.SqlDbType = SqlDbType.Bit;
            pisByVendor.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisByVendor);

            SqlParameter pisBOQMade= new SqlParameter();
            pisBOQMade.ParameterName = "@isBOQMade";
            pisBOQMade.SqlDbType = SqlDbType.Bit;
            pisBOQMade.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisBOQMade);

            SqlParameter pisPRMade= new SqlParameter();
            pisPRMade.ParameterName = "@isPRMade";
            pisPRMade.SqlDbType = SqlDbType.Bit;
            pisPRMade.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisPRMade);

            SqlParameter pisJobCompleted= new SqlParameter();
            pisJobCompleted.ParameterName = "@isJobCompleted";
            pisJobCompleted.SqlDbType = SqlDbType.Bit;
            pisJobCompleted.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisJobCompleted);

            SqlParameter pisActive = new SqlParameter();
			pisActive.ParameterName = "@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

            SqlParameter pisCancelled = new SqlParameter();
            pisCancelled.ParameterName = "@isCancelled";
            pisCancelled.SqlDbType = SqlDbType.Bit;
            pisCancelled.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisCancelled);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			WorkRequest objWorkOrderRequest = new WorkRequest();

			
			objWorkOrderRequest.WorkOrderType = Int32.Parse(pWorkOrderTypeID.Value.ToString());
			
			objWorkOrderRequest.WorkScope = pWorkScope.Value.ToString();

            objWorkOrderRequest.IsHodApproved = Boolean.Parse(pisHODApproved.Value.ToString());
            objWorkOrderRequest.IsHodRejected = Boolean.Parse(pisHODRejected.Value.ToString());
            objWorkOrderRequest.IsDeptSatisfied = Boolean.Parse(pisDeptSatisfied.Value.ToString());
            objWorkOrderRequest.IsDeptNOTSatisfied = Boolean.Parse(pisDeptNotSatisfied.Value.ToString());
            objWorkOrderRequest.IsInHouse = Boolean.Parse(pisInHouse.Value.ToString());
            objWorkOrderRequest.IsByVendor = Boolean.Parse(pisByVendor.Value.ToString());
            objWorkOrderRequest.isBOQMade = Boolean.Parse(pisBOQMade.Value.ToString());
            objWorkOrderRequest.IsPRMade = Boolean.Parse(pisPRMade.Value.ToString());
            objWorkOrderRequest.IsJobCompleted = Boolean.Parse(pisJobCompleted.Value.ToString());
            objWorkOrderRequest.IsCancelled = Boolean.Parse(pisCancelled.Value.ToString());
            
			objWorkOrderRequest.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objWorkOrderRequest.BranchID = Int32.Parse(pBranchID.Value.ToString());
            objWorkOrderRequest.CostCenterID = Int32.Parse(pCostCenterID.Value.ToString());
			objWorkOrderRequest.ID = requestid;
			objWorkOrderRequest.WorkRequestNo = PworkOrderNo.Value.ToString();

			return objWorkOrderRequest;
		}
		public WorkOrder GetWorkOrder(string workOrderNo)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetWorkOrder", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", workOrderNo);
            //dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", workOrderNo);


            /*Output Parameters*/
            SqlParameter appID = new SqlParameter();
            appID.ParameterName = "@appid";
            appID.SqlDbType = SqlDbType.Int;
            appID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(appID);

            SqlParameter pWONo = new SqlParameter();
            pWONo.ParameterName = "@p_strWorkOrderNo";
            pWONo.SqlDbType = SqlDbType.NVarChar;
            pWONo.Direction = ParameterDirection.Output; ;
            pWONo.Size = 25;
            dbCom.Parameters.Add(pWONo);

            SqlParameter pWorkOrderDate = new SqlParameter();
			pWorkOrderDate.ParameterName = "@p_dtWorkOrderDate";
			pWorkOrderDate.SqlDbType = SqlDbType.DateTime;
			pWorkOrderDate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkOrderDate);

			SqlParameter pWorkOrderTypeID = new SqlParameter();
			pWorkOrderTypeID.ParameterName = "@p_nWorkOrderTypeID";
			pWorkOrderTypeID.SqlDbType = SqlDbType.Int;
			pWorkOrderTypeID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkOrderTypeID);

			SqlParameter pSupplierID = new SqlParameter();
			pSupplierID.ParameterName = "@p_nSupplierID";
			pSupplierID.SqlDbType = SqlDbType.Int;
			pSupplierID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pSupplierID);

			SqlParameter pPayTermID = new SqlParameter();
			pPayTermID.ParameterName = "@p_nPayTermID";
			pPayTermID.SqlDbType = SqlDbType.Int;
			pPayTermID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPayTermID);

            SqlParameter pCostCenter = new SqlParameter();
            pCostCenter.ParameterName = "@pCostCenter";
            pCostCenter.SqlDbType = SqlDbType.Int;
            pCostCenter.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenter);

			SqlParameter pWorkScope = new SqlParameter();
			pWorkScope.ParameterName = "@p_strWorkScope";
			pWorkScope.SqlDbType = SqlDbType.NVarChar;
			pWorkScope.Size = 1500;
			pWorkScope.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pWorkScope);

			SqlParameter pAmount = new SqlParameter();
			pAmount.ParameterName = "@p_dAmount";
			pAmount.SqlDbType = SqlDbType.Decimal;
			pAmount.Precision = 18;
			pAmount.Scale = 2;
			pAmount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pAmount);

			SqlParameter pDiscountPercentage = new SqlParameter();
			pDiscountPercentage.ParameterName = "@p_dDiscountPercentage";
			pDiscountPercentage.SqlDbType = SqlDbType.Decimal;
			pDiscountPercentage.Precision = 4;
			pDiscountPercentage.Scale = 2;
			pDiscountPercentage.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDiscountPercentage);

			SqlParameter pDiscountAmount = new SqlParameter();
			pDiscountAmount.ParameterName = "@p_dDiscountAmount";
			pDiscountAmount.SqlDbType = SqlDbType.Decimal;
			pDiscountAmount.Precision = 18;
			pDiscountAmount.Scale = 2;
			pDiscountAmount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDiscountAmount);

            SqlParameter pTaxPercentage = new SqlParameter();
            pTaxPercentage.ParameterName = "@p_dTaxPercentage";
            pTaxPercentage.SqlDbType = SqlDbType.Decimal;
            pTaxPercentage.Precision = 4;
            pTaxPercentage.Scale = 2;
            pTaxPercentage.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTaxPercentage);

            SqlParameter pTaxAmount = new SqlParameter();
            pTaxAmount.ParameterName = "@p_dTaxAmount";
            pTaxAmount.SqlDbType = SqlDbType.Decimal;
            pTaxAmount.Precision = 18;
            pTaxAmount.Scale = 2;
            pTaxAmount.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTaxAmount);

			SqlParameter pNetAmount = new SqlParameter();
			pNetAmount.ParameterName = "@p_dNetAmount";
			pNetAmount.SqlDbType = SqlDbType.Decimal;
			pNetAmount.Precision = 24;
			pNetAmount.Scale = 2;
			pNetAmount.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pNetAmount);

			SqlParameter pJobCompleteDate = new SqlParameter();
			pJobCompleteDate.ParameterName = "@p_dtJobCompleteDate";
			pJobCompleteDate.SqlDbType = SqlDbType.DateTime;
			pJobCompleteDate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pJobCompleteDate);
			
            
            SqlParameter pisPHODApproved = new SqlParameter();
            pisPHODApproved.ParameterName = "@isPHODApproved";
            pisPHODApproved.SqlDbType = SqlDbType.Bit;
            pisPHODApproved.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisPHODApproved);

            SqlParameter pisJobComplete = new SqlParameter();
            pisJobComplete.ParameterName = "@JobComplete";
            pisJobComplete.SqlDbType = SqlDbType.Bit;
            pisJobComplete.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisJobComplete);
			
            
            SqlParameter pisBilled = new SqlParameter();
            pisBilled.ParameterName = "@IsBilled";
            pisBilled.SqlDbType = SqlDbType.Bit;
            pisBilled.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisBilled);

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

            WorkOrder objWorkOrderRequest = new WorkOrder();

            if (!pWorkOrderDate.Value.Equals(DBNull.Value))
            {
                objWorkOrderRequest.WorkOrderDate = DateTime.Parse(pWorkOrderDate.Value.ToString());
                objWorkOrderRequest.PayTermID = Int32.Parse(pPayTermID.Value.ToString());
                objWorkOrderRequest.SupplierID = Int32.Parse(pSupplierID.Value.ToString());
                objWorkOrderRequest.IsPHODApproves = Boolean.Parse(pisPHODApproved.Value.ToString());
                objWorkOrderRequest.CostCenterID = Int32.Parse(pCostCenter.Value.ToString());
                objWorkOrderRequest.IsBilled = Boolean.Parse(pisBilled.Value.ToString());
                objWorkOrderRequest.IsJobCompleted = Boolean.Parse(pisJobComplete.Value.ToString());
                //objWorkOrderRequest.Rate = Decimal.Parse(pRate.Value.ToString());
                objWorkOrderRequest.ApprovalCycleID= Int32.Parse(appID.Value.ToString());
                objWorkOrderRequest.Amount = Decimal.Parse(pAmount.Value.ToString());
                objWorkOrderRequest.TaxPercent = Decimal.Parse(pTaxPercentage.Value.ToString());
                objWorkOrderRequest.TaxAmount = Decimal.Parse(pTaxAmount.Value.ToString());
                objWorkOrderRequest.DiscountPercentage = Decimal.Parse(pDiscountPercentage.Value.ToString());
                objWorkOrderRequest.DiscountAmount = Decimal.Parse(pDiscountAmount.Value.ToString());
                

            }
            else
            {
                objWorkOrderRequest.WorkOrderDate = DateTime.Today;
			}
           
			
			objWorkOrderRequest.WorkOrderTypeID = Int32.Parse(pWorkOrderTypeID.Value.ToString());
			objWorkOrderRequest.WorkScope = pWorkScope.Value.ToString();
			objWorkOrderRequest.NetAmount = Decimal.Parse(pNetAmount.Value.ToString());
			objWorkOrderRequest.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objWorkOrderRequest.BranchID = Int32.Parse(pBranchID.Value.ToString());
            objWorkOrderRequest.Id = Int32.Parse(workOrderNo);
			objWorkOrderRequest.WorkOrderNo = pWONo.Value.ToString();

			return objWorkOrderRequest;
		}

		public DataTable GetAllWorkOrderRequest(
        //object id = null,
        object deptSatisfied = null,
        object deptNotSatisfied = null,
        object requestDept = null,
        object jobComplete = null,
        object handlingDept = null
        //object isActive = null,
        //object branchID = null
            )
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;

			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllWorkOrderRequest", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (deptSatisfied != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptSatisfied", deptSatisfied);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptSatisfied", System.DBNull.Value);
            }
            if (deptNotSatisfied != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptNotSatisfied", deptNotSatisfied);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptNotSatisfied", System.DBNull.Value);
            }

            if (jobComplete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@jobComplete", jobComplete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@jobComplete", System.DBNull.Value);
            }
            if (handlingDept != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@HandlingDepartment", handlingDept);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@HandlingDepartment", System.DBNull.Value);
            }
            if (requestDept != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@RequestDepartment", requestDept);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@RequestDepartment", System.DBNull.Value);
            }
            
            DataTable dtWorkOrderRequest = new DataTable("WorkOrderRequest");

			dbAdapter.Fill(dtWorkOrderRequest);

			return dtWorkOrderRequest;
		}

		public void UpdateInitialWORequest(WorkRequest objWorkOrderRequest)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateInitialWorkOrderRequest", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", objWorkOrderRequest.WorkRequestNo);
            dbCom.Parameters.AddWithValue("@p_strWorkScope", objWorkOrderRequest.WorkScope);
            dbCom.Parameters.AddWithValue("@p_nWorkOrderTypeID", objWorkOrderRequest.WorkOrderType);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objWorkOrderRequest.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objWorkOrderRequest.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objWorkOrderRequest.UpdatedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

		}

		public void UpdateWorkOrder(WorkOrder workOrder)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateWorkOrder", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", workOrder.WorkOrderNo);
			dbCom.Parameters.AddWithValue("@p_dtWorkOrderDate", workOrder.WorkOrderDate);
			dbCom.Parameters.AddWithValue("@p_nWorkOrderTypeID", workOrder.WorkOrderTypeID);
			dbCom.Parameters.AddWithValue("@p_nSupplierID", workOrder.SupplierID);
			dbCom.Parameters.AddWithValue("@p_nPayTermID", workOrder.PayTermID);

			dbCom.Parameters.AddWithValue("@p_strWorkScope", workOrder.WorkScope);
			//dbCom.Parameters.AddWithValue("@p_dRate", objWorkOrderRequest.Rate);
			//dbCom.Parameters.AddWithValue("@p_nNoofJobs", objWorkOrderRequest.NoofJobs);
			dbCom.Parameters.AddWithValue("@p_dAmount", workOrder.Amount);
			dbCom.Parameters.AddWithValue("@p_dDiscountPercentage", workOrder.DiscountPercentage);
			dbCom.Parameters.AddWithValue("@p_dDiscountAmount", workOrder.DiscountAmount);
			dbCom.Parameters.AddWithValue("@p_dNetAmount", workOrder.NetAmount);
			dbCom.Parameters.AddWithValue("@p_dtJobCompleteDate", workOrder.JobCompleteDate);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", workOrder.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", workOrder.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", workOrder.UpdatedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void MarkWorkOrderCompleted(WorkOrder objWorkOrderRequest)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_MarkWorkOrderCompleted", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", objWorkOrderRequest.WorkOrderNo);
            dbCom.Parameters.AddWithValue("@jobComplete", objWorkOrderRequest.IsJobCompleted);
            
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void MarkWorkOrderRequestCompleted(WorkRequest objWorkOrderRequest, object WorkOrderID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_MarkWorkOrderRequestCompleted", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strWorRequestNo", objWorkOrderRequest.ID);
            dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", WorkOrderID);
            dbCom.Parameters.AddWithValue("@jobComplete", objWorkOrderRequest.IsJobCompleted);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void SetWorkOrder_PHODApproval(WorkOrder objWorkOrderRequest)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_SetWorkOrder_PHODApproval", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", objWorkOrderRequest.Id);
            dbCom.Parameters.AddWithValue("@Rejected", objWorkOrderRequest.IsPHODRejects);
            dbCom.Parameters.AddWithValue("@Approved", objWorkOrderRequest.IsPHODApproves);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void MarkRequestApproved(WorkRequest request)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateWorkOrderRequestApproval", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", request.ID);
            dbCom.Parameters.AddWithValue("@Approval", request.IsHodApproved); 
            dbCom.Parameters.AddWithValue("@Rejected", request.IsHodRejected);

			dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void WorkRequest_JobSatisfaction(WorkRequest request)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateWorkOrderRequest_JobSatisfaction", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", request.ID);
            dbCom.Parameters.AddWithValue("@Approval", request.IsDeptSatisfied);
            dbCom.Parameters.AddWithValue("@Rejected", request.IsDeptNOTSatisfied);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        public DataTable GetReferedWorkOrder(object costcenterID = null )
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetReferedWorkorders", dbConn);

            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            if (costcenterID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", System.DBNull.Value);
            }
    

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }
		public void MarkRequestVendorORInhouse(WorkRequest request)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_MarkWorkRequestToVendorOrInhouse", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
			
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", request.ID);
            dbCom.Parameters.AddWithValue("@Description", request.MaintainanceWorkDescription);
            dbCom.Parameters.AddWithValue("@vendor", request.IsByVendor);
            dbCom.Parameters.AddWithValue("@inhouse", request.IsInHouse);

			dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void CancelWorkRequest(int requestID, string remarks)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ConsultDeptCancelsWorkRequest", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
			
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", requestID);
            dbCom.Parameters.AddWithValue("@CancellationReason", remarks);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

       public string GenerateWorkOrderNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedWorkOrderNumber", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["WoNumber"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }
        public string GenerateWorkRequestNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateWorkRequest", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["WoNumber"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

		public DataTable GetAllWorkOrderforHODs(int costcenterID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllWorkOrderForHODApproval", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

			DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

			dbAdapter.Fill(dtMasterItemCategory);

			return dtMasterItemCategory;
		}

		public DataTable GetWorkOrderToAuditApprove()
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetWorkOrderForAuditByCostCenter", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			//dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", costcenterID);

			DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

			dbAdapter.Fill(dtMasterItemCategory);

			return dtMasterItemCategory;
		}
        public DataTable GetWorkOrderforPHOD()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetWorkOrderMasterforApproval", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            
            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }
        public DataTable GetWorkOrderForJobCompletion(int locationID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetWorkOrderForCompletion", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			dbAdapter.SelectCommand.Parameters.AddWithValue("@costcenterID", locationID);

			DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

		public DataTable GetWorkOrderForApproval(
            object isPHODApproves = null,
            object isPHODRejects = null,
            object isAuditApproved = null,
            object isAuditRejected = null,
            object isCommitteeApproves = null,
            object isCommitteeRejects = null,
            object isCFOApproves = null,
            object isCFORejects = null,
            object isEDApproves = null,
            object isEDRejects = null

			)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetWorkOrderApprovalStates", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (isPHODApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isPHODApproves", isPHODApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isPHODApproves", System.DBNull.Value);
            }
            if (isPHODRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isPHODRejects", isPHODRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isPHODRejects", System.DBNull.Value);
            }
            if (isAuditApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditApproved", isAuditApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditApproved", System.DBNull.Value);
            }
            if (isAuditRejected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditRejected", isAuditRejected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isAuditRejected", System.DBNull.Value);
            }
            if (isCommitteeApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", isCommitteeApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeApproves", System.DBNull.Value);
            }
            if (isCommitteeRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeRejects", isCommitteeRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCommitteeRejects", System.DBNull.Value);
            }
            if (isCFOApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCFOApproves", isCFOApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCFOApproves", System.DBNull.Value);
            }
            if (isCFORejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCFORejects", isCFORejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isCFORejects", System.DBNull.Value);
            }
            if (isEDApproves != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDApproves", isEDApproves);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDApproves", System.DBNull.Value);
            }
            if (isEDRejects != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDRejects", isEDRejects);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@isEDRejects", System.DBNull.Value);
            }

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

			dbAdapter.Fill(dtMasterItemCategory);

			return dtMasterItemCategory;
		}

        public void InsertBOQ (BOQMaster objMasterBOQ, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertMasterBOQ", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nRequestID", objMasterBOQ.RequestId);
                dbCom.Parameters.AddWithValue("@Remarks", objMasterBOQ.Remarks);
				dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterBOQ.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterBOQ.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterBOQ.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterBOQ.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterBOQ.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objMasterBOQ.BranchID);

                /*Output Parameters*/
                SqlParameter pBOQId = new SqlParameter();
                pBOQId.ParameterName = "@p_nBOQId";
                pBOQId.SqlDbType = SqlDbType.Int;
                pBOQId.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pBOQId);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                objMasterBOQ.BOQId = Int32.Parse(pBOQId.Value.ToString());

				#region Code For Inserting BOQ Details and updating BOQ id in Work Request

                BOQDetail BOQDetail = new BOQDetail();
                BOQDetail.BOQId = objMasterBOQ.BOQId;

				foreach (DataRow row in dt.Rows)
                {

                    BOQDetail.Description = row[0].ToString();
                    BOQDetail.Unit = row[1].ToString();
                    BOQDetail.Quantity = row[2].ToString();
                    //BOQDetail.Rate = row[3].ToString() ;
                    //BOQDetail.Amount = row[4].ToString();
                    
                    InsertBOQDetailed(BOQDetail);
                }

                SetBOQIdinWorkRequestTable(objMasterBOQ.RequestId);
                scope.Complete();
				#endregion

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
        public void SetBOQIdinWorkRequestTable(int requestID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_SetBOQIdinWorkRequestTable", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", requestID);
          
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdatePRWO_WhenPOMade(int requestID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePRWO_WhenPOMade", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@id", requestID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void InsertBOQDetailed(BOQDetail objBOQDetailed)
        {

			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertBOQDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nBOQId", objBOQDetailed.BOQId);
			dbCom.Parameters.AddWithValue("@p_strDescription", objBOQDetailed.Description);
            dbCom.Parameters.AddWithValue("@p_strUnit", objBOQDetailed.Unit);
            dbCom.Parameters.AddWithValue("@p_strQuantity", objBOQDetailed.Quantity);
            //dbCom.Parameters.AddWithValue("@p_strRate", objBOQDetailed.Rate);
            //dbCom.Parameters.AddWithValue("@p_strAmount", objBOQDetailed.Amount);
			
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
        }
        public void UpdateBOQMaster(BOQMaster objBOQDetailed)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateBOQMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nId", objBOQDetailed.BOQId);
            dbCom.Parameters.AddWithValue("@p_strDescription", objBOQDetailed.Remarks);
            //dbCom.Parameters.AddWithValue("@p_strRate", objBOQDetailed.Rate);
            //dbCom.Parameters.AddWithValue("@p_strAmount", objBOQDetailed.Amount);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }
		public void UpdateBOQDetailed(BOQDetail objBOQDetailed)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateBOQDetailed", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nId", objBOQDetailed.ID);
            dbCom.Parameters.AddWithValue("@p_strDescription", objBOQDetailed.Description);
            dbCom.Parameters.AddWithValue("@p_strUnit", objBOQDetailed.Unit);
            dbCom.Parameters.AddWithValue("@p_strQuantity", objBOQDetailed.Quantity);
            //dbCom.Parameters.AddWithValue("@p_strRate", objBOQDetailed.Rate);
            //dbCom.Parameters.AddWithValue("@p_strAmount", objBOQDetailed.Amount);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

		public BOQMaster GetMasterBOQ(int pRequestID )
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterBOQ", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRequestID", pRequestID);

			/*Output Parameters*/
			SqlParameter pRemarks = new SqlParameter();
			pRemarks.ParameterName = "@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 1500;
			pRemarks.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			SqlParameter p_boqID = new SqlParameter();
			p_boqID.ParameterName = "@p_nBOQId";
			p_boqID.SqlDbType = SqlDbType.Int;
			p_boqID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(p_boqID);

			SqlParameter pisPRMade = new SqlParameter();
			pisPRMade.ParameterName = "@p_bisPRMade";
			pisPRMade.SqlDbType = SqlDbType.Bit;
			pisPRMade.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisPRMade);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			BOQMaster objMasterBOQ = new BOQMaster();

            objMasterBOQ.RequestId = pRequestID;
			objMasterBOQ.Remarks = pRemarks.Value.ToString();
            objMasterBOQ.IsPRMade = Boolean.Parse(pisPRMade.Value.ToString());
			objMasterBOQ.BOQId = Int32.Parse(p_boqID.Value.ToString()); 

			return objMasterBOQ;
		}



		public DataTable GetBOQDetail(string boqID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetBOQDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@BOQid", boqID);

            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }


        public void InsertWorkOrderMaster(WorkOrder objWorkOrderMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertWorkOrderMaster", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strWorkOrderNo", objWorkOrderMaster.WorkOrderNo);
                dbCom.Parameters.AddWithValue("@p_dtWorkOrderDate", objWorkOrderMaster.WorkOrderDate);
                dbCom.Parameters.AddWithValue("@appid", objWorkOrderMaster.ApprovalCycleID);
                dbCom.Parameters.AddWithValue("@CostCenter", objWorkOrderMaster.CostCenterID);
                dbCom.Parameters.AddWithValue("@p_nWorkOrderTypeID", objWorkOrderMaster.WorkOrderTypeID);
                dbCom.Parameters.AddWithValue("@PRWOID", objWorkOrderMaster.PRWOID);
                dbCom.Parameters.AddWithValue("@p_nSupplierID", objWorkOrderMaster.SupplierID);
                dbCom.Parameters.AddWithValue("@p_nPayTermID", objWorkOrderMaster.PayTermID);
                dbCom.Parameters.AddWithValue("@p_strWorkScope", objWorkOrderMaster.WorkScope);
                dbCom.Parameters.AddWithValue("@p_dAmount", objWorkOrderMaster.Amount);
                dbCom.Parameters.AddWithValue("@p_dTaxPercentage", objWorkOrderMaster.TaxPercent);
                dbCom.Parameters.AddWithValue("@p_dTaxAmount", objWorkOrderMaster.TaxAmount);
                dbCom.Parameters.AddWithValue("@p_dDiscountPercentage", objWorkOrderMaster.DiscountPercentage);
                dbCom.Parameters.AddWithValue("@p_dDiscountAmount", objWorkOrderMaster.DiscountAmount);
                dbCom.Parameters.AddWithValue("@p_dNetAmount", objWorkOrderMaster.NetAmount);
                dbCom.Parameters.AddWithValue("@p_bisJobCompleted", objWorkOrderMaster.IsJobCompleted);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objWorkOrderMaster.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objWorkOrderMaster.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objWorkOrderMaster.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objWorkOrderMaster.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objWorkOrderMaster.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objWorkOrderMaster.BranchID);

                /*Output Parameters*/
                SqlParameter pId = new SqlParameter();
                pId.ParameterName = "@p_nId";
                pId.SqlDbType = SqlDbType.Int;
                pId.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pId);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                objWorkOrderMaster.Id = Int32.Parse(pId.Value.ToString());

                #region Code For Inserting BOQ Details and updating BOQ id in Work Request

                WorkOrderDetail detailed = new WorkOrderDetail();
                detailed.WorkOrderID = objWorkOrderMaster.Id;

                foreach (DataRow row in dt.Rows)
                {

                    detailed.Details = row[1].ToString();
                    detailed.Unit = row[2].ToString();
                    detailed.NoofJobs = Convert.ToInt32(row[3]);
                    detailed.Rate = Convert.ToDecimal( row[4] );
                    detailed.Amount = Convert.ToDecimal(row[5]);

                    InsertWorkOrderDetail(detailed);
                }

                UpdatePRWO_WhenPOMade(objWorkOrderMaster.PRWOID);
                scope.Complete();
                #endregion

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

        public void InsertWorkOrderDetail(WorkOrderDetail objWorkOrderDetail)
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertWorkOrderDetail", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strWorkOrderID", objWorkOrderDetail.WorkOrderID);
                dbCom.Parameters.AddWithValue("@p_strDetails", objWorkOrderDetail.Details);
                dbCom.Parameters.AddWithValue("@p_strUnit", objWorkOrderDetail.Unit);
                dbCom.Parameters.AddWithValue("@p_nNoofJobs", objWorkOrderDetail.NoofJobs);
                dbCom.Parameters.AddWithValue("@p_dRate", objWorkOrderDetail.Rate);
                dbCom.Parameters.AddWithValue("@p_dAmount", objWorkOrderDetail.Amount);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
             
            }
        }
        public DataTable GetAllWorkOrderDetail(object workOrderID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllWorkOrderDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strWorkOrderID", workOrderID);
          

            DataTable dtWorkOrderDetail = new DataTable("WorkOrderDetail");

            dbAdapter.Fill(dtWorkOrderDetail);

            return dtWorkOrderDetail;
        }

        public DataTable GetWorkDetailReport(
            object workOrderID = null,
           object workorderno = null,
           object workOrderTypeID = null,
           object payTermID = null,
           object vendorID = null,
           object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllWorkOrderReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (workOrderID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strWorkOrderID", workOrderID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strWorkOrderID", System.DBNull.Value);
            }
            if (workorderno != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strWorkOrderNo", workorderno);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strWorkOrderNo", System.DBNull.Value);
            }
            
            if (payTermID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", payTermID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPayTermID", System.DBNull.Value);
            }

            if (workOrderTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nWorkOrderTypeID", workOrderTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nWorkOrderTypeID", System.DBNull.Value);
            }

            if (vendorID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", vendorID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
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

        public DataTable WORegReport(object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptWORegisterReport", dbConn);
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
            DataTable dtWORegReport = new DataTable("WORegReport");

            dbAdapter.Fill(dtWORegReport);

            return dtWORegReport;
        }

        public DataTable WORegReport(out string ReturnQuery, object fromDate = null, object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptWORegisterReport", dbConn);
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
            DataTable dtWORegReport = new DataTable("WORegReport");

            dbAdapter.Fill(dtWORegReport);

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptWORegisterReport", dbAdapter));

            return dtWORegReport;
        }



        #endregion

    }
}
