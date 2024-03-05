/***************************************************************************************
'*
'*      Class Name         :    UserDB
'*      Class Description  :    Provides the Entity Level Functionality of table UserDB
'*      Task Owned By      :    AZADAR
'*      Creation Date      :   26/02/2020 11:45:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using XCrypt;
using Utilities;
namespace Security
{
	public class UserDB
	{

	    #region  Attributes 

		

	#endregion 

	    #region  Constructors 

		public UserDB()
		{

		}

	#endregion 

	    #region  Properties 

	#endregion 

	    #region  Methods 

	    public Int32 InsertUser(User objUser)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertUser", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLoginId",objUser.LoginId);
			dbCom.Parameters.AddWithValue("@p_nEmployeeId",objUser.EmployeeId);
            dbCom.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(objUser.Password));
			dbCom.Parameters.AddWithValue("@p_nUserTypeID",objUser.UserTypeID);
			dbCom.Parameters.AddWithValue("@p_strStatusID",objUser.StatusID);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objUser.IsActive);
			dbCom.Parameters.AddWithValue("@p_strTerminal",objUser.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objUser.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP",objUser.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objUser.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objUser.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objUser.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objUser.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objUser.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objUser.BranchId);

 /*Output Parameters*/
			SqlParameter pUserID=new SqlParameter();
			pUserID.ParameterName="@p_nUserID";
			pUserID.SqlDbType = SqlDbType.Int;
			pUserID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUserID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			objUser.UserID = Int32.Parse(pUserID.Value.ToString());

			return Int32.Parse(pUserID.Value.ToString());
		}

		public User GetUser(Int32 userID)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetUser", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nUserID",userID);

 /*Output Parameters*/
			SqlParameter pLoginId=new SqlParameter();
			pLoginId.ParameterName="@p_nLoginId";
			pLoginId.SqlDbType = SqlDbType.Int;
			pLoginId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLoginId);

			SqlParameter pEmployeeId=new SqlParameter();
			pEmployeeId.ParameterName="@p_nEmployeeId";
			pEmployeeId.SqlDbType = SqlDbType.Int;
			pEmployeeId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeId);

			SqlParameter pPassword=new SqlParameter();
			pPassword.ParameterName="@p_strPassword";
			pPassword.SqlDbType = SqlDbType.VarChar;
			pPassword.Size = 100;
			pPassword.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPassword);

			SqlParameter pUserTypeID=new SqlParameter();
			pUserTypeID.ParameterName="@p_nUserTypeID";
			pUserTypeID.SqlDbType = SqlDbType.Int;
			pUserTypeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUserTypeID);

			SqlParameter pStatusID=new SqlParameter();
			pStatusID.ParameterName="@p_strStatusID";
			pStatusID.SqlDbType = SqlDbType.VarChar;
			pStatusID.Size = 50;
			pStatusID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pStatusID);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pTerminal=new SqlParameter();
			pTerminal.ParameterName="@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.NVarChar;
			pTerminal.Size = 50;
			pTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal=new SqlParameter();
			pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP=new SqlParameter();
			pTerminalIP.ParameterName="@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP=new SqlParameter();
			pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 50;
			pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Size = 50;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedBy=new SqlParameter();
			pUpdatedBy.ParameterName="@p_nUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.Int;
			pUpdatedBy.Size = 50;
			pUpdatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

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

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			User objUser = new User();

			objUser.LoginId = Int32.Parse(pLoginId.Value.ToString());
			objUser.EmployeeId = Int32.Parse(pEmployeeId.Value.ToString());
			objUser.Password = new UserDB().Decrypt(pPassword.Value.ToString());
			objUser.UserTypeID = Int32.Parse(pUserTypeID.Value.ToString());
			objUser.StatusID = pStatusID.Value.ToString();
			objUser.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objUser.Terminal = pTerminal.Value.ToString();
			objUser.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objUser.TerminalIP = pTerminalIP.Value.ToString();
			objUser.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objUser.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objUser.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objUser.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objUser.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objUser.BranchId = Int16.Parse(pBranchId.Value.ToString());
			objUser.UserID = userID;

			return objUser;
		}

        public DataTable GetAllUser(object userID = null, object loginId = null, object employeeId = null, object password = null, object userTypeID = null, object statusID = null, object isActive = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object branchId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllUser", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(userID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
			}
			if(loginId!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLoginId", loginId);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLoginId", System.DBNull.Value);
			}
			if(employeeId!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", employeeId);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeId", System.DBNull.Value);
			}
			if(password!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword",  new UserDB().Encrypt(password.ToString()));
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPassword", System.DBNull.Value);
			}
			if(userTypeID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserTypeID", userTypeID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserTypeID", System.DBNull.Value);
			}
			if(statusID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strStatusID", statusID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strStatusID", System.DBNull.Value);
			}
			if(isActive!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			if(terminal!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", terminal);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", System.DBNull.Value);
			}
			if(updatedTerminal!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
			}
			if(terminalIP!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
			}
			if(updatedTerminalIP!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
			}
			if(createdBy!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
			}
			if(createdOn!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", createdOn);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", System.DBNull.Value);
			}
			if(updatedBy!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", updatedBy);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", System.DBNull.Value);
			}
			if(updatedOn!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", updatedOn);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", System.DBNull.Value);
			}
			if(branchId!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
			}

			DataTable dtUser=new DataTable("User");

			dbAdapter.Fill(dtUser);

			return dtUser;
		}


		public DataTable GetAllUserRoles(object userID = null,object isActive = null,  object branchId = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
				Connection.HMSConnection.Close();

			SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllUserRolesbyUserID", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (userID != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", userID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUserID", System.DBNull.Value);
			}

			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			
			if (branchId != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
			}

			DataTable dtUser = new DataTable("User");

			dbAdapter.Fill(dtUser);

			return dtUser;
		}
		public void DeleteUser(Int32 userID)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteUser", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nUserID", userID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateUser(User objUser)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateUser", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nUserID", objUser.UserID);
            dbCom.Parameters.AddWithValue("@p_nLoginId", objUser.LoginId);
            dbCom.Parameters.AddWithValue("@p_nEmployeeId", objUser.EmployeeId);
            dbCom.Parameters.AddWithValue("@p_strPassword",  new UserDB().Encrypt(objUser.Password));
            dbCom.Parameters.AddWithValue("@p_nUserTypeID", objUser.UserTypeID);
            dbCom.Parameters.AddWithValue("@p_strStatusID", objUser.StatusID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objUser.IsActive);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objUser.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objUser.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objUser.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objUser.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objUser.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objUser.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objUser.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objUser.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objUser.BranchId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

        public void ChangePaswword(User objUser)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_ChangePassword", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            dbCom.Parameters.AddWithValue("@p_nLoginId", objUser.UserID);
            dbCom.Parameters.AddWithValue("@p_strPassword", new UserDB().Encrypt(objUser.Password));
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objUser.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objUser.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedBy", objUser.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objUser.BranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

	    #endregion 

        #region User Defined Methods
        private string m_NewKey = "";
        private string m_Key = "";
        private const string m_InternalKey = "1234567891123456";
        XCryptEngine xe = new XCryptEngine(); 

        public static IDataReader Authenticate(string LoginId, string Password)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection objConn = Utilities.Connection.HMSConnection;
                //SqlCommand cmdEmployee = new SqlCommand("usp_AuthenticateEmployee", objConn);
                SqlCommand cmdUser = new SqlCommand("usp_AuthenticateUser", objConn);
                cmdUser.CommandType = CommandType.StoredProcedure;

                cmdUser.Parameters.AddWithValue("@p_LoginId", LoginId);
                cmdUser.Parameters.AddWithValue("@p_Password", new UserDB().Encrypt(Password));
                cmdUser.Parameters.AddWithValue("@p_ComputerName", SystemInformation.ComputerName);

                objConn.Open();
                SqlDataReader drUser = cmdUser.ExecuteReader(CommandBehavior.CloseConnection);
                return drUser;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                return null;
            }
        }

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
        //**************************************************************
        //New Code For Disable the PC Checking Restriction on Administrator
        //**************************************************************
        public static IDataReader Authenticate(string LoginId, string  Password, string ComputerName)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                
                SqlConnection objConn = Utilities.Connection.HMSConnection;
                //SqlCommand cmdEmployee = new SqlCommand("usp_AuthenticateEmployee", objConn);
                SqlCommand cmdUser = new SqlCommand("usp_AuthenticateUser", objConn);
                cmdUser.CommandType = CommandType.StoredProcedure;

                cmdUser.Parameters.AddWithValue("@p_LoginId", LoginId);
                cmdUser.Parameters.AddWithValue("@p_Password", new UserDB().Encrypt(Password));
                cmdUser.Parameters.AddWithValue("@p_ComputerName", ComputerName);
               // if(!(objConn.State == ConnectionState.Open))
                objConn.Open();
                SqlDataReader drUser = cmdUser.ExecuteReader(CommandBehavior.CloseConnection);
                return drUser;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                return null;
            }
        }
        public static SqlDataReader AuthenticateComputer(int ComputerID, int ApplicationID, int loginID)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();

                SqlConnection objConn = Utilities.Connection.HMSConnection;
                //SqlCommand cmdEmployee = new SqlCommand("usp_AuthenticateEmployee", objConn);
                SqlCommand cmdUser = new SqlCommand("usp_AuthenticateComputer", objConn);
                cmdUser.CommandType = CommandType.StoredProcedure;

                cmdUser.Parameters.AddWithValue("@ComputerID", ComputerID);
                cmdUser.Parameters.AddWithValue("@ApplicationID", ApplicationID);
                cmdUser.Parameters.AddWithValue("@LoginID", loginID);

                objConn.Open();
                SqlDataReader drUser = cmdUser.ExecuteReader(CommandBehavior.CloseConnection);
                return drUser;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                return null;
            }
        }
        public bool DeleteIfValidate(object IDValue, object ID, object Tablename1, object Tablename2, object Tablename3)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            int count = 0;
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_DeleteIfValidated", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@IDValue", IDValue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ID", ID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Tablename1", Tablename1);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Tablename2", Tablename2);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Tablename3", Tablename3);

            DataSet dsValidate = new DataSet("Validated");
            dbAdapter.Fill(dsValidate);

            foreach (DataTable dt in dsValidate.Tables)
            {
                if (dt.Rows.Count > 0)
                {
                    count++;
                }
            }
            if (count == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
       
		public DataTable GetBranchInformation(object branchId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetBranchInformation", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }
            

            DataTable dtBranchInformation = new DataTable("BranchInformation");

            dbAdapter.Fill(dtBranchInformation);

            return dtBranchInformation;
        }
        public void UpdateUser_Aganist_application(int EmployeeID, int ApplicationID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UserWiseDefaultApplication", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("@DefaultApplicationID", ApplicationID);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        #endregion

	}
}