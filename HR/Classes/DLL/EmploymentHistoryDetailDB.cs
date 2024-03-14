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
    public class EmploymentHistoryDetailDB
    {
        #region  Methods 

		public void InsertEmploymentHistoryDetail(EmploymentHistoryDetail objEmploymentHistoryDetail)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertEmploymentHistoryDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCompanyID",objEmploymentHistoryDetail.CompanyID);
			dbCom.Parameters.AddWithValue("@p_dtServiceStart",objEmploymentHistoryDetail.ServiceStart);
			dbCom.Parameters.AddWithValue("@p_dtServiceEnd",objEmploymentHistoryDetail.ServiceEnd);
			dbCom.Parameters.AddWithValue("@p_strDesignation",objEmploymentHistoryDetail.Designation);
			//dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmploymentHistoryDetail.CandidateID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmploymentHistoryDetail.EmployeeID);
			dbCom.Parameters.AddWithValue("@SessionIDCreate",objEmploymentHistoryDetail.SessionID_Create);
			dbCom.Parameters.AddWithValue("@SessionIDUpdate",0);
			dbCom.Parameters.AddWithValue("@UpdatedOn",objEmploymentHistoryDetail.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objEmploymentHistoryDetail.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objEmploymentHistoryDetail.BranchID);
			
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

		}
		
		public DataTable GetAllEmploymentHistoryDetail(object empHistID=null, object companyID = null, object candidateID = null, object employeeID = null,object isActive = null, object branchID = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmploymentHistoryDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(empHistID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmpHistID",empHistID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmpHistID",System.DBNull.Value);
			}
			if(companyID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCompanyID",companyID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCompanyID",System.DBNull.Value);
			}
			
			if(candidateID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",candidateID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",System.DBNull.Value);
			}
			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}
			if(branchID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID",branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID",System.DBNull.Value);
			}

			DataTable dtEmploymentHistoryDetail=new DataTable("EmploymentHistoryDetail");

			dbAdapter.Fill(dtEmploymentHistoryDetail);

			return dtEmploymentHistoryDetail;
		}

		public void DeleteEmploymentHistoryDetail(Int32 candidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteEmploymentHistoryDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


             /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",candidateID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmploymentHistoryDetail(EmploymentHistoryDetail objEmploymentHistoryDetail)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmploymentHistoryDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nEmpHistID",objEmploymentHistoryDetail.EmpHistID);
			dbCom.Parameters.Add("@p_nCompanyID",objEmploymentHistoryDetail.CompanyID);
			dbCom.Parameters.Add("@p_dtServiceStart",objEmploymentHistoryDetail.ServiceStart);
			dbCom.Parameters.Add("@p_dtServiceEnd",objEmploymentHistoryDetail.ServiceEnd);
			dbCom.Parameters.Add("@p_strDesignation",objEmploymentHistoryDetail.Designation);
			dbCom.Parameters.Add("@p_nSessionID_Update",objEmploymentHistoryDetail.SessionID_Update);
			

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}


        public void UpdateEmpIDforEmploymentHistory(EmploymentHistoryDetail objEmploymentHistoryDetail)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateEmpIDforEmploymentHistory", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            
            dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmploymentHistoryDetail.CandidateID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmploymentHistoryDetail.EmployeeID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

	#endregion 

    }
}
