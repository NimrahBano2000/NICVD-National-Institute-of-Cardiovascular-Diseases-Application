using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class RosterAllocationDB
    {
        SqlConnection dbConn = Connection.HMSConnection;

        public void InsertDepartmentAllocated(DepartmentAllocated objDepartmentAllocated)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom=new SqlCommand("usp_InsertDepartmentAllocated", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmpID",objDepartmentAllocated.EmployeeId);
            dbCom.Parameters.AddWithValue("@p_nDepartmentId",objDepartmentAllocated.DepartmentId);
            dbCom.Parameters.AddWithValue("@p_bIsActive",objDepartmentAllocated.IsActive);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void InsertLocationAllocated(LocationAllocated objLocationAllocated)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom=new SqlCommand("usp_InsertLocationAllocated", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmpID",objLocationAllocated.EmployeeId);
            dbCom.Parameters.AddWithValue("@p_nLocationID",objLocationAllocated.LocationId);
            dbCom.Parameters.AddWithValue("@p_bIsActive",objLocationAllocated.IsActive);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable GetAllDepartmentAllocated(object id=null,object empID = null, object departmentId = null, object isActive=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllDepartmentAllocated", dbConn);
            dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

            if(id!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
            }
            if(empID!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID",empID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID",System.DBNull.Value);
            }
            if(departmentId!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId",departmentId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId",System.DBNull.Value);
            }
            if(isActive!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
            }

            DataTable dtDepartmentAllocated=new DataTable("DepartmentAllocated");

            dbAdapter.Fill(dtDepartmentAllocated);

            return dtDepartmentAllocated;
        }

        public void DeleteDepartmentAllocated(int employeeId)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom=new SqlCommand("usp_DeleteDepartmentAllocated", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nEmployeeId",employeeId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public DataTable GetAllLocationAllocated(object id=null,object empID=null, object locationId = null, object isActive=null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllLocationAllocated", dbConn);
            dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

            if(id!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid",id);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nid",System.DBNull.Value);
            }
            if(empID!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID",empID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nEmpID",System.DBNull.Value);
            }
            if(locationId!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nLocationId",locationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_nLocationId",System.DBNull.Value);
            }
            if(isActive!=null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@p_bIsActive",System.DBNull.Value);
            }

            DataTable dtDepartmentAllocated=new DataTable("DepartmentAllocated");

            dbAdapter.Fill(dtDepartmentAllocated);

            return dtDepartmentAllocated;
        }

        public void DeleteLocationAllocated(int employeeId)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom=new SqlCommand("usp_DeleteLocationAllocated", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@p_nEmployeeId",employeeId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }



    }
}
