/***************************************************************************************
'*
'*      Class Name         :    SearchSetupDB
'*      Class Description  :    Provides the Entity Level Functionality of table LovDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/13/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class SearchSetupDB
	{
	#region  Attributes 

        
        DataTable dt;

	#endregion 

	#region  Constructors 

        public SearchSetupDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

        public Int32 InsertLov(SearchSetup objLov)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertLov", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strTagName", objLov.TagName);
            dbCom.Parameters.AddWithValue("@p_strTitle", objLov.Title);
            dbCom.Parameters.AddWithValue("@p_strSelectStatement", objLov.SelectStatement);
            dbCom.Parameters.AddWithValue("@p_strFilterCondition", objLov.FilterCondition);
            dbCom.Parameters.AddWithValue("@p_strGroupBy", objLov.GroupBy);
            dbCom.Parameters.AddWithValue("@p_strOrderBy", objLov.OrderBy);
            dbCom.Parameters.AddWithValue("@p_strReturnColumn", objLov.ReturnColumn);
            dbCom.Parameters.AddWithValue("@p_strGridProperty", objLov.GridProperty);
            dbCom.Parameters.AddWithValue("@p_strGridMethod", objLov.GridMethod);
            dbCom.Parameters.AddWithValue("@p_strRemarks", objLov.Remarks);
            dbCom.Parameters.AddWithValue("@p_bDeleted", objLov.Deleted);
            dbCom.Parameters.AddWithValue("@p_strInsertedBy", objLov.InsertedBy);
            dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objLov.InsertedOn);
            dbCom.Parameters.AddWithValue("@p_strEditedBy", DBNull.Value);
            dbCom.Parameters.AddWithValue("@p_dtEditedOn", DBNull.Value);

            /*Output Parameters*/
            SqlParameter pLovID = new SqlParameter();
            pLovID.ParameterName = "@p_nLovID";
            pLovID.SqlDbType = SqlDbType.Int;
            pLovID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pLovID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            return Int32.Parse(pLovID.Value.ToString());
        }


        public SearchSetup GetLov(Int32 lovID)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetLov", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nLovID", lovID);

            /*Output Parameters*/
            SqlParameter pTagName = new SqlParameter();
            pTagName.ParameterName = "@p_strTagName";
            pTagName.SqlDbType = SqlDbType.VarChar;
            pTagName.Size = 50;
            pTagName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTagName);

            SqlParameter pTitle = new SqlParameter();
            pTitle.ParameterName = "@p_strTitle";
            pTitle.SqlDbType = SqlDbType.VarChar;
            pTitle.Size = 50;
            pTitle.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTitle);

            SqlParameter pSelectStatement = new SqlParameter();
            pSelectStatement.ParameterName = "@p_strSelectStatement";
            pSelectStatement.SqlDbType = SqlDbType.VarChar;
            pSelectStatement.Size = 5000;
            pSelectStatement.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSelectStatement);

            SqlParameter pFilterCondition = new SqlParameter();
            pFilterCondition.ParameterName = "@p_strFilterCondition";
            pFilterCondition.SqlDbType = SqlDbType.VarChar;
            pFilterCondition.Size = 100;
            pFilterCondition.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pFilterCondition);

            SqlParameter pGroupBy = new SqlParameter();
            pGroupBy.ParameterName = "@p_strGroupBy";
            pGroupBy.SqlDbType = SqlDbType.VarChar;
            pGroupBy.Size = 100;
            pGroupBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGroupBy);

            SqlParameter pOrderBy = new SqlParameter();
            pOrderBy.ParameterName = "@p_strOrderBy";
            pOrderBy.SqlDbType = SqlDbType.VarChar;
            pOrderBy.Size = 100;
            pOrderBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pOrderBy);

            SqlParameter pReturnColumn = new SqlParameter();
            pReturnColumn.ParameterName = "@p_strReturnColumn";
            pReturnColumn.SqlDbType = SqlDbType.VarChar;
            pReturnColumn.Size = 50;
            pReturnColumn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReturnColumn);

            SqlParameter pGridProperty = new SqlParameter();
            pGridProperty.ParameterName = "@p_strGridProperty";
            pGridProperty.SqlDbType = SqlDbType.VarChar;
            pGridProperty.Size = 50;
            pGridProperty.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGridProperty);

            SqlParameter pGridMethod = new SqlParameter();
            pGridMethod.ParameterName = "@p_strGridMethod";
            pGridMethod.SqlDbType = SqlDbType.VarChar;
            pGridMethod.Size = 50;
            pGridMethod.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGridMethod);

            SqlParameter pRemarks = new SqlParameter();
            pRemarks.ParameterName = "@p_strRemarks";
            pRemarks.SqlDbType = SqlDbType.VarChar;
            pRemarks.Size = 500;
            pRemarks.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRemarks);

            SqlParameter pDeleted = new SqlParameter();
            pDeleted.ParameterName = "@p_bDeleted";
            pDeleted.SqlDbType = SqlDbType.Bit;
            pDeleted.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDeleted);

            SqlParameter pInsertedBy = new SqlParameter();
            pInsertedBy.ParameterName = "@p_strInsertedBy";
            pInsertedBy.SqlDbType = SqlDbType.VarChar;
            pInsertedBy.Size = 50;
            pInsertedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedBy);

            SqlParameter pInsertedOn = new SqlParameter();
            pInsertedOn.ParameterName = "@p_dtInsertedOn";
            pInsertedOn.SqlDbType = SqlDbType.DateTime;
            pInsertedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInsertedOn);

            SqlParameter pEditedBy = new SqlParameter();
            pEditedBy.ParameterName = "@p_strEditedBy";
            pEditedBy.SqlDbType = SqlDbType.VarChar;
            pEditedBy.Size = 50;
            pEditedBy.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEditedBy);

            SqlParameter pEditedOn = new SqlParameter();
            pEditedOn.ParameterName = "@p_dtEditedOn";
            pEditedOn.SqlDbType = SqlDbType.DateTime;
            pEditedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEditedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            SearchSetup objLov = new SearchSetup();

            objLov.TagName = pTagName.Value.ToString();
            objLov.Title = pTitle.Value.ToString();
            objLov.SelectStatement = pSelectStatement.Value.ToString();
            objLov.FilterCondition = pFilterCondition.Value.ToString();
            objLov.GroupBy = pGroupBy.Value.ToString();
            objLov.OrderBy = pOrderBy.Value.ToString();
            objLov.ReturnColumn = pReturnColumn.Value.ToString();
            objLov.GridProperty = pGridProperty.Value.ToString();
            objLov.GridMethod = pGridMethod.Value.ToString();
            objLov.Remarks = pRemarks.Value.ToString();

            if (pDeleted.Value != DBNull.Value)
            objLov.Deleted = Boolean.Parse(pDeleted.Value.ToString());
            objLov.InsertedBy = pInsertedBy.Value.ToString();

            if (pInsertedOn.Value != DBNull.Value)
            objLov.InsertedOn = DateTime.Parse(pInsertedOn.Value.ToString());
            objLov.EditedBy = pEditedBy.Value.ToString();

            if (pEditedOn.Value != DBNull.Value)
            objLov.EditedOn = DateTime.Parse(pEditedOn.Value.ToString());
            objLov.LovID = lovID;

            return objLov;
        }


        public DataTable GetAllSearchSetup(object lovID, object tagName, object title, object selectStatement, object filterCondition, object groupBy, object orderBy, object returnColumn, object gridProperty, object gridMethod, object remarks, object deleted, object insertedBy, object insertedOn, object editedBy, object editedOn)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLov", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(lovID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLovID",lovID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLovID",System.DBNull.Value);
			}
			if(tagName!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTagName",tagName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTagName",System.DBNull.Value);
			}
			if(title!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTitle",title);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strTitle",System.DBNull.Value);
			}
			if(selectStatement!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strSelectStatement",selectStatement);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strSelectStatement",System.DBNull.Value);
			}
			if(filterCondition!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFilterCondition",filterCondition);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFilterCondition",System.DBNull.Value);
			}
			if(groupBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGroupBy",groupBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGroupBy",System.DBNull.Value);
			}
			if(orderBy!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strOrderBy",orderBy);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strOrderBy",System.DBNull.Value);
			}
			if(returnColumn!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReturnColumn",returnColumn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strReturnColumn",System.DBNull.Value);
			}
			if(gridProperty!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGridProperty",gridProperty);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGridProperty",System.DBNull.Value);
			}
			if(gridMethod!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGridMethod",gridMethod);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGridMethod",System.DBNull.Value);
			}
			if(remarks!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRemarks",remarks);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strRemarks",System.DBNull.Value);
			}
			if(deleted!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",deleted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bDeleted",System.DBNull.Value);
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

			DataTable dtLov=new DataTable("Lov");

			dbAdapter.Fill(dtLov);

			return dtLov;
		}

        public void DeleteLov(int LovID)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteLov", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            dbCom.Parameters.AddWithValue("@p_nLovID", LovID);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

        public void UpdateLov(SearchSetup objLov)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateLov", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLovID",objLov.LovID);
			dbCom.Parameters.AddWithValue("@p_strTagName",objLov.TagName);
			dbCom.Parameters.AddWithValue("@p_strTitle",objLov.Title);
			dbCom.Parameters.AddWithValue("@p_strSelectStatement",objLov.SelectStatement);
			dbCom.Parameters.AddWithValue("@p_strFilterCondition",objLov.FilterCondition);
			dbCom.Parameters.AddWithValue("@p_strGroupBy",objLov.GroupBy);
			dbCom.Parameters.AddWithValue("@p_strOrderBy",objLov.OrderBy);
			dbCom.Parameters.AddWithValue("@p_strReturnColumn",objLov.ReturnColumn);
			dbCom.Parameters.AddWithValue("@p_strGridProperty",objLov.GridProperty);
			dbCom.Parameters.AddWithValue("@p_strGridMethod",objLov.GridMethod);
			dbCom.Parameters.AddWithValue("@p_strRemarks",objLov.Remarks);
			dbCom.Parameters.AddWithValue("@p_bDeleted",objLov.Deleted);
			dbCom.Parameters.AddWithValue("@p_strInsertedBy",objLov.InsertedBy);
			dbCom.Parameters.AddWithValue("@p_dtInsertedOn",objLov.InsertedOn);
			dbCom.Parameters.AddWithValue("@p_strEditedBy",objLov.EditedBy);
			dbCom.Parameters.AddWithValue("@p_dtEditedOn",objLov.EditedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    #region UserDefinedMethods
        private static DataTable runQuery(string strCommand, SqlConnection dbConn)
        {
            SqlDataAdapter dbAdapter = new SqlDataAdapter(strCommand, dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.Text;
            DataTable dtLov = new DataTable("Lov");
            dbAdapter.Fill(dtLov);
            return dtLov;
        }
        public DataTable FetchingRecords(string strCommand)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            return runQuery(strCommand, dbConn);
            
        }
        public DataTable FetchingRecordsFromDialysis(string strCommand)
        {
            SqlConnection dbConn = Connection.HMSConnection;
            return runQuery(strCommand, dbConn);
            
        }
        public DataTable FetchingRecordsFromDIS(string strCommand)
        {
            SqlConnection dbConn = Connection.HMSConnection;
            return runQuery(strCommand, dbConn);
        }
        public DataTable FetchingRecordsFromCafeteria(string strCommand)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            return runQuery(strCommand, dbConn);
            
        }
        public DataTable FetchingRecords(string strCommand,DataTable dt)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter(strCommand, dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.Text;
            //DataTable dtLov = new DataTable("Lov");
            dbAdapter.Fill(dt);
            return dt;
        }
        public DataTable GetRecords(object TagID)
        {
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetLOVRecords", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (TagID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@TagID", TagID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@TagID", System.DBNull.Value);
            }



            DataTable dtRecords = new DataTable("GetRecords");

            dbAdapter.Fill(dtRecords);

            return dtRecords;
        }
    #endregion


    }
}