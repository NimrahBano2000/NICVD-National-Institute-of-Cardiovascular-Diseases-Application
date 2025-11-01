using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace Payroll
{
    public class PayrollRegisterDB
    {
        SqlConnection dbConn = Connection.HMSConnection;


        #region  Methods 


        public void InsertHRPayrollSalaryRegister(PayrollRegister objPayroll_Register)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();

                using (SqlConnection conn = Connection.HMSConnection)
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("InsertHRPayrollSalaryRegister", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add parameters
                        cmd.Parameters.AddWithValue("@RecDate", objPayroll_Register.RecDate);
                        cmd.Parameters.AddWithValue("@StartDate", objPayroll_Register.StartDate);
                        cmd.Parameters.AddWithValue("@EndDate", objPayroll_Register.EndDate);
                        cmd.Parameters.AddWithValue("@WorkingDays", objPayroll_Register.WorkingDays);
                        cmd.Parameters.AddWithValue("@EmpCount", objPayroll_Register.EmpCount);
                        cmd.Parameters.AddWithValue("@RecName", objPayroll_Register.RecName);
                        cmd.Parameters.AddWithValue("@Remarks", objPayroll_Register.Remarks);
                        cmd.Parameters.AddWithValue("@OrganizationId", objPayroll_Register.OrganistaionId);
                        cmd.Parameters.AddWithValue("@CreatedOn", objPayroll_Register.CreatedOn);

                        // Execute the stored procedure
                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }

                MessageBox.Show("Payroll period added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        public void InsertPayroll_BasicSalary(PayrollRegister objPayroll_Register)
        {
            //           if (Connection.HMSConnection.State == ConnectionState.Open)
            //               Connection.HMSConnection.Close();
            //		SqlCommand dbCom=new SqlCommand("hrsp_InsertPayroll_BasicSalary", dbConn);
            //		dbCom.CommandType=CommandType.StoredProcedure;


            ///*Input Parameters*/
            //		dbCom.Parameters.AddWithValue("@p_nid",objPayroll_Register.Id);
            //		dbCom.Parameters.AddWithValue("@p_nYear",objPayroll_Register.RecYear);
            //		dbCom.Parameters.AddWithValue("@p_nMonth",objPayroll_Register.RecMonth);
            //		dbCom.Parameters.AddWithValue("@p_nOrganisationId",objPayroll_Register.OrganistaionId);
            //		dbCom.Parameters.AddWithValue("@p_bCompleted",objPayroll_Register.IsCompleted);
            //		dbCom.Parameters.AddWithValue("@p_bApproved",objPayroll_Register.IsApproved);
            //		dbCom.Parameters.AddWithValue("@p_nSessionID_Created",objPayroll_Register.SessionID_Created);
            //		dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objPayroll_Register.CreatedOn);


            //			dbConn.Open();
            //			dbCom.ExecuteNonQuery();
            //			dbConn.Close();
        }

        public BasicSalary GetPayroll_BasicSalary()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_GetPayroll_BasicSalary", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;



            ///*Output Parameters*/
            //SqlParameter pid = new SqlParameter();
            //pid.ParameterName = "@p_nid";
            //pid.SqlDbType = SqlDbType.Int;
            //pid.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pid);

            //SqlParameter pYear = new SqlParameter();
            //pYear.ParameterName = "@p_nYear";
            //pYear.SqlDbType = SqlDbType.Int;
            //pYear.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pYear);

            //SqlParameter pBasicSalary = new SqlParameter();
            //pBasicSalary.ParameterName = "@p_nBasicSalary";
            //pBasicSalary.SqlDbType = SqlDbType.Int;
            //pBasicSalary.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pBasicSalary);

            //SqlParameter pEffectedDate = new SqlParameter();
            //pEffectedDate.ParameterName = "@p_dtEffectedDate";
            //pEffectedDate.SqlDbType = SqlDbType.DateTime;
            //pEffectedDate.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pEffectedDate);

            //SqlParameter pExpiryDate = new SqlParameter();
            //pExpiryDate.ParameterName = "@p_dtExpiryDate";
            //pExpiryDate.SqlDbType = SqlDbType.DateTime;
            //pExpiryDate.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pExpiryDate);

            //SqlParameter pSessionID_Created = new SqlParameter();
            //pSessionID_Created.ParameterName = "@p_nSessionID_Created";
            //pSessionID_Created.SqlDbType = SqlDbType.Int;
            //pSessionID_Created.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pSessionID_Created);

            //SqlParameter pCreatedOn = new SqlParameter();
            //pCreatedOn.ParameterName = "@p_dtCreatedOn";
            //pCreatedOn.SqlDbType = SqlDbType.DateTime;
            //pCreatedOn.Direction = ParameterDirection.Output;
            //dbCom.Parameters.Add(pCreatedOn);

            //// SqlParameter pSessionID_Updated=new SqlParameter();
            //// pSessionID_Updated.ParameterName="@p_nSessionID_Updated";
            //// pSessionID_Updated.SqlDbType = SqlDbType.Int;
            //// pSessionID_Updated.Direction=ParameterDirection.Output;
            //// dbCom.Parameters.Add(pSessionID_Updated);
            ////
            //// SqlParameter pUpdatedOn=new SqlParameter();
            //// pUpdatedOn.ParameterName="@p_dtUpdatedOn";
            //// pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            //// pUpdatedOn.Direction=ParameterDirection.Output;
            //// dbCom.Parameters.Add(pUpdatedOn);

            //dbConn.Open();
            //dbCom.ExecuteNonQuery();
            //dbConn.Close();

            //BasicSalary objPayroll_Register = new BasicSalary();

            //objPayroll_Register.Id = Int32.Parse(pid.Value.ToString());
            //objPayroll_Register.EmployeeId = Int32.Parse(pEmployeeID.Value.ToString());
            //objPayroll_Register.BaseSalary = Int32.Parse(pBasicSalary.Value.ToString());
            //objPayroll_Register.EffectedDate = DateTime.Parse(pEffectedDate.Value.ToString());
            //objPayroll_Register.ExpiryDate = DateTime.Parse(pExpiryDate.Value.ToString());
            //objPayroll_Register.SessionID_Created = Int32.Parse(pSessionID_Created.Value.ToString());
            //objPayroll_Register.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            //// objPayroll_Register.SessionID_Updated = Int32.Parse(pSessionID_Updated.Value.ToString());
            //// objPayroll_Register.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());

            //return objPayroll_Register;
            return null;
        }

        public DataTable GetAllPayroll_Register(int? id = null,
            int? year = null,
            int? month = null,
            int? organisationId = null,
            bool? isCompleted = null,
            bool? isApproved = null,
            object sessionID_Created = null,
            object createdOn = null,
            object sessionID_Updated = null,
            object updatedOn = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("hrsp_GetAllPayroll", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid", System.DBNull.Value);
            }
            if (year != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nYear", year);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nYear", System.DBNull.Value);
            }
            if (month != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nMonth", month);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nMonth", System.DBNull.Value);
            }
            if (organisationId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nOrganisationId", organisationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nOrganisationId", System.DBNull.Value);
            }
            if (isCompleted != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bCompleted", isCompleted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bCompleted", System.DBNull.Value);
            }
            if (isApproved != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bApproved", isApproved);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bApproved", System.DBNull.Value);
            }
            if (sessionID_Created != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Created", sessionID_Created);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Created", System.DBNull.Value);
            }
            if (createdOn != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn", createdOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtCreatedOn", System.DBNull.Value);
            }
            if (sessionID_Updated != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Updated", sessionID_Updated);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nSessionID_Updated", System.DBNull.Value);
            }
            if (updatedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn", updatedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_dtUpdatedOn", System.DBNull.Value);
            }

            DataTable dt = new DataTable("PayrollRegister");

            dbAdapter.Fill(dt);

            return dt;
        }

        public void DeletePayroll_BasicSalary()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_DeletePayroll_Register", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;



            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdatePayroll_BasicSalary(BasicSalary objPayroll_Register)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_UpdatePayroll_Register", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            ///*Input Parameters*/
            //dbCom.Parameters.AddWithValue("@p_nid", objPayroll_Register.Id);
            //dbCom.Parameters.AddWithValue("@p_nEmployeeID", objPayroll_Register.EmployeeId);
            //dbCom.Parameters.AddWithValue("@p_nBasicSalary", objPayroll_Register.BaseSalary);
            //dbCom.Parameters.AddWithValue("@p_dtEffectedDate", objPayroll_Register.EffectedDate);
            //dbCom.Parameters.AddWithValue("@p_nSessionID_Updated", objPayroll_Register.SessionID_Updated);
            //dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objPayroll_Register.UpdatedOn);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        #endregion

    }
}
