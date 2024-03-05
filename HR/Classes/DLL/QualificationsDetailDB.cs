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
    public class QualificationsDetailDB
    {
        #region  Methods 

		public void InsertQualificationsDetail(QualificationsDetail objQualificationsDetail)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertQualificationsDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nUniversityID",objQualificationsDetail.UniversityID);
            dbCom.Parameters.AddWithValue("@p_nDegreeID",objQualificationsDetail.DegreeID);
			dbCom.Parameters.AddWithValue("@p_strStudyField",objQualificationsDetail.StudyField);
			dbCom.Parameters.AddWithValue("@p_strGradeCGPA",objQualificationsDetail.GradeCGPA);
			dbCom.Parameters.AddWithValue("@p_nPassingYear",objQualificationsDetail.PassingYear);
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objQualificationsDetail.CandidateID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objQualificationsDetail.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objQualificationsDetail.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objQualificationsDetail.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objQualificationsDetail.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objQualificationsDetail.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objQualificationsDetail.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objQualificationsDetail.BranchID);

            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		
		}

		public DataTable GetAllQualificationsDetail(object qualificationID=null, object universityID=null, object degreeID = null, object candidateID = null, object employeeID = null,  object isActive = null, object branchID = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllQualificationsDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(qualificationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nQualificationID",qualificationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nQualificationID",System.DBNull.Value);
			}
			if(universityID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUniversityID",universityID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUniversityID",System.DBNull.Value);
			}
			if(degreeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDegreeID",degreeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDegreeID",System.DBNull.Value);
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

			DataTable dtQualificationsDetail=new DataTable("QualificationsDetail");

			dbAdapter.Fill(dtQualificationsDetail);

			return dtQualificationsDetail;
		}

		public void DeleteQualificationsDetail(Int32 CandidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteQualificationsDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


             /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",CandidateID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmpIDForQualificationsDetail(QualificationsDetail objQualificationsDetail)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmpIDForQualificationsDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objQualificationsDetail.CandidateID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objQualificationsDetail.EmployeeID);
			
            dbConn.Open();
	        dbCom.ExecuteNonQuery();
	        dbConn.Close();
		}

	#endregion 

    }
}
