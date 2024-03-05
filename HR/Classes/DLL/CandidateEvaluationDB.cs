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
    public class CandidateEvaluationDB
    {
      

		public void InsertCandidateEvaluation(CandidateEvaluation objCandidateEvaluation)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertCandidateEvaluation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nCandidateID",objCandidateEvaluation.CandidateID);
			dbCom.Parameters.AddWithValue("@p_byUnderstanding",objCandidateEvaluation.Understanding);
			dbCom.Parameters.AddWithValue("@p_bySpecialSkills",objCandidateEvaluation.SpecialSkills);
			dbCom.Parameters.AddWithValue("@p_byProfessional",objCandidateEvaluation.Professional);
			dbCom.Parameters.AddWithValue("@p_byMotivation",objCandidateEvaluation.Motivation);
			dbCom.Parameters.AddWithValue("@p_byCommunication",objCandidateEvaluation.Communication);
			dbCom.Parameters.AddWithValue("@p_byFlexibility",objCandidateEvaluation.Flexibility);
			dbCom.Parameters.AddWithValue("@p_byOrganizationalFit",objCandidateEvaluation.OrganizationalFit);
			dbCom.Parameters.AddWithValue("@p_byOverallEvaluation",objCandidateEvaluation.OverallEvaluation);
			dbCom.Parameters.AddWithValue("@p_nRecommendationID",objCandidateEvaluation.RecommendationID);
			dbCom.Parameters.AddWithValue("@p_nFirstMemberID",objCandidateEvaluation.FirstMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtFirstMemberSignatureOn",objCandidateEvaluation.FirstMemberSignatureOn);
			//dbCom.Parameters.AddWithValue("@p_nSecondMemberID",objCandidateEvaluation.SecondMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtSecondMemberSignatureOn",objCandidateEvaluation.SecondMemberSignatureOn);
			//dbCom.Parameters.AddWithValue("@p_nThirdMemberID",objCandidateEvaluation.ThirdMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtThirdMemberSignatureOn",objCandidateEvaluation.ThirdMemberSignatureOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objCandidateEvaluation.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objCandidateEvaluation.BranchID);

    

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		
		}

		public CandidateEvaluation GetCandidateEvaluation(Int32 candidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetCandidateEvaluation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",candidateID);

            /*Output Parameters*/
			SqlParameter pUnderstanding=new SqlParameter();
			pUnderstanding.ParameterName="@p_byUnderstanding";
			pUnderstanding.SqlDbType = SqlDbType.TinyInt;
			pUnderstanding.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUnderstanding);

			SqlParameter pSpecialSkills=new SqlParameter();
			pSpecialSkills.ParameterName="@p_bySpecialSkills";
			pSpecialSkills.SqlDbType = SqlDbType.TinyInt;
			pSpecialSkills.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSpecialSkills);

			SqlParameter pProfessional=new SqlParameter();
			pProfessional.ParameterName="@p_byProfessional";
			pProfessional.SqlDbType = SqlDbType.TinyInt;
			pProfessional.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pProfessional);

			SqlParameter pMotivation=new SqlParameter();
			pMotivation.ParameterName="@p_byMotivation";
			pMotivation.SqlDbType = SqlDbType.TinyInt;
			pMotivation.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMotivation);

			SqlParameter pCommunication=new SqlParameter();
			pCommunication.ParameterName="@p_byCommunication";
			pCommunication.SqlDbType = SqlDbType.TinyInt;
			pCommunication.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCommunication);

			SqlParameter pFlexibility=new SqlParameter();
			pFlexibility.ParameterName="@p_byFlexibility";
			pFlexibility.SqlDbType = SqlDbType.TinyInt;
			pFlexibility.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pFlexibility);

			SqlParameter pOrganizationalFit=new SqlParameter();
			pOrganizationalFit.ParameterName="@p_byOrganizationalFit";
			pOrganizationalFit.SqlDbType = SqlDbType.TinyInt;
			pOrganizationalFit.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pOrganizationalFit);

			SqlParameter pOverallEvaluation=new SqlParameter();
			pOverallEvaluation.ParameterName="@p_byOverallEvaluation";
			pOverallEvaluation.SqlDbType = SqlDbType.TinyInt;
			pOverallEvaluation.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pOverallEvaluation);

			SqlParameter pRecommendationID=new SqlParameter();
			pRecommendationID.ParameterName="@p_nRecommendationID";
			pRecommendationID.SqlDbType = SqlDbType.Int;
			pRecommendationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRecommendationID);

			SqlParameter pFirstMemberID=new SqlParameter();
			pFirstMemberID.ParameterName="@p_nFirstMemberID";
			pFirstMemberID.SqlDbType = SqlDbType.Int;
			pFirstMemberID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pFirstMemberID);

			SqlParameter pSecondMemberID=new SqlParameter();
			pSecondMemberID.ParameterName="@p_nSecondMemberID";
			pSecondMemberID.SqlDbType = SqlDbType.Int;
			pSecondMemberID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSecondMemberID);

			SqlParameter pThirdMemberID=new SqlParameter();
			pThirdMemberID.ParameterName="@p_nThirdMemberID";
			pThirdMemberID.SqlDbType = SqlDbType.Int;
			pThirdMemberID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pThirdMemberID);
			

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			CandidateEvaluation objCandidateEvaluation = new CandidateEvaluation();

			objCandidateEvaluation.Understanding = Byte.Parse(pUnderstanding.Value.ToString());
			objCandidateEvaluation.SpecialSkills = Byte.Parse(pSpecialSkills.Value.ToString());
			objCandidateEvaluation.Professional = Byte.Parse(pProfessional.Value.ToString());
			objCandidateEvaluation.Motivation = Byte.Parse(pMotivation.Value.ToString());
			objCandidateEvaluation.Communication = Byte.Parse(pCommunication.Value.ToString());
			objCandidateEvaluation.Flexibility = Byte.Parse(pFlexibility.Value.ToString());
			objCandidateEvaluation.OrganizationalFit = Byte.Parse(pOrganizationalFit.Value.ToString());
			objCandidateEvaluation.OverallEvaluation = Byte.Parse(pOverallEvaluation.Value.ToString());
			objCandidateEvaluation.RecommendationID = Int32.Parse(pRecommendationID.Value.ToString());
			objCandidateEvaluation.FirstMemberID = Int32.Parse(pFirstMemberID.Value.ToString());
			objCandidateEvaluation.SecondMemberID = Int32.Parse(pSecondMemberID.Value.ToString());
			objCandidateEvaluation.ThirdMemberID = Int32.Parse(pThirdMemberID.Value.ToString());
			
			objCandidateEvaluation.CandidateID = candidateID;

			return objCandidateEvaluation;
		}

		public DataTable GetAllCandidateEvaluation(object candidateID=null,object overallEvaluation=null, object recommendationID=null, object firstMemberID=null,object secondMemberID=null, object thirdMemberID=null,  object isActive=null, object branchID=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllCandidateEvaluation", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(candidateID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",candidateID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",System.DBNull.Value);
			}
			
			
			if(overallEvaluation!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byOverallEvaluation",overallEvaluation);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byOverallEvaluation",System.DBNull.Value);
			}
			if(recommendationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRecommendationID",recommendationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRecommendationID",System.DBNull.Value);
			}
			if(firstMemberID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFirstMemberID",firstMemberID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nFirstMemberID",System.DBNull.Value);
			}
			
			if(secondMemberID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSecondMemberID",secondMemberID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSecondMemberID",System.DBNull.Value);
			}
			
			if(thirdMemberID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nThirdMemberID",thirdMemberID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nThirdMemberID",System.DBNull.Value);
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

			DataTable dtCandidateEvaluation=new DataTable("CandidateEvaluation");

			dbAdapter.Fill(dtCandidateEvaluation);

			return dtCandidateEvaluation;
		}

		public void DeleteCandidateEvaluation(Int32 candidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteCandidateEvaluation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",candidateID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateCandidateEvaluation(CandidateEvaluation objCandidateEvaluation)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateCandidateEvaluation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objCandidateEvaluation.CandidateID);
			//dbCom.Parameters.AddWithValue("@p_byUnderstanding",objCandidateEvaluation.Understanding);
			//dbCom.Parameters.AddWithValue("@p_bySpecialSkills",objCandidateEvaluation.SpecialSkills);
			//dbCom.Parameters.AddWithValue("@p_byProfessional",objCandidateEvaluation.Professional);
			//dbCom.Parameters.AddWithValue("@p_byMotivation",objCandidateEvaluation.Motivation);
			//dbCom.Parameters.AddWithValue("@p_byCommunication",objCandidateEvaluation.Communication);
			//dbCom.Parameters.AddWithValue("@p_byFlexibility",objCandidateEvaluation.Flexibility);
			//dbCom.Parameters.AddWithValue("@p_byOrganizationalFit",objCandidateEvaluation.OrganizationalFit);
			//dbCom.Parameters.AddWithValue("@p_byOverallEvaluation",objCandidateEvaluation.OverallEvaluation);
			//dbCom.Parameters.AddWithValue("@p_nRecommendationID",objCandidateEvaluation.RecommendationID);
			//dbCom.Parameters.AddWithValue("@p_nFirstMemberID",objCandidateEvaluation.FirstMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtFirstMemberSignatureOn",objCandidateEvaluation.FirstMemberSignatureOn);
			dbCom.Parameters.AddWithValue("@p_nSecondMemberID",objCandidateEvaluation.SecondMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtSecondMemberSignatureOn",objCandidateEvaluation.SecondMemberSignatureOn);
			dbCom.Parameters.AddWithValue("@p_nThirdMemberID",objCandidateEvaluation.ThirdMemberID);
			//dbCom.Parameters.AddWithValue("@p_dtThirdMemberSignatureOn",objCandidateEvaluation.ThirdMemberSignatureOn);
			//dbCom.Parameters.AddWithValue("@p_bIsActive",objCandidateEvaluation.IsActive);
			//dbCom.Parameters.AddWithValue("@p_nBranchID",objCandidateEvaluation.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

    }
}
