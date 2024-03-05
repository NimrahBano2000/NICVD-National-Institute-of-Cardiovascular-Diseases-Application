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
    internal class EmployeeDependentsDB
    {
        #region  Methods 

		public void InsertEmployeeDependents(EmployeeDependents objEmployeeDependents)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertEmployeeDependents", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeDependents.Name);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeDependents.Relationship);
			dbCom.Parameters.AddWithValue("@p_dtDofBirth",objEmployeeDependents.DofBirth);
			dbCom.Parameters.AddWithValue("@p_strCNICorBForm",objEmployeeDependents.CNICorBForm);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmployeeDependents.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmployeeDependents.CandidateID);
			dbCom.Parameters.AddWithValue("@p_strTerminal",objEmployeeDependents.Terminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP",objEmployeeDependents.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strCreatedBy",objEmployeeDependents.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployeeDependents.CreatedOn);
			
			dbCom.Parameters.AddWithValue("@p_nBranchId",objEmployeeDependents.BranchId);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployeeDependents.IsActive);

            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public EmployeeDependents GetEmployeeDependents(Int32 dependentId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetEmployeeDependents", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nDependentId",dependentId);

            /*Output Parameters*/
			SqlParameter pName=new SqlParameter();
			pName.ParameterName="@p_strName";
			pName.SqlDbType = SqlDbType.VarChar;
			pName.Size = 50;
			pName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pName);

			SqlParameter pRelationship=new SqlParameter();
			pRelationship.ParameterName="@p_strRelationship";
			pRelationship.SqlDbType = SqlDbType.VarChar;
			pRelationship.Size = 15;
			pRelationship.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRelationship);

			SqlParameter pDofBirth=new SqlParameter();
			pDofBirth.ParameterName="@p_dtDofBirth";
			pDofBirth.SqlDbType = SqlDbType.DateTime;
			pDofBirth.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDofBirth);

			SqlParameter pCNICorBForm=new SqlParameter();
			pCNICorBForm.ParameterName="@p_strCNICorBForm";
			pCNICorBForm.SqlDbType = SqlDbType.VarChar;
			pCNICorBForm.Size = 15;
			pCNICorBForm.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCNICorBForm);

			SqlParameter pEmployeeID=new SqlParameter();
			pEmployeeID.ParameterName="@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.Int;
			pEmployeeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

			SqlParameter pCandidateID=new SqlParameter();
			pCandidateID.ParameterName="@p_nCandidateID";
			pCandidateID.SqlDbType = SqlDbType.Int;
			pCandidateID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCandidateID);


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeDependents objEmployeeDependents = new EmployeeDependents();

			objEmployeeDependents.Name = pName.Value.ToString();
			objEmployeeDependents.Relationship = pRelationship.Value.ToString();
			objEmployeeDependents.DofBirth = DateTime.Parse(pDofBirth.Value.ToString());
			objEmployeeDependents.CNICorBForm = pCNICorBForm.Value.ToString();
			objEmployeeDependents.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
			objEmployeeDependents.CandidateID = Int32.Parse(pCandidateID.Value.ToString());
		
			objEmployeeDependents.DependentId = dependentId;

			return objEmployeeDependents;
		}

		public DataTable GetAllEmployeeDependents(object dependentId=null, object employeeID=null, object candidateID = null, object isActive = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmployeeDependents", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(dependentId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDependentId",dependentId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDependentId",System.DBNull.Value);
			}
			
			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",System.DBNull.Value);
			}
			if(candidateID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",candidateID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}

			DataTable dtEmployeeDependents=new DataTable("EmployeeDependents");
			dbAdapter.Fill(dtEmployeeDependents);
			return dtEmployeeDependents;
		}

		public void DeleteEmployeeDependents(Int32 dependentId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteEmployeeDependents", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nDependentId",dependentId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmployeeDependents(EmployeeDependents objEmployeeDependents)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmployeeDependents", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nDependentId",objEmployeeDependents.DependentId);
			dbCom.Parameters.AddWithValue("@p_strName",objEmployeeDependents.Name);
			dbCom.Parameters.AddWithValue("@p_strRelationship",objEmployeeDependents.Relationship);
			dbCom.Parameters.AddWithValue("@p_dtDofBirth",objEmployeeDependents.DofBirth);
			dbCom.Parameters.AddWithValue("@p_strCNICorBForm",objEmployeeDependents.CNICorBForm);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmployeeDependents.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmployeeDependents.CandidateID);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objEmployeeDependents.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objEmployeeDependents.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedBy",objEmployeeDependents.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployeeDependents.UpdatedOn);
			//dbCom.Parameters.AddWithValue("@p_nBranchId",objEmployeeDependents.BranchId);
			//dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployeeDependents.IsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
