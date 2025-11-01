using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utilities;
using System.Windows.Forms;

namespace HRMS
{
    internal class EmployeeDB
    {
        #region  Methods 

        public int InsertEmployee(Employee objEmployee, EmployeeContactInfo employeeContact, EmployeeBankInfo employeeBank)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertEmployee", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployee.EmployeeID);
                dbCom.Parameters.AddWithValue("@p_nCandidateID", objEmployee.CandidateID);
                dbCom.Parameters.AddWithValue("@p_nTitleID", objEmployee.TitleID);
                dbCom.Parameters.AddWithValue("@p_strEmployeeName", objEmployee.EmployeeName);
                dbCom.Parameters.AddWithValue("@p_strEmpCNIC", objEmployee.EmpCNIC);
                dbCom.Parameters.AddWithValue("@p_dtCNICIssueDate", objEmployee.CNICIssueDate);
                dbCom.Parameters.AddWithValue("@p_nOrganizationId", objEmployee.OrganizationID);
                dbCom.Parameters.AddWithValue("@p_dtCNICExpiryDate", objEmployee.CNICExpiryDate);
                dbCom.Parameters.AddWithValue("@p_nRelatioshipId", objEmployee.RelatioshipId);
                dbCom.Parameters.AddWithValue("@p_strFatherOrHusbandName", objEmployee.FatherOrHusbandName);
                dbCom.Parameters.AddWithValue("@p_strFatherOrHusbandCNIC", objEmployee.FatherOrHusbandCNIC);
                dbCom.Parameters.AddWithValue("@p_nGenderId", objEmployee.GenderId);
                dbCom.Parameters.AddWithValue("@p_dtDoBirth", objEmployee.DoBirth);
                dbCom.Parameters.AddWithValue("@p_strPlaceOBirth", objEmployee.PlaceOBirth);
                dbCom.Parameters.AddWithValue("@p_byMaritalStatus", objEmployee.MaritalStatus);
                dbCom.Parameters.AddWithValue("@p_nNationalityID", objEmployee.NationalityID);
                dbCom.Parameters.AddWithValue("@p_bIsDualNational", objEmployee.IsDualNational);
                dbCom.Parameters.AddWithValue("@p_byDualNationalityID", objEmployee.DualNationalityID);
                dbCom.Parameters.AddWithValue("@p_byReligionID", objEmployee.ReligionID);
                dbCom.Parameters.AddWithValue("@p_byBloodID", objEmployee.BloodID);
                dbCom.Parameters.AddWithValue("@p_byDepartmentID", objEmployee.DepartmentID);
                dbCom.Parameters.AddWithValue("@p_byLocationID", objEmployee.LocationID);
                dbCom.Parameters.AddWithValue("@p_nDesignationID", objEmployee.DesignationID);
                dbCom.Parameters.AddWithValue("@p_byStatusID", objEmployee.StatusID);
                dbCom.Parameters.AddWithValue("@p_dtStatusdate", objEmployee.Statusdate);
                dbCom.Parameters.AddWithValue("@p_byEmployementTypeID", objEmployee.EmployementTypeID);
                dbCom.Parameters.AddWithValue("@p_byGradeID", objEmployee.GradeID);
                dbCom.Parameters.AddWithValue("@p_nHODID", objEmployee.HODID);
                dbCom.Parameters.AddWithValue("@p_nManagerID", objEmployee.ManagerID);
                dbCom.Parameters.AddWithValue("@p_dtDateOfJoining", objEmployee.DateOfJoining);
                dbCom.Parameters.AddWithValue("@p_byProbationPeriodID", objEmployee.ProbationPeriodID);
                dbCom.Parameters.AddWithValue("@p_dtDateofConfirmation", objEmployee.DateofConfirmation);
                dbCom.Parameters.AddWithValue("@p_bIsActive", objEmployee.IsActive);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objEmployee.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objEmployee.UpdatedOn);
                dbCom.Parameters.AddWithValue("@p_nSessionID_Create", objEmployee.SessionID_Create);
                dbCom.Parameters.AddWithValue("@p_strPmdcNo", objEmployee.PmdcNo);
                if (objEmployee.EmployementTypeID == 3)
                {
                    dbCom.Parameters.AddWithValue("@p_dtContractStartDate", objEmployee.ContractStartDate);
                    dbCom.Parameters.AddWithValue("@p_dtContractEndDate", objEmployee.ContractEndDate);
                }
                else
                {
                    dbCom.Parameters.AddWithValue("@p_dtContractStartDate", DBNull.Value);
                    dbCom.Parameters.AddWithValue("@p_dtContractEndDate", DBNull.Value);
                }
                dbCom.Parameters.AddWithValue("@p_bySubDepartmentID", objEmployee.SubDepartmentID);
                
                //dbCom.Parameters.AddWithValue("@p_bIsPG",objEmployee.IsPG);

                /*Output Parameters*/
                //SqlParameter pEmployeeID = new SqlParameter();
                //pEmployeeID.ParameterName = "@p_nEmployeeID";
                //pEmployeeID.SqlDbType = SqlDbType.Int;
                //pEmployeeID.Direction = ParameterDirection.Output;
                //dbCom.Parameters.Add(pEmployeeID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                //objEmployee.EmployeeID = employeeContact.EmployeeID = employeeBank.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
                
                int empId = employeeContact.EmployeeID = employeeBank.EmployeeID = Int32.Parse(objEmployee.EmployeeID.ToString());

                new EmployeeContactInfoDB().InsertEmployeeContactInfo(employeeContact);
                new EmployeeBankInfoDB().InsertEmpBankAccountInformation(employeeBank);

                scope.Complete();
                return empId;

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            finally
            {
                scope.Dispose();
            }
        }

        public Employee GetEmployee(Int32 employeeID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetHREmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", employeeID);

            /*Output Parameters*/


            SqlParameter pCandidateID = new SqlParameter();
            pCandidateID.ParameterName = "@p_nCandidateID";
            pCandidateID.SqlDbType = SqlDbType.Int;
            pCandidateID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCandidateID);

            SqlParameter pTitleID = new SqlParameter();
            pTitleID.ParameterName = "@p_nTitleID";
            pTitleID.SqlDbType = SqlDbType.Int;
            pTitleID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTitleID);

            SqlParameter pEmployeeName = new SqlParameter();
            pEmployeeName.ParameterName = "@p_strEmployeeName";
            pEmployeeName.SqlDbType = SqlDbType.VarChar;
            pEmployeeName.Size = 70;
            pEmployeeName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeName);

            SqlParameter pEmpCNIC = new SqlParameter();
            pEmpCNIC.ParameterName = "@p_strEmpCNIC";
            pEmpCNIC.SqlDbType = SqlDbType.VarChar;
            pEmpCNIC.Size = 15;
            pEmpCNIC.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmpCNIC);

            SqlParameter pCNICIssueDate = new SqlParameter();
            pCNICIssueDate.ParameterName = "@p_dtCNICIssueDate";
            pCNICIssueDate.SqlDbType = SqlDbType.DateTime;
            pCNICIssueDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCNICIssueDate);

            SqlParameter pCNICExpiryDate = new SqlParameter();
            pCNICExpiryDate.ParameterName = "@p_dtCNICExpiryDate";
            pCNICExpiryDate.SqlDbType = SqlDbType.DateTime;
            pCNICExpiryDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCNICExpiryDate);

            SqlParameter pRelatioshipId = new SqlParameter();
            pRelatioshipId.ParameterName = "@p_nRelatioshipId";
            pRelatioshipId.SqlDbType = SqlDbType.Int;
            pRelatioshipId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRelatioshipId);

            SqlParameter pFatherOrHusbandName = new SqlParameter();
            pFatherOrHusbandName.ParameterName = "@p_strFatherOrHusbandName";
            pFatherOrHusbandName.SqlDbType = SqlDbType.VarChar;
            pFatherOrHusbandName.Size = 50;
            pFatherOrHusbandName.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pFatherOrHusbandName);

            SqlParameter pFatherOrHusbandCNIC = new SqlParameter();
            pFatherOrHusbandCNIC.ParameterName = "@p_strFatherOrHusbandCNIC";
            pFatherOrHusbandCNIC.SqlDbType = SqlDbType.VarChar;
            pFatherOrHusbandCNIC.Size = 15;
            pFatherOrHusbandCNIC.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pFatherOrHusbandCNIC);

            SqlParameter pGenderId = new SqlParameter();
            pGenderId.ParameterName = "@p_nGenderId";
            pGenderId.SqlDbType = SqlDbType.Int;
            pGenderId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGenderId);

            SqlParameter pDoBirth = new SqlParameter();
            pDoBirth.ParameterName = "@p_dtDoBirth";
            pDoBirth.SqlDbType = SqlDbType.DateTime;
            pDoBirth.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDoBirth);

            SqlParameter pPlaceOBirth = new SqlParameter();
            pPlaceOBirth.ParameterName = "@p_strPlaceOBirth";
            pPlaceOBirth.SqlDbType = SqlDbType.VarChar;
            pPlaceOBirth.Size = 50;
            pPlaceOBirth.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPlaceOBirth);

            SqlParameter pMaritalStatus = new SqlParameter();
            pMaritalStatus.ParameterName = "@p_byMaritalStatus";
            pMaritalStatus.SqlDbType = SqlDbType.Int;
            pMaritalStatus.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMaritalStatus);

            SqlParameter pNationalityID = new SqlParameter();
            pNationalityID.ParameterName = "@p_nNationalityID";
            pNationalityID.SqlDbType = SqlDbType.Int;
            pNationalityID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pNationalityID);

            SqlParameter pIsDualNational = new SqlParameter();
            pIsDualNational.ParameterName = "@p_bIsDualNational";
            pIsDualNational.SqlDbType = SqlDbType.Bit;
            pIsDualNational.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsDualNational);

            SqlParameter pDualNationalityID = new SqlParameter();
            pDualNationalityID.ParameterName = "@p_byDualNationalityID";
            pDualNationalityID.SqlDbType = SqlDbType.Int;
            pDualNationalityID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDualNationalityID);

            SqlParameter pReligionID = new SqlParameter();
            pReligionID.ParameterName = "@p_byReligionID";
            pReligionID.SqlDbType = SqlDbType.Int;
            pReligionID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReligionID);

            SqlParameter pBloodID = new SqlParameter();
            pBloodID.ParameterName = "@p_byBloodID";
            pBloodID.SqlDbType = SqlDbType.Int;
            pBloodID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBloodID);

            SqlParameter pDepartmentID = new SqlParameter();
            pDepartmentID.ParameterName = "@p_byDepartmentID";
            pDepartmentID.SqlDbType = SqlDbType.Int;
            pDepartmentID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDepartmentID);

            SqlParameter pLocationID = new SqlParameter();
            pLocationID.ParameterName = "@p_byLocationID";
            pLocationID.SqlDbType = SqlDbType.Int;
            pLocationID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pLocationID);

            SqlParameter pDesignationID = new SqlParameter();
            pDesignationID.ParameterName = "@p_nDesignationID";
            pDesignationID.SqlDbType = SqlDbType.Int;
            pDesignationID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDesignationID);

            SqlParameter pStatusID = new SqlParameter();
            pStatusID.ParameterName = "@p_byStatusID";
            pStatusID.SqlDbType = SqlDbType.Int;
            pStatusID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pStatusID);

            SqlParameter pStatusdate = new SqlParameter();
            pStatusdate.ParameterName = "@p_dtStatusdate";
            pStatusdate.SqlDbType = SqlDbType.DateTime;
            pStatusdate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pStatusdate);

            SqlParameter pEmployementTypeID = new SqlParameter();
            pEmployementTypeID.ParameterName = "@p_byEmployementTypeID";
            pEmployementTypeID.SqlDbType = SqlDbType.Int;
            pEmployementTypeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployementTypeID);

            SqlParameter pGradeID = new SqlParameter();
            pGradeID.ParameterName = "@p_byGradeID";
            pGradeID.SqlDbType = SqlDbType.Int;
            pGradeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGradeID);

            SqlParameter pHODID = new SqlParameter();
            pHODID.ParameterName = "@p_nHODID";
            pHODID.SqlDbType = SqlDbType.Int;
            pHODID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pHODID);

            SqlParameter pManagerID = new SqlParameter();
            pManagerID.ParameterName = "@p_nManagerID";
            pManagerID.SqlDbType = SqlDbType.Int;
            pManagerID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pManagerID);

            SqlParameter pOrganizationID = new SqlParameter();
            pOrganizationID.ParameterName = "@p_nOrganizationId";
            pOrganizationID.SqlDbType = SqlDbType.Int;
            pOrganizationID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pOrganizationID);

            SqlParameter pDateOfJoining = new SqlParameter();
            pDateOfJoining.ParameterName = "@p_dtDateOfJoining";
            pDateOfJoining.SqlDbType = SqlDbType.DateTime;
            pDateOfJoining.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDateOfJoining);

            SqlParameter pProbationPeriodID = new SqlParameter();
            pProbationPeriodID.ParameterName = "@p_byProbationPeriodID";
            pProbationPeriodID.SqlDbType = SqlDbType.Int;
            pProbationPeriodID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pProbationPeriodID);

            SqlParameter pDateofConfirmation = new SqlParameter();
            pDateofConfirmation.ParameterName = "@p_dtDateofConfirmation";
            pDateofConfirmation.SqlDbType = SqlDbType.DateTime;
            pDateofConfirmation.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pDateofConfirmation);

            SqlParameter pIsActive = new SqlParameter();
            pIsActive.ParameterName = "@p_bIsActive";
            pIsActive.SqlDbType = SqlDbType.Bit;
            pIsActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pIsActive);

            SqlParameter pCreatedOn = new SqlParameter();
            pCreatedOn.ParameterName = "@p_dtCreatedOn";
            pCreatedOn.SqlDbType = SqlDbType.DateTime;
            pCreatedOn.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCreatedOn);

            SqlParameter pSessionID_Create = new SqlParameter();
            pSessionID_Create.ParameterName = "@p_nSessionID_Create";
            pSessionID_Create.SqlDbType = SqlDbType.Int;
            pSessionID_Create.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Create);

            SqlParameter pSessionID_Update = new SqlParameter();
            pSessionID_Update.ParameterName = "@p_nSessionID_Update";
            pSessionID_Update.SqlDbType = SqlDbType.Int;
            pSessionID_Update.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSessionID_Update);

            SqlParameter pstrPmdcno = new SqlParameter();
            pstrPmdcno.ParameterName = "@p_strPmdcNo";
            pstrPmdcno.SqlDbType = SqlDbType.VarChar;
            pstrPmdcno.Size = 50;
            pstrPmdcno.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pstrPmdcno);

            SqlParameter pdtcontractStartDate = new SqlParameter();
            pdtcontractStartDate.ParameterName = "@p_dtContractStartDate";
            pdtcontractStartDate.SqlDbType = SqlDbType.DateTime;
            pdtcontractStartDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pdtcontractStartDate);

            SqlParameter pdtcontractEndDate = new SqlParameter();
            pdtcontractEndDate.ParameterName = "@p_dtContractEndDate";
            pdtcontractEndDate.SqlDbType = SqlDbType.DateTime;
            pdtcontractEndDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pdtcontractEndDate);

            SqlParameter psubDepartmentID = new SqlParameter();
            psubDepartmentID.ParameterName = "@p_bySubDepartmentID";
            psubDepartmentID.SqlDbType = SqlDbType.Int;
            psubDepartmentID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(psubDepartmentID);

            //SqlParameter pUpdatedOn=new SqlParameter();
            //pUpdatedOn.ParameterName="@p_dtUpdatedOn";
            //pUpdatedOn.SqlDbType = SqlDbType.DateTime;
            //pUpdatedOn.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pUpdatedOn);

            //SqlParameter pIsPG=new SqlParameter();
            //pIsPG.ParameterName="@p_bIsPG";
            //pIsPG.SqlDbType = SqlDbType.Bit;
            //pIsPG.Direction=ParameterDirection.Output;
            //dbCom.Parameters.Add(pIsPG);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            Employee objEmployee = new Employee();


            if (pCandidateID.Value != DBNull.Value)
                objEmployee.CandidateID = (int)pCandidateID.Value;
            if (pTitleID.Value != DBNull.Value)
                objEmployee.TitleID = (int)pTitleID.Value;
            objEmployee.EmployeeName = pEmployeeName.Value.ToString();
            if (pEmpCNIC.Value != DBNull.Value)
            {
                objEmployee.EmpCNIC = pEmpCNIC.Value.ToString();
                if (pCNICIssueDate.Value != DBNull.Value)
                    objEmployee.CNICIssueDate = DateTime.Parse(pCNICIssueDate.Value.ToString());
                if (pCNICExpiryDate.Value != DBNull.Value)
                    objEmployee.CNICExpiryDate = DateTime.Parse(pCNICExpiryDate.Value.ToString());
            }

            if (pRelatioshipId.Value != DBNull.Value)
                objEmployee.RelatioshipId = (int)pRelatioshipId.Value;

            if (pFatherOrHusbandName.Value != DBNull.Value)
                objEmployee.FatherOrHusbandName = pFatherOrHusbandName.Value.ToString();
            if (pFatherOrHusbandCNIC.Value != DBNull.Value)
                objEmployee.FatherOrHusbandCNIC = pFatherOrHusbandCNIC.Value.ToString();

            if (pGenderId.Value != DBNull.Value)
                objEmployee.GenderId = (int)pGenderId.Value;

            if (pDoBirth.Value != DBNull.Value)
                objEmployee.DoBirth = DateTime.Parse(pDoBirth.Value.ToString());
            if (pPlaceOBirth.Value != DBNull.Value)
                objEmployee.PlaceOBirth = pPlaceOBirth.Value.ToString();

            if (pMaritalStatus.Value != DBNull.Value)
                objEmployee.MaritalStatus = (int)pMaritalStatus.Value;
            if (pNationalityID.Value != DBNull.Value)
                objEmployee.NationalityID = (int)pNationalityID.Value;

            if (pIsDualNational.Value != DBNull.Value)
                objEmployee.IsDualNational = (bool)pIsDualNational.Value;

            if (objEmployee.IsDualNational)
            {
                if (pDualNationalityID.Value != DBNull.Value)
                    objEmployee.DualNationalityID = Byte.Parse(pDualNationalityID.Value.ToString());
            }               

            if (pReligionID.Value != DBNull.Value)
                objEmployee.ReligionID = (int)pReligionID.Value;
            if (pBloodID.Value != DBNull.Value)
                objEmployee.BloodID = (int)pBloodID.Value;
            if (pDepartmentID.Value != DBNull.Value)
                objEmployee.DepartmentID = (int)pDepartmentID.Value;
            if (pLocationID.Value != DBNull.Value)
                objEmployee.LocationID = (int)pLocationID.Value;
            if (pDesignationID.Value != DBNull.Value)
                objEmployee.DesignationID = (int)pDesignationID.Value;
            if (pStatusID.Value != DBNull.Value)
            {
                objEmployee.StatusID = (int)pStatusID.Value;
                if (pStatusdate.Value != DBNull.Value)
                    objEmployee.Statusdate = DateTime.Parse(pStatusdate.Value.ToString());
            }
            if (pEmployementTypeID.Value != DBNull.Value)
                objEmployee.EmployementTypeID = (int)pEmployementTypeID.Value;
            if (pGradeID.Value != DBNull.Value)
                objEmployee.GradeID = (int)pGradeID.Value;
            if (pHODID.Value != DBNull.Value)
                objEmployee.HODID = Int32.Parse(pHODID.Value.ToString());
            if (pOrganizationID.Value != DBNull.Value)
                objEmployee.OrganizationID = (int)pOrganizationID.Value;
            if (pManagerID.Value != DBNull.Value)
                objEmployee.ManagerID = Int32.Parse(pManagerID.Value.ToString());
            if (pDateOfJoining.Value != DBNull.Value)
                objEmployee.DateOfJoining = DateTime.Parse(pDateOfJoining.Value.ToString());

            if (pProbationPeriodID.Value != DBNull.Value)
                objEmployee.ProbationPeriodID = (int)pProbationPeriodID.Value;

            if (pDateofConfirmation.Value != DBNull.Value)
                objEmployee.DateofConfirmation = DateTime.Parse(pDateofConfirmation.Value.ToString());

            if (pstrPmdcno.Value != DBNull.Value)
                objEmployee.PmdcNo = pstrPmdcno.Value.ToString();

            if (pdtcontractStartDate.Value != DBNull.Value)
                objEmployee.ContractStartDate = DateTime.Parse(pdtcontractStartDate.Value.ToString());

            if (pdtcontractEndDate.Value != DBNull.Value)
                objEmployee.ContractEndDate = DateTime.Parse(pdtcontractEndDate.Value.ToString());

            if (psubDepartmentID.Value != DBNull.Value)
                objEmployee.SubDepartmentID = Int32.Parse(psubDepartmentID.Value.ToString());

            if (pIsActive.Value != DBNull.Value)
                objEmployee.IsActive = (bool)pIsActive.Value;
            if (pCreatedOn.Value != DBNull.Value)
                objEmployee.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
            if (pSessionID_Create.Value != DBNull.Value)
                objEmployee.SessionID_Create = Int32.Parse(pSessionID_Create.Value.ToString());
            //objEmployee.SessionID_Update = Int32.Parse(pSessionID_Update.Value.ToString());
            //objEmployee.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
            //objEmployee.IsPG = Boolean.Parse(pIsPG.Value.ToString());
            objEmployee.EmployeeID = employeeID;

            return objEmployee;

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

            foreach(DataRow row in dtEmployee.Rows)
            {
                list.Add (Convert.ToInt32(row["OrganizationId"].ToString()));
            }

            return list;
        }

        public List<int> GetEmployeeOrganizations(int empId)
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

            var list = new List<int>();

            foreach (DataRow row in dtEmployee.Rows)
            {
                list.Add(Convert.ToInt32(row["OrganizationId"].ToString()));
            }

            return list;
        }

        public int GetEmployeeNewID(int orgId)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetEmployeeNewID", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nOrganizationId", orgId);

            /*Output Parameters*/


            SqlParameter pEmpID = new SqlParameter();
            pEmpID.ParameterName = "@p_nEmpId";
            pEmpID.SqlDbType = SqlDbType.Int;
            pEmpID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmpID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            if (pEmpID.Value != DBNull.Value)
                return Convert.ToInt32(pEmpID.Value.ToString());
            else
                return 0;
        }

        public DataTable GetAllEmployee(
            object candidateID = null,
            object employeeID = null,
            object empCNIC = null,
            object genderId = null,
            object religionID = null,

            //object domicileCityId = null,
            //object domicileProvinceId = null,
            object primaryContact = null,
            object bloodID = null,
            object organizationID = null,
            object departmentID = null,
            object locationID = null,
            object designationID = null,
            object statusID = null,
            object employementTypeID = null,
            object gradeID = null
            )
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllHREmployee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (candidateID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID", candidateID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCandidateID", System.DBNull.Value);
            }
            if (organizationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nOrganizationId", organizationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nOrganizationId", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }


            if (genderId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byGenderId", genderId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byGenderId", System.DBNull.Value);
            }

            if (religionID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byReligionID", religionID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byReligionID", System.DBNull.Value);
            }

            if (bloodID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBloodID", bloodID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byBloodID", System.DBNull.Value);
            }


            if (empCNIC != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmpCNIC", empCNIC);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strEmpCNIC", System.DBNull.Value);
            }


            if (primaryContact != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPrimaryContact", primaryContact);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPrimaryContact", System.DBNull.Value);
            }

            if (departmentID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byDepartmentID", departmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byDepartmentID", System.DBNull.Value);
            }
            if (locationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byLocationID", locationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byLocationID", System.DBNull.Value);
            }
            if (designationID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID", designationID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID", System.DBNull.Value);
            }
            if (statusID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byStatusID", statusID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byStatusID", System.DBNull.Value);
            }

            if (employementTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byEmployementTypeID", employementTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byEmployementTypeID", System.DBNull.Value);
            }
            if (gradeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byGradeID", gradeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_byGradeID", System.DBNull.Value);
            }

            DataTable dtEmployee = new DataTable("Employee");

            dbAdapter.Fill(dtEmployee);

            return dtEmployee;
        }

        public DataTable GetUpdateTrack(int empID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetHREmployee_UpdateTrack", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", empID);
            
            DataTable dtupdateTrack = new DataTable("EmployeeUpdateTrack");

            dbAdapter.Fill(dtupdateTrack);

            return dtupdateTrack;
        }

        public void DeleteEmployee(Int32 iD)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteEmployee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nID", iD);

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


            /*Input Parameters*/

            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployee.EmployeeID);
            //dbCom.Parameters.AddWithValue("@p_nCandidateID",objEmployee.CandidateID);
            dbCom.Parameters.AddWithValue("@p_byTitleID", objEmployee.TitleID);
            dbCom.Parameters.AddWithValue("@p_strEmployeeName", objEmployee.EmployeeName);
            dbCom.Parameters.AddWithValue("@p_strEmpCNIC", objEmployee.EmpCNIC);
            if (objEmployee.CNICIssueDate.HasValue)
                dbCom.Parameters.AddWithValue("@p_dtCNICIssueDate", objEmployee.CNICIssueDate);
            else
                dbCom.Parameters.AddWithValue("@p_dtCNICIssueDate", DBNull.Value);
            if (objEmployee.CNICExpiryDate.HasValue)
                dbCom.Parameters.AddWithValue("@p_dtCNICExpiryDate", objEmployee.CNICExpiryDate);
            else
                dbCom.Parameters.AddWithValue("@p_dtCNICExpiryDate", DBNull.Value);
            dbCom.Parameters.AddWithValue("@p_byRelatioshipId", objEmployee.RelatioshipId);
            dbCom.Parameters.AddWithValue("@p_strFatherOrHusbandName", objEmployee.FatherOrHusbandName);
            dbCom.Parameters.AddWithValue("@p_strFatherOrHusbandCNIC", objEmployee.FatherOrHusbandCNIC);
            dbCom.Parameters.AddWithValue("@p_byGenderId", objEmployee.GenderId);
            if (objEmployee.DoBirth.HasValue)
                dbCom.Parameters.AddWithValue("@p_dtDoBirth", objEmployee.DoBirth);
            else
                dbCom.Parameters.AddWithValue("@p_dtDoBirth", DBNull.Value);
            dbCom.Parameters.AddWithValue("@p_strPlaceOBirth", objEmployee.PlaceOBirth);
            dbCom.Parameters.AddWithValue("@p_byMaritalStatus", objEmployee.MaritalStatus);
            dbCom.Parameters.AddWithValue("@p_byNationalityID", objEmployee.NationalityID);
            dbCom.Parameters.AddWithValue("@p_bIsDualNational", objEmployee.IsDualNational);
            dbCom.Parameters.AddWithValue("@p_byDualNationalityID", objEmployee.DualNationalityID);
            dbCom.Parameters.AddWithValue("@p_byReligionID", objEmployee.ReligionID);
            dbCom.Parameters.AddWithValue("@p_byBloodID", objEmployee.BloodID);
            dbCom.Parameters.AddWithValue("@p_byDepartmentID", objEmployee.DepartmentID);
            dbCom.Parameters.AddWithValue("@p_byLocationID", objEmployee.LocationID);
            dbCom.Parameters.AddWithValue("@p_nDesignationID", objEmployee.DesignationID);
            dbCom.Parameters.AddWithValue("@p_byStatusID", objEmployee.StatusID);
            dbCom.Parameters.AddWithValue("@p_dtStatusdate", objEmployee.Statusdate);
            dbCom.Parameters.AddWithValue("@p_byEmployementTypeID", objEmployee.EmployementTypeID);
            dbCom.Parameters.AddWithValue("@p_byGradeID", objEmployee.GradeID);
            dbCom.Parameters.AddWithValue("@p_nHODID", objEmployee.HODID);
            dbCom.Parameters.AddWithValue("@p_nManagerID", objEmployee.ManagerID);
            dbCom.Parameters.AddWithValue("@p_dtDateOfJoining", objEmployee.DateOfJoining);
            dbCom.Parameters.AddWithValue("@p_byProbationPeriodID", objEmployee.ProbationPeriodID);
            dbCom.Parameters.AddWithValue("@p_dtDateofConfirmation", objEmployee.DateofConfirmation);
            //dbCom.Parameters.AddWithValue("@p_bIsActive",objEmployee.IsActive);
            //dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objEmployee.CreatedOn);
            //dbCom.Parameters.AddWithValue("@p_nSessionID_Create",objEmployee.SessionID_Create);
            dbCom.Parameters.AddWithValue("@p_nSessionID_Update", objEmployee.SessionID_Update);
            //dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objEmployee.UpdatedOn);
            //dbCom.Parameters.AddWithValue("@p_bIsPG",objEmployee.IsPG);
            dbCom.Parameters.AddWithValue("@p_strPmdcNo", objEmployee.PmdcNo);
            dbCom.Parameters.AddWithValue("@p_nOrganizationId", objEmployee.OrganizationID);
            if (objEmployee.EmployementTypeID == 3)
            {
                dbCom.Parameters.AddWithValue("@p_dtContractStartDate", objEmployee.ContractStartDate);
                dbCom.Parameters.AddWithValue("@p_dtContractEndDate", objEmployee.ContractEndDate);
            }
            else
            {
                dbCom.Parameters.AddWithValue("@p_dtContractStartDate", DBNull.Value);
                dbCom.Parameters.AddWithValue("@p_dtContractEndDate", DBNull.Value);
            }

            dbCom.Parameters.AddWithValue("@p_bySubDepartmentID", objEmployee.SubDepartmentID);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void SaveImageinDB(int empID, byte[] image)

        {

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand cmd = new SqlCommand("usp_saveEmployeeImageInRegisteration", dbConn);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@employeeID", empID);
                cmd.Parameters.AddWithValue("@Image", image);
                dbConn.Open();
                cmd.ExecuteNonQuery();
                dbConn.Close();
            }
            catch (Exception)
            {
                //myMessageBox msg = new myMessageBox("\nNo Image was selected\nImage not Saved", false);
                //msg.ShowDialog();
            }


        }

        public int GetLastRowCount()
        {
            int lastRowCount = 0;
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

            SqlCommand cmd = new SqlCommand("GetHRLastRowCount", dbConn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter lastRowCountParameter = new SqlParameter();
            lastRowCountParameter.ParameterName = "@LastRowCount";
            lastRowCountParameter.SqlDbType = SqlDbType.Int;
            lastRowCountParameter.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(lastRowCountParameter);

            dbConn.Open();
            cmd.ExecuteNonQuery();
            dbConn.Close();

            // Get the last row count from the output parameter
            lastRowCount = (int)lastRowCountParameter.Value;
            int lastEMPID = Convert.ToInt32(new HRHRMasterDataDB().GetHRMasterData("EmployeeCount").Value);


            return lastRowCount + lastEMPID + 1;
        }

        #endregion


    }
}
