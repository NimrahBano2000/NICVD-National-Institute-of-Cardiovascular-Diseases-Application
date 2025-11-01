using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;

namespace HRMS
{
    public class LoanDB
    {
             SqlConnection dbConn = Connection.HMSConnection;
			#region  Methods 

		public bool InsertLoan(Loan objLoan, DataTable dt)
		{
			var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

			try
			{
				if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
       
				SqlCommand dbCom=new SqlCommand("usp_InsertLoan", dbConn);
				dbCom.CommandType=CommandType.StoredProcedure;


				/*Input Parameters*/
				dbCom.Parameters.Add("@p_strLoanName",objLoan.LoanName);
				dbCom.Parameters.Add("@p_dtLoanDate",objLoan.LoanDate);
				dbCom.Parameters.Add("@p_nEmpId",objLoan.EmployeeID);
				dbCom.Parameters.Add("@p_nAmount",objLoan.Amount);
				dbCom.Parameters.Add("@p_byInstallment",objLoan.Installment);
				dbCom.Parameters.Add("@p_nBalance",objLoan.Balance);
				dbCom.Parameters.Add("@p_strRemarks",objLoan.Remarks);
				dbCom.Parameters.Add("@p_nSessionID_Create",objLoan.SessionID_Create);
				dbCom.Parameters.Add("@p_dtCreatedOn",objLoan.CreatedOn);


				/*Output Parameters*/
				SqlParameter pLoanId = new SqlParameter();
				pLoanId.ParameterName = "@p_nLoanId";
				pLoanId.SqlDbType = SqlDbType.Int;
				pLoanId.Direction = ParameterDirection.Output;
				dbCom.Parameters.Add(pLoanId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
				objLoan.LoanId = Int32.Parse(pLoanId.Value.ToString());

				#region Code For Inserting Loan repayment schedule
				LoanDetail loanDetail = new LoanDetail();
				LoanDetailDB loanDetailDB = new LoanDetailDB();
				loanDetail.LoanId = objLoan.LoanId;

				foreach (DataRow row in dt.Rows)
                {
					
					loanDetail.Amount = Convert.ToDecimal(row[1]);
                    loanDetail.Month = Convert.ToInt32(row[2]);
					loanDetail.Year=  Convert.ToInt32(row[3]);
                    loanDetail.IsDeducted = Convert.ToBoolean(row[4]);
                                        
					loanDetailDB.InsertLoanDetail(loanDetail);
				}

                #endregion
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

		public Loan GetLoan(Int32 loanId)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
       
			SqlCommand dbCom=new SqlCommand("usp_GetLoan", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nLoanId",loanId);

 /*Output Parameters*/
			SqlParameter pLoanName=new SqlParameter();
			pLoanName.ParameterName="@p_strLoanName";
			pLoanName.SqlDbType = SqlDbType.VarChar;
			pLoanName.Size = 50;
			pLoanName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLoanName);

			SqlParameter pLoanDate=new SqlParameter();
			pLoanDate.ParameterName="@p_dtLoanDate";
			pLoanDate.SqlDbType = SqlDbType.DateTime;
			pLoanDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pLoanDate);

			SqlParameter pEmpId=new SqlParameter();
			pEmpId.ParameterName="@p_nEmpId";
			pEmpId.SqlDbType = SqlDbType.Int;
			pEmpId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmpId);

			SqlParameter pAmount=new SqlParameter();
			pAmount.ParameterName="@p_nAmount";
			pAmount.SqlDbType = SqlDbType.Int;
			pAmount.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pAmount);

			SqlParameter pInstallment=new SqlParameter();
			pInstallment.ParameterName="@p_byInstallment";
			pInstallment.SqlDbType = SqlDbType.TinyInt;
			pInstallment.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInstallment);

			SqlParameter pBalance=new SqlParameter();
			pBalance.ParameterName="@p_nBalance";
			pBalance.SqlDbType = SqlDbType.Int;
			pBalance.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBalance);

			SqlParameter pRemarks=new SqlParameter();
			pRemarks.ParameterName="@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 200;
			pRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			//SqlParameter pSessionID_Create=new SqlParameter();
			//pSessionID_Create.ParameterName="@p_nSessionID_Create";
			//pSessionID_Create.SqlDbType = SqlDbType.Int;
			//pSessionID_Create.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pSessionID_Create);

			//SqlParameter pCreatedOn=new SqlParameter();
			//pCreatedOn.ParameterName="@p_dtCreatedOn";
			//pCreatedOn.SqlDbType = SqlDbType.DateTime;
			//pCreatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedOn);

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

			Loan objLoan = new Loan();

			objLoan.LoanName = pLoanName.Value.ToString();
			objLoan.LoanDate = DateTime.Parse(pLoanDate.Value.ToString());
			objLoan.EmployeeID = Int32.Parse(pEmpId.Value.ToString());
			objLoan.Amount = Int32.Parse(pAmount.Value.ToString());
			objLoan.Installment = Byte.Parse(pInstallment.Value.ToString());
			objLoan.Balance = Int32.Parse(pBalance.Value.ToString());
			objLoan.Remarks = pRemarks.Value.ToString();
			//objLoan.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
			//objLoan.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objLoan.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
			//objLoan.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			objLoan.LoanId = loanId;

			return objLoan;
		}

		public DataTable GetAllLoan(object loanId=null, object loanName = null, object loanDate = null, object empId = null, object amount=null, object installment=null, object balance=null, object remarks = null)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
       
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLoan", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(loanId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLoanId",loanId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nLoanId",System.DBNull.Value);
			}
			if(loanName!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLoanName",loanName);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strLoanName",System.DBNull.Value);
			}
			if(loanDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtLoanDate",loanDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtLoanDate",System.DBNull.Value);
			}
			if(empId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmpId",empId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmpId",System.DBNull.Value);
			}
			if(amount!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAmount",amount);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nAmount",System.DBNull.Value);
			}
			if(installment!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byInstallment",installment);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_byInstallment",System.DBNull.Value);
			}
			if(balance!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBalance",balance);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBalance",System.DBNull.Value);
			}
			if(remarks!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strRemarks",remarks);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_strRemarks",System.DBNull.Value);
			}
			

			DataTable dtLoan=new DataTable("Loan");

			dbAdapter.Fill(dtLoan);

			return dtLoan;
		}

			public DataTable GetAllowedPFDetails(object empId)
		{
			if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
       
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllowedPFDetails", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			dbAdapter.SelectCommand.Parameters.Add("@p_nEmpId",empId);
			

			DataTable dtLoan=new DataTable("Loan");

			dbAdapter.Fill(dtLoan);

			return dtLoan;
		}


	//	public void DeleteLoan(Int32 loanId)
	//	{
	//		if (Connection.HMSConnection.State == ConnectionState.Open)
 //               Connection.HMSConnection.Close();
       
	//		SqlCommand dbCom=new SqlCommand("usp_DeleteLoan", dbConn);
	//		dbCom.CommandType=CommandType.StoredProcedure;


 ///*Input Parameters*/
	//		dbCom.Parameters.Add("@p_nLoanId",loanId);

	//			dbConn.Open();
	//			dbCom.ExecuteNonQuery();
	//			dbConn.Close();
	//	}

		public bool UpdateLoan(Loan objLoan, DataTable dt)
		{
			var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

			try
			{
				if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
       
			SqlCommand dbCom=new SqlCommand("usp_UpdateLoan", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


			/*Input Parameters*/
			dbCom.Parameters.Add("@p_nLoanId",objLoan.LoanId);
			//dbCom.Parameters.Add("@p_strLoanName",objLoan.LoanName);
			//dbCom.Parameters.Add("@p_dtLoanDate",objLoan.LoanDate);
			//dbCom.Parameters.Add("@p_nEmpId",objLoan.EmployeeID);
			dbCom.Parameters.Add("@p_nAmount",objLoan.Amount);
			dbCom.Parameters.Add("@p_byInstallment",objLoan.Installment);
			dbCom.Parameters.Add("@p_nBalance",objLoan.Balance);
			dbCom.Parameters.Add("@p_strRemarks",objLoan.Remarks);
			dbCom.Parameters.Add("@p_nSessionID_Update",objLoan.SessionID_Update);
			dbCom.Parameters.Add("@p_dtUpdatedOn",objLoan.UpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
				
				#region Code For Inserting Loan repayment shedule
				LoanDetail loanDetail = new LoanDetail();
				LoanDetailDB loanDetailDB = new LoanDetailDB();
				loanDetail.LoanId = objLoan.LoanId;

				foreach (DataRow row in dt.Rows)
                {
                    if (Convert.ToBoolean(row[4]) == true)
                        continue;

                    if (row[0].ToString() != "")
                    {
                        loanDetail.ID = Convert.ToInt32(row[0]);
                    }
                    else
                    {
                        loanDetail.ID = 0;
                    }

                    loanDetail.Amount = Convert.ToDecimal(row[1]);
                    loanDetail.Month = Convert.ToInt32(row[2]);
					loanDetail.Year=  Convert.ToInt32(row[3]);
                    loanDetail.IsDeducted = Convert.ToBoolean(row[4]);

                    if (loanDetail.ID == default(int))
                    {
                         loanDetailDB.InsertLoanDetail(loanDetail);
                    }
                    else
                    {
                        loanDetailDB.UpdateLoanDetail(loanDetail);
                    }
					
				}

                #endregion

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

	#endregion 

    }
}
