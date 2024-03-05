
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Transactions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Security
{
    public class GRNMasterDB
    {
     
        #region  Constructors 

        public GRNMasterDB()
        {

        }

        #endregion

        #region  Properties 

        #endregion

        #region  Methods 
        //NEWLY ADDED BY SHAYAN ON 01-12-2023 FOR VALIDATION 
        public bool InsertGRNMaster(GRNMaster objGRNMaster, DataTable dt, bool isNormalGRN)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertGRNMaster", dbConn);

                dbCom.CommandType = CommandType.StoredProcedure;

                objGRNMaster.GrNO = GeneratedGRNumber();

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
                dbCom.Parameters.AddWithValue("@p_dtGrnDate", objGRNMaster.GrnDate);
                dbCom.Parameters.AddWithValue("@p_strInvoiceNo", objGRNMaster.InvoiceNo);
                dbCom.Parameters.AddWithValue("@p_dtInvoiceDate", objGRNMaster.InvoiceDate);
                dbCom.Parameters.AddWithValue("@p_strPONumber", objGRNMaster.PONumber);
                dbCom.Parameters.AddWithValue("@p_dtPODate", objGRNMaster.PODate);

                dbCom.Parameters.AddWithValue("@ReqNo", objGRNMaster.ReqNo);
                dbCom.Parameters.AddWithValue("@CostCenterID", objGRNMaster.CostCenterID);
                dbCom.Parameters.AddWithValue("@GSTAmount", objGRNMaster.GSTAmount);

                dbCom.Parameters.AddWithValue("@p_nSupplierID", objGRNMaster.SupplierID);
                dbCom.Parameters.AddWithValue("@p_nPayTermID", objGRNMaster.PayTermID);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNMaster.Remarks);
                dbCom.Parameters.AddWithValue("@p_strTotalAmount", objGRNMaster.TotalAmount);
                dbCom.Parameters.AddWithValue("@p_bisGRNPosted", objGRNMaster.IsGRNPosted);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objGRNMaster.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objGRNMaster.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objGRNMaster.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objGRNMaster.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objGRNMaster.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objGRNMaster.BranchID);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Updating Purchase Order balance Quantity if any
                POItemDetail PODetail = new POItemDetail();
                PODetail.PurchaseOrderNo = objGRNMaster.PONumber;
                POItemDetailDB PODetailDB = new POItemDetailDB();
                GRNDetail detailGRN = new GRNDetail();
                GRNDetailDB detailGRNDB = new GRNDetailDB();
                detailGRN.GrNO = objGRNMaster.GrNO;

                foreach (DataRow row in dt.Rows)
                {
                    int columnSum = dt.AsEnumerable()
                        .Where(rowValue => Convert.ToInt32(rowValue["column11"]) == Convert.ToInt32(row["column11"]))
                        .Sum(rowValue => Convert.ToInt32(rowValue["column5"]));

                    PODetail.ItemCode = detailGRN.ItemCode = row[11].ToString();
                    detailGRN.POQuantity = (int)Convert.ToDecimal(row[4]);
                    detailGRN.GRNQuantity = Convert.ToInt32(row[5]);
                    detailGRN.Discount = Convert.ToDecimal(row[10]);
                    detailGRN.Rate = Convert.ToDecimal(row[9]);
                    detailGRN.RetailPrice = Convert.ToDecimal(row[13]);
                    detailGRN.LotNo = row[8].ToString();
                    detailGRN.BatchNo = row[7].ToString();
                    if (row[6] != DBNull.Value)
                    {
                        detailGRN.ExpiryDate = Convert.ToDateTime(row[6]);
                    }
                    else detailGRN.ExpiryDate = DateTime.Today;


                    PODetail.POBalanceQty = Math.Abs(detailGRN.POQuantity - columnSum);//detailGRN.GRNQuantity);
                    PODetailDB.UpdatePOBalanceAgainstGRN(PODetail);
                    detailGRNDB.InsertGRNDetail(detailGRN);
                    //itemmas
                }

                #endregion

                scope.Complete();
                return true;
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }
            finally
            {
                scope.Dispose();
            }

        }

        //OLD CODE BY BAQAR
        //public void InsertGRNMaster(GRNMaster objGRNMaster, DataTable dt,bool isNormalGRN)
        //{
        //    var option = new TransactionOptions();
        //    var scope = new TransactionScope(TransactionScopeOption.Required, option);

        //    try
        //    {
        //        if (Connection.HMSConnection.State == ConnectionState.Open)
        //            Connection.HMSConnection.Close();
        //        SqlConnection dbConn = Utilities.Connection.HMSConnection;
        //        SqlCommand dbCom = new SqlCommand("usp_InsertGRNMaster", dbConn);

        //        dbCom.CommandType = CommandType.StoredProcedure;

        //        objGRNMaster.GrNO =  GeneratedGRNumber();

        //        /*Input Parameters*/
        //        dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
        //        dbCom.Parameters.AddWithValue("@p_dtGrnDate", objGRNMaster.GrnDate);
        //        dbCom.Parameters.AddWithValue("@p_strInvoiceNo", objGRNMaster.InvoiceNo);
        //        dbCom.Parameters.AddWithValue("@p_dtInvoiceDate", objGRNMaster.InvoiceDate);
        //        dbCom.Parameters.AddWithValue("@p_strPONumber", objGRNMaster.PONumber);
        //        dbCom.Parameters.AddWithValue("@p_dtPODate", objGRNMaster.PODate);

        //        dbCom.Parameters.AddWithValue("@ReqNo", objGRNMaster.ReqNo);
        //        dbCom.Parameters.AddWithValue("@CostCenterID", objGRNMaster.CostCenterID);
        //        dbCom.Parameters.AddWithValue("@GSTAmount", objGRNMaster.GSTAmount);

        //        dbCom.Parameters.AddWithValue("@p_nSupplierID", objGRNMaster.SupplierID);
        //        dbCom.Parameters.AddWithValue("@p_nPayTermID", objGRNMaster.PayTermID);
        //        dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNMaster.Remarks);
        //        dbCom.Parameters.AddWithValue("@p_strTotalAmount", objGRNMaster.TotalAmount);
        //        dbCom.Parameters.AddWithValue("@p_bisGRNPosted", objGRNMaster.IsGRNPosted);
        //        dbCom.Parameters.AddWithValue("@p_nCreatedBy", objGRNMaster.CreatedBy);
        //        dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objGRNMaster.CreatedOn);
        //        dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objGRNMaster.InsertedTerminal);
        //        dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objGRNMaster.InsertedTerminalIP);
        //        dbCom.Parameters.AddWithValue("@p_bisActive", objGRNMaster.IsActive);
        //        dbCom.Parameters.AddWithValue("@p_nBranchID", objGRNMaster.BranchID);

        //        dbConn.Open();
        //        dbCom.ExecuteNonQuery();
        //        dbConn.Close();

        //        #region Code For Updating Purchase Order balance Quantity if any
        //        POItemDetail PODetail = new POItemDetail();
        //        PODetail.PurchaseOrderNo = objGRNMaster.PONumber;
        //        POItemDetailDB PODetailDB = new POItemDetailDB();
        //        GRNDetail detailGRN = new GRNDetail();
        //        GRNDetailDB detailGRNDB = new GRNDetailDB();
        //        detailGRN.GrNO = objGRNMaster.GrNO;

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            int columnSum = dt.AsEnumerable()
        //                .Where(rowValue => Convert.ToInt32(rowValue["column10"]) == Convert.ToInt32(row["column10"]))
        //                .Sum(rowValue => Convert.ToInt32(rowValue["column5"]));

        //            PODetail.ItemCode = detailGRN.ItemCode = row[10].ToString();
        //            detailGRN.POQuantity = (int)Convert.ToDecimal(row[4]);
        //            detailGRN.GRNQuantity = Convert.ToInt32(row[5]);
        //            detailGRN.Rate = Convert.ToDecimal(row[9]);
        //            detailGRN.RetailPrice = Convert.ToDecimal(row[13]);
        //            detailGRN.LotNo = row[8].ToString();
        //            detailGRN.BatchNo = row[7].ToString();
        //            if (row[6] != DBNull.Value)
        //            {
        //                detailGRN.ExpiryDate = Convert.ToDateTime(row[6]);
        //            } else detailGRN.ExpiryDate = DateTime.Today;


        //            PODetail.POBalanceQty = Math.Abs(detailGRN.POQuantity - columnSum);//detailGRN.GRNQuantity);
        //            PODetailDB.UpdatePOBalanceAgainstGRN(PODetail);
        //            detailGRNDB.InsertGRNDetail(detailGRN);
        //            //itemmas
        //        }

        //        #endregion

        //        scope.Complete();
        //    }
        //    catch (Exception ex)
        //    {
        //        Helper.ErrorMessage(ex);
        //    }
        //    finally
        //    {
        //        scope.Dispose();
        //    }

        //}
        public void InsertGRNReturn(GRNReturn objGRNReturn, DataTable dt, string returnamount)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertGRNReturn", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGRNReturnNo", objGRNReturn.GRNReturnNo);
                dbCom.Parameters.AddWithValue("@p_strGRNo", objGRNReturn.GRNo);
                dbCom.Parameters.AddWithValue("@p_strPONumber", objGRNReturn.PONumber);
                dbCom.Parameters.AddWithValue("@p_nVendorID", objGRNReturn.VendorID);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNReturn.Remarks);
                dbCom.Parameters.AddWithValue("@ReturnAmount", returnamount);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objGRNReturn.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objGRNReturn.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objGRNReturn.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objGRNReturn.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisReturned", objGRNReturn.IsReturned);
                dbCom.Parameters.AddWithValue("@p_bisActive", objGRNReturn.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objGRNReturn.BranchID);

                /*Output Parameters*/
                SqlParameter pid = new SqlParameter();
                pid.ParameterName = "@p_nid";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                objGRNReturn.Id = Int32.Parse(pid.Value.ToString());

                
                #region Code For Updating Purchase Order balance Quantity if any
              
                GRNReturnDetail detailGRN = new GRNReturnDetail();
                
                detailGRN.GRNo = objGRNReturn.GRNo;
                detailGRN.GRNReturnID = objGRNReturn.Id;
                UpdateGRNReturnFlag( objGRNReturn.GRNo);

                foreach (DataRow row in dt.Rows)
                {
                    if (row[9].ToString() != string.Empty)
                    {
                        detailGRN.ItemID = Convert.ToInt32(row[0]);
                        detailGRN.IssuedQty = Convert.ToInt32(row[7]);
                        detailGRN.ReturnQty = Convert.ToInt32(row[9]);
                        detailGRN.BatchNo = row[3].ToString();
                        detailGRN.LotNo = row[4].ToString();
                        detailGRN.Rate = Convert.ToDecimal(row[8]);
                        InsertGRNReturnDetail(detailGRN);
                    }
                    

                }

                #endregion

                scope.Complete();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
            finally
            {
                scope.Dispose();
            }

        }

        public void InsertDirectGRNReturn(GRNReturn objGRNReturn, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertDirectGRNReturn", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGRNReturnNo", objGRNReturn.GRNReturnNo);
                dbCom.Parameters.AddWithValue("@p_strGRNo", objGRNReturn.GRNo);
                dbCom.Parameters.AddWithValue("@p_strPONumber", objGRNReturn.PONumber);
                dbCom.Parameters.AddWithValue("@p_nVendorID", objGRNReturn.VendorID);
                dbCom.Parameters.AddWithValue("@p_nGRNType", objGRNReturn.GRNType);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNReturn.Remarks);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objGRNReturn.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objGRNReturn.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objGRNReturn.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objGRNReturn.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisReturned", objGRNReturn.IsReturned);
                dbCom.Parameters.AddWithValue("@p_bisActive", objGRNReturn.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objGRNReturn.BranchID);

                /*Output Parameters*/
                SqlParameter pid = new SqlParameter();
                pid.ParameterName = "@p_nid";
                pid.SqlDbType = SqlDbType.Int;
                pid.Direction = ParameterDirection.Output;
                dbCom.Parameters.Add(pid);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                objGRNReturn.Id = Int32.Parse(pid.Value.ToString());


                #region Code For Updating Purchase Order balance Quantity if any

                GRNReturnDetail detailGRN = new GRNReturnDetail();

                detailGRN.GRNo = objGRNReturn.GRNo;
                detailGRN.GRNReturnID = objGRNReturn.Id;
                UpdateGRNReturnFlag(objGRNReturn.GRNo);

                foreach (DataRow row in dt.Rows)
                {
                    if (row[7].ToString() != string.Empty)
                    {
                        detailGRN.ItemID = Convert.ToInt32(row[0]);
                        detailGRN.IssuedQty = Convert.ToInt32(row[5]);
                        detailGRN.ReturnQty = Convert.ToInt32(row[7]);
                        detailGRN.Rate = Convert.ToDecimal(row[6]);
                        InsertGRNReturnDetail(detailGRN);
                    }
                }

                #endregion

                scope.Complete();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
            finally
            {
                scope.Dispose();
            }

        }

        public void InsertGRNReturnDetail(GRNReturnDetail objGRNReturnDetail)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_InsertGRNReturnDetail", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nGRNReturnID", objGRNReturnDetail.GRNReturnID);
            dbCom.Parameters.AddWithValue("@p_strGRNo", objGRNReturnDetail.GRNo);
            dbCom.Parameters.AddWithValue("@p_nItemID", objGRNReturnDetail.ItemID);
            dbCom.Parameters.AddWithValue("@p_nIssuedQty", objGRNReturnDetail.IssuedQty);
            dbCom.Parameters.AddWithValue("@p_nReturnQty", objGRNReturnDetail.ReturnQty);
            dbCom.Parameters.AddWithValue("@p_dRate", objGRNReturnDetail.Rate);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
            
        }


        public GRNMaster GetGRNMaster(string Grno)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GetGRNMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", Grno);

            /*Output Parameters*/
            SqlParameter pID = new SqlParameter();
            pID.ParameterName = "@p_nid";
            pID.SqlDbType = SqlDbType.Int;
            pID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pID);
            

            SqlParameter pGrnDate = new SqlParameter();
            pGrnDate.ParameterName = "@p_dtGrnDate";
            pGrnDate.SqlDbType = SqlDbType.DateTime;
            pGrnDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGrnDate);

            SqlParameter pInvoiceNo = new SqlParameter();
            pInvoiceNo.ParameterName = "@p_strInvoiceNo";
            pInvoiceNo.SqlDbType = SqlDbType.VarChar;
            pInvoiceNo.Size = 25;
            pInvoiceNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInvoiceNo);

            SqlParameter pInvoiceDate = new SqlParameter();
            pInvoiceDate.ParameterName = "@p_dtInvoiceDate";
            pInvoiceDate.SqlDbType = SqlDbType.DateTime;
            pInvoiceDate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pInvoiceDate);

            SqlParameter pPONumber = new SqlParameter();
            pPONumber.ParameterName = "@p_strPONumber";
            pPONumber.SqlDbType = SqlDbType.VarChar;
            pPONumber.Size = 25;
            pPONumber.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPONumber);

            
            SqlParameter pReqNo = new SqlParameter();
            pReqNo.ParameterName = "@ReqNo";
            pReqNo.SqlDbType = SqlDbType.VarChar;
            pReqNo.Size = 25;
            pReqNo.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pReqNo);

            SqlParameter pCostCenterID = new SqlParameter();
            pCostCenterID.ParameterName = "@CostCenterID";
            pCostCenterID.SqlDbType = SqlDbType.Int;
            pCostCenterID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pCostCenterID);

            SqlParameter pPODate = new SqlParameter();
            pPODate.ParameterName = "@p_dtPODate";
            pPODate.SqlDbType = SqlDbType.DateTime;
            pPODate.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPODate);

            SqlParameter pSupplierID = new SqlParameter();
            pSupplierID.ParameterName = "@p_nSupplierID";
            pSupplierID.SqlDbType = SqlDbType.Int;
            pSupplierID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pSupplierID);

            SqlParameter pPayTermID = new SqlParameter();
            pPayTermID.ParameterName = "@p_nPayTermID";
            pPayTermID.SqlDbType = SqlDbType.Int;
            pPayTermID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pPayTermID);

            SqlParameter pGRNType = new SqlParameter();
            pGRNType.ParameterName = "@p_nGRNType";
            pGRNType.SqlDbType = SqlDbType.Int;
            pGRNType.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pGRNType);

            SqlParameter pRemarks = new SqlParameter();
            pRemarks.ParameterName = "@p_strRemarks";
            pRemarks.SqlDbType = SqlDbType.NVarChar;
            pRemarks.Size = 500;
            pRemarks.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pRemarks);

            SqlParameter pTotalAmount = new SqlParameter();
            pTotalAmount.ParameterName = "@p_strTotalAmount";
            pTotalAmount.SqlDbType = SqlDbType.VarChar;
            pTotalAmount.Size = 10;
            pTotalAmount.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pTotalAmount);

            SqlParameter pisGRNPosted = new SqlParameter();
            pisGRNPosted.ParameterName = "@p_bisGRNPosted";
            pisGRNPosted.SqlDbType = SqlDbType.Bit;
            pisGRNPosted.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisGRNPosted);

            SqlParameter pisActive = new SqlParameter();
            pisActive.ParameterName = "@p_bisActive";
            pisActive.SqlDbType = SqlDbType.Bit;
            pisActive.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pisActive);

            SqlParameter pBranchID = new SqlParameter();
            pBranchID.ParameterName = "@p_nBranchID";
            pBranchID.SqlDbType = SqlDbType.Int;
            pBranchID.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pBranchID);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            GRNMaster objGRNMaster = new GRNMaster();

            objGRNMaster.GrNO = Grno;
            objGRNMaster.GrnDate = DateTime.Parse(pGrnDate.Value.ToString());
            objGRNMaster.InvoiceNo = pInvoiceNo.Value.ToString();
            objGRNMaster.InvoiceDate = DateTime.Parse(pInvoiceDate.Value.ToString());
            objGRNMaster.PONumber = pPONumber.Value.ToString();
            objGRNMaster.ReqNo = pReqNo.Value.ToString();
            objGRNMaster.CostCenterID = Int32.Parse(pCostCenterID.Value.ToString());
            objGRNMaster.PODate = DateTime.Parse(pPODate.Value.ToString());
            objGRNMaster.SupplierID = Int32.Parse(pSupplierID.Value.ToString());
            objGRNMaster.PayTermID = Int32.Parse(pPayTermID.Value.ToString());
            objGRNMaster.GRNType = Int32.Parse(pGRNType.Value.ToString());
            objGRNMaster.Remarks = pRemarks.Value.ToString();
            objGRNMaster.TotalAmount = pTotalAmount.Value.ToString();
            objGRNMaster.IsGRNPosted = Boolean.Parse(pisGRNPosted.Value.ToString());
            objGRNMaster.IsActive = Boolean.Parse(pisActive.Value.ToString());
            objGRNMaster.BranchID = Int32.Parse(pBranchID.Value.ToString());
            objGRNMaster.Id = Int32.Parse(pID.Value.ToString());

            return objGRNMaster;
        }

        public DataTable GetAllGRNReturnDetail(
            object grNO = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetALLGRNReturnDetail", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }

            DataTable dtGRNMaster = new DataTable("GRNMaster");

            dbAdapter.Fill(dtGRNMaster);

            return dtGRNMaster;
        }


        public DataTable GetAllGRNReturn(
            object grNO = null,
            object pONumber = null,
            object supplierID = null,
            object isReturn = null,
            object isActive = null,
            object branchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllGRN_Return", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }

            if (pONumber != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", pONumber);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", System.DBNull.Value);
            }

            if (isReturn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisReturned", isReturn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisReturned", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", isReturn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", System.DBNull.Value);
            }
            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }
            DataTable dtGRNMaster = new DataTable("GRNMaster");

            dbAdapter.Fill(dtGRNMaster);

            return dtGRNMaster;
        }

        public DataTable GetAllDirectGRNReturn(
            object grNO = null,
            object pONumber = null,
            object supplierID = null,
            object isReturn = null,
            object isActive = null,
            object branchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDirectGRN_Return", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }

            if (pONumber != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", pONumber);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", System.DBNull.Value);
            }

            if (isReturn != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisReturned", isReturn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisReturned", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", isReturn);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", System.DBNull.Value);
            }
            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }
            DataTable dtGRNMaster = new DataTable("GRNMaster");

            dbAdapter.Fill(dtGRNMaster);

            return dtGRNMaster;
        }


        public DataTable GetAllGRNMaster(
            object grNO=null,
            object isAuditInspected = null,
            object pONumber = null,
            object invoiceno = null,
            object supplierID = null,
            object StoreUserID = null,
            object isGRNPosted = null,
            object isActive = null, object isAuditRejected = null,
            object branchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllGRNMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            
            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }
           
            if (pONumber != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", pONumber);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", System.DBNull.Value);
            }

            if (invoiceno != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInvoiceNo", invoiceno);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInvoiceNo", System.DBNull.Value);
            }
            if (isAuditInspected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditInspected", isAuditInspected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditInspected", System.DBNull.Value);
            }
            if (isAuditRejected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditRejected", isAuditRejected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditRejected", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }
            
            if (isGRNPosted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisGRNPosted", isGRNPosted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisGRNPosted", System.DBNull.Value);
            }
            
            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", System.DBNull.Value);
            }
            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }
            if (StoreUserID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StoreUserID", StoreUserID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@StoreUserID", System.DBNull.Value);
            }

            DataTable dtGRNMaster = new DataTable("GRNMaster");

            dbAdapter.Fill(dtGRNMaster);

            return dtGRNMaster;
        }

        public void UpdatePurchaseOrderBalanceOnReversal(Int32 id)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdatePurchaseOrderBalanceOnReversal", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_nid", id);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }
        public string GeneratedGRNumber()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedGRNumber", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["GRN"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public string GeneratedGRNReturn()
        {
            try
            {

                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetGeneratedGRNReturn", dbConn);
                dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dtMasterItemCategory = new DataTable("MasterItemCategory");
                dbAdapter.Fill(dtMasterItemCategory);
                DataRow dr = dtMasterItemCategory.Rows[0];
                return dr["GRN"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                return "";
            }
        }

        public void UpdateGRNMaster(GRNMaster objGRNMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateGRNMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
            dbCom.Parameters.AddWithValue("@p_strInvoiceNo", objGRNMaster.InvoiceNo);
            dbCom.Parameters.AddWithValue("@p_dtInvoiceDate", objGRNMaster.InvoiceDate);
            dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNMaster.Remarks);
            //dbCom.Parameters.AddWithValue("@p_strTotalAmount", objGRNMaster.TotalAmount);
            //dbCom.Parameters.AddWithValue("@p_bisGRNPosted", objGRNMaster.IsGRNPosted);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objGRNMaster.UpdatedOn);
            

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void UpdateGRNMaster(GRNMaster objGRNMaster, DataTable dt)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateGRNMaster", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
            dbCom.Parameters.AddWithValue("@p_dtUpdatedOn", objGRNMaster.UpdatedOn);


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();

            #region Code For Updating Purchase Order balance Quantity if any
            POItemDetail PODetail = new POItemDetail();
            PODetail.PurchaseOrderNo = objGRNMaster.PONumber;
            POItemDetailDB PODetailDB = new POItemDetailDB();
            GRNDetail detailGRN = new GRNDetail();
            GRNDetailDB detailGRNDB = new GRNDetailDB();
            detailGRN.GrNO = objGRNMaster.GrNO;

            foreach (DataRow row in dt.Rows)
            {
                int columnSum = dt.AsEnumerable()
                    .Where(rowValue => Convert.ToInt32(rowValue["column10"]) == Convert.ToInt32(row["column10"]))
                    .Sum(rowValue => Convert.ToInt32(rowValue["column5"]));

                PODetail.ItemCode = detailGRN.ItemCode = row[10].ToString();
                detailGRN.GRNQuantity = Convert.ToInt32(row[5]);
                detailGRN.LotNo = row[8].ToString();
                detailGRN.BatchNo = row[7].ToString();

                PODetail.POBalanceQty = Math.Abs(Convert.ToInt32(row[18]) - columnSum);
                //PODetail.POBalanceQty = Math.Abs(detailGRN.POQuantity - columnSum);//detailGRN.GRNQuantity);
                PODetailDB.UpdatePOBalanceAgainstGRN(PODetail);
                detailGRNDB.UpdateGRNDetail(detailGRN);
            }

            #endregion

        }

        public void UpdateGRNReturnFlag(string GrNO)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_UpdateGRNReturnFlag", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", GrNO);
            
            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void MarkGRNInspection(GRNMaster objGRNMaster)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GRNAuditInspectionDone", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
            dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
            dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
            


            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void MarkGRNRejection(GRNMaster objGRNMaster)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GRNAuditInspectionRejected", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
                dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
            


                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();
                
              //  new POItemDetailDB().UpdatePOBalanceOnAuditRejection();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }

        public void UploadGRNDocument(int grnID, byte fileBytes, string filePath)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("usp_GRNAuditInspectionDone", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;


            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@FileName", Path.GetFileName(filePath));
            dbCom.Parameters.AddWithValue("@FileContent", fileBytes);
           

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();
        }

        public void PostGRNToStore(GRNMaster objGRNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GRNPostedToStore", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;
                dbCom.CommandTimeout = 0;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
                dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);
                
                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTable stock = new StockTable();
                ApprovalCycle cycle = new ApprovalCycle();

                stock.TransferTypeID = 3;
                cycle.DocumentNo = stock.RefDocNo = objGRNMaster.GrNO;
                StockTableDB stockDB = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                {
                    cycle.ItemID = stock.ItemID = Convert.ToInt32(row["itemid"]);
                    int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(stock.ItemID);
                    //string category = new MasterItemSetupDB().GetItemStoreByItemCategory(row[2]);
                    //if (category.StartsWith("02-01")|| category.StartsWith("02-02"))
                    //{
                    //    stock.DeptID = Helper.AngioStoreID;
                    //}
                    //else if (category.StartsWith("02-03"))
                    //{
                    //    stock.DeptID = Helper.SurgicalStoreID;
                    //}
                    //else
                    //{
                    //    stock.DeptID = Helper.GeneralStoreID;
                    //}
                    stock.DeptID = storeID;
                    stock.Quantity = Convert.ToInt32(row["grnquantity"]);
                    cycle.ItemGenericID = stock.GenericID = Convert.ToInt32(row["genericID"]);
                    
                    stock.ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]);
                    stock.LotNo = row["LotNo"].ToString();
                    if (row["RetailPrice"].ToString() == "0.000")
                    {
                        stock.RetailPrice = Convert.ToDecimal(row["unitprice"]);
                    }
                    else
                    {
                        stock.RetailPrice = Convert.ToDecimal(row["RetailPrice"]);
                    }
                    stock.TradePrice = Convert.ToDecimal(row["unitprice"]);
                    stock.BatchNo = row["BatchNo"].ToString();
                    stockDB.InsertCreditInStockTable(stock);
                    string reqno = row["reqno"].ToString();
                    new ApprovalCycleDB().UpdateItemRequisitionOnGRNCreation(reqno,stock.GenericID);
                    //new ApprovalCycleDB().ReferStorePostGRN(cycle);
                }
                #endregion
                scope.Complete();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
               scope.Dispose();
            }
        }

        public int GetGenericIDofItem(int itemid)
        {
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GetGenericByItemID", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@ItemID", itemid);
                dbConn.Open();
                int genericId = Convert.ToInt32(dbCom.ExecuteScalar());
                dbConn.Close();

                return genericId;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public int StorePostsGRNReturn(GRNReturn objITNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GRNReturnFlagPosted", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@GRN", objITNMaster.GRNReturnNo);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTable stock = new StockTable();
                //stock.DeptID = objITNMaster.CostCenterID;
                stock.TransferTypeID = 4;
                stock.RefDocNo = objITNMaster.GRNReturnNo;

                StockTableDB stockDB = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                {
                    stock.ItemID = Convert.ToInt32(row["itemID"]);
                    DataTable grnDetail = new GRNDetailDB().GetAllGRNDetail(grNO:row["grno"].ToString(),itemID:stock.ItemID);
                    int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(stock.ItemID);
                    DataRow GRNROW = grnDetail.Rows[0];
                    stock.LotNo= GRNROW["LotNo"].ToString();
                    stock.BatchNo=GRNROW["BatchNo"].ToString();
                    stock.RetailPrice =  Convert.ToDecimal(GRNROW["retailprice"]);
                    stock.ExpiryDate= GRNROW["ExpiryDate"].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(GRNROW["ExpiryDate"]);  
                    //int? balance = stockDB.GetStockBalancePrDeptOnly(stock.ItemID, storeID);
                    int? balance = stockDB.GetStockBalancePrDeptBatchNLot(stock.ItemID, storeID, stock.BatchNo , stock.LotNo);
                    stock.Quantity = Convert.ToInt32(row["ReturnQty"]);
                    stock.GenericID = GetGenericIDofItem(stock.ItemID);
                    if (balance >= stock.Quantity)
                    {
                        stockDB.InsertDebitInStockTable(stock);
                    }
                    else
                    {
                        return 0;
                    }
                    
                    //stockDB.ReversalToStore(stock);
                    // cycleDB.UpdateIsReferredMarkOnPosting(cycle);
                }

                #endregion
                scope.Complete();
                return 1;
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return 0;
            }
            finally
            {
                scope.Dispose();
            }
        }

        public int StorePostsDirectGRNReturn(GRNReturn objITNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GRNReturnFlagPosted", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@GRN", objITNMaster.GRNReturnNo);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTable stock = new StockTable();
                //stock.DeptID = objITNMaster.CostCenterID;
                stock.TransferTypeID = 12;
                stock.RefDocNo = objITNMaster.GRNReturnNo;

                StockTableDB stockDB = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                {
                    stock.ItemID = Convert.ToInt32(row["itemID"]);
                    DataTable grnDetail = new GRNDetailDB().GetAllDirectGRNDetail(grNO: row["grno"].ToString(), itemID: stock.ItemID);
                    int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(stock.ItemID);
                    DataRow GRNROW = grnDetail.Rows[0];
                    stock.LotNo = GRNROW["LotNo"].ToString();
                    stock.BatchNo = GRNROW["BatchNo"].ToString();
                    stock.ExpiryDate = GRNROW["ExpiryDate"].ToString() == "" ? Helper.DEFAULT_DATE : Convert.ToDateTime(GRNROW["ExpiryDate"]);
                    //int? balance = stockDB.GetStockBalancePrDeptOnly(stock.ItemID, storeID);
                    int? balance = stockDB.GetStockBalancePrDeptBatchNLot(stock.ItemID, storeID, stock.BatchNo, stock.LotNo);
                    stock.Quantity = Convert.ToInt32(row["ReturnQty"]);
                    stock.GenericID = GetGenericIDofItem(stock.ItemID);
                    if (balance >= stock.Quantity)
                    {
                        stockDB.InsertDebitInStockTable(stock);
                    }
                    else
                    {
                        return 0;
                    }

                    //stockDB.ReversalToStore(stock);
                    // cycleDB.UpdateIsReferredMarkOnPosting(cycle);
                }

                #endregion
                scope.Complete();
                return 1;
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return 0;
            }
            finally
            {
                scope.Dispose();
            }
        }

        public void InsertDirectGRNMaster(GRNMaster objGRNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);

            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Utilities.Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_InsertDirectGRNMaster", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;

                objGRNMaster.GrNO = GeneratedGRNumber();

                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
                dbCom.Parameters.AddWithValue("@p_dtGrnDate", objGRNMaster.GrnDate);
                dbCom.Parameters.AddWithValue("@DocPath", objGRNMaster.DocUploadPath);
                dbCom.Parameters.AddWithValue("@DirectGRNDocNo", objGRNMaster.DocNo);
                dbCom.Parameters.AddWithValue("@p_strInvoiceNo", objGRNMaster.InvoiceNo);
                dbCom.Parameters.AddWithValue("@p_dtInvoiceDate", objGRNMaster.InvoiceDate);
                dbCom.Parameters.AddWithValue("@p_strPONumber", objGRNMaster.PONumber);
                dbCom.Parameters.AddWithValue("@p_dtPODate", objGRNMaster.PODate);
                dbCom.Parameters.AddWithValue("@p_nSupplierID", objGRNMaster.SupplierID);
                dbCom.Parameters.AddWithValue("@p_nPayTermID", objGRNMaster.PayTermID);
                dbCom.Parameters.AddWithValue("@p_strRemarks", objGRNMaster.Remarks);
                dbCom.Parameters.AddWithValue("@GSTAmount", objGRNMaster.GSTAmount);
                dbCom.Parameters.AddWithValue("@p_strTotalAmount", objGRNMaster.TotalAmount);
                dbCom.Parameters.AddWithValue("@p_bisGRNPosted", objGRNMaster.IsGRNPosted);
                dbCom.Parameters.AddWithValue("@p_nCreatedBy", objGRNMaster.CreatedBy);
                dbCom.Parameters.AddWithValue("@p_dtCreatedOn", objGRNMaster.CreatedOn);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminal", objGRNMaster.InsertedTerminal);
                dbCom.Parameters.AddWithValue("@p_strInsertedTerminalIP", objGRNMaster.InsertedTerminalIP);
                dbCom.Parameters.AddWithValue("@p_bisActive", objGRNMaster.IsActive);
                dbCom.Parameters.AddWithValue("@p_nBranchID", objGRNMaster.BranchID);
                dbCom.Parameters.AddWithValue("@p_bisDirectGRN", objGRNMaster.IsDirectGRN);
                dbCom.Parameters.AddWithValue("@p_nGRNType", objGRNMaster.GRNType);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Detail
                
                GRNDetail detailGRN = new GRNDetail();
                GRNDetailDB detailGRNDB = new GRNDetailDB();
                detailGRN.GrNO = objGRNMaster.GrNO;
                foreach (DataRow row in dt.Rows)
                {
                    detailGRN.ItemCode = row[3].ToString();
                    detailGRN.GRNQuantity = Convert.ToInt32(row[5]);
                    if (row[6].ToString() != string.Empty )
                    {
                        detailGRN.Rate = Convert.ToDecimal(row[6]);
                    }
                    detailGRN.LotNo = row[10].ToString();
                    detailGRN.BatchNo = row[9].ToString();
                    detailGRN.ExpiryDate = Convert.ToDateTime(row[8]);

                    detailGRNDB.InsertGRNDetail(detailGRN);
                    
                }

                #endregion


                scope.Complete();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
            finally
            {
                scope.Dispose();
            }

        }

        public DataTable GetAllDirectGRNMaster(
            object grNO = null,
            object isAuditInspected = null,
            object pONumber = null,
            object invoiceno = null,
            object supplierID = null,
            object isGRNPosted = null,
            object isActive = null, object isAuditRejected = null,
            object branchID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_GetAllDirectGRNMaster", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGrNO", System.DBNull.Value);
            }

            if (pONumber != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", pONumber);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONumber", System.DBNull.Value);
            }

            if (invoiceno != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInvoiceNo", invoiceno);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strInvoiceNo", System.DBNull.Value);
            }
            if (isAuditInspected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditInspected", isAuditInspected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditInspected", System.DBNull.Value);
            }
            if (isAuditRejected != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditRejected", isAuditRejected);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@pisAuditRejected", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }

            if (isGRNPosted != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisGRNPosted", isGRNPosted);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisGRNPosted", System.DBNull.Value);
            }

            if (isActive != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", isActive);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisActive", System.DBNull.Value);
            }
            if (branchID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", branchID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nBranchID", System.DBNull.Value);
            }

            DataTable dtGRNMaster = new DataTable("GRNMaster");

            dbAdapter.Fill(dtGRNMaster);

            return dtGRNMaster;
        }

        public void PostDirectGRNToStore(GRNMaster objGRNMaster, DataTable dt)
        {
            var option = new TransactionOptions();
            var scope = new TransactionScope(TransactionScopeOption.Required, option);
            try
            {
                if (Connection.HMSConnection.State == ConnectionState.Open)
                    Connection.HMSConnection.Close();
                SqlConnection dbConn = Connection.HMSConnection;
                SqlCommand dbCom = new SqlCommand("usp_GRNPostedToStore", dbConn);
                dbCom.CommandType = CommandType.StoredProcedure;


                /*Input Parameters*/
                dbCom.Parameters.AddWithValue("@p_strGrNO", objGRNMaster.GrNO);
                dbCom.Parameters.AddWithValue("@p_nUpdatedBy", objGRNMaster.UpdatedBy);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminal", objGRNMaster.UpdatedTerminal);
                dbCom.Parameters.AddWithValue("@p_strUpdatedTerminalIP", objGRNMaster.UpdatedTerminalIP);

                dbConn.Open();
                dbCom.ExecuteNonQuery();
                dbConn.Close();

                #region Code For Posting GRN To Stock Table
                StockTable stock = new StockTable();
                //ApprovalCycle cycle = new ApprovalCycle();
                stock.TransferTypeID = 9;
                stock.RefDocNo = objGRNMaster.GrNO;
                StockTableDB stockDB = new StockTableDB();

                foreach (DataRow row in dt.Rows)
                {
                    stock.ItemID = Convert.ToInt32(row["itemid"]);
                    stock.GenericID = GetGenericIDofItem(stock.ItemID);
                    int storeID = new MasterItemSetupDB().GetItemStoreByItemCategory(stock.ItemID);
                    
                    stock.DeptID = storeID;
                    stock.Quantity = Convert.ToInt32(row["grnquantity"]);
             
                    stock.ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]);
                    stock.LotNo = row["LotNo"].ToString();
                    stock.RetailPrice = Convert.ToDecimal(row["unitprice"]);
                    stock.BatchNo = row["BatchNo"].ToString();
                    stockDB.InsertCreditInStockTable(stock);
                    
                }
                #endregion
                scope.Complete();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                scope.Dispose();
            }
        }


        public DataTable GRNReport(object grNO = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptGRNReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNO", System.DBNull.Value);
            }
            DataTable dtGRNReport = new DataTable("GRNReport");

            dbAdapter.Fill(dtGRNReport);

            return dtGRNReport;
        }
        public DataTable GRNRegReport(object fromDate = null, object toDate = null, object grNo = null, object PONo = null,
            object supplierID = null, object isDirectGRN = null, object GRNTypeID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptGRNRegisterReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", System.DBNull.Value);
            }
            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", System.DBNull.Value);
            }
            if (grNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNo", grNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNo", System.DBNull.Value);
            }
            if (PONo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONo", PONo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONo", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }
            if (isDirectGRN != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisDirectGRN", isDirectGRN);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisDirectGRN", System.DBNull.Value);
            }
            if (GRNTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGRNTypeID", GRNTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGRNTypeID", System.DBNull.Value);
            }


            DataTable dtGRNRegisterReport = new DataTable("GRNRegisterReport");

            dbAdapter.Fill(dtGRNRegisterReport);

            return dtGRNRegisterReport;
        }


        public DataTable GRNRegReport(out string ReturnQuery, object fromDate = null, object toDate = null, object grNo = null, object PONo = null,
            object supplierID = null, object isDirectGRN = null, object GRNTypeID = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptGRNRegisterReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (fromDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", fromDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtFromDate", System.DBNull.Value);
            }
            if (toDate != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", toDate);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_dtToDate", System.DBNull.Value);
            }
            if (grNo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNo", grNo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNo", System.DBNull.Value);
            }
            if (PONo != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONo", PONo);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strPONo", System.DBNull.Value);
            }
            if (supplierID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", supplierID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nSupplierID", System.DBNull.Value);
            }
            if (isDirectGRN != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisDirectGRN", isDirectGRN);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_bisDirectGRN", System.DBNull.Value);
            }
            if (GRNTypeID != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGRNTypeID", GRNTypeID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_nGRNTypeID", System.DBNull.Value);
            }

            ReturnQuery = (Utilities.Helper.ReturnQueryFromStoreProcedure("usp_rptGRNRegisterReport", dbAdapter));

            DataTable dtGRNRegisterReport = new DataTable("GRNRegisterReport");

            dbAdapter.Fill(dtGRNRegisterReport);

            return dtGRNRegisterReport;
        }

        public DataTable DirectGRNReport(object grNO = null)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_rptDirectGRNReport", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (grNO != null)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNO", grNO);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@p_strGRNO", System.DBNull.Value);
            }
            DataTable dtGRNReport = new DataTable("GRNReport");

            dbAdapter.Fill(dtGRNReport);

            return dtGRNReport;
        }

        public GRNReturn GetGRNReturnMaster(int returnID)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
			SqlCommand dbCom=new SqlCommand("usp_GetGRNReturn", dbConn);
			dbCom.CommandType=CommandType.StoredProcedure;


            /*Input Parameters*/
			dbCom.Parameters.Add("@p_nid",returnID);

            /*Output Parameters*/
			SqlParameter pGRNReturnNo=new SqlParameter();
			pGRNReturnNo.ParameterName="@p_strGRNReturnNo";
			pGRNReturnNo.SqlDbType = SqlDbType.VarChar;
			pGRNReturnNo.Size = 25;
			pGRNReturnNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGRNReturnNo);

			SqlParameter pGRNo=new SqlParameter();
			pGRNo.ParameterName="@p_strGRNo";
			pGRNo.SqlDbType = SqlDbType.VarChar;
			pGRNo.Size = 25;
			pGRNo.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGRNo);

			SqlParameter pPONumber=new SqlParameter();
			pPONumber.ParameterName="@p_strPONumber";
			pPONumber.SqlDbType = SqlDbType.VarChar;
			pPONumber.Size = 25;
			pPONumber.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pPONumber);

			SqlParameter pVendorID=new SqlParameter();
			pVendorID.ParameterName="@p_nVendorID";
			pVendorID.SqlDbType = SqlDbType.Int;
			pVendorID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pVendorID);

            SqlParameter pReturnAmount=new SqlParameter();
            pReturnAmount.ParameterName="@p_nReturnAmount";
            pReturnAmount.SqlDbType = SqlDbType.Int;
            pReturnAmount.Direction=ParameterDirection.Output;
            dbCom.Parameters.Add(pReturnAmount);

			SqlParameter pRemarks=new SqlParameter();
			pRemarks.ParameterName="@p_strRemarks";
			pRemarks.SqlDbType = SqlDbType.VarChar;
			pRemarks.Size = 250;
			pRemarks.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pRemarks);

			SqlParameter pGRNType=new SqlParameter();
			pGRNType.ParameterName="@p_nGRNType";
			pGRNType.SqlDbType = SqlDbType.Int;
			pGRNType.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pGRNType);

			SqlParameter pIsPurchaseReturned=new SqlParameter();
			pIsPurchaseReturned.ParameterName="@p_bIsPurchaseReturned";
			pIsPurchaseReturned.SqlDbType = SqlDbType.Bit;
			pIsPurchaseReturned.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pIsPurchaseReturned);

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

			SqlParameter pInsertedTerminal=new SqlParameter();
			pInsertedTerminal.ParameterName="@p_strInsertedTerminal";
			pInsertedTerminal.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminal.Size = 50;
			pInsertedTerminal.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminal);

			SqlParameter pInsertedTerminalIP=new SqlParameter();
			pInsertedTerminalIP.ParameterName="@p_strInsertedTerminalIP";
			pInsertedTerminalIP.SqlDbType = SqlDbType.VarChar;
			pInsertedTerminalIP.Size = 50;
			pInsertedTerminalIP.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pInsertedTerminalIP);

			SqlParameter pisReturned=new SqlParameter();
			pisReturned.ParameterName="@p_bisReturned";
			pisReturned.SqlDbType = SqlDbType.Bit;
			pisReturned.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisReturned);

			SqlParameter pisActive=new SqlParameter();
			pisActive.ParameterName="@p_bisActive";
			pisActive.SqlDbType = SqlDbType.Bit;
			pisActive.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pisActive);

			SqlParameter pBranchID=new SqlParameter();
			pBranchID.ParameterName="@p_nBranchID";
			pBranchID.SqlDbType = SqlDbType.Int;
			pBranchID.Direction=ParameterDirection.Output;
			dbCom.Parameters.Add(pBranchID);

				dbConn.Open();
				dbCom.ExecuteNonQuery();
				dbConn.Close();

			GRNReturn objGRNReturn = new GRNReturn();

			objGRNReturn.GRNReturnNo = pGRNReturnNo.Value.ToString();
			objGRNReturn.GRNo = pGRNo.Value.ToString();
			objGRNReturn.PONumber = pPONumber.Value.ToString();
			objGRNReturn.VendorID = Int32.Parse(pVendorID.Value.ToString());
			objGRNReturn.Remarks = pRemarks.Value.ToString();
			objGRNReturn.GRNType = Int32.Parse(pGRNType.Value.ToString());
			objGRNReturn.IsPurchaseReturned = Boolean.Parse(pIsPurchaseReturned.Value.ToString());
			objGRNReturn.CreatedBy = Int32.Parse(pCreatedBy.Value.ToString());
            objGRNReturn.ReturnAmount = Int32.Parse(pReturnAmount.Value.ToString());
			objGRNReturn.CreatedOn = DateTime.Parse(pCreatedOn.Value.ToString());
			objGRNReturn.InsertedTerminal = pInsertedTerminal.Value.ToString();
			objGRNReturn.InsertedTerminalIP = pInsertedTerminalIP.Value.ToString();
			objGRNReturn.IsReturned = Boolean.Parse(pIsPurchaseReturned.Value.ToString());
			objGRNReturn.IsActive = Boolean.Parse(pisActive.Value.ToString());
			objGRNReturn.BranchID = Int32.Parse(pBranchID.Value.ToString());
			objGRNReturn.Id = returnID;

			return objGRNReturn;
		}

        #endregion

    }
}
