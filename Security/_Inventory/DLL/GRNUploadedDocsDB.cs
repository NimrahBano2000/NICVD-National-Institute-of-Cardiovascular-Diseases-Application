using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class GRNUploadedDocsDB
    {
        public void InsertGRNUploadedDocs(GRNUploadedDocs objGRNUploadedDocs)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertGRNUploadedDocs", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nGRNId",objGRNUploadedDocs.GRNO);
			dbCom.Parameters.AddWithValue("@p_strDoUploadPath",objGRNUploadedDocs.DoUploadPath);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objGRNUploadedDocs.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUploadedOn",objGRNUploadedDocs.UploadedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objGRNUploadedDocs.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objGRNUploadedDocs.BranchID);
			
            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

	    public DataTable GetAllGRNUploadedDocs(object grno)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllGRNUploadedDocs", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			
			dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGRNId",grno);
			
			DataTable dtGRNUploadedDocs=new DataTable("GRNUploadedDocs");

			dbAdapter.Fill(dtGRNUploadedDocs);

			return dtGRNUploadedDocs;
		}

		//public void DeleteGRNUploadedDocs(Int32 id)
		//{
  //          if (Connection.HMSConnection.State == ConnectionState.Open)
  //              Connection.HMSConnection.Close();
  //          SqlConnection dbConn = Utilities.Connection.HMSConnection;
		//	SqlCommand dbCom=new SqlCommand("usp_DeleteGRNUploadedDocs", dbConn);
		//	dbCom.CommandType=CommandType.StoredProcedure;


  //          /*Input Parameters*/
		//	dbCom.Parameters.Add("@p_nid",id);

		//		dbConn.Open();
		//		dbCom.ExecuteNonQuery();
		//		dbConn.Close();
		//}

		//public void UpdateGRNUploadedDocs(GRNUploadedDocs objGRNUploadedDocs)
		//{
  //          if (Connection.HMSConnection.State == ConnectionState.Open)
  //              Connection.HMSConnection.Close();
  //          SqlConnection dbConn = Utilities.Connection.HMSConnection;
		//	SqlCommand dbCom=new SqlCommand("usp_UpdateGRNUploadedDocs", dbConn);
		//	dbCom.CommandType=CommandType.StoredProcedure;


  //          /*Input Parameters*/
		//	dbCom.Parameters.Add("@p_nid",objGRNUploadedDocs.Id);
		//	dbCom.Parameters.Add("@p_nGRNId",objGRNUploadedDocs.GRNId);
		//	dbCom.Parameters.Add("@p_strDoUploadPath",objGRNUploadedDocs.DoUploadPath);
		//	dbCom.Parameters.Add("@p_nCreatedBy",objGRNUploadedDocs.CreatedBy);
		//	dbCom.Parameters.Add("@p_dtUploadedOn",objGRNUploadedDocs.UploadedOn);
		//	dbCom.Parameters.Add("@p_bIsActive",objGRNUploadedDocs.IsActive);
		//	dbCom.Parameters.Add("@p_nBranchID",objGRNUploadedDocs.BranchID);

		//		dbConn.Open();
		//		dbCom.ExecuteNonQuery();
		//		dbConn.Close();
		//}

    }
}
