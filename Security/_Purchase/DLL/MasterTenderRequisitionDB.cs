/***************************************************************************************
'*
'*      Class Name         :    MasterTenderRequisitionDB
'*      Class Description  :    Provides the Entity Level Functionality of table MasterTenderRequisitionDB
'*      Task Owned By      :    PC-3008
'*      Creation Date      : 08/22/2023 12:14:58 PM   08/22/2023 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;

namespace Security
{
	public class MasterTenderRequisitionDB
	{
	#region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public MasterTenderRequisitionDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public Int32 InsertMasterTenderRequisition(MasterTenderRequisition objMasterTenderRequisition)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertMasterTenderRequisition", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_strTenderReqNo",objMasterTenderRequisition.TenderReqNo);
			dbCom.Parameters.Add("@p_bIsActive",objMasterTenderRequisition.IsActive);
			dbCom.Parameters.Add("@p_nBranchId",objMasterTenderRequisition.BranchId);
			dbCom.Parameters.Add("@p_nCreatedBy",objMasterTenderRequisition.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objMasterTenderRequisition.CreatedOn);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objMasterTenderRequisition.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objMasterTenderRequisition.InsertedTerminalIP);
			dbCom.Parameters.Add("@p_nUpdatedBy",objMasterTenderRequisition.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objMasterTenderRequisition.UpdatedOn);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objMasterTenderRequisition.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objMasterTenderRequisition.UpdatedTerminalIP);

 /*Output Parameters*/
			SqlParameter pId=new SqlParameter();
            pId.ParameterName="@p_nid";
            pId.SqlDbType = SqlDbType.Int;
			pId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			objMasterTenderRequisition.Id = Int32.Parse(pId.Value.ToString());

			return Int32.Parse(pId.Value.ToString());
		}

		public MasterTenderRequisition GetMasterTenderRequisition(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_GetMasterTenderRequisition", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",id);

 /*Output Parameters*/
			SqlParameter pTenderReqNo=new SqlParameter();
			pTenderReqNo.ParameterName="@p_strTenderReqNo";
			pTenderReqNo.SqlDbType = SqlDbType.NVarChar;
			pTenderReqNo.Size = 25;
			pTenderReqNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTenderReqNo);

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

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pInsertedTerminal=new SqlParameter();
			pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP=new SqlParameter();
			pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);

			SqlParameter pUpdatedBy=new SqlParameter();
			pUpdatedBy.ParameterName="@p_nUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.Int;
			pUpdatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

			SqlParameter pUpdatedOn=new SqlParameter();
			pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pUpdatedTerminal=new SqlParameter();
			pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pUpdatedTerminalIP=new SqlParameter();
			pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminalIP.Size = 25;
			pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			MasterTenderRequisition objMasterTenderRequisition = new MasterTenderRequisition();

			objMasterTenderRequisition.TenderReqNo = pTenderReqNo.Value.ToString();
			objMasterTenderRequisition.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objMasterTenderRequisition.BranchId = Int32.Parse(pBranchId.Value.ToString());
			objMasterTenderRequisition.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objMasterTenderRequisition.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objMasterTenderRequisition.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objMasterTenderRequisition.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objMasterTenderRequisition.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objMasterTenderRequisition.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objMasterTenderRequisition.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objMasterTenderRequisition.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objMasterTenderRequisition.Id = id;

			return objMasterTenderRequisition;
		}

		public DataTable GetAllMasterTenderRequisition(object id= null, object tenderReqNo= null, object isActive= null,
			object branchId= null, object createdBy= null, object createdOn= null, object insertedTerminal= null,
			object insertedTerminalIP= null, object updatedBy= null, object updatedOn= null,
			object updatedTerminal= null, object updatedTerminalIP = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllMasterTenderRequisition", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}
			if(tenderReqNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strTenderReqNo",tenderReqNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strTenderReqNo",System.DBNull.Value);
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
			if(createdBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nCreatedBy",createdBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nCreatedBy",System.DBNull.Value);
			}
			if(createdOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",System.DBNull.Value);
			}
			if(insertedTerminal!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strInsertedTerminal",insertedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strInsertedTerminal",System.DBNull.Value);
			}
			if(insertedTerminalIP!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strInsertedTerminalIP",insertedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strInsertedTerminalIP",System.DBNull.Value);
			}
			if(updatedBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nUpdatedBy",updatedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nUpdatedBy",System.DBNull.Value);
			}
			if(updatedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",System.DBNull.Value);
			}
			if(updatedTerminal!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strUpdatedTerminal",updatedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strUpdatedTerminal",System.DBNull.Value);
			}
			if(updatedTerminalIP!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strUpdatedTerminalIP",updatedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strUpdatedTerminalIP",System.DBNull.Value);
			}

			DataTable dtMasterTenderRequisition=new DataTable("MasterTenderRequisition");

			dbAdapter.Fill(dtMasterTenderRequisition);

			return dtMasterTenderRequisition;
		}


		public void UpdateMasterTenderRequisition(MasterTenderRequisition objMasterTenderRequisition)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateMasterTenderRequisition", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",objMasterTenderRequisition.Id);
			dbCom.Parameters.Add("@p_strTenderReqNo",objMasterTenderRequisition.TenderReqNo);
			dbCom.Parameters.Add("@p_bIsActive",objMasterTenderRequisition.IsActive);
			dbCom.Parameters.Add("@p_nBranchId",objMasterTenderRequisition.BranchId);
			dbCom.Parameters.Add("@p_nCreatedBy",objMasterTenderRequisition.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objMasterTenderRequisition.CreatedOn);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objMasterTenderRequisition.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objMasterTenderRequisition.InsertedTerminalIP);
			dbCom.Parameters.Add("@p_nUpdatedBy",objMasterTenderRequisition.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objMasterTenderRequisition.UpdatedOn);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objMasterTenderRequisition.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objMasterTenderRequisition.UpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

        public DataTable CheckPreviousItemInRequestTunnel(int costcenterID, string genericID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_CheckPreviousItemInRequestTunnel", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", costcenterID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@GenericID", genericID);
            DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");

            dbAdapter.Fill(dtMasterItemCategory);

            return dtMasterItemCategory;
        }

        #endregion

    }
}