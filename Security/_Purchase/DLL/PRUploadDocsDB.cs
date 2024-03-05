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
    public class PRUploadDocsDB
    {
        SqlConnection dbConn = Utilities.Connection.HMSConnection;

        #region  Methods 

		public void InsertPRUploadedDocs(PRUploadDocs objPRUploadedDocs)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertPRUploadedDocs", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strPRNo",objPRUploadedDocs.PRNo);
			//dbCom.Parameters.AddWithValue("@p_nPRID",objPRUploadedDocs.PRID);
			dbCom.Parameters.AddWithValue("@p_strDocUploadPath",objPRUploadedDocs.DocUploadPath);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objPRUploadedDocs.CreatedBy);
			//dbCom.Parameters.AddWithValue("@p_dtUploadedOn",objPRUploadedDocs.UploadedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objPRUploadedDocs.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objPRUploadedDocs.BranchID);
			
			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public PRUploadDocs GetPRUploadedDocs(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetPRUploadedDocs", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

            /*Output Parameters*/
			SqlParameter pPRNo=new SqlParameter();
			pPRNo.ParameterName="@p_strPRNo";
			pPRNo.SqlDbType = SqlDbType.VarChar;
			pPRNo.Size = 50;
			pPRNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPRNo);

			SqlParameter pPRID=new SqlParameter();
			pPRID.ParameterName="@p_nPRID";
			pPRID.SqlDbType = SqlDbType.Int;
			pPRID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPRID);

			SqlParameter pDocUploadPath=new SqlParameter();
			pDocUploadPath.ParameterName="@p_strDocUploadPath";
			pDocUploadPath.SqlDbType = SqlDbType.VarChar;
			pDocUploadPath.Size = 150;
			pDocUploadPath.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDocUploadPath);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pUploadedOn=new SqlParameter();
			pUploadedOn.ParameterName="@p_dtUploadedOn";
			pUploadedOn.SqlDbType = SqlDbType.DateTime;
			pUploadedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUploadedOn);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pBranchID=new SqlParameter();
			pBranchID.ParameterName="@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

                PRUploadDocs objPRUploadedDocs = new PRUploadDocs();

			objPRUploadedDocs.PRNo = pPRNo.Value.ToString();
			objPRUploadedDocs.PRID = Int32.Parse(pPRID.Value.ToString());
			objPRUploadedDocs.DocUploadPath = pDocUploadPath.Value.ToString();
			objPRUploadedDocs.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objPRUploadedDocs.UploadedOn = DateTime.Parse(pUploadedOn.Value.ToString());
			objPRUploadedDocs.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objPRUploadedDocs.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objPRUploadedDocs.Id = id;

			return objPRUploadedDocs;
		}

		public DataTable GetAllPRUploadedDocs(object PRNo=null, object PRID = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPRUploadedDocs", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(PRNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRNo",PRNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPRNo",System.DBNull.Value);
			}
			if(PRID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRID",PRID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPRID",System.DBNull.Value);
			}
			

			DataTable dtPRUploadedDocs=new DataTable("PRUploadedDocs");

			dbAdapter.Fill(dtPRUploadedDocs);

			return dtPRUploadedDocs;
		}


	#endregion 


    }
}
