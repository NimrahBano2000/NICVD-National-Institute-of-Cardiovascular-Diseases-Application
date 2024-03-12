/***************************************************************************************
'*
'*      Class Name         :    CandidateDB
'*      Class Description  :    Provides the Entity Level Functionality of table CandidateDB
'*      Task Owned By      :    PC-3019
'*      Creation Date      : 10/09/2021 4:19:31 PM   10/09/2021 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Transactions;
using Utilities;


namespace HRMS
{
    public class CandidateDB
    {
		#region  Attributes 

		private SqlConnection m_strconnection = null;

		#endregion

		#region  Methods 
		
		public Int32 InsertCandidate(Candidate objCandidate, EmploymentHistoryDetail history,QualificationsDetail qualifications )
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;

                SqlCommand dbCom=new SqlCommand("usp_InsertCandidateRegisteration", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nAdvertisementID",objCandidate.AdvertisementID);
                dbCom.Parameters.AddWithValue("@p_strName",objCandidate.Name);
                dbCom.Parameters.AddWithValue("@p_strFatherName",objCandidate.FatherName);
                dbCom.Parameters.AddWithValue("@p_strContactNo",objCandidate.ContactNo);
                dbCom.Parameters.AddWithValue("@p_strCNIC",objCandidate.CNIC);
                dbCom.Parameters.AddWithValue("@p_nPosReqID",objCandidate.PosReqID);
                dbCom.Parameters.AddWithValue("@p_nDomicileLocationID",objCandidate.DomicileLocationID);
                dbCom.Parameters.AddWithValue("@p_nSubmissionModeID",objCandidate.SubmissionModeID);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy",objCandidate.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objCandidate.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objCandidate.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objCandidate.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bIsActive",objCandidate.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID",objCandidate.BranchID);

                /*Output Parameters*/
                SqlParameter pCandidateID=new SqlParameter();
                pCandidateID.ParameterName="@p_nCandidateID";
                pCandidateID.SqlDbType = SqlDbType.Int;
                pCandidateID.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pCandidateID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                history.CandidateID = qualifications.CandidateID = objCandidate.CandidateID = Int32.Parse(pCandidateID.Value.ToString());

                
                #region Code for saving qualification and emp history
                
                //EmploymentHistoryDetailDB historyDB = new EmploymentHistoryDetailDB();
                //QualificationsDetailDB qualificationsDB = new QualificationsDetailDB();
                //historyDB.InsertEmploymentHistoryDetail(history);
                //qualificationsDB.InsertQualificationsDetail(qualifications);
                
                #endregion
                
                
                
                scope.Complete();
                return Int32.Parse(pCandidateID.Value.ToString());
                
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return -1;
            }
            finally
            {
                scope.Dispose();
            }
		}

		public Candidate GetCandidate(Int32 candidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

			SqlCommand dbCom=new SqlCommand("usp_GetCandidateRegisteration", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",candidateID);

            /*Output Parameters*/
			SqlParameter pAdvertisementID=new SqlParameter();
			pAdvertisementID.ParameterName="@p_nAdvertisementID";
			pAdvertisementID.SqlDbType = SqlDbType.Int;
			pAdvertisementID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAdvertisementID);

			SqlParameter pName=new SqlParameter();
			pName.ParameterName="@p_strName";
			pName.SqlDbType = SqlDbType.VarChar;
			pName.Size = 40;
			pName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pName);

			SqlParameter pFatherName=new SqlParameter();
			pFatherName.ParameterName="@p_strFatherName";
			pFatherName.SqlDbType = SqlDbType.VarChar;
			pFatherName.Size = 40;
			pFatherName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pFatherName);

			SqlParameter pContactNo=new SqlParameter();
			pContactNo.ParameterName="@p_strContactNo";
			pContactNo.SqlDbType = SqlDbType.VarChar;
			pContactNo.Size = 15;
			pContactNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pContactNo);

			SqlParameter pCNIC=new SqlParameter();
			pCNIC.ParameterName="@p_strCNIC";
			pCNIC.SqlDbType = SqlDbType.VarChar;
			pCNIC.Size = 15;
			pCNIC.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCNIC);

			SqlParameter pPosReqID=new SqlParameter();
			pPosReqID.ParameterName="@p_nPosReqID";
			pPosReqID.SqlDbType = SqlDbType.Int;
			pPosReqID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPosReqID);

			SqlParameter pDomicileLocationID=new SqlParameter();
			pDomicileLocationID.ParameterName="@p_nDomicileLocationID";
			pDomicileLocationID.SqlDbType = SqlDbType.Int;
			pDomicileLocationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDomicileLocationID);

			SqlParameter pSubmissionModeID=new SqlParameter();
			pSubmissionModeID.ParameterName="@p_nSubmissionModeID";
			pSubmissionModeID.SqlDbType = SqlDbType.Int;
			pSubmissionModeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSubmissionModeID);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pInsertedTerminal=new SqlParameter();
			pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP=new SqlParameter();
			pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);
			
            SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pBranchID=new SqlParameter();
			pBranchID.ParameterName="@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			Candidate objCandidate = new Candidate();

			objCandidate.AdvertisementID = Int32.Parse(pAdvertisementID.Value.ToString());
			objCandidate.Name = pName.Value.ToString();
			objCandidate.FatherName = pFatherName.Value.ToString();
			objCandidate.ContactNo = pContactNo.Value.ToString();
			objCandidate.CNIC = pCNIC.Value.ToString();
			objCandidate.PosReqID = Int32.Parse(pPosReqID.Value.ToString());
			objCandidate.DomicileLocationID = Int32.Parse(pDomicileLocationID.Value.ToString());
			objCandidate.SubmissionModeID = Int32.Parse(pSubmissionModeID.Value.ToString());
			objCandidate.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objCandidate.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objCandidate.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objCandidate.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
		
			objCandidate.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objCandidate.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objCandidate.CandidateID = candidateID;

			return objCandidate;
		}

        public DataTable GetAllCandidate(object name=null, object father=null, object candidateID=null, object advertisementID = null, object contactNo = null, object cNIC = null,
            object posReqID = null, object domicileLocationID = null, object submissionModeID = null, object createdBy = null, object isActive = null,
            object branchID = null, object isaccepted =null,object isrejected =null,object DeptID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllCandidateRegisteration", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (candidateID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID", candidateID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID", System.DBNull.Value);
            }

            if (name != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Name", name);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Name", System.DBNull.Value);
            }

            if (father != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Father", father);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Father", System.DBNull.Value);
            }

            if (advertisementID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvertisementID", advertisementID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nAdvertisementID", System.DBNull.Value);
            }

            if (contactNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strContactNo", contactNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strContactNo", System.DBNull.Value);
            }

            if (cNIC != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCNIC", cNIC);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCNIC", System.DBNull.Value);
            }

            if (posReqID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID", posReqID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID", System.DBNull.Value);
            }

            if (domicileLocationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDomicileLocationID", domicileLocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDomicileLocationID", System.DBNull.Value);
            }

            if (submissionModeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSubmissionModeID", submissionModeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSubmissionModeID", System.DBNull.Value);
            }

            if (createdBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
            }

            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }

            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }

            if (isrejected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Rejected", isrejected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Rejected", System.DBNull.Value);
            }

            if (isaccepted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pAccepted", isaccepted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pAccepted", System.DBNull.Value);
            }

            if (DeptID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptID", DeptID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DeptID", System.DBNull.Value);
            }

            DataTable dtCandidate = new DataTable("Candidate");

            dbAdapter.Fill(dtCandidate);

            return dtCandidate;
            
        }

        public void DeleteCandidate(Int32 candidateID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

			SqlCommand dbCom=new SqlCommand("usp_DeleteCandidate", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",candidateID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateCandidate(Candidate objCandidate)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateCandidateRegisteration", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objCandidate.CandidateID);
			dbCom.Parameters.AddWithValue("@p_nAdvertisementID",objCandidate.AdvertisementID);
			dbCom.Parameters.AddWithValue("@p_strName",objCandidate.Name);
			dbCom.Parameters.AddWithValue("@p_strFatherName",objCandidate.FatherName);
			dbCom.Parameters.AddWithValue("@p_strContactNo",objCandidate.ContactNo);
			dbCom.Parameters.AddWithValue("@p_strCNIC",objCandidate.CNIC);
			dbCom.Parameters.AddWithValue("@p_nPosReqID",objCandidate.PosReqID);
			dbCom.Parameters.AddWithValue("@p_nDomicileLocationID",objCandidate.DomicileLocationID);
			dbCom.Parameters.AddWithValue("@p_nSubmissionModeID",objCandidate.SubmissionModeID);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objCandidate.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objCandidate.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objCandidate.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objCandidate.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objCandidate.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchID",objCandidate.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void UpdateCandidateForInterview(Candidate objCandidate)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateCandidateForInterview", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nCandidateID",objCandidate.CandidateID);
            dbCom.Parameters.AddWithValue("@isAccepted",objCandidate.IsAccepted);
            dbCom.Parameters.AddWithValue("@isRejected",objCandidate.IsRejected);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

	#endregion 


	}
}