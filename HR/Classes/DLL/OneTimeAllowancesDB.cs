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
    public class OneTimeAllowancesDB
    {
        SqlConnection dbConn = Connection.HMSConnection;
        #region  Methods 

        public string InsertOneTimeAllowances(OneTimeAllowances objOneTimeAllowances)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlCommand dbCom = new SqlCommand("usp_InsertAllowancesByAdhoc", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nAllowanceId", objOneTimeAllowances.AllowanceId);
            dbCom.Parameters.Add("@p_nEmployeeId", objOneTimeAllowances.EmployeeId);
            dbCom.Parameters.Add("@p_bIsPercentage", objOneTimeAllowances.IsPercentage);
            dbCom.Parameters.Add("@p_bIsCalulatedOnGross ", objOneTimeAllowances.isCalulatedOnGross);
            dbCom.Parameters.Add("@p_nValue", objOneTimeAllowances.Value);
            dbCom.Parameters.Add("@p_dtAffectedDate", objOneTimeAllowances.AffectedDate);
            dbCom.Parameters.Add("@p_nSessionID_Create", objOneTimeAllowances.SessionID_Create);
            dbCom.Parameters.Add("@p_dtCreatedOn", objOneTimeAllowances.CreatedOn);


            /*Output Parameters*/
            SqlParameter pMessage = new SqlParameter();
            pMessage.ParameterName = "@MessageText";
            pMessage.SqlDbType = SqlDbType.VarChar;
            pMessage.Size = 120;
            pMessage.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMessage);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            return pMessage.Value.ToString();

        }

        public OneTimeAllowances GetOneTimeAllowances(Int32 id)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_GetAllowancesByAdhoc", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            /*Output Parameters*/
            SqlParameter pAllowanceId = new SqlParameter();
            pAllowanceId.ParameterName = "@p_nAllowanceId";
            pAllowanceId.SqlDbType = SqlDbType.Int;
            pAllowanceId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pAllowanceId);

            SqlParameter pEmployeeId = new SqlParameter();
            pEmployeeId.ParameterName = "@p_nEmployeeId";
            pEmployeeId.SqlDbType = SqlDbType.Int;
            pEmployeeId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeId);

            SqlParameter pIsPercentage = new SqlParameter();
            pIsPercentage.ParameterName = "@p_bIsPercentage";
            pIsPercentage.SqlDbType = SqlDbType.Bit;
            pIsPercentage.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsPercentage);

            SqlParameter pIsCalulatedOnGross = new SqlParameter();
            pIsCalulatedOnGross.ParameterName = "@p_bIsCalulatedOnGross";
            pIsCalulatedOnGross.SqlDbType = SqlDbType.Bit;
            pIsCalulatedOnGross.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsCalulatedOnGross);


            SqlParameter pValue = new SqlParameter();
            pValue.ParameterName = "@p_nValue";
            pValue.SqlDbType = SqlDbType.Int;
            pValue.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pValue);

            SqlParameter pAffectedDate = new SqlParameter();
            pAffectedDate.ParameterName = "@p_dtAffectedDate";
            pAffectedDate.SqlDbType = SqlDbType.DateTime;
            pAffectedDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pAffectedDate);

            //SqlParameter pSessionID_Create=new SqlParameter();
            //pSessionID_Create.ParameterName="@p_nSessionID_Create";
            //pSessionID_Create.SqlDbType = SqlDbType.Int;
            //pSessionID_Create.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pSessionID_Create);

            //SqlParameter pCreatedOn=new SqlParameter();
            //pCreatedOn.ParameterName="@p_dtCreatedOn";
            //pCreatedOn.SqlDbType = SqlDbType.DateTime;
            //pCreatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedOn);

            //SqlParameter pSessionID_Update=new SqlParameter();
            //pSessionID_Update.ParameterName="@p_nSessionID_Update";
            //pSessionID_Update.SqlDbType = SqlDbType.Int;
            //pSessionID_Update.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pSessionID_Update);

            //SqlParameter pUpdatedOn=new SqlParameter();
            //pUpdatedOn.ParameterName="@p_dtUpdatedOn";
            //pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            //pUpdatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            OneTimeAllowances objOneTimeAllowances = new OneTimeAllowances();

            objOneTimeAllowances.AllowanceId = Int32.Parse(pAllowanceId.Value.ToString());
            objOneTimeAllowances.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString());
            objOneTimeAllowances.IsPercentage = Boolean.Parse(pIsPercentage.Value.ToString());
            objOneTimeAllowances.isCalulatedOnGross = Boolean.Parse(pIsCalulatedOnGross.Value.ToString());
            objOneTimeAllowances.Value = Int32.Parse(pValue.Value.ToString());
            objOneTimeAllowances.AffectedDate = DateTime.Parse(pAffectedDate.Value.ToString());
            //objOneTimeAllowances.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
            //objOneTimeAllowances.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            //objOneTimeAllowances.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
            //objOneTimeAllowances.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objOneTimeAllowances.Id = id;

            return objOneTimeAllowances;
        }

        public DataTable GetAllOneTimeAllowances(object id = null,
                                           object allowanceId = null,
                                           object employeeId = null,
                                           object affectedDate = null,
                                           object fromDate = null,
                                           object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllAllowancesByAdhoc", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nId", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nId", System.DBNull.Value);
            }
            if (allowanceId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nAllowanceId", allowanceId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nAllowanceId", System.DBNull.Value);
            }
            if (employeeId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeId", employeeId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeId", System.DBNull.Value);
            }

            if (affectedDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate", affectedDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate", System.DBNull.Value);
            }


            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtFromDate", System.DBNull.Value);
            }


            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtToDate", System.DBNull.Value);
            }


            DataTable dtOneTimeAllowances = new DataTable("OneTimeAllowances");

            dbAdapter.Fill(dtOneTimeAllowances);

            return dtOneTimeAllowances;
        }

        public void DeleteOneTimeAllowances(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_DeleteOneTimeAllowances", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public string UpdateOneTimeAllowances(OneTimeAllowances objOneTimeAllowances)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_UpdateAllowancesByAdhoc", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", objOneTimeAllowances.Id);
            dbCom.Parameters.Add("@p_nAllowanceId", objOneTimeAllowances.AllowanceId);
            dbCom.Parameters.Add("@p_nEmployeeId", objOneTimeAllowances.EmployeeId);
            dbCom.Parameters.Add("@p_bIsPercentage", objOneTimeAllowances.IsPercentage);
            dbCom.Parameters.Add("@p_bIsCalulatedOnGross", objOneTimeAllowances.isCalulatedOnGross);
            dbCom.Parameters.Add("@p_nValue", objOneTimeAllowances.Value);
            dbCom.Parameters.Add("@p_dtAffectedDate", objOneTimeAllowances.AffectedDate);
            dbCom.Parameters.Add("@p_nSessionID_Update", objOneTimeAllowances.SessionID_Update);
            dbCom.Parameters.Add("@p_dtUpdatedOn", objOneTimeAllowances.UpdatedOn);


            /*Output Parameters*/
            SqlParameter pMessage = new SqlParameter();
            pMessage.ParameterName = "@MessageText";
            pMessage.SqlDbType = SqlDbType.VarChar;
            pMessage.Size = 120;
            pMessage.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMessage);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            return pMessage.Value.ToString();
        }

        #endregion

    }
}
