/***************************************************************************************
'*
'*      Class Name         :    TenderRequisitionDetailedDB
'*      Class Description  :    Provides the Entity Level Functionality of table TenderRequisitionDetailedDB
'*      Task Owned By      :    PC-3008
'*      Creation Date      : 08/22/2023 12:15:54 PM   08/22/2023 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;

namespace Security
{
	public class TenderRequisitionDetailedDB
	{
	#region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public TenderRequisitionDetailedDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public Int32 InsertTenderRequisitionDetailed(TenderRequisitionDetailed objTenderRequisitionDetailed)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertTenderRequisitionDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nTReqID",objTenderRequisitionDetailed.TReqID);
			dbCom.Parameters.Add("@p_strTenderReqNo",objTenderRequisitionDetailed.TenderReqNo);
			dbCom.Parameters.Add("@p_nItemID",objTenderRequisitionDetailed.ItemID);
			dbCom.Parameters.Add("@p_dQty",objTenderRequisitionDetailed.Qty);
			dbCom.Parameters.Add("@p_strRemarks",objTenderRequisitionDetailed.Remarks);
			dbCom.Parameters.Add("@p_bIsActive",objTenderRequisitionDetailed.IsActive);
			dbCom.Parameters.Add("@p_nCreatedBy",objTenderRequisitionDetailed.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objTenderRequisitionDetailed.CreatedOn);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objTenderRequisitionDetailed.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objTenderRequisitionDetailed.InsertedTerminalIP);
			dbCom.Parameters.Add("@p_nUpdatedBy",objTenderRequisitionDetailed.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objTenderRequisitionDetailed.UpdatedOn);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objTenderRequisitionDetailed.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objTenderRequisitionDetailed.UpdatedTerminalIP);

 /*Output Parameters*/
			SqlParameter pId = new SqlParameter();
            pId.ParameterName="@p_nid";
            pId.SqlDbType = SqlDbType.Int;
            pId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			objTenderRequisitionDetailed.Id = Int32.Parse(pId.Value.ToString());

			return Int32.Parse(pId.Value.ToString());
		}

		public TenderRequisitionDetailed GetTenderRequisitionDetailed(Int32 id)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_GetTenderRequisitionDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",id);

 /*Output Parameters*/
			SqlParameter pTReqID=new SqlParameter();
			pTReqID.ParameterName="@p_nTReqID";
			pTReqID.SqlDbType = SqlDbType.Int;
			pTReqID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTReqID);

			SqlParameter pTenderReqNo=new SqlParameter();
			pTenderReqNo.ParameterName="@p_strTenderReqNo";
			pTenderReqNo.SqlDbType = SqlDbType.NVarChar;
			pTenderReqNo.Size = 25;
			pTenderReqNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTenderReqNo);

			SqlParameter pItemID=new SqlParameter();
			pItemID.ParameterName="@p_nItemID";
			pItemID.SqlDbType = SqlDbType.Int;
			pItemID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pItemID);

			SqlParameter pQty=new SqlParameter();
			pQty.ParameterName="@p_dQty";
			pQty.SqlDbType = SqlDbType.Decimal;
			pQty.Precision = 24;
			pQty.Scale = 2;
			pQty.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pQty);

			SqlParameter pRemarks=new SqlParameter();
			pRemarks.ParameterName="@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 150;
			pRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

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

			TenderRequisitionDetailed objTenderRequisitionDetailed = new TenderRequisitionDetailed();

			objTenderRequisitionDetailed.TReqID = Int32.Parse(pTReqID.Value.ToString());
			objTenderRequisitionDetailed.TenderReqNo = pTenderReqNo.Value.ToString();
			objTenderRequisitionDetailed.ItemID = Int32.Parse(pItemID.Value.ToString());
			objTenderRequisitionDetailed.Qty = Decimal.Parse(pQty.Value.ToString());
			objTenderRequisitionDetailed.Remarks = pRemarks.Value.ToString();
			objTenderRequisitionDetailed.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objTenderRequisitionDetailed.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objTenderRequisitionDetailed.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objTenderRequisitionDetailed.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objTenderRequisitionDetailed.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objTenderRequisitionDetailed.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objTenderRequisitionDetailed.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objTenderRequisitionDetailed.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objTenderRequisitionDetailed.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objTenderRequisitionDetailed.Id = id;

			return objTenderRequisitionDetailed;
		}

		public DataTable GetAllTenderRequisitionDetailed(object id= null, object tReqID= null, object tenderReqNo= null,
			object itemID= null, object qty= null, object remarks= null, object isActive= null, object createdBy= null,
			object createdOn= null, object insertedTerminal= null, object insertedTerminalIP= null, object updatedBy= null,
			object updatedOn= null, object updatedTerminal= null, object updatedTerminalIP= null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllTenderRequisitionDetailed", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}
			if(tReqID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nTReqID",tReqID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nTReqID",System.DBNull.Value);
			}
			if(tenderReqNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strTenderReqNo",tenderReqNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strTenderReqNo",System.DBNull.Value);
			}
			if(itemID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nItemID",itemID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nItemID",System.DBNull.Value);
			}
			if(qty!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dQty",qty);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dQty",System.DBNull.Value);
			}
			if(remarks!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strRemarks",remarks);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strRemarks",System.DBNull.Value);
			}
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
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

			DataTable dtTenderRequisitionDetailed=new DataTable("TenderRequisitionDetailed");

			dbAdapter.Fill(dtTenderRequisitionDetailed);

			return dtTenderRequisitionDetailed;
		}


		public void UpdateTenderRequisitionDetailed(TenderRequisitionDetailed objTenderRequisitionDetailed)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateTenderRequisitionDetailed", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",objTenderRequisitionDetailed.Id);
			dbCom.Parameters.Add("@p_nTReqID",objTenderRequisitionDetailed.TReqID);
			dbCom.Parameters.Add("@p_strTenderReqNo",objTenderRequisitionDetailed.TenderReqNo);
			dbCom.Parameters.Add("@p_nItemID",objTenderRequisitionDetailed.ItemID);
			dbCom.Parameters.Add("@p_dQty",objTenderRequisitionDetailed.Qty);
			dbCom.Parameters.Add("@p_strRemarks",objTenderRequisitionDetailed.Remarks);
			dbCom.Parameters.Add("@p_bIsActive",objTenderRequisitionDetailed.IsActive);
			dbCom.Parameters.Add("@p_nCreatedBy",objTenderRequisitionDetailed.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objTenderRequisitionDetailed.CreatedOn);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objTenderRequisitionDetailed.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objTenderRequisitionDetailed.InsertedTerminalIP);
			dbCom.Parameters.Add("@p_nUpdatedBy",objTenderRequisitionDetailed.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objTenderRequisitionDetailed.UpdatedOn);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objTenderRequisitionDetailed.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objTenderRequisitionDetailed.UpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

	}
}