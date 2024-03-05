/***************************************************************************************
'*
'*      Class Name         :    ApplicationDB
'*      Class Description  :    Provides the Entity Level Functionality of table ApplicationDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   04/02/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class ApplicationDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public ApplicationDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public Int64 InsertApplication(ApplicationBLL objApplication)
		{

            SqlConnection dbConn = Connection.FACEIDConnectionString;
			SqlCommand dbCom=new SqlCommand("usp_InsertApplication", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strCode",objApplication.Code);
			dbCom.Parameters.AddWithValue("@p_strName",objApplication.Name);
			dbCom.Parameters.AddWithValue("@p_nParentID",objApplication.ParentID);
			dbCom.Parameters.AddWithValue("@p_nDepartmentID",objApplication.DepartmentID);
			dbCom.Parameters.AddWithValue("@p_strDecription",objApplication.Decription);
			dbCom.Parameters.AddWithValue("@p_strInsertedBy",objApplication.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objApplication.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_strEditedBy", DBNull.Value);
            dbCom.Parameters.AddWithValue("@p_dtEditedOn", DBNull.Value);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objApplication.Deleted);

 /*Output Parameters*/
			SqlParameter pApplicationID=new SqlParameter();
			pApplicationID.ParameterName="@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.BigInt;
			pApplicationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			return Int64.Parse(pApplicationID.Value.ToString());
		}

		public ApplicationBLL GetApplication(Int64 applicationID)
		{

            SqlConnection dbConn = Connection.FACEIDConnectionString;
			SqlCommand dbCom=new SqlCommand("usp_GetApplication", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nApplicationID",applicationID);

 /*Output Parameters*/
			SqlParameter pCode=new SqlParameter();
			pCode.ParameterName="@p_strCode";
			pCode.SqlDbType = SqlDbType.VarChar;
			pCode.Size = 50;
			pCode.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCode);

			SqlParameter pName=new SqlParameter();
			pName.ParameterName="@p_strName";
			pName.SqlDbType = SqlDbType.VarChar;
			pName.Size = 50;
			pName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pName);

			SqlParameter pParentID=new SqlParameter();
			pParentID.ParameterName="@p_nParentID";
			pParentID.SqlDbType = SqlDbType.Int;
			pParentID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pParentID);

			SqlParameter pDepartmentID=new SqlParameter();
			pDepartmentID.ParameterName="@p_nDepartmentID";
			pDepartmentID.SqlDbType = SqlDbType.Int;
			pDepartmentID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDepartmentID);

			SqlParameter pDecription=new SqlParameter();
			pDecription.ParameterName="@p_strDecription";
			pDecription.SqlDbType = SqlDbType.VarChar;
			pDecription.Size = 50;
			pDecription.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDecription);

			SqlParameter pInsertedBy=new SqlParameter();
			pInsertedBy.ParameterName="@p_strInsertedBy";
			pInsertedBy.SqlDbType = SqlDbType.VarChar;
			pInsertedBy.Size = 50;
			pInsertedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedBy);

			SqlParameter pInsertedOn=new SqlParameter();
			pInsertedOn.ParameterName="@p_dtInsertedOn";
			pInsertedOn.SqlDbType = SqlDbType.DateTime;
			pInsertedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedOn);

			SqlParameter pEditedBy=new SqlParameter();
			pEditedBy.ParameterName="@p_strEditedBy";
			pEditedBy.SqlDbType = SqlDbType.VarChar;
			pEditedBy.Size = 50;
			pEditedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedBy);

			SqlParameter pEditedOn=new SqlParameter();
			pEditedOn.ParameterName="@p_dtEditedOn";
			pEditedOn.SqlDbType = SqlDbType.DateTime;
			pEditedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEditedOn);

			SqlParameter pDeleted=new SqlParameter();
			pDeleted.ParameterName="@p_bDeleted";
			pDeleted.SqlDbType = SqlDbType.Bit;
			pDeleted.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDeleted);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			ApplicationBLL objApplication = new ApplicationBLL();

			objApplication.Code = pCode.Value.ToString();
			objApplication.Name = pName.Value.ToString();
            if(pParentID.Value != DBNull.Value)
			    objApplication.ParentID = Int32.Parse(pParentID.Value.ToString());
			objApplication.DepartmentID = Int32.Parse(pDepartmentID.Value.ToString());
			objApplication.Decription = pDecription.Value.ToString();
			objApplication.InsertedBy = pInsertedBy.Value.ToString();
            if(pInsertedBy.Value != DBNull.Value)
			    objApplication.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
			objApplication.EditedBy = pEditedBy.Value.ToString();
            if(pEditedOn.Value != DBNull.Value)
			    objApplication.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
            if(pDeleted.Value != DBNull.Value)
			    objApplication.Deleted = Boolean.Parse(pDeleted.Value.ToString());
            objApplication.ApplicationID = applicationID;

			return objApplication;
		}

		public DataTable GetAllApplication(object applicationID, object code, object name, object parentID, object departmentID, object decription, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted)
		{

            SqlConnection dbConn = Connection.FACEIDConnectionString;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllApplication", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(applicationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",applicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",System.DBNull.Value);
			}
			if(code!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCode",code);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCode",System.DBNull.Value);
			}
			if(name!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName",name);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strName",System.DBNull.Value);
			}
			if(parentID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentID",parentID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nParentID",System.DBNull.Value);
			}
			if(departmentID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID",departmentID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID",System.DBNull.Value);
			}
			if(decription!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDecription",decription);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDecription",System.DBNull.Value);
			}
			if(insertedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy",insertedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy",System.DBNull.Value);
			}
			if(insertedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn",insertedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn",System.DBNull.Value);
			}
			if(editedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy",editedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy",System.DBNull.Value);
			}
			if(editedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn",editedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn",System.DBNull.Value);
			}
			if(deleted!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",deleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",System.DBNull.Value);
			}

			DataTable dtApplication=new DataTable("Application");

			dbAdapter.Fill(dtApplication);

			return dtApplication;
		}

		public void DeleteApplication(Int64 applicationID)
		{

            SqlConnection dbConn = Connection.FACEIDConnectionString;
			SqlCommand dbCom=new SqlCommand("usp_DeleteApplication", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nApplicationID",applicationID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateApplication(ApplicationBLL objApplication)
		{

			SqlConnection dbConn =  Connection.FACEIDConnectionString;
			SqlCommand dbCom=new SqlCommand("usp_UpdateApplication", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nApplicationID",objApplication.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_strCode",objApplication.Code);
			dbCom.Parameters.AddWithValue("@p_strName",objApplication.Name);
			dbCom.Parameters.AddWithValue("@p_nParentID",objApplication.ParentID);
			dbCom.Parameters.AddWithValue("@p_nDepartmentID",objApplication.DepartmentID);
			dbCom.Parameters.AddWithValue("@p_strDecription",objApplication.Decription);
			dbCom.Parameters.AddWithValue("@p_strInsertedBy",objApplication.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objApplication.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_strEditedBy",objApplication.EditedBy);
            if (!objApplication.EditedOn.ToString().Equals("01/01/1980 12:00:00 AM"))
			    dbCom.Parameters.AddWithValue("@p_dtEditedOn",objApplication.EditedOn);
            else
                dbCom.Parameters.AddWithValue("@p_dtEditedOn", DBNull.Value);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objApplication.Deleted);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    # region UserDefinedFunctions
        public DataTable GetAdminAllowedApplications()
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAdminAllowedApplications", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dtGetAllowedApplications = new DataTable("GetAdminAllowedApplications");
            dbAdapter.Fill(dtGetAllowedApplications);
            return dtGetAllowedApplications;
        }
        public DataTable GetAllowedParentApplications(object employeeID)
        {
            SqlConnection dbConn = Connection.FACEIDConnectionString;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllowedParentApplications", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeID", System.DBNull.Value);
            }



            DataTable dtGetAllowedParentApplications = new DataTable("GetAllowedParentApplications");

            dbAdapter.Fill(dtGetAllowedParentApplications);

            return dtGetAllowedParentApplications;
        }

        #endregion

    }
}