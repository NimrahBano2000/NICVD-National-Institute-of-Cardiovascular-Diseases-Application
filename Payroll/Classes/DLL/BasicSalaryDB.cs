using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Payroll
{
    public class BasicSalaryDB
    {
        SqlConnection dbConn = Connection.HMSConnection;
        

		#region  Methods 

		public void InsertPayroll_BasicSalary(BasicSalary objPayroll_BasicSalary)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_InsertPayroll_BasicSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",objPayroll_BasicSalary.Id);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objPayroll_BasicSalary.EmployeeId);
			dbCom.Parameters.AddWithValue("@p_nBasicSalary",objPayroll_BasicSalary.BaseSalary);
			dbCom.Parameters.AddWithValue("@p_dtEffectedDate",objPayroll_BasicSalary.EffectedDate);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Created",objPayroll_BasicSalary.SessionID_Created);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objPayroll_BasicSalary.CreatedOn);
		

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public BasicSalary GetPayroll_BasicSalary()
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_GetPayroll_BasicSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;



 /*Output Parameters*/
			SqlParameter pid=new SqlParameter();
			pid.ParameterName="@p_nid";
			pid.SqlDbType = SqlDbType.Int;
			pid.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pid);

			SqlParameter pEmployeeID=new SqlParameter();
			pEmployeeID.ParameterName="@p_nEmployeeID";
			pEmployeeID.SqlDbType = SqlDbType.Int;
			pEmployeeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmployeeID);

			SqlParameter pBasicSalary=new SqlParameter();
			pBasicSalary.ParameterName="@p_nBasicSalary";
			pBasicSalary.SqlDbType = SqlDbType.Int;
			pBasicSalary.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBasicSalary);

			SqlParameter pEffectedDate=new SqlParameter();
			pEffectedDate.ParameterName="@p_dtEffectedDate";
			pEffectedDate.SqlDbType = SqlDbType.DateTime;
			pEffectedDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEffectedDate);

			SqlParameter pExpiryDate=new SqlParameter();
			pExpiryDate.ParameterName="@p_dtExpiryDate";
			pExpiryDate.SqlDbType = SqlDbType.DateTime;
			pExpiryDate.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pExpiryDate);

			SqlParameter pSessionID_Created=new SqlParameter();
			pSessionID_Created.ParameterName="@p_nSessionID_Created";
			pSessionID_Created.SqlDbType = SqlDbType.Int;
			pSessionID_Created.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pSessionID_Created);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			// SqlParameter pSessionID_Updated=new SqlParameter();
			// pSessionID_Updated.ParameterName="@p_nSessionID_Updated";
			// pSessionID_Updated.SqlDbType = SqlDbType.Int;
			// pSessionID_Updated.Direction=ParameterDirection.Output;
			// dbCom.Parameters.Add(pSessionID_Updated);
			//
			// SqlParameter pUpdatedOn=new SqlParameter();
			// pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			// pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			// pUpdatedOn.Direction=ParameterDirection.Output;
			// dbCom.Parameters.Add(pUpdatedOn);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			BasicSalary objPayroll_BasicSalary = new BasicSalary();

			objPayroll_BasicSalary.Id = Int32.Parse(pid.Value.ToString());
			objPayroll_BasicSalary.EmployeeId = Int32.Parse(pEmployeeID.Value.ToString());
			objPayroll_BasicSalary.BaseSalary = Int32.Parse(pBasicSalary.Value.ToString());
			objPayroll_BasicSalary.EffectedDate = DateTime.Parse(pEffectedDate.Value.ToString());
			objPayroll_BasicSalary.ExpiryDate = DateTime.Parse(pExpiryDate.Value.ToString());
			objPayroll_BasicSalary.SessionID_Created = Int32.Parse(pSessionID_Created.Value.ToString());
			objPayroll_BasicSalary.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			// objPayroll_BasicSalary.SessionID_Updated = Int32.Parse(pSessionID_Updated.Value.ToString());
			// objPayroll_BasicSalary.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());

			return objPayroll_BasicSalary;
		}

		public DataTable GetAllPayroll_BasicSalary(object id=null,
            object employeeID=null,
            object basicSalary=null,
            object effectedDate=null,
            object expiryDate=null,
            object sessionID_Created=null,
            object createdOn=null,
            object sessionID_Updated=null,
            object updatedOn=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPayroll_BasicSalary", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
			}
			if(employeeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",employeeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nEmployeeID",System.DBNull.Value);
			}
			if(basicSalary!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBasicSalary",basicSalary);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nBasicSalary",System.DBNull.Value);
			}
			if(effectedDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtEffectedDate",effectedDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtEffectedDate",System.DBNull.Value);
			}
			if(expiryDate!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate",expiryDate);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtExpiryDate",System.DBNull.Value);
			}
			if(sessionID_Created!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Created",sessionID_Created);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Created",System.DBNull.Value);
			}
			if(createdOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",createdOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn",System.DBNull.Value);
			}
			if(sessionID_Updated!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Updated",sessionID_Updated);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Updated",System.DBNull.Value);
			}
			if(updatedOn!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",updatedOn);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn",System.DBNull.Value);
			}

			DataTable dtPayroll_BasicSalary=new DataTable("Payroll_BasicSalary");

			dbAdapter.Fill(dtPayroll_BasicSalary);

			return dtPayroll_BasicSalary;
		}

		public void DeletePayroll_BasicSalary()
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_DeletePayroll_BasicSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;



				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdatePayroll_BasicSalary(BasicSalary objPayroll_BasicSalary)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_UpdatePayroll_BasicSalary", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nid",objPayroll_BasicSalary.Id);
			dbCom.Parameters.AddWithValue("@p_nEmployeeID",objPayroll_BasicSalary.EmployeeId);
			dbCom.Parameters.AddWithValue("@p_nBasicSalary",objPayroll_BasicSalary.BaseSalary);
			dbCom.Parameters.AddWithValue("@p_dtEffectedDate",objPayroll_BasicSalary.EffectedDate);
			dbCom.Parameters.AddWithValue("@p_nSessionID_Updated",objPayroll_BasicSalary.SessionID_Updated);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objPayroll_BasicSalary.UpdatedOn);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
		}

	#endregion 

    }
}
