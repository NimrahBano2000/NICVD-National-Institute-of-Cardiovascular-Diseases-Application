using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;
using Telerik.WinControls.UI;

namespace HRMS
{
    public class AdvertisementDB
    {
        #region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public AdvertisementDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertAdvertisement(Advertisement objAdvertisement, RadCheckedDropDownList newspaperlist, DataTable dt)
		{ 
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_InsertAdvertisement", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strAdvertisementNo",GenerateAdvertisementNo());
                dbCom.Parameters.AddWithValue("@p_dtAdvertisementDate",objAdvertisement.AdvertisementDate);
                dbCom.Parameters.AddWithValue("@p_dtAdvertismentClosingDate",objAdvertisement.AdvertismentClosingDate);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy",objAdvertisement.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objAdvertisement.CreatedOn);
			
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objAdvertisement.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objAdvertisement.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive",objAdvertisement.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID",objAdvertisement.BranchID);

                /*Output Parameters*/
                SqlParameter pAdvID=new SqlParameter();
                pAdvID.ParameterName="@p_nAdvID";
                pAdvID.SqlDbType = SqlDbType.Int;
                pAdvID.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pAdvID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            
				AdvertisementNewspaperMapping adnewsMapping = new AdvertisementNewspaperMapping();
                AdvertisementDetail detail = new AdvertisementDetail();
                AdvertisementDetailDB detailDB = new AdvertisementDetailDB();
                detail.AdvID = adnewsMapping.AdvID = Int32.Parse(pAdvID.Value.ToString());
				
                
                foreach (DataRow row in dt.Rows)
                {
					detail.Positions = Convert.ToInt32(row[7]);
                    detail.PosReqId = Convert.ToInt32(row[1]);
                    int approved = Convert.ToInt32(row[6]);
                    
                    detailDB.InsertAdvertisementDetail(detail);
                    UpdateBalanceFromPositionRequirement(detail.PosReqId , (approved-detail.Positions));
                }

                //Adding position mapping with qualifications
                foreach (var paper in newspaperlist.CheckedItems)
                {
                    adnewsMapping.NewspaperID = Convert.ToInt32(paper.Value);
                    InsertAdNewspaperMapping(adnewsMapping);
                }


                scope.Complete();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            finally
            {
                scope.Dispose();
            }
        }

		public Advertisement GetAdvertisement(Int32 advID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetAdvertisement", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nAdvID",advID);

            /*Output Parameters*/
			SqlParameter pAdvertisementNo=new SqlParameter();
			pAdvertisementNo.ParameterName="@p_strAdvertisementNo";
			pAdvertisementNo.SqlDbType = SqlDbType.VarChar;
			pAdvertisementNo.Size = 25;
			pAdvertisementNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvertisementNo);

			SqlParameter pAdvertisementDate=new SqlParameter();
			pAdvertisementDate.ParameterName="@p_dtAdvertisementDate";
			pAdvertisementDate.SqlDbType = SqlDbType.Date;
			pAdvertisementDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvertisementDate);

			SqlParameter pAdvertismentClosingDate=new SqlParameter();
			pAdvertismentClosingDate.ParameterName="@p_dtAdvertismentClosingDate";
			pAdvertismentClosingDate.SqlDbType = SqlDbType.Date;
			pAdvertismentClosingDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvertismentClosingDate);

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

			Advertisement objAdvertisement = new Advertisement();

			objAdvertisement.AdvertisementNo = pAdvertisementNo.Value.ToString();
			objAdvertisement.AdvertisementDate = DateTime.Parse(pAdvertisementDate.Value.ToString());
			objAdvertisement.AdvertismentClosingDate = DateTime.Parse(pAdvertismentClosingDate.Value.ToString());
			objAdvertisement.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objAdvertisement.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			
			objAdvertisement.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objAdvertisement.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			
			objAdvertisement.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objAdvertisement.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objAdvertisement.AdvID = advID;

			return objAdvertisement;
		}

		public DataTable GetAllAdvertisement(object advID, object advertisementNo,  object isActive, object branchID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAdvertisement", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(advID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvID",advID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvID",System.DBNull.Value);
			}
			if(advertisementNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strAdvertisementNo",advertisementNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strAdvertisementNo",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}
			if(branchID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID",branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID",System.DBNull.Value);
			}

			DataTable dtAdvertisement=new DataTable("Advertisement");

			dbAdapter.Fill(dtAdvertisement);

			return dtAdvertisement;
		}

		public void DeleteAdvertisement(Int32 advID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteAdvertisement", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


        /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nAdvID",advID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateAdvertisement(Advertisement objAdvertisement)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateAdvertisement", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nAdvID",objAdvertisement.AdvID);
			dbCom.Parameters.AddWithValue("@p_strAdvertisementNo",objAdvertisement.AdvertisementNo);
			dbCom.Parameters.AddWithValue("@p_dtAdvertisementDate",objAdvertisement.AdvertisementDate);
			dbCom.Parameters.AddWithValue("@p_dtAdvertismentClosingDate",objAdvertisement.AdvertismentClosingDate);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objAdvertisement.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objAdvertisement.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objAdvertisement.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objAdvertisement.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objAdvertisement.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objAdvertisement.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

        public string GenerateAdvertisementNo()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedAdvertisementNo", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
				
                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["AdNO"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public void InsertAdNewspaperMapping(AdvertisementNewspaperMapping adnewsMapping)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertAdvertNewspaperMapping", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@AdvID",adnewsMapping.AdvID);
            dbCom.Parameters.AddWithValue("@NewspaperID",adnewsMapping.NewspaperID);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy",adnewsMapping.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",adnewsMapping.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",adnewsMapping.InsertedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
        }

        public void UpdateBalanceFromPositionRequirement(int posreqID, int balance)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateBalanceFromPositionRequirement", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nPosReqId",posreqID);
            dbCom.Parameters.AddWithValue("@Positions",balance);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
        }

	#endregion 


    }
}
