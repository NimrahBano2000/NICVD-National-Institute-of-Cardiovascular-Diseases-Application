/***************************************************************************************
'*
'*      Class Name         :    SecurityManagerDB
'*      Class Description  :    Provides the Entity Level Functionality of table SecurityManagerDB
'*      Task Owned By      :    AZADAR
'*      Creation Date      :   26/02/2020 11:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Utilities;
namespace Security
{
    public class SecurityManagerDB
    {
        #region  Attributes

        
        SecurityManager Mainobj = new SecurityManager();
        static DataTable dtMenuRights = new DataTable();
        #endregion

        #region  Constructors

        public SecurityManagerDB(SecurityManager obj)
        {
            Mainobj = obj;
        }
        public void SetMenuRights(DataTable dtNewMenuRights)
        {
            dtMenuRights = dtNewMenuRights;
        }
        public SecurityManagerDB()
        {

        }

        #endregion

        #region  Properties

        #endregion

        #region  Methods

        public void InsertEmployeeRights(SecurityManager objEmployeeRights)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertEmployeeRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_bRghtInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_bRghtDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_bRghtPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_strApplicationId", objEmployeeRights.ApplicationId);
            dbCom.Parameters.AddWithValue("@p_strComputerId", objEmployeeRights.ComputerId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public SecurityManager GetEmployeeRights(Int32 rightsID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetEmployeeRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", rightsID);

            /*Output Parameters*/
            SqlParameter pEmployeeID = new SqlParameter();
            pEmployeeID.ParameterName = "@p_nEmployeeID";
            pEmployeeID.SqlDbType = SqlDbType.Int;
            pEmployeeID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pEmployeeID);

            SqlParameter pMenuItemId = new SqlParameter();
            pMenuItemId.ParameterName = "@p_nMenuItemId";
            pMenuItemId.SqlDbType = SqlDbType.Int;
            pMenuItemId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pMenuItemId);

            SqlParameter pRghtInsert = new SqlParameter();
            pRghtInsert.ParameterName = "@p_bRghtInsert";
            pRghtInsert.SqlDbType = SqlDbType.Bit;
            pRghtInsert.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtInsert);

            SqlParameter pRghtUpdate = new SqlParameter();
            pRghtUpdate.ParameterName = "@p_bRghtUpdate";
            pRghtUpdate.SqlDbType = SqlDbType.Bit;
            pRghtUpdate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtUpdate);

            SqlParameter pRghtDelete = new SqlParameter();
            pRghtDelete.ParameterName = "@p_bRghtDelete";
            pRghtDelete.SqlDbType = SqlDbType.Bit;
            pRghtDelete.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtDelete);

            SqlParameter pRghtPrint = new SqlParameter();
            pRghtPrint.ParameterName = "@p_bRghtPrint";
            pRghtPrint.SqlDbType = SqlDbType.Bit;
            pRghtPrint.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtPrint);

            SqlParameter pRghtSuperUser = new SqlParameter();
            pRghtSuperUser.ParameterName = "@p_bRghtSuperUser";
            pRghtSuperUser.SqlDbType = SqlDbType.Bit;
            pRghtSuperUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSuperUser);

            SqlParameter pRghtUser = new SqlParameter();
            pRghtUser.ParameterName = "@p_bRghtUser";
            pRghtUser.SqlDbType = SqlDbType.Bit;
            pRghtUser.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtUser);

            SqlParameter pRghtAdmin = new SqlParameter();
            pRghtAdmin.ParameterName = "@p_bRghtAdmin";
            pRghtAdmin.SqlDbType = SqlDbType.Bit;
            pRghtAdmin.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtAdmin);

            SqlParameter pRghtSpecial = new SqlParameter();
            pRghtSpecial.ParameterName = "@p_bRghtSpecial";
            pRghtSpecial.SqlDbType = SqlDbType.Bit;
            pRghtSpecial.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRghtSpecial);

            SqlParameter pApplicationId = new SqlParameter();
            pApplicationId.ParameterName = "@p_strApplicationId";
            pApplicationId.SqlDbType = SqlDbType.VarChar;
            pApplicationId.Size = 50;
            pApplicationId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pApplicationId);

            SqlParameter pComputerId = new SqlParameter();
            pComputerId.ParameterName = "@p_strComputerId";
            pComputerId.SqlDbType = SqlDbType.VarChar;
            pComputerId.Size = 50;
            pComputerId.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pComputerId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            SecurityManager objEmployeeRights = new SecurityManager();

            objEmployeeRights.EmployeeID = Int32.Parse(pEmployeeID.Value.ToString());
            objEmployeeRights.MenuItemId = Int32.Parse(pMenuItemId.Value.ToString());
            objEmployeeRights.RghtInsert = Boolean.Parse(pRghtInsert.Value.ToString());
            objEmployeeRights.RghtUpdate = Boolean.Parse(pRghtUpdate.Value.ToString());
            objEmployeeRights.RghtDelete = Boolean.Parse(pRghtDelete.Value.ToString());
            objEmployeeRights.RghtPrint = Boolean.Parse(pRghtPrint.Value.ToString());
            objEmployeeRights.RghtSuperUser = Boolean.Parse(pRghtSuperUser.Value.ToString());
            objEmployeeRights.RghtUser = Boolean.Parse(pRghtUser.Value.ToString());
            objEmployeeRights.RghtAdmin = Boolean.Parse(pRghtAdmin.Value.ToString());
            objEmployeeRights.RghtSpecial = Boolean.Parse(pRghtSpecial.Value.ToString());
            objEmployeeRights.ApplicationId = Int32.Parse(pApplicationId.Value.ToString());
            objEmployeeRights.ComputerId = Int32.Parse(pComputerId.Value.ToString());
            objEmployeeRights.RightsID = rightsID;

            return objEmployeeRights;
        }

        public DataTable GetAllEmployeeRights(object rightsID, object employeeID, object menuItemId, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object applicationId, object computerId)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeRights", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            if (applicationId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strApplicationId", applicationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strApplicationId", System.DBNull.Value);
            }
            if (computerId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerId", computerId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerId", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            return dtEmployeeRights;
        }

        public DataTable GetAllEmployeeRights(object rightsID, object employeeID, object menuItemId, object rghtInsert, object rghtUpdate, object rghtDelete, object rghtPrint, object rghtSuperUser, object rghtUser, object rghtAdmin, object rghtSpecial, object applicationId, object computerId)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllEmployeeRights", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (rightsID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", rightsID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nRightsID", System.DBNull.Value);
            }
            if (employeeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", employeeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nEmployeeID", System.DBNull.Value);
            }
            if (menuItemId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", menuItemId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nMenuItemId", System.DBNull.Value);
            }
            if (rghtInsert != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", rghtInsert);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtInsert", System.DBNull.Value);
            }
            if (rghtUpdate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", rghtUpdate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUpdate", System.DBNull.Value);
            }
            if (rghtDelete != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", rghtDelete);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtDelete", System.DBNull.Value);
            }
            if (rghtPrint != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", rghtPrint);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtPrint", System.DBNull.Value);
            }
            //
            if (rghtSuperUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", rghtSuperUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSuperUser", System.DBNull.Value);
            }


            if (rghtUser != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", rghtUser);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtUser", System.DBNull.Value);
            }


            if (rghtAdmin != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", rghtAdmin);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtAdmin", System.DBNull.Value);
            }

            if (rghtSpecial != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", rghtSpecial);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bRghtSpecial", System.DBNull.Value);
            }

            if (applicationId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strApplicationId", applicationId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strApplicationId", System.DBNull.Value);
            }
            if (computerId != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerId", computerId);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strComputerId", System.DBNull.Value);
            }

            DataTable dtEmployeeRights = new DataTable("EmployeeRights");

            dbAdapter.Fill(dtEmployeeRights);

            return dtEmployeeRights;
        }
        
        public void DeleteEmployeeRights(Int32 rightsID)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_DeleteEmployeeRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", rightsID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateEmployeeRights(SecurityManager objEmployeeRights)
        {

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateEmployeeRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nRightsID", objEmployeeRights.RightsID);
            dbCom.Parameters.AddWithValue("@p_nEmployeeID", objEmployeeRights.EmployeeID);
            dbCom.Parameters.AddWithValue("@p_nMenuItemId", objEmployeeRights.MenuItemId);
            dbCom.Parameters.AddWithValue("@p_bRghtInsert", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_bRghtUpdate", objEmployeeRights.RghtUpdate);
            dbCom.Parameters.AddWithValue("@p_bRghtDelete", objEmployeeRights.RghtDelete);
            dbCom.Parameters.AddWithValue("@p_bRghtPrint", objEmployeeRights.RghtPrint);
            dbCom.Parameters.AddWithValue("@p_bRghtSuperUser", objEmployeeRights.RghtSuperUser);
            dbCom.Parameters.AddWithValue("@p_bRghtUser", objEmployeeRights.RghtUser);
            dbCom.Parameters.AddWithValue("@p_bRghtAdmin", objEmployeeRights.RghtAdmin);
            dbCom.Parameters.AddWithValue("@p_bRghtSpecial", objEmployeeRights.RghtSpecial);
            dbCom.Parameters.AddWithValue("@p_strApplicationId", objEmployeeRights.ApplicationId);
            dbCom.Parameters.AddWithValue("@p_strComputerId", objEmployeeRights.ComputerId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        #endregion


        public bool CanInsert(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanInsertRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanUpdate(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanUpdateRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            if (!dbConn.State.HasFlag(ConnectionState.Open)) 
                dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }


        public bool CanUpdateWithoutPCRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanUpdateWithoutPCRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            if (!dbConn.State.HasFlag(ConnectionState.Open))
                dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool CanDelete(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanDeleteRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanPrint(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPrintRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if(int.Parse(pRightID.Value.ToString())==2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if(int.Parse(pRightID.Value.ToString())==1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return false;
                }
                else
                    return true;
            }
            else
                return false;
        }

        public bool CanView(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanViewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if(int.Parse(pRightID.Value.ToString())==2)
                {
                    //MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if(int.Parse(pRightID.Value.ToString())==1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool CanPreview(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPreviewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanQuery(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanQueryRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanExport(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanExportRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanPrintAfterPreview(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPrintRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanPreviews(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPreviewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                   // MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanPrints(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPrintRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                   // MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }

        public bool IsSuperUser(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_IsSuperUserRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                   // MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool IsUser(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_IsUserRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool IsAdmin(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_IsAdminRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                   // MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                   // MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool IsSpecial(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_IsSpecialRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    //MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                     MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool IsSpecial(Int32 EmployeeID, string ComputerID, int MenuItemID, bool IsviewMessage, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_IsSpecialRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    //MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    if(IsviewMessage==true)
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }


        public bool CanInsertRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("CanInsertRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanUpdateRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanUpdate", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanDeleteRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanDeleteRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanPrintRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPrintRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanViewRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanViewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }

        public bool CanViewMenus(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanViewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    //MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                   // MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;

            }
            else
                return false;
        }
        public bool CanPreviewRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPreviewRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanQueryRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanQueryRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanExportRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanExportRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        public bool CanPrintAfterPreviewRights(Int32 EmployeeID, string ComputerID, int MenuItemID, int BranchID)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_CanPrintRights", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@EmployeeID", EmployeeID);
            dbCom.Parameters.AddWithValue("ComputerCode", ComputerID);
            dbCom.Parameters.AddWithValue("@MenuItemCode", MenuItemID);
            dbCom.Parameters.AddWithValue("@BranchID", BranchID);
            /*Output Parameters*/
            SqlParameter pRightID = new SqlParameter();
            pRightID.ParameterName = "@RightID";
            pRightID.SqlDbType = SqlDbType.Int;
            pRightID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRightID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            if (pRightID.Value != DBNull.Value)
            {
                if (int.Parse(pRightID.Value.ToString()) == 2)
                {
                    MessageBox.Show("Accessibility Error, Contact your Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                    return false;
                }
                else if (int.Parse(pRightID.Value.ToString()) == 1)
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                else
                    return true;
            }
            else
                return false;
        }
        
        public void UpdateLov(int lovID, string filterCondition)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();


            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateLov1", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nLovID", lovID);
            //dbCom.Parameters.AddWithValue("@p_strTagName", objEmployeeRights.EmployeeID);
            //dbCom.Parameters.AddWithValue("@p_strTitle", objEmployeeRights.MenuItemId);
            //dbCom.Parameters.AddWithValue("@p_strSelectStatement", objEmployeeRights.RghtInsert);
            dbCom.Parameters.AddWithValue("@p_strFilterCondition", filterCondition);
            //dbCom.Parameters.AddWithValue("@p_strGroupBy", objEmployeeRights.RghtDelete);
            //dbCom.Parameters.AddWithValue("@p_strOrderBy", objEmployeeRights.RghtPrint);
            //dbCom.Parameters.AddWithValue("@p_strReturnColumn", objEmployeeRights.ApplicationId);
            //dbCom.Parameters.AddWithValue("@p_strGridProperty", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_strGridMethod", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_strRemarks", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_strInsertedBy", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_dtInsertedOn", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_strEditedBy", objEmployeeRights.ComputerId);
            //dbCom.Parameters.AddWithValue("@p_dtEditedOn", objEmployeeRights.ComputerId);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }


        public void UpdateLov(int lovID, string TagName, string Title, string SelectStatement, string filterCondition, string GroupBy, string OrderBy, string ReturnColumn, string GridProperty, string GridMethod, string Remarks, bool Deleted)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();

            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateLov1", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nLovID", lovID);
            //dbCom.Parameters.AddWithValue("@p_strTagName", TagName);
            //dbCom.Parameters.AddWithValue("@p_strTitle", Title);
            //dbCom.Parameters.AddWithValue("@p_strSelectStatement", SelectStatement);
            dbCom.Parameters.AddWithValue("@p_strFilterCondition", filterCondition);
            //dbCom.Parameters.AddWithValue("@p_strGroupBy", objEmployeeRights.GroupBy);
            //dbCom.Parameters.AddWithValue("@p_strOrderBy", objEmployeeRights.OrderBy);
            //dbCom.Parameters.AddWithValue("@p_strReturnColumn", objEmployeeRights.ReturnColumn);
            //dbCom.Parameters.AddWithValue("@p_strGridProperty", objEmployeeRights.GridProperty);
            //dbCom.Parameters.AddWithValue("@p_strGridMethod", objEmployeeRights.GridMethod);
            //dbCom.Parameters.AddWithValue("@p_strRemarks", objEmployeeRights.Remarks);
            //dbCom.Parameters.AddWithValue("@p_bDeleted", objEmployeeRights.Deleted);
           

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        

    }
}