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
    public class EmployeeContactInfoDB
    {
        #region  Constructors 

        public EmployeeContactInfoDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 

        public void InsertEmployeeContactInfo(EmployeeContactInfo objEmployeeContactInfo)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertEmployeeContactInfo", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeContactInfo.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_strPrimaryContact", objEmployeeContactInfo.PrimaryContact);
            dbCom.Parameters.AddWithValue("@p_strSecondaryContact", objEmployeeContactInfo.SecondaryContact);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContact", objEmployeeContactInfo.EmergencyContact);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContactName", objEmployeeContactInfo.EmergencyContactName);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContactRelation", objEmployeeContactInfo.EmergencyContactRelation);
            dbCom.Parameters.AddWithValue("@p_nDomicileCityId", objEmployeeContactInfo.DomicileCityId);
            dbCom.Parameters.AddWithValue("@p_byDomicileProvinceId", objEmployeeContactInfo.DomicileProvinceId);
            //dbCom.Parameters.AddWithValue("@p_byEmployeeImage",objEmployeeContactInfo.EmployeeImage);
            dbCom.Parameters.AddWithValue("@p_strEmail", objEmployeeContactInfo.Email);
            dbCom.Parameters.AddWithValue("@p_strPresentAddress", objEmployeeContactInfo.PresentAddress);
            dbCom.Parameters.AddWithValue("@p_byPresentCountryID", objEmployeeContactInfo.PresentCountryID);
            dbCom.Parameters.AddWithValue("@p_nPresentCityID", objEmployeeContactInfo.PresentCityID);
            dbCom.Parameters.AddWithValue("@p_byPresentProvinceID", objEmployeeContactInfo.PresentProvinceID);
            dbCom.Parameters.AddWithValue("@p_strPermanentAddress", objEmployeeContactInfo.PermanentAddress);
            dbCom.Parameters.AddWithValue("@p_byPermanentCountryID", objEmployeeContactInfo.PermanentCountryID);
            dbCom.Parameters.AddWithValue("@p_nPermanentCityID", objEmployeeContactInfo.PermanentCityID);
            dbCom.Parameters.AddWithValue("@p_byPermanentProvinceID", objEmployeeContactInfo.PermanentProvinceID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objEmployeeContactInfo.IsActive);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objEmployeeContactInfo.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_nSessionID_Create", objEmployeeContactInfo.SessionID_Create);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objEmployeeContactInfo.UpdatedOn);
            //new EmployeeDB().SaveImageinDB(objEmployeeContactInfo.EmployeeID, objEmployeeContactInfo.EmployeeImage);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

        }

        public EmployeeContactInfo GetEmployeeContactInfo(Int32 employeeID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetEmpContactInformation", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", employeeID);

            /*Output Parameters*/
            SqlParameter pID = new SqlParameter();
            pID.ParameterName = "@p_nID";
            pID.SqlDbType = SqlDbType.Int;
            pID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pID);

            SqlParameter pPrimaryContact = new SqlParameter();
            pPrimaryContact.ParameterName = "@p_strPrimaryContact";
            pPrimaryContact.SqlDbType = SqlDbType.VarChar;
            pPrimaryContact.Size = 50;
            pPrimaryContact.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPrimaryContact);

            SqlParameter pSecondaryContact = new SqlParameter();
            pSecondaryContact.ParameterName = "@p_strSecondaryContact";
            pSecondaryContact.SqlDbType = SqlDbType.VarChar;
            pSecondaryContact.Size = 15;
            pSecondaryContact.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSecondaryContact);

            SqlParameter pEmergencyContact = new SqlParameter();
            pEmergencyContact.ParameterName = "@p_strEmergencyContact";
            pEmergencyContact.SqlDbType = SqlDbType.VarChar;
            pEmergencyContact.Size = 25;
            pEmergencyContact.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmergencyContact);

            SqlParameter pEmergencyContactName = new SqlParameter();
            pEmergencyContactName.ParameterName = "@p_strEmergencyContactName";
            pEmergencyContactName.SqlDbType = SqlDbType.VarChar;
            pEmergencyContactName.Size = 50;
            pEmergencyContactName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmergencyContactName);

            SqlParameter pEmergencyContactRelation = new SqlParameter();
            pEmergencyContactRelation.ParameterName = "@p_strEmergencyContactRelation";
            pEmergencyContactRelation.SqlDbType = SqlDbType.VarChar;
            pEmergencyContactRelation.Size = 15;
            pEmergencyContactRelation.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmergencyContactRelation);

            SqlParameter pDomicileCityId = new SqlParameter();
            pDomicileCityId.ParameterName = "@p_nDomicileCityId";
            pDomicileCityId.SqlDbType = SqlDbType.SmallInt;
            pDomicileCityId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDomicileCityId);

            SqlParameter pDomicileProvinceId = new SqlParameter();
            pDomicileProvinceId.ParameterName = "@p_byDomicileProvinceId";
            pDomicileProvinceId.SqlDbType = SqlDbType.TinyInt;
            pDomicileProvinceId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDomicileProvinceId);

            //SqlParameter pEmployeeImage=new SqlParameter();
            //pEmployeeImage.ParameterName="@p_byEmployeeImage";
            //pEmployeeImage.SqlDbType = SqlDbType.Image;
            //pEmployeeImage.Size = 2147483647;
            //pEmployeeImage.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pEmployeeImage);

            SqlParameter pEmail = new SqlParameter();
            pEmail.ParameterName = "@p_strEmail";
            pEmail.SqlDbType = SqlDbType.VarChar;
            pEmail.Size = 50;
            pEmail.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmail);

            SqlParameter pPresentAddress = new SqlParameter();
            pPresentAddress.ParameterName = "@p_strPresentAddress";
            pPresentAddress.SqlDbType = SqlDbType.VarChar;
            pPresentAddress.Size = 100;
            pPresentAddress.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPresentAddress);

            SqlParameter pPresentCountryID = new SqlParameter();
            pPresentCountryID.ParameterName = "@p_byPresentCountryID";
            pPresentCountryID.SqlDbType = SqlDbType.TinyInt;
            pPresentCountryID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPresentCountryID);

            SqlParameter pPresentCityID = new SqlParameter();
            pPresentCityID.ParameterName = "@p_nPresentCityID";
            pPresentCityID.SqlDbType = SqlDbType.SmallInt;
            pPresentCityID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPresentCityID);

            SqlParameter pPresentProvinceID = new SqlParameter();
            pPresentProvinceID.ParameterName = "@p_byPresentProvinceID";
            pPresentProvinceID.SqlDbType = SqlDbType.TinyInt;
            pPresentProvinceID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPresentProvinceID);

            SqlParameter pPermanentAddress = new SqlParameter();
            pPermanentAddress.ParameterName = "@p_strPermanentAddress";
            pPermanentAddress.SqlDbType = SqlDbType.VarChar;
            pPermanentAddress.Size = 100;
            pPermanentAddress.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPermanentAddress);

            SqlParameter pPermanentCountryID = new SqlParameter();
            pPermanentCountryID.ParameterName = "@p_byPermanentCountryID";
            pPermanentCountryID.SqlDbType = SqlDbType.TinyInt;
            pPermanentCountryID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPermanentCountryID);

            SqlParameter pPermanentCityID = new SqlParameter();
            pPermanentCityID.ParameterName = "@p_nPermanentCityID";
            pPermanentCityID.SqlDbType = SqlDbType.SmallInt;
            pPermanentCityID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPermanentCityID);

            SqlParameter pPermanentProvinceID = new SqlParameter();
            pPermanentProvinceID.ParameterName = "@p_byPermanentProvinceID";
            pPermanentProvinceID.SqlDbType = SqlDbType.TinyInt;
            pPermanentProvinceID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPermanentProvinceID);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            SqlParameter pCreatedOn = new SqlParameter();
            pCreatedOn.ParameterName = "@p_dtCreatedOn";
            pCreatedOn.SqlDbType = SqlDbType.DateTime;
            pCreatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCreatedOn);

            SqlParameter pSessionID_Create = new SqlParameter();
            pSessionID_Create.ParameterName = "@p_nSessionID_Create";
            pSessionID_Create.SqlDbType = SqlDbType.Int;
            pSessionID_Create.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Create);

            SqlParameter pSessionID_Update = new SqlParameter();
            pSessionID_Update.ParameterName = "@p_nSessionID_Update";
            pSessionID_Update.SqlDbType = SqlDbType.Int;
            pSessionID_Update.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Update);

            SqlParameter pUpdatedOn = new SqlParameter();
            pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
            pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            pUpdatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            EmployeeContactInfo objEmployeeContactInfo = new EmployeeContactInfo();

            if (pID.Value != DBNull.Value)
                objEmployeeContactInfo.ID = Int32.Parse(pID.Value.ToString());

            objEmployeeContactInfo.PrimaryContact = pPrimaryContact.Value.ToString();
            objEmployeeContactInfo.SecondaryContact = pSecondaryContact.Value.ToString();
            objEmployeeContactInfo.EmergencyContact = pEmergencyContact.Value.ToString();
            objEmployeeContactInfo.EmergencyContactName = pEmergencyContactName.Value.ToString();
            objEmployeeContactInfo.EmergencyContactRelation = pEmergencyContactRelation.Value.ToString();
            if (pDomicileCityId.Value != DBNull.Value)
                objEmployeeContactInfo.DomicileCityId = Int16.Parse(pDomicileCityId.Value.ToString());
            if (pDomicileProvinceId.Value != DBNull.Value)
                objEmployeeContactInfo.DomicileProvinceId = Byte.Parse(pDomicileProvinceId.Value.ToString());
            //objEmployeeContactInfo.EmployeeImage = byte[].Parse(pEmployeeImage.Value.ToString());
            objEmployeeContactInfo.Email = pEmail.Value.ToString();
            objEmployeeContactInfo.PresentAddress = pPresentAddress.Value.ToString();
            if (pPresentCountryID.Value != DBNull.Value)
                objEmployeeContactInfo.PresentCountryID = Byte.Parse(pPresentCountryID.Value.ToString());
            if (pPresentCityID.Value != DBNull.Value)
                objEmployeeContactInfo.PresentCityID = Int16.Parse(pPresentCityID.Value.ToString());
            if (pPresentProvinceID.Value != DBNull.Value)
                objEmployeeContactInfo.PresentProvinceID = Byte.Parse(pPresentProvinceID.Value.ToString());
            objEmployeeContactInfo.PermanentAddress = pPermanentAddress.Value.ToString();
            if (objEmployeeContactInfo.PermanentAddress != string.Empty)
            {
                if (pPermanentCountryID.Value != DBNull.Value)
                    objEmployeeContactInfo.PermanentCountryID = Byte.Parse(pPermanentCountryID.Value.ToString());
                if (pPermanentCityID.Value != DBNull.Value)
                    objEmployeeContactInfo.PermanentCityID = Int16.Parse(pPermanentCityID.Value.ToString());
                if (pPermanentProvinceID.Value != DBNull.Value)
                    objEmployeeContactInfo.PermanentProvinceID = Byte.Parse(pPermanentProvinceID.Value.ToString());
            }

            if (pIsActive.Value != DBNull.Value)
                objEmployeeContactInfo.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            if (pCreatedOn.Value != DBNull.Value)
                objEmployeeContactInfo.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            if (pSessionID_Create.Value != DBNull.Value)
                objEmployeeContactInfo.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
            //objEmployeeContactInfo.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
            //objEmployeeContactInfo.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());

            objEmployeeContactInfo.EmployeeID = employeeID;

            return objEmployeeContactInfo;
        }

        public DataTable GetAllEmployeeContactInfo(object iD = null, object employeeID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeContactInfo", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (iD != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nID", iD);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID", System.DBNull.Value);
            }


            DataTable dtEmployeeContactInfo = new DataTable("EmployeeContactInfo");

            dbAdapter.Fill(dtEmployeeContactInfo);

            return dtEmployeeContactInfo;
        }

        public void DeleteEmployeeContactInfo(Int32 employeeID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteEmployeeContactInfo", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", employeeID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateEmployeeContactInfo(EmployeeContactInfo objEmployeeContactInfo)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmpContactInformation", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nID",objEmployeeContactInfo.ID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeContactInfo.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_strPrimaryContact", objEmployeeContactInfo.PrimaryContact);
            dbCom.Parameters.AddWithValue("@p_strSecondaryContact", objEmployeeContactInfo.SecondaryContact);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContact", objEmployeeContactInfo.EmergencyContact);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContactName", objEmployeeContactInfo.EmergencyContactName);
            dbCom.Parameters.AddWithValue("@p_strEmergencyContactRelation", objEmployeeContactInfo.EmergencyContactRelation);
            dbCom.Parameters.AddWithValue("@p_nDomicileCityId", objEmployeeContactInfo.DomicileCityId);
            dbCom.Parameters.AddWithValue("@p_byDomicileProvinceId", objEmployeeContactInfo.DomicileProvinceId);
            //dbCom.Parameters.AddWithValue("@p_byEmployeeImage",objEmployeeContactInfo.EmployeeImage);
            dbCom.Parameters.AddWithValue("@p_strEmail", objEmployeeContactInfo.Email);
            dbCom.Parameters.AddWithValue("@p_strPresentAddress", objEmployeeContactInfo.PresentAddress);
            dbCom.Parameters.AddWithValue("@p_byPresentCountryID", objEmployeeContactInfo.PresentCountryID);
            dbCom.Parameters.AddWithValue("@p_nPresentCityID", objEmployeeContactInfo.PresentCityID);
            dbCom.Parameters.AddWithValue("@p_byPresentProvinceID", objEmployeeContactInfo.PresentProvinceID);
            dbCom.Parameters.AddWithValue("@p_strPermanentAddress", objEmployeeContactInfo.PermanentAddress);
            dbCom.Parameters.AddWithValue("@p_byPermanentCountryID", objEmployeeContactInfo.PermanentCountryID);
            dbCom.Parameters.AddWithValue("@p_nPermanentCityID", objEmployeeContactInfo.PermanentCityID);
            dbCom.Parameters.AddWithValue("@p_byPermanentProvinceID", objEmployeeContactInfo.PermanentProvinceID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objEmployeeContactInfo.IsActive);
            //dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployeeContactInfo.CreatedOn);
            //dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objEmployeeContactInfo.SessionID_Create);
            dbCom.Parameters.AddWithValue("@p_nSessionID_Update", objEmployeeContactInfo.SessionID_Update);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objEmployeeContactInfo.UpdatedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }
}
