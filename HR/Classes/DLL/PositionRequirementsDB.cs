using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS
{
    public class PositionRequirementsDB
    {
        #region  Attributes 

		private SqlConnection m_strconnection = null;

	    #endregion 

	#region  Constructors 

		public PositionRequirementsDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertPositionRequirements(
            PositionRequirements objPositionRequirements,
            RadCheckedDropDownList qualificationList,
            RadCheckedDropDownList diplomaList,
            RadCheckedDropDownList certificateList
            )
		{
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom=new SqlCommand("usp_InsertPositionRequirements", dbConn);
                dbCom.CommandType=CommandType.StoredProcedure;
				
                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_nDeptID",objPositionRequirements.DeptID);
                dbCom.Parameters.AddWithValue("@p_nDesignationID",objPositionRequirements.DesignationID);
                dbCom.Parameters.AddWithValue("@p_nEmploymentTypeID",objPositionRequirements.EmploymentTypeID);
                dbCom.Parameters.AddWithValue("@p_nGradeID",objPositionRequirements.GradeID);
                dbCom.Parameters.AddWithValue("@p_byNoOfPositions",objPositionRequirements.NoOfPositions);
                dbCom.Parameters.AddWithValue("@p_strCriteria",objPositionRequirements.Criteria);
                dbCom.Parameters.AddWithValue("@p_bIsPGPosition",objPositionRequirements.IsPGPosition);
                dbCom.Parameters.AddWithValue("@p_strTerminal",objPositionRequirements.Terminal);
                dbCom.Parameters.AddWithValue("@p_strTerminalIP",objPositionRequirements.TerminalIP);
                dbCom.Parameters.AddWithValue("@p_strCreatedBy",objPositionRequirements.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_nBranchId",objPositionRequirements.BranchId);
                dbCom.Parameters.AddWithValue("@p_bIsActive",objPositionRequirements.IsActive);

                /*Output Parameters*/
                SqlParameter pPosReqId=new SqlParameter();
                pPosReqId.ParameterName="@p_nPosReqId";
                pPosReqId.SqlDbType = SqlDbType.Int;
                pPosReqId.Direction=ParameterDirection.Output;
                dbCom.Parameters.Add(pPosReqId);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                PositionCertifiacteMapping Certifiacte = new PositionCertifiacteMapping();
                PositionQualificationMapping Qualification = new PositionQualificationMapping();
                PositionDiplomaMapping  Diploma = new PositionDiplomaMapping();
                PositionApprovalCycleDB approvalDB = new PositionApprovalCycleDB();

                Certifiacte.PosReqID= Qualification.PosReqID = Diploma.PosReqID = objPositionRequirements.PosReqId = Int32.Parse(pPosReqId.Value.ToString());
			    
				//Adding position mapping with qualifications
                foreach (var qualification in qualificationList.CheckedItems)
                {
                    Qualification.QualificationId = Convert.ToInt32(qualification.Value);
                    InsertPositionQualificationMapping(Qualification);
                
                }

                //Adding position mapping with certificate
                foreach (var certificate in certificateList.CheckedItems)
                {
                    Certifiacte.CertificateId = Convert.ToInt32(certificate.Value);
                    InsertPositionCertifiacteMapping(Certifiacte);
                
                }

                //Adding position mapping with diploma
                foreach (var diploma in diplomaList.CheckedItems)
                {
                    Diploma.DiplomaId = Convert.ToInt32(diploma.Value);
                    InsertPositionDiplomaMapping(Diploma);
                
                }

                //Adding into Approval Cycle
                approvalDB.InsertInitialApprovalCycle(objPositionRequirements.PosReqId, objPositionRequirements.BranchId);

                scope.Complete();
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

		public PositionRequirements GetPositionRequirements(Int32 posReqId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetPositionRequirements", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nPosReqId",posReqId);

            /*Output Parameters*/
			SqlParameter pDeptID=new SqlParameter();
			pDeptID.ParameterName="@p_nDeptID";
			pDeptID.SqlDbType = SqlDbType.Int;
			pDeptID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDeptID);

			SqlParameter pDesignationID=new SqlParameter();
			pDesignationID.ParameterName="@p_nDesignationID";
			pDesignationID.SqlDbType = SqlDbType.Int;
			pDesignationID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDesignationID);

			SqlParameter pEmploymentTypeID=new SqlParameter();
			pEmploymentTypeID.ParameterName="@p_nEmploymentTypeID";
			pEmploymentTypeID.SqlDbType = SqlDbType.Int;
			pEmploymentTypeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pEmploymentTypeID);

			SqlParameter pGradeID=new SqlParameter();
			pGradeID.ParameterName="@p_nGradeID";
			pGradeID.SqlDbType = SqlDbType.Int;
			pGradeID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGradeID);

			SqlParameter pNoOfPositions=new SqlParameter();
			pNoOfPositions.ParameterName="@p_byNoOfPositions";
			pNoOfPositions.SqlDbType = SqlDbType.TinyInt;
			pNoOfPositions.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pNoOfPositions);

			SqlParameter pCriteria=new SqlParameter();
			pCriteria.ParameterName="@p_strCriteria";
			pCriteria.SqlDbType = SqlDbType.VarChar;
			pCriteria.Size = 300;
			pCriteria.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCriteria);

			SqlParameter pIsPGPosition=new SqlParameter();
			pIsPGPosition.ParameterName="@p_bIsPGPosition";
			pIsPGPosition.SqlDbType = SqlDbType.Bit;
			pIsPGPosition.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsPGPosition);

			SqlParameter pTerminal=new SqlParameter();
			pTerminal.ParameterName="@p_strTerminal";
			pTerminal.SqlDbType = SqlDbType.VarChar;
			pTerminal.Size = 50;
			pTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminal);

			SqlParameter pTerminalIP=new SqlParameter();
			pTerminalIP.ParameterName="@p_strTerminalIP";
			pTerminalIP.SqlDbType = SqlDbType.VarChar;
			pTerminalIP.Size = 50;
			pTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pTerminalIP);

		

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_strCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.VarChar;
			pCreatedBy.Size = 50;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);
			
			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.SmallInt;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

			PositionRequirements objPositionRequirements = new PositionRequirements();

			objPositionRequirements.DeptID = Int32.Parse(pDeptID.Value.ToString());
			objPositionRequirements.DesignationID = Int32.Parse(pDesignationID.Value.ToString());
			objPositionRequirements.EmploymentTypeID = Int32.Parse(pEmploymentTypeID.Value.ToString());
			objPositionRequirements.GradeID = Int32.Parse(pGradeID.Value.ToString());
			objPositionRequirements.NoOfPositions = Byte.Parse(pNoOfPositions.Value.ToString());
			objPositionRequirements.Criteria = pCriteria.Value.ToString();
			objPositionRequirements.IsPGPosition = Boolean.Parse(pIsPGPosition.Value.ToString());
			objPositionRequirements.Terminal = pTerminal.Value.ToString();
			objPositionRequirements.TerminalIP = pTerminalIP.Value.ToString();
			
			objPositionRequirements.CreatedBy = Convert.ToInt32(pCreatedBy.Value);
			objPositionRequirements.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objPositionRequirements.BranchId = Convert.ToInt32(pBranchId.Value);
			objPositionRequirements.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objPositionRequirements.PosReqId = posReqId;

			return objPositionRequirements;
		}

		public DataTable GetAllPositionRequirements(
            object posReqId = null,
            object deptID = null,
            object designationID = null,
            object employmentTypeID = null,
            object gradeID = null,
            object isPGPosition = null,
            object isActive = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;

			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPositionRequirements", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(posReqId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqId",posReqId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqId",System.DBNull.Value);
			}
			if(deptID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID",deptID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDeptID",System.DBNull.Value);
			}
			if(designationID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID",designationID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDesignationID",System.DBNull.Value);
			}
			if(employmentTypeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmploymentTypeID",employmentTypeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmploymentTypeID",System.DBNull.Value);
			}
			if(gradeID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGradeID",gradeID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGradeID",System.DBNull.Value);
			}
			
			if(isPGPosition!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsPGPosition",isPGPosition);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsPGPosition",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}

			DataTable dtPositionRequirements=new DataTable("PositionRequirements");

			dbAdapter.Fill(dtPositionRequirements);

			return dtPositionRequirements;
		}

		public void DeletePositionRequirements(Int32 posReqId)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_DeletePositionRequirements", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nPosReqId",posReqId);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdatePositionRequirements(PositionRequirements objPositionRequirements)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_UpdatePositionRequirements", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nPosReqId",objPositionRequirements.PosReqId);
			dbCom.Parameters.AddWithValue("@p_nDeptID",objPositionRequirements.DeptID);
			dbCom.Parameters.AddWithValue("@p_nDesignationID",objPositionRequirements.DesignationID);
			dbCom.Parameters.AddWithValue("@p_nEmploymentTypeID",objPositionRequirements.EmploymentTypeID);
			dbCom.Parameters.AddWithValue("@p_nGradeID",objPositionRequirements.GradeID);
			dbCom.Parameters.AddWithValue("@p_byNoOfPositions",objPositionRequirements.NoOfPositions);
			dbCom.Parameters.AddWithValue("@p_strCriteria",objPositionRequirements.Criteria);
			dbCom.Parameters.AddWithValue("@p_bIsPGPosition",objPositionRequirements.IsPGPosition);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objPositionRequirements.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objPositionRequirements.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_strUpdatedBy",objPositionRequirements.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objPositionRequirements.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objPositionRequirements.BranchId);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objPositionRequirements.IsActive);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

        #region MappingTableMethods
        public void InsertPositionCertifiacteMapping(PositionCertifiacteMapping objPositionCertifiacteMapping)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertPositionCertifiacteMapping", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nPosReqID",objPositionCertifiacteMapping.PosReqID);
            dbCom.Parameters.AddWithValue("@p_nCertificateId",objPositionCertifiacteMapping.CertificateId);
            dbCom.Parameters.AddWithValue("@p_bisActive",objPositionCertifiacteMapping.IsActive);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy",objPositionCertifiacteMapping.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objPositionCertifiacteMapping.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objPositionCertifiacteMapping.InsertedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
         
        }

		public DataTable GetAllPositionCertifiacteMapping(object id = null, object posReqID = null, object certificateId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPositionCertifiacteMapping", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
			}
			if(posReqID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",posReqID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",System.DBNull.Value);
			}
			if(certificateId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCertificateId",certificateId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nCertificateId",System.DBNull.Value);
			}

			DataTable dtPositionCertifiacteMapping=new DataTable("PositionCertifiacteMapping");

			dbAdapter.Fill(dtPositionCertifiacteMapping);

			return dtPositionCertifiacteMapping;
		}

        public void InsertPositionDiplomaMapping(PositionDiplomaMapping objPositionDiplomaMapping)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertPositionDiplomaMapping", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nPosReqID",objPositionDiplomaMapping.PosReqID);
            dbCom.Parameters.AddWithValue("@p_nDiplomaId",objPositionDiplomaMapping.DiplomaId);
            dbCom.Parameters.AddWithValue("@p_bisActive",objPositionDiplomaMapping.IsActive);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy",objPositionDiplomaMapping.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objPositionDiplomaMapping.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objPositionDiplomaMapping.InsertedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
           
        }

		public DataTable GetAllPositionDiplomaMapping(object id = null, object posReqID = null, object diplomaId = null)
		{

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPositionDiplomaMapping", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
			}
			if(posReqID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",posReqID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",System.DBNull.Value);
			}
			if(diplomaId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDiplomaId",diplomaId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDiplomaId",System.DBNull.Value);
			}

			DataTable dtPositionDiplomaMapping=new DataTable("PositionDiplomaMapping");

			dbAdapter.Fill(dtPositionDiplomaMapping);

			return dtPositionDiplomaMapping;
		}

        public void InsertPositionQualificationMapping(PositionQualificationMapping objPositionQualificationMapping)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom=new SqlCommand("usp_InsertPositionQualificationMapping", dbConn);
            dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nPosReqID",objPositionQualificationMapping.PosReqID);
            dbCom.Parameters.AddWithValue("@p_nQualificationId",objPositionQualificationMapping.QualificationId);
            dbCom.Parameters.AddWithValue("@p_bisActive",objPositionQualificationMapping.IsActive);
            dbCom.Parameters.AddWithValue("@p_nCreatedBy",objPositionQualificationMapping.CreatedBy);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objPositionQualificationMapping.InsertedTerminal);
            dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objPositionQualificationMapping.InsertedTerminalIP);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
        }

		public DataTable GetAllPositionQualificationMapping(object id=null, object posReqID = null, object qualificationId = null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Connection.HMSConnection;
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllPositionQualificationMapping", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
			}
			if(posReqID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",posReqID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nPosReqID",System.DBNull.Value);
			}
			if(qualificationId!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nQualificationId",qualificationId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nQualificationId",System.DBNull.Value);
			}
		

			DataTable dtPositionQualificationMapping=new DataTable("PositionQualificationMapping");

			dbAdapter.Fill(dtPositionQualificationMapping);

			return dtPositionQualificationMapping;
		}



        

        #endregion

	#endregion 

    }
}
