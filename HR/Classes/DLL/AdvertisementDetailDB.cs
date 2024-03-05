using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class AdvertisementDetailDB
    {
        #region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public AdvertisementDetailDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertAdvertisementDetail(AdvertisementDetail objAdvertisementDetail)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertAdvertisementDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nAdvID",objAdvertisementDetail.AdvID);
			dbCom.Parameters.AddWithValue("@p_nPosReqId",objAdvertisementDetail.PosReqId);
            dbCom.Parameters.AddWithValue("@Positions",objAdvertisementDetail.Positions);

            
			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public AdvertisementDetail GetAdvertisementDetail(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetAdvertisementDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

            /*Output Parameters*/
			SqlParameter pAdvID=new SqlParameter();
			pAdvID.ParameterName="@p_nAdvID";
			pAdvID.SqlDbType = SqlDbType.Int;
			pAdvID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvID);

			SqlParameter pPosReqId=new SqlParameter();
			pPosReqId.ParameterName="@p_nPosReqId";
			pPosReqId.SqlDbType = SqlDbType.Int;
			pPosReqId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPosReqId);

			
            SqlParameter pOsitions=new SqlParameter();
            pOsitions.ParameterName="@Positions";
            pOsitions.SqlDbType = SqlDbType.Int;
            pOsitions.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pOsitions);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			AdvertisementDetail objAdvertisementDetail = new AdvertisementDetail();

			objAdvertisementDetail.AdvID = Int32.Parse(pAdvID.Value.ToString());
			objAdvertisementDetail.PosReqId = Int32.Parse(pPosReqId.Value.ToString());
            objAdvertisementDetail.Positions = Int32.Parse(pOsitions.Value.ToString());
			objAdvertisementDetail.Id = id;

			return objAdvertisementDetail;
		}

		public DataTable GetAllAdvertisementDetail(object advID, object posReqId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAdvertisementDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			
			if(advID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvID",advID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvID",System.DBNull.Value);
			}
			if(posReqId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqId",posReqId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqId",System.DBNull.Value);
			}

			DataTable dtAdvertisementDetail=new DataTable("AdvertisementDetail");

			dbAdapter.Fill(dtAdvertisementDetail);

			return dtAdvertisementDetail;
		}

		public void DeleteAdvertisementDetail(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteAdvertisementDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateAdvertisementDetail(AdvertisementDetail objAdvertisementDetail)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateAdvertisementDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",objAdvertisementDetail.Id);
			dbCom.Parameters.AddWithValue("@p_nAdvID",objAdvertisementDetail.AdvID);
			dbCom.Parameters.AddWithValue("@p_nPosReqId",objAdvertisementDetail.PosReqId);
            dbCom.Parameters.AddWithValue("@Positions",objAdvertisementDetail.Positions);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

	#endregion 

    }
}
