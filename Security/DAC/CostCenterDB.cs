using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class CostCenterDB
    {
        #region  Attributes 

        SqlConnection dbConn = Utilities.Connection.HMSConnection;

	#endregion 
		
	#region  Properties 

	#endregion 

	#region  Methods 

		public void Insert_MasterCostCenter(CostCenter objAnce_MasterCostCenter)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_Insertance_MasterCostCenter", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_strCostCenterName",objAnce_MasterCostCenter.CostCenterName);
			dbCom.Parameters.AddWithValue("@p_strCode",objAnce_MasterCostCenter.Code);
			dbCom.Parameters.AddWithValue("@p_nDepartmentID",objAnce_MasterCostCenter.DepartmentID);
			dbCom.Parameters.AddWithValue("@p_nCreatedBy",objAnce_MasterCostCenter.CreatedBy);
			dbCom.Parameters.AddWithValue("@p_dtCreatedOn",objAnce_MasterCostCenter.CreatedOn);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminal",objAnce_MasterCostCenter.InsertedTerminal);
			dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP",objAnce_MasterCostCenter.InsertedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objAnce_MasterCostCenter.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objAnce_MasterCostCenter.BranchId);
			
            dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();
			
		}

		public CostCenter Get_MasterCostCenter(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_Getance_MasterCostCenter", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);

            /*Output Parameters*/
			SqlParameter pCostCenterName=new SqlParameter();
			pCostCenterName.ParameterName="@p_strCostCenterName";
			pCostCenterName.SqlDbType = SqlDbType.NVarChar;
			pCostCenterName.Size = 50;
			pCostCenterName.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCostCenterName);

			SqlParameter pCode=new SqlParameter();
			pCode.ParameterName="@p_strCode";
			pCode.SqlDbType = SqlDbType.NVarChar;
			pCode.Size = 5;
			pCode.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCode);

			SqlParameter pDepartmentID=new SqlParameter();
			pDepartmentID.ParameterName="@p_nDepartmentID";
			pDepartmentID.SqlDbType = SqlDbType.Int;
			pDepartmentID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pDepartmentID);

			SqlParameter pCreatedBy=new SqlParameter();
			pCreatedBy.ParameterName="@p_nCreatedBy";
			pCreatedBy.SqlDbType = SqlDbType.Int;
			pCreatedBy.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedBy);

			SqlParameter pCreatedOn=new SqlParameter();
			pCreatedOn.ParameterName="@p_dtCreatedOn";
			pCreatedOn.SqlDbType = SqlDbType.DateTime;
			pCreatedOn.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pCreatedOn);

			//SqlParameter pInsertedTerminal=new SqlParameter();
			//pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			//pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminal.Size = 50;
			//pInsertedTerminal.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminal);

			//SqlParameter pInsertedTerminalIP=new SqlParameter();
			//pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			//pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			//pInsertedTerminalIP.Size = 50;
			//pInsertedTerminalIP.Direction=ParameterDirection.Output;
			//dbCom.Parameters.Add(pInsertedTerminalIP);
			

			SqlParameter pIsActive=new SqlParameter();
			pIsActive.ParameterName="@p_bIsActive";
			pIsActive.SqlDbType = SqlDbType.Bit;
			pIsActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsActive);

			SqlParameter pBranchId=new SqlParameter();
			pBranchId.ParameterName="@p_nBranchId";
			pBranchId.SqlDbType = SqlDbType.Int;
			pBranchId.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

            CostCenter objAnce_MasterCostCenter = new CostCenter();

			objAnce_MasterCostCenter.CostCenterName = pCostCenterName.Value.ToString();
			objAnce_MasterCostCenter.Code = pCode.Value.ToString();
			objAnce_MasterCostCenter.DepartmentID = Int32.Parse(pDepartmentID.Value.ToString());
			objAnce_MasterCostCenter.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
			objAnce_MasterCostCenter.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
	        objAnce_MasterCostCenter.IsActive = Boolean.Parse(pIsActive.Value.ToString());
			objAnce_MasterCostCenter.BranchId = Int32.Parse(pBranchId.Value.ToString());
			objAnce_MasterCostCenter.Id = id;

			return objAnce_MasterCostCenter;
		}

		public DataTable GetAll_MasterCostCenter(object id=null, object departmentID=null,object isActive=null)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlDataAdapter dbAdapter=new SqlDataAdapter("usp_GetAllance_MasterCostCenter", dbConn);
			dbAdapter.SelectCommand.CommandType=CommandType.StoredProcedure;

			if(id!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",id);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nId",System.DBNull.Value);
			}
			
			if(departmentID!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID",departmentID);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nDepartmentID",System.DBNull.Value);
			}
			
			if(isActive!=null)
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",isActive);
			}
			else
			{
				dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bIsActive",System.DBNull.Value);
			}
			

			DataTable dtAnce_MasterCostCenter=new DataTable("Ance_MasterCostCenter");
			dbAdapter.Fill(dtAnce_MasterCostCenter);

			return dtAnce_MasterCostCenter;
		}

		public void Delete_MasterCostCenter(Int32 id)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_Deleteance_MasterCostCenter", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",id);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();
		}

		public void UpdateAnce_MasterCostCenter(CostCenter objAnce_MasterCostCenter)
		{
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
			SqlCommand dbCom=new SqlCommand("usp_Updateance_MasterCostCenter", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.AddWithValue("@p_nId",objAnce_MasterCostCenter.Id);
			dbCom.Parameters.AddWithValue("@p_strCostCenterName",objAnce_MasterCostCenter.CostCenterName);
			dbCom.Parameters.AddWithValue("@p_strCode",objAnce_MasterCostCenter.Code);
			dbCom.Parameters.AddWithValue("@p_nDepartmentID",objAnce_MasterCostCenter.DepartmentID);
			dbCom.Parameters.AddWithValue("@p_nUpdatedBy",objAnce_MasterCostCenter.UpdatedBy);
			dbCom.Parameters.AddWithValue("@p_dtUpdatedOn",objAnce_MasterCostCenter.UpdatedOn);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal",objAnce_MasterCostCenter.UpdatedTerminal);
			dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP",objAnce_MasterCostCenter.UpdatedTerminalIP);
			dbCom.Parameters.AddWithValue("@p_bIsActive",objAnce_MasterCostCenter.IsActive);
			dbCom.Parameters.AddWithValue("@p_nBranchId",objAnce_MasterCostCenter.BranchId);

			dbConn.Open();
			dbCom.ExecuteNonQuery();
			dbConn.Close();

		}

	#endregion 
    }
}
