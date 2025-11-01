/***************************************************************************************
'*
'*      Class Name         :    R_tblHeadsMasterDB
'*      Class Description  :    Provides the Entity Level Functionality of table R_tblHeadsMasterDB
'*      Task Owned By      :    PC-0871
'*      Creation Date      : 01/25/2024 11:40:29 AM   01/25/2024 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Payroll
{
    public class HeadsMasterDB
    {

        #region  Attributes 

		private SqlConnection m_strconnection = null;

	#endregion 

	#region  Constructors 

		public HeadsMasterDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertHeadsMaster(HeadsMaster objHeadsMaster)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertHeadsMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_strHeadName",objHeadsMaster.HeadName);
			dbCom.Parameters.Add("@p_strHeadDescription",objHeadsMaster.HeadDescription);
			dbCom.Parameters.Add("@p_nSeqNo",objHeadsMaster.SeqNo);
			dbCom.Parameters.Add("@p_bShowOnPSlip",objHeadsMaster.ShowOnPSlip);
			dbCom.Parameters.Add("@p_bIsTaxable",objHeadsMaster.IsTaxable);
			dbCom.Parameters.Add("@p_nHeadSectionID",objHeadsMaster.HeadSectionID);
			dbCom.Parameters.Add("@p_bIsActive",objHeadsMaster.IsActive);
			dbCom.Parameters.Add("@p_nCreatedBy",objHeadsMaster.CreatedBy);
			dbCom.Parameters.Add("@p_dtCreatedOn",objHeadsMaster.CreatedOn);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objHeadsMaster.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objHeadsMaster.InsertedTerminalIP);
			dbCom.Parameters.Add("@p_nBranchId",objHeadsMaster.BranchId);

 /*Output Parameters*/
			//SqlParameter pID=new SqlParameter();
			//pID.ParameterName="@p_nID";
			//pID.SqlDbType = SqlDbType.Int;
			//pID.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
			//objHeadsMaster.ID = Int32.Parse(pID.Value.ToString());

			//return Int32.Parse(pID.Value.ToString());
		}

		public HeadsMaster GetHeadsMaster(Int32 iD)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_GetHeadsMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nID",iD);

 /*Output Parameters*/
			SqlParameter pHeadName=new SqlParameter();
			pHeadName.ParameterName="@p_strHeadName";
			pHeadName.SqlDbType = SqlDbType.VarChar;
			pHeadName.Size = 100;
			pHeadName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHeadName);

			SqlParameter pHeadDescription=new SqlParameter();
			pHeadDescription.ParameterName="@p_strHeadDescription";
			pHeadDescription.SqlDbType = SqlDbType.VarChar;
			pHeadDescription.Size = 500;
			pHeadDescription.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHeadDescription);

			SqlParameter pSeqNo=new SqlParameter();
			pSeqNo.ParameterName="@p_nSeqNo";
			pSeqNo.SqlDbType = SqlDbType.Int;
			pSeqNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSeqNo);

			SqlParameter pShowOnPSlip=new SqlParameter();
			pShowOnPSlip.ParameterName="@p_bShowOnPSlip";
			pShowOnPSlip.SqlDbType = SqlDbType.Bit;
			pShowOnPSlip.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pShowOnPSlip);

			SqlParameter pIsTaxable=new SqlParameter();
			pIsTaxable.ParameterName="@p_bIsTaxable";
			pIsTaxable.SqlDbType = SqlDbType.Bit;
			pIsTaxable.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsTaxable);

			SqlParameter pHeadSectionID=new SqlParameter();
			pHeadSectionID.ParameterName="@p_nHeadSectionID";
			pHeadSectionID.SqlDbType = SqlDbType.Int;
			pHeadSectionID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHeadSectionID);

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
			pInsertedTerminal.SqlDbType = SqlDbType.NVarChar;
			pInsertedTerminal.Size = 25;
			pInsertedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP=new SqlParameter();
			pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pInsertedTerminalIP.Size = 25;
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
			pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminal.Size = 25;
			pUpdatedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pUpdatedTerminalIP=new SqlParameter();
			pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
			pUpdatedTerminalIP.Size = 25;
			pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.SmallInt;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			HeadsMaster objHeadsMaster = new HeadsMaster();

			objHeadsMaster.HeadName = pHeadName.Value.ToString();
			objHeadsMaster.HeadDescription = pHeadDescription.Value.ToString();
			objHeadsMaster.SeqNo = Int32.Parse(pSeqNo.Value.ToString());
			objHeadsMaster.ShowOnPSlip = Boolean.Parse(pShowOnPSlip.Value.ToString());
			objHeadsMaster.IsTaxable = Boolean.Parse(pIsTaxable.Value.ToString());
			objHeadsMaster.HeadSectionID = Int32.Parse(pHeadSectionID.Value.ToString());
			objHeadsMaster.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objHeadsMaster.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objHeadsMaster.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objHeadsMaster.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objHeadsMaster.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objHeadsMaster.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			objHeadsMaster.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objHeadsMaster.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objHeadsMaster.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objHeadsMaster.BranchId = Int16.Parse(pBranchId.Value.ToString());
			objHeadsMaster.ID = iD;

			return objHeadsMaster;
		}

		public DataTable GetAllHeadsMaster(object iD= null, object headName= null, object headDescription= null,
			object seqNo= null, object showOnPSlip= null, object isTaxable= null, object headSectionID= null,
			object isActive= null, object createdBy= null, object createdOn= null, object insertedTerminal= null,
			object insertedTerminalIP= null, object updatedBy= null, object updatedOn= null,
			object updatedTerminal= null, object updatedTerminalIP= null, object branchId = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllHeadsMaster", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(iD!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nID",iD);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nID",System.DBNull.Value);
			}
			if(headName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHeadName",headName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHeadName",System.DBNull.Value);
			}
			if(headDescription!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHeadDescription",headDescription);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strHeadDescription",System.DBNull.Value);
			}
			if(seqNo!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSeqNo",seqNo);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSeqNo",System.DBNull.Value);
			}
			if(showOnPSlip!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bShowOnPSlip",showOnPSlip);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bShowOnPSlip",System.DBNull.Value);
			}
			if(isTaxable!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsTaxable",isTaxable);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsTaxable",System.DBNull.Value);
			}
			if(headSectionID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nHeadSectionID",headSectionID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nHeadSectionID",System.DBNull.Value);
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
			if(branchId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId",branchId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBranchId",System.DBNull.Value);
			}

			DataTable dtHeadsMaster=new DataTable("HeadsMaster");

			dbAdapter.Fill(dtHeadsMaster);

			return dtHeadsMaster;
		}

		public void DeleteHeadsMaster(Int32 iD)
		{

 //           if (Connection.HMSConnection.State == ConnectionState.Open)
 //               Connection.HMSConnection.Close();
 //           SqlConnection dbConn = Utilities.Connection.HMSConnection;
 //           SqlCommand dbCom=new SqlCommand("usp_DeleteR_tblHeadsMaster", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nID",iD);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
		}

		public void UpdateHeadsMaster(HeadsMaster objHeadsMaster)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_UpdateHeadsMaster", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nID",objHeadsMaster.ID);
			dbCom.Parameters.Add("@p_strHeadName",objHeadsMaster.HeadName);
			dbCom.Parameters.Add("@p_strHeadDescription",objHeadsMaster.HeadDescription);
			dbCom.Parameters.Add("@p_nSeqNo",objHeadsMaster.SeqNo);
			dbCom.Parameters.Add("@p_bShowOnPSlip",objHeadsMaster.ShowOnPSlip);
			dbCom.Parameters.Add("@p_bIsTaxable",objHeadsMaster.IsTaxable);
			dbCom.Parameters.Add("@p_nHeadSectionID",objHeadsMaster.HeadSectionID);
			dbCom.Parameters.Add("@p_bIsActive",objHeadsMaster.IsActive);
			dbCom.Parameters.Add("@p_nUpdatedBy",objHeadsMaster.UpdatedBy);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objHeadsMaster.UpdatedOn);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objHeadsMaster.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objHeadsMaster.UpdatedTerminalIP);
			dbCom.Parameters.Add("@p_nBranchId",objHeadsMaster.BranchId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

        #endregion


        #region User Defined

        public DataTable GetAllSalaryHeads()
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllSalaryHeads", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            DataTable dtHeadsMaster = new DataTable("HeadsMaster");

            dbAdapter.Fill(dtHeadsMaster);

            return dtHeadsMaster;
        }

        public DataTable GetAllEmpDetails(object DepartmentID = null, object ReligionID = null, object GradeID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeDetails", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (DepartmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", DepartmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", System.DBNull.Value);
            }
            if (ReligionID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReligionID", ReligionID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nReligionID", System.DBNull.Value);
            }
            if (GradeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGradeID", GradeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGradeID", System.DBNull.Value);
            }

            DataTable dtEmpDetails = new DataTable("EmployeeDetails");

            dbAdapter.Fill(dtEmpDetails);

            return dtEmpDetails;
        }

        #endregion

    }
}