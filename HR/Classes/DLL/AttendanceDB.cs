using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

using Utilities;

namespace HRMS
{
    class AttendanceDB
    {
        SqlConnection dbConn = Connection.HMSConnection;


        public DataTable GetEmployeeAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object organizationId = null)
        {

            //SqlConnection dbConn = new SqlConnection(ConfigurationSettings.AppSettings.Get("HRMSConnectionString").ToString());
            //SqlConnection dbConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString);
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
            if (organizationId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", organizationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", System.DBNull.Value);
            }




            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }



        public DataTable GetEmployeeHODAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetHODEmployeeAttendence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeAttandenceReportTimeWise(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null,object FromTime = null, object ToTime = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAttandenceTimeWise", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }


            if (FromTime != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromTime", FromTime);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromTime", System.DBNull.Value);
            }

            if (ToTime != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToTime", ToTime);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToTime", System.DBNull.Value.ToString());
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeInOutReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object desginationID = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeInOutAttendance", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            //if (desgination != null)
            //{
            //    dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            //}
            //else
            //{
            //    dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            //}
            if (desginationID != DBNull.Value)
            {
                if (Convert.ToInt32(desginationID) != -1)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@DesignationID", desginationID);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@DesignationID", System.DBNull.Value);
                }
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DesignationID", System.DBNull.Value);
            }
            

            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetSatelliteStaffReport(string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object grade = null, object type = null, object status = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetSatelliteStaffInfo", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@DesignationID", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DesignationID", System.DBNull.Value);
            }
            if (departmentID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (grade != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmpGradeID", grade);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmpGradeID", System.DBNull.Value);
            }

            if (type != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@JobTypeID", type);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@JobTypeID", System.DBNull.Value);
            }
            if (status != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@JobStatusID", status);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@JobStatusID", System.DBNull.Value);
            }

            DataTable dtSatelliteStaff = new DataTable();

            dbAdapter.Fill(dtSatelliteStaff);

            return dtSatelliteStaff;
        }

        public DataTable GetPGAttandenceReport(bool isNICVD=true, object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter;

            dbAdapter = isNICVD ? new SqlDataAdapter("usp_GetPGAttandenceNICVD", dbConn) : new SqlDataAdapter("usp_GetPGAttandenceSICVD", dbConn);
                
                
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetPGEmployee(object employeeCode = null, object employeeName = null, bool isNICVD = true)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter ;
            
            if (isNICVD)
            {
                dbAdapter= new SqlDataAdapter("usp_GetPGEmployeeNICVD", dbConn);
            }
            else
            {
                dbAdapter= new SqlDataAdapter("usp_GetPGEmployeeSICVD", dbConn);
            }
            
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
          

            if (employeeCode != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (employeeName != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeName", employeeName);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeName", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetITEmployeeAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object ManagerID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetITEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
            if (ManagerID != null)
            {
                ;
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", ManagerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", System.DBNull.Value);
            }



            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
        
        public DataTable GetEmployeeLeaveReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object leaveType = null, object organizationId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeLeave", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (leaveType != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", leaveType);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", System.DBNull.Value);
            }
            if (organizationId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", organizationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", System.DBNull.Value);
            }

            //if (IsPGReport != null)
            //{
            //    dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", IsPGReport);
            //}
            //else
            //{
            //    dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", System.DBNull.Value);
            //}





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetPGEmployeeLeaveReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object leaveType = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetPGEmployeeLeave", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (leaveType != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", leaveType);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", System.DBNull.Value);
            }






            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
       
        public DataTable GetEmployeeAbsentReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAbsent", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeAbsentPGReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAbsentPG", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetCPUEmployeeAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetCPUEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
          



            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetUnderHODITEmployeeAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object ManagerID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetUnderHODITEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
            if (ManagerID != null)
            {
                ;
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", ManagerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", System.DBNull.Value);
            }



            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeSummaryReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeAttendanceRegisterReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAttendanceRegister", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeAbsentRegisterReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object organizationId = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeAbsentRegister", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
            if (organizationId != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", organizationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OrganizationId", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetPGAbsentRegisterReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetPGAbsentRegister", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataSet   GetEmployeeAttendanceCrossTabReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeCrossTabReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataSet dtEmployeeAttandence = new DataSet();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataSet GetEmployeeAttendanceLandScapeReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeLandscapeReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataSet dtEmployeeAttandence = new DataSet();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetNetworkEmployeeAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetNetworkEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetAttendanceComparisonReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object ManagerID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAttandenceComparisonWithMachine", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }
            if (ManagerID != null)
            {
                ;
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", ManagerID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", System.DBNull.Value);
            }



            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
       
       
        public DataTable GetITEmployeeAttandenceReport()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            DataSet ds = new DataSet();
            string SQL = "EXEC	 [dbo].[usp_GetITEmployeeAttandence] @FromDate = N'2018-11-01 00:00:00', @ToDate = N'2018-11-01 23:59:59',@EmployeeCode = NULL,@DepartmentID = NULL,@Designation = NULL,@LocationID = NULL,@ManagerID = 2953";

            // string SQL = "EXEC usp_GetITEmployeeAttandence '2018-11-01 00:00:00','2018-11-01 23:59:59',Null,NULL,NULL,NULL,2953";
            SqlCommand cmd = new SqlCommand(SQL, dbConn);
            //cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 0;
            SqlDataAdapter dbAdapter = new SqlDataAdapter(cmd);


            // DataTable dtEmployeeAttandence = new DataTable();
            dbAdapter.Fill(ds);
            return ds.Tables[0];
        }

        public DataTable GetControlVisible(object FormName = null, object ControlName = null, string Userid = null)
        {
            DataTable dtEmployeeAttandence = new DataTable();
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllControlFormwise", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                dbAdapter.SelectCommand.CommandTimeout = 0;
                if (FormName != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@FormName", FormName);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@FormName", System.DBNull.Value);
                }

                if (ControlName != null)
                {
                    dbAdapter.SelectCommand.Parameters.Add("@ControlName", ControlName);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@ControlName", System.DBNull.Value.ToString());
                }

                if (Userid != "")
                {
                    dbAdapter.SelectCommand.Parameters.Add("@Userid ", Userid);
                }
                else
                {
                    dbAdapter.SelectCommand.Parameters.Add("@Userid ", System.DBNull.Value);
                }

                dbAdapter.Fill(dtEmployeeAttandence);


            }

            catch (Exception Ex)
            {


            }

            return dtEmployeeAttandence;
        }

        public DataTable GetITManagers()
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllITManager", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            // dbAdapter.SelectCommand.CommandTimeout = 1200; 





            DataTable dtITMananger = new DataTable("ITMananger");

            dbAdapter.Fill(dtITMananger);

            return dtITMananger;
        }

        public DataTable GetEmployeeLastAttendance(object EmployeeID)
        {

          

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand cmd = new SqlCommand("GetAttendanceImage", Connection.FACEIDConnectionString);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter dbAdapter = new SqlDataAdapter(cmd);

            dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", EmployeeID);





            DataTable dtEmployeeLastAttendance = new DataTable("EmployeeLastAttendance");

            dbAdapter.Fill(dtEmployeeLastAttendance);

            return dtEmployeeLastAttendance;
        }

        public DataTable GetITEmployeeAttandenceReportTest(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object locationID = null, object ManagerID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetITEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                // dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);

                dbAdapter.SelectCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = FromDate;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                ////dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = ToDate;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                // dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 90).Value = employeeCode;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 90).Value = System.DBNull.Value;
            }

            if (desgination != null)
            {
                //dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
                dbAdapter.SelectCommand.Parameters.Add("@Designation", SqlDbType.NVarChar, 90).Value = desgination;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@Designation", SqlDbType.NVarChar, 90).Value = System.DBNull.Value;
            }
            if (departmentID != null)
            {
                //dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (locationID != null)
            {
                // dbAdapter.SelectCommand.Parameters.Add("@LocationID", locationID);
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", SqlDbType.Int).Value = locationID;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@LocationID", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", SqlDbType.Int).Value = System.DBNull.Value;
            }

            if (ManagerID != null)
            {

                //dbAdapter.SelectCommand.Parameters.Add("@ManagerID", ManagerID);
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", SqlDbType.Int).Value = ManagerID;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@ManagerID", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", SqlDbType.Int).Value = System.DBNull.Value;
            }



            DataTable dtEmployeeAttandence = new DataTable("EmployeeAttandence");

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetNetworkEmployeeAttandenceReportTest(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object locationID = null, object ManagerID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetNetworkEmployeeAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                // dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);

                dbAdapter.SelectCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = FromDate;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                ////dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = ToDate;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                // dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 90).Value = employeeCode;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", SqlDbType.NVarChar, 90).Value = System.DBNull.Value;
            }

            if (desgination != null)
            {
                //dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
                dbAdapter.SelectCommand.Parameters.Add("@Designation", SqlDbType.NVarChar, 90).Value = desgination;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@Designation", SqlDbType.NVarChar, 90).Value = System.DBNull.Value;
            }
            if (departmentID != null)
            {
                //dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (locationID != null)
            {
                // dbAdapter.SelectCommand.Parameters.Add("@LocationID", locationID);
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", SqlDbType.Int).Value = locationID;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@LocationID", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@LocationID", SqlDbType.Int).Value = System.DBNull.Value;
            }

            if (ManagerID != null)
            {

                //dbAdapter.SelectCommand.Parameters.Add("@ManagerID", MananagerID);
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", SqlDbType.Int).Value = ManagerID;
            }
            else
            {
                //dbAdapter.SelectCommand.Parameters.Add("@ManagerID", System.DBNull.Value);
                dbAdapter.SelectCommand.Parameters.Add("@ManagerID", SqlDbType.Int).Value = System.DBNull.Value;
            }



            DataTable dtEmployeeAttandence = new DataTable("EmployeeAttandence");

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeMissingINOuTAttandenceReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object IsPGReport= null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeMissingINOutAttandence", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }


            if (IsPGReport != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", IsPGReport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", System.DBNull.Value);
            }




            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object IsPGReport = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeSummaryReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }


            if (IsPGReport != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", IsPGReport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
        
        public DataTable GetEmployeeLateComingReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null, object IsPGReport = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeLateAttendance", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }


            if (IsPGReport != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", IsPGReport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", System.DBNull.Value);
            }


            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeCancelLeaveReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object leaveType = null, object IsPGReport = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeCancelLeave", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (leaveType != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", leaveType);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", System.DBNull.Value);
            }

            if (IsPGReport != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", IsPGReport);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@IsPGReport", System.DBNull.Value);
            }




            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeSummarizedYearlyReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeSummarizedYearlyReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeSummarizedReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeSummarizedReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
       
        public DataTable GetEmployeeLeaveLedgerReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeLeaveLedgerReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeSummarizedYearlyShiftWiseReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeSummarizedYearlyShiftwiseReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeSummarizedYearlyTimeWiseReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeSummarizedYearlyTimewiseReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetEmployeeShiftwiseSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeShiftwiseSummarizedReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeMorningSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeMorningSummarizedReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeEveningSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeEveningSummarizedReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }


        public DataTable GetEmployeeNightSummaryReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeNightSummarizedReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
        
        public DataTable GetEmployeeContinousAbsentReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object inlocationID = null, object outlocationID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetEmployeeContinousAbsent", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (inlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", inlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@InLocationID", System.DBNull.Value);
            }

            if (outlocationID != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", outlocationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@OutLocationID", System.DBNull.Value);
            }





            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }

        public DataTable GetDoctorLeaveReport(object FromDate = null, object ToDate = null, string employeeCode = null, object desgination = null, object departmentID = null, object leaveType = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetDoctorsLeave", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (FromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", FromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@FromDate", System.DBNull.Value);
            }

            if (ToDate != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", ToDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@ToDate", System.DBNull.Value.ToString());
            }

            if (employeeCode != "")
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@DepartmentID", System.DBNull.Value);
            }
            if (leaveType != null)
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", leaveType);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.Add("@LeaveType", System.DBNull.Value);
            }






            DataTable dtEmployeeAttandence = new DataTable();

            dbAdapter.Fill(dtEmployeeAttandence);

            return dtEmployeeAttandence;
        }
       

        public void MarkAttendance(object MachineID, object PinNumber, object AttendanceDateTime, object Status, object MachineName, object AttendanceDate, object AttendanceTime, object AttendancePhoto,object IsUploaded)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand cmdMenuGroup = new SqlCommand("usp_InsertAttendance", dbConn);
            cmdMenuGroup.CommandType = CommandType.StoredProcedure;

            cmdMenuGroup.Parameters.Add("@p_nMachineID", MachineID);
            cmdMenuGroup.Parameters.Add("@p_strPinNumber", PinNumber);
            cmdMenuGroup.Parameters.Add("@p_dtAttendanceDateTime", AttendanceDateTime);
            cmdMenuGroup.Parameters.Add("@p_strStatus", Status);
            cmdMenuGroup.Parameters.Add("@p_strMachineName", MachineName);
            cmdMenuGroup.Parameters.Add("@p_strAttendanceDate", AttendanceDate);
            cmdMenuGroup.Parameters.Add("@p_strAttendanceTime", AttendanceTime);
            cmdMenuGroup.Parameters.Add("@p_byAttendancePhoto", AttendancePhoto);
            cmdMenuGroup.Parameters.Add("@p_bIsUploaded", IsUploaded);
            dbConn.Open();
            cmdMenuGroup.ExecuteNonQuery();
            dbConn.Close();

        }


        public DataTable EmployeeLogin(object EmployeeID, object Password)
        {
            DataTable dtEmployeeAttandence = new DataTable();
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_EmployeeLogin", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                dbAdapter.SelectCommand.CommandTimeout = 0;

                dbAdapter.SelectCommand.Parameters.Add("@EmployeeID", EmployeeID);
               
                    dbAdapter.SelectCommand.Parameters.Add("@Password", Password);
                

                dbAdapter.Fill(dtEmployeeAttandence);


            }

            catch (Exception Ex)
            {

                Ex.ToString();
            }

            return dtEmployeeAttandence;
        }


        public void  ChangePassword(string UserLogin, string OldPassword, string NewPassword)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand cmdChangePassword = new SqlCommand("usp_ChangePassword", dbConn);
            cmdChangePassword.CommandType = CommandType.StoredProcedure;

            cmdChangePassword.Parameters.Add("@p_UserLogin", UserLogin);
            cmdChangePassword.Parameters.Add("@p_OldPassword", OldPassword);
            cmdChangePassword.Parameters.Add("@p_NewPassword", NewPassword);
           

            dbConn.Open();
            cmdChangePassword.ExecuteNonQuery();
            dbConn.Close();

            
        }



        public DataSet GetEmployeeRosterReport(object MonthID = null, string employeeCode = null, object desgination = null, object departmentID = null, object locationID = null)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetMonthltyRosterReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            dbAdapter.SelectCommand.CommandTimeout = 0;
            if (MonthID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@MonthID", MonthID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@MonthID", System.DBNull.Value);
            }

            if (employeeCode != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCode", employeeCode);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCode", System.DBNull.Value);
            }

            if (desgination != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Designation", desgination);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@Designation", System.DBNull.Value);
            }
            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", System.DBNull.Value);
            }
            if (locationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", locationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", System.DBNull.Value);
            }


            DataSet dsEmployeeAttandence = new DataSet();

            dbAdapter.Fill(dsEmployeeAttandence);

            return dsEmployeeAttandence;
        }

        public bool UpdateEmployeeInformation(object EmpNo = null, object EmployeeName = null, object Designation = null, object DepartmentID = null, object StatusID = null, object StatusDate = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeInformation", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.Add("@EmpNo", EmpNo);
            dbCom.Parameters.Add("@EmployeeName", EmployeeName);
            dbCom.Parameters.Add("@Designation", Designation);
            dbCom.Parameters.Add("@DepartmentID", DepartmentID);
            dbCom.Parameters.Add("@StatusID", StatusID);
            dbCom.Parameters.Add("@StatusDate", StatusDate);
            int a;
            dbConn.Open();
            a= dbCom.ExecuteNonQuery();
            dbConn.Close();
            return  a>0 ?true:false;
        }
    }
}
