using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;

namespace Payroll.Classes.DLL
{
    public class PayrollCalculationProcessDB
    {
        public DataTable PopulateSalaryRegisterGrid()
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();

                string connectionString = Connection.HMSConnection.ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("GetUncompletedUnapprovedSalaryRegisters", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;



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


        public void CalculatePayroll(int salaryRegisterId)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                string connectionString = Connection.HMSConnection.ConnectionString;
                // Call the stored procedure for payroll calculation
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("mock.hrsp_MOCK_Payroll_Calculate_Procedure", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SalaryRegisterId", salaryRegisterId);
                        cmd.ExecuteNonQuery();
                    }
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        public void UpdateIsCompletedStatus(int salaryRegisterId)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();

                string connectionString = Connection.HMSConnection.ConnectionString;

                // Update the IsCompleted column using the stored procedure
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Use the stored procedure name
                    using (SqlCommand cmd = new SqlCommand("UpdateSalaryRegisterIsCompletedStatus", conn))
                    {
                        // Specify that this is a stored procedure
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add the parameter
                        cmd.Parameters.AddWithValue("@Id", salaryRegisterId);

                        // Execute the stored procedure
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating IsCompleted status: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
