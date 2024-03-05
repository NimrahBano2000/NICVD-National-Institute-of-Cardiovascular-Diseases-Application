using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Telerik.WinControls.UI;
using Utilities;

namespace Security
{
    public partial class frmSearch : RadForm
    {
        //private string m_NewKey = "";
        //private string m_Key = "";
        //private const string m_InternalKey = "1234567891123456";

        //XCryptEngine xe = new XCryptEngine(); 
        #region Variables
        public static string strCommand;
        
        DataTable dt;
        public static DataTable dtSearchSetup;
        public static DataTable dtRecordSearch;
        SearchSetup objSearchSetup = new SearchSetup();
        SearchSetupDB objSearchSetupDB = new SearchSetupDB();
        SearchSetupDetail objSearchSetupDetail = new SearchSetupDetail();
        SearchSetupDetailDB objSearchSetupDetailDB = new SearchSetupDetailDB();
        DataGridViewTextBoxColumn column;
        private String m_strReturnColumn = String.Empty;
        private String m_strReturnColumn1 = String.Empty;
        private String m_strReturnColumn2 = String.Empty;
        private String m_strReturnColumn3 = String.Empty;
        int TagID;
        string masked;
        string mask;
        ListBox lbBox = new ListBox();
        DataTable dts=new DataTable();
        int Count = 0;
        private string strFilterCondition = string.Empty;
        static int _count=0;
        int NumbersofRecords = 5000;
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

        public String ReturnColumn3
        {
            get
            {
                return m_strReturnColumn3;

            }
            set
            {
                m_strReturnColumn3 = value;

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
        public frmSearch(int tagID)
        {
            InitializeComponent();
            TagID = tagID;
            _count = 0;
          
            //LoadGrid();
            //if (backgroundWorker1.IsBusy != true)
            //{
            //    // Start the asynchronous operation.
            //    backgroundWorker1.RunWorkerAsync();
            //}
        }

        //public string Decrypt(string a_String)
        //{
        //    xe.InitializeEngine(XCryptEngine.AlgorithmType.TripleDES);
        //    xe.Key = m_Key;
        //    return xe.Decrypt(a_String);
        //}
        public frmSearch(int tagID, int NumbersofRecords)
        {
            InitializeComponent();
            TagID = tagID;
            _count = 0;
           //// if (TagID == 23 || TagID == 48 || TagID == 62)
           //// {
           ////     txtPercent.Value = 1;
           //// }
           ////else if (TagID == 1)
           //// {
           ////     txtPercent.Value = 1;
           ////     NumbersofRecords = 500;
           //// }
           //// else
           //// {
           ////     txtPercent.Value = 100;
           //// }
            this.NumbersofRecords = NumbersofRecords;
        }
        #endregion

        # region Events
        private void frmRecordSearch_Load(object sender, EventArgs e)
        {            
            _count = 0;
            //if (TagID == 23 || TagID == 48 || TagID == 62)
            //{
            //    txtPercent.Value = 1;
            //}
            //else if (TagID == 1)
            //{
            //    txtPercent.Value = 1;
            //    NumbersofRecords = 500;
            //}
            //else
            //{
            //    txtPercent.Value = 100;
            //}
            try
            {
                LoadData();
                txtSearch.Focus();
                //if (TagID.ToString() == "4")
                //{
                //    foreach (DataGridViewRow row in dgvRecordSearch.Rows)
                //    {
                //        var pass = row.Cells["Password"].Value.ToString();
                //        row.Cells["Password"].Value = Decrypt(pass);

                //    }
                //}



            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            //if (backgroundWorker1.IsBusy != true)
            //{
            //    // Start the asynchronous operation.
            //    backgroundWorker1.RunWorkerAsync();
            //}
            
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRecordSearch.Rows.Count > 0)
                {
                    this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                    if (dtSearchSetup.Rows[0]["ReturnColumn1"].ToString() != string.Empty)
                    {
                        this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn1"].ToString()].Value.ToString();
                    }
                    if (dtSearchSetup.Rows[0]["ReturnColumn2"].ToString() != string.Empty)
                    {
                        this.ReturnColumn2 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn2"].ToString()].Value.ToString();
                    }
                    if (dtSearchSetup.Rows[0]["ReturnColumn3"].ToString() != string.Empty)
                    {
                        this.ReturnColumn3 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn3"].ToString()].Value.ToString();
                    }
                    this.Close();
                }
            }
            catch (Exception )
            {
               
            }
        }
        private void dgvRecordSearch_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvRecordSearch.Rows.Count > 0)
            {
                this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                if (dtSearchSetup.Rows[0]["ReturnColumn1"].ToString() != string.Empty)
                {
                    this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn1"].ToString()].Value.ToString();
                }
                if (dtSearchSetup.Rows[0]["ReturnColumn2"].ToString() != string.Empty)
                {
                    this.ReturnColumn2 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn2"].ToString()].Value.ToString();
                }
                if (dtSearchSetup.Rows[0]["ReturnColumn3"].ToString() != string.Empty)
                {
                    this.ReturnColumn3 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn3"].ToString()].Value.ToString();
                }
                this.Close();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
      
        private void dgvRecordSearch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (dgvRecordSearch.Rows.Count > 0)
                    {
                        this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                        if (dtSearchSetup.Rows[0]["ReturnColumn1"].ToString() != string.Empty)
                        {
                            this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn1"].ToString()].Value.ToString();
                        }
                        if (dtSearchSetup.Rows[0]["ReturnColumn2"].ToString() != string.Empty)
                        {
                            this.ReturnColumn2 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn2"].ToString()].Value.ToString();
                        }
                        this.Close();
                    }
                }
            }
            catch (Exception )
            {
              
            }
        }
        private void frmRecordSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) //Close
            {
                if (txtSearch.Text == string.Empty)
                {
                    this.Close();
                }
                if (txtSearch.Text != string.Empty)
                {
                    txtSearch.Text = string.Empty;
                    dgvRecordSearch.Columns.Clear();
                    if (dgvRecordSearch.Rows.Count > 0)
                        dgvRecordSearch.Rows.Clear();
                    dgvRecordSearch.DataSource = null;
                    dgvRecordSearch.VirtualMode = true;
                    LoadData();
                }
                

            }
        }
        private void dgvRecordSearch_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {                
                int RowCount = e.RowIndex;
                if (RowCount != -1 & dgvRecordSearch.Rows.Count > 0)
                {
                    this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                    if (dtSearchSetup.Rows[0]["ReturnColumn1"].ToString() != string.Empty)
                    {
                        this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn1"].ToString()].Value.ToString();
                    }
                    if (dtSearchSetup.Rows[0]["ReturnColumn2"].ToString() != string.Empty)
                    {
                        this.ReturnColumn2 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn2"].ToString()].Value.ToString();
                    }
                    this.Close();
                }
            }
            catch (Exception )
            {
                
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
            catch (Exception )
            {
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                   // btnImgOK.Focus();
                }
            }
            catch (Exception )
            {
               
            }
        }
        private void dgvRecordSearch_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            //e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            //dgvRecordSearch.Columns.Item(e.Column.Index).SortMode = DataGridViewColumnSortMode.NotSortable;
        }
        #endregion

        public static string txtfilter = string.Empty;
        private int selectedindex = -1;
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (cmbSearch.SelectedIndex == 0) 
            {
                if (txtSearch.TextLength > 6)
                {
                    LoadData(cmbSearch.Text, txtSearch.Text);
                    txtSearch.Focus();
                }
                if (txtSearch.TextLength == 0)
                {
                    LoadData();
                }
            }
            else
            {
                if (txtSearch.TextLength >= 4)
                {
                    LoadData(cmbSearch.Text, txtSearch.Text);
                    txtSearch.Focus();
                }
                if (txtSearch.TextLength == 0)
                {
                    LoadData();
                }

            }
           

        }

        private string connectionString = Connection.HMSConnection.ConnectionString;
        private string table = string.Empty;//"PRS.dbo.tblRegistration";
        private Cache memoryCache;
        private DataRetriever dtRetrive;
        private string _SearchStr = null;
        private string _SortingSrt = null;
        private bool blnStopRepaint = false;       

        //private void LoadGrid()
        //{

        //    #region New Code -1
        //    try
        //    {
        //        blnStopRepaint = false;
        //        cmbSearch.Items.Clear();
        //        dgvRecordSearch.Columns.Clear();
        //        blnStopRepaint = true;
        //        dtRetrive = new DataRetriever(connectionString, TagID);
        //        dtRetrive.SearchString = _SearchStr;
        //        dtRetrive.SortString = _SortingSrt;
                
        //        memoryCache = new Cache(dtRetrive, NumbersofRecords);
        //       // memoryCache = new Cache(dtRetrive, 5000);

        //        //DataGridViewCheckBoxColumn chkSelect_ = new DataGridViewCheckBoxColumn();
        //        //chkSelect_.HeaderText = "";
        //        //chkSelect_.Name = "chkSelect";
        //        //chkSelect_.Width = 40;
        //        //dgv.Columns.Insert(0, chkSelect_);

        //        foreach (DataColumn column in dtRetrive.Columns)
        //        {
                    
        //                dgvRecordSearch.Columns.Add(column.ColumnName, column.ColumnName);
        //                cmbSearch.Items.Add(column.ColumnName.ToString());                    

        //        }
        //        dgvRecordSearch.RowCount = dtRetrive.RowCount ;
        //        lblRecords.Text = dgvRecordSearch.RowCount.ToString() + " Records.";


        //        if (selectedindex != -1)
        //            cmbSearch.SelectedIndex = selectedindex;
        //        else
        //            cmbSearch.SelectedIndex = 0;
                
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message.ToString());
        //        this.Close();
        //    }

        //    this.dgvRecordSearch.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);

        //    #endregion

        //    dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
        //    if (dtSearchSetup.Rows.Count > 0)
        //        this.Text = dtSearchSetup.Rows[0]["Title"].ToString() + "["+dtSearchSetup.Rows[0]["LovID"].ToString()+"]";
           
        //}

        private void LoadData()
        {
            try
            {
                dgvRecordSearch.Focus();
                cmbSearch.Items.Clear();
                this.Text = "List Of Values";
                
                strCommand = string.Empty;
                string _query = string.Empty;

                dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
                _query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();

                if ((_query.Contains("Select") == true || _query.Contains("select") == true) &&
                    _query.Trim().Substring(6).Contains("distinct") == true)
                {
                    strCommand += "Select distinct TOP (" + 500 + ")  " + _query.Trim().Substring(15);
                }
                else if (_query.Contains("Select") == true || _query.Contains("select") == true || _query.Contains("SELECT") == true)
                {
                    strCommand += "Select TOP (" + 500 + ")  " + _query.Trim().Substring(6);
                }
                else
                {
                    strCommand += _query;
                }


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

                strCommand += " " + dtSearchSetup.Rows[0]["GroupBy"].ToString();

                strCommand += " " + dtSearchSetup.Rows[0]["OrderBy"].ToString();

                dtRecordSearch = objSearchSetupDB.FetchingRecords(strCommand);

                // dtRecordSearch = objSearchSetupDB.GetRecords(TagID);
                dts = new DataTable();
                dt = new DataTable();
                dgvRecordSearch.Columns.Clear();
                int ColumnCount = 0;
                foreach (DataColumn dc in dtRecordSearch.Columns)
                {
                    //dc.DataType = typeof(System.String);
                    DataColumn myDC = new DataColumn(dc.ColumnName, dc.DataType);
                    dts.Columns.Add(myDC);
                    cmbSearch.Items.Add(dtRecordSearch.Columns[ColumnCount].ToString());
                    ColumnCount++;
                }

                dts = objSearchSetupDB.FetchingRecords(strCommand, dts);


                dgvRecordSearch.DataSource = dts;
                if (selectedindex != -1)
                    cmbSearch.SelectedIndex = selectedindex;
                else
                    cmbSearch.SelectedIndex = 0;

                lblRecords.Text = dgvRecordSearch.Rows.Count.ToString() + " No.of records";
                if (dtSearchSetup.Rows.Count > 0)
                    this.Text = dtSearchSetup.Rows[0]["Title"].ToString() + "["+dtSearchSetup.Rows[0]["LovID"].ToString()+"]";
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }

        private void LoadData(string FilterColumn, string FilterQuery)
        {
            try
            {
                
                dgvRecordSearch.Focus();
                this.Text = "List Of Values";
                
                strCommand = string.Empty;
                string _query = string.Empty;

                dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
                _query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();

                if ((_query.Contains("Select") == true || _query.Contains("select") == true) &&
                    _query.Trim().Substring(6).ToLower().Contains("distinct") == true)
                {
                   // strCommand += "Select distinct TOP (" + 2 + ") Percent " + _query.Trim().Substring(15);
                    strCommand += "Select " + _query.Trim().Substring(15);
                }
                else if (_query.Contains("Select") == true || _query.Contains("select") == true || _query.Contains("SELECT") == true)
                {
                    //strCommand += "Select TOP (" + 2 + ") Percent " + _query.Trim().Substring(6);
                    strCommand += "Select " + _query.Trim().Substring(6);
                }
                else
                {
                    strCommand += _query;
                }
     

               

                if (Filter.Length > 0)
                {
                    strCommand += Filter;
                }
                else
                {
                    if (dtSearchSetup.Rows.Count > 0)
                    {
                        strCommand += dtSearchSetup.Rows[0]["FilterCondition"].ToString();
                        if (string.IsNullOrEmpty(dtSearchSetup.Rows[0]["FilterCondition"].ToString()))
                        {
                            strCommand += " Where " + cmbSearch.Text + " Like '%" + txtSearch.Text + "%'";
                        }
                        else
                        {
                            strCommand += " and " + cmbSearch.Text + " Like '%" + txtSearch.Text + "%'";
                        }
                    }
                }

                strCommand += dtSearchSetup.Rows[0]["GroupBy"].ToString();

                strCommand += dtSearchSetup.Rows[0]["OrderBy"].ToString();

                dtRecordSearch = objSearchSetupDB.FetchingRecords(strCommand);

                // dtRecordSearch = objSearchSetupDB.GetRecords(TagID);
                dts = new DataTable();
                dt = new DataTable();
                dgvRecordSearch.Columns.Clear();
                int ColumnCount = 0;
                foreach (DataColumn dc in dtRecordSearch.Columns)
                {
                    //dc.DataType = typeof(System.String);
                    DataColumn myDC = new DataColumn(dc.ColumnName, dc.DataType);
                    dts.Columns.Add(myDC);
                    cmbSearch.Items.Add(dtRecordSearch.Columns[ColumnCount].ToString());
                    ColumnCount++;
                }

                dts = objSearchSetupDB.FetchingRecords(strCommand, dts);


                dgvRecordSearch.DataSource = dts;
                

                lblRecords.Text = dgvRecordSearch.Rows.Count.ToString() + " No.of records";
            }
            catch (Exception exp)
            {
                //ExceptionProcessor.ProcessException(exp, true, string.Empty, "frmRecordSearch", //ExceptionProcessor.MethodType.None);
                throw exp;
            }
        }
        //public static DataTable _dttable = new DataTable();
      
           

        

       

      

        Boolean blnSortDirection = true;
        private void dgvRecordSearch_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (blnSortDirection)
            {
                blnSortDirection = false;
                _SortingSrt = " ORDER BY " + dgvRecordSearch.Columns[e.ColumnIndex].Name + " ASC";
            }
            else
            {
                blnSortDirection = true;
                _SortingSrt = " ORDER BY " + dgvRecordSearch.Columns[e.ColumnIndex].Name + " DESC";
            }
            LoadData();
           
        }

        private void dgvRecordSearch_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                int RowCount = e.RowIndex;
                if (RowCount != -1 & dgvRecordSearch.Rows.Count > 0)
                {
                    this.ReturnColumn = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn"].ToString()].Value.ToString();
                    if (dtSearchSetup.Rows[0]["ReturnColumn1"].ToString() != string.Empty)
                    {
                        this.ReturnColumn1 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn1"].ToString()].Value.ToString();
                    }
                    if (dtSearchSetup.Rows[0]["ReturnColumn2"].ToString() != string.Empty)
                    {
                        this.ReturnColumn2 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn2"].ToString()].Value.ToString();
                    }
                    if (dtSearchSetup.Rows[0]["ReturnColumn3"].ToString() != string.Empty)
                    {
                        this.ReturnColumn3 = dgvRecordSearch.CurrentRow.Cells[dtSearchSetup.Rows[0]["ReturnColumn3"].ToString()].Value.ToString();
                    }
                    this.Close();
                }
            }
            catch (Exception)
            {

            }
        }
    }
}