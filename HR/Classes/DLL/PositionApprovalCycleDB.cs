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
    public class PositionApprovalCycleDB
    {
        #region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public PositionApprovalCycleDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertInitialApprovalCycle(int PosReqID, int BranchID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertNewPositionApprovalCycle", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nPosReqID", PosReqID);

			//dbCom.Parameters.AddWithValue("@p_byCOOQty",objNewPositionApprovalCycle.COOQty);
			//dbCom.Parameters.AddWithValue("@p_byCFOQty",objNewPositionApprovalCycle.CFOQty);
			//dbCom.Parameters.AddWithValue("@p_byEDQty",objNewPositionApprovalCycle.EDQty);
			//dbCom.Parameters.AddWithValue("@p_strAuditComment",objNewPositionApprovalCycle.AuditComment);
			//dbCom.Parameters.AddWithValue("@p_strCOOComment",objNewPositionApprovalCycle.COOComment);
			//dbCom.Parameters.AddWithValue("@p_strCFOComment",objNewPositionApprovalCycle.CFOComment);
			//dbCom.Parameters.AddWithValue("@p_strEDComment",objNewPositionApprovalCycle.EDComment);


			//dbCom.Parameters.AddWithValue("@p_bIsCOOApproves",objNewPositionApprovalCycle.IsCOOApproves);
			//dbCom.Parameters.AddWithValue("@p_bIsCOORejects",objNewPositionApprovalCycle.IsCOORejects);
			//dbCom.Parameters.AddWithValue("@p_bIsCFOApproves",objNewPositionApprovalCycle.IsCFOApproves);
			//dbCom.Parameters.AddWithValue("@p_bIsCFORejects",objNewPositionApprovalCycle.IsCFORejects);
			//dbCom.Parameters.AddWithValue("@p_bIsEDApproves",objNewPositionApprovalCycle.IsEDApproves);
			//dbCom.Parameters.AddWithValue("@p_bIsEDRejects",objNewPositionApprovalCycle.IsEDRejects);
			//dbCom.Parameters.AddWithValue("@p_nHRStatusUpdateBy",objNewPositionApprovalCycle.HRStatusUpdateBy);
			//dbCom.Parameters.AddWithValue("@p_nHRStatusUpdateOn",objNewPositionApprovalCycle.HRStatusUpdateOn);
			//dbCom.Parameters.AddWithValue("@p_strHRTerminal",objNewPositionApprovalCycle.HRTerminal);
			//dbCom.Parameters.AddWithValue("@p_strHRTerminalIP",objNewPositionApprovalCycle.HRTerminalIP);

			//dbCom.Parameters.AddWithValue("@p_nCOOBy",objNewPositionApprovalCycle.COOBy);
			//dbCom.Parameters.AddWithValue("@p_dtCOOUpdatesOn",objNewPositionApprovalCycle.COOUpdatesOn);
			//dbCom.Parameters.AddWithValue("@p_strCOOTerminal",objNewPositionApprovalCycle.COOTerminal);
			//dbCom.Parameters.AddWithValue("@p_strCOOTerminalIP",objNewPositionApprovalCycle.COOTerminalIP);
			//dbCom.Parameters.AddWithValue("@p_nCFOApprovedBy",objNewPositionApprovalCycle.CFOApprovedBy);
			//dbCom.Parameters.AddWithValue("@p_dtCFOStatusUpdatesOn",objNewPositionApprovalCycle.CFOStatusUpdatesOn);
			//dbCom.Parameters.AddWithValue("@p_strCFOTerminal",objNewPositionApprovalCycle.CFOTerminal);
			//dbCom.Parameters.AddWithValue("@p_strCFOTerminalIP",objNewPositionApprovalCycle.CFOTerminalIP);
			//dbCom.Parameters.AddWithValue("@p_nEDApprovedBy",objNewPositionApprovalCycle.EDApprovedBy);
			//dbCom.Parameters.AddWithValue("@p_dtEDStatusUpdatesOn",objNewPositionApprovalCycle.EDStatusUpdatesOn);
			//dbCom.Parameters.AddWithValue("@p_strEDTerminal",objNewPositionApprovalCycle.EDTerminal);
			
			dbCom.Parameters.AddWithValue("@p_bisActive",true);
			dbCom.Parameters.AddWithValue("@p_nBranchID",BranchID);


			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public void UpdateHRApprovalCycle(PositionApprovalCycle cycle)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateHRApprovalCycle", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nPosReqID",cycle.PosReqID);
            dbCom.Parameters.AddWithValue("@p_byHRQty",cycle.HRQty);
            dbCom.Parameters.AddWithValue("@p_strHRHODComment",cycle.HRHODComment);
            dbCom.Parameters.AddWithValue("@p_bIsHRApproved",cycle.IsHRApproved);
            dbCom.Parameters.AddWithValue("@p_bIsHRRejected",cycle.IsHRRejected);
            dbCom.Parameters.AddWithValue("@p_nHRStatusUpdateBy",cycle.HRStatusUpdateBy);
            dbCom.Parameters.AddWithValue("@p_strHRTerminal",cycle.HRTerminal);
            dbCom.Parameters.AddWithValue("@p_strHRTerminalIP",cycle.HRTerminalIP);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}
		public void UpdateAuditApprovalCycle(PositionApprovalCycle cycle)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateAuditApprovalCycle", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nPosReqID",cycle.PosReqID);
            dbCom.Parameters.AddWithValue("@p_byAuditQty",cycle.AuditQty);
            dbCom.Parameters.AddWithValue("@p_strAuditComment",cycle.AuditComment);
            dbCom.Parameters.AddWithValue("@p_bIsAuditApproved",cycle.IsAuditApproved);
            dbCom.Parameters.AddWithValue("@p_bIsAuditRejected",cycle.IsAuditRejected);
            dbCom.Parameters.AddWithValue("@p_nAuditedBy",cycle.AuditedBy);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminal",cycle.AuditTerminal);
            dbCom.Parameters.AddWithValue("@p_strAuditTerminalIP",cycle.AuditTerminalIP);
			

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }
        public void UpdateCOOApprovalCycle(PositionApprovalCycle cycle)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateCOOApprovalCycle", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nPosReqID",cycle.PosReqID);
            dbCom.Parameters.AddWithValue("@p_byCOOtQty",cycle.COOQty);
            dbCom.Parameters.AddWithValue("@p_strCOOComment",cycle.COOComment);
            dbCom.Parameters.AddWithValue("@p_bIsCOOApproved",cycle.IsCOOApproves);
            dbCom.Parameters.AddWithValue("@p_bIsCOORejected",cycle.IsCOORejects);
            dbCom.Parameters.AddWithValue("@p_nCOOedBy",cycle.COOBy);
            dbCom.Parameters.AddWithValue("@p_strCOOTerminal",cycle.COOTerminal);
            dbCom.Parameters.AddWithValue("@p_strCOOTerminalIP",cycle.COOTerminalIP);
			

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }
        public void UpdateCFOApprovalCycle(PositionApprovalCycle cycle)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateCFOApprovalCycle", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nPosReqID",cycle.PosReqID);
            dbCom.Parameters.AddWithValue("@p_byCFOQty",cycle.CFOQty);
            dbCom.Parameters.AddWithValue("@p_strCFOComment",cycle.CFOComment);
            dbCom.Parameters.AddWithValue("@p_bIsCFOApproved",cycle.IsCFOApproves);
            dbCom.Parameters.AddWithValue("@p_bIsCFORejected",cycle.IsCFORejects);
            dbCom.Parameters.AddWithValue("@p_nCFOedBy",cycle.CFOApprovedBy);
            dbCom.Parameters.AddWithValue("@p_strCFOTerminal",cycle.CFOTerminal);
            dbCom.Parameters.AddWithValue("@p_strCFOTerminalIP",cycle.CFOTerminalIP);
			

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }
        public void UpdateEDApprovalCycle(PositionApprovalCycle cycle)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateEDApprovalCycle", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nPosReqID",cycle.PosReqID);
            dbCom.Parameters.AddWithValue("@p_byEDQty",cycle.EDQty);
            dbCom.Parameters.AddWithValue("@p_strEDComment",cycle.EDComment);
            dbCom.Parameters.AddWithValue("@p_bIsEDApproved",cycle.IsEDApproves);
            dbCom.Parameters.AddWithValue("@p_bIsEDRejected",cycle.IsEDRejects);
            dbCom.Parameters.AddWithValue("@p_nEDedBy",cycle.EDApprovedBy);
            dbCom.Parameters.AddWithValue("@p_strEDTerminal",cycle.EDTerminal);
            dbCom.Parameters.AddWithValue("@p_strEDTerminalIP",cycle.EDTerminalIP);
			

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
        }
		public DataTable GetAllNewPositionApprovalCycle(object isHRApproved = null,
            object isHRRejected=null,
            object isAuditApproved = null,
            object isAuditRejected = null,
            object isCOOApproves = null,
            object isCOORejects = null,
            object isCFOApproves = null,
            object isCFORejects = null,
            object isEDApproves = null,
            object isEDRejects = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetNewPositionForApproval", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			
			if(isHRApproved!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsHRApproved",isHRApproved);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsHRApproved",System.DBNull.Value);
			}
			if(isHRRejected!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsHRRejected",isHRRejected);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsHRRejected",System.DBNull.Value);
			}
			if(isAuditApproved!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAuditApproved",isAuditApproved);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAuditApproved",System.DBNull.Value);
			}
			if(isAuditRejected!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAuditRejected",isAuditRejected);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsAuditRejected",System.DBNull.Value);
			}
			if(isCOOApproves!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCOOApproves",isCOOApproves);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCOOApproves",System.DBNull.Value);
			}
			if(isCOORejects!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCOORejects",isCOORejects);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCOORejects",System.DBNull.Value);
			}
			if(isCFOApproves!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCFOApproves",isCFOApproves);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCFOApproves",System.DBNull.Value);
			}
			if(isCFORejects!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCFORejects",isCFORejects);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsCFORejects",System.DBNull.Value);
			}
			if(isEDApproves!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsEDApproves",isEDApproves);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsEDApproves",System.DBNull.Value);
			}
			if(isEDRejects!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsEDRejects",isEDRejects);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsEDRejects",System.DBNull.Value);
			}
			

			DataTable dtNewPositionApprovalCycle=new DataTable("NewPositionApprovalCycle");

			dbAdapter.Fill(dtNewPositionApprovalCycle);

			return dtNewPositionApprovalCycle;
		}

		public void DeleteNewPositionApprovalCycle(Int32 id, Int32 posReqID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteNewPositionApprovalCycle", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);
			dbCom.Parameters.AddWithValue("@p_nPosReqID",posReqID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateNewPositionApprovalCycle(PositionApprovalCycle objNewPositionApprovalCycle)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateNewPositionApprovalCycle", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objNewPositionApprovalCycle.Id);
			dbCom.Parameters.AddWithValue("@p_nPosReqID",objNewPositionApprovalCycle.PosReqID);
			dbCom.Parameters.AddWithValue("@p_byHRQty",objNewPositionApprovalCycle.HRQty);
			dbCom.Parameters.AddWithValue("@p_byCOOQty",objNewPositionApprovalCycle.COOQty);
			dbCom.Parameters.AddWithValue("@p_byAuditQty",objNewPositionApprovalCycle.AuditQty);
			dbCom.Parameters.AddWithValue("@p_byCFOQty",objNewPositionApprovalCycle.CFOQty);
			dbCom.Parameters.AddWithValue("@p_byEDQty",objNewPositionApprovalCycle.EDQty);
			dbCom.Parameters.AddWithValue("@p_strHRHODComment",objNewPositionApprovalCycle.HRHODComment);
			dbCom.Parameters.AddWithValue("@p_strAuditComment",objNewPositionApprovalCycle.AuditComment);
			dbCom.Parameters.AddWithValue("@p_strCOOComment",objNewPositionApprovalCycle.COOComment);
			dbCom.Parameters.AddWithValue("@p_strCFOComment",objNewPositionApprovalCycle.CFOComment);
			dbCom.Parameters.AddWithValue("@p_strEDComment",objNewPositionApprovalCycle.EDComment);
			dbCom.Parameters.AddWithValue("@p_bIsHRApproved",objNewPositionApprovalCycle.IsHRApproved);
			dbCom.Parameters.AddWithValue("@p_bIsHRRejected",objNewPositionApprovalCycle.IsHRRejected);
			dbCom.Parameters.AddWithValue("@p_bIsAuditApproved",objNewPositionApprovalCycle.IsAuditApproved);
			dbCom.Parameters.AddWithValue("@p_bIsAuditRejected",objNewPositionApprovalCycle.IsAuditRejected);
			dbCom.Parameters.AddWithValue("@p_bIsCOOApproves",objNewPositionApprovalCycle.IsCOOApproves);
			dbCom.Parameters.AddWithValue("@p_bIsCOORejects",objNewPositionApprovalCycle.IsCOORejects);
			dbCom.Parameters.AddWithValue("@p_bIsCFOApproves",objNewPositionApprovalCycle.IsCFOApproves);
			dbCom.Parameters.AddWithValue("@p_bIsCFORejects",objNewPositionApprovalCycle.IsCFORejects);
			dbCom.Parameters.AddWithValue("@p_bIsEDApproves",objNewPositionApprovalCycle.IsEDApproves);
			dbCom.Parameters.AddWithValue("@p_bIsEDRejects",objNewPositionApprovalCycle.IsEDRejects);
			dbCom.Parameters.AddWithValue("@p_nHRStatusUpdateBy",objNewPositionApprovalCycle.HRStatusUpdateBy);
			dbCom.Parameters.AddWithValue("@p_nHRStatusUpdateOn",objNewPositionApprovalCycle.HRStatusUpdateOn);
			dbCom.Parameters.AddWithValue("@p_strHRTerminal",objNewPositionApprovalCycle.HRTerminal);
			dbCom.Parameters.AddWithValue("@p_strHRTerminalIP",objNewPositionApprovalCycle.HRTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nAuditedBy",objNewPositionApprovalCycle.AuditedBy);
			dbCom.Parameters.AddWithValue("@p_dtAuditedOn",objNewPositionApprovalCycle.AuditedOn);
			dbCom.Parameters.AddWithValue("@p_strAuditTerminal",objNewPositionApprovalCycle.AuditTerminal);
			dbCom.Parameters.AddWithValue("@p_strAuditTerminalIP",objNewPositionApprovalCycle.AuditTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nCOOBy",objNewPositionApprovalCycle.COOBy);
			dbCom.Parameters.AddWithValue("@p_dtCOOUpdatesOn",objNewPositionApprovalCycle.COOUpdatesOn);
			dbCom.Parameters.AddWithValue("@p_strCOOTerminal",objNewPositionApprovalCycle.COOTerminal);
			dbCom.Parameters.AddWithValue("@p_strCOOTerminalIP",objNewPositionApprovalCycle.COOTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nCFOApprovedBy",objNewPositionApprovalCycle.CFOApprovedBy);
			dbCom.Parameters.AddWithValue("@p_dtCFOStatusUpdatesOn",objNewPositionApprovalCycle.CFOStatusUpdatesOn);
			dbCom.Parameters.AddWithValue("@p_strCFOTerminal",objNewPositionApprovalCycle.CFOTerminal);
			dbCom.Parameters.AddWithValue("@p_strCFOTerminalIP",objNewPositionApprovalCycle.CFOTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nEDApprovedBy",objNewPositionApprovalCycle.EDApprovedBy);
			dbCom.Parameters.AddWithValue("@p_dtEDStatusUpdatesOn",objNewPositionApprovalCycle.EDStatusUpdatesOn);
			dbCom.Parameters.AddWithValue("@p_strEDTerminal",objNewPositionApprovalCycle.EDTerminal);
			dbCom.Parameters.AddWithValue("@p_strEDTerminalIP",objNewPositionApprovalCycle.EDTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bisActive",objNewPositionApprovalCycle.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objNewPositionApprovalCycle.BranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
