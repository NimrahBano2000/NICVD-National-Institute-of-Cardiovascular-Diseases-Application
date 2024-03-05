using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class MasterGenericMapDB
    {
		
		#region  Constructors 

		public MasterGenericMapDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterGenericSetup(MasterGenericMap objMasterGenericSetup)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertMasterGenericSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strGenericName", objMasterGenericSetup.GenericName);
			dbCom.Parameters.AddWithValue("@p_strCategoryID", objMasterGenericSetup.CategoryID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterGenericSetup.IsActive);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterGenericSetup.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterGenericSetup.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterGenericSetup.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterGenericSetup.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterGenericSetup.BranchId);
			
			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public MasterGenericMap GetMasterGenericSetup(Int32 genericID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterGenericSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nGenericID", genericID);

			/*Output Parameters*/
			SqlParameter pGenericName = new SqlParameter();
			pGenericName.ParameterName = "@p_strGenericName";
			pGenericName.SqlDbType = SqlDbType.NVarChar;
			pGenericName.Size = 100;
			pGenericName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pGenericName);

            /*Output Parameters*/
            SqlParameter pCategoryName = new SqlParameter();
            pCategoryName.ParameterName = "@CategoryName";
            pCategoryName.SqlDbType = SqlDbType.NVarChar;
            pCategoryName.Size = 100;
			pCategoryName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCategoryName);

			SqlParameter pCategoryCode = new SqlParameter();
			pCategoryCode.ParameterName = "@p_strCategoryID";
			pCategoryCode.SqlDbType = SqlDbType.Int;
			pCategoryCode.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCategoryCode);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            MasterGenericMap objMasterGenericSetup = new MasterGenericMap();

			objMasterGenericSetup.GenericName = pGenericName.Value.ToString();
            objMasterGenericSetup.CategoryName = pCategoryName.Value.ToString();
			objMasterGenericSetup.CategoryID = Int32.Parse(pCategoryCode.Value.ToString());
			objMasterGenericSetup.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterGenericSetup.GenericID = genericID;

			return objMasterGenericSetup;
		}

		public DataTable GetAllMasterGenericSetup(object genericID=null,
            object categoryId = null,
            object isActive = null,
            object branchId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterGenericSetup", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (genericID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
			}
			
			if (categoryId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCategoryID", categoryId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCategoryID", System.DBNull.Value);
			}
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			if (branchId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
			}

			DataTable dtMasterGenericSetup = new DataTable("MasterGenericSetup");

			dbAdapter.Fill(dtMasterGenericSetup);

			return dtMasterGenericSetup;
		}

		public void DeleteMasterGenericSetup(Int32 genericID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterGenericSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nGenericID", genericID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMasterGenericSetup(MasterGenericMap objMasterGenericSetup)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterGenericSetup", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nGenericID", objMasterGenericSetup.GenericID);
			dbCom.Parameters.AddWithValue("@p_strGenericName", objMasterGenericSetup.GenericName);
			dbCom.Parameters.AddWithValue("@p_strCategoryID", objMasterGenericSetup.CategoryID);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterGenericSetup.IsActive);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterGenericSetup.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterGenericSetup.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterGenericSetup.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterGenericSetup.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterGenericSetup.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public DataTable GetInventorybyGeneric(object genericID = null,
            object lotNo = null,
            object expFromdate = null,
            object expTodate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptInventorybyGeneric", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (genericID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", genericID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGenericID", System.DBNull.Value);
            }

            if (lotNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLotNo", lotNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLotNo", System.DBNull.Value);
            }
            if (expFromdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtExpFromDate", expFromdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtExpFromDate", System.DBNull.Value);
            }
            if (expTodate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtExpToDate", expTodate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtExpToDate", System.DBNull.Value);
            }

            DataTable dtInventorybyGeneric = new DataTable("InventorybyGeneric");

            dbAdapter.Fill(dtInventorybyGeneric);

            return dtInventorybyGeneric;
        }

        #endregion

    }
}
