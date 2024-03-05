/***************************************************************************************
'*
'*      Class Name         :    ComputerDB
'*      Class Description  :    Provides the Entity Level Functionality of table ComputerDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/6/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class ComputerDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public ComputerDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

        public Int16 InsertComputer(Computer objComputer)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertMasterComputer", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            

            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strComputerName", objComputer.ComputerName);
            dbCom.Parameters.AddWithValue("@p_strComputerDescription", objComputer.ComputerDescription);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objComputer.IsActive);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objComputer.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objComputer.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objComputer.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objComputer.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nDepartmentID", objComputer.DepartmentID);
            dbCom.Parameters.AddWithValue("@p_strIPAddress", objComputer.IPAddress);
            dbCom.Parameters.AddWithValue("@p_strMACAddress", objComputer.MACAddress);
            dbCom.Parameters.AddWithValue("@p_bIsSoftwareUpdate", objComputer.IsSoftwareUpdate);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objComputer.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objComputer.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objComputer.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objComputer.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objComputer.BranchId);

            /*Output Parameters*/
            SqlParameter pComputerID = new SqlParameter();
            pComputerID.ParameterName = "@p_nComputerID";
            pComputerID.SqlDbType = SqlDbType.SmallInt;
            pComputerID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            objComputer.ComputerID = Int16.Parse(pComputerID.Value.ToString());

            return Int16.Parse(pComputerID.Value.ToString());
        }


        public Computer GetComputer(Int16 computerID)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetComputer", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nComputerID", computerID);

            /*Output Parameters*/
            SqlParameter pComputerName = new SqlParameter();
            pComputerName.ParameterName = "@p_strComputerName";
            pComputerName.SqlDbType = SqlDbType.VarChar;
            pComputerName.Size = 50;
            pComputerName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerName);

            SqlParameter pComputerDescription = new SqlParameter();
            pComputerDescription.ParameterName = "@p_strComputerDescription";
            pComputerDescription.SqlDbType = SqlDbType.VarChar;
            pComputerDescription.Size = 50;
            pComputerDescription.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerDescription);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            SqlParameter pCreatedBy = new SqlParameter();
            pCreatedBy.ParameterName = "@p_nCreatedBy";
            pCreatedBy.SqlDbType = SqlDbType.Int;
            pCreatedBy.Size = 50;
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
            pUpdatedBy.Size = 50;
            pUpdatedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedBy);

            SqlParameter pUpdatedOn = new SqlParameter();
            pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
            pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            pUpdatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedOn);

            SqlParameter pDepartmentID = new SqlParameter();
            pDepartmentID.ParameterName = "@p_nDepartmentID";
            pDepartmentID.SqlDbType = SqlDbType.Int;
            pDepartmentID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDepartmentID);

            SqlParameter pIPAddress = new SqlParameter();
            pIPAddress.ParameterName = "@p_strIPAddress";
            pIPAddress.SqlDbType = SqlDbType.VarChar;
            pIPAddress.Size = 15;
            pIPAddress.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIPAddress);

            SqlParameter pMACAddress = new SqlParameter();
            pMACAddress.ParameterName = "@p_strMACAddress";
            pMACAddress.SqlDbType = SqlDbType.VarChar;
            pMACAddress.Size = 25;
            pMACAddress.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMACAddress);

            SqlParameter pIsSoftwareUpdate = new SqlParameter();
            pIsSoftwareUpdate.ParameterName = "@p_bIsSoftwareUpdate";
            pIsSoftwareUpdate.SqlDbType = SqlDbType.Bit;
            pIsSoftwareUpdate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsSoftwareUpdate);

            SqlParameter pTerminal = new SqlParameter();
            pTerminal.ParameterName = "@p_strTerminal";
            pTerminal.SqlDbType = SqlDbType.VarChar;
            pTerminal.Size = 50;
            pTerminal.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminal);

            SqlParameter pUpdatedTerminal = new SqlParameter();
            pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
            pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
            pUpdatedTerminal.Size = 50;
            pUpdatedTerminal.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedTerminal);

            SqlParameter pTerminalIP = new SqlParameter();
            pTerminalIP.ParameterName = "@p_strTerminalIP";
            pTerminalIP.SqlDbType = SqlDbType.VarChar;
            pTerminalIP.Size = 50;
            pTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminalIP);

            SqlParameter pUpdatedTerminalIP = new SqlParameter();
            pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
            pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
            pUpdatedTerminalIP.Size = 25;
            pUpdatedTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedTerminalIP);

            SqlParameter pBranchId = new SqlParameter();
            pBranchId.ParameterName = "@p_nBranchId";
            pBranchId.SqlDbType = SqlDbType.SmallInt;
            pBranchId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            Computer objComputer = new Computer();

            objComputer.ComputerName = pComputerName.Value.ToString();
            objComputer.ComputerDescription = pComputerDescription.Value.ToString();
            objComputer.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            objComputer.CreatedBy = Int16.Parse(pCreatedBy.Value.ToString());
            objComputer.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            objComputer.UpdatedBy = Int16.Parse(pUpdatedBy.Value.ToString());
            objComputer.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objComputer.DepartmentID = Int32.Parse(pDepartmentID.Value.ToString());
            objComputer.IPAddress = pIPAddress.Value.ToString();
            objComputer.MACAddress = pMACAddress.Value.ToString();
            objComputer.IsSoftwareUpdate = Boolean.Parse(pIsSoftwareUpdate.Value.ToString());
            objComputer.Terminal = pTerminal.Value.ToString();
            objComputer.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
            objComputer.TerminalIP = pTerminalIP.Value.ToString();
            objComputer.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
            objComputer.BranchId = Int16.Parse(pBranchId.Value.ToString());
            objComputer.ComputerID = computerID;

            return objComputer;
        }


        public DataTable GetAllComputer(object computerID = null, object computerName = null, object computerDescription = null, object isActive = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object departmentID = null, object iPAddress = null, object mACAddress = null, object isSoftwareUpdate = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null, object branchId = null)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllComputer", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (computerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }
            if (computerName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerName", computerName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerName", System.DBNull.Value);
            }
            if (computerDescription != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerDescription", computerDescription);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerDescription", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
            }
            if (createdBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
            }
            if (createdOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", createdOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", System.DBNull.Value);
            }
            if (updatedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", updatedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", System.DBNull.Value);
            }
            if (updatedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", updatedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", System.DBNull.Value);
            }
            if (iPAddress != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIPAddress", iPAddress);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strIPAddress", System.DBNull.Value);
            }
            if (mACAddress != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMACAddress", mACAddress);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strMACAddress", System.DBNull.Value);
            }
            if (isSoftwareUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsSoftwareUpdate", isSoftwareUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsSoftwareUpdate", System.DBNull.Value);
            }
            if (terminal != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", terminal);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", System.DBNull.Value);
            }
            if (updatedTerminal != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
            }
            if (terminalIP != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
            }
            if (updatedTerminalIP != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
            }
            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
            }

            DataTable dtComputer = new DataTable("Computer");

            dbAdapter.Fill(dtComputer);

            return dtComputer;
        }


		public DataTable GetAllComputerID(object employeeID)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetComputerID", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


			dbAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", employeeID);

			DataTable dtComputer = new DataTable("Computer");

			dbAdapter.Fill(dtComputer);

			return dtComputer;
		}

        public void DeleteComputer(Int16 computerID)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteComputer", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nComputerID", computerID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateComputer(Computer objComputer)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateMasterComputer", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nComputerID", objComputer.ComputerID);
            dbCom.Parameters.AddWithValue("@p_strComputerName", objComputer.ComputerName);
            dbCom.Parameters.AddWithValue("@p_strComputerDescription", objComputer.ComputerDescription);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objComputer.IsActive);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objComputer.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objComputer.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objComputer.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objComputer.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nDepartmentID", objComputer.DepartmentID);
            dbCom.Parameters.AddWithValue("@p_strIPAddress", objComputer.IPAddress);
            dbCom.Parameters.AddWithValue("@p_strMACAddress", objComputer.MACAddress);
            dbCom.Parameters.AddWithValue("@p_bIsSoftwareUpdate", objComputer.IsSoftwareUpdate);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objComputer.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objComputer.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objComputer.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objComputer.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objComputer.BranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }



	#endregion 

	}
}