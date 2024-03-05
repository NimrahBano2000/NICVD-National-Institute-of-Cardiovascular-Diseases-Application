using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
	public class UserRolesDB
	{
		#region  Attributes 

			

			#endregion

			#region  Constructors 

			public UserRolesDB()
			{

			}

			#endregion

			#region  Properties 

			#endregion

			#region  Methods 

			public void InsertRole(UserRoles objRole)
			{

				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();

				SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom = new SqlCommand("usp_InsertRole", dbConn);
				dbCom.CommandType = CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.AddWithValue("@p_strRoleName", objRole.RoleName);
				dbCom.Parameters.AddWithValue("@p_bDeleted", objRole.Deleted);
				dbCom.Parameters.AddWithValue("@p_nBranchId", objRole.BranchId);
				dbCom.Parameters.AddWithValue("@p_nCreatedBy", objRole.CreatedBy);
				dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objRole.CreatedOn);
				dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objRole.InsertedTerminal);
				dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objRole.InsertedTerminalIP);
				dbCom.Parameters.AddWithValue("@p_bIsActive", objRole.IsActive);

				///*Output Parameters*/
				//SqlParameter pRoleID = new SqlParameter();
				//pRoleID.ParameterName = "@p_nRoleID";
				//pRoleID.SqlDbType = SqlDbType.Int;
				//pRoleID.Direction = ParameterDirection.Output;
				//dbCom.Parameters.Add(pRoleID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
				//objRole.RoleID = Int32.Parse(pRoleID.Value.ToString());

				//return Int32.Parse(pRoleID.Value.ToString());
			}

			public UserRoles GetRole(Int32 roleID)
			{

				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();

				SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom = new SqlCommand("usp_GetRole", dbConn);
				dbCom.CommandType = CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.AddWithValue("@p_nRoleID", roleID);

				/*Output Parameters*/
				SqlParameter pRoleName = new SqlParameter();
				pRoleName.ParameterName = "@p_strRoleName";
				pRoleName.SqlDbType = SqlDbType.VarChar;
				pRoleName.Size = 50;
				pRoleName.Direction = ParameterDirection.Output;
				dbCom.Parameters.Add(pRoleName);

				SqlParameter pIsActive = new SqlParameter();
				pIsActive.ParameterName = "@p_bIsActive";
				pIsActive.SqlDbType = SqlDbType.Bit;
				pIsActive.Direction = ParameterDirection.Output;
				dbCom.Parameters.Add(pIsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

				UserRoles objRole = new UserRoles();

				objRole.RoleName = pRoleName.Value.ToString();
				objRole.IsActive = Boolean.Parse(pIsActive.Value.ToString());
				objRole.RoleID = roleID;

				return objRole;
			}

			public DataTable GetAllRole(object roleID = null)
			{

				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();

				SqlConnection dbConn = Connection.HMSConnection;
				SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllRole", dbConn);
				dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

				if (roleID != null)
				{
					dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", roleID);
				}
				else
				{
					dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRoleID", System.DBNull.Value);
				}
				
				DataTable dtRole = new DataTable("Role");

				dbAdapter.Fill(dtRole);

				return dtRole;
			}

			public void DeleteRole(Int32 roleID)
			{

				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();

				SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom = new SqlCommand("usp_DeleteRole", dbConn);
				dbCom.CommandType = CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.AddWithValue("@p_nRoleID", roleID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			}

			public void UpdateRole(UserRoles objRole)
			{

				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();

				SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom = new SqlCommand("usp_UpdateRole", dbConn);
				dbCom.CommandType = CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.AddWithValue("@p_nRoleID", objRole.RoleID);
				dbCom.Parameters.AddWithValue("@p_strRoleName", objRole.RoleName);
				dbCom.Parameters.AddWithValue("@p_nBranchId", objRole.BranchId);
				dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objRole.UpdatedBy);
				dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objRole.UpdatedOn);
				dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objRole.UpdatedTerminal);
				dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objRole.UpdatedTerminalIP);
				dbCom.Parameters.AddWithValue("@p_bIsActive", objRole.IsActive);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			}

			#endregion

		}
	}

