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
    public class DesignationMasterDB
    {
        #region  Attributes 

        private SqlConnection m_strconnection = null;

        #endregion

        #region  Constructors 

        public DesignationMasterDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public void InsertDesignationMaster(DesignationMaster objDesignationMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertDesignationMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_strDesignation", objDesignationMaster.Designation);
            dbCom.Parameters.Add("@p_bisActive", objDesignationMaster.IsActive);
            dbCom.Parameters.Add("@p_nSessionID_Create", objDesignationMaster.SessionID_Create);
            dbCom.Parameters.Add("@p_nBranchID", objDesignationMaster.BranchID);



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public DesignationMaster GetDesignationMaster(Int32 designationID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetDesignationMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nDesignationID", designationID);

            /*Output Parameters*/
            SqlParameter pDesignation = new SqlParameter();
            pDesignation.ParameterName = "@p_strDesignation";
            pDesignation.SqlDbType = SqlDbType.VarChar;
            pDesignation.Size = 75;
            pDesignation.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDesignation);

            SqlParameter pisActive = new SqlParameter();
            pisActive.ParameterName = "@p_bisActive";
            pisActive.SqlDbType = SqlDbType.Bit;
            pisActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisActive);

            SqlParameter pCreatedOn = new SqlParameter();
            pCreatedOn.ParameterName = "@p_dtCreatedOn";
            pCreatedOn.SqlDbType = SqlDbType.DateTime;
            pCreatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCreatedOn);

            SqlParameter pSessionID_Create = new SqlParameter();
            pSessionID_Create.ParameterName = "@p_nSessionID_Create";
            pSessionID_Create.SqlDbType = SqlDbType.Int;
            pSessionID_Create.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Create);

            SqlParameter pUpdatedOn = new SqlParameter();
            pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
            pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            pUpdatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedOn);

            SqlParameter pSessionID_Update = new SqlParameter();
            pSessionID_Update.ParameterName = "@p_strSessionID_Update";
            pSessionID_Update.SqlDbType = SqlDbType.VarChar;
            pSessionID_Update.Size = 25;
            pSessionID_Update.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Update);

            SqlParameter pBranchID = new SqlParameter();
            pBranchID.ParameterName = "@p_nBranchID";
            pBranchID.SqlDbType = SqlDbType.SmallInt;
            pBranchID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            DesignationMaster objDesignationMaster = new DesignationMaster();

            objDesignationMaster.Designation = pDesignation.Value.ToString();
            objDesignationMaster.IsActive = Boolean.Parse(pisActive.Value.ToString());
            objDesignationMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            objDesignationMaster.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
            objDesignationMaster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objDesignationMaster.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
            objDesignationMaster.BranchID = Int16.Parse(pBranchID.Value.ToString());
            objDesignationMaster.DesignationID = designationID;

            return objDesignationMaster;
        }

        public DataTable GetAllDesignationMaster(object designationID = null, object designation = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDesignationMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (designationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationID", designationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationID", System.DBNull.Value);
            }
            if (designation != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", designation);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }


            DataTable dtDesignationMaster = new DataTable("DesignationMaster");

            dbAdapter.Fill(dtDesignationMaster);

            return dtDesignationMaster;
        }


        public void UpdateDesignationMaster(DesignationMaster objDesignationMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateDesignationMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nDesignationID", objDesignationMaster.DesignationID);
            dbCom.Parameters.Add("@p_strDesignation", objDesignationMaster.Designation);
            dbCom.Parameters.Add("@p_bisActive", objDesignationMaster.IsActive);

            dbCom.Parameters.Add("@p_dtUpdatedOn", objDesignationMaster.UpdatedOn);
            dbCom.Parameters.Add("@p_strSessionID_Update", objDesignationMaster.SessionID_Update);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }
}
