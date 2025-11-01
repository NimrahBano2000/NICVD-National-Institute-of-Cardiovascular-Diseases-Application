using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS.Classes.DLL
{
    public class DepartmentDB
    {
        #region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public DepartmentDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertDepartment(Department objDepartment)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertDepartment", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_strDepartmentName",objDepartment.DepartmentName);
			dbCom.Parameters.Add("@p_strCode",objDepartment.Code);
			dbCom.Parameters.Add("@p_bIsRevenue",objDepartment.IsRevenue);
			dbCom.Parameters.Add("@p_nCreatedBy",objDepartment.CreatedBy);
			
			dbCom.Parameters.Add("@p_strTerminal",objDepartment.Terminal);
			dbCom.Parameters.Add("@p_strTerminalIP",objDepartment.TerminalIP);
			dbCom.Parameters.Add("@p_bIsActive",objDepartment.IsActive);
			dbCom.Parameters.Add("@p_byBranchID",objDepartment.BranchID);

 
				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
		}

		public Department GetDepartment(Int32 departmentID)
		{
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetDepartment", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nDepartmentID",departmentID);

			/*Output Parameters*/
			SqlParameter pDepartmentName=new SqlParameter();
			pDepartmentName.ParameterName="@p_strDepartmentName";
			pDepartmentName.SqlDbType = SqlDbType.VarChar;
			pDepartmentName.Size = 50;
			pDepartmentName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDepartmentName);

			SqlParameter pCode=new SqlParameter();
			pCode.ParameterName="@p_strCode";
			pCode.SqlDbType = SqlDbType.VarChar;
			pCode.Size = 50;
			pCode.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCode);

			SqlParameter pIsRevenue=new SqlParameter();
			pIsRevenue.ParameterName="@p_bIsRevenue";
			pIsRevenue.SqlDbType = SqlDbType.Bit;
			pIsRevenue.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsRevenue);

			//SqlParameter pCreatedBy=new SqlParameter();
			//pCreatedBy.ParameterName="@p_nCreatedBy";
			//pCreatedBy.SqlDbType = SqlDbType.Int;
			//pCreatedBy.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedBy);

			//SqlParameter pCreatedOn=new SqlParameter();
			//pCreatedOn.ParameterName="@p_dtCreatedOn";
			//pCreatedOn.SqlDbType = SqlDbType.DateTime;
			//pCreatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedOn);

			//SqlParameter pTerminal=new SqlParameter();
			//pTerminal.ParameterName="@p_strTerminal";
			//pTerminal.SqlDbType = SqlDbType.VarChar;
			//pTerminal.Size = 50;
			//pTerminal.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pTerminal);

			//SqlParameter pTerminalIP=new SqlParameter();
			//pTerminalIP.ParameterName="@p_strTerminalIP";
			//pTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pTerminalIP.Size = 50;
			//pTerminalIP.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pTerminalIP);

			//SqlParameter pUpdatedBy=new SqlParameter();
			//pUpdatedBy.ParameterName="@p_nUpdatedBy";
			//pUpdatedBy.SqlDbType = SqlDbType.Int;
			//pUpdatedBy.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedBy);

			//SqlParameter pUpdatedOn=new SqlParameter();
			//pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			//pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			//pUpdatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedOn);

			//SqlParameter pUpdatedTerminal=new SqlParameter();
			//pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
			//pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			//pUpdatedTerminal.Size = 50;
			//pUpdatedTerminal.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedTerminal);

			//SqlParameter pUpdatedTerminalIP=new SqlParameter();
			//pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			//pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pUpdatedTerminalIP.Size = 25;
			//pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pBranchID=new SqlParameter();
			pBranchID.ParameterName="@p_byBranchID";
			pBranchID.SqlDbType = SqlDbType.TinyInt;
			pBranchID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			Department objDepartment = new Department();

			objDepartment.DepartmentName = pDepartmentName.Value.ToString();
			objDepartment.Code = pCode.Value.ToString();
			objDepartment.IsRevenue = Boolean.Parse(pIsRevenue.Value.ToString());
			//objDepartment.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			//objDepartment.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objDepartment.Terminal = pTerminal.Value.ToString();
			//objDepartment.TerminalIP = pTerminalIP.Value.ToString();
			//objDepartment.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			//objDepartment.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			//objDepartment.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			//objDepartment.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objDepartment.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objDepartment.BranchID = Byte.Parse(pBranchID.Value.ToString());
			objDepartment.DepartmentID = departmentID;

			return objDepartment;
		}

		public DataTable GetAllDepartments(object departmentID=null, object code=null, object departmentName=null,  object isRevenue=null,object isActive=null, object branchID=null)
		{
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDepartment", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                if (departmentID != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentID", departmentID);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentID", DBNull.Value);
                }

                if (code != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strCode", code);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strCode", DBNull.Value);
                }

                if (departmentName != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strDepartmentName", departmentName);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strDepartmentName", DBNull.Value);
                }

                if (isRevenue != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsRevenue", isRevenue);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsRevenue", DBNull.Value);
                }

                if (isActive != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", isActive);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", DBNull.Value);
                }

                if (branchID != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_byBranchID", branchID);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_byBranchID", DBNull.Value);
                }

                DataTable dtDepartment = new DataTable("Department");

                dbAdapter.Fill(dtDepartment);

                return dtDepartment;
            }
            catch (Exception e)
            {
               Helper.ErrorMessage(e);
			   return null;
            }
		}

		public void ToggleDepartmentStatus(Department objDepartment, bool status)
		{
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_ToggleDepartmentStatus", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nDepartmentID",objDepartment.DepartmentID);
		    dbCom.Parameters.Add("@p_bIsActive",status);

            dbCom.Parameters.Add("@p_nUpdatedBy",objDepartment.UpdatedBy);
            dbCom.Parameters.Add("@p_strUpdatedTerminal",objDepartment.UpdatedTerminal);
            dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objDepartment.UpdatedTerminalIP);


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateDepartment(Department objDepartment)
		{
			  if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateDepartment", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nDepartmentID",objDepartment.DepartmentID);
			dbCom.Parameters.Add("@p_strDepartmentName",objDepartment.DepartmentName);
			dbCom.Parameters.Add("@p_strCode",objDepartment.Code);
			dbCom.Parameters.Add("@p_bIsRevenue",objDepartment.IsRevenue);
			
			dbCom.Parameters.Add("@p_nUpdatedBy",objDepartment.UpdatedBy);
			
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objDepartment.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objDepartment.UpdatedTerminalIP);
			dbCom.Parameters.Add("@p_bIsActive",objDepartment.IsActive);
			dbCom.Parameters.Add("@p_byBranchID",objDepartment.BranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
