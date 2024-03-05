using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class PurchaseCommitteeDB
    {
        public PurchaseCommittee GetPurchaseCommittee(Int32 id)
        {

            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetPurchaseCommittee", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nid", id);

            /*Output Parameters*/
            SqlParameter pCommitteeType = new SqlParameter();
            pCommitteeType.ParameterName = "@p_strCommitteeType";
            pCommitteeType.SqlDbType = SqlDbType.VarChar;
            pCommitteeType.Size = 50;
            pCommitteeType.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCommitteeType);

            SqlParameter pItemCategory = new SqlParameter();
            pItemCategory.ParameterName = "@p_strItemCategory";
            pItemCategory.SqlDbType = SqlDbType.VarChar;
            pItemCategory.Size = 15;
            pItemCategory.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pItemCategory);

            SqlParameter pisActive = new SqlParameter();
            pisActive.ParameterName = "@p_bisActive";
            pisActive.SqlDbType = SqlDbType.Bit;
            pisActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisActive);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            PurchaseCommittee objPurchaseCommittee = new PurchaseCommittee();

            objPurchaseCommittee.CommitteeType = pCommitteeType.Value.ToString();
            if (pItemCategory.Value.Equals(DBNull.Value))
            {
                objPurchaseCommittee.ItemCategory = "";
            }
            else
            {
                objPurchaseCommittee.ItemCategory = pItemCategory.Value.ToString();
            }
                
            objPurchaseCommittee.IsActive = Boolean.Parse(pisActive.Value.ToString());
            objPurchaseCommittee.Id = id;

            return objPurchaseCommittee;
        }

        public DataTable GetAllPurchaseCommittee(int id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllPurchaseCommittee", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@committeeTypeID", id);
            

            DataTable dtPurchaseOrderDetailed = new DataTable("PurchaseOrderDetailed");
            dbAdapter.Fill(dtPurchaseOrderDetailed);
            return dtPurchaseOrderDetailed;
        }

	}
}
