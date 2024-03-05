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
    public class MasterItemCategoryDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MasterItemCategoryDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods

        public int ReturnCategoryID(string categoryCode)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GetItemCategoryID", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.Parameters.AddWithValue("@p_strCategoryCode", categoryCode);
                dbConn.Open();
                int id = Convert.ToInt32( dbCom.ExecuteScalar());
                dbConn.Close();
                return id;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return 0;
            }
        }
		public void InsertMasterItemCategory(MasterItemCategory objMasterItemCategory)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertMasterItemCategory", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;
			
			/*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strCategoryCode", objMasterItemCategory.CategoryCode);
			dbCom.Parameters.AddWithValue("@p_strCategoryName", objMasterItemCategory.CategoryName);
			dbCom.Parameters.AddWithValue("@p_nParentId", objMasterItemCategory.ParentId);
			dbCom.Parameters.AddWithValue("@p_bisParent", objMasterItemCategory.IsTransaction);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterItemCategory.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterItemCategory.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterItemCategory.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterItemCategory.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemCategory.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemCategory.BranchId);

            /*Output Parameters*/
            //SqlParameter pId = new SqlParameter();
            //pId.ParameterName = "@p_nId";
            //pId.SqlDbType = SqlDbType.Int;
            //pId.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            //objMasterItemCategory.Id = Int32.Parse(pId.Value.ToString());

            //return Int32.Parse(pId.Value.ToString());
		}

		public MasterItemCategory GetMasterItemCategory(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterItemCategory", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			/*Output Parameters*/
			SqlParameter pCategoryName = new SqlParameter();
			pCategoryName.ParameterName = "@p_strCategoryName";
			pCategoryName.SqlDbType = SqlDbType.NVarChar;
			pCategoryName.Size = 100;
			pCategoryName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCategoryName);

            SqlParameter pCategoryCode = new SqlParameter();
            pCategoryCode.ParameterName = "@p_strCategoryCode";
            pCategoryCode.SqlDbType = SqlDbType.NVarChar;
            pCategoryCode.Size = 100;
            pCategoryCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCategoryCode);

			SqlParameter pParentId = new SqlParameter();
			pParentId.ParameterName = "@p_nParentId";
			pParentId.SqlDbType = SqlDbType.Int;
			pParentId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pParentId);

			SqlParameter pisParent = new SqlParameter();
			pisParent.ParameterName = "@p_bisParent";
			pisParent.SqlDbType = SqlDbType.Bit;
			pisParent.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pisParent);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MasterItemCategory objMasterItemCategory = new MasterItemCategory();
            
			objMasterItemCategory.CategoryName = pCategoryName.Value.ToString();
            objMasterItemCategory.CategoryCode = pCategoryCode.Value.ToString();
			objMasterItemCategory.ParentId = Int32.Parse(pParentId.Value.ToString());
			objMasterItemCategory.IsTransaction = Boolean.Parse(pisParent.Value.ToString());
			objMasterItemCategory.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterItemCategory.Id = id;

			return objMasterItemCategory;
		}

		public DataTable GetAllMasterItemCategory(object id=null, object categoryCode=null, object parentId = null, object isParent = null,object isActive = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterItemCategory", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			if (categoryCode != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCategoryCode", categoryCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCategoryCode", System.DBNull.Value);
			}
			if (parentId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentId", parentId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentId", System.DBNull.Value);
			}
			if (isParent != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisParent", isParent);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisParent", System.DBNull.Value);
			}
			
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			

			DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

			dbAdapter.Fill(dtMasterItemCategory);

			return dtMasterItemCategory;
		}

		public void DeleteMasterItemCategory(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterItemCategory", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMasterItemCategory(MasterItemCategory objMasterItemCategory)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterItemCategory", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objMasterItemCategory.Id);
			dbCom.Parameters.AddWithValue("@p_strCategoryName", objMasterItemCategory.CategoryName);
			dbCom.Parameters.AddWithValue("@p_nParentId", objMasterItemCategory.ParentId);
			dbCom.Parameters.AddWithValue("@p_bisParent", objMasterItemCategory.IsTransaction);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterItemCategory.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterItemCategory.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterItemCategory.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterItemCategory.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterItemCategory.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterItemCategory.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion

	}
}
