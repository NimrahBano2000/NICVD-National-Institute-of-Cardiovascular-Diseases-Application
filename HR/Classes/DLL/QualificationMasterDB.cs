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
    public class QualificationMasterDB
    {
        #region  Methods 

        public void InsertQualificationMaster(QualificationMaster objQualificationMaster)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertQualificationMaster", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.Add("@p_strEducationLevel", objQualificationMaster.EducationLevel);
                dbCom.Parameters.Add("@p_nUniversityID", objQualificationMaster.UniversityID);
                dbCom.Parameters.Add("@p_strTerminal", objQualificationMaster.Terminal);
                //dbCom.Parameters.Add("@p_strUpdatedTerminal",objQualificationMaster.UpdatedTerminal);
                dbCom.Parameters.Add("@p_strTerminalIP", objQualificationMaster.TerminalIP);
                //dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objQualificationMaster.UpdatedTerminalIP);
                dbCom.Parameters.Add("@p_strCreatedBy", objQualificationMaster.CreatedBy);

                dbCom.Parameters.Add("@p_nBranchId", objQualificationMaster.BranchId);
                dbCom.Parameters.Add("@p_bIsActive", objQualificationMaster.IsActive);



                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

            }


        }

        public QualificationMaster GetQualificationMaster(Int32 educationID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetQualificationMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nEducationID", educationID);

            /*Output Parameters*/
            SqlParameter pEducationLevel = new SqlParameter();
            pEducationLevel.ParameterName = "@p_strEducationLevel";
            pEducationLevel.SqlDbType = SqlDbType.VarChar;
            pEducationLevel.Size = 50;
            pEducationLevel.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEducationLevel);

            //SqlParameter pUniversityID=new SqlParameter();
            //pUniversityID.ParameterName="@p_nUniversityID";
            //pUniversityID.SqlDbType = SqlDbType.Int;
            //pUniversityID.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUniversityID);

            //SqlParameter pTerminal=new SqlParameter();
            //pTerminal.ParameterName="@p_strTerminal";
            //pTerminal.SqlDbType = SqlDbType.NVarChar;
            //pTerminal.Size = 50;
            //pTerminal.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pTerminal);

            //SqlParameter pUpdatedTerminal=new SqlParameter();
            //pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
            //pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
            //pUpdatedTerminal.Size = 50;
            //pUpdatedTerminal.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedTerminal);

            //SqlParameter pTerminalIP=new SqlParameter();
            //pTerminalIP.ParameterName="@p_strTerminalIP";
            //pTerminalIP.SqlDbType = SqlDbType.NVarChar;
            //pTerminalIP.Size = 50;
            //pTerminalIP.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pTerminalIP);

            //SqlParameter pUpdatedTerminalIP=new SqlParameter();
            //pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
            //pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
            //pUpdatedTerminalIP.Size = 50;
            //pUpdatedTerminalIP.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedTerminalIP);

            //SqlParameter pCreatedBy=new SqlParameter();
            //pCreatedBy.ParameterName="@p_strCreatedBy";
            //pCreatedBy.SqlDbType = SqlDbType.NVarChar;
            //pCreatedBy.Size = 50;
            //pCreatedBy.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedBy);

            //SqlParameter pCreatedOn=new SqlParameter();
            //pCreatedOn.ParameterName="@p_dtCreatedOn";
            //pCreatedOn.SqlDbType = SqlDbType.DateTime;
            //pCreatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedOn);

            //SqlParameter pUpdatedBy=new SqlParameter();
            //pUpdatedBy.ParameterName="@p_strUpdatedBy";
            //pUpdatedBy.SqlDbType = SqlDbType.NVarChar;
            //pUpdatedBy.Size = 50;
            //pUpdatedBy.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedBy);

            //SqlParameter pUpdatedOn=new SqlParameter();
            //pUpdatedOn.ParameterName="@p_dtUpdatedOn";
            //pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            //pUpdatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedOn);

            SqlParameter pBranchId = new SqlParameter();
            pBranchId.ParameterName = "@p_nBranchId";
            pBranchId.SqlDbType = SqlDbType.SmallInt;
            pBranchId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchId);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            QualificationMaster objQualificationMaster = new QualificationMaster();

            objQualificationMaster.EducationLevel = pEducationLevel.Value.ToString();
            //objQualificationMaster.UniversityID = Int32.Parse(pUniversityID.Value.ToString());
            //objQualificationMaster.Terminal = pTerminal.Value.ToString();
            //objQualificationMaster.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
            //objQualificationMaster.TerminalIP = pTerminalIP.Value.ToString();
            //objQualificationMaster.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
            //objQualificationMaster.CreatedBy = pCreatedBy.Value.ToString();
            //objQualificationMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            //objQualificationMaster.UpdatedBy = pUpdatedBy.Value.ToString();
            //objQualificationMaster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objQualificationMaster.BranchId = Int16.Parse(pBranchId.Value.ToString());
            objQualificationMaster.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            objQualificationMaster.EducationID = educationID;

            return objQualificationMaster;
        }

        public DataTable GetAllQualificationMaster(object educationID = null, object educationLevel = null, object isActive = null, object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllQualificationMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (educationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEducationID", educationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEducationID", System.DBNull.Value);
            }
            if (educationLevel != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strEducationLevel", educationLevel);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strEducationLevel", System.DBNull.Value);
            }

            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", System.DBNull.Value);
            }

            DataTable dtQualificationMaster = new DataTable("QualificationMaster");

            dbAdapter.Fill(dtQualificationMaster);

            return dtQualificationMaster;
        }

        public void ToggleQualificationActive(QualificationMaster objQualificationMaster, bool isactive)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ToggleQualificationActive", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nEducationID", objQualificationMaster.EducationID);
            dbCom.Parameters.Add("@p_bIsActive", isactive);
            dbCom.Parameters.Add("@p_strUpdatedBy", objQualificationMaster.UpdatedBy);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateQualificationMaster(QualificationMaster objQualificationMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateQualificationMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nEducationID", objQualificationMaster.EducationID);
            dbCom.Parameters.Add("@p_strEducationLevel", objQualificationMaster.EducationLevel);
            //dbCom.Parameters.Add("@p_nUniversityID",objQualificationMaster.UniversityID);
            dbCom.Parameters.Add("@p_strUpdatedTerminal", objQualificationMaster.UpdatedTerminal);
            dbCom.Parameters.Add("@p_strUpdatedTerminalIP", objQualificationMaster.UpdatedTerminalIP);
            dbCom.Parameters.Add("@p_strUpdatedBy", objQualificationMaster.UpdatedBy);
            dbCom.Parameters.Add("@p_nBranchId", objQualificationMaster.BranchId);
            dbCom.Parameters.Add("@p_bIsActive", objQualificationMaster.IsActive);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }
}
