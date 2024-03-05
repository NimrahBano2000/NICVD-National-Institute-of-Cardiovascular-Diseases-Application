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
    internal class EmployeeBeneficiariesDB
    {
        #region  Methods 

		public void InsertEmployeeBeneficiaries(EmployeeBeneficiaries objEmployeeBeneficiaries)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertEmployeeBeneficiaries", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeBeneficiaries.Name);
			dbCom.Parameters.AddWithValue("@p_strCNIC",objEmployeeBeneficiaries.CNIC);
			dbCom.Parameters.AddWithValue("@p_nAge",objEmployeeBeneficiaries.Age);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeBeneficiaries.Relationship);
			dbCom.Parameters.AddWithValue("@p_nShare",objEmployeeBeneficiaries.Share);
			dbCom.Parameters.AddWithValue("@p_strAddress",objEmployeeBeneficiaries.Address);
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmployeeBeneficiaries.CandidateID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeId",objEmployeeBeneficiaries.EmployeeId);
			dbCom.Parameters.AddWithValue("@p_strTerminal",objEmployeeBeneficiaries.Terminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP",objEmployeeBeneficiaries.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strCreatedBy",objEmployeeBeneficiaries.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployeeBeneficiaries.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objEmployeeBeneficiaries.BranchId);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployeeBeneficiaries.IsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
			
		}

		public EmployeeBeneficiaries GetEmployeeBeneficiaries(Int32 beneficiaryId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetEmployeeBeneficiaries", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nBeneficiaryId",beneficiaryId);

        /*Output Parameters*/
			SqlParameter pName=new SqlParameter();
			pName.ParameterName="@p_strName";
			pName.SqlDbType = SqlDbType.VarChar;
			pName.Size = 50;
			pName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pName);

			SqlParameter pCNIC=new SqlParameter();
			pCNIC.ParameterName="@p_strCNIC";
			pCNIC.SqlDbType = SqlDbType.VarChar;
			pCNIC.Size = 50;
			pCNIC.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCNIC);

			SqlParameter pAge=new SqlParameter();
			pAge.ParameterName="@p_nAge";
			pAge.SqlDbType = SqlDbType.SmallInt;
			pAge.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAge);

			SqlParameter pRelationship=new SqlParameter();
			pRelationship.ParameterName="@p_strRelationship";
			pRelationship.SqlDbType = SqlDbType.VarChar;
			pRelationship.Size = 20;
			pRelationship.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRelationship);

			SqlParameter pShare=new SqlParameter();
			pShare.ParameterName="@p_nShare";
			pShare.SqlDbType = SqlDbType.SmallInt;
			pShare.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pShare);

			SqlParameter pAddress=new SqlParameter();
			pAddress.ParameterName="@p_strAddress";
			pAddress.SqlDbType = SqlDbType.VarChar;
			pAddress.Size = 100;
			pAddress.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAddress);

			SqlParameter pCandidateID=new SqlParameter();
			pCandidateID.ParameterName="@p_nCandidateID";
			pCandidateID.SqlDbType = SqlDbType.Int;
			pCandidateID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCandidateID);

			SqlParameter pEmployeeId=new SqlParameter();
			pEmployeeId.ParameterName="@p_nEmployeeId";
			pEmployeeId.SqlDbType = SqlDbType.Int;
			pEmployeeId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeId);


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeBeneficiaries objEmployeeBeneficiaries = new EmployeeBeneficiaries();

			objEmployeeBeneficiaries.Name = pName.Value.ToString();
			objEmployeeBeneficiaries.CNIC = pCNIC.Value.ToString();
			objEmployeeBeneficiaries.Age = Int16.Parse(pAge.Value.ToString());
			objEmployeeBeneficiaries.Relationship = pRelationship.Value.ToString();
			objEmployeeBeneficiaries.Share = Int16.Parse(pShare.Value.ToString());
			objEmployeeBeneficiaries.Address = pAddress.Value.ToString();
			objEmployeeBeneficiaries.CandidateID = Int32.Parse(pCandidateID.Value.ToString());
			objEmployeeBeneficiaries.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString());
			objEmployeeBeneficiaries.BeneficiaryId = beneficiaryId;

			return objEmployeeBeneficiaries;
		}

		public DataTable GetAllEmployeeBeneficiaries(object beneficiaryId=null, object candidateID = null, object employeeId = null, object isActive = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmployeeBeneficiaries", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(beneficiaryId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBeneficiaryId",beneficiaryId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBeneficiaryId",System.DBNull.Value);
			}
			
			if(candidateID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",candidateID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",System.DBNull.Value);
			}
			if(employeeId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId",employeeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}

			DataTable dtEmployeeBeneficiaries=new DataTable("EmployeeBeneficiaries");

			dbAdapter.Fill(dtEmployeeBeneficiaries);

			return dtEmployeeBeneficiaries;
		}

		public void DeleteEmployeeBeneficiaries(Int32 beneficiaryId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteEmployeeBeneficiaries", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nBeneficiaryId",beneficiaryId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmployeeBeneficiaries(EmployeeBeneficiaries objEmployeeBeneficiaries)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmployeeBeneficiaries", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nBeneficiaryId",objEmployeeBeneficiaries.BeneficiaryId);
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeBeneficiaries.Name);
			dbCom.Parameters.AddWithValue("@p_strCNIC",objEmployeeBeneficiaries.CNIC);
			dbCom.Parameters.AddWithValue("@p_nAge",objEmployeeBeneficiaries.Age);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeBeneficiaries.Relationship);
			dbCom.Parameters.AddWithValue("@p_nShare",objEmployeeBeneficiaries.Share);
			dbCom.Parameters.AddWithValue("@p_strAddress",objEmployeeBeneficiaries.Address);
			//dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmployeeBeneficiaries.CandidateID);
			//dbCom.Parameters.AddWithValue("@p_nEmployeeId",objEmployeeBeneficiaries.EmployeeId);
		    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objEmployeeBeneficiaries.UpdatedTerminal);
		    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objEmployeeBeneficiaries.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedBy",objEmployeeBeneficiaries.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployeeBeneficiaries.UpdatedOn);
		

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

	#endregion 

    }
}
