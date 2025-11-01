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
    public class AllowanceMasterDB
    {
        #region  Methods 

		public void InsertAllowanceMaster(AllowanceMaster objAllowanceMaster)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertAllowanceMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_strAllowanceName",objAllowanceMaster.AllowanceName);
			dbCom.Parameters.Add("@p_byAllowanceTypeId",objAllowanceMaster.AllowanceTypeId);
			dbCom.Parameters.Add("@p_bIsActive",objAllowanceMaster.IsActive);
			dbCom.Parameters.Add("@p_nSessionID_Create", objAllowanceMaster.SessionID_Create);
			

			
				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
		}

		public AllowanceMaster GetAllowanceMaster(Int32 allowanceId)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetAllowanceMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nAllowanceId",allowanceId);

			/*Output Parameters*/
			SqlParameter pAllowanceName=new SqlParameter();
			pAllowanceName.ParameterName="@p_strAllowanceName";
			pAllowanceName.SqlDbType = SqlDbType.VarChar;
			pAllowanceName.Size = 50;
			pAllowanceName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAllowanceName);

			SqlParameter pAllowanceTypeId=new SqlParameter();
			pAllowanceTypeId.ParameterName="@p_byAllowanceTypeId";
			pAllowanceTypeId.SqlDbType = SqlDbType.TinyInt;
			pAllowanceTypeId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAllowanceTypeId);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			AllowanceMaster objAllowanceMaster = new AllowanceMaster();

			objAllowanceMaster.AllowanceName = pAllowanceName.Value.ToString();
			objAllowanceMaster.AllowanceTypeId = Byte.Parse(pAllowanceTypeId.Value.ToString());
			objAllowanceMaster.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objAllowanceMaster.AllowanceId = allowanceId;

			return objAllowanceMaster;
		}

		public DataTable GetAllAllowanceMaster(object allowanceTypeId=null, object isActive=null, object allowanceName=null)
		{

			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllAllowanceMaster", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

		
			if(allowanceTypeId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byAllowanceTypeId",allowanceTypeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byAllowanceTypeId",System.DBNull.Value);
			}
			if(allowanceName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strAllowanceName",allowanceName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strAllowanceName",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
			}

			DataTable dtAllowanceMaster=new DataTable("AllowanceMaster");

			dbAdapter.Fill(dtAllowanceMaster);

			return dtAllowanceMaster;
		}

		public void ToggleActiveAllowanceMaster(AllowanceMaster objAllowanceMaster)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			
			SqlCommand dbCom = new SqlCommand("usp_ToggleActiveAllowanceMaster", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nAllowanceId", objAllowanceMaster.AllowanceId);
			//dbCom.Parameters.Add("@p_strAllowanceName", objAllowanceMaster.AllowanceName);
			//dbCom.Parameters.Add("@p_byAllowanceTypeId", objAllowanceMaster.AllowanceTypeId);
			dbCom.Parameters.Add("@p_bIsActive", objAllowanceMaster.IsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public DateTime GetLastPayrollDate()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("hrsp_GetLastPayrollDate", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;

            /*Input Parameters*/

            SqlParameter plastDate=new SqlParameter();
            plastDate.ParameterName="@LastDate";
            plastDate.SqlDbType = SqlDbType.DateTime;
            plastDate.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(plastDate);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            var ret = DateTime.Parse(plastDate.Value.ToString());

			return ret;	
			
        }

		#endregion

	}
}
