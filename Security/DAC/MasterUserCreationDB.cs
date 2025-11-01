using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Utilities;
using XCrypt;
namespace Security
{
    public class MasterUserCreationDB
    {
		#region  Attributes 
		private string m_NewKey = "";
		private string m_Key = "";
		private const string m_InternalKey = "1234567891123456";
		XCryptEngine xe = new XCryptEngine();
		

		#endregion

		#region  Constructors 

		public MasterUserCreationDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public Int32 InsertMasterUserCreation(MasterUserCreation objMasterUserCreation)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_InsertMasterUserCreation", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
           dbCom.Parameters.AddWithValue("@p_strLoginName", objMasterUserCreation.LoginName);
           dbCom.Parameters.AddWithValue("@p_nEmployeeId", objMasterUserCreation.EmployeeId);
           dbCom.Parameters.AddWithValue("@p_strEmployeeName", objMasterUserCreation.EmployeeName);
			if (objMasterUserCreation.IsADUser)
			{
                dbCom.Parameters.AddWithValue("@p_strPassword", objMasterUserCreation.Password);
            }
			else 
			{
                dbCom.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(objMasterUserCreation.Password.ToString()));
            }
           
           dbCom.Parameters.AddWithValue("@p_nCommitteeTypeID", objMasterUserCreation.CommitteeTypeID);
           dbCom.Parameters.AddWithValue("@p_bIsADUser", objMasterUserCreation.IsADUser);
           dbCom.Parameters.AddWithValue("@isHOD", objMasterUserCreation.IsHOD);
           dbCom.Parameters.AddWithValue("@p_nCostCenterID", objMasterUserCreation.CostCenterID);
           dbCom.Parameters.AddWithValue("@p_nUserTypeID", objMasterUserCreation.UserTypeID);
           dbCom.Parameters.AddWithValue("@p_nOrganizationID", objMasterUserCreation.OrganizationID);
           dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterUserCreation.IsActive);
           dbCom.Parameters.AddWithValue("@p_nDefaultApplicationID", objMasterUserCreation.DefaultApplicationID);
           dbCom.Parameters.AddWithValue("@p_strTerminal", objMasterUserCreation.Terminal);
           dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterUserCreation.UpdatedTerminal);
           dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMasterUserCreation.TerminalIP);
           dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterUserCreation.UpdatedTerminalIP);
           dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterUserCreation.CreatedBy);
           dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterUserCreation.CreatedOn);
           dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterUserCreation.UpdatedBy);
           dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterUserCreation.UpdatedOn);
           dbCom.Parameters.AddWithValue("@p_nBranchID", objMasterUserCreation.BranchID);



            /*Output Parameters*/
            SqlParameter pUserID = new SqlParameter();
			pUserID.ParameterName = "@p_nUserID";
			pUserID.SqlDbType = SqlDbType.Int;
			pUserID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUserID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			objMasterUserCreation.UserID = Int32.Parse(pUserID.Value.ToString());

			return Int32.Parse(pUserID.Value.ToString());
		}

		public MasterUserCreation GetMasterUserCreation(Int32 userID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_GetMasterUserCreation", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUserID", userID);

			/*Output Parameters*/
			SqlParameter pLoginName = new SqlParameter();
			pLoginName.ParameterName = "@p_strLoginName";
			pLoginName.SqlDbType = SqlDbType.NVarChar;
			pLoginName.Size = 50;
			pLoginName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pLoginName);

			SqlParameter pEmployeeId = new SqlParameter();
			pEmployeeId.ParameterName = "@p_nEmployeeId";
			pEmployeeId.SqlDbType = SqlDbType.Int;
			pEmployeeId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeId);



			SqlParameter pOrganizationId = new SqlParameter();
			pOrganizationId.ParameterName = "@p_nOrganizationID";
			pOrganizationId.SqlDbType = SqlDbType.TinyInt;
			pOrganizationId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pOrganizationId);


			SqlParameter pCommitteeID = new SqlParameter();
            pCommitteeID.ParameterName = "@CommitteeID";
            pCommitteeID.SqlDbType = SqlDbType.Int;
            pCommitteeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCommitteeID);

			SqlParameter pCostCenterId = new SqlParameter();
            pCostCenterId.ParameterName = "@CostCenterID";
            pCostCenterId.SqlDbType = SqlDbType.Int;
            pCostCenterId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenterId);

			SqlParameter pEmployeeName = new SqlParameter();
			pEmployeeName.ParameterName = "@p_strEmployeeName";
			pEmployeeName.SqlDbType = SqlDbType.VarChar;
			pEmployeeName.Size = 50;
			pEmployeeName.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeName);

			SqlParameter pPassword = new SqlParameter();
			pPassword.ParameterName = "@p_strPassword";
			pPassword.SqlDbType = SqlDbType.NVarChar;
			pPassword.Size = 100;
			pPassword.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPassword);

			SqlParameter pIsADUser = new SqlParameter();
			pIsADUser.ParameterName = "@p_bIsADUser";
			pIsADUser.SqlDbType = SqlDbType.Bit;
			pIsADUser.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsADUser);

            SqlParameter pIsHOD = new SqlParameter();
            pIsHOD.ParameterName = "@pIsHOD";
            pIsHOD.SqlDbType = SqlDbType.Bit;
            pIsHOD.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsHOD);

            SqlParameter pIsHODPurchase = new SqlParameter();
            pIsHODPurchase.ParameterName = "@pIsHODPurchase";
            pIsHODPurchase.SqlDbType = SqlDbType.Bit;
            pIsHODPurchase.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsHODPurchase);

			SqlParameter pUserTypeID = new SqlParameter();
			pUserTypeID.ParameterName = "@p_nUserTypeID";
			pUserTypeID.SqlDbType = SqlDbType.SmallInt;
			pUserTypeID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUserTypeID);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pDefaultApplicationID = new SqlParameter();
			pDefaultApplicationID.ParameterName = "@p_nDefaultApplicationID";
			pDefaultApplicationID.SqlDbType = SqlDbType.SmallInt;
			pDefaultApplicationID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDefaultApplicationID);

			SqlParameter pTerminal = new SqlParameter();
			pTerminal.ParameterName = "@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.NVarChar;
			pTerminal.Size = 50;
			pTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP = new SqlParameter();
			pTerminalIP.ParameterName = "@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 50;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pCreatedBy = new SqlParameter();
			pCreatedBy.ParameterName = "@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn = new SqlParameter();
			pCreatedOn.ParameterName = "@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedBy = new SqlParameter();
			pUpdatedBy.ParameterName = "@p_nUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.Int;
			pUpdatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

			SqlParameter pUpdatedOn = new SqlParameter();
			pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pBranchID = new SqlParameter();
			pBranchID.ParameterName = "@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.SmallInt;
			pBranchID.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			MasterUserCreation objMasterUserCreation = new MasterUserCreation();

			objMasterUserCreation.LoginName = pLoginName.Value.ToString();
			objMasterUserCreation.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString()); 
            objMasterUserCreation.CommitteeTypeID = Int32.Parse(pCommitteeID.Value.ToString());
			objMasterUserCreation.CostCenterID = Int16.Parse(pCostCenterId.Value.ToString());
            objMasterUserCreation.OrganizationID = Int16.Parse(pOrganizationId.Value.ToString());
			objMasterUserCreation.EmployeeName = pEmployeeName.Value.ToString();
			objMasterUserCreation.Password = pPassword.Value.ToString();
			objMasterUserCreation.IsADUser = Boolean.Parse(pIsADUser.Value.ToString());
            objMasterUserCreation.IsPurchaseHOD = Boolean.Parse(pIsHODPurchase.Value.ToString());
            objMasterUserCreation.IsHOD = Boolean.Parse(pIsHOD.Value.ToString());
			objMasterUserCreation.UserTypeID = Int16.Parse(pUserTypeID.Value.ToString());
			objMasterUserCreation.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterUserCreation.DefaultApplicationID = Int16.Parse(pDefaultApplicationID.Value.ToString());
			objMasterUserCreation.Terminal = pTerminal.Value.ToString();
			objMasterUserCreation.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMasterUserCreation.TerminalIP = pTerminalIP.Value.ToString();
			objMasterUserCreation.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMasterUserCreation.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMasterUserCreation.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMasterUserCreation.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMasterUserCreation.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMasterUserCreation.BranchID = Int16.Parse(pBranchID.Value.ToString());
			objMasterUserCreation.SesssionId = GetSessionIDOnLogin(userID);
			objMasterUserCreation.UserID = userID;

			return objMasterUserCreation;
		}

        public int GetSessionIDOnLogin(int userId)
        {
			
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetSessionIDForLogin", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nUserID", userId);
            dbCom.Parameters.AddWithValue("@str_Terminal", Helper.Terminal);
            dbCom.Parameters.AddWithValue("@str_TerminalIP", Helper.TerminalIP );

            /*Output Parameters*/
            SqlParameter pSessionID = new SqlParameter();
            pSessionID.ParameterName = "@p_nSessionID";
            pSessionID.SqlDbType = SqlDbType.Int;
            pSessionID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID);
			
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			
            return Int32.Parse(pSessionID.Value.ToString());

        }

        public void SetLogOutSession(int sessionId)
        {
			
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_SetLogOutSession", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
			
            dbCom.Parameters.AddWithValue("@p_nSessionID", sessionId);
            
			
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
			

        }

		public DataTable GetAllMasterUserCreation(
            object userID = null,
            object loginName = null,
            object costcenterid = null,
            object committeeID = null,
            object organizationId = null,
            object employeeId = null,
            object employeeName = null,
            object isHOD = null,
            object password = null,
            object isADUser = null,
            object userTypeID = null,
            object isActive = null,
            object branchID = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterUserCreation", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_IsHOD", isHOD ?? System.DBNull.Value);
            if (loginName != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLoginName", loginName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLoginName", System.DBNull.Value);
			}
            if (costcenterid != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", costcenterid);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCostCenterID", System.DBNull.Value);
            }
			if (employeeId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", employeeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", System.DBNull.Value);
			}
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nOrganizationID", organizationId ?? System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCommitteeTypeID", committeeID ?? System.DBNull.Value);

            if (employeeName != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeName", employeeName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeName", System.DBNull.Value);
			}
			if (password != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword", password);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword", System.DBNull.Value);
			}
			if (isADUser != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsADUser", isADUser);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsADUser", System.DBNull.Value);
			}
			if (userTypeID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserTypeID", userTypeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserTypeID", System.DBNull.Value);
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

			DataTable dtMasterUserCreation = new DataTable("MasterUserCreation");

			dbAdapter.Fill(dtMasterUserCreation);

			return dtMasterUserCreation;
		}


		public DataTable GetAllEmployeeInformation(object employeeId = null, object departmentId = null,object branchID=null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterEmployeeInformation", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (employeeId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", employeeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", System.DBNull.Value);
			}
			if (departmentId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentId", departmentId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentId", System.DBNull.Value);
			}
			
			if (branchID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
			}

			DataTable dtMasterUserCreation = new DataTable("MasterUserCreation");

			dbAdapter.Fill(dtMasterUserCreation);

			return dtMasterUserCreation;
		}

		public void DeleteMasterUserCreation(Int32 userID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_DeleteMasterUserCreation", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUserID", userID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateMasterUserCreation(MasterUserCreation objMasterUserCreation)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_UpdateMasterUserCreation", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nUserID", objMasterUserCreation.UserID);
            dbCom.Parameters.AddWithValue("@p_strLoginName", objMasterUserCreation.LoginName);
            dbCom.Parameters.AddWithValue("@p_nEmployeeId", objMasterUserCreation.EmployeeId);
            dbCom.Parameters.AddWithValue("@p_strEmployeeName", objMasterUserCreation.EmployeeName);
            if (objMasterUserCreation.IsADUser)
            {
                dbCom.Parameters.AddWithValue("@p_strPassword", objMasterUserCreation.Password);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(objMasterUserCreation.Password.ToString()));
            }
            dbCom.Parameters.AddWithValue("@p_nOrganizationID", objMasterUserCreation.OrganizationID);
            dbCom.Parameters.AddWithValue("@p_nCommitteeTypeID", objMasterUserCreation.CommitteeTypeID);
            dbCom.Parameters.AddWithValue("@p_bIsADUser", objMasterUserCreation.IsADUser);
            dbCom.Parameters.AddWithValue("@p_nCostCenterID", objMasterUserCreation.CostCenterID);
            dbCom.Parameters.AddWithValue("@p_nUserTypeID", objMasterUserCreation.UserTypeID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objMasterUserCreation.IsActive);
            dbCom.Parameters.AddWithValue("@p_nDefaultApplicationID", objMasterUserCreation.DefaultApplicationID);
            dbCom.Parameters.AddWithValue("@isHOD", objMasterUserCreation.IsHOD);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objMasterUserCreation.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objMasterUserCreation.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objMasterUserCreation.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objMasterUserCreation.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objMasterUserCreation.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objMasterUserCreation.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objMasterUserCreation.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objMasterUserCreation.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nBranchID", objMasterUserCreation.BranchID);

            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		#endregion

		#region 
		/// <summary>
		/// This method will encrypt the provided string and return encrypted string
		/// </summary>
		/// <param name="a_String"></param>
		/// <returns></returns>
		public string Encrypt(string a_String)
		{
			xe.InitializeEngine(XCryptEngine.AlgorithmType.TripleDES);
			xe.Key = m_Key;
			return xe.Encrypt(a_String);
		}


		/// <summary>
		/// This method will Decrypt the provided encrypted string and return decrypted string
		/// </summary>
		/// <param name="a_String"></param>
		/// <returns></returns>
		public string Decrypt(string a_String)
		{
			xe.InitializeEngine(XCryptEngine.AlgorithmType.TripleDES);
			xe.Key = m_Key;
			return xe.Decrypt(a_String);
		}

		public DataTable VerifyOldPassword(object userID = null, object loginName = null, object employeeId = null, object password = null, object isADUser = null, object isActive = null, object branchID = null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();


			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetVeriftyOldPassword", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (userID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
			}
			if (loginName != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLoginName", loginName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strLoginName", System.DBNull.Value);
			}
			
			if (employeeId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", employeeId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", System.DBNull.Value);
			}
			
			
			if (password != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(password.ToString()));
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword", System.DBNull.Value);
			}
			if (isADUser != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsADUser", isADUser);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsADUser", System.DBNull.Value);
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

			DataTable dtMasterUserCreation = new DataTable("MasterUserCreation");

			dbAdapter.Fill(dtMasterUserCreation);

			return dtMasterUserCreation;
		}
		public void ChangePaswword(MasterUserCreation objUser)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();

			SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom = new SqlCommand("usp_ChangePassword", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;
			dbCom.Parameters.AddWithValue("@p_strLoginName", objUser.LoginName);
			dbCom.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(objUser.Password));
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objUser.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objUser.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedBy", objUser.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_nBranchId", objUser.BranchID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public DataTable BranchInformation(object branchID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetBranchInformation", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;



            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }

            DataTable dtMasterUserCreation = new DataTable("MasterUserCreation");

            dbAdapter.Fill(dtMasterUserCreation);

            return dtMasterUserCreation;
        }

        #endregion
    }
}
