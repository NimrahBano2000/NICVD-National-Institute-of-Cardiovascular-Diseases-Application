using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using Telerik.WinControls.UI;
using System.Transactions;

namespace HRMS
{
    public class HolidayMasterDB
    {
         SqlConnection dbConn = Connection.HMSConnection;

	#region  Methods 
		public bool InsertHolidayMaster(HolidayMaster objHolidayMaster, RadCheckedDropDownList locationList,RadCheckedDropDownList religionList)
		{
			
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

			try
            {
				if (Connection.HMSConnection.State == ConnectionState.Open)
					Connection.HMSConnection.Close();
				SqlCommand dbCom=new SqlCommand("usp_InsertHolidayMaster", dbConn);
				dbCom.CommandType=CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.Add("@p_strHolidayName",objHolidayMaster.HolidayName);
				dbCom.Parameters.Add("@p_dtStartDate",objHolidayMaster.StartDate);
				dbCom.Parameters.Add("@p_dtEndDate",objHolidayMaster.EndDate);
				dbCom.Parameters.Add("@p_byTotalDays",objHolidayMaster.TotalDays);
                dbCom.Parameters.Add("@p_byIsLunar",objHolidayMaster.IsLunar);
				dbCom.Parameters.Add("@p_nSessionID_Create",objHolidayMaster.SessionID_Create);
				dbCom.Parameters.Add("@p_dtCreatedOn",objHolidayMaster.CreatedOn);
			

				/*Output Parameters*/
				SqlParameter pId=new SqlParameter();
				pId.ParameterName="@p_nId";
				pId.SqlDbType = SqlDbType.Int;
				pId.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

				objHolidayMaster.Id = Int32.Parse(pId.Value.ToString());

				foreach (var indications in locationList.CheckedItems)
				{
					InsertLocationWiseHoliday(objHolidayMaster.Id, indications.Value);
				}

				foreach (var indications in religionList.CheckedItems)
				{
					InsertReligionWiseHoliday(objHolidayMaster.Id, indications.Value);
				}

				
				scope.Complete();
                return true;

            }
			catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
            }
			  
			
		}

		public void InsertReligionWiseHoliday(object holidayId, object religionId)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertReligionWiseHoliday", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nHolidayId",holidayId);
			dbCom.Parameters.Add("@p_nReligion",religionId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public void InsertLocationWiseHoliday(object holidayId, object locationID)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertLocationWiseHoliday", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nHolidayId",holidayId);
			dbCom.Parameters.Add("@p_nLocationId",locationID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public HolidayMaster GetHolidayMaster(Int32 id)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetHolidayMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pHolidayName=new SqlParameter();
			pHolidayName.ParameterName="@p_strHolidayName";
			pHolidayName.SqlDbType = SqlDbType.VarChar;
			pHolidayName.Size = 50;
			pHolidayName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHolidayName);

			SqlParameter pStartDate=new SqlParameter();
			pStartDate.ParameterName="@p_dtStartDate";
			pStartDate.SqlDbType = SqlDbType.DateTime;
			pStartDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pStartDate);

			SqlParameter pEndDate=new SqlParameter();
			pEndDate.ParameterName="@p_dtEndDate";
			pEndDate.SqlDbType = SqlDbType.DateTime;
			pEndDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEndDate);

			SqlParameter pTotalDays=new SqlParameter();
			pTotalDays.ParameterName="@p_byTotalDays";
			pTotalDays.SqlDbType = SqlDbType.TinyInt;
			pTotalDays.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTotalDays);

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

            SqlParameter pIsLunar=new SqlParameter();
            pIsLunar.ParameterName="@p_bIsLunar";
            pIsLunar.SqlDbType = SqlDbType.Bit;
            pIsLunar.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pIsLunar);

			//SqlParameter pSessionID_Update=new SqlParameter();
			//pSessionID_Update.ParameterName="@p_nSessionID_Update";
			//pSessionID_Update.SqlDbType = SqlDbType.Int;
			//pSessionID_Update.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pSessionID_Update);

			//SqlParameter pUpdatedOn=new SqlParameter();
			//pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			//pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			//pUpdatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			HolidayMaster objHolidayMaster = new HolidayMaster();

			objHolidayMaster.HolidayName = pHolidayName.Value.ToString();
			objHolidayMaster.StartDate = DateTime.Parse(pStartDate.Value.ToString());
			objHolidayMaster.EndDate = DateTime.Parse(pEndDate.Value.ToString());
			objHolidayMaster.TotalDays = Byte.Parse(pTotalDays.Value.ToString());
            objHolidayMaster.IsLunar = Convert.ToBoolean(pIsLunar.Value);
			objHolidayMaster.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			objHolidayMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objHolidayMaster.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objHolidayMaster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objHolidayMaster.Id = id;

			return objHolidayMaster;
		}

		public DataTable GetAllHolidayMaster(object id = null, object holidayName = null, object startDate = null,
                                       object endDate = null, object totalDays = null, object sessionID_Create=null,
                                       object createdOn=null, object sessionID_Update=null, object updatedOn=null, object isLunar=null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllHolidayMaster", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
            if(isLunar!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_byIsLunar",isLunar);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_byIsLunar",System.DBNull.Value);
            }
			if(holidayName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHolidayName",holidayName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHolidayName",System.DBNull.Value);
			}
			if(startDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtStartDate",startDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtStartDate",System.DBNull.Value);
			}
			if(endDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtEndDate",endDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtEndDate",System.DBNull.Value);
			}
			if(totalDays!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byTotalDays",totalDays);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byTotalDays",System.DBNull.Value);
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

			DataTable dtHolidayMaster=new DataTable("HolidayMaster");

			dbAdapter.Fill(dtHolidayMaster);

			return dtHolidayMaster;
		}

		public void DeleteHolidayMappings(Int32 HolidayId)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_Delete_PreviousHolidayMapping", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nHolidayId",HolidayId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public bool UpdateHolidayMaster(HolidayMaster objHolidayMaster, RadCheckedDropDownList locationList,RadCheckedDropDownList religionList)
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlCommand dbCom=new SqlCommand("usp_UpdateHolidayMaster", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.Add("@p_nId",objHolidayMaster.Id);
                dbCom.Parameters.Add("@p_strHolidayName",objHolidayMaster.HolidayName);
                dbCom.Parameters.Add("@p_dtStartDate",objHolidayMaster.StartDate);
                dbCom.Parameters.Add("@p_dtEndDate",objHolidayMaster.EndDate);
                dbCom.Parameters.Add("@p_byTotalDays",objHolidayMaster.TotalDays);
                dbCom.Parameters.Add("@p_byIsLunar",objHolidayMaster.IsLunar);
                dbCom.Parameters.Add("@p_nSessionID_Update",objHolidayMaster.SessionID_Update);
                dbCom.Parameters.Add("@p_dtUpdatedOn",objHolidayMaster.UpdatedOn);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                DeleteHolidayMappings(objHolidayMaster.Id);

                foreach (var indications in locationList.CheckedItems)
                {
                    InsertLocationWiseHoliday(objHolidayMaster.Id, indications.Value);
                }

                foreach (var indications in religionList.CheckedItems)
                {
                    InsertReligionWiseHoliday(objHolidayMaster.Id, indications.Value);
                }


                scope.Complete();
                return true;

            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
            }
			
		}

        public DataTable GetAllReligionWiseHoliday(int holidayId)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;

                SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllReligionWiseHoliday", dbConn);
                dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
                dbAdapter.SelectCommand.Parameters.Add("@p_nHolidayID",holidayId);
				
                DataTable dtReligion=new DataTable("Religion");

                dbAdapter.Fill(dtReligion);

                return dtReligion;


            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }

        public DataTable GetAllLocationWiseHoliday(int holidayId)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;

                SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLocationWiseHoliday", dbConn);
                dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;
                dbAdapter.SelectCommand.Parameters.Add("@p_nHolidayID",holidayId);
				
                DataTable dtLocation=new DataTable("Location");

                dbAdapter.Fill(dtLocation);

                return dtLocation;


            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }


	#endregion 


    }
}
