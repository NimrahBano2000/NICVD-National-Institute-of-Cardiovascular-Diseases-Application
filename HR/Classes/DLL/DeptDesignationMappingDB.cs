using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class DeptDesignationMappingDB
    {
        #region  Attributes 
        SqlConnection dbConn = Connection.HMSConnection;
	#endregion 

	#region  Constructors 

		public DeptDesignationMappingDB()
		{

		}

	#endregion 

	#region  Properties 

	#endregion 

	#region  Methods 

		public void InsertDeptDesignationMapping(DeptDesignationMapping objDeptDesignationMapping)
		{
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
         
			SqlCommand dbCom=new SqlCommand("usp_InsertDeptDesignationMapping", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nDesignationId",objDeptDesignationMapping.DesignationId);
			dbCom.Parameters.Add("@p_nDepartmentId",objDeptDesignationMapping.DepartmentId);
			dbCom.Parameters.Add("@p_nApprovedPositions",objDeptDesignationMapping.ApprovedPositions);
			dbCom.Parameters.Add("@p_bisActive",objDeptDesignationMapping.IsActive);
			dbCom.Parameters.Add("@p_dtCreatedOn",objDeptDesignationMapping.CreatedOn);
			dbCom.Parameters.Add("@p_nCreatedBy",objDeptDesignationMapping.CreatedBy);
			dbCom.Parameters.Add("@p_strInsertedTerminal",objDeptDesignationMapping.InsertedTerminal);
			dbCom.Parameters.Add("@p_strInsertedTerminalIP",objDeptDesignationMapping.InsertedTerminalIP);
			


				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

		}

		public DeptDesignationMapping GetDeptDesignationMapping(Int16 id)
		{
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
         
			SqlCommand dbCom=new SqlCommand("usp_GetDeptDesignationMapping", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);

 /*Output Parameters*/
			SqlParameter pDesignationId=new SqlParameter();
			pDesignationId.ParameterName="@p_nDesignationId";
			pDesignationId.SqlDbType = SqlDbType.Int;
			pDesignationId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDesignationId);

			SqlParameter pDepartmentId=new SqlParameter();
			pDepartmentId.ParameterName="@p_nDepartmentId";
			pDepartmentId.SqlDbType = SqlDbType.Int;
			pDepartmentId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDepartmentId);

			//SqlParameter pDivisionId=new SqlParameter();
			//pDivisionId.ParameterName="@p_nDivisionId";
			//pDivisionId.SqlDbType = SqlDbType.Int;
			//pDivisionId.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pDivisionId);

			SqlParameter pApprovedPositions=new SqlParameter();
			pApprovedPositions.ParameterName="@p_nApprovedPositions";
			pApprovedPositions.SqlDbType = SqlDbType.Int;
			pApprovedPositions.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pApprovedPositions);

			SqlParameter pisActive=new SqlParameter();
			pisActive.ParameterName="@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

			//SqlParameter pCreatedOn=new SqlParameter();
			//pCreatedOn.ParameterName="@p_dtCreatedOn";
			//pCreatedOn.SqlDbType = SqlDbType.DateTime;
			//pCreatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedOn);

			//SqlParameter pCreatedBy=new SqlParameter();
			//pCreatedBy.ParameterName="@p_nCreatedBy";
			//pCreatedBy.SqlDbType = SqlDbType.Int;
			//pCreatedBy.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pCreatedBy);

			//SqlParameter pInsertedTerminal=new SqlParameter();
			//pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			//pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminal.Size = 25;
			//pInsertedTerminal.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminal);

			//SqlParameter pInsertedTerminalIP=new SqlParameter();
			//pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			//pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminalIP.Size = 25;
			//pInsertedTerminalIP.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminalIP);

			//SqlParameter pUpdatedOn=new SqlParameter();
			//pUpdatedOn.ParameterName="@p_dtUpdatedOn";
			//pUpdatedOn.SqlDbType = SqlDbType.DateTime;
			//pUpdatedOn.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedOn);

			//SqlParameter pUpdatedBy=new SqlParameter();
			//pUpdatedBy.ParameterName="@p_nUpdatedBy";
			//pUpdatedBy.SqlDbType = SqlDbType.Int;
			//pUpdatedBy.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedBy);

			//SqlParameter pUpdatedTerminal=new SqlParameter();
			//pUpdatedTerminal.ParameterName="@p_strUpdatedTerminal";
			//pUpdatedTerminal.SqlDbType = SqlDbType.VarChar;
			//pUpdatedTerminal.Size = 25;
			//pUpdatedTerminal.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedTerminal);

			//SqlParameter pUpdatedTerminalIP=new SqlParameter();
			//pUpdatedTerminalIP.ParameterName="@p_strUpdatedTerminalIP";
			//pUpdatedTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pUpdatedTerminalIP.Size = 25;
			//pUpdatedTerminalIP.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pUpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			DeptDesignationMapping objDeptDesignationMapping = new DeptDesignationMapping();

			objDeptDesignationMapping.DesignationId = Int32.Parse(pDesignationId.Value.ToString());
			objDeptDesignationMapping.DepartmentId = Int32.Parse(pDepartmentId.Value.ToString());
			//objDeptDesignationMapping.DivisionId = Int32.Parse(pDivisionId.Value.ToString());
			objDeptDesignationMapping.ApprovedPositions = Int32.Parse(pApprovedPositions.Value.ToString());
			objDeptDesignationMapping.IsActive = Boolean.Parse(pisActive.Value.ToString());
			//objDeptDesignationMapping.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			//objDeptDesignationMapping.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			//objDeptDesignationMapping.InsertedTerminal = pInsertedTerminal.Value.ToString();
			//objDeptDesignationMapping.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			//objDeptDesignationMapping.UpdatedOn = DateTime.Parse(pUpdatedOn.Value.ToString());
			//objDeptDesignationMapping.UpdatedBy = Int32.Parse(pUpdatedBy.Value.ToString());
			//objDeptDesignationMapping.UpdatedTerminal = pUpdatedTerminal.Value.ToString();
			//objDeptDesignationMapping.UpdatedTerminalIP = pUpdatedTerminalIP.Value.ToString();
			objDeptDesignationMapping.Id = id;

			return objDeptDesignationMapping;
		}

		public DataTable GetAllDeptDesignationMapping(object id=null, object designationId=null, object departmentId=null)
		{
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
           
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllDeptDesignationMapping", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nId",System.DBNull.Value);
			}
			if(designationId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationId",designationId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDesignationId",System.DBNull.Value);
			}
			if(departmentId!=null)
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId",departmentId);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.Add("@p_nDepartmentId",System.DBNull.Value);
			}
			

			DataTable dtDeptDesignationMapping=new DataTable("DeptDesignationMapping");

			dbAdapter.Fill(dtDeptDesignationMapping);

			return dtDeptDesignationMapping;
		}

		public void ChangeActiveDeptDesignationMapping(DeptDesignationMapping objDeptDesignationMapping, bool active, int id)
		{
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
           
			SqlCommand dbCom=new SqlCommand("usp_DeleteDeptDesignationMapping", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",id);
			dbCom.Parameters.Add("@active",active);

            dbCom.Parameters.Add("@p_nUpdatedBy",objDeptDesignationMapping.UpdatedBy);
            dbCom.Parameters.Add("@p_strUpdatedTerminal",objDeptDesignationMapping.UpdatedTerminal);
            dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objDeptDesignationMapping.UpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateDeptDesignationMapping(DeptDesignationMapping objDeptDesignationMapping)
		{
			 if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
          
			SqlCommand dbCom=new SqlCommand("usp_UpdateDeptDesignationMapping", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


 /*Input Parameters*/
			dbCom.Parameters.Add("@p_nId",objDeptDesignationMapping.Id);
			dbCom.Parameters.Add("@p_nDesignationId",objDeptDesignationMapping.DesignationId);
			dbCom.Parameters.Add("@p_nDepartmentId",objDeptDesignationMapping.DepartmentId);
			
			dbCom.Parameters.Add("@p_nApprovedPositions",objDeptDesignationMapping.ApprovedPositions);
			dbCom.Parameters.Add("@p_bisActive",objDeptDesignationMapping.IsActive);
			
			dbCom.Parameters.Add("@p_dtUpdatedOn",objDeptDesignationMapping.UpdatedOn);
			dbCom.Parameters.Add("@p_nUpdatedBy",objDeptDesignationMapping.UpdatedBy);
			dbCom.Parameters.Add("@p_strUpdatedTerminal",objDeptDesignationMapping.UpdatedTerminal);
			dbCom.Parameters.Add("@p_strUpdatedTerminalIP",objDeptDesignationMapping.UpdatedTerminalIP);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

	#endregion 

    }
}
