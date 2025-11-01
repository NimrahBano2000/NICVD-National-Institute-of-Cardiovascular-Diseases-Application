using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Utilities;

namespace HRMS
{
    public class ReportAuditsDB
    {
        #region  Attributes

        private SqlConnection m_strconnection = null;

        #endregion

        #region  Constructors

        public ReportAuditsDB()
        {

        }

        #endregion

        #region  Properties

        #endregion

        #region  Methods

        public Int32 InsertReportAudits(ReportAudits objReportAudits)
        {
            
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;


            //SqlConnection dbConn = Connection.FACEIDConnectionString;
           // SqlConnection dbConn = new SqlConnection(Helper.GetDBSecurityConnectionString());
            SqlCommand dbCom = new SqlCommand("usp_InsertReportAudits", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nUserID", objReportAudits.UserID);
            dbCom.Parameters.Add("@p_nEmpID", objReportAudits.EmpID);
            dbCom.Parameters.Add("@p_strUserName", objReportAudits.UserName);
            dbCom.Parameters.Add("@p_strLoginID", objReportAudits.LoginID);
            dbCom.Parameters.Add("@p_strTerminal", objReportAudits.Terminal);
            dbCom.Parameters.Add("@p_strTerminalIP", objReportAudits.TerminalIP);
            dbCom.Parameters.Add("@p_dtActivityTime", objReportAudits.ActivityTime);
            dbCom.Parameters.Add("@p_dtInsertedOn", objReportAudits.InsertedOn);
            dbCom.Parameters.Add("@p_nParamEmployee", objReportAudits.ParamEmployee);
            dbCom.Parameters.Add("@p_nParamLocation", objReportAudits.ParamLocation);
            dbCom.Parameters.Add("@p_dtParamFromDate", objReportAudits.ParamFromDate);
            dbCom.Parameters.Add("@p_dtParamToDate", objReportAudits.ParamToDate);
            dbCom.Parameters.Add("@p_strParamDepartment", objReportAudits.ParamDepartment);
            dbCom.Parameters.Add("@p_strParamReport", objReportAudits.ParamReport);
            dbCom.Parameters.Add("@p_strParamDesignation", objReportAudits.ParamDesignation);
            dbCom.Parameters.Add("@p_strParamLeaveType", objReportAudits.ParamLeaveType);

            /*Output Parameters*/
            SqlParameter pId = new SqlParameter();
            pId.ParameterName = "@p_nId";
            pId.SqlDbType = SqlDbType.Int;
            pId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            objReportAudits.Id = Int32.Parse(pId.Value.ToString());

            return Int32.Parse(pId.Value.ToString());
        }

        public ReportAudits GetReportAudits(Int32 id)
        {


            if (Connection.FACEIDConnectionString.State == ConnectionState.Open)
                Connection.FACEIDConnectionString.Close();

            SqlConnection dbConn = Connection.FACEIDConnectionString;

            SqlCommand dbCom = new SqlCommand("usp_GetReportAudits", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            /*Output Parameters*/
            SqlParameter pUserID = new SqlParameter();
            pUserID.ParameterName = "@p_nUserID";
            pUserID.SqlDbType = SqlDbType.Int;
            pUserID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUserID);

            SqlParameter pEmpID = new SqlParameter();
            pEmpID.ParameterName = "@p_nEmpID";
            pEmpID.SqlDbType = SqlDbType.Int;
            pEmpID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmpID);

            SqlParameter pUserName = new SqlParameter();
            pUserName.ParameterName = "@p_strUserName";
            pUserName.SqlDbType = SqlDbType.NVarChar;
            pUserName.Size = 25;
            pUserName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUserName);

            SqlParameter pLoginID = new SqlParameter();
            pLoginID.ParameterName = "@p_strLoginID";
            pLoginID.SqlDbType = SqlDbType.NVarChar;
            pLoginID.Size = 15;
            pLoginID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pLoginID);

            SqlParameter pTerminal = new SqlParameter();
            pTerminal.ParameterName = "@p_strTerminal";
            pTerminal.SqlDbType = SqlDbType.NVarChar;
            pTerminal.Size = 25;
            pTerminal.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminal);

            SqlParameter pTerminalIP = new SqlParameter();
            pTerminalIP.ParameterName = "@p_strTerminalIP";
            pTerminalIP.SqlDbType = SqlDbType.NVarChar;
            pTerminalIP.Size = 15;
            pTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminalIP);

            SqlParameter pActivityTime = new SqlParameter();
            pActivityTime.ParameterName = "@p_dtActivityTime";
            pActivityTime.SqlDbType = SqlDbType.DateTime;
            pActivityTime.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pActivityTime);

            SqlParameter pInsertedOn = new SqlParameter();
            pInsertedOn.ParameterName = "@p_dtInsertedOn";
            pInsertedOn.SqlDbType = SqlDbType.DateTime;
            pInsertedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedOn);

            SqlParameter pParamEmployee = new SqlParameter();
            pParamEmployee.ParameterName = "@p_nParamEmployee";
            pParamEmployee.SqlDbType = SqlDbType.Int;
            pParamEmployee.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamEmployee);

            SqlParameter pParamLocation = new SqlParameter();
            pParamLocation.ParameterName = "@p_nParamLocation";
            pParamLocation.SqlDbType = SqlDbType.Int;
            pParamLocation.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamLocation);

            SqlParameter pParamFromDate = new SqlParameter();
            pParamFromDate.ParameterName = "@p_dtParamFromDate";
            pParamFromDate.SqlDbType = SqlDbType.DateTime;
            pParamFromDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamFromDate);

            SqlParameter pParamToDate = new SqlParameter();
            pParamToDate.ParameterName = "@p_dtParamToDate";
            pParamToDate.SqlDbType = SqlDbType.DateTime;
            pParamToDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamToDate);

            SqlParameter pParamDepartment = new SqlParameter();
            pParamDepartment.ParameterName = "@p_strParamDepartment";
            pParamDepartment.SqlDbType = SqlDbType.NVarChar;
            pParamDepartment.Size = 25;
            pParamDepartment.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamDepartment);

            SqlParameter pParamReport = new SqlParameter();
            pParamReport.ParameterName = "@p_strParamReport";
            pParamReport.SqlDbType = SqlDbType.NVarChar;
            pParamReport.Size = 25;
            pParamReport.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamReport);

            SqlParameter pParamDesignation = new SqlParameter();
            pParamDesignation.ParameterName = "@p_strParamDesignation";
            pParamDesignation.SqlDbType = SqlDbType.NVarChar;
            pParamDesignation.Size = 30;
            pParamDesignation.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamDesignation);

            SqlParameter pParamLeaveType = new SqlParameter();
            pParamLeaveType.ParameterName = "@p_strParamLeaveType";
            pParamLeaveType.SqlDbType = SqlDbType.NVarChar;
            pParamLeaveType.Size = 15;
            pParamLeaveType.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pParamLeaveType);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            ReportAudits objReportAudits = new ReportAudits();

            objReportAudits.UserID = Int32.Parse(pUserID.Value.ToString());
            objReportAudits.EmpID = Int32.Parse(pEmpID.Value.ToString());
            objReportAudits.UserName = pUserName.Value.ToString();
            objReportAudits.LoginID = pLoginID.Value.ToString();
            objReportAudits.Terminal = pTerminal.Value.ToString();
            objReportAudits.TerminalIP = pTerminalIP.Value.ToString();
            objReportAudits.ActivityTime = DateTime.Parse(pActivityTime.Value.ToString());
            objReportAudits.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            objReportAudits.ParamEmployee = Int32.Parse(pParamEmployee.Value.ToString());
            objReportAudits.ParamLocation = Int32.Parse(pParamLocation.Value.ToString());
            objReportAudits.ParamFromDate = DateTime.Parse(pParamFromDate.Value.ToString());
            objReportAudits.ParamToDate = DateTime.Parse(pParamToDate.Value.ToString());
            objReportAudits.ParamDepartment = pParamDepartment.Value.ToString();
            objReportAudits.ParamReport = pParamReport.Value.ToString();
            objReportAudits.ParamDesignation = pParamDesignation.Value.ToString();
            objReportAudits.ParamLeaveType = pParamLeaveType.Value.ToString();
            objReportAudits.Id = id;

            return objReportAudits;
        }

        public DataTable GetAllReportAudits(object id, object userID, object empID, object userName, object loginID, object terminal, object terminalIP, object activityTime, object insertedOn, object paramEmployee, object paramLocation, object paramFromDate, object paramToDate, object paramDepartment, object paramReport, object paramDesignation, object paramLeaveType)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllReportAudits", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nId", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nId", System.DBNull.Value);
            }
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nUserID", System.DBNull.Value);
            }
            if (empID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID", empID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID", System.DBNull.Value);
            }
            if (userName != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strUserName", userName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strUserName", System.DBNull.Value);
            }
            if (loginID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strLoginID", loginID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strLoginID", System.DBNull.Value);
            }
            if (terminal != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strTerminal", terminal);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strTerminal", System.DBNull.Value);
            }
            if (terminalIP != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strTerminalIP", terminalIP);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strTerminalIP", System.DBNull.Value);
            }
            if (activityTime != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtActivityTime", activityTime);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtActivityTime", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (paramEmployee != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nParamEmployee", paramEmployee);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nParamEmployee", System.DBNull.Value);
            }
            if (paramLocation != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nParamLocation", paramLocation);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nParamLocation", System.DBNull.Value);
            }
            if (paramFromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtParamFromDate", paramFromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtParamFromDate", System.DBNull.Value);
            }
            if (paramToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtParamToDate", paramToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtParamToDate", System.DBNull.Value);
            }
            if (paramDepartment != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamDepartment", paramDepartment);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamDepartment", System.DBNull.Value);
            }
            if (paramReport != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamReport", paramReport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamReport", System.DBNull.Value);
            }
            if (paramDesignation != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamDesignation", paramDesignation);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamDesignation", System.DBNull.Value);
            }
            if (paramLeaveType != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamLeaveType", paramLeaveType);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_strParamLeaveType", System.DBNull.Value);
            }

            DataTable dtReportAudits = new DataTable("ReportAudits");

            dbAdapter.Fill(dtReportAudits);

            return dtReportAudits;
        }

        public void DeleteReportAudits(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

            SqlCommand dbCom = new SqlCommand("usp_DeleteReportAudits", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", id);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateReportAudits(ReportAudits objReportAudits)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateReportAudits", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nId", objReportAudits.Id);
            dbCom.Parameters.Add("@p_nUserID", objReportAudits.UserID);
            dbCom.Parameters.Add("@p_nEmpID", objReportAudits.EmpID);
            dbCom.Parameters.Add("@p_strUserName", objReportAudits.UserName);
            dbCom.Parameters.Add("@p_strLoginID", objReportAudits.LoginID);
            dbCom.Parameters.Add("@p_strTerminal", objReportAudits.Terminal);
            dbCom.Parameters.Add("@p_strTerminalIP", objReportAudits.TerminalIP);
            dbCom.Parameters.Add("@p_dtActivityTime", objReportAudits.ActivityTime);
            dbCom.Parameters.Add("@p_dtInsertedOn", objReportAudits.InsertedOn);
            dbCom.Parameters.Add("@p_nParamEmployee", objReportAudits.ParamEmployee);
            dbCom.Parameters.Add("@p_nParamLocation", objReportAudits.ParamLocation);
            dbCom.Parameters.Add("@p_dtParamFromDate", objReportAudits.ParamFromDate);
            dbCom.Parameters.Add("@p_dtParamToDate", objReportAudits.ParamToDate);
            dbCom.Parameters.Add("@p_strParamDepartment", objReportAudits.ParamDepartment);
            dbCom.Parameters.Add("@p_strParamReport", objReportAudits.ParamReport);
            dbCom.Parameters.Add("@p_strParamDesignation", objReportAudits.ParamDesignation);
            dbCom.Parameters.Add("@p_strParamLeaveType", objReportAudits.ParamLeaveType);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion
        //ok
    }

}
