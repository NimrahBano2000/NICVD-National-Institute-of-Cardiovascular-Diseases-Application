/***************************************************************************************
'*
'*      Class Name         :    LovDetailDB
'*      Class Description  :    Provides the Entity Level Functionality of table LovDetailDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   11/13/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
	public class SearchSetupDetailDB
	{
	#region  Attributes 

		//

	#endregion 

	#region  Constructors 

        public SearchSetupDetailDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

        public void InsertLovDetail(SearchSetupDetail objLovDetail)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_InsertLovDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLovID",objLovDetail.LovID);
            dbCom.Parameters.AddWithValue("@p_nColumnOrder", objLovDetail.ColumnOrder);
            dbCom.Parameters.AddWithValue("@p_strHeaderCaption", objLovDetail.HeaderCaption);
            dbCom.Parameters.AddWithValue("@p_strFieldName", objLovDetail.FieldName);
            dbCom.Parameters.AddWithValue("@p_strColumnWidth", objLovDetail.ColumnWidth);
            dbCom.Parameters.AddWithValue("@p_strColumnAlignment", objLovDetail.ColumnAlignment);
            dbCom.Parameters.AddWithValue("@p_strColumnMask", objLovDetail.ColumnMask);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

        public SearchSetupDetail GetLovDetail(Int32 lovID)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetLovDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLovID",lovID);

 /*Output Parameters*/
			SqlParameter pColumnOrder=new SqlParameter();
			pColumnOrder.ParameterName="@p_nColumnOrder";
			pColumnOrder.SqlDbType = SqlDbType.Int;
			pColumnOrder.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pColumnOrder);

			SqlParameter pHeaderCaption=new SqlParameter();
			pHeaderCaption.ParameterName="@p_strHeaderCaption";
			pHeaderCaption.SqlDbType = SqlDbType.VarChar;
			pHeaderCaption.Size = 50;
			pHeaderCaption.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pHeaderCaption);

			SqlParameter pFieldName=new SqlParameter();
			pFieldName.ParameterName="@p_strFieldName";
			pFieldName.SqlDbType = SqlDbType.VarChar;
			pFieldName.Size = 50;
			pFieldName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pFieldName);

			SqlParameter pColumnWidth=new SqlParameter();
			pColumnWidth.ParameterName="@p_strColumnWidth";
			pColumnWidth.SqlDbType = SqlDbType.VarChar;
			pColumnWidth.Size = 50;
			pColumnWidth.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pColumnWidth);

			SqlParameter pColumnAlignment=new SqlParameter();
			pColumnAlignment.ParameterName="@p_strColumnAlignment";
			pColumnAlignment.SqlDbType = SqlDbType.VarChar;
			pColumnAlignment.Size = 50;
			pColumnAlignment.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pColumnAlignment);

			SqlParameter pColumnMask=new SqlParameter();
			pColumnMask.ParameterName="@p_strColumnMask";
			pColumnMask.SqlDbType = SqlDbType.VarChar;
			pColumnMask.Size = 50;
			pColumnMask.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pColumnMask);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

                SearchSetupDetail objLovDetail = new SearchSetupDetail();

			objLovDetail.ColumnOrder = Int32.Parse(pColumnOrder.Value.ToString());
			objLovDetail.HeaderCaption = pHeaderCaption.Value.ToString();
			objLovDetail.FieldName = pFieldName.Value.ToString();
			objLovDetail.ColumnWidth = pColumnWidth.Value.ToString();
			objLovDetail.ColumnAlignment = pColumnAlignment.Value.ToString();
			objLovDetail.ColumnMask = pColumnMask.Value.ToString();
            objLovDetail.LovID = lovID;

			return objLovDetail;
		}

		public DataTable GetAllLovDetail(object lovID, object columnOrder, object headerCaption, object fieldName, object columnWidth, object columnAlignment, object columnMask)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLovDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(lovID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLovID",lovID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nLovID",System.DBNull.Value);
			}
			if(columnOrder!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nColumnOrder",columnOrder);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nColumnOrder",System.DBNull.Value);
			}
			if(headerCaption!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strHeaderCaption",headerCaption);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strHeaderCaption",System.DBNull.Value);
			}
			if(fieldName!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFieldName",fieldName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strFieldName",System.DBNull.Value);
			}
			if(columnWidth!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnWidth",columnWidth);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnWidth",System.DBNull.Value);
			}
			if(columnAlignment!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnAlignment",columnAlignment);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnAlignment",System.DBNull.Value);
			}
			if(columnMask!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnMask",columnMask);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strColumnMask",System.DBNull.Value);
			}

			DataTable dtLovDetail=new DataTable("LovDetail");

			dbAdapter.Fill(dtLovDetail);

			return dtLovDetail;
		}

		public void DeleteLovDetail(Int32 lovID)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeleteLovDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLovID",lovID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

        public void UpdateLovDetail(SearchSetupDetail objLovDetail)
		{

            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdateLovDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nLovID",objLovDetail.LovID);
            dbCom.Parameters.AddWithValue("@p_nColumnOrder", objLovDetail.ColumnOrder);
            dbCom.Parameters.AddWithValue("@p_strHeaderCaption", objLovDetail.HeaderCaption);
            dbCom.Parameters.AddWithValue("@p_strFieldName", objLovDetail.FieldName);
            dbCom.Parameters.AddWithValue("@p_strColumnWidth", objLovDetail.ColumnWidth);
            dbCom.Parameters.AddWithValue("@p_strColumnAlignment", objLovDetail.ColumnAlignment);
            dbCom.Parameters.AddWithValue("@p_strColumnMask", objLovDetail.ColumnMask);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

	}
}