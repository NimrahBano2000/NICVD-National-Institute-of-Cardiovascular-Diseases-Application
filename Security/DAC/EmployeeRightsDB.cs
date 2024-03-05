/***************************************************************************************
'*
'*      Class Name         :    EmployeeRightsDB
'*      Class Description  :    Provides the Entity Level Functionality of table EmployeeRightsDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   10/28/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class EmployeeRightsDB
	{
	#region  Attributes 

		

	#endregion 

	#region  Constructors 

		public EmployeeRightsDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertEmployeeRights(EmployeeRights objEmployeeRights)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertEmployeeRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nRightsID",objEmployeeRights.RightsID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmployeeRights.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",objEmployeeRights.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID",objEmployeeRights.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView",objEmployeeRights.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert",objEmployeeRights.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate",objEmployeeRights.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete",objEmployeeRights.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint",objEmployeeRights.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview",objEmployeeRights.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery",objEmployeeRights.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport",objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nInsertedBy",objEmployeeRights.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objEmployeeRights.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy",objEmployeeRights.EditedBy);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn",objEmployeeRights.EditedOn);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objEmployeeRights.Deleted);
			dbCom.Parameters.AddWithValue("@p_nApplicationID",objEmployeeRights.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_nComputerID",objEmployeeRights.ComputerID);
			dbCom.Parameters.AddWithValue("@p_nDeletedBy",objEmployeeRights.DeletedBy);
			dbCom.Parameters.AddWithValue("@p_dtDeletedOn",objEmployeeRights.DeletedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public EmployeeRights GetEmployeeRights(Int32 rightsID)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetEmployeeRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID",rightsID);

 /*Output Parameters*/
			SqlParameter pEmployeeID=new SqlParameter();
			pEmployeeID.ParameterName="@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.Int;
			pEmployeeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

			SqlParameter pMenuItemId=new SqlParameter();
			pMenuItemId.ParameterName="@p_nMenuItemId";
			pMenuItemId.SqlDbType = SqlDbType.Int;
			pMenuItemId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pMenuItemId);

			SqlParameter pComputerRightsID=new SqlParameter();
			pComputerRightsID.ParameterName="@p_nComputerRightsID";
			pComputerRightsID.SqlDbType = SqlDbType.Int;
			pComputerRightsID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pComputerRightsID);

			SqlParameter pRghtView=new SqlParameter();
			pRghtView.ParameterName="@p_bRghtView";
			pRghtView.SqlDbType = SqlDbType.Bit;
			pRghtView.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtView);

			SqlParameter pRghtInsert=new SqlParameter();
			pRghtInsert.ParameterName="@p_bRghtInsert";
			pRghtInsert.SqlDbType = SqlDbType.Bit;
			pRghtInsert.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtInsert);

			SqlParameter pRghtUpdate=new SqlParameter();
			pRghtUpdate.ParameterName="@p_bRghtUpdate";
			pRghtUpdate.SqlDbType = SqlDbType.Bit;
			pRghtUpdate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtUpdate);

			SqlParameter pRghtDelete=new SqlParameter();
			pRghtDelete.ParameterName="@p_bRghtDelete";
			pRghtDelete.SqlDbType = SqlDbType.Bit;
			pRghtDelete.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtDelete);

			SqlParameter pRghtPrint=new SqlParameter();
			pRghtPrint.ParameterName="@p_bRghtPrint";
			pRghtPrint.SqlDbType = SqlDbType.Bit;
			pRghtPrint.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtPrint);

			SqlParameter pRghtPreview=new SqlParameter();
			pRghtPreview.ParameterName="@p_bRghtPreview";
			pRghtPreview.SqlDbType = SqlDbType.Bit;
			pRghtPreview.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtPreview);

			SqlParameter pRghtQuery=new SqlParameter();
			pRghtQuery.ParameterName="@p_bRghtQuery";
			pRghtQuery.SqlDbType = SqlDbType.Bit;
			pRghtQuery.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtQuery);

			SqlParameter pRghtExport=new SqlParameter();
			pRghtExport.ParameterName="@p_bRghtExport";
			pRghtExport.SqlDbType = SqlDbType.Bit;
			pRghtExport.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRghtExport);

            SqlParameter pRghtSuperUser = new SqlParameter();
            pRghtSuperUser.ParameterName = "@p_bRghtSuperUser";
            pRghtSuperUser.SqlDbType = SqlDbType.Bit;
            pRghtSuperUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSuperUser);

            SqlParameter pRghtUser = new SqlParameter();
            pRghtUser.ParameterName = "@p_bRghtUser";
            pRghtUser.SqlDbType = SqlDbType.Bit;
            pRghtUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtUser);

            SqlParameter pRghtAdmin = new SqlParameter();
            pRghtAdmin.ParameterName = "@p_bRghtAdmin";
            pRghtAdmin.SqlDbType = SqlDbType.Bit;
            pRghtAdmin.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtAdmin);

            SqlParameter pRghtSpecial = new SqlParameter();
            pRghtSpecial.ParameterName = "@p_bRghtSpecial";
            pRghtSpecial.SqlDbType = SqlDbType.Bit;
            pRghtSpecial.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSpecial);

			SqlParameter pInsertedBy=new SqlParameter();
			pInsertedBy.ParameterName="@p_nInsertedBy";
			pInsertedBy.SqlDbType = SqlDbType.Int;
			pInsertedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedBy);

			SqlParameter pInsertedOn=new SqlParameter();
			pInsertedOn.ParameterName="@p_dtInsertedOn";
			pInsertedOn.SqlDbType = SqlDbType.DateTime;
			pInsertedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedOn);

			SqlParameter pEditedBy=new SqlParameter();
			pEditedBy.ParameterName="@p_nEditedBy";
			pEditedBy.SqlDbType = SqlDbType.Int;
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

			SqlParameter pApplicationID=new SqlParameter();
			pApplicationID.ParameterName="@p_nApplicationID";
			pApplicationID.SqlDbType = SqlDbType.Int;
			pApplicationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApplicationID);

			SqlParameter pComputerID=new SqlParameter();
			pComputerID.ParameterName="@p_nComputerID";
			pComputerID.SqlDbType = SqlDbType.Int;
			pComputerID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pComputerID);

			SqlParameter pDeletedBy=new SqlParameter();
			pDeletedBy.ParameterName="@p_nDeletedBy";
			pDeletedBy.SqlDbType = SqlDbType.Int;
			pDeletedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDeletedBy);

			SqlParameter pDeletedOn=new SqlParameter();
			pDeletedOn.ParameterName="@p_dtDeletedOn";
			pDeletedOn.SqlDbType = SqlDbType.DateTime;
			pDeletedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDeletedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			EmployeeRights objEmployeeRights = new EmployeeRights();

			objEmployeeRights.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
			objEmployeeRights.MenuItemId = Int32.Parse(pMenuItemId.Value.ToString());
			objEmployeeRights.ComputerRightsID = Int32.Parse(pComputerRightsID.Value.ToString());
			objEmployeeRights.RghtView = Boolean.Parse(pRghtView.Value.ToString());
			objEmployeeRights.RghtInsert = Boolean.Parse(pRghtInsert.Value.ToString());
			objEmployeeRights.RghtUpdate = Boolean.Parse(pRghtUpdate.Value.ToString());
			objEmployeeRights.RghtDelete = Boolean.Parse(pRghtDelete.Value.ToString());
			objEmployeeRights.RghtPrint = Boolean.Parse(pRghtPrint.Value.ToString());
			objEmployeeRights.RghtPreview = Boolean.Parse(pRghtPreview.Value.ToString());
			objEmployeeRights.RghtQuery = Boolean.Parse(pRghtQuery.Value.ToString());
			objEmployeeRights.RghtExport = Boolean.Parse(pRghtExport.Value.ToString());
            objEmployeeRights.RghtSuperUser = Boolean.Parse(pRghtSuperUser.Value.ToString());
            objEmployeeRights.RghtUser = Boolean.Parse(pRghtUser.Value.ToString());
            objEmployeeRights.RghtAdmin = Boolean.Parse(pRghtAdmin.Value.ToString());
            objEmployeeRights.RghtSpecial = Boolean.Parse(pRghtSpecial.Value.ToString());
            if (pInsertedBy.Value != DBNull.Value)
			objEmployeeRights.InsertedBy = Int32.Parse(pInsertedBy.Value.ToString());
            if (pInsertedOn.Value != DBNull.Value)
			objEmployeeRights.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            if (pEditedBy.Value != DBNull.Value)
			objEmployeeRights.EditedBy = Int32.Parse(pEditedBy.Value.ToString());
            if (pEditedOn.Value != DBNull.Value)
			objEmployeeRights.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
			objEmployeeRights.Deleted = Boolean.Parse(pDeleted.Value.ToString());
			objEmployeeRights.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
			objEmployeeRights.ComputerID = Int32.Parse(pComputerID.Value.ToString());
            if (pDeletedBy.Value != DBNull.Value)
			objEmployeeRights.DeletedBy = Int32.Parse(pDeletedBy.Value.ToString());
            if (pDeletedOn.Value != DBNull.Value)
			objEmployeeRights.DeletedOn = DateTime.Parse(pDeletedOn.Value.ToString());
            objEmployeeRights.RightsID = rightsID;

			return objEmployeeRights;
		}

		public DataTable GetAllEmployeeRights(object rightsID, object employeeID, object menuItemId, object computerRightsID, object rghtView, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object rghtPreview, object rghtQuery, object rghtExport, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted, object applicationID, object computerID, object deletedBy, object deletedOn)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllEmployeeRights", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(rightsID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID",rightsID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID",System.DBNull.Value);
			}
			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID",System.DBNull.Value);
			}
			if(menuItemId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",menuItemId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId",System.DBNull.Value);
			}
			if(computerRightsID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID",computerRightsID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID",System.DBNull.Value);
			}
			if(rghtView!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView",rghtView);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView",System.DBNull.Value);
			}
			if(rghtInsert!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert",rghtInsert);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert",System.DBNull.Value);
			}
			if(rghtUpdate!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate",rghtUpdate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate",System.DBNull.Value);
			}
			if(rghtDelete!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete",rghtDelete);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete",System.DBNull.Value);
			}
			if(rghtPrint!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint",rghtPrint);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint",System.DBNull.Value);
			}
			if(rghtPreview!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview",rghtPreview);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview",System.DBNull.Value);
			}
			if(rghtQuery!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery",rghtQuery);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery",System.DBNull.Value);
			}
			if(rghtExport!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport",rghtExport);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport",System.DBNull.Value);
			}

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
			if(insertedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy",insertedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy",System.DBNull.Value);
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
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy",editedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy",System.DBNull.Value);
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
			if(applicationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",applicationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nApplicationID",System.DBNull.Value);
			}
			if(computerID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID",computerID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID",System.DBNull.Value);
			}
			if(deletedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy",deletedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy",System.DBNull.Value);
			}
			if(deletedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn",deletedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn",System.DBNull.Value);
			}

			DataTable dtEmployeeRights=new DataTable("EmployeeRights");

			dbAdapter.Fill(dtEmployeeRights);

			return dtEmployeeRights;
		}


        public DataTable GetAllEmployeeRights(object rightsID, object employeeID, object menuItemId, object computerRightsID, object rghtView, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object rghtPreview, object rghtQuery, object rghtExport, object rghtSuperUser, object rghtUser, object rghtAdmin, object rghtSpecial, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted, object applicationID, object computerID, object deletedBy, object deletedOn)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeRights", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (computerRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", computerRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", System.DBNull.Value);
            }
            if (rghtView != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
            }
            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }
            if (rghtPreview != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", rghtPreview);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", System.DBNull.Value);
            }
            if (rghtQuery != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", rghtQuery);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", System.DBNull.Value);
            }
            if (rghtExport != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", rghtExport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", System.DBNull.Value);
            }

            if (rghtSuperUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", rghtSuperUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            }


            if (rghtUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", rghtUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            }


            if (rghtAdmin != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", rghtAdmin);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            }

            if (rghtSpecial != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", rghtSpecial);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            }
            if (insertedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", insertedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (editedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", editedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", System.DBNull.Value);
            }
            if (editedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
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
            if (deletedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy", deletedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy", System.DBNull.Value);
            }
            if (deletedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn", deletedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            return dtEmployeeRights;
        }


       
		public void DeleteEmployeeRights(Int32 rightsID)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteEmployeeRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID",rightsID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateEmployeeRights(EmployeeRights objEmployeeRights)
		{

			SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateEmployeeRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nRightsID",objEmployeeRights.RightsID);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objEmployeeRights.EmployeeID);
			dbCom.Parameters.AddWithValue("@p_nMenuItemId",objEmployeeRights.MenuItemId);
			dbCom.Parameters.AddWithValue("@p_nComputerRightsID",objEmployeeRights.ComputerRightsID);
			dbCom.Parameters.AddWithValue("@p_bRghtView",objEmployeeRights.RghtView);
			dbCom.Parameters.AddWithValue("@p_bRghtInsert",objEmployeeRights.RghtInsert);
			dbCom.Parameters.AddWithValue("@p_bRghtUpdate",objEmployeeRights.RghtUpdate);
			dbCom.Parameters.AddWithValue("@p_bRghtDelete",objEmployeeRights.RghtDelete);
			dbCom.Parameters.AddWithValue("@p_bRghtPrint",objEmployeeRights.RghtPrint);
			dbCom.Parameters.AddWithValue("@p_bRghtPreview",objEmployeeRights.RghtPreview);
			dbCom.Parameters.AddWithValue("@p_bRghtQuery",objEmployeeRights.RghtQuery);
			dbCom.Parameters.AddWithValue("@p_bRghtExport",objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nInsertedBy",objEmployeeRights.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objEmployeeRights.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_nEditedBy",objEmployeeRights.EditedBy);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn",objEmployeeRights.EditedOn);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objEmployeeRights.Deleted);
			dbCom.Parameters.AddWithValue("@p_nApplicationID",objEmployeeRights.ApplicationID);
			dbCom.Parameters.AddWithValue("@p_nComputerID",objEmployeeRights.ComputerID);
			dbCom.Parameters.AddWithValue("@p_nDeletedBy",objEmployeeRights.DeletedBy);
			dbCom.Parameters.AddWithValue("@p_dtDeletedOn",objEmployeeRights.DeletedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    #region UserDefinedFunctions
        
        public DataRow GetEmployeeRights(object rightsID, object employeeID, object menuItemId, object computerRightsID, object rghtView, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeRight", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }

            if (computerRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", computerRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", System.DBNull.Value);
            }

            if (rghtView != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
            }

            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            if (insertedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", insertedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (editedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", editedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", System.DBNull.Value);
            }
            if (editedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("");

            dbAdapter.Fill(dtEmployeeRights);

            if (dtEmployeeRights.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dtEmployeeRights.Rows[0];
            }
        }
       
        public DataRow GetEmployeeRights(object rightsID, object employeeID, object menuItemId, object computerRightsID, object rghtView, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object rghtSuperUser, object rghtUser, object rghtAdmin, object rghtSpecial, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeRight", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }

            if (computerRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", computerRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", System.DBNull.Value);
            }

            if (rghtView != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
            }

            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }

            if (rghtSuperUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", rghtSuperUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            }


            if (rghtUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", rghtUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            }


            if (rghtAdmin != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", rghtAdmin);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            }

            if (rghtSpecial != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", rghtSpecial);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            }

            if (insertedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", insertedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (editedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", editedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", System.DBNull.Value);
            }
            if (editedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("");

            dbAdapter.Fill(dtEmployeeRights);

            if (dtEmployeeRights.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dtEmployeeRights.Rows[0];
            }
        }
        
        public bool RightExist(object MenuID, object employeeID,object Right)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_IsRightExist", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (MenuID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@MenuID", MenuID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@MenuID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@employeeID", System.DBNull.Value);
            }
            if (Right != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Right", Right);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Right", System.DBNull.Value);
            }
           

            DataTable dtEmployeeRights = new DataTable("");

            dbAdapter.Fill(dtEmployeeRights);

            if (dtEmployeeRights.Rows.Count == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void InsertMenusRights(EmployeeRights objEmployeeRights)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertMenusRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nRightsID",objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objEmployeeRights.ComputerRightsID);
            dbCom.Parameters.AddWithValue("@p_bRghtView", objEmployeeRights.RghtView);
            dbCom.Parameters.AddWithValue("@p_bRghtInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_bRghtDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_bRghtPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_bRghtPreview", objEmployeeRights.RghtPreview);
            dbCom.Parameters.AddWithValue("@p_bRghtQuery", objEmployeeRights.RghtQuery);
            dbCom.Parameters.AddWithValue("@p_bRghtExport", objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nInsertedBy", objEmployeeRights.InsertedBy);
            dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objEmployeeRights.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_nEditedBy", objEmployeeRights.EditedBy);
            dbCom.Parameters.AddWithValue("@p_dtEditedOn", objEmployeeRights.EditedOn);
            dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);
            dbCom.Parameters.AddWithValue("@p_nApplicationID", objEmployeeRights.ApplicationID);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objEmployeeRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_nDeletedBy", objEmployeeRights.DeletedBy);
            dbCom.Parameters.AddWithValue("@p_dtDeletedOn", objEmployeeRights.DeletedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable GetAllMenusRights(object rightsID = null, object employeeID = null, object menuItemId = null, object computerRightsID = null, object rghtView = null, object rghtInsert = null, object rghtUpdate = null, object rghtDelete = null, object rghtPrint = null, object rghtPreview = null, object rghtQuery = null, object rghtExport = null, object insertedBy = null, object insertedOn = null, object editedBy = null, object editedOn = null, object deleted = null, object applicationID = null, object computerID = null, object deletedBy = null, object deletedOn=null)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenusRights", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (computerRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", computerRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsID", System.DBNull.Value);
            }
            if (rghtView != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
            }
            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }
            if (rghtPreview != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", rghtPreview);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPreview", System.DBNull.Value);
            }
            if (rghtQuery != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", rghtQuery);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtQuery", System.DBNull.Value);
            }
            if (rghtExport != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", rghtExport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtExport", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            if (insertedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", insertedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nInsertedBy", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (editedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", editedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEditedBy", System.DBNull.Value);
            }
            if (editedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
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
            if (deletedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy", deletedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeletedBy", System.DBNull.Value);
            }
            if (deletedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn", deletedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtDeletedOn", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            return dtEmployeeRights;
        }

        public void UpdateMenusRights(EmployeeRights objEmployeeRights)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateMenusRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_nComputerRightsID", objEmployeeRights.ComputerRightsID);
            dbCom.Parameters.AddWithValue("@p_bRghtView", objEmployeeRights.RghtView);
            dbCom.Parameters.AddWithValue("@p_bRghtInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_bRghtDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_bRghtPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_bRghtPreview", objEmployeeRights.RghtPreview);
            dbCom.Parameters.AddWithValue("@p_bRghtQuery", objEmployeeRights.RghtQuery);
            dbCom.Parameters.AddWithValue("@p_bRghtExport", objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nInsertedBy", objEmployeeRights.InsertedBy);
            dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objEmployeeRights.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_nEditedBy", objEmployeeRights.EditedBy);
            dbCom.Parameters.AddWithValue("@p_dtEditedOn", objEmployeeRights.EditedOn);
            dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);
            dbCom.Parameters.AddWithValue("@p_nApplicationID", objEmployeeRights.ApplicationID);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objEmployeeRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_nDeletedBy", objEmployeeRights.DeletedBy);
            dbCom.Parameters.AddWithValue("@p_dtDeletedOn", objEmployeeRights.DeletedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataRow GetMenusRight(object rightsID, object employeeID, object menuItemId, object computerRightsID, object rghtView, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object insertedBy, object insertedOn, object editedBy, object editedOn, object deleted)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMenuRight", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }

            if (computerRightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", computerRightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerRightsId", System.DBNull.Value);
            }

            if (rghtView != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", rghtView);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtView", System.DBNull.Value);
            }

            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            if (insertedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", insertedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInsertedBy", System.DBNull.Value);
            }
            if (insertedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", insertedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtInsertedOn", System.DBNull.Value);
            }
            if (editedBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", editedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEditedBy", System.DBNull.Value);
            }
            if (editedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", editedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtEditedOn", System.DBNull.Value);
            }
            if (deleted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", deleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("");

            dbAdapter.Fill(dtEmployeeRights);

            if (dtEmployeeRights.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dtEmployeeRights.Rows[0];
            }
        }

        public void CompleteEmployeeMirror(int OldEmployeeID,int NewEmployeeID,int ComputerID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("sp_EmployeesMirror", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@OldEmployeeID", OldEmployeeID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@NewEmployeeID", NewEmployeeID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@MenuID", System.DBNull.Value); 
            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            foreach (DataRow dr in dtEmployeeRights.Rows)
            {

                EmployeeRights m_objEmployeeRights = new EmployeeRights();

                m_objEmployeeRights.RghtView = Convert.ToBoolean(dr["RghtView"]);
                m_objEmployeeRights.RghtInsert = Convert.ToBoolean(dr["RghtInsert"]);
                m_objEmployeeRights.RghtDelete = Convert.ToBoolean(dr["RghtDelete"]);
                m_objEmployeeRights.RghtUpdate = Convert.ToBoolean(dr["RghtUpdate"]);
                m_objEmployeeRights.RghtPrint = Convert.ToBoolean(dr["RghtPrint"]);
                        //////////////////////////////////////////////////////////////////////////////////////////
                m_objEmployeeRights.RghtPreview = Convert.ToBoolean(dr["RghtPreview"]);
                m_objEmployeeRights.RghtQuery = Convert.ToBoolean(dr["RghtQuery"]);
                m_objEmployeeRights.RghtExport = Convert.ToBoolean(dr["RghtExport"]);
                        //////////////////////////////////////////////////////////////////////////////////////////


                        //////////////////////////////////////////////////////////////////////////////////////////
                m_objEmployeeRights.RghtSuperUser = Convert.ToBoolean(dr["RghtSuperUser"]);
                m_objEmployeeRights.RghtUser = Convert.ToBoolean(dr["RghtUser"]);
                m_objEmployeeRights.RghtAdmin = Convert.ToBoolean(dr["RghtAdmin"]);
                m_objEmployeeRights.RghtSpecial = Convert.ToBoolean(dr["RghtSpecial"]);
                        //////////////////////////////////////////////////////////////////////////////////////////


                        m_objEmployeeRights.MenuItemId = Convert.ToInt32(dr["MenuItemId"]);
                        m_objEmployeeRights.EmployeeID = NewEmployeeID;//Convert.ToInt32(dr["MenuItemId"]);
                        m_objEmployeeRights.ComputerRightsID = ComputerID == 0 ? Convert.ToInt32(dr["ComputerRightsID"]) : ComputerID;

                       
                m_objEmployeeRights.ComputerID =ComputerID==0?Convert.ToInt32(dr["ComputerRightsID"]):ComputerID;
                       
                        m_objEmployeeRights.ApplicationID = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["ApplicationID"].ToString());
                        ///////////////////////
                        dtEmployeeRights = GetAllMenusRights(null, m_objEmployeeRights.EmployeeID, m_objEmployeeRights.MenuItemId, ComputerID == 0 ? Convert.ToInt32(dr["ComputerRightsID"]) : ComputerID, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null, null);
                        if (dtEmployeeRights.Rows.Count == 0)
                        {
                            m_objEmployeeRights.InsertedBy = m_objEmployeeRights.EmployeeID;
                            m_objEmployeeRights.InsertedOn = DateTime.Now;
                            InsertMenusRights(m_objEmployeeRights);
                        }
                        else
                        {
                            Security.EmployeeRights objEmployeeRights1 = new Security.EmployeeRights();

                            DataRow _drr = GetMenusRight(dtEmployeeRights.Rows[0]["RightsID"].ToString(),null,null,null,null,null,null,null,null,null,null,null,null,null);
                            //////////////////////////////////////////////////////////////////////////////////////////
                            m_objEmployeeRights.RghtSuperUser = Convert.ToBoolean(dr["RghtSuperUser"]);
                            m_objEmployeeRights.RghtUser = Convert.ToBoolean(dr["RghtUser"]);
                            m_objEmployeeRights.RghtAdmin = Convert.ToBoolean(dr["RghtAdmin"]);
                            m_objEmployeeRights.RghtSpecial = Convert.ToBoolean(dr["RghtSpecial"]);
                            //////////////////////////////////////////////////////////////////////////////////////////
                            m_objEmployeeRights.InsertedBy = objEmployeeRights1.InsertedBy;
                            m_objEmployeeRights.InsertedOn = objEmployeeRights1.InsertedOn;
                            m_objEmployeeRights.EditedBy = m_objEmployeeRights.EmployeeID;
                            m_objEmployeeRights.EditedOn = DateTime.Now;
                            m_objEmployeeRights.RightsID = int.Parse(_drr["RightsID"].ToString());
                            UpdateMenusRights(m_objEmployeeRights);
                        }
                    
                
            
            }

        }

        public void CompleteEmployeeMirror(int OldEmployeeID, int NewEmployeeID,int MenuID, int ComputerID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("sp_EmployeesMirror", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@OldEmployeeID", OldEmployeeID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@NewEmployeeID", NewEmployeeID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@MenuID", MenuID);

            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            foreach (DataRow dr in dtEmployeeRights.Rows)
            {

                EmployeeRights m_objEmployeeRights = new EmployeeRights();

                m_objEmployeeRights.RghtView = Convert.ToBoolean(dr["RghtView"]);
                m_objEmployeeRights.RghtInsert = Convert.ToBoolean(dr["RghtInsert"]);
                m_objEmployeeRights.RghtDelete = Convert.ToBoolean(dr["RghtDelete"]);
                m_objEmployeeRights.RghtUpdate = Convert.ToBoolean(dr["RghtUpdate"]);
                m_objEmployeeRights.RghtPrint = Convert.ToBoolean(dr["RghtPrint"]);
                //////////////////////////////////////////////////////////////////////////////////////////
                m_objEmployeeRights.RghtPreview = Convert.ToBoolean(dr["RghtPreview"]);
                m_objEmployeeRights.RghtQuery = Convert.ToBoolean(dr["RghtQuery"]);
                m_objEmployeeRights.RghtExport = Convert.ToBoolean(dr["RghtExport"]);
                //////////////////////////////////////////////////////////////////////////////////////////


                //////////////////////////////////////////////////////////////////////////////////////////
                m_objEmployeeRights.RghtSuperUser = Convert.ToBoolean(dr["RghtSuperUser"]);
                m_objEmployeeRights.RghtUser = Convert.ToBoolean(dr["RghtUser"]);
                m_objEmployeeRights.RghtAdmin = Convert.ToBoolean(dr["RghtAdmin"]);
                m_objEmployeeRights.RghtSpecial = Convert.ToBoolean(dr["RghtSpecial"]);
                //////////////////////////////////////////////////////////////////////////////////////////


                m_objEmployeeRights.MenuItemId = Convert.ToInt32(dr["MenuItemId"]);
                m_objEmployeeRights.EmployeeID = NewEmployeeID;//Convert.ToInt32(dr["MenuItemId"]);
                m_objEmployeeRights.ComputerRightsID = ComputerID == 0 ? Convert.ToInt32(dr["ComputerRightsID"]) : ComputerID;


                m_objEmployeeRights.ComputerID = ComputerID == 0 ? Convert.ToInt32(dr["ComputerRightsID"]) : ComputerID;

                m_objEmployeeRights.ApplicationID = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["ApplicationID"].ToString());
                ///////////////////////
                dtEmployeeRights = GetAllMenusRights(null, m_objEmployeeRights.EmployeeID, m_objEmployeeRights.MenuItemId, ComputerID == 0 ? Convert.ToInt32(dr["ComputerRightsID"]) : ComputerID, null, null, null, null, null, null, null, null, null, null, null, null, false, null, null, null, null);
                if (dtEmployeeRights.Rows.Count == 0)
                {
                    m_objEmployeeRights.InsertedBy = m_objEmployeeRights.EmployeeID;
                    m_objEmployeeRights.InsertedOn = DateTime.Now;
                    InsertMenusRights(m_objEmployeeRights);
                }
                else
                {
                    Security.EmployeeRights objEmployeeRights1 = new Security.EmployeeRights();

                    DataRow _drr = GetMenusRight(dtEmployeeRights.Rows[0]["RightsID"].ToString(), null, null, null, null, null, null, null, null, null, null, null, null, null);
                    //////////////////////////////////////////////////////////////////////////////////////////
                    m_objEmployeeRights.RghtSuperUser = Convert.ToBoolean(dr["RghtSuperUser"]);
                    m_objEmployeeRights.RghtUser = Convert.ToBoolean(dr["RghtUser"]);
                    m_objEmployeeRights.RghtAdmin = Convert.ToBoolean(dr["RghtAdmin"]);
                    m_objEmployeeRights.RghtSpecial = Convert.ToBoolean(dr["RghtSpecial"]);
                    //////////////////////////////////////////////////////////////////////////////////////////
                    m_objEmployeeRights.InsertedBy = objEmployeeRights1.InsertedBy;
                    m_objEmployeeRights.InsertedOn = objEmployeeRights1.InsertedOn;
                    m_objEmployeeRights.EditedBy = m_objEmployeeRights.EmployeeID;
                    m_objEmployeeRights.EditedOn = DateTime.Now;
                    m_objEmployeeRights.RightsID = int.Parse(_drr["RightsID"].ToString());
                    UpdateMenusRights(m_objEmployeeRights);
                }



            }

        }

        public void CompleteEmployeeMirrorComputerWise(int OldEmployeeID, int NewEmployeeID,int NewComputerID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("sp_EmployeesMirrorComputerWise", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nRightsID",objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@OldEmployeeID", OldEmployeeID);
            dbCom.Parameters.AddWithValue("@NewEmployeeID", NewEmployeeID);
            dbCom.Parameters.AddWithValue("@NewComputerID", NewComputerID);
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public EmployeeRights GetMenuRights(Int32 rightsID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetMenusRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", rightsID);

            /*Output Parameters*/
            SqlParameter pEmployeeID = new SqlParameter();
            pEmployeeID.ParameterName = "@p_nEmployeeID";
            pEmployeeID.SqlDbType = SqlDbType.Int;
            pEmployeeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeID);

            SqlParameter pMenuItemId = new SqlParameter();
            pMenuItemId.ParameterName = "@p_nMenuItemId";
            pMenuItemId.SqlDbType = SqlDbType.Int;
            pMenuItemId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMenuItemId);

            SqlParameter pComputerRightsID = new SqlParameter();
            pComputerRightsID.ParameterName = "@p_nComputerRightsID";
            pComputerRightsID.SqlDbType = SqlDbType.Int;
            pComputerRightsID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerRightsID);

            SqlParameter pRghtView = new SqlParameter();
            pRghtView.ParameterName = "@p_bRghtView";
            pRghtView.SqlDbType = SqlDbType.Bit;
            pRghtView.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtView);

            SqlParameter pRghtInsert = new SqlParameter();
            pRghtInsert.ParameterName = "@p_bRghtInsert";
            pRghtInsert.SqlDbType = SqlDbType.Bit;
            pRghtInsert.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtInsert);

            SqlParameter pRghtUpdate = new SqlParameter();
            pRghtUpdate.ParameterName = "@p_bRghtUpdate";
            pRghtUpdate.SqlDbType = SqlDbType.Bit;
            pRghtUpdate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtUpdate);

            SqlParameter pRghtDelete = new SqlParameter();
            pRghtDelete.ParameterName = "@p_bRghtDelete";
            pRghtDelete.SqlDbType = SqlDbType.Bit;
            pRghtDelete.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtDelete);

            SqlParameter pRghtPrint = new SqlParameter();
            pRghtPrint.ParameterName = "@p_bRghtPrint";
            pRghtPrint.SqlDbType = SqlDbType.Bit;
            pRghtPrint.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtPrint);

            SqlParameter pRghtPreview = new SqlParameter();
            pRghtPreview.ParameterName = "@p_bRghtPreview";
            pRghtPreview.SqlDbType = SqlDbType.Bit;
            pRghtPreview.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtPreview);

            SqlParameter pRghtQuery = new SqlParameter();
            pRghtQuery.ParameterName = "@p_bRghtQuery";
            pRghtQuery.SqlDbType = SqlDbType.Bit;
            pRghtQuery.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtQuery);

            SqlParameter pRghtExport = new SqlParameter();
            pRghtExport.ParameterName = "@p_bRghtExport";
            pRghtExport.SqlDbType = SqlDbType.Bit;
            pRghtExport.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtExport);

            SqlParameter pRghtSuperUser = new SqlParameter();
            pRghtSuperUser.ParameterName = "@p_bRghtSuperUser";
            pRghtSuperUser.SqlDbType = SqlDbType.Bit;
            pRghtSuperUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSuperUser);

            SqlParameter pRghtUser = new SqlParameter();
            pRghtUser.ParameterName = "@p_bRghtUser";
            pRghtUser.SqlDbType = SqlDbType.Bit;
            pRghtUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtUser);

            SqlParameter pRghtAdmin = new SqlParameter();
            pRghtAdmin.ParameterName = "@p_bRghtAdmin";
            pRghtAdmin.SqlDbType = SqlDbType.Bit;
            pRghtAdmin.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtAdmin);

            SqlParameter pRghtSpecial = new SqlParameter();
            pRghtSpecial.ParameterName = "@p_bRghtSpecial";
            pRghtSpecial.SqlDbType = SqlDbType.Bit;
            pRghtSpecial.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSpecial);

            SqlParameter pInsertedBy = new SqlParameter();
            pInsertedBy.ParameterName = "@p_nInsertedBy";
            pInsertedBy.SqlDbType = SqlDbType.Int;
            pInsertedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedBy);

            SqlParameter pInsertedOn = new SqlParameter();
            pInsertedOn.ParameterName = "@p_dtInsertedOn";
            pInsertedOn.SqlDbType = SqlDbType.DateTime;
            pInsertedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedOn);

            SqlParameter pEditedBy = new SqlParameter();
            pEditedBy.ParameterName = "@p_nEditedBy";
            pEditedBy.SqlDbType = SqlDbType.Int;
            pEditedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEditedBy);

            SqlParameter pEditedOn = new SqlParameter();
            pEditedOn.ParameterName = "@p_dtEditedOn";
            pEditedOn.SqlDbType = SqlDbType.DateTime;
            pEditedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEditedOn);

            SqlParameter pDeleted = new SqlParameter();
            pDeleted.ParameterName = "@p_bDeleted";
            pDeleted.SqlDbType = SqlDbType.Bit;
            pDeleted.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDeleted);

            SqlParameter pApplicationID = new SqlParameter();
            pApplicationID.ParameterName = "@p_nApplicationID";
            pApplicationID.SqlDbType = SqlDbType.Int;
            pApplicationID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pApplicationID);

            SqlParameter pComputerID = new SqlParameter();
            pComputerID.ParameterName = "@p_nComputerID";
            pComputerID.SqlDbType = SqlDbType.Int;
            pComputerID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerID);

            SqlParameter pDeletedBy = new SqlParameter();
            pDeletedBy.ParameterName = "@p_nDeletedBy";
            pDeletedBy.SqlDbType = SqlDbType.Int;
            pDeletedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDeletedBy);

            SqlParameter pDeletedOn = new SqlParameter();
            pDeletedOn.ParameterName = "@p_dtDeletedOn";
            pDeletedOn.SqlDbType = SqlDbType.DateTime;
            pDeletedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDeletedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            EmployeeRights objEmployeeRights = new EmployeeRights();

            objEmployeeRights.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
            objEmployeeRights.MenuItemId = Int32.Parse(pMenuItemId.Value.ToString());
            objEmployeeRights.ComputerRightsID = Int32.Parse(pComputerRightsID.Value.ToString());
            objEmployeeRights.RghtView = Boolean.Parse(pRghtView.Value.ToString());
            objEmployeeRights.RghtInsert = Boolean.Parse(pRghtInsert.Value.ToString());
            objEmployeeRights.RghtUpdate = Boolean.Parse(pRghtUpdate.Value.ToString());
            objEmployeeRights.RghtDelete = Boolean.Parse(pRghtDelete.Value.ToString());
            objEmployeeRights.RghtPrint = Boolean.Parse(pRghtPrint.Value.ToString());
            objEmployeeRights.RghtPreview = Boolean.Parse(pRghtPreview.Value.ToString());
            objEmployeeRights.RghtQuery = Boolean.Parse(pRghtQuery.Value.ToString());
            objEmployeeRights.RghtExport = Boolean.Parse(pRghtExport.Value.ToString());
            objEmployeeRights.RghtSuperUser = Boolean.Parse(pRghtSuperUser.Value.ToString());
            objEmployeeRights.RghtUser = Boolean.Parse(pRghtUser.Value.ToString());
            objEmployeeRights.RghtAdmin = Boolean.Parse(pRghtAdmin.Value.ToString());
            objEmployeeRights.RghtSpecial = Boolean.Parse(pRghtSpecial.Value.ToString());
            if (pInsertedBy.Value != DBNull.Value)
                objEmployeeRights.InsertedBy = Int32.Parse(pInsertedBy.Value.ToString());
            if (pInsertedOn.Value != DBNull.Value)
                objEmployeeRights.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            if (pEditedBy.Value != DBNull.Value)
                objEmployeeRights.EditedBy = Int32.Parse(pEditedBy.Value.ToString());
            if (pEditedOn.Value != DBNull.Value)
                objEmployeeRights.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
            objEmployeeRights.Deleted = Boolean.Parse(pDeleted.Value.ToString());
            objEmployeeRights.ApplicationID = Int32.Parse(pApplicationID.Value.ToString());
            objEmployeeRights.ComputerID = Int32.Parse(pComputerID.Value.ToString());
            if (pDeletedBy.Value != DBNull.Value)
                objEmployeeRights.DeletedBy = Int32.Parse(pDeletedBy.Value.ToString());
            if (pDeletedOn.Value != DBNull.Value)
                objEmployeeRights.DeletedOn = DateTime.Parse(pDeletedOn.Value.ToString());
            objEmployeeRights.RightsID = rightsID;

            return objEmployeeRights;
        }

        public void MenusRightsDeleteAgainstComputer(int OldEmployeeID,int ComputerID,int MenuID,bool IsAllowDelete)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("sp_MenusRightsDeleteAgainstComputer", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nRightsID",objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@EmployeeID", OldEmployeeID);
            dbCom.Parameters.AddWithValue("@nComputerID", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuID", MenuID);
            dbCom.Parameters.AddWithValue("@IsAllowDeleted", IsAllowDelete);
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable GetAllEmployeeDetail(object EmployeeID = null)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_EmployeeID", EmployeeID);

            DataTable dt = new DataTable("Employee");
            dbAdapter.Fill(dt);
            return dt;
        }

        public DataTable GetAllUserRights(object EmployeeID = null, object EmpLeft = null, object ComputerID = null, object ParentID = null, object MenuItemId = null, object DepartmentID = null, object ComputerRightsID = null)
        {
           
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdp = new SqlDataAdapter("[usp_GetAllUserRights]", dbConn);
            dbAdp.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (int.Parse(EmployeeID.ToString()) != 0) dbAdp.SelectCommand.Parameters.AddWithValue("@p_EmployeeID", EmployeeID);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_EmployeeID", System.DBNull.Value);

            if (EmpLeft != null) dbAdp.SelectCommand.Parameters.AddWithValue("@p_EmpLeft", EmpLeft);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_EmpLeft", System.DBNull.Value);

            if (int.Parse(ComputerID.ToString()) != 0) dbAdp.SelectCommand.Parameters.AddWithValue("@p_ComputerID", ComputerID);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_ComputerID", System.DBNull.Value);

            if (ParentID != null) dbAdp.SelectCommand.Parameters.AddWithValue("@p_ParentID", ParentID);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_ParentID", System.DBNull.Value);

            if (int.Parse(MenuItemId.ToString()) != 0) dbAdp.SelectCommand.Parameters.AddWithValue("@p_MenuItemId", MenuItemId);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_MenuItemId", System.DBNull.Value);

            if (int.Parse(DepartmentID.ToString()) != 0) dbAdp.SelectCommand.Parameters.AddWithValue("@p_DepartmentID", DepartmentID);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_DepartmentID", System.DBNull.Value);

            if (ComputerRightsID != null) dbAdp.SelectCommand.Parameters.AddWithValue("@p_ComputerRightsID", ComputerRightsID);
            else dbAdp.SelectCommand.Parameters.AddWithValue("@p_ComputerRightsID", System.DBNull.Value);

            DataTable dt = new DataTable("UseRights");
            dbAdp.Fill(dt);
            return dt;             
        }

        public void UpdateUserRights(EmployeeRights objEmployeeRights)//object RightsID, object MenuItemId, object EmployeeID, object ComputerRightsID , object View, object Insert, object Update , object Delete, object Print, object Preview, object Query, object Export, object Super, object User, object Admin, object Special, object EditedBy, object EditedOn, object ComputerID, object Deleted )
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateUserRights", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;

            dbCom.Parameters.AddWithValue("@p_RightsID",objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_MenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_EmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_ComputerRightsID", objEmployeeRights.ComputerRightsID);
            dbCom.Parameters.AddWithValue("@p_CanView", objEmployeeRights.RghtView);
            dbCom.Parameters.AddWithValue("@p_CanInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_CanUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_CanDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_CanPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_CanPreview", objEmployeeRights.RghtPreview);
            dbCom.Parameters.AddWithValue("@p_CanQuery", objEmployeeRights.RghtQuery);
            dbCom.Parameters.AddWithValue("@p_CanExport", objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_IsSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_IsUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_IsAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_IsSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nEditedBy", objEmployeeRights.EditedBy);
            dbCom.Parameters.AddWithValue("@p_dtEditedOn", objEmployeeRights.EditedOn);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objEmployeeRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);
            
            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
        }

        public void InsertUserRights(EmployeeRights objEmployeeRights)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbComm = new SqlCommand("usp_InsertUserRights", dbConn);
            dbComm.CommandType = CommandType.StoredProcedure;

            dbComm.Parameters.AddWithValue("@p_EmployeeID", objEmployeeRights.EmployeeID);
            dbComm.Parameters.AddWithValue("@p_MenuItemId", objEmployeeRights.MenuItemId);
            dbComm.Parameters.AddWithValue("@p_ComputerRightsID", objEmployeeRights.ComputerRightsID);
            dbComm.Parameters.AddWithValue("@p_CanView", objEmployeeRights.RghtView);
            dbComm.Parameters.AddWithValue("@p_CanInsert", objEmployeeRights.RghtInsert);
            dbComm.Parameters.AddWithValue("@p_CanUpdate", objEmployeeRights.RghtUpdate);
            dbComm.Parameters.AddWithValue("@p_CanDelete", objEmployeeRights.RghtDelete);
            dbComm.Parameters.AddWithValue("@p_CanPrint", objEmployeeRights.RghtPrint);
            dbComm.Parameters.AddWithValue("@p_CanPreview", objEmployeeRights.RghtPreview);
            dbComm.Parameters.AddWithValue("@p_CanQuery", objEmployeeRights.RghtQuery);
            dbComm.Parameters.AddWithValue("@p_CanExport", objEmployeeRights.RghtExport);
            dbComm.Parameters.AddWithValue("@p_IsSuperUser", objEmployeeRights.RghtSuperUser);
            dbComm.Parameters.AddWithValue("@p_IsAdmin", objEmployeeRights.RghtAdmin);
            dbComm.Parameters.AddWithValue("@p_IsSpecial", objEmployeeRights.RghtSpecial);
            dbComm.Parameters.AddWithValue("@p_IsUser", objEmployeeRights.RghtUser);
            dbComm.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);
            dbComm.Parameters.AddWithValue("@p_nInsertedBy", objEmployeeRights.InsertedBy);
            dbComm.Parameters.AddWithValue("@p_ndtsertedOn", objEmployeeRights.InsertedOn);
            dbComm.Parameters.AddWithValue("@p_nEditedBy", objEmployeeRights.EditedBy);
            dbComm.Parameters.AddWithValue("@p_dtEditedOn", objEmployeeRights.EditedOn);
            dbComm.Parameters.AddWithValue("@p_nDeletedBy", objEmployeeRights.DeletedBy);
            dbComm.Parameters.AddWithValue("@p_dtDeletedOn", objEmployeeRights.DeletedOn);
            dbComm.Parameters.AddWithValue("@p_nComputerID", objEmployeeRights.ComputerID);
            dbComm.Parameters.AddWithValue("@p_nApplicationID", objEmployeeRights.ApplicationID);

            SqlParameter pRightsID = new SqlParameter();
            pRightsID.ParameterName = "@p_nRightsID";
            pRightsID.SqlDbType = SqlDbType.Int;
            pRightsID.Direction = ParameterDirection.Output;
            dbComm.Parameters.Add(pRightsID);

            dbConn.Open();
            dbComm.ExecuteNonQuery();
            dbConn.Close();

            objEmployeeRights.RightsID = Int32.Parse(pRightsID.Value.ToString());
        }

        public void DeleteUserRights(EmployeeRights objEmployeeRights)
        {
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteUserRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;

            dbCom.Parameters.AddWithValue("@p_RightsID", objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_MenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_EmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_ComputerRightsID", objEmployeeRights.ComputerRightsID);
            dbCom.Parameters.AddWithValue("@p_CanView", objEmployeeRights.RghtView);
            dbCom.Parameters.AddWithValue("@p_CanInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_CanUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_CanDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_CanPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_CanPreview", objEmployeeRights.RghtPreview);
            dbCom.Parameters.AddWithValue("@p_CanQuery", objEmployeeRights.RghtQuery);
            dbCom.Parameters.AddWithValue("@p_CanExport", objEmployeeRights.RghtExport);
            dbCom.Parameters.AddWithValue("@p_IsSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_IsUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_IsAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_IsSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_nDeletedBy", objEmployeeRights.DeletedBy);
            dbCom.Parameters.AddWithValue("@p_dtDeletedOn", objEmployeeRights.DeletedOn);
            dbCom.Parameters.AddWithValue("@p_nComputerID", objEmployeeRights.ComputerID);
            dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

	}
}