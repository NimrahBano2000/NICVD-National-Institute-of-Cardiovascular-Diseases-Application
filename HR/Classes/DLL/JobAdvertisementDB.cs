using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Transactions;
using Utilities;

namespace HRMS
{
	public class JobAdvertisementDB
	{

		#region  Attributes 

        SqlConnection dbConn = Connection.HMSConnection;

		#endregion

		#region  Constructors 

		public JobAdvertisementDB()
		{

		}

		#endregion

		#region  Properties 

		#endregion

		#region  Methods 

		public Int32 InsertJobAdvertisement(JobAdvertisement objJobAdvertisement)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom = new SqlCommand("usp_InsertJobAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strDescription", objJobAdvertisement.Description);
			dbCom.Parameters.AddWithValue("@p_dtStartDate", objJobAdvertisement.StartDate);
			dbCom.Parameters.AddWithValue("@p_dtFinalDate", objJobAdvertisement.FinalDate);
			dbCom.Parameters.AddWithValue("@p_strRemarks", objJobAdvertisement.Remarks);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objJobAdvertisement.IsActive);
			dbCom.Parameters.AddWithValue("@p_bIsDeleted", objJobAdvertisement.IsDeleted);
            dbCom.Parameters.AddWithValue("@p_bIsSICVD", objJobAdvertisement.IsSICVD);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objJobAdvertisement.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objJobAdvertisement.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objJobAdvertisement.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objJobAdvertisement.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objJobAdvertisement.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objJobAdvertisement.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objJobAdvertisement.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objJobAdvertisement.UpdatedTerminalIP);

			/*Output Parameters*/
			SqlParameter pId = new SqlParameter();
			pId.ParameterName = "@p_nId";
			pId.SqlDbType = SqlDbType.Int;
			pId.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			objJobAdvertisement.Id = Int32.Parse(pId.Value.ToString());

			return Int32.Parse(pId.Value.ToString());
		}


		public void InsertJobAdvertisement(JobAdvertisement objJobAdvertisement, Telerik.WinControls.UI.RadGridView RGW)
		{
			var option = new TransactionOptions();
			var scope = new TransactionScope(TransactionScopeOption.Required, option);

			try {
                
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
			    SqlCommand dbCom = new SqlCommand("usp_InsertJobAdvertisement", dbConn);
			    dbCom.CommandType = CommandType.StoredProcedure;


			    /*Input Parameters*/
			    dbCom.Parameters.AddWithValue("@p_strDescription", objJobAdvertisement.Description);
			    dbCom.Parameters.AddWithValue("@p_dtStartDate", objJobAdvertisement.StartDate);
			    dbCom.Parameters.AddWithValue("@p_dtFinalDate", objJobAdvertisement.FinalDate);
			    dbCom.Parameters.AddWithValue("@p_strRemarks", objJobAdvertisement.Remarks);
			    dbCom.Parameters.AddWithValue("@p_bIsActive", objJobAdvertisement.IsActive);
			    dbCom.Parameters.AddWithValue("@p_bIsDeleted", objJobAdvertisement.IsDeleted);
                dbCom.Parameters.AddWithValue("@p_bIsSICVD", objJobAdvertisement.IsSICVD);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objJobAdvertisement.CreatedBy);
			    dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objJobAdvertisement.CreatedOn);
			    dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objJobAdvertisement.UpdatedBy);
			    dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objJobAdvertisement.UpdatedOn);
			    dbCom.Parameters.AddWithValue("@p_strTerminal", objJobAdvertisement.Terminal);
			    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objJobAdvertisement.UpdatedTerminal);
			    dbCom.Parameters.AddWithValue("@p_strTerminalIP", objJobAdvertisement.TerminalIP);
			    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objJobAdvertisement.UpdatedTerminalIP);

			    /*Output Parameters*/
			    SqlParameter pId = new SqlParameter();
			    pId.ParameterName = "@p_nId";
			    pId.SqlDbType = SqlDbType.Int;
			    pId.Direction = ParameterDirection.Output;
			    dbCom.Parameters.Add(pId);

			    dbConn.Open();
			    dbCom.ExecuteNonQuery();
			    dbConn.Close();
			    objJobAdvertisement.Id = Int32.Parse(pId.Value.ToString());

				    #region Code For Detail
				    PositionAgainstAdvertisement objPosition = new PositionAgainstAdvertisement();
				    PositionAgainstAdvertisementDB objPositionDB = new PositionAgainstAdvertisementDB();
				    foreach (Telerik.WinControls.UI.GridViewRowInfo row in RGW.Rows)
				    {
					    bool isSelected = Convert.ToBoolean(row.Cells["dgvSelect"].Value);
					    if (isSelected)
					    {
						    //  MessageBox.Show((row.Cells["dgvGeneric"].Value.ToString()));
						    objPosition.IsActive = true;
						    objPosition.CreatedBy = objJobAdvertisement.CreatedBy;
						    objPosition.ApplyPositionID = Convert.ToInt32(row.Cells["dgvID"].Value);
							    objPosition.AdvertisementID = Convert.ToInt32(pId.Value.ToString());
							    objPosition.UpdatedOn = Convert.ToDateTime("1900-01-01 00:00:00");
							    objPositionDB.InsertPositionAgainstAdvertisement(objPosition);
						    
						    
					    }
				    }
				    #endregion
				    scope.Complete();
			}
		    catch
		    
		    {
		    
		    }
			finally
			{
				scope.Dispose();
			}
		}
		public JobAdvertisement GetJobAdvertisement(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom = new SqlCommand("usp_GetJobAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			/*Output Parameters*/
			SqlParameter pDescription = new SqlParameter();
			pDescription.ParameterName = "@p_strDescription";
			pDescription.SqlDbType = SqlDbType.NVarChar;
			pDescription.Size = 50;
			pDescription.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pDescription);

			SqlParameter pStartDate = new SqlParameter();
			pStartDate.ParameterName = "@p_dtStartDate";
			pStartDate.SqlDbType = SqlDbType.DateTime;
			pStartDate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pStartDate);

			SqlParameter pFinalDate = new SqlParameter();
			pFinalDate.ParameterName = "@p_dtFinalDate";
			pFinalDate.SqlDbType = SqlDbType.DateTime;
			pFinalDate.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pFinalDate);

			SqlParameter pRemarks = new SqlParameter();
			pRemarks.ParameterName = "@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.NVarChar;
			pRemarks.Size = 50;
			pRemarks.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);


			SqlParameter pPostingLockLimit = new SqlParameter();
			pPostingLockLimit.ParameterName = "@p_nPostingLockLimit";
			pPostingLockLimit.SqlDbType = SqlDbType.Int;
			pPostingLockLimit.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pPostingLockLimit);

			SqlParameter pIsActive = new SqlParameter();
			pIsActive.ParameterName = "@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pIsDeleted = new SqlParameter();
			pIsDeleted.ParameterName = "@p_bIsDeleted";
			pIsDeleted.SqlDbType = SqlDbType.Bit;
			pIsDeleted.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pIsDeleted);

            SqlParameter pIsSICVD = new SqlParameter();
            pIsSICVD.ParameterName = "@p_bIsSICVD";
            pIsSICVD.SqlDbType = SqlDbType.Bit;
            pIsSICVD.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsSICVD);

            SqlParameter pCreatedBy = new SqlParameter();
			pCreatedBy.ParameterName = "@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn = new SqlParameter();
			pCreatedOn.ParameterName = "@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			SqlParameter pUpdatedBy = new SqlParameter();
			pUpdatedBy.ParameterName = "@p_nUpdatedBy";
			pUpdatedBy.SqlDbType = SqlDbType.Int;
			pUpdatedBy.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedBy);

			SqlParameter pUpdatedOn = new SqlParameter();
			pUpdatedOn.ParameterName = "@p_dtUpdatedOn";
			pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			pUpdatedOn.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedOn);

			SqlParameter pTerminal = new SqlParameter();
			pTerminal.ParameterName = "@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.VarChar;
			pTerminal.Size = 50;
			pTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pUpdatedTerminal = new SqlParameter();
			pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
			pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminal.Size = 50;
			pUpdatedTerminal.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminal);

			SqlParameter pTerminalIP = new SqlParameter();
			pTerminalIP.ParameterName = "@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.VarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

			SqlParameter pUpdatedTerminalIP = new SqlParameter();
			pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
			pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pUpdatedTerminalIP.Size = 25;
			pUpdatedTerminalIP.Direction = ParameterDirection.Output;
			dbCom.Parameters.Add(pUpdatedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			JobAdvertisement objJobAdvertisement = new JobAdvertisement();

			objJobAdvertisement.Description = pDescription.Value.ToString();
			objJobAdvertisement.StartDate = DateTime.Parse(pStartDate.Value.ToString());
			objJobAdvertisement.FinalDate = DateTime.Parse(pFinalDate.Value.ToString());
			objJobAdvertisement.Remarks = pRemarks.Value.ToString();
			objJobAdvertisement.PostingLockLimit = Int32.Parse(pPostingLockLimit.Value.ToString());
			objJobAdvertisement.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objJobAdvertisement.IsDeleted = Boolean.Parse(pIsDeleted.Value.ToString());
            objJobAdvertisement.IsSICVD = Boolean.Parse(pIsSICVD.Value.ToString());
            objJobAdvertisement.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objJobAdvertisement.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objJobAdvertisement.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());

			objJobAdvertisement.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objJobAdvertisement.Terminal = pTerminal.Value.ToString();
			objJobAdvertisement.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			objJobAdvertisement.TerminalIP = pTerminalIP.Value.ToString();
			objJobAdvertisement.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objJobAdvertisement.Id = id;

			return objJobAdvertisement;
		}

		public DataTable GetAllJobAdvertisement(object id=null, object description = null, object startDate = null, object finalDate = null, object remarks = null, object isActive = null, object isDeleted = null,object isSICVD=null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllJobAdvertisement", dbConn);
			dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

			if (id != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId", System.DBNull.Value);
			}
			if (description != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", description);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strDescription", System.DBNull.Value);
			}
			if (startDate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtStartDate", startDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtStartDate", System.DBNull.Value);
			}
			if (finalDate != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFinalDate", finalDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFinalDate", System.DBNull.Value);
			}
			if (remarks != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRemarks", remarks);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRemarks", System.DBNull.Value);
			}
			if (isActive != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
			}
			if (isDeleted != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDeleted", isDeleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsDeleted", System.DBNull.Value);
			}
            if (isSICVD != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsSICVD", isSICVD);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsSICVD", System.DBNull.Value);
            }
            if (createdBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", createdBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCreatedBy", System.DBNull.Value);
			}
			if (createdOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtCreatedOn", System.DBNull.Value);
			}
			if (updatedBy != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", updatedBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nUpdatedBy", System.DBNull.Value);
			}
			if (updatedOn != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", System.DBNull.Value);
			}
			if (terminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", terminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminal", System.DBNull.Value);
			}
			if (updatedTerminal != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", updatedTerminal);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminal", System.DBNull.Value);
			}
			if (terminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", terminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTerminalIP", System.DBNull.Value);
			}
			if (updatedTerminalIP != null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", updatedTerminalIP);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedTerminalIP", System.DBNull.Value);
			}

			DataTable dtJobAdvertisement = new DataTable("JobAdvertisement");

			dbAdapter.Fill(dtJobAdvertisement);

			return dtJobAdvertisement;
		}

		public void DeleteJobAdvertisement(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom = new SqlCommand("usp_DeleteJobAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", id);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

		public void UpdateJobAdvertisement(JobAdvertisement objJobAdvertisement)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom = new SqlCommand("usp_UpdateJobAdvertisement", dbConn);
			dbCom.CommandType = CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId", objJobAdvertisement.Id);
			dbCom.Parameters.AddWithValue("@p_strDescription", objJobAdvertisement.Description);
			dbCom.Parameters.AddWithValue("@p_dtStartDate", objJobAdvertisement.StartDate);
			dbCom.Parameters.AddWithValue("@p_dtFinalDate", objJobAdvertisement.FinalDate);
			dbCom.Parameters.AddWithValue("@p_strRemarks", objJobAdvertisement.Remarks);
			dbCom.Parameters.AddWithValue("@p_bIsActive", objJobAdvertisement.IsActive);
			dbCom.Parameters.AddWithValue("@p_bIsDeleted", objJobAdvertisement.IsDeleted);
            dbCom.Parameters.AddWithValue("@p_bIsSICVD", objJobAdvertisement.IsSICVD);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy", objJobAdvertisement.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objJobAdvertisement.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objJobAdvertisement.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objJobAdvertisement.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strTerminal", objJobAdvertisement.Terminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objJobAdvertisement.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strTerminalIP", objJobAdvertisement.TerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objJobAdvertisement.UpdatedTerminalIP);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}



		public void UpdateJobAdvertisement(JobAdvertisement objJobAdvertisement, Telerik.WinControls.UI.RadGridView RGW)
		{
			var option = new TransactionOptions();
			var scope = new TransactionScope(TransactionScopeOption.Required, option);
			try
			{
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
				SqlCommand dbCom = new SqlCommand("usp_UpdateJobAdvertisement", dbConn);
			    dbCom.CommandType = CommandType.StoredProcedure;


			    /*Input Parameters*/
			    dbCom.Parameters.AddWithValue("@p_nId", objJobAdvertisement.Id);
			    dbCom.Parameters.AddWithValue("@p_strDescription", objJobAdvertisement.Description);
			    dbCom.Parameters.AddWithValue("@p_dtStartDate", objJobAdvertisement.StartDate);
			    dbCom.Parameters.AddWithValue("@p_dtFinalDate", objJobAdvertisement.FinalDate);
			    dbCom.Parameters.AddWithValue("@p_strRemarks", objJobAdvertisement.Remarks);
			    dbCom.Parameters.AddWithValue("@p_bIsActive", objJobAdvertisement.IsActive);
			    dbCom.Parameters.AddWithValue("@p_bIsDeleted", objJobAdvertisement.IsDeleted);
                dbCom.Parameters.AddWithValue("@p_bIsSICVD", objJobAdvertisement.IsSICVD);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objJobAdvertisement.CreatedBy);
			    dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objJobAdvertisement.CreatedOn);
			    dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objJobAdvertisement.UpdatedBy);
			    dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objJobAdvertisement.UpdatedOn);
			    dbCom.Parameters.AddWithValue("@p_strTerminal", objJobAdvertisement.Terminal);
			    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objJobAdvertisement.UpdatedTerminal);
			    dbCom.Parameters.AddWithValue("@p_strTerminalIP", objJobAdvertisement.TerminalIP);
			    dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objJobAdvertisement.UpdatedTerminalIP);

			    dbConn.Open();
			    dbCom.ExecuteNonQuery();
			    dbConn.Close();

				    #region Code For Detail
				    PositionAgainstAdvertisement objPosition = new PositionAgainstAdvertisement();
				    PositionAgainstAdvertisementDB objPositionDB = new PositionAgainstAdvertisementDB();
				    foreach (Telerik.WinControls.UI.GridViewRowInfo row in RGW.Rows)
				    {
					    bool isSelected = Convert.ToBoolean(row.Cells["dgvSelect"].Value);
					    if (isSelected)
					    {
						    objPosition.IsActive = true;
						    objPosition.CreatedBy = objJobAdvertisement.CreatedBy;
						    objPosition.ApplyPositionID = Convert.ToInt32(row.Cells["dgvID"].Value);
						    objPosition.AdvertisementID = Convert.ToInt32(objJobAdvertisement.Id);
						    objPosition.UpdatedOn = Convert.ToDateTime("1900-01-01 00:00:00");


						    
						    objPositionDB.InsertPositionAgainstAdvertisement(objPosition);


					    }
				    }
				    #endregion

				    scope.Complete();


			}
			catch
		    {
		    
		    }
			finally
			{
				scope.Dispose();
			}
        }
		#endregion


	}
}
