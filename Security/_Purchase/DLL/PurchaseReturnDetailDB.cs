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
    public class PurchaseReturnDetailDB
    {
        #region  Methods 

		public void InsertPurchaseReturnDetail(PurchaseReturnDetail objPurchaseReturnDetail)
		{
			
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertPurchaseReturnDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nPurchaseReturnID",objPurchaseReturnDetail.PurchaseReturnID);
			dbCom.Parameters.AddWithValue("@p_nItemID",objPurchaseReturnDetail.ItemID);
			dbCom.Parameters.AddWithValue("@p_nReturnQty",objPurchaseReturnDetail.ReturnQty);
			dbCom.Parameters.AddWithValue("@p_dRate",objPurchaseReturnDetail.Rate);

            /*Output Parameters*/
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

	

		public DataTable GetAllPurchaseReturnDetail(object purchaseReturnID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPurchaseReturnDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
            
            dbAdapter.SelectCommand.Parameters.Add("@p_nPurchaseReturnID",purchaseReturnID);
			

			DataTable dtPurchaseReturnDetail=new DataTable("PurchaseReturnDetail");

			dbAdapter.Fill(dtPurchaseReturnDetail);

			return dtPurchaseReturnDetail;
		}
		

	#endregion 


    }
}
