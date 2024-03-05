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
    public class PRWorkRequestMasterDB
    {
		#region  Attributes 

		#endregion

		#region  Constructors 

		public PRWorkRequestMasterDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertPurchaseReqWorkOrderMaster(PRWorkRequestMaster objPurchaseReqWorkOrderMaster, DataTable dt)
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
			
                try
                {
				    if (Connection.HMSConnection.State == ConnectionState.Open)
                        Connection.HMSConnection.Close();
                    SqlConnection dbConn = Utilities.Connection.HMSConnection;
                    SqlCommand dbCom = new SqlCommand("usp_InsertPurchaseReqWorkOrderMaster", dbConn);
                    dbCom.CommandType = CommandType.StoredProcedure;

                    /*Input Parameters*/
                    dbCom.Parameters.AddWithValue("@p_nPRPayCategory", objPurchaseReqWorkOrderMaster.PRPayCategory);
                    dbCom.Parameters.AddWithValue("@p_nCostCenterID", objPurchaseReqWorkOrderMaster.CostCenterID);
                    dbCom.Parameters.AddWithValue("@p_strRemarks", objPurchaseReqWorkOrderMaster.Remarks);
                    dbCom.Parameters.AddWithValue("@Amount", objPurchaseReqWorkOrderMaster.TotalAmount);
                    dbCom.Parameters.AddWithValue("@SupplierID", objPurchaseReqWorkOrderMaster.SupplierID);
				    dbCom.Parameters.AddWithValue("@p_strPRWOR", objPurchaseReqWorkOrderMaster.PRWOR);
                    dbCom.Parameters.AddWithValue("@p_nUserReqNo", objPurchaseReqWorkOrderMaster.UserReqNo);
                    dbCom.Parameters.AddWithValue("@p_nCreatedBy", objPurchaseReqWorkOrderMaster.CreatedBy);
                    dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objPurchaseReqWorkOrderMaster.CreatedOn);
                    dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objPurchaseReqWorkOrderMaster.InsertedTerminal);
                    dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objPurchaseReqWorkOrderMaster.InsertedTerminalIP);

                    dbCom.Parameters.AddWithValue("@p_bisActive", objPurchaseReqWorkOrderMaster.IsActive);
                    dbCom.Parameters.AddWithValue("@p_nBranchID", objPurchaseReqWorkOrderMaster.BranchID);

                    /*Output Parameters*/
                    SqlParameter pId = new SqlParameter();
                    pId.ParameterName = "@p_nId";
                    pId.SqlDbType = SqlDbType.Int;
                    pId.Direction = ParameterDirection.Output;
                    dbCom.Parameters.Add(pId);


                    dbConn.Open();
                    dbCom.ExecuteNonQuery();
                    dbConn.Close();
                    objPurchaseReqWorkOrderMaster.Id = Int32.Parse(pId.Value.ToString());

                    
                    #region Code For Inserting BOQ Details and updating BOQ id in Work Request

                    PRWorkRequestDetail WORDetail = new PRWorkRequestDetail();
                    ApprovalCycleDB cycleDB = new ApprovalCycleDB();
                    ApprovalCycle cycle = new ApprovalCycle();	
		            WORDetail.PRWOR_ID = objPurchaseReqWorkOrderMaster.Id;
				    cycle.ItemID = WORDetail.JobID = objPurchaseReqWorkOrderMaster.UserReqNo;
                    cycle.DocumentNo = objPurchaseReqWorkOrderMaster.PRWOR;
                     

					foreach (DataRow row in dt.Rows)
                    {

                        WORDetail.Description = row[1].ToString();
                        WORDetail.Unit = row[2].ToString();
                        WORDetail.Quantity = Convert.ToInt32(row[3]);
					    WORDetail.Rate = row[4].ToString() == ""? 0 : Convert.ToDecimal(row[4]);
                        WORDetail.Amount = row[5].ToString() == ""? 0 : Convert.ToDecimal(row[5]);
					    
                        InsertPurchaseReqWODetail(WORDetail);

                    }

				    cycleDB.InsertApprovalCycle(cycle);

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

		public PRWorkRequestMaster GetPurchaseReqWorkOrderMaster(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetPurchaseReqWorkOrderMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);
			

			/*Output Parameters*/
			SqlParameter pPRPayCategory = new SqlParameter();
			pPRPayCategory.ParameterName = "@p_nPRPayCategory";
			pPRPayCategory.SqlDbType = SqlDbType.Int;
			pPRPayCategory.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPRPayCategory);

			SqlParameter pCostCenterID = new SqlParameter();
			pCostCenterID.ParameterName = "@p_nCostCenterID";
			pCostCenterID.SqlDbType = SqlDbType.Int;
			pCostCenterID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCostCenterID);

            SqlParameter pSupplierID = new SqlParameter();
            pSupplierID.ParameterName = "@SupplierID";
            pSupplierID.SqlDbType = SqlDbType.Int;
            pSupplierID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSupplierID);

			SqlParameter pRemarks = new SqlParameter();
			pRemarks.ParameterName = "@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.NVarChar;
			pRemarks.Size = 200;
			pRemarks.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

            SqlParameter pRWOR = new SqlParameter();
            pRWOR.ParameterName = "@p_strPRWOR";
            pRWOR.SqlDbType = SqlDbType.NVarChar;
            pRWOR.Size = 25;
			pRWOR.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRWOR);

            SqlParameter userReqNo = new SqlParameter();
            userReqNo.ParameterName = "@p_nUserReqNo";
            userReqNo.SqlDbType = SqlDbType.NVarChar;
            userReqNo.Size = 200;
			userReqNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(userReqNo);

			SqlParameter totalAmount = new SqlParameter();
            totalAmount.ParameterName = "@p_strTotalAmount";
            totalAmount.SqlDbType = SqlDbType.NVarChar;
            totalAmount.Size = 50;
			totalAmount.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(totalAmount);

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

			SqlParameter pInsertedTerminal = new SqlParameter();
			pInsertedTerminal.ParameterName = "@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP = new SqlParameter();
			pInsertedTerminalIP.ParameterName = "@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);
			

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

            PRWorkRequestMaster objPurchaseReqWorkOrderMaster = new PRWorkRequestMaster();

			objPurchaseReqWorkOrderMaster.PRPayCategory = Int32.Parse(pPRPayCategory.Value.ToString());
			objPurchaseReqWorkOrderMaster.CostCenterID = Int32.Parse(pCostCenterID.Value.ToString());
            objPurchaseReqWorkOrderMaster.SupplierID = Int32.Parse(pSupplierID.Value.ToString());
            
            objPurchaseReqWorkOrderMaster.TotalAmount = totalAmount.Value.ToString();
			objPurchaseReqWorkOrderMaster.Remarks = pRemarks.Value.ToString();
            objPurchaseReqWorkOrderMaster.UserReqNo = Int32.Parse(userReqNo.Value.ToString());
            objPurchaseReqWorkOrderMaster.PRWOR = pRWOR.Value.ToString();
			objPurchaseReqWorkOrderMaster.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objPurchaseReqWorkOrderMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objPurchaseReqWorkOrderMaster.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objPurchaseReqWorkOrderMaster.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
	
			objPurchaseReqWorkOrderMaster.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objPurchaseReqWorkOrderMaster.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objPurchaseReqWorkOrderMaster.Id = id;


			return objPurchaseReqWorkOrderMaster;
		}

		public DataTable GetAllPurchaseReqWorkOrderMaster(
            object id = null,
            object pRWOR = null,
            object userReqNo = null,
            object pRPayCategory = null,
            object costCenterID = null,
            object isActive = null,
            object branchID = null)
		{
            
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPurchaseReqWorkOrderMaster", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			if (pRWOR != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRWOR", pRWOR);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRWOR", System.DBNull.Value);
			}
			if (userReqNo != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserReqNo", userReqNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserReqNo", System.DBNull.Value);
			}
			if (pRPayCategory != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRPayCategory", pRPayCategory);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRPayCategory", System.DBNull.Value);
			}
			if (costCenterID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", costCenterID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", System.DBNull.Value);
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

			DataTable dtPurchaseReqWorkOrderMaster = new DataTable("PurchaseReqWorkOrderMaster");

			dbAdapter.Fill(dtPurchaseReqWorkOrderMaster);

			return dtPurchaseReqWorkOrderMaster;
		}

		public void DeletePurchaseReqWorkOrderMaster(Int32 id, String pRWOR, Int32 userReqNo)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeletePurchaseReqWorkOrderMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);
			dbCom.Parameters.AddWithValue("@p_strPRWOR", pRWOR);
			dbCom.Parameters.AddWithValue("@p_nUserReqNo", userReqNo);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdatePurchaseReqWorkOrderMaster(PRWorkRequestMaster objPurchaseReqWorkOrderMaster)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdatePurchaseReqWorkOrderMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objPurchaseReqWorkOrderMaster.Id);
			//dbCom.Parameters.AddWithValue("@p_strPRWOR", objPurchaseReqWorkOrderMaster.PRWOR);
			//dbCom.Parameters.AddWithValue("@p_nUserReqNo", objPurchaseReqWorkOrderMaster.UserReqNo);
			dbCom.Parameters.AddWithValue("@p_nPRPayCategory", objPurchaseReqWorkOrderMaster.PRPayCategory);
			dbCom.Parameters.AddWithValue("@p_nCostCenterID", objPurchaseReqWorkOrderMaster.CostCenterID);
			dbCom.Parameters.AddWithValue("@p_strRemarks", objPurchaseReqWorkOrderMaster.Remarks);
            dbCom.Parameters.AddWithValue("@Amount", objPurchaseReqWorkOrderMaster.TotalAmount);

			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objPurchaseReqWorkOrderMaster.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objPurchaseReqWorkOrderMaster.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objPurchaseReqWorkOrderMaster.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objPurchaseReqWorkOrderMaster.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bisActive", objPurchaseReqWorkOrderMaster.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID", objPurchaseReqWorkOrderMaster.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void InsertPurchaseReqWODetail(PRWorkRequestDetail objPurchaseReqWODetail)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertPurchaseReqWODetail", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nPRWOR_ID", objPurchaseReqWODetail.PRWOR_ID);
			//dbCom.Parameters.AddWithValue("@p_nJobID", objPurchaseReqWODetail.JobID);
			dbCom.Parameters.AddWithValue("@p_strDescription", objPurchaseReqWODetail.Description);
			dbCom.Parameters.AddWithValue("@p_strUnit", objPurchaseReqWODetail.Unit);
			dbCom.Parameters.AddWithValue("@p_nQuantity", objPurchaseReqWODetail.Quantity);
			dbCom.Parameters.AddWithValue("@p_dRate", objPurchaseReqWODetail.Rate);
			dbCom.Parameters.AddWithValue("@p_dAmount", objPurchaseReqWODetail.Amount);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}
		public DataTable GetAllPurchaseReqWODetail(
			object pRWOR_ID = null,
			object jobID = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();
			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPurchaseReqWODetail", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


			if (pRWOR_ID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRWOR_ID", pRWOR_ID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRWOR_ID", System.DBNull.Value);
			}
			if (jobID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nJobID", jobID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nJobID", System.DBNull.Value);
			}


			DataTable dtPurchaseReqWODetail = new DataTable("PurchaseReqWODetail");

			dbAdapter.Fill(dtPurchaseReqWODetail);

			return dtPurchaseReqWODetail;
		}
        public string GenerateWorkOrderRequestNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GenerateWorkOrderRequestNo", dbConn);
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

		#endregion


	}
}
