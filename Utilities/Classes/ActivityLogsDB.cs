/***************************************************************************************
'*
'*      Class Name         :    ActivityLogsDB
'*      Class Description  :    Provides the Entity Level Functionality of table ActivityLogsDB
'*      Task Owned By      :    PC-0790
'*      Creation Date      : 11/17/2023 11:38:45 AM   11/17/2023 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
    public class ActivityLogsDB
    {
        #region  Attributes 

        private SqlConnection m_strconnection = null;

        #endregion

        #region  Constructors 

        public ActivityLogsDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public Int32 InsertActivityLogs(ActivityLogs objActivityLogs)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertActivityLogs", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nUserID", objActivityLogs.UserID);
            dbCom.Parameters.AddWithValue("@p_byModuleID", objActivityLogs.ModuleID);
            dbCom.Parameters.AddWithValue("@p_nMenuID", objActivityLogs.MenuID);
            dbCom.Parameters.AddWithValue("@p_strReportName", objActivityLogs.ReportName);
            dbCom.Parameters.AddWithValue("@p_strRPTName", objActivityLogs.RPTName);
            dbCom.Parameters.AddWithValue("@p_strSQLQuery", objActivityLogs.SQLQuery);
            dbCom.Parameters.AddWithValue("@p_strActivityStart", objActivityLogs.ActivityStart);
            dbCom.Parameters.AddWithValue("@p_strActivityEnd", objActivityLogs.ActivityEnd);
            dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objActivityLogs.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_strTerminalName", objActivityLogs.TerminalName);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objActivityLogs.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objActivityLogs.IsActive);
            dbCom.Parameters.AddWithValue("@p_byStatusID", objActivityLogs.StatusID);
            dbCom.Parameters.AddWithValue("@p_byBranchID", objActivityLogs.BranchID);

            /*Output Parameters*/
            SqlParameter pID = new SqlParameter();
            pID.ParameterName = "@p_nID";
            pID.SqlDbType = SqlDbType.Int;
            pID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            objActivityLogs.ID = Int32.Parse(pID.Value.ToString());

            return Int32.Parse(pID.Value.ToString());
        }

        public ActivityLogs GetActivityLogs(Int32 iD)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetActivityLogs", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nID", iD);

            /*Output Parameters*/
            SqlParameter pUserID = new SqlParameter();
            pUserID.ParameterName = "@p_nUserID";
            pUserID.SqlDbType = SqlDbType.SmallInt;
            pUserID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUserID);

            SqlParameter pModuleID = new SqlParameter();
            pModuleID.ParameterName = "@p_byModuleID";
            pModuleID.SqlDbType = SqlDbType.TinyInt;
            pModuleID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pModuleID);

            SqlParameter pMenuID = new SqlParameter();
            pMenuID.ParameterName = "@p_nMenuID";
            pMenuID.SqlDbType = SqlDbType.SmallInt;
            pMenuID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMenuID);

            SqlParameter pReportName = new SqlParameter();
            pReportName.ParameterName = "@p_strReportName";
            pReportName.SqlDbType = SqlDbType.VarChar;
            pReportName.Size = 100;
            pReportName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReportName);

            SqlParameter pRPTName = new SqlParameter();
            pRPTName.ParameterName = "@p_strRPTName";
            pRPTName.SqlDbType = SqlDbType.VarChar;
            pRPTName.Size = 100;
            pRPTName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRPTName);

            SqlParameter pSQLQuery = new SqlParameter();
            pSQLQuery.ParameterName = "@p_strSQLQuery";
            pSQLQuery.SqlDbType = SqlDbType.VarChar;
            pSQLQuery.Size = 1000;
            pSQLQuery.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSQLQuery);

            SqlParameter pActivityStart = new SqlParameter();
            pActivityStart.ParameterName = "@p_strActivityStart";
            pActivityStart.SqlDbType = SqlDbType.DateTime;
            pActivityStart.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pActivityStart);

            SqlParameter pActivityEnd = new SqlParameter();
            pActivityEnd.ParameterName = "@p_strActivityEnd";
            pActivityEnd.SqlDbType = SqlDbType.DateTime;
            pActivityEnd.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pActivityEnd);

            SqlParameter pInsertedOn = new SqlParameter();
            pInsertedOn.ParameterName = "@p_dtInsertedOn";
            pInsertedOn.SqlDbType = SqlDbType.DateTime;
            pInsertedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedOn);

            SqlParameter pTerminalName = new SqlParameter();
            pTerminalName.ParameterName = "@p_strTerminalName";
            pTerminalName.SqlDbType = SqlDbType.VarChar;
            pTerminalName.Size = 50;
            pTerminalName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminalName);

            SqlParameter pTerminalIP = new SqlParameter();
            pTerminalIP.ParameterName = "@p_strTerminalIP";
            pTerminalIP.SqlDbType = SqlDbType.VarChar;
            pTerminalIP.Size = 50;
            pTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminalIP);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            SqlParameter pStatusID = new SqlParameter();
            pStatusID.ParameterName = "@p_byStatusID";
            pStatusID.SqlDbType = SqlDbType.TinyInt;
            pStatusID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pStatusID);

            SqlParameter pBranchID = new SqlParameter();
            pBranchID.ParameterName = "@p_byBranchID";
            pBranchID.SqlDbType = SqlDbType.TinyInt;
            pBranchID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            ActivityLogs objActivityLogs = new ActivityLogs();

            objActivityLogs.UserID = Int16.Parse(pUserID.Value.ToString());
            objActivityLogs.ModuleID = Byte.Parse(pModuleID.Value.ToString());
            objActivityLogs.MenuID = Int16.Parse(pMenuID.Value.ToString());
            objActivityLogs.ReportName = pReportName.Value.ToString();
            objActivityLogs.RPTName = pRPTName.Value.ToString();
            objActivityLogs.SQLQuery = pSQLQuery.Value.ToString();
            objActivityLogs.ActivityStart = DateTime.Parse(pActivityStart.Value.ToString());
            objActivityLogs.ActivityEnd = DateTime.Parse(pActivityEnd.Value.ToString());
            objActivityLogs.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            objActivityLogs.TerminalName = pTerminalName.Value.ToString();
            objActivityLogs.TerminalIP = pTerminalIP.Value.ToString();
            objActivityLogs.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            objActivityLogs.StatusID = Byte.Parse(pStatusID.Value.ToString());
            objActivityLogs.BranchID = Byte.Parse(pBranchID.Value.ToString());
            objActivityLogs.ID = iD;

            return objActivityLogs;
        }

        public DataTable GetAllActivityLogs(object iD, object userID, object moduleID, object menuID, object reportName, object rPTName, object sQLQuery, object activityStart, object activityEnd, object insertedOn, object terminalName, object terminalIP, object isActive, object statusID, object branchID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllActivityLogs", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (iD != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", iD);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nID", System.DBNull.Value);
            }
            if (userID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
            }
            if (moduleID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byModuleID", moduleID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byModuleID", System.DBNull.Value);
            }
            if (menuID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuID", menuID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuID", System.DBNull.Value);
            }
            if (reportName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReportName", reportName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReportName", System.DBNull.Value);
            }
            if (rPTName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRPTName", rPTName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRPTName", System.DBNull.Value);
            }
            if (sQLQuery != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strSQLQuery", sQLQuery);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strSQLQuery", System.DBNull.Value);
            }
            if (activityStart != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strActivityStart", activityStart);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strActivityStart", System.DBNull.Value);
            }
            if (activityEnd != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strActivityEnd", activityEnd);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strActivityEnd", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (terminalName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalName", terminalName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalName", System.DBNull.Value);
            }
            if (terminalIP != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (statusID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byStatusID", statusID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byStatusID", System.DBNull.Value);
            }
            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBranchID", System.DBNull.Value);
            }

            DataTable dtActivityLogs = new DataTable("ActivityLogs");

            dbAdapter.Fill(dtActivityLogs);

            return dtActivityLogs;
        }

        public void DeleteActivityLogs(Int32 iD)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteActivityLogs", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nID", iD);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateActivityLogs(ActivityLogs objActivityLogs)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateActivityLogs", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nID", objActivityLogs.ID);
            dbCom.Parameters.AddWithValue("@p_nUserID", objActivityLogs.UserID);
            dbCom.Parameters.AddWithValue("@p_byModuleID", objActivityLogs.ModuleID);
            dbCom.Parameters.AddWithValue("@p_nMenuID", objActivityLogs.MenuID);
            dbCom.Parameters.AddWithValue("@p_strReportName", objActivityLogs.ReportName);
            dbCom.Parameters.AddWithValue("@p_strRPTName", objActivityLogs.RPTName);
            dbCom.Parameters.AddWithValue("@p_strSQLQuery", objActivityLogs.SQLQuery);
            dbCom.Parameters.AddWithValue("@p_strActivityStart", objActivityLogs.ActivityStart);
            dbCom.Parameters.AddWithValue("@p_strActivityEnd", objActivityLogs.ActivityEnd);
            dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objActivityLogs.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_strTerminalName", objActivityLogs.TerminalName);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objActivityLogs.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objActivityLogs.IsActive);
            dbCom.Parameters.AddWithValue("@p_byStatusID", objActivityLogs.StatusID);
            dbCom.Parameters.AddWithValue("@p_byBranchID", objActivityLogs.BranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }

}
