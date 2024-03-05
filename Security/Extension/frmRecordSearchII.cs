using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using Utilities;


namespace Security
{
    public partial class frmRecordSearch2 : Form
    {
        #region Variables
        string strCommand;
        DataTable dt;
        DataTable dtSearchSetup;
        static DataTable dtRecordSearch;
        SearchSetup objSearchSetup = new SearchSetup();
        SearchSetupDB objSearchSetupDB = new SearchSetupDB();
        SearchSetupDetail objSearchSetupDetail = new SearchSetupDetail();
        SearchSetupDetailDB objSearchSetupDetailDB = new SearchSetupDetailDB();
        DataGridViewTextBoxColumn column;
        private String m_strReturnColumn = String.Empty;
        private String m_strReturnColumn1 = String.Empty;
        private String m_strReturnColumn2 = String.Empty;
        int TagID;
        string masked;
        string mask;
        ListBox lbBox = new ListBox();
        DataTable dts = new DataTable();
        int Count = 0;
        private string strFilterCondition = string.Empty;
        int DepartmentID, MDepartmentID, StoreID=0, _AdmissionNo=0;
        Object[] Values = null;
        #endregion

        #region Properties
        public String ReturnColumn
        {
            get
            {
                return m_strReturnColumn;

            }
            set
            {
                m_strReturnColumn = value;

            }
        }
        public String ReturnColumn1
        {
            get
            {
                return m_strReturnColumn1;

            }
            set
            {
                m_strReturnColumn1 = value;

            }
        }
        public String ReturnColumn2
        {
            get
            {
                return m_strReturnColumn2;

            }
            set
            {
                m_strReturnColumn2 = value;

            }
        }
        public String Filter
        {
            get
            {
                return strFilterCondition;

            }
            set
            {
                strFilterCondition = value;

            }
        }
        #endregion

        #region Constructor
        public frmRecordSearch2(int tagID)
        {
            InitializeComponent();
            TagID = tagID;
        }
        /// <summary>
        /// CONSIDERED DeptID and StoreID can never be 0
        /// </summary>
        /// <param name="tagID"></param>
        /// <param name="departmentID"></param>
        /// <param name="storeID"></param>
        public frmRecordSearch2(int tagID, int departmentID, int storeID)
        {
            InitializeComponent();
            TagID = tagID;
            DepartmentID = departmentID;
            StoreID = storeID;
        }
        public frmRecordSearch2(int tagID, int departmentID, int storeID, int admissionNo)
        {
            InitializeComponent();
            TagID = tagID;
            DepartmentID = departmentID;
            StoreID = storeID;
            _AdmissionNo = admissionNo;

        }


        /// <summary>
        /// MaintanceDeptID and FromDepartmentID
        /// Or Can Say need 2 Department IDs
        /// </summary>
        /// <param name="tagID"></param>
        /// <param name="departmentID"></param>
        /// <param name="storeID"></param>
        public frmRecordSearch2(int tagID, params Object[] values)
        {
            InitializeComponent();
            TagID = tagID;
            Values = values;
        }
        /// <summary>
        /// DepartmentID
        /// </summary>
        /// <param name="tagID"></param>
        /// <param name="departmentID"></param>
        /// <param name="storeID"></param>
        public frmRecordSearch2(int tagID, int AdmissionNo)
        {
            InitializeComponent();
            TagID = tagID;
            DepartmentID = AdmissionNo;
            _AdmissionNo = AdmissionNo;
        }


        #endregion

        # region Events
        private void frmRecordSearch_Load(object sender, EventArgs e) { LoadData(); }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRecordSearch.Rows.Count > 0)
                {
                    this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                    this.Close();
                }
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void dgvRecordSearch_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnImgOK_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text;
                string searchvalue = string.Empty;
                CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
                TextInfo textInfo = cultureInfo.TextInfo;

                foreach (DataGridViewRow dRow in dgvRecordSearch.Rows)
                {
                    foreach (DataGridViewCell dgColumn in dRow.Cells)
                    {
                        if (cmbSearch.SelectedValue.ToString() == dgColumn.OwningColumn.HeaderText)
                        {
                            searchvalue = textInfo.ToLower(dgColumn.Value.ToString());
                            if (searchvalue.Contains(search.ToLower()))
                            {
                                Count++;
                                dRow.Selected = true;
                                dgvRecordSearch.CurrentCell = dRow.Cells[0];
                                DialogResult result = MessageBox.Show("Continue Searching", "Searching", MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
                                if (result == System.Windows.Forms.DialogResult.No)
                                {
                                    return;
                                }
                            }
                        }
                    }
                }
                if (Count == 0)
                {
                    MessageBox.Show("No Record Exists!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Count = 0;
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void dgvRecordSearch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                string strGridProperty = "";
                if (e.KeyCode == Keys.Enter)
                {
                    if (dgvRecordSearch.Rows.Count > 0)
                    {
                        this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                        strGridProperty = dtSearchSetup.Rows[0]["GridProperty"].ToString();
                        if (strGridProperty != "")
                        {
                            this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["GridProperty"].ToString()].Value.ToString();
                        }
                        else
                        {

                        }
                        this.Close();
                    }
                }
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void frmRecordSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) //Close
            {
                this.Close();
            }
        }
        private void dgvRecordSearch_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                //Point p = dgvRecordSearch.PointToClient(new Point(e.X, e.Y));
                //DataGridView.HitTestInfo hti = dgvRecordSearch.HitTest(p.X,p.Y);
                //int X = dgvRecordSearch.Location.X;
                //int Y = dgvRecordSearch.Location.Y;
                int RowCount = e.RowIndex;
                if (RowCount != -1 & dgvRecordSearch.Rows.Count > 0)
                {
                    this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                    this.Close();
                }
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void cmbSearch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    txtSearch.Focus();
                }
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    btnImgOK.Focus();
                }
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        private void dgvRecordSearch_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            //e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            //dgvRecordSearch.Columns.Item(e.Column.Index).SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        
        private void LoadData() 
        {
            try
            {
                dgvRecordSearch.Focus();
                this.Text = "List Of Values";
                int count = 0;
                strCommand = string.Empty;
                string _query = string.Empty;

                dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
                _query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();

                if ((_query.Contains("Select")==true ||_query.Contains("select")==true) &&
                    _query.Trim().Substring(6).Contains("distinct") == true)
                {
                    strCommand += "Select distinct TOP (" + txtPercent.Value + ") Percent " + _query.Trim().Substring(15);
                }
                else if (_query.Contains("Select") == true || _query.Contains("select") == true)
                {
                    strCommand += "Select TOP (" + txtPercent.Value + ") Percent " + _query.Trim().Substring(6);
                }
                else
                {
                    strCommand += _query;
                }
                //strCommand += dtSearchSetup.Rows[0]["FilterCondition"].ToString();

                /************************For Conditional F11******************/
                #region Conditional F11
                //strCommand += dtSearchSetup.Rows[0]["FilterCondition"].ToString();
                if (TagID == 203)//Issue          
                {
                    strCommand += " WHERE " +
                                    " (ST.StoreID = " + (StoreID.ToString()) + " OR ST.StoreID IS NULL) and " +
                                   //// " (IM.DepartmentID = " + (DepartmentID.ToString()) + " OR IM.DepartmentID IS NULL)  AND (IM.IssueDateTime > '06/30/2011') --AND (GRN.GRNNo IS NULL) ";
                                    " (IM.DepartmentID = " + (DepartmentID.ToString()) + " OR IM.DepartmentID IS NULL)  AND (IM.IssueDateTime > '06/30/2011') ";

                }

                if (TagID == 771)//Welfare Pharmacy Approval
                {
                    strCommand += " Order by WPAM.DocumentNo Desc ";

                }
                if (TagID == 774)//Welfare Pharmacy Approval
                {
                    strCommand += " AND PreparedDept = "+(DepartmentID.ToString());

                }
                if (TagID == 763)//RecivingIDR Pharmacy
                {
                    strCommand += " AND IDR.DepartmentID= " + (DepartmentID.ToString()) + " ";

                }
                else if (TagID == 212)//DeptConsumption
                {
                    strCommand += " WHERE (1=1) ";
                    if (StoreID != 0)
                        strCommand += " AND (master.StoreID = " + (StoreID.ToString()) + " OR master.StoreID IS NULL)";
                    if (DepartmentID != 0)
                        strCommand += " AND (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)";

                }
                else if (TagID == 216)//DeptApproval   
                {
                    strCommand += " WHERE " +
                                    " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)";

                }


                else if (TagID == 214)//Issue     Add services     
                {
                    strCommand += " HAVING " +
                                    " (dbo.tblDepartment.DepartmentID = " + (DepartmentID.ToString()) + " OR dbo.tblDepartment.DepartmentID IS NULL)";

                }
                else if (TagID == 213)//Issue          
                {
                    strCommand += " WHERE (1=1) ";
                    if (StoreID != 0)
                        strCommand += " AND (ST.StoreID = " + (StoreID.ToString()) + " OR ST.StoreID IS NULL) ";
                    if (DepartmentID != 0)
                        strCommand += " AND (D.DepartmentID = " + (DepartmentID.ToString()) + " OR D.DepartmentID IS NULL) ";
                    //" (IM.DepartmentID = " + (DepartmentID.ToString()) + " OR IM.DepartmentID IS NULL)";
                }
                else if (TagID == 220)//Refund To Store
                {
                    strCommand += " WHERE (1=1) ";
                    if (StoreID != 0)
                        strCommand += " AND (DeptInv.dbo.tblRefundMaster.StoreID = " + (StoreID.ToString()) + " OR DeptInv.dbo.tblRefundMaster.StoreID IS NULL) ";
                    if (DepartmentID != 0)
                        strCommand += " AND (DeptInv.dbo.tblRefundMaster.DepartmnetID = " + (DepartmentID.ToString()) + " OR DeptInv.dbo.tblRefundMaster.DepartmnetID IS NULL) ";
                }
                else if (TagID == 237)//Maintance Request 
                {
                    strCommand += " WHERE (1=1) ";
                    if (DepartmentID != 0)
                        strCommand += " AND " +
                                   " (MR.DepartmentID  = " + (DepartmentID.ToString()) + " OR MR.DepartmentID IS NULL)";

                }
                else if (TagID == 238)//Refund Code for Receiving
                {                    
                    strCommand+= " WHERE " +
                                   " (tblMaster.StoreID = " + (StoreID.ToString()) + " OR tblMaster.StoreID IS NULL) " +
                                   " AND RefundMasterID NOT IN (SELECT RefundMasterID FROM DeptInv.dbo.tblRefundReceivingMaster  )"+
                                   " AND tblMaster.Deleted=0 AND  (tblMaster.IsApproved = 1)";
                }
                else if (TagID == 217)//Person Scheduling
                {
                    if(_AdmissionNo!=0)
                    strCommand += " where PS.ItemDetailID="+_AdmissionNo;

                }
                else if (TagID == 239)//Refund Receiving Code
                {
                    strCommand += " WHERE (1=1) ";
                    if (StoreID != 0)
                        strCommand += " AND (tblMaster.StoreID = " + (StoreID.ToString()) + " OR tblMaster.StoreID IS NULL) ";
                    if (DepartmentID != 0)
                        strCommand += " AND (tblMaster.DepartmnetID = " + (DepartmentID.ToString()) + " OR tblMaster.DepartmnetID IS NULL)";

                }
                else if (TagID == 246)//Department Patient Consumption.
                {// Update StoreID
                    if (StoreID.ToString().Trim() == "0" && DepartmentID.ToString().Trim() == "0")
                    {
                        strCommand += " WHERE" +
                                      "  (master.IsOTConsumption= 1)";
                    }
                    else if (StoreID.ToString().Trim() == "0")
                    {
                        strCommand += " WHERE  (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +
                                      " AND (master.IsOTConsumption= 1)";
                    }

                    
                    
                    else
                    {
                        strCommand += " WHERE " +
                                       " (master.StoreID = " + (StoreID.ToString()) + " OR master.StoreID IS NULL) " +
                                       " AND (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +
                                       " AND (master.IsOTConsumption= 1)";
                    }
                }
                else if (TagID == 761)//Billing Patient Consumption
                {// Update StoreID
                    if (StoreID.ToString().Trim() == "0")
                    {
                        strCommand += " WHERE  (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +
                                      " AND (master.IsOTConsumption= 0)";
                    }
                    else
                    {
                        strCommand += " WHERE " +
                                       " (master.StoreID = " + (StoreID.ToString()) + " OR master.StoreID IS NULL) " +
                                       " AND (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +
                                       " AND (master.IsOTConsumption= 0)";
                    }
                }
                else if (TagID == 248)//IDR Creation first Screen
                {
                    if (DepartmentID > 0)
                        strCommand += " WHERE " +
                                       " (tblMaster.DepartmentID = " + (DepartmentID.ToString()) + " OR tblMaster.DepartmentID IS NULL)" +
                                       " and tblMaster.Deleted=0";
                }
                else if (TagID == 249)//IDR Creation first Screen
                {
                    strCommand += " WHERE " +
                                   " IsApproved=1 --AND (AD.AdmissionNo = " + (_AdmissionNo.ToString()) + " OR AD.AdmissionNo IS NULL)" +
                                   "";
                }
                else if (TagID == 253)//IDR Creation first Screen
                {
                    strCommand += " WHERE " +
                                   " (IDR.DepartmentID = " + (DepartmentID.ToString()) + " OR IDR.DepartmentID IS NULL)" +
                                   "";
                }
                else if (TagID == 279)//Load Setup Screen
                {
                    if (DepartmentID == 0)
                        strCommand += " ";
                    else
                        strCommand += " WHERE " +
                                       " (CSSD.dbo.tblLoadMaster.DepartmentID = " + (DepartmentID.ToString()) + " OR CSSD.dbo.tblLoadMaster.DepartmentID IS NULL)" +
                                       " ";
                }
                else if (TagID == 316)//Refund Code for Receiving
                {
                    strCommand += " WHERE " +
                                     " (IDR.DepartmentID = " + (DepartmentID.ToString()) + " OR IDR.DepartmentID IS NULL)" +
                                     " AND (IDR.RegNo = " + (StoreID.ToString()) + " OR IDR.RegNo IS NULL)" +
                                       " or (IDR.AdmissionNo = " + (_AdmissionNo.ToString()) + " OR IDR.AdmissionNo IS NULL)" +

                                     "";
                }
                else if (TagID == 281)//Item  Lookup
                {
                    strCommand += " WHERE " +
                                    " (Generic.GenericID = " + (DepartmentID.ToString()) + " OR Generic.GenericID IS NULL)";

                }

                else if (TagID == 254)//IDR Creation first Screen
                {
                    strCommand += " WHERE " +
                                   " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +

                                   "";
                }
                ////else if (TagID == 254)//IDR Creation first Screen
                ////{
                ////    if (_AdmissionNo > 0)
                ////    {
                ////        strCommand += " WHERE " +
                ////                       " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL) and master.Deleted = 0 and master.AdmissionNo =" + _AdmissionNo +

                ////                       "";
                ////    }
                ////    else 
                ////    {
                ////        strCommand += " WHERE " +
                ////                           " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL) and master.Deleted = 0" +

                ////                           "";
                ////    }
                ////}
                else if (TagID == 759)//IDR Creation first Screen
                {
                    if (DepartmentID.ToString()!="0" && _AdmissionNo > 0)
                    {
                        strCommand += " WHERE " +
                                       " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL) and master.Deleted = 0 and master.IsApproved = 'true' AND master.IDRRefundMasterID NOT IN (SELECT IDRRefundMasterID from DeptInv.dbo.tblIDRRefRecPharmacyMaster)  and master.AdmissionNo =" + _AdmissionNo +

                                       "";
                    }
                    else if(DepartmentID.ToString()!="0")
                    {
                        strCommand += " WHERE " +
                                           " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL) and master.Deleted = 0  and master.IsApproved = 'true'  AND master.IDRRefundMasterID NOT IN (SELECT IDRRefundMasterID from DeptInv.dbo.tblIDRRefRecPharmacyMaster) " +

                                           "";
                    }
                    else if (DepartmentID.ToString() == "0" && _AdmissionNo == 0)
                    {
                        strCommand += " WHERE  master.Deleted = 0  and master.IsApproved = 'true' AND master.IDRRefundMasterID NOT IN (SELECT IDRRefundMasterID from DeptInv.dbo.tblIDRRefRecPharmacyMaster Where Deleted=0) " +

                                           "";
                    }
                }
                else if (TagID == 247)//IDR Creation first Screen
                {
                    strCommand += " WHERE " +
                                   " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +

                                   "";
                }
                else if (TagID == 255)//IDR Refund Receiving
                {
                    if (_AdmissionNo > 0)
                    {
                        strCommand += " WHERE " +
                                       " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL) and master.AdmissionNo = " + _AdmissionNo +

                                       "";
                    }
                    else
                    {
                        strCommand += " WHERE " +
                                       " (master.DepartmentID = " + (DepartmentID.ToString()) + " OR master.DepartmentID IS NULL)" +

                                       "";
                    }
                }
                else if (TagID == 256)//Pack Creation 
                {
                    strCommand += " WHERE (1=1) ";
                    if (Values != null)
                    {
                        strCommand += " " + " AND (PS.DepartmentID = " + Values[0] + " OR PS.DepartmentID IS NULL)  ";
                        if (Values[1] != null)
                            strCommand += " " +
                                           " AND (PCM.IsAllChecked = " + Values[1] + " ) AND (PCM.IssuanceMasterID = 0 ) " +
                                           " AND (PCM.PackCreationMasterID Not In " +
                                                   " (SELECT ISNULL( tblLoadDetail.PackCreationMasterID ,0)" +
                                                   " FROM    CSSD.dbo.tblLoadDetail INNER JOIN  " +
                                                   "         CSSD.dbo.tblLoadMaster ON tblLoadDetail.LoadMasterID = tblLoadMaster.LoadMasterID  " +
                                                   " WHERE  (tblLoadMaster.IsDiscard = 0) AND (tblLoadMaster.Deleted = 0)))  ";
                    }
                }


                else if (TagID == 262)//MaintanenceReceving
                {
                    if (DepartmentID == 0)
                        strCommand += " ";
                    else
                        strCommand += " " +
                        " AND (MR.MaintDepartmentID = " + (DepartmentID.ToString()) + ")";
                }
                else if (TagID == 264)//Maintanence Requests
                {
                    strCommand += " WHERE (1=1) ";
                    if (Values[0] != DBNull.Value)
                        strCommand += " " +
                                   " AND (MR.MaintDepartmentID = " + (Values[0]) + ") ";
                    if (Values[1] != DBNull.Value)
                        strCommand += " " +
                                   " AND (MR.DepartmentID = " + (Values[1]) + ") ";
                }
                else if (TagID == 279)// Load Setup
                {
                    if (DepartmentID == 0)
                        strCommand += " ";
                    else
                        strCommand += " " +
                            "WHERE   (CSSD.dbo.tblLoadMaster.DepartmentID = " + DepartmentID.ToString() + ")";
                }
                else if (TagID == 299)//Maintanence Consumption
                {
                    if (Values != null)
                    {
                        strCommand += " " +
                                   " AND (MR.MaintDepartmentID = " + (Values[0]) + ") ";
                    }
                }
                else if (TagID == 302)// Request AgainstPatient---this has changed..older no was 280
                {
                    strCommand += " WHERE (1=1) ";
                    if (Values != null)
                    {
                        if ((int)Values[0] == 0)
                        {
                            strCommand += " " +
                                " AND  (CSSD.dbo.tblRequestMaster.FromDepartment= " + Values[1] + ")";
                        }
                        else if ((int)Values[0] == 1)
                        {
                            strCommand += " " +
                                " AND  (CSSD.dbo.tblRequestMaster.ToDepartment= " + Values[1] + ")";
                        }
                        else
                        {
                            strCommand += " ";
                        }
                    }
                }
                //else if (TagID == 302)// Request AgainstPatient---this has changed..older no was 280
                //{
                //    if ((int)Values[0] == 0)
                //    {
                //        strCommand += " " +
                //            "WHERE   (CSSD.dbo.tblRequestMaster.FromDepartment= " + Values[1] + ")";
                //    }
                //    else if ((int)Values[0] == 1)
                //    {
                //        strCommand += " " +
                //            "WHERE   (CSSD.dbo.tblRequestMaster.ToDepartment= " + Values[1] + ")";
                //    }
                //    else
                //    {
                //        strCommand += " ";
                //    }
                //}







                else if (TagID == 298)// Personnel RequestMaster
                {
                    if (Values != null)
                    {
                        if ((int)Values[0] == 0)
                        {
                            strCommand += " " +
                                "WHERE   (CSSD.dbo.tblPersonnelRequestMaster.FromDepartment= " + Values[1] + ")";
                        }
                        else if ((int)Values[0] == 1)
                        {
                            strCommand += " " +
                                "WHERE   (CSSD.dbo.tblPersonnelRequestMaster.ToDepartment= " + Values[1] + ")";
                        }
                        else
                        {
                            strCommand += " ";
                        }
                    }

                    //strCommand += " " +
                    //               "WHERE   (CSSD.dbo.tblPersonnelRequestMaster.FromDepartment= " + DepartmentID.ToString() + ")";
                }
                else if (TagID == 304)// Maintenance Building . Project Consumption
                {
                    if (Values != null)
                    {
                        strCommand += " " +
                                       "WHERE (DeptInv.dbo.tblMPBConsumptionMaster.MaintDepartmentID = " + Values[0] + ")";
                    }
                }
                else if (TagID == 305)//Dept / Patient Issuance   
                {
                    if (DepartmentID == 0)
                        strCommand += "  ";
                    else
                        strCommand += " WHERE " +
                                    " (im.DepartmentID = " + (DepartmentID.ToString()) + " OR im.DepartmentID IS NULL) ";
                }
                else if (TagID == 306)//PackCreation
                {
                    if (Values[0] != DBNull.Value && Values[1] != DBNull.Value)
                        strCommand += " " +
                                   " AND (CSSD.dbo.tblPackCreationMaster.PackSetupMasterID = " + (Values[0]) + ")" + " AND (CSSD.dbo.tblPackCreationMaster.IssuanceMasterID = " + (Values[1]) + ")";
                }


                else if (TagID == 462)//PackCreation
                {
                    if (Values[0] != DBNull.Value && Values[1] != DBNull.Value)
                        strCommand += " " +
                                   " AND (CSSD.dbo.tblPackCreationMaster.PackSetupMasterID = " + (Values[0]) + ")" + " AND (CSSD.dbo.tblPackCreationMaster.IssuanceMasterID = " + (Values[1]) + ")";
                }





                else if (TagID == 307)//Dept / ReceivingMasterID
                {
                    strCommand += " WHERE " +
                                    " (CSSD.dbo.tblIssuanceMaster.DepartmentID = " + (DepartmentID.ToString()) + " OR CSSD.dbo.tblIssuanceMaster.DepartmentID IS NULL) ";

                }
                else if (TagID == 310)// Personal Issuance
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                    {
                        strCommand += " WHERE " +
                                     " (CSSD.dbo.tblPersonnelIssuanceMaster.DepartmentID = " + DepartmentID.ToString() + " OR CSSD.dbo.tblPersonnelIssuanceMaster.DepartmentID IS NULL) ";
                    }
                }
                else if (TagID == 312)
                {
                    strCommand += " " +
                        "  AND (isd.IssuanceMasterID = " + Values[0] + " ) ";
                }
                else if (TagID == 317)//Dept / Patient Issuance   
                {
                    strCommand += " WHERE " +
                                    " (TKC.dbo.tblRecipeCostMaster.DepartmentID = " + (DepartmentID.ToString()) + " OR TKC.dbo.tblRecipeCostMaster.DepartmentID IS NULL) ";

                }
                else if (TagID == 322)// Broken Missing Item
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " " +
                            " WHERE   (CSSD.dbo.tblMissingItemMaster.DepartmentID = " + DepartmentID.ToString() + ")";
                }
                else if (TagID == 257)//Dept / ReceivingMasterID
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " WHERE " +
                                        " (CSSD.dbo.tblPackSetupMaster.DepartmentID = " + (DepartmentID.ToString()) + ")";

                }
                //**************PRS******************
                else if (TagID == 554)//bED sETuP
                {
                    strCommand += " WHERE " +
                                    " (Dept.DepartmentID = " + (DepartmentID.ToString()) + " OR Dept.DepartmentID IS NULL)";

                }
                //**********************************

                #region Cafeteria

                else if (TagID == 462) // Meal Request
                {
                    if (Values[0] != DBNull.Value && Values[1] != DBNull.Value)
                        strCommand += " " +
                                   " AND (CSSD.dbo.tblPackCreationMaster.PackSetupMasterID = " + (Values[0]) + ")" + " AND (CSSD.dbo.tblPackCreationMaster.IssuanceMasterID = " + (Values[1]) + ")";
                }

                else if (TagID == 483) // Meal Request
                {
                    if (Values[0] != DBNull.Value && Values[1] != DBNull.Value)
                        strCommand += " " +
                                    " AND WEFDate = cafeteria.dbo.fnSellingItemWEFDate(PACK.PackSetupMasterID," + (Values[0]) + ",'" + (Values[1]) + "') and (CustomerTypeID = " + (Values[0]) + " )" +
                                    " AND (PACK.DEPARTMENTID = " + Values[2] + " )";
                }
                else if (TagID == 480) // Meal Request for CAFE
                {
                    if (Values != null)
                        strCommand += " " +
                            " WHERE tblMealRequestMaster.Deleted = 0 AND tblMealRequestMaster.DocumentDateTime >= '" + (Values[0]) + "' " +
                                   " AND tblMealRequestMaster.MealRequestMasterID NOT IN ( SELECT MealRequestMasterID FROM  Cafeteria.dbo.tblSalesMaster WHERE DELETED = 0 AND MealRequestMasterID != 0) ";
                }
                #endregion

                #region Dialysis

                else if (TagID == 586)// Request AgainstPatient---this has changed..older no was 280
                {
                    strCommand += " WHERE (1=1) ";
                    if (Values != null)
                    {
                        strCommand += " " +
                            " AND  (DM.DepartmentID = " + Values[0] + ")";
                    }
                }

                else if (TagID == 588)// Request AgainstPatient---this has changed..older no was 280
                {
                    strCommand += " WHERE (1=1) ";
                    if (Values != null)
                    {
                        strCommand += " " +
                            " AND  (DepartmentID = " + Values[0] + ")";
                    }
                }
                else if (TagID == 629)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " WHERE " +
                                        " (DM.DepartmentID = " + (DepartmentID.ToString()) + ")";

                }

                else if (TagID == 636)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( DR.DepartmentID = " + (DepartmentID.ToString()) + ")";

                }

                else if (TagID == 637)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( CD.DepartmentID = " + (DepartmentID.ToString()) + ")";
                }

                else if (TagID == 638)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( DR.DepartmentID = " + (DepartmentID.ToString()) + ")";

                }



                #endregion

                #region Radionlogy
                else if (TagID == 541)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( DepartmentID = " + (DepartmentID.ToString()) + ")";

                }
                else if (TagID == 543)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( DepartmentID = " + (DepartmentID.ToString()) + ")";

                }
                else if (TagID == 544)//Patient Approval Status......
                {
                    if (DepartmentID == 0)
                    {
                        strCommand += "  ";
                    }
                    else
                        strCommand += " AND " +
                                        " ( DepartmentID = " + (DepartmentID.ToString()) + ")";

                }
                #endregion


                #region CC
                else if (TagID == 536)//CC
                {
                    strCommand += " WHERE " +
                                    " (CC.dbo.tblAppointmentSetup.ClinicID = " + (DepartmentID.ToString()) + " OR CC.dbo.tblAppointmentSetup.ClinicID IS NULL)";

                }

                #endregion


                #endregion
                /*************************************************************/

                if (Filter.Length > 0)
                {
                    strCommand += Filter;
                }
                else
                {
                    if (dtSearchSetup.Rows.Count > 0)
                    {
                        strCommand += dtSearchSetup.Rows[0]["FilterCondition"].ToString();
                    }
                }

                strCommand += dtSearchSetup.Rows[0]["GroupBy"].ToString();

                strCommand += dtSearchSetup.Rows[0]["OrderBy"].ToString();

                dtRecordSearch = objSearchSetupDB.FetchingRecords(strCommand);

                // dtRecordSearch = objSearchSetupDB.GetRecords(TagID);
                dts = new DataTable();
                dt = new DataTable();
                dgvRecordSearch.Columns.Clear();
                foreach (DataColumn dc in dtRecordSearch.Columns)
                {
                    //dc.DataType = typeof(System.String);
                    DataColumn myDC = new DataColumn(dc.ColumnName, dc.DataType);
                    dts.Columns.Add(myDC);
                }
                
                dts = objSearchSetupDB.FetchingRecords(strCommand, dts);
                //dts = objSearchSetupDB.GetRecords(TagID);
                
                dt = objSearchSetupDetailDB.GetAllLovDetail(TagID, null, null, null, null, null, null);
                
                foreach (DataRow dr in dt.Rows)
                {
                    dgvRecordSearch.Columns.Add(column = new DataGridViewTextBoxColumn());
                    column.Name = dr["FieldName"].ToString();
                    column.Width = Convert.ToInt32(dr["ColumnWidth"].ToString());


                    if (int.Parse(dr["ColumnAlignment"].ToString()) == 1)
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
                    else
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft;

                    masked = dr["ColumnMask"].ToString();

                    foreach (DataRow dRow in dts.Rows)
                    {
                        mask = dRow[0].ToString();

                        int num = 0;
                        foreach (char ch in masked)
                        {

                            if (!ch.Equals('-'))
                            {
                                num++;
                            }

                        }

                        mask = mask.PadLeft(num, '0');
                        int cout = 0;
                        foreach (char ch in masked)
                        {

                            if (ch.Equals('-'))
                            {
                                mask = mask.Insert(cout, "-");

                            }
                            cout++;
                        }
                        dRow[0] = mask;
                    }

                    dgvRecordSearch.Columns[count].HeaderText = dr["HeaderCaption"].ToString();
                    dgvRecordSearch.Columns[count].DataPropertyName = dr["FieldName"].ToString();
                    count++;
                }

                dgvRecordSearch.DataSource = dts;
                cmbSearch.DataSource = dt;
                cmbSearch.DisplayMember = "HeaderCaption";
                cmbSearch.ValueMember = "HeaderCaption";
                lblRecords.Text = dgvRecordSearch.Rows.Count.ToString() + " No.of records";
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        #endregion

        private void txtPercent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPercent.Focus();
                LoadData();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != string.Empty)
            {
                DataTable dtt = ((DataTable)cmbSearch.DataSource);
                DataView dv = dtt.DefaultView;
                dv.RowFilter = "HeaderCaption='" + cmbSearch.Text + "'";
                if (dv.Count > 0)
                {
                    //EvaluateException
                    try
                    {
                        string filter = "Convert(" + Convert.ToString(dv[0]["FieldName"]) + ",'System.String') LIKE '%" + txtSearch.Text + "%'";

                        ((DataTable)dgvRecordSearch.DataSource).DefaultView.RowFilter = filter;
                        //((DataTable)dgvRecordSearch.DataSource).DefaultView.RowFilter = "" + Convert.ToString (dv[0]["FieldName"]) + " LIKE '%" + txtSearch.Text + "%'";
                    }
                    catch (EvaluateException ex)
                    {
                        ((DataTable)dgvRecordSearch.DataSource).DefaultView.RowFilter = "" + dv[0]["FieldName"].ToString() + " = '" + txtSearch.Text + "'";
                    }
                }
                dtt = new DataTable();

            }
            else
            {
                dgvRecordSearch.DataSource = null;
                LoadData();
            }
        }
    }
}