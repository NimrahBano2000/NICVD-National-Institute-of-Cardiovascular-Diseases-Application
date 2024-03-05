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
    public class MasterPurchaseReturnDB
    {
        #region  Methods

        public string GeneratePurchaseReturnNumber()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedPurchaseReturnNo", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["PONo"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

		public bool InsertMasterPurchaseReturn(MasterPurchaseReturn objMasterPurchaseReturn,DataTable dt)
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_InsertMasterPurchaseReturn", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;
                objMasterPurchaseReturn.PReturnNo = GeneratePurchaseReturnNumber();

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strPReturnNo",objMasterPurchaseReturn.PReturnNo);
                dbCom.Parameters.AddWithValue("@p_nGRNRetID",objMasterPurchaseReturn.GRNRetID);
                dbCom.Parameters.AddWithValue("@p_nSupplierID",objMasterPurchaseReturn.SupplierID);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy",objMasterPurchaseReturn.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objMasterPurchaseReturn.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objMasterPurchaseReturn.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive",objMasterPurchaseReturn.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID",objMasterPurchaseReturn.BranchID);
                dbCom.Parameters.AddWithValue("@p_nPOId",objMasterPurchaseReturn.POId);

                /*Output Parameters*/
                SqlParameter pid=new SqlParameter();
                pid.ParameterName="@p_nid";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                objMasterPurchaseReturn.Id = Int32.Parse(pid.Value.ToString());

                PurchaseReturnDetail PReturnDetail = new PurchaseReturnDetail();
                PurchaseReturnDetailDB PReturnDetailDB = new PurchaseReturnDetailDB();
                PReturnDetail.PurchaseReturnID = objMasterPurchaseReturn.Id;
                SetPurchaseReturnFlag(objMasterPurchaseReturn.GRNRetID);

                foreach (DataRow row in dt.Rows)
                {
                    PReturnDetail.ItemID = Convert.ToInt32(row[0]);
                    PReturnDetail.ReturnQty = Convert.ToInt32(row[4]);
                    PReturnDetail.Rate = Convert.ToDecimal(row[5]);
                    
                    PReturnDetailDB.InsertPurchaseReturnDetail(PReturnDetail);
                    UpdatePurchaseOrderBalanceOnReversal(PReturnDetail.ItemID,PReturnDetail.ReturnQty,objMasterPurchaseReturn.POId);

                }

                scope.Complete();

                return true;

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;

            } finally
            {
                scope.Dispose();
            }
		}

        private void SetPurchaseReturnFlag(int GRNReturnID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_SetPurchaseReturnFlag", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;

            dbCom.Parameters.AddWithValue("@p_ngrnid",GRNReturnID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

		public MasterPurchaseReturn GetMasterPurchaseReturn(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetMasterPurchaseReturn", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

            /*Output Parameters*/
			SqlParameter pPReturnNo=new SqlParameter();
			pPReturnNo.ParameterName="@p_strPReturnNo";
			pPReturnNo.SqlDbType = SqlDbType.VarChar;
			pPReturnNo.Size = 25;
			pPReturnNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPReturnNo);

			SqlParameter pGRNRetID=new SqlParameter();
			pGRNRetID.ParameterName="@p_nGRNRetID";
			pGRNRetID.SqlDbType = SqlDbType.Int;
			pGRNRetID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGRNRetID);

			SqlParameter pSupplierID=new SqlParameter();
			pSupplierID.ParameterName="@p_nSupplierID";
			pSupplierID.SqlDbType = SqlDbType.Int;
			pSupplierID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSupplierID);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pInsertedTerminal=new SqlParameter();
			pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP=new SqlParameter();
			pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);

			SqlParameter pisActive=new SqlParameter();
			pisActive.ParameterName="@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

			SqlParameter pBranchID=new SqlParameter();
			pBranchID.ParameterName="@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			SqlParameter pPOId=new SqlParameter();
			pPOId.ParameterName="@p_nPOId";
			pPOId.SqlDbType = SqlDbType.Int;
			pPOId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPOId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MasterPurchaseReturn objMasterPurchaseReturn = new MasterPurchaseReturn();

			objMasterPurchaseReturn.PReturnNo = pPReturnNo.Value.ToString();
			objMasterPurchaseReturn.GRNRetID = Int32.Parse(pGRNRetID.Value.ToString());
			objMasterPurchaseReturn.SupplierID = Int32.Parse(pSupplierID.Value.ToString());
			objMasterPurchaseReturn.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMasterPurchaseReturn.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMasterPurchaseReturn.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objMasterPurchaseReturn.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			
			objMasterPurchaseReturn.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objMasterPurchaseReturn.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objMasterPurchaseReturn.POId = Int32.Parse(pPOId.Value.ToString());
			objMasterPurchaseReturn.Id = id;

			return objMasterPurchaseReturn;
		}

		public DataTable GetAllMasterPurchaseReturn(object id = null, object pReturnNo= null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterPurchaseReturn", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}
			if(pReturnNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strPReturnNo",pReturnNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strPReturnNo",System.DBNull.Value);
			}
			

			DataTable dtMasterPurchaseReturn=new DataTable("MasterPurchaseReturn");

			dbAdapter.Fill(dtMasterPurchaseReturn);

			return dtMasterPurchaseReturn;
		}

		public void UpdatePurchaseOrderBalanceOnReversal(int itemID, int reversalQunatity, int POID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdatePurchaseOrderBalanceOnReversal", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@ItemID",itemID);
            dbCom.Parameters.AddWithValue("@Quantity",reversalQunatity);
            dbCom.Parameters.AddWithValue("@POID",POID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

		public void UpdateMasterPurchaseReturn(MasterPurchaseReturn objMasterPurchaseReturn)
		{ 
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateMasterPurchaseReturn", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",objMasterPurchaseReturn.Id);
			dbCom.Parameters.AddWithValue("@p_strPReturnNo",objMasterPurchaseReturn.PReturnNo);
			dbCom.Parameters.AddWithValue("@p_nGRNRetID",objMasterPurchaseReturn.GRNRetID);
			dbCom.Parameters.AddWithValue("@p_nSupplierID",objMasterPurchaseReturn.SupplierID);
			
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objMasterPurchaseReturn.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objMasterPurchaseReturn.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objMasterPurchaseReturn.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bisActive",objMasterPurchaseReturn.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objMasterPurchaseReturn.BranchID);
			dbCom.Parameters.AddWithValue("@p_nPOId",objMasterPurchaseReturn.POId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

	#endregion 

    }
}
