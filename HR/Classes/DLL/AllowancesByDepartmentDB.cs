using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class AllowancesByDepartmentDB
    {
        SqlConnection dbConn = Connection.HMSConnection;

        public string InsertDepartmentalAllowance(AllowancesByDepartment objAllowancesByDepartment)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlCommand dbCom = new SqlCommand("usp_InsertAllowancesByDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nAllowanceId", objAllowancesByDepartment.AllowanceId);
            dbCom.Parameters.Add("@p_nDepartmentId", objAllowancesByDepartment.DepartmentId);
            dbCom.Parameters.Add("@p_bIsPercentage", objAllowancesByDepartment.IsPercentage);
            dbCom.Parameters.Add("@p_bIsCalulatedOnGross", objAllowancesByDepartment.isCalulatedOnGross);
            dbCom.Parameters.Add("@p_nValue", objAllowancesByDepartment.Value);
            dbCom.Parameters.Add("@p_dtAffectedDate", objAllowancesByDepartment.AffectedDate);
            if (objAllowancesByDepartment.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByDepartment.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
            dbCom.Parameters.Add("@p_nSessionID_Create", objAllowancesByDepartment.SessionID_Create);
            dbCom.Parameters.Add("@p_dtCreatedOn", objAllowancesByDepartment.CreatedOn);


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

        public AllowancesByDepartment GetAllowancesByDepartment(Int32 id)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_GetAllowancesByDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            /*Output Parameters*/
            SqlParameter pAllowanceId = new SqlParameter();
            pAllowanceId.ParameterName = "@p_nAllowanceId";
            pAllowanceId.SqlDbType = SqlDbType.Int;
            pAllowanceId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pAllowanceId);

            SqlParameter pDepartmentID = new SqlParameter();
            pDepartmentID.ParameterName = "@p_nDepartmentId";
            pDepartmentID.SqlDbType = SqlDbType.Int;
            pDepartmentID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDepartmentID);

            SqlParameter pIsPercentage = new SqlParameter();
            pIsPercentage.ParameterName = "@p_bIsPercentage";
            pIsPercentage.SqlDbType = SqlDbType.Bit;
            pIsPercentage.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsPercentage);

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


            SqlParameter pExpiryDate = new SqlParameter();
            pExpiryDate.ParameterName = "@p_dtExpiryDate";
            pExpiryDate.SqlDbType = SqlDbType.DateTime;
            pExpiryDate.Direction = ParameterDirection.Output;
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


            SqlParameter pIsCalulatedOnGross = new SqlParameter();
            pIsCalulatedOnGross.ParameterName = "@p_bIsCalulatedOnGross";
            pIsCalulatedOnGross.SqlDbType = SqlDbType.Bit;
            pIsCalulatedOnGross.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsCalulatedOnGross);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            AllowancesByDepartment objAllowancesByDepartment = new AllowancesByDepartment();

            objAllowancesByDepartment.AllowanceId = Int32.Parse(pAllowanceId.Value.ToString());
            objAllowancesByDepartment.DepartmentId = Int32.Parse(pDepartmentID.Value.ToString());
            objAllowancesByDepartment.IsPercentage = Boolean.Parse(pIsPercentage.Value.ToString());
            objAllowancesByDepartment.Value = Int32.Parse(pValue.Value.ToString());
            objAllowancesByDepartment.AffectedDate = DateTime.Parse(pAffectedDate.Value.ToString());
            objAllowancesByDepartment.ExpirtyDate = DateTime.Parse(pExpiryDate.Value.ToString());
            objAllowancesByDepartment.isCalulatedOnGross = Boolean.Parse(pIsCalulatedOnGross.Value.ToString());
            //objAllowancesByDepartment.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
            //objAllowancesByDepartment.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            //objAllowancesByDepartment.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
            //objAllowancesByDepartment.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objAllowancesByDepartment.Id = id;

            return objAllowancesByDepartment;
        }

        public DataTable GetAllAllowancesByDepartment(object id = null,
                                           object allowanceId = null,
                                           object departmentId = null,
                                           object affectedDate = null,
                                           object expiryDate = null,
                                           object fromDate = null,
                                           object toDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllAllowancesByDepartment", dbConn);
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
            if (departmentId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId", departmentId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId", System.DBNull.Value);
            }

            if (affectedDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate", affectedDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtAffectedDate", System.DBNull.Value);
            }
            if (expiryDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate", expiryDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate", System.DBNull.Value);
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


            DataTable dtAllowancesByDepartment = new DataTable("AllowancesByDepartment");

            dbAdapter.Fill(dtAllowancesByDepartment);

            return dtAllowancesByDepartment;
        }

        public void DeleteAllowancesByDepartment(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_DeleteAllowancesByDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public string UpdateAllowancesByDepartment(AllowancesByDepartment objAllowancesByDepartment)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_UpdateAllowancesByDepartment", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", objAllowancesByDepartment.Id);
            dbCom.Parameters.Add("@p_nAllowanceId", objAllowancesByDepartment.AllowanceId);
            dbCom.Parameters.Add("@p_nDepartmentId", objAllowancesByDepartment.DepartmentId);
            dbCom.Parameters.Add("@p_bIsPercentage", objAllowancesByDepartment.IsPercentage);
            dbCom.Parameters.Add("@p_bIsCalulatedOnGross", objAllowancesByDepartment.isCalulatedOnGross);
            dbCom.Parameters.Add("@p_nValue", objAllowancesByDepartment.Value);
            dbCom.Parameters.Add("@p_dtAffectedDate", objAllowancesByDepartment.AffectedDate);
            if (objAllowancesByDepartment.ExpirtyDate != null)
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", objAllowancesByDepartment.ExpirtyDate);
            }
            else
            {
                dbCom.Parameters.Add("@p_dtExpiryDate", DBNull.Value);
            }
            dbCom.Parameters.Add("@p_nSessionID_Update", objAllowancesByDepartment.SessionID_Update);
            dbCom.Parameters.Add("@p_dtUpdatedOn", objAllowancesByDepartment.UpdatedOn);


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

    }
}
