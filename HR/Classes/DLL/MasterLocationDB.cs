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
    public class MasterLocationDB
    {       
        SqlConnection dbConn = Connection.HMSConnection;

        #region  Methods 
		public void InsertMasterLocation(MasterLocation objMasterLocation)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertMasterLocation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nOrganizationID",objMasterLocation.OrganizationID);
			dbCom.Parameters.AddWithValue("@p_nParentId",objMasterLocation.ParentId);
			dbCom.Parameters.AddWithValue("@p_strLocationName",objMasterLocation.LocationName);
			dbCom.Parameters.AddWithValue("@p_strAddress",objMasterLocation.Address);
			dbCom.Parameters.AddWithValue("@p_nCityID",objMasterLocation.CityId);
			dbCom.Parameters.AddWithValue("@p_nAreaID",objMasterLocation.AreaId);
			dbCom.Parameters.AddWithValue("@p_strContactPerson",objMasterLocation.ContactPerson);
			dbCom.Parameters.AddWithValue("@p_strContactPersonNumber",objMasterLocation.ContactPersonNumber);
			dbCom.Parameters.AddWithValue("@p_strPhoneNumber",objMasterLocation.PhoneNumber);
			dbCom.Parameters.AddWithValue("@p_strLocationCode",objMasterLocation.LocationCode);
			//dbCom.Parameters.AddWithValue("@p_byLocationPicture",objMasterLocation.LocationPicture);
			dbCom.Parameters.AddWithValue("@p_bisSubLocation",objMasterLocation.IsSubLocation);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objMasterLocation.SessionID_Create);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objMasterLocation.CreatedOn);
			// dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objMasterLocation.SessionID_Update);
			// dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objMasterLocation.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objMasterLocation.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objMasterLocation.BranchId);

 
				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
		}

		public MasterLocation GetMasterLocation(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetMasterLocation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pOrganizationID=new SqlParameter();
			pOrganizationID.ParameterName="@p_nOrganizationID";
			pOrganizationID.SqlDbType = SqlDbType.Int;
			pOrganizationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pOrganizationID);

			SqlParameter pParentId=new SqlParameter();
			pParentId.ParameterName="@p_nParentId";
			pParentId.SqlDbType = SqlDbType.Int;
			pParentId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pParentId);

			SqlParameter pLocationName=new SqlParameter();
			pLocationName.ParameterName="@p_strLocationName";
			pLocationName.SqlDbType = SqlDbType.NVarChar;
			pLocationName.Size = 100;
			pLocationName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLocationName);

			SqlParameter pAddress=new SqlParameter();
			pAddress.ParameterName="@p_strAddress";
			pAddress.SqlDbType = SqlDbType.NVarChar;
			pAddress.Size = 100;
			pAddress.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAddress);

			SqlParameter pCityID=new SqlParameter();
			pCityID.ParameterName="@p_nCityID";
			pCityID.SqlDbType = SqlDbType.Int;
			pCityID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCityID);

			SqlParameter pAreaID=new SqlParameter();
			pAreaID.ParameterName="@p_nAreaID";
			pAreaID.SqlDbType = SqlDbType.Int;
			pAreaID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAreaID);

			SqlParameter pContactPerson=new SqlParameter();
			pContactPerson.ParameterName="@p_strContactPerson";
			pContactPerson.SqlDbType = SqlDbType.NVarChar;
			pContactPerson.Size = 50;
			pContactPerson.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pContactPerson);

			SqlParameter pContactPersonNumber=new SqlParameter();
			pContactPersonNumber.ParameterName="@p_strContactPersonNumber";
			pContactPersonNumber.SqlDbType = SqlDbType.NVarChar;
			pContactPersonNumber.Size = 50;
			pContactPersonNumber.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pContactPersonNumber);

			SqlParameter pPhoneNumber=new SqlParameter();
			pPhoneNumber.ParameterName="@p_strPhoneNumber";
			pPhoneNumber.SqlDbType = SqlDbType.NVarChar;
			pPhoneNumber.Size = 50;
			pPhoneNumber.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPhoneNumber);

			SqlParameter pLocationCode=new SqlParameter();
			pLocationCode.ParameterName="@p_strLocationCode";
			pLocationCode.SqlDbType = SqlDbType.NVarChar;
			pLocationCode.Size = 50;
			pLocationCode.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLocationCode);

			// SqlParameter pLocationPicture=new SqlParameter();
			// pLocationPicture.ParameterName="@p_byLocationPicture";
			// pLocationPicture.SqlDbType = SqlDbType.Image;
			// pLocationPicture.Size = 2147483647;
			// pLocationPicture.Direction=ParameterDirection.Output;
			// dbCom.Parameters.Add(pLocationPicture);

			SqlParameter pisSubLocation=new SqlParameter();
			pisSubLocation.ParameterName="@p_bisSubLocation";
			pisSubLocation.SqlDbType = SqlDbType.Bit;
			pisSubLocation.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisSubLocation);

			SqlParameter pSessionID_Create=new SqlParameter();
			pSessionID_Create.ParameterName="@p_nSessionID_Create";
			pSessionID_Create.SqlDbType = SqlDbType.Int;
			pSessionID_Create.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Create);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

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

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.Int;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MasterLocation objMasterLocation = new MasterLocation();

			objMasterLocation.OrganizationID = Int32.Parse(pOrganizationID.Value.ToString());
			objMasterLocation.ParentId = Int32.Parse(pParentId.Value.ToString());
			objMasterLocation.LocationName = pLocationName.Value.ToString();
			objMasterLocation.Address = pAddress.Value.ToString();
			objMasterLocation.CityId = Int32.Parse(pCityID.Value.ToString());
			objMasterLocation.AreaId = Int32.Parse(pAreaID.Value.ToString());
			objMasterLocation.ContactPerson = pContactPerson.Value.ToString();
			objMasterLocation.ContactPersonNumber = pContactPersonNumber.Value.ToString();
			objMasterLocation.PhoneNumber = pPhoneNumber.Value.ToString();
			objMasterLocation.LocationCode = pLocationCode.Value.ToString();
			//objMasterLocation.LocationPicture = Byte [].Parse(pLocationPicture.Value.ToString());
			objMasterLocation.IsSubLocation = Boolean.Parse(pisSubLocation.Value.ToString());
			objMasterLocation.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			objMasterLocation.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objMasterLocation.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objMasterLocation.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMasterLocation.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterLocation.BranchId = Int32.Parse(pBranchId.Value.ToString());
			objMasterLocation.Id = id;

			return objMasterLocation;
		}

		public DataTable GetAllMasterLocation(object id=null,
            object organizationID=null,
            object parentId=null,
            object locationName=null,
            object address=null,
            object cityID=null,
            object areaID=null,
            object contactPerson=null,
            object contactPersonNumber=null,
            object phoneNumber=null,
            object locationCode=null,
            object isSubLocation=null,
            object sessionID_Create=null,
            object createdOn=null,
            object sessionID_Update=null,
            object updatedOn=null,
            object isActive=null,
            object branchId=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterLocation", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
			if(organizationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nOrganizationID",organizationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nOrganizationID",System.DBNull.Value);
			}
			if(parentId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nParentId",parentId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nParentId",System.DBNull.Value);
			}
			if(locationName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLocationName",locationName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLocationName",System.DBNull.Value);
			}
			if(address!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strAddress",address);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strAddress",System.DBNull.Value);
			}
			if(cityID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nCityID",cityID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nCityID",System.DBNull.Value);
			}
			if(areaID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAreaID",areaID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAreaID",System.DBNull.Value);
			}
			if(contactPerson!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strContactPerson",contactPerson);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strContactPerson",System.DBNull.Value);
			}
			if(contactPersonNumber!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strContactPersonNumber",contactPersonNumber);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strContactPersonNumber",System.DBNull.Value);
			}
			if(phoneNumber!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strPhoneNumber",phoneNumber);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strPhoneNumber",System.DBNull.Value);
			}
			if(locationCode!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLocationCode",locationCode);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLocationCode",System.DBNull.Value);
			}
			
			if(isSubLocation!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bisSubLocation",isSubLocation);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bisSubLocation",System.DBNull.Value);
			}
			if(sessionID_Create!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",sessionID_Create);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Create",System.DBNull.Value);
			}
			if(createdOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",System.DBNull.Value);
			}
			if(sessionID_Update!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",sessionID_Update);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Update",System.DBNull.Value);
			}
			if(updatedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
			}
			if(branchId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId",branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId",System.DBNull.Value);
			}

			DataTable dtMasterLocation=new DataTable("MasterLocation");

			dbAdapter.Fill(dtMasterLocation);

			return dtMasterLocation;
		}

		public void DeleteMasterLocation(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteMasterLocation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateMasterLocation(MasterLocation objMasterLocation)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateMasterLocation", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objMasterLocation.Id);
			dbCom.Parameters.AddWithValue("@p_nOrganizationID",objMasterLocation.OrganizationID);
			dbCom.Parameters.AddWithValue("@p_nParentId",objMasterLocation.ParentId);
			dbCom.Parameters.AddWithValue("@p_strLocationName",objMasterLocation.LocationName);
			dbCom.Parameters.AddWithValue("@p_strAddress",objMasterLocation.Address);
			dbCom.Parameters.AddWithValue("@p_nCityID",objMasterLocation.CityId);
			dbCom.Parameters.AddWithValue("@p_nAreaID",objMasterLocation.AreaId);
			dbCom.Parameters.AddWithValue("@p_strContactPerson",objMasterLocation.ContactPerson);
			dbCom.Parameters.AddWithValue("@p_strContactPersonNumber",objMasterLocation.ContactPersonNumber);
			dbCom.Parameters.AddWithValue("@p_strPhoneNumber",objMasterLocation.PhoneNumber);
			dbCom.Parameters.AddWithValue("@p_strLocationCode",objMasterLocation.LocationCode);
			//dbCom.Parameters.AddWithValue("@p_byLocationPicture",objMasterLocation.LocationPicture);
			dbCom.Parameters.AddWithValue("@p_bisSubLocation",objMasterLocation.IsSubLocation);
			// dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objMasterLocation.SessionID_Create);
			// dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objMasterLocation.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Update",objMasterLocation.SessionID_Update);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objMasterLocation.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objMasterLocation.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objMasterLocation.BranchId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
