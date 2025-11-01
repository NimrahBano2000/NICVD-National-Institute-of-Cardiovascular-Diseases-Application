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
    public class CompanyMasterDB
    {
        #region  Methods 

        public void InsertCompanyMaster(CompanyMaster objCompanyMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertCompanyMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_strCompanyName", objCompanyMaster.CompanyName);
            dbCom.Parameters.Add("@p_bIsActive", objCompanyMaster.IsActive);
            dbCom.Parameters.Add("@p_nCreatedBy", objCompanyMaster.CreatedBy);
            dbCom.Parameters.Add("@p_strInsertedTerminal", objCompanyMaster.InsertedTerminal);
            dbCom.Parameters.Add("@p_strInsertedTerminalIP", objCompanyMaster.InsertedTerminalIP);


            /*Output Parameters*/
            //SqlParameter pCompanyID=new SqlParameter();
            //pCompanyID.ParameterName="@p_nCompanyID";
            //pCompanyID.SqlDbType = SqlDbType.SmallInt;
            //pCompanyID.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCompanyID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public CompanyMaster GetCompanyMaster(Int16 companyID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetCompanyMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nCompanyID", companyID);

            /*Output Parameters*/
            SqlParameter pCompanyName = new SqlParameter();
            pCompanyName.ParameterName = "@p_strCompanyName";
            pCompanyName.SqlDbType = SqlDbType.VarChar;
            pCompanyName.Size = 100;
            pCompanyName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCompanyName);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            //SqlParameter pCreatedBy=new SqlParameter();
            //pCreatedBy.ParameterName="@p_nCreatedBy";
            //pCreatedBy.SqlDbType = SqlDbType.Int;
            //pCreatedBy.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedBy);

            //SqlParameter pCreatedOn=new SqlParameter();
            //pCreatedOn.ParameterName="@p_dtCreatedOn";
            //pCreatedOn.SqlDbType = SqlDbType.DateTime;
            //pCreatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedOn);

            //SqlParameter pUpdatedBy=new SqlParameter();
            //pUpdatedBy.ParameterName="@p_nUpdatedBy";
            //pUpdatedBy.SqlDbType = SqlDbType.Int;
            //pUpdatedBy.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedBy);

            //SqlParameter pUpdatedOn=new SqlParameter();
            //pUpdatedOn.ParameterName="@p_dtUpdatedOn";
            //pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            //pUpdatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedOn);

            //SqlParameter pInsertedTerminal=new SqlParameter();
            //pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
            //pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
            //pInsertedTerminal.Size = 50;
            //pInsertedTerminal.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pInsertedTerminal);

            //SqlParameter pUpdatedTerminal=new SqlParameter();
            //pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
            //pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
            //pUpdatedTerminal.Size = 50;
            //pUpdatedTerminal.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedTerminal);

            //SqlParameter pInsertedTerminalIP=new SqlParameter();
            //pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
            //pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
            //pInsertedTerminalIP.Size = 50;
            //pInsertedTerminalIP.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pInsertedTerminalIP);

            //SqlParameter pUpdatedTerminalIP=new SqlParameter();
            //pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
            //pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
            //pUpdatedTerminalIP.Size = 25;
            //pUpdatedTerminalIP.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            CompanyMaster objCompanyMaster = new CompanyMaster();

            objCompanyMaster.CompanyName = pCompanyName.Value.ToString();
            objCompanyMaster.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            //objCompanyMaster.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
            //objCompanyMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            //objCompanyMaster.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
            //objCompanyMaster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            //objCompanyMaster.InsertedTerminal = pInsertedTerminal.Value.ToString();
            //objCompanyMaster.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
            //objCompanyMaster.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
            //objCompanyMaster.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
            objCompanyMaster.CompanyID = companyID;

            return objCompanyMaster;
        }

        public DataTable GetAllCompanyMaster(object companyID = null, object companyName = null, object isActive = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllCompanyMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (companyID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nCompanyID", companyID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nCompanyID", System.DBNull.Value);
            }
            if (companyName != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strCompanyName", companyName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strCompanyName", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", System.DBNull.Value);
            }


            DataTable dtCompanyMaster = new DataTable("CompanyMaster");

            dbAdapter.Fill(dtCompanyMaster);

            return dtCompanyMaster;
        }

        public void ToggleCompanyStatus(CompanyMaster objCompanyMaster, bool isActive)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ToggleCompanyStatus", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nCompanyID", objCompanyMaster.CompanyID);
            dbCom.Parameters.Add("@p_bIsActive", isActive);

            dbCom.Parameters.Add("@p_nUpdatedBy", objCompanyMaster.UpdatedBy);
            dbCom.Parameters.Add("@p_strUpdatedTerminal", objCompanyMaster.UpdatedTerminal);
            dbCom.Parameters.Add("@p_strUpdatedTerminalIP", objCompanyMaster.UpdatedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateCompanyMaster(CompanyMaster objCompanyMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateCompanyMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nCompanyID", objCompanyMaster.CompanyID);
            dbCom.Parameters.Add("@p_strCompanyName", objCompanyMaster.CompanyName);
            dbCom.Parameters.Add("@p_bIsActive", objCompanyMaster.IsActive);
            dbCom.Parameters.Add("@p_nUpdatedBy", objCompanyMaster.UpdatedBy);
            dbCom.Parameters.Add("@p_strUpdatedTerminal", objCompanyMaster.UpdatedTerminal);
            dbCom.Parameters.Add("@p_strUpdatedTerminalIP", objCompanyMaster.UpdatedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }
}
