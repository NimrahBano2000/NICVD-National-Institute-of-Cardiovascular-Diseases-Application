using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class HRHRMasterDataDB
    {
        #region  Methods 

		public HRMasterData GetHRMasterData(String property)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetHRMasterData", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strProperty",property);

            /*Output Parameters*/
		

			SqlParameter pValue=new SqlParameter();
			pValue.ParameterName="@p_strValue";
			pValue.SqlDbType = SqlDbType.VarChar;
			pValue.Size = 5;
			pValue.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pValue);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            HRMasterData objHRMasterData = new HRMasterData();

			objHRMasterData.Value = pValue.Value.ToString();
			objHRMasterData.Property = property;

			return objHRMasterData;
		}

		public DataTable GetAllHRMasterData()
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllHRMasterData", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
			

			DataTable dtHRMasterData=new DataTable("HRMasterData");

			dbAdapter.Fill(dtHRMasterData);

			return dtHRMasterData;
		}

        public List<int> GetSeniorDocDesignations()
        {
            List<int> designationList = new List<int>();
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_GetAllSeniorDocDesignations", dbConn);
            dbCom.CommandType =CommandType.StoredProcedure;
			
            dbConn.Open();
            SqlDataReader reader = dbCom.ExecuteReader();

            while (reader.Read())
            {
                int value = reader.GetInt32(1);
                designationList.Add(value);
            }

            reader.Close();
            dbConn.Close();

            return designationList;
        }

        public List<int>  GetJuniorDocDesignations()
        { 
            List<int> designationList = new List<int>();
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_GetAllJuniorDocDesignations", dbConn);
            dbCom.CommandType =CommandType.StoredProcedure;
			
            
            dbConn.Open();
            SqlDataReader reader = dbCom.ExecuteReader();

            while (reader.Read())
            {
                int value = reader.GetInt32(1);
                designationList.Add(value);
            }

            reader.Close();
            dbConn.Close();

            return designationList;

        }

	#endregion 

    }
}
