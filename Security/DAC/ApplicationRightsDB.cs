/***************************************************************************************
'*
'*      Class Name         :    ApplicationRightsDB
'*      Class Description  :    Provides the Entity Level Functionality of table ApplicationRightsDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/7/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class ApplicationRightsDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public ApplicationRightsDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertApplicationRights(ApplicationRights objApplicationRights)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertApplicationRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nApplicationID", objApplicationRights.ApplicationID);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objApplicationRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objApplicationRights.EmployeeID);

 /*Output Parameters*/
			SqlParameter pApplicationRightsID=new SqlParameter();
			pApplicationRightsID.ParameterName="@p_nApplicationRightsID";
			pApplicationRightsID.SqlDbType = SqlDbType.BigInt;
			pApplicationRightsID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationRightsID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			
		}

		public ApplicationRights GetApplicationRights(Int64 applicationRightsID)
		{

			SqlConnection dbConn =  Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetApplicationRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nApplicationRightsID",applicationRightsID);

 /*Output Parameters*/
			SqlParameter pApplicationID=new SqlParameter();
			pApplicationID.ParameterName="@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.BigInt;
			pApplicationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

			SqlParameter pComputerID=new SqlParameter();
			pComputerID.ParameterName="@p_nComputerID";
			pComputerID.SqlDbType = SqlDbType.BigInt;
			pComputerID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pComputerID);

			SqlParameter pEmployeeID=new SqlParameter();
			pEmployeeID.ParameterName="@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.BigInt;
			pEmployeeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			ApplicationRights objApplicationRights = new ApplicationRights();

			objApplicationRights.ApplicationID = Int64.Parse(pApplicationID.Value.ToString());
			objApplicationRights.ComputerID = Int64.Parse(pComputerID.Value.ToString());
			objApplicationRights.EmployeeID = Int64.Parse(pEmployeeID.Value.ToString());


            return objApplicationRights;
		}

		public DataTable GetAllApplicationRights(object applicationRightsID, object applicationID, object computerID, object employeeID)
		{

			SqlConnection dbConn =  Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllApplicationRights", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(applicationRightsID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationRightsID", applicationRightsID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationRightsID", System.DBNull.Value);
			}
			if(applicationID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
			}
			if(computerID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
			}
			if(employeeID!=null)
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
			}
			else
			{
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
			}

			DataTable dtApplicationRights=new DataTable("ApplicationRights");

			dbAdapter.Fill(dtApplicationRights);

			return dtApplicationRights;
		}

        public DataTable GetAllComputerAgainstEmployeeID(object applicationRightsID, object applicationID, object computerID, object employeeID)
        {

            SqlConnection dbConn =  Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllComputersAgainstEmployee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (applicationRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationRightsID", applicationRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationRightsID", System.DBNull.Value);
            }
            if (applicationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", applicationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID", System.DBNull.Value);
            }
            if (computerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }

            DataTable dtApplicationRights = new DataTable("ApplicationRights");

            dbAdapter.Fill(dtApplicationRights);

            return dtApplicationRights;
        }

        public DataTable GetAllComputersAgainstMenusNew( object computerID, object employeeID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllComputersAgainstMenusNew", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
           
            if (computerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", computerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }

            DataTable dtApplicationRights = new DataTable("ApplicationRights");

            dbAdapter.Fill(dtApplicationRights);

            return dtApplicationRights;
        }

		public void DeleteApplicationRights(Int64 applicationRightsID)
		{

			SqlConnection dbConn =  Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteApplicationRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nApplicationRightsID", applicationRightsID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateApplicationRights(ApplicationRights objApplicationRights)
		{

			SqlConnection dbConn =  Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateApplicationRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nApplicationRightsID",objApplicationRights.ApplicationRightsID);
            dbCom.Parameters.AddWithValue("@p_nApplicationID", objApplicationRights.ApplicationID);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objApplicationRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objApplicationRights.EmployeeID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

	}
}