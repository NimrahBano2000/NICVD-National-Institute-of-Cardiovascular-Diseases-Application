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

			objEmployeeBeneficiaries.BeneficiaryDOB =  DateTime.Now.AddYears(-objEmployeeBeneficiaries.Age);

            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeBeneficiaries.Name);
			dbCom.Parameters.AddWithValue("@p_strCNIC",objEmployeeBeneficiaries.CNIC);
			dbCom.Parameters.AddWithValue("@p_dtBeneficiaryDOB ",objEmployeeBeneficiaries.BeneficiaryDOB);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeBeneficiaries.Relationship);
			dbCom.Parameters.AddWithValue("@p_nShare",objEmployeeBeneficiaries.Share);
			dbCom.Parameters.AddWithValue("@p_strAddress",objEmployeeBeneficiaries.Address);
			dbCom.Parameters.AddWithValue("@p_nEmployeeId",objEmployeeBeneficiaries.EmployeeId);
			//dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployeeBeneficiaries.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployeeBeneficiaries.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objEmployeeBeneficiaries.BranchId);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployeeBeneficiaries.IsActive);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objEmployeeBeneficiaries.SessionID_Create);
			//dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objEmployeeBeneficiaries.SessionID_Update);
			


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

			SqlParameter pEmployeeId=new SqlParameter();
			pEmployeeId.ParameterName="@p_nEmployeeId";
			pEmployeeId.SqlDbType = SqlDbType.Int;
			pEmployeeId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeId);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.SmallInt;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pSessionID_Create=new SqlParameter();
			pSessionID_Create.ParameterName="@p_nSessionID_Create";
			pSessionID_Create.SqlDbType = SqlDbType.Int;
			pSessionID_Create.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Create);

			SqlParameter pSessionID_Update=new SqlParameter();
			pSessionID_Update.ParameterName="@p_nSessionID_Update";
			pSessionID_Update.SqlDbType = SqlDbType.Int;
			pSessionID_Update.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Update);

			SqlParameter pBeneficiaryDOB=new SqlParameter();
			pBeneficiaryDOB.ParameterName="@p_dtBeneficiaryDOB";
			pBeneficiaryDOB.SqlDbType = SqlDbType.DateTime;
			pBeneficiaryDOB.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBeneficiaryDOB);

			SqlParameter pAge=new SqlParameter();
			pAge.ParameterName="@p_nAge";
			pAge.SqlDbType = SqlDbType.Int;
			pAge.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAge);



				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeBeneficiaries objEmployeeBeneficiaries = new EmployeeBeneficiaries();

			objEmployeeBeneficiaries.Name = pName.Value.ToString();
			objEmployeeBeneficiaries.CNIC = pCNIC.Value.ToString();
			objEmployeeBeneficiaries.Relationship = pRelationship.Value.ToString();
			objEmployeeBeneficiaries.Share = Int16.Parse(pShare.Value.ToString());
			objEmployeeBeneficiaries.Address = pAddress.Value.ToString();
			objEmployeeBeneficiaries.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString());
			objEmployeeBeneficiaries.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objEmployeeBeneficiaries.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objEmployeeBeneficiaries.BranchId = Int16.Parse(pBranchId.Value.ToString());
			objEmployeeBeneficiaries.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objEmployeeBeneficiaries.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			objEmployeeBeneficiaries.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			objEmployeeBeneficiaries.BeneficiaryDOB = DateTime.Parse(pBeneficiaryDOB.Value.ToString());
			objEmployeeBeneficiaries.Age = Int32.Parse(pAge.Value.ToString());
			objEmployeeBeneficiaries.BeneficiaryId = beneficiaryId;


			return objEmployeeBeneficiaries;
		}

		public DataTable GetAllEmployeeBeneficiaries(object beneficiaryId=null, object employeeId = null, object isActive = null)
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

			objEmployeeBeneficiaries.BeneficiaryDOB =  DateTime.Now.AddYears(-objEmployeeBeneficiaries.Age);

            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nBeneficiaryId",objEmployeeBeneficiaries.BeneficiaryId);
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeBeneficiaries.Name);
			dbCom.Parameters.AddWithValue("@p_strCNIC",objEmployeeBeneficiaries.CNIC);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeBeneficiaries.Relationship);
			dbCom.Parameters.AddWithValue("@p_nShare",objEmployeeBeneficiaries.Share);
			dbCom.Parameters.AddWithValue("@p_strAddress",objEmployeeBeneficiaries.Address);
			
			
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployeeBeneficiaries.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objEmployeeBeneficiaries.BranchId);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployeeBeneficiaries.IsActive);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objEmployeeBeneficiaries.SessionID_Update);
			dbCom.Parameters.AddWithValue("@p_dtBeneficiaryDOB",objEmployeeBeneficiaries.BeneficiaryDOB);
			//dbCom.Parameters.AddWithValue("@p_nAge",objEmployeeBeneficiaries.Age);

		

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

	#endregion 

    }
}
