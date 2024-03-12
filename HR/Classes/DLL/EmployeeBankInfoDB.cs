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
    public class EmployeeBankInfoDB
    {
        #region  Methods 

		public void InsertEmpBankAccountInformation(EmployeeBankInfo objEmpBankAccountInformation)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
			Connection.HMSConnection.Close();

			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertEmpBankAccountInformation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nEmployeeID",objEmpBankAccountInformation.EmployeeID);
			dbCom.Parameters.Add("@p_strBankName",objEmpBankAccountInformation.BankName);
			dbCom.Parameters.Add("@p_strBranchName",objEmpBankAccountInformation.BranchName);
			dbCom.Parameters.Add("@p_strBranchCode",objEmpBankAccountInformation.BranchCode);
			dbCom.Parameters.Add("@p_strAccountTitle",objEmpBankAccountInformation.AccountTitle);
			dbCom.Parameters.Add("@p_strAccountNumber",objEmpBankAccountInformation.AccountNumber);
			dbCom.Parameters.Add("@p_bIsActive",objEmpBankAccountInformation.IsActive);
			dbCom.Parameters.Add("@p_nSessionID_Create",objEmpBankAccountInformation.SessionID_Create);
			



				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
		}

		public EmployeeBankInfo GetEmpBankAccountInformation(Int32 EmployeeiD)
		{

				if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetEmpBankAccountInformation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nEmployeeID",EmployeeiD);

 /*Output Parameters*/
			SqlParameter pID=new SqlParameter();
			pID.ParameterName="@p_nID";
			pID.SqlDbType = SqlDbType.Int;
			pID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pID);

			SqlParameter pBankName=new SqlParameter();
			pBankName.ParameterName="@p_strBankName";
			pBankName.SqlDbType = SqlDbType.VarChar;
			pBankName.Size = 70;
			pBankName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBankName);

			SqlParameter pBranchName=new SqlParameter();
			pBranchName.ParameterName="@p_strBranchName";
			pBranchName.SqlDbType = SqlDbType.VarChar;
			pBranchName.Size = 50;
			pBranchName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchName);

			SqlParameter pBranchCode=new SqlParameter();
			pBranchCode.ParameterName="@p_strBranchCode";
			pBranchCode.SqlDbType = SqlDbType.VarChar;
			pBranchCode.Size = 15;
			pBranchCode.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchCode);

			SqlParameter pAccountTitle=new SqlParameter();
			pAccountTitle.ParameterName="@p_strAccountTitle";
			pAccountTitle.SqlDbType = SqlDbType.VarChar;
			pAccountTitle.Size = 70;
			pAccountTitle.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAccountTitle);

			SqlParameter pAccountNumber=new SqlParameter();
			pAccountNumber.ParameterName="@p_strAccountNumber";
			pAccountNumber.SqlDbType = SqlDbType.VarChar;
			pAccountNumber.Size = 22;
			pAccountNumber.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAccountNumber);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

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

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeBankInfo objEmpBankAccountInformation = new EmployeeBankInfo();

			objEmpBankAccountInformation.ID = Int32.Parse(pID.Value.ToString());

			objEmpBankAccountInformation.BankName = pBankName.Value.ToString();
			objEmpBankAccountInformation.BranchName = pBranchName.Value.ToString();
			objEmpBankAccountInformation.BranchCode = pBranchCode.Value.ToString();
			objEmpBankAccountInformation.AccountTitle = pAccountTitle.Value.ToString();
			objEmpBankAccountInformation.AccountNumber = pAccountNumber.Value.ToString();
			objEmpBankAccountInformation.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objEmpBankAccountInformation.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objEmpBankAccountInformation.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			//objEmpBankAccountInformation.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objEmpBankAccountInformation.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objEmpBankAccountInformation.EmployeeID = EmployeeiD;

			return objEmpBankAccountInformation;
		}

		public DataTable GetAllEmpBankAccountInformation(object employeeID, object isActive)
		{
				if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmpBankAccountInformation", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
			}
			

			DataTable dtEmpBankAccountInformation=new DataTable("EmpBankAccountInformation");

			dbAdapter.Fill(dtEmpBankAccountInformation);

			return dtEmpBankAccountInformation;
		}

	//	public void DeleteEmpBankAccountInformation(Int32 iD)
	//	{

	//		SqlConnection dbConn = new SqlConnection(Helper.GetDBSecurityConnectionString());
	//		SqlCommand dbCom=new SqlCommand("usp_DeleteEmpBankAccountInformation", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nID",iD);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
	//	}

		public void UpdateEmpBankAccountInformation(EmployeeBankInfo objEmpBankAccountInformation)
		{

				if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmpBankAccountInformation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nID",objEmpBankAccountInformation.ID);
			dbCom.Parameters.Add("@p_nEmployeeID",objEmpBankAccountInformation.EmployeeID);
			dbCom.Parameters.Add("@p_strBankName",objEmpBankAccountInformation.BankName);
			dbCom.Parameters.Add("@p_strBranchName",objEmpBankAccountInformation.BranchName);
			dbCom.Parameters.Add("@p_strBranchCode",objEmpBankAccountInformation.BranchCode);
			dbCom.Parameters.Add("@p_strAccountTitle",objEmpBankAccountInformation.AccountTitle);
			dbCom.Parameters.Add("@p_strAccountNumber",objEmpBankAccountInformation.AccountNumber);
			dbCom.Parameters.Add("@p_bIsActive",objEmpBankAccountInformation.IsActive);
			dbCom.Parameters.Add("@p_nSessionID_Update",objEmpBankAccountInformation.SessionID_Update);
			

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 
    }
}
