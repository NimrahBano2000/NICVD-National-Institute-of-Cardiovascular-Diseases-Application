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
    public class MasterUoMDB
    {
		#region  Attributes 

		

		#endregion

		#region  Constructors 

		public MasterUoMDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public void InsertMasterUoM(MasterUoM objMasterUoM)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection; 
            SqlCommand dbCom = new SqlCommand("usp_InsertMasterUnitOfMeasure", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strMeasurementUnit", objMasterUoM.MeasurementUnit);
			dbCom.Parameters.AddWithValue("@p_strMeasurementDescription", objMasterUoM.MeasurementDescription);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterUoM.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterUoM.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objMasterUoM.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objMasterUoM.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterUoM.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterUoM.BranchId);

			/*Output Parameters*/
			//SqlParameter pUomID = new SqlParameter();
			//pUomID.ParameterName = "@p_nUomID";
			//pUomID.SqlDbType = SqlDbType.Int;
			//pUomID.Direction = ParameterDirection.Output;
			//dbCom.Parameters.Add(pUomID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			//objMasterUoM.UomID = Int32.Parse(pUomID.Value.ToString());

			//return Int32.Parse(pUomID.Value.ToString());
		}

		public MasterUoM GetMasterUoM(Int32 uomID)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterUnitOfMeasure", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUomID", uomID);

			/*Output Parameters*/
			SqlParameter pMeasurementUnit = new SqlParameter();
			pMeasurementUnit.ParameterName = "@p_strMeasurementUnit";
			pMeasurementUnit.SqlDbType = SqlDbType.VarChar;
			pMeasurementUnit.Size = 20;
			pMeasurementUnit.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pMeasurementUnit);

			SqlParameter pMeasurementDescription = new SqlParameter();
			pMeasurementDescription.ParameterName = "@p_strMeasurementDescription";
			pMeasurementDescription.SqlDbType = SqlDbType.VarChar;
			pMeasurementDescription.Size = 200;
			pMeasurementDescription.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pMeasurementDescription);


			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MasterUoM objMasterUoM = new MasterUoM();

			objMasterUoM.MeasurementUnit = pMeasurementUnit.Value.ToString();
			objMasterUoM.MeasurementDescription = pMeasurementDescription.Value.ToString();
			objMasterUoM.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterUoM.UomID = uomID;

			return objMasterUoM;
		}

		public DataTable GetAllMasterUoM(object uomID = null,object isActive = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterUnitOfMeasure", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (uomID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUomID", uomID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUomID", System.DBNull.Value);
			}
			
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			

			DataTable dtMasterUoM = new DataTable("MasterUoM");

			dbAdapter.Fill(dtMasterUoM);

			return dtMasterUoM;
		}

		public void DeleteMasterUoM(Int32 uomID)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterUoM", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUomID", uomID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMasterUoM(MasterUoM objMasterUoM)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterUnitOfMeasure", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUomID", objMasterUoM.UomID);
			dbCom.Parameters.AddWithValue("@p_strMeasurementUnit", objMasterUoM.MeasurementUnit);
			dbCom.Parameters.AddWithValue("@p_strMeasurementDescription", objMasterUoM.MeasurementDescription);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterUoM.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterUoM.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterUoM.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterUoM.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterUoM.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objMasterUoM.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion

	}
}
