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
    public class LeavePolicyDB
    {
        #region  Methods 

		public void InsertLeavePolicy(LeavePolicy objLeavePolicy)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertLeavePolicy", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nEmployeeTypeID",objLeavePolicy.EmployeeTypeID);
			dbCom.Parameters.Add("@PolicyName",objLeavePolicy.PolicyName);
			dbCom.Parameters.Add("@BackYearAllowed",objLeavePolicy.BackYearAllowed);		
			dbCom.Parameters.Add("@p_nLeaveTypeID",objLeavePolicy.LeaveTypeID);

			dbCom.Parameters.Add("@p_byMaxDays",objLeavePolicy.MaxDays);
			dbCom.Parameters.Add("@p_byNoOfAttendanceMax",objLeavePolicy.NoOfAttendanceMax);
			dbCom.Parameters.Add("@p_bIsActive",objLeavePolicy.IsActive);
			dbCom.Parameters.Add("@p_byMinDays",objLeavePolicy.MinDays);
			dbCom.Parameters.Add("@p_byTotalDays",objLeavePolicy.TotalDays);
			dbCom.Parameters.Add("@p_nResetTypeId",objLeavePolicy.ResetTypeId);
			dbCom.Parameters.Add("@p_nSessionID_Create",objLeavePolicy.SessionID_Create);
			dbCom.Parameters.Add("@p_bFemaleOnly",objLeavePolicy.FemaleOnly);


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			
		}

		public LeavePolicy GetLeavePolicyByID(Int32 id)
		{
			try
			{
				
				if (Connection.HMSConnection.State == ConnectionState.Open)
						Connection.HMSConnection.Close();
					SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom=new SqlCommand("usp_GetLeavePolicy", dbConn);
				dbCom.CommandType=CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.Add("@p_nID",id);

				/*Output Parameters*/
				SqlParameter pEmployeeTypeID=new SqlParameter();
				pEmployeeTypeID.ParameterName="p_nEmployeeTypeID";
				pEmployeeTypeID.SqlDbType = SqlDbType.Int;
				pEmployeeTypeID.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pEmployeeTypeID);

				SqlParameter pPolicyName=new SqlParameter();
				pPolicyName.ParameterName="@PolicyName";
				pPolicyName.SqlDbType = SqlDbType.NVarChar;
				pPolicyName.Size = 30;
				pPolicyName.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pPolicyName);

				SqlParameter pLeaveTypeID = new SqlParameter();
				pLeaveTypeID.ParameterName = "@p_nLeaveTypeID";
				pLeaveTypeID.SqlDbType = SqlDbType.Int;
				pLeaveTypeID.Direction = ParameterDirection.Output;
				dbCom.Parameters.Add(pLeaveTypeID);

				SqlParameter pMaxDays=new SqlParameter();
				pMaxDays.ParameterName="@p_byMaxDays";
				pMaxDays.SqlDbType = SqlDbType.Int;
				pMaxDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pMaxDays);

				SqlParameter pNoOfAttendanceMax=new SqlParameter();
				pNoOfAttendanceMax.ParameterName="@p_byNoOfAttendanceMax";
				pNoOfAttendanceMax.SqlDbType = SqlDbType.Int;
				pNoOfAttendanceMax.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pNoOfAttendanceMax);

				SqlParameter pIsActive=new SqlParameter();
				pIsActive.ParameterName="@p_bIsActive";
				pIsActive.SqlDbType = SqlDbType.Bit;
				pIsActive.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pIsActive);
				

				SqlParameter pBackYearAllowed=new SqlParameter();
				pBackYearAllowed.ParameterName="@BackYearAllowed";
				pBackYearAllowed.SqlDbType = SqlDbType.TinyInt;
				pBackYearAllowed.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pBackYearAllowed);

				SqlParameter pMinDays=new SqlParameter();
				pMinDays.ParameterName="@p_byMinDays";
				pMinDays.SqlDbType = SqlDbType.Int;
				pMinDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pMinDays);

				SqlParameter pTotalDays=new SqlParameter();
				pTotalDays.ParameterName="@p_byTotalDays";
				pTotalDays.SqlDbType = SqlDbType.Int;
				pTotalDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pTotalDays);

				SqlParameter pResetTypeId=new SqlParameter();
				pResetTypeId.ParameterName="@p_nResetTypeId";
				pResetTypeId.SqlDbType = SqlDbType.Int;
				pResetTypeId.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pResetTypeId);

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

				SqlParameter pFemaleOnly=new SqlParameter();
				pFemaleOnly.ParameterName="@p_bFemaleOnly";
				pFemaleOnly.SqlDbType = SqlDbType.Bit;
				pFemaleOnly.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pFemaleOnly);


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

				LeavePolicy objLeavePolicy = new LeavePolicy();

				objLeavePolicy.EmployeeTypeID = Int32.Parse(pEmployeeTypeID.Value.ToString());
				objLeavePolicy.PolicyName = pPolicyName.Value.ToString();
				objLeavePolicy.BackYearAllowed = Int32.Parse(pBackYearAllowed.Value.ToString());
				objLeavePolicy.LeaveTypeID = Int32.Parse(pLeaveTypeID.Value.ToString());
				objLeavePolicy.MaxDays = Int32.Parse(pMaxDays.Value.ToString());
				objLeavePolicy.NoOfAttendanceMax = Byte.Parse(pNoOfAttendanceMax.Value.ToString());
				objLeavePolicy.IsActive = Boolean.Parse(pIsActive.Value.ToString());
				objLeavePolicy.MinDays = Int32.Parse(pMinDays.Value.ToString());
				objLeavePolicy.TotalDays = Int32.Parse(pTotalDays.Value.ToString());
				objLeavePolicy.ResetTypeId = Int32.Parse(pResetTypeId.Value.ToString());
				objLeavePolicy.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
				objLeavePolicy.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
				//objLeavePolicy.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
				//objLeavePolicy.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
				
				if (pFemaleOnly.Value != DBNull.Value)
					objLeavePolicy.FemaleOnly = (bool)pFemaleOnly.Value;

				//objLeavePolicy.FemaleOnly = Boolean.Parse(pFemaleOnly.Value.ToString());;

				objLeavePolicy.ID= id;
				

				return objLeavePolicy;
			}
			catch (Exception e)
			{
				Helper.ErrorMessage(e);
				return null;
			}
		}

		public LeavePolicy GetLeavePolicyByTypes(Int32 empTypeId, int leaveTypeId)
		{
			try
			{
				
				if (Connection.HMSConnection.State == ConnectionState.Open)
						Connection.HMSConnection.Close();
					SqlConnection dbConn = Connection.HMSConnection;
				SqlCommand dbCom=new SqlCommand("usp_GetLeavePolicyByTypes", dbConn);
				dbCom.CommandType=CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.Add("@p_nEmployeeTypeID",empTypeId);
				dbCom.Parameters.Add("@p_nLeaveTypeID",leaveTypeId);

				/*Output Parameters*/
				SqlParameter pID=new SqlParameter();
				pID.ParameterName="@p_nID";
				pID.SqlDbType = SqlDbType.Int;
				pID.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pID);

				SqlParameter pPolicyName=new SqlParameter();
				pPolicyName.ParameterName="@PolicyName";
				pPolicyName.SqlDbType = SqlDbType.NVarChar;
				pPolicyName.Size = 25;
				pPolicyName.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pPolicyName);

				//SqlParameter pLeaveTypeID=new SqlParameter();
				//pLeaveTypeID.ParameterName="@p_nLeaveTypeID";
				//pLeaveTypeID.SqlDbType = SqlDbType.Int;
				//pLeaveTypeID.Direction=ParameterDirection.Output;
				//dbCom.Parameters.Add(pLeaveTypeID);

				SqlParameter pMaxDays=new SqlParameter();
				pMaxDays.ParameterName="@p_byMaxDays";
				pMaxDays.SqlDbType = SqlDbType.Int;
				pMaxDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pMaxDays);

				SqlParameter pNoOfAttendanceMax=new SqlParameter();
				pNoOfAttendanceMax.ParameterName="@p_byNoOfAttendanceMax";
				pNoOfAttendanceMax.SqlDbType = SqlDbType.Int;
				pNoOfAttendanceMax.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pNoOfAttendanceMax);

				SqlParameter pIsActive=new SqlParameter();
				pIsActive.ParameterName="@p_bIsActive";
				pIsActive.SqlDbType = SqlDbType.Bit;
				pIsActive.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pIsActive);
				

				SqlParameter pBackYearAllowed=new SqlParameter();
				pBackYearAllowed.ParameterName="@BackYearAllowed";
				pBackYearAllowed.SqlDbType = SqlDbType.Int;
				pBackYearAllowed.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pBackYearAllowed);

				SqlParameter pMinDays=new SqlParameter();
				pMinDays.ParameterName="@p_byMinDays";
				pMinDays.SqlDbType = SqlDbType.Int;
				pMinDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pMinDays);

				SqlParameter pTotalDays=new SqlParameter();
				pTotalDays.ParameterName="@p_byTotalDays";
				pTotalDays.SqlDbType = SqlDbType.Int;
				pTotalDays.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pTotalDays);

				SqlParameter pResetTypeId=new SqlParameter();
				pResetTypeId.ParameterName="@p_nResetTypeId";
				pResetTypeId.SqlDbType = SqlDbType.Int;
				pResetTypeId.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pResetTypeId);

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

				SqlParameter pFemaleOnly=new SqlParameter();
				pFemaleOnly.ParameterName="@p_bFemaleOnly";
				pFemaleOnly.SqlDbType = SqlDbType.Bit;
				pFemaleOnly.Direction=ParameterDirection.Output;
				dbCom.Parameters.Add(pFemaleOnly);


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

				LeavePolicy objLeavePolicy = new LeavePolicy();

				objLeavePolicy.ID = Int32.Parse(pID.Value.ToString());
				objLeavePolicy.PolicyName = pPolicyName.Value.ToString();
				objLeavePolicy.BackYearAllowed = Int32.Parse(pBackYearAllowed.Value.ToString());
				//objLeavePolicy.LeaveTypeID = Int32.Parse(pLeaveTypeID.Value.ToString());
				objLeavePolicy.MaxDays = Int32.Parse(pMaxDays.Value.ToString());
				objLeavePolicy.NoOfAttendanceMax = Byte.Parse(pNoOfAttendanceMax.Value.ToString());
				objLeavePolicy.IsActive = Boolean.Parse(pIsActive.Value.ToString());
				objLeavePolicy.MinDays = int.Parse(pMinDays.Value.ToString());
				objLeavePolicy.TotalDays = int.Parse(pTotalDays.Value.ToString());
				objLeavePolicy.ResetTypeId = Int32.Parse(pResetTypeId.Value.ToString());
				objLeavePolicy.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
				objLeavePolicy.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
				//objLeavePolicy.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
				//objLeavePolicy.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
				objLeavePolicy.LeaveTypeID = leaveTypeId;
				objLeavePolicy.EmployeeTypeID = empTypeId;

				if (pFemaleOnly.Value != DBNull.Value)
					objLeavePolicy.FemaleOnly = (bool)pFemaleOnly.Value;

				return objLeavePolicy;
			}
			catch (Exception e)
			{
				Helper.CustomMessage("Policy is not Defined for the Leave Type","Not Defined",Telerik.WinControls.RadMessageIcon.Exclamation);
				return null;
			}
		}

		public DataTable GetAllLeavePolicy(object iD=null, object employeeTypeID=null, object leaveTypeID=null,  object isActive=null, object femaleOnly=null)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLeavePolicy", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(iD!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nID",iD);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nID",System.DBNull.Value);
			}
			if(employeeTypeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeTypeID",employeeTypeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeTypeID",System.DBNull.Value);
			}
			if(leaveTypeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLeaveTypeID",leaveTypeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLeaveTypeID",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
			}

			//if(femaleOnly!=null)
			//{
			//	dbAdapter.SelectCommand.Parameters.Add("@p_bFemaleOnly",femaleOnly);
			//}
			//else
			//{
			//	dbAdapter.SelectCommand.Parameters.Add("@p_bFemaleOnly",System.DBNull.Value);
			//}
			

			DataTable dtLeavePolicy=new DataTable("LeavePolicy");

			dbAdapter.Fill(dtLeavePolicy);

			return dtLeavePolicy;
		}

		public void DeleteLeavePolicy(Int32 iD)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteLeavePolicy", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nID",iD);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateLeavePolicy(LeavePolicy objLeavePolicy)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateLeavePolicy", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nID",objLeavePolicy.ID);
			dbCom.Parameters.Add("@PolicyName",objLeavePolicy.PolicyName);
			dbCom.Parameters.Add("@BackYearAllowed",objLeavePolicy.BackYearAllowed);
			dbCom.Parameters.Add("@p_nEmployeeTypeID",objLeavePolicy.EmployeeTypeID);
			dbCom.Parameters.Add("@p_nLeaveTypeID",objLeavePolicy.LeaveTypeID);
			dbCom.Parameters.Add("@p_byMaxDays",objLeavePolicy.MaxDays);
			dbCom.Parameters.Add("@p_byNoOfAttendanceMax",objLeavePolicy.NoOfAttendanceMax);
			//dbCom.Parameters.Add("@p_bIsActive",objLeavePolicy.IsActive);
			dbCom.Parameters.Add("@p_byMinDays",objLeavePolicy.MinDays);
			dbCom.Parameters.Add("@p_byTotalDays",objLeavePolicy.TotalDays);
			dbCom.Parameters.Add("@p_nResetTypeId",objLeavePolicy.ResetTypeId);
			
			dbCom.Parameters.Add("@p_nSessionID_Update",objLeavePolicy.SessionID_Update);
			dbCom.Parameters.Add("@p_bFemaleOnly",objLeavePolicy.FemaleOnly);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
