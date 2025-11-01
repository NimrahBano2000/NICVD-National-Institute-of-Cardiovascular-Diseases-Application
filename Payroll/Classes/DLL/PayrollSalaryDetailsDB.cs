using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Windows.Forms;

namespace Payroll.Classes.DLL
{
    public class PayrollSalaryDetailsDB
    {
        public DataTable GetAllDesignationMaster(object designationID = null, object designation = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDesignationMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (designationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationID", designationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationID", System.DBNull.Value);
            }
            if (designation != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", designation);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }


            DataTable dtDesignationMaster = new DataTable("DesignationMaster");

            dbAdapter.Fill(dtDesignationMaster);

            return dtDesignationMaster;
        }

        public DataTable GetAllDepartments(object departmentID = null, object code = null, object departmentName = null, object isRevenue = null, object isActive = null, object branchID = null)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDepartment", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                if (departmentID != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentID", departmentID);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentID", DBNull.Value);
                }

                if (code != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strCode", code);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strCode", DBNull.Value);
                }

                if (departmentName != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strDepartmentName", departmentName);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_strDepartmentName", DBNull.Value);
                }

                if (isRevenue != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsRevenue", isRevenue);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsRevenue", DBNull.Value);
                }

                if (isActive != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", isActive);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", DBNull.Value);
                }

                if (branchID != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_byBranchID", branchID);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@p_byBranchID", DBNull.Value);
                }

                DataTable dtDepartment = new DataTable("Department");

                dbAdapter.Fill(dtDepartment);

                return dtDepartment;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return null;
            }
        }

        public DataTable GetAllMasterGrade(object id = null, object grade = null, object isActive = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllMasterGrade", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (id != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid", id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid", System.DBNull.Value);
            }

            if (grade != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Grade", grade);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Grade", System.DBNull.Value);
            }

            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive", System.DBNull.Value);
            }

            DataTable dtMasterGrade = new DataTable("MasterGrade");

            dbAdapter.Fill(dtMasterGrade);

            return dtMasterGrade;
        }

        public DataTable GetPayrollSalaryDetails(List<string> departmentIds, List<string> designationIds, List<string> gradeIds,int? organizationid,int? empid)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();

                string connectionString = Connection.HMSConnection.ConnectionString;

                // Fetch data using the stored procedure
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Use the stored procedure name
                    using (SqlCommand cmd = new SqlCommand("GetPayrollSalaryDetails", conn))
                    {
                        // Specify that this is a stored procedure
                        cmd.CommandType = CommandType.StoredProcedure;

                        string departmentIdsString = string.Join(",", departmentIds);
                        if(departmentIdsString == string.Empty) {
                            cmd.Parameters.AddWithValue("@departments", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@departments", departmentIdsString);
                        }
                        

                        string designationIdsString = string.Join(",", designationIds);
                        if (designationIdsString == string.Empty)
                        {
                            cmd.Parameters.AddWithValue("@designation", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@designation", designationIdsString);
                        }
                        

                        string gradesIdsString = string.Join(",", gradeIds);

                        if(string.IsNullOrEmpty(gradesIdsString))
                        {
                            cmd.Parameters.AddWithValue("@grades", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@grades", gradesIdsString);
                        }
                        

                        cmd.Parameters.AddWithValue("@organizationId", organizationid);

                        if(empid==null)
                        {
                            cmd.Parameters.AddWithValue("@EmployeeId", DBNull.Value);

                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@EmployeeId", empid);
                        }
                        
                        // Use SqlDataAdapter to fill a DataTable
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        return dt;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return new DataTable();
        }

        public DataTable GetEmployeeSalaryData(int employeeId)
        {
            DataTable dataTable = new DataTable();
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("GenerateSalarySlip", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            if (employeeId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeId", employeeId);
            }
            dbAdapter.Fill(dataTable);

            return dataTable;
        }

    }
}
