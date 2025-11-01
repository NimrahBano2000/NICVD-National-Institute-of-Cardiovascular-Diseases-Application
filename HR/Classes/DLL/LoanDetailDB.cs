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
    public class LoanDetailDB
    {
             SqlConnection dbConn = Connection.HMSConnection;
#region  Methods 

		public void InsertLoanDetail(LoanDetail objLoanDetail)
		{

			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertLoanDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nLoanId",objLoanDetail.LoanId);
			dbCom.Parameters.Add("@p_nAmount",objLoanDetail.Amount);
			dbCom.Parameters.Add("@p_bIsDeducted",objLoanDetail.IsDeducted);
			dbCom.Parameters.Add("@p_nYear",objLoanDetail.Year);
			dbCom.Parameters.Add("@p_byMonth",objLoanDetail.Month);
		

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

	//	public LoanDetail GetLoanDetail(Int32 id)
	//	{
	//		if (Connection.HMSConnection.State == ConnectionState.Open)
 //               Connection.HMSConnection.Close();
	//		SqlCommand dbCom=new SqlCommand("usp_GetLoanDetail", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nId",id);

 ///*Output Parameters*/
	//		SqlParameter pLoanId=new SqlParameter();
	//		pLoanId.ParameterName="@p_nLoanId";
	//		pLoanId.SqlDbType = SqlDbType.Int;
	//		pLoanId.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pLoanId);

	//		SqlParameter pAmount=new SqlParameter();
	//		pAmount.ParameterName="@p_nAmount";
	//		pAmount.SqlDbType = SqlDbType.Int;
	//		pAmount.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pAmount);

	//		SqlParameter pIsDeducted=new SqlParameter();
	//		pIsDeducted.ParameterName="@p_bIsDeducted";
	//		pIsDeducted.SqlDbType = SqlDbType.Bit;
	//		pIsDeducted.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pIsDeducted);

	//		SqlParameter pYear=new SqlParameter();
	//		pYear.ParameterName="@p_nYear";
	//		pYear.SqlDbType = SqlDbType.SmallInt;
	//		pYear.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pYear);

	//		SqlParameter pMonth=new SqlParameter();
	//		pMonth.ParameterName="@p_byMonth";
	//		pMonth.SqlDbType = SqlDbType.TinyInt;
	//		pMonth.Direction=ParameterDirection.Output;
	//		dbCom.Parameters.Add(pMonth);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();

	//		LoanDetail objLoanDetail = new LoanDetail();

	//		objLoanDetail.LoanId = Int32.Parse(pLoanId.Value.ToString());
	//		objLoanDetail.Amount = Int32.Parse(pAmount.Value.ToString());
	//		objLoanDetail.IsDeducted = Boolean.Parse(pIsDeducted.Value.ToString());
	//		objLoanDetail.Year = Int16.Parse(pYear.Value.ToString());
	//		objLoanDetail.Month = Byte.Parse(pMonth.Value.ToString());
	//		objLoanDetail.Id = id;

	//		return objLoanDetail;
	//	}

		public DataTable GetAllLoanDetail(object id=null, object loanId = null, object amount=null, object isDeducted = null, object year = null, object month = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLoanDetail", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
			if(loanId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLoanId",loanId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLoanId",System.DBNull.Value);
			}
			if(amount!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAmount",amount);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAmount",System.DBNull.Value);
			}
			if(isDeducted!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsDeducted",isDeducted);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_bIsDeducted",System.DBNull.Value);
			}
			if(year!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nYear",year);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nYear",System.DBNull.Value);
			}
			if(month!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byMonth",month);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byMonth",System.DBNull.Value);
			}

			DataTable dtLoanDetail=new DataTable("LoanDetail");

			dbAdapter.Fill(dtLoanDetail);

			return dtLoanDetail;
		}

		public void DeleteLoanDetail(Int32 id)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeleteLoanDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateLoanDetail(LoanDetail objLoanDetail)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdateLoanDetail", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objLoanDetail.ID);
			dbCom.Parameters.Add("@p_nLoanId",objLoanDetail.LoanId);
			dbCom.Parameters.Add("@p_nAmount",objLoanDetail.Amount);
			dbCom.Parameters.Add("@p_bIsDeducted",objLoanDetail.IsDeducted);
			dbCom.Parameters.Add("@p_nYear",objLoanDetail.Year);
			dbCom.Parameters.Add("@p_byMonth",objLoanDetail.Month);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 


    }
}
