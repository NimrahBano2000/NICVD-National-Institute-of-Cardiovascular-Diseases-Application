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
    public class PayrollDetailsFormDB
    {
        public DataTable PopulatePayrollDetailsGrid()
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
                    using (SqlCommand cmd = new SqlCommand("GetPayrollDetails", conn))
                    {
                        // Specify that this is a stored procedure
                        cmd.CommandType = CommandType.StoredProcedure;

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
    }
}
