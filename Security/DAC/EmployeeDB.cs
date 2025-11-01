/***************************************************************************************
'*
'*      Class Name         :    EmployeeDB
'*      Class Description  :    Provides the Entity Level Functionality of table EmployeeDB
'*      Task Owned By      :    CRISS
'*      Creation Date      :   12/16/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using Utilities;
namespace Security
{
    public class EmployeeDB
    {
        #region  Attributes

        

        #endregion

        #region  Constructors

        public EmployeeDB()
        {

        }

        #endregion

        #region  Properties

        #endregion

        #region  Methods

        public Int32 InsertEmployee(Employee objEmployee)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertEmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strEmployeeCode", objEmployee.EmployeeCode);
            dbCom.Parameters.AddWithValue("@p_strEmployeeName", objEmployee.EmployeeName);
            dbCom.Parameters.AddWithValue("@p_strNICNo", objEmployee.NICNo);
            dbCom.Parameters.AddWithValue("@p_nDepartmentID", objEmployee.DepartmentID);
            dbCom.Parameters.AddWithValue("@p_nDesignationID", objEmployee.DesignationID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objEmployee.IsActive);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objEmployee.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objEmployee.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objEmployee.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objEmployee.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_strCreatedBy", objEmployee.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objEmployee.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_strUpdatedBy", objEmployee.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objEmployee.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objEmployee.BranchId);

            /*Output Parameters*/
            SqlParameter pEmployeeID = new SqlParameter();
            pEmployeeID.ParameterName = "@p_nEmployeeID";
            pEmployeeID.SqlDbType = SqlDbType.Int;
            pEmployeeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            objEmployee.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());

            return Int32.Parse(pEmployeeID.Value.ToString());
        }
        // Update
        public Employee GetEmployee(Int32 employeeID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetEmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", employeeID);

            /*Output Parameters*/
            SqlParameter pEmployeeCode = new SqlParameter();
            pEmployeeCode.ParameterName = "@p_strEmployeeCode";
            pEmployeeCode.SqlDbType = SqlDbType.VarChar;
            pEmployeeCode.Size = 50;
            pEmployeeCode.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeCode);

            SqlParameter pEmployeeName = new SqlParameter();
            pEmployeeName.ParameterName = "@p_strEmployeeName";
            pEmployeeName.SqlDbType = SqlDbType.VarChar;
            pEmployeeName.Size = 50;
            pEmployeeName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeName);

            SqlParameter pNICNo = new SqlParameter();
            pNICNo.ParameterName = "@p_strNICNo";
            pNICNo.SqlDbType = SqlDbType.VarChar;
            pNICNo.Size = 50;
            pNICNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pNICNo);

            SqlParameter pDepartmentID = new SqlParameter();
            pDepartmentID.ParameterName = "@p_nDepartmentID";
            pDepartmentID.SqlDbType = SqlDbType.SmallInt;
            pDepartmentID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDepartmentID);

            SqlParameter pDesignationID = new SqlParameter();
            pDesignationID.ParameterName = "@p_nDesignationID";
            pDesignationID.SqlDbType = SqlDbType.SmallInt;
            pDesignationID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDesignationID);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);


            SqlParameter pTerminal = new SqlParameter();
            pTerminal.ParameterName = "@p_strTerminal";
            pTerminal.SqlDbType = SqlDbType.NVarChar;
            pTerminal.Size = 50;
            pTerminal.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminal);

            SqlParameter pUpdatedTerminal = new SqlParameter();
            pUpdatedTerminal.ParameterName = "@p_strUpdatedTerminal";
            pUpdatedTerminal.SqlDbType = SqlDbType.NVarChar;
            pUpdatedTerminal.Size = 50;
            pUpdatedTerminal.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedTerminal);

            SqlParameter pTerminalIP = new SqlParameter();
            pTerminalIP.ParameterName = "@p_strTerminalIP";
            pTerminalIP.SqlDbType = SqlDbType.NVarChar;
            pTerminalIP.Size = 50;
            pTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTerminalIP);

            SqlParameter pUpdatedTerminalIP = new SqlParameter();
            pUpdatedTerminalIP.ParameterName = "@p_strUpdatedTerminalIP";
            pUpdatedTerminalIP.SqlDbType = SqlDbType.NVarChar;
            pUpdatedTerminalIP.Size = 50;
            pUpdatedTerminalIP.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pUpdatedTerminalIP);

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

            SqlParameter pBranchId = new SqlParameter();
            pBranchId.ParameterName = "@p_nBranchId";
            pBranchId.SqlDbType = SqlDbType.SmallInt;
            pBranchId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            Employee objEmployee = new Employee();

            objEmployee.EmployeeCode = pEmployeeCode.Value.ToString();
            objEmployee.EmployeeName = pEmployeeName.Value.ToString();
            objEmployee.NICNo = pNICNo.Value.ToString();
            objEmployee.DepartmentID = Int16.Parse(pDepartmentID.Value.ToString());
            objEmployee.DesignationID = Int16.Parse(pDesignationID.Value.ToString());
            objEmployee.IsActive = Boolean.Parse(pIsActive.Value.ToString());
            objEmployee.Terminal = pTerminal.Value.ToString();
            objEmployee.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
            objEmployee.TerminalIP = pTerminalIP.Value.ToString();
            objEmployee.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
            objEmployee.CreatedBy = pCreatedBy.Value.ToString();
            objEmployee.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            objEmployee.UpdatedBy = pUpdatedBy.Value.ToString();
            objEmployee.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            objEmployee.BranchId = Int16.Parse(pBranchId.Value.ToString());
            objEmployee.EmployeeID = employeeID;

            return objEmployee;
        }

        public DataTable GetAllEmployee(object employeeID = null, object employeeCode = null, object employeeName = null, object nICNo = null, object departmentID = null, object designationID = null, object isActive = null, object ComputerID = null, object terminal = null, object updatedTerminal = null, object terminalIP = null, object updatedTerminalIP = null, object createdBy = null, object createdOn = null, object updatedBy = null, object updatedOn = null, object branchId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (employeeCode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeCode", System.DBNull.Value);
            }
            if (employeeName != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeName", employeeName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmployeeName", System.DBNull.Value);
            }
            if (nICNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strNICNo", nICNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strNICNo", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID", System.DBNull.Value);
            }
            if (designationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID", designationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID", System.DBNull.Value);
            }
            if (ComputerID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nComputerID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive", System.DBNull.Value);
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
            if (createdBy != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCreatedBy", createdBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strCreatedBy", System.DBNull.Value);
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
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedBy", updatedBy);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strUpdatedBy", System.DBNull.Value);
            }
            if (updatedOn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", updatedOn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtUpdatedOn", System.DBNull.Value);
            }
            if (branchId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", branchId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchId", System.DBNull.Value);
            }

            DataTable dtEmployee = new DataTable("Employee");

            dbAdapter.Fill(dtEmployee);

            return dtEmployee;
        }

        public void DeleteEmployee(Int32 employeeID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteEmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", employeeID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateEmployee(Employee objEmployee)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployee.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_strEmployeeCode", objEmployee.EmployeeCode);
            dbCom.Parameters.AddWithValue("@p_strEmployeeName", objEmployee.EmployeeName);
            dbCom.Parameters.AddWithValue("@p_strNICNo", objEmployee.NICNo);
            dbCom.Parameters.AddWithValue("@p_nDepartmentID", objEmployee.DepartmentID);
            dbCom.Parameters.AddWithValue("@p_nDesignationID", objEmployee.DesignationID);
            dbCom.Parameters.AddWithValue("@p_bIsActive", objEmployee.IsActive);
            dbCom.Parameters.AddWithValue("@p_strTerminal", objEmployee.Terminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objEmployee.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strTerminalIP", objEmployee.TerminalIP);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objEmployee.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_strCreatedBy", objEmployee.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objEmployee.CreatedOn);
            dbCom.Parameters.AddWithValue("@p_strUpdatedBy", objEmployee.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objEmployee.UpdatedOn);
            dbCom.Parameters.AddWithValue("@p_nBranchId", objEmployee.BranchId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public List<int> GetEmployeeOrganizations(int empId, ComboBox cb)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeOrganizations", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", empId);

            DataTable dtEmployee = new DataTable("Employee");

            dbAdapter.Fill(dtEmployee);

            if (dtEmployee.Rows.Count <= 0)
                return new List<int> { 0 };

            cb.ValueMember = "OrganizationId";
            cb.DisplayMember = "Organization";
            cb.DataSource = dtEmployee;
            cb.SelectedIndex = 0;

            var list = new List<int>();

            foreach (DataRow row in dtEmployee.Rows)
            {
                list.Add(Convert.ToInt32(row["OrganizationId"].ToString()));
            }

            return list;
        }
        public  int GetDepartmentID(int LoginId)
        {
            //if (Connection.HMSConnection.State == ConnectionState.Open)
            //    Connection.HMSConnection.Close();


            EmployeeDB objEmployeeDB = new EmployeeDB();
            DataTable dtEmp = objEmployeeDB.GetAllEmployee(employeeID: LoginId, isActive:true);
            int _int;
            int.TryParse(dtEmp.Rows[0]["DepartmentID"].ToString(), out _int);
            return _int;
        }
        #endregion

    }

}