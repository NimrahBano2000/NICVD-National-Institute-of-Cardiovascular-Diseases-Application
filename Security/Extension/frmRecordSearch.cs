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
    public partial class frmRecordSearch : RadForm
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
        public frmRecordSearch(int tagID)
        {
            InitializeComponent();
            TagID = tagID;
            _count = 0;
            if (TagID == 23 || TagID == 48 || TagID == 62)
            {
                txtPercent.Value = 1;
            }
            else if (TagID == 1)
            {
                txtPercent.Value = 1;
                NumbersofRecords = 500;
            }
            else
            {
                txtPercent.Value = 100;
            }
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
        public frmRecordSearch(int tagID, int NumbersofRecords)
        {
            InitializeComponent();
            TagID = tagID;
            _count = 0;
            if (TagID == 23 || TagID == 48 || TagID == 62)
            {
                txtPercent.Value = 1;
            }
           else if (TagID == 1)
            {
                txtPercent.Value = 1;
                NumbersofRecords = 500;
            }
            else
            {
                txtPercent.Value = 100;
            }
            this.NumbersofRecords = NumbersofRecords;
        }
        #endregion

        # region Events
        private void frmRecordSearch_Load(object sender, EventArgs e)
        {            
            _count = 0;
            if (TagID == 23 || TagID == 48 || TagID == 62)
            {
                txtPercent.Value = 1;
            }
            else if (TagID == 1)
            {
                txtPercent.Value = 1;
                NumbersofRecords = 500;
            }
            else
            {
                txtPercent.Value = 100;
            }
            try
            {
                LoadGrid();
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
                    LoadGrid();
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
            //if (txtSearch.Text.Length >= 3) 
            //{
                _SearchStr = cmbSearch.Text + " like '%" + txtSearch.Text + "%'";
                selectedindex = cmbSearch.SelectedIndex;
                //dgv.RowCount = 1;
                LoadGrid();
            //}
           
            #region old Code
            ////if (txtSearch.Text != string.Empty)
            ////{

            //    DataTable griddata =(DataTable)dgvRecordSearch.DataSource;


            //    DataView dv = dt.DefaultView;
            //    dv.RowFilter = "HeaderCaption='" + cmbSearch.Text + "'";
            //    if (dv.Count > 0)
            //    {
            //        //EvaluateException
            //        try
            //        {
            //        string filter = "Convert(" + Convert.ToString(dv[0]["FieldName"]) + ",'System.String') LIKE '%" + txtSearch.Text + "%'";
            //        ((DataTable)dgvRecordSearch.DataSource).DefaultView.RowFilter = filter;

            //        }
            //        catch (EvaluateException ex)
            //        {
            //            ((DataTable)dgvRecordSearch.DataSource).DefaultView.RowFilter = "" + dv[0]["FieldName"].ToString() + " = '" + txtSearch.Text + "'";
            //        }
            //    }



            //    if (txtSearch.Text == string.Empty)
            //    {
            //        dt = new DataTable();
            //        dt = objSearchSetupDetailDB.GetAllLovDetail(TagID, null, null, null, null, null, null);
            //        cmbSearch.DataSource = null;
            //        cmbSearch.DataSource = dt;
            //        cmbSearch.DisplayMember = "HeaderCaption";
            //        cmbSearch.ValueMember = "HeaderCaption";
            //    }

            #endregion


        }

        private string connectionString = Connection.HMSConnection.ConnectionString;
        private string table = string.Empty;//"PRS.dbo.tblRegistration";
        private Cache memoryCache;
        private DataRetriever dtRetrive;
        private string _SearchStr = null;
        private string _SortingSrt = null;
        private bool blnStopRepaint = false;       

        private void LoadGrid()
        {

            #region New Code -1
            try
            {
                blnStopRepaint = false;
                cmbSearch.Items.Clear();
                dgvRecordSearch.Columns.Clear();
                blnStopRepaint = true;
                dtRetrive = new DataRetriever(connectionString, TagID);
                dtRetrive.SearchString = _SearchStr;
                dtRetrive.SortString = _SortingSrt;
                
                memoryCache = new Cache(dtRetrive, NumbersofRecords);
               // memoryCache = new Cache(dtRetrive, 5000);

                //DataGridViewCheckBoxColumn chkSelect_ = new DataGridViewCheckBoxColumn();
                //chkSelect_.HeaderText = "";
                //chkSelect_.Name = "chkSelect";
                //chkSelect_.Width = 40;
                //dgv.Columns.Insert(0, chkSelect_);

                foreach (DataColumn column in dtRetrive.Columns)
                {
                    
                        dgvRecordSearch.Columns.Add(column.ColumnName, column.ColumnName);
                        cmbSearch.Items.Add(column.ColumnName.ToString());                    

                }
                dgvRecordSearch.RowCount = dtRetrive.RowCount ;
                lblRecords.Text = dgvRecordSearch.RowCount.ToString() + " Records.";


                if (selectedindex != -1)
                    cmbSearch.SelectedIndex = selectedindex;
                else
                    cmbSearch.SelectedIndex = 0;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
                this.Close();
            }

            this.dgvRecordSearch.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.DisplayedCells);

            #endregion

            dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
            if (dtSearchSetup.Rows.Count > 0)
                this.Text = dtSearchSetup.Rows[0]["Title"].ToString() + "["+dtSearchSetup.Rows[0]["LovID"].ToString()+"]";
            #region New Code
            //dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
            //string _query = string.Empty;
            //_query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();

            ////if (Filter.Length > 0)
            ////{
            ////    _query += Filter;
            ////}
            ////else
            ////{
            ////    _query += dtSearchSetup.Rows[0]["FilterCondition"].ToString();
            ////}

            //strCommand = _query;

            



            //querystr = strCommand;
            //string[] strr;
            //string[] table_;
            
            //    strr = Regex.Split(strCommand, "From");
            //    if(strr.Length==1)
            //        strr = Regex.Split(strCommand, "from");
            //    if (strr.Length == 1)
            //        strr = Regex.Split(strCommand, "FROM");
                    
            //    table_ = Regex.Split(strr[1].Trim(), " ");

            //    table = table_[0].ToString() == "" ? table_[1] : table_[0]; //dtSearchSetup.Rows[0]["TagName"].ToString();

            //DataTable _dtcolumns = new DataTable();
            //_dtcolumns.Columns.Add("ColumnID", typeof(Int32));
            //_dtcolumns.Columns.Add("ColumnName", typeof(String));

            //try
            //{
            //    DataRetriever retriever = new DataRetriever(connectionString, table);

            //    memoryCache = new Cache(retriever, 100);  //A Cache object uses an implementation of this interface
            //    DataRow dr;
            //    int columnindex = 0;

            //    foreach (DataColumn column in retriever.Columns)
            //    {

            //        dgvRecordSearch.Columns.Add(
            //            column.ColumnName, column.ColumnName);

            //        dr = _dtcolumns.NewRow();
            //        dr[0] = columnindex;
            //        dr[1] = column.ColumnName;
            //        _dtcolumns.Rows.Add(dr);
            //        columnindex++;



            //    }
            //    cmbSearch.DataSource = _dtcolumns;
            //    cmbSearch.ValueMember = "ColumnID";
            //    cmbSearch.DisplayMember = "ColumnName";

            //    this.dgvRecordSearch.RowCount = retriever.RowCount;

            //    lblRecords.Text = dgvRecordSearch.Rows.Count.ToString() + " No.of records";


            //}
            //catch (SqlException)
            //{
            //    MessageBox.Show("Connection could not be established. " +
            //        "Verify that the connection string is valid.");
            //    Application.Exit();
            //}


            //this.dgvRecordSearch.AutoResizeColumns(
            //    DataGridViewAutoSizeColumnsMode.DisplayedCells);

            #endregion

            #region Old Code
     //       try
     //       {
               
     //           int count = 0;               
     //           dt = new DataTable();
     //           dt = objSearchSetupDetailDB.GetAllLovDetail(TagID, null, null, null, null, null, null);

     //           dgvRecordSearch.Columns.Clear();
     //           foreach (DataRow dr in dt.Rows)
     //           {
     //               dgvRecordSearch.Columns.Add(column = new DataGridViewTextBoxColumn());
     //               column.Name = dr["FieldName"].ToString();
     //               column.Width = Convert.ToInt32(dr["ColumnWidth"].ToString());


     //               if (int.Parse(dr["ColumnAlignment"].ToString()) == 1)
     //                   column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomRight;
     //               else
     //                   column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.BottomLeft;

     //               masked = dr["ColumnMask"].ToString();

     //               foreach (DataRow dRow in dts.Rows)
     //               {
     //                   mask = dRow[0].ToString();

     //                   int num = 0;
     //                   foreach (char ch in masked)
     //                   {

     //                       if (!ch.Equals('-'))
     //                       {
     //                           num++;
     //                       }

     //                   }

     //                   mask = mask.PadLeft(num, '0');
     //                   int cout = 0;
     //                   foreach (char ch in masked)
     //                   {

     //                       if (ch.Equals('-'))
     //                       {
     //                           mask = mask.Insert(cout, "-");

     //                       }
     //                       cout++;
     //                   }
     //                   dRow[0] = mask;
     //               }

     //               dgvRecordSearch.Columns[count].HeaderText = dr["HeaderCaption"].ToString();
     //               dgvRecordSearch.Columns[count].DataPropertyName = dr["FieldName"].ToString();
     //               count++;
     //           }

     //           dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
     //           strCommand = string.Empty;
     //           string _query = string.Empty;
     //           _query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();
     //           strCommand = _query;
     //           string querymodification = strCommand.Trim().Substring(6);

     //           string FilterCondition = dtSearchSetup.Rows[0]["FilterCondition"].ToString() != string.Empty ?
     //          txtfilter != string.Empty ?
     //          dtSearchSetup.Rows[0]["FilterCondition"].ToString() + " AND " + txtfilter + " AND "
     //          : dtSearchSetup.Rows[0]["FilterCondition"].ToString() + " AND "
     //          : txtfilter != string.Empty ? " WHERE " + txtfilter + " AND " : " WHERE ";

     //           string TableName = dtSearchSetup.Rows[0]["TagName"].ToString();
     //           string columnToSortBy = dtSearchSetup.Rows[0]["ReturnColumn"].ToString();

     //           SqlCommand command;
     //           SqlDataAdapter adapter = new SqlDataAdapter();
     //           SqlConnection connection = new SqlConnection(connectionString);
     //           connection.Open();
     //           command = connection.CreateCommand();
     //           command.CommandText = "Select Top 0 " + querymodification +
     //                       FilterCondition
     //                        + columnToSortBy + " NOT IN (SELECT TOP 0 " +
     //                       " " + columnToSortBy + " From " +
     //                       TableName + dtSearchSetup.Rows[0]["OrderBy"].ToString() +
     //                       ") " + dtSearchSetup.Rows[0]["OrderBy"].ToString();


     //           adapter.SelectCommand = command;

     //           dt_alldata.Locale = System.Globalization.CultureInfo.InvariantCulture;
     //           adapter.Fill(dt_alldata);




     //           dgvRecordSearch.DataSource = dt_alldata;
     //           cmbSearch.DataSource = null;
     //           cmbSearch.DataSource = dt;
     //           cmbSearch.DisplayMember = "HeaderCaption";
     //           cmbSearch.ValueMember = "HeaderCaption";

     //           lblRecords.Text = dgvRecordSearch.Rows.Count.ToString() + " No.of records";

     //       }
     //       catch (Exception )
     //       {
     //           //ExceptionProcessor.ProcessException(exp, true, string.Empty,"frmRecordSearch", //ExceptionProcessor.MethodType.None);
     //           throw exp;
     //       }
    #endregion
        }
        

        //public static DataTable _dttable = new DataTable();
        private void txtPercent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPercent.Focus();
                LoadGrid();
            }
        }
            #region Old Code
        //private Cache memoryCache;
        //private string connectionString = Utilities.Helper.GetDBTKCConnectionString();
        //private string table = string.Empty; //"PRS.dbo.tblRegistration";
        //public static string querystr = string.Empty; //"Select RegNo, PatientName, FCNo, RelationName, G.Description Gender, DATEDIFF(YYYY,DOB,GETDATE())'Age', R.Deleted from PRS.dbo.tblRegistration R LEFT OUTER JOIN TKC.dbo.tblGender G ON R.GenderID=G.GenderID";
        //public interface IDataPageRetriever
        //{
        //    DataTable SupplyPageOfData(int lowerPageBoundary, int rowsPerPage);
        //}

        //public class DataRetriever : IDataPageRetriever
        //{
        //    private string tableName;
        //    private SqlCommand command;


        //    public DataRetriever(string connectionString, string tableName)
        //    {
        //        SqlConnection connection = new SqlConnection(connectionString);
        //        connection.Open();
        //        command = connection.CreateCommand();
        //        this.tableName = tableName;
        //    }


        //    private int rowCountValue = -1;


        //    public int RowCount
        //    {
        //        get
        //        {
        //            // Return the existing value if it has already been determined.
        //            if (rowCountValue != -1)
        //            {
        //                return rowCountValue;
        //            }

        //            // Retrieve the row count from the database.
        //            string FilterCondition = dtSearchSetup.Rows[0]["FilterCondition"].ToString();
        //            command.CommandText = "SELECT COUNT(*) FROM " + tableName + " "+FilterCondition;
        //            rowCountValue = (int)command.ExecuteScalar();
        //            _RowCount = rowCountValue;
        //            return rowCountValue;
        //        }
        //    }

        //    private DataColumnCollection columnsValue;

        //    public DataColumnCollection Columns
        //    {
        //        get
        //        {
        //            // Return the existing value if it has already been determined.
        //            if (columnsValue != null)
        //            {
        //                return columnsValue;
        //            }

        //            // Retrieve the column information from the database.
        //            command.CommandText = querystr;//"SELECT * FROM " + tableName;
        //            // command.CommandText = "SELECT ROW_NUMBER() OVER(ORDER BY trno_tf01 ASC) AS 'hello_id', trno_tf01, trcod_tf01, itm_tf01, rqty_tf01, tqty_tf01, rate_tf01, disc_tf01, tdat_tf01, dep_tf01, expdt_tf01, batch_tf01 FROM " + tableName;
        //            SqlDataAdapter adapter = new SqlDataAdapter();
        //            adapter.SelectCommand = command;
        //            DataTable table = new DataTable();
        //            table.Locale = System.Globalization.CultureInfo.InvariantCulture;
        //            adapter.FillSchema(table, SchemaType.Source);
        //            columnsValue = table.Columns;
        //            return columnsValue;
        //        }
        //    }

        //    private string commaSeparatedListOfColumnNamesValue = null;

        //    private string CommaSeparatedListOfColumnNames
        //    {
        //        get
        //        {
        //            // Return the existing value if it has already been determined.
        //            if (commaSeparatedListOfColumnNamesValue != null)
        //            {
        //                return commaSeparatedListOfColumnNamesValue;
        //            }

        //            // Store a list of column names for use in the
        //            // SupplyPageOfData method.
        //            System.Text.StringBuilder commaSeparatedColumnNames =
        //                new System.Text.StringBuilder();
        //            bool firstColumn = true;
                    
        //            foreach (DataColumn column in Columns)
        //            {
        //                if (!firstColumn)
        //                {
        //                    commaSeparatedColumnNames.Append(", ");
        //                }
        //                commaSeparatedColumnNames.Append(column.ColumnName);
        //                firstColumn = false;
        //            }

        //            commaSeparatedListOfColumnNamesValue =
        //                commaSeparatedColumnNames.ToString();
        //            return commaSeparatedListOfColumnNamesValue;
        //        }
        //    }

           
        //    private string columnToSortBy;
        //    private SqlDataAdapter adapter = new SqlDataAdapter();

           
        //    public DataTable SupplyPageOfData(int lowerPageBoundary, int rowsPerPage)
        //    {
              
        //        if (columnToSortBy == null)
        //        {
        //            columnToSortBy = dtSearchSetup.Rows[0]["ReturnColumn"].ToString();//this.Columns[0].ColumnName;
        //        }

        //        //if (!this.Columns[columnToSortBy].Unique)
        //        //{
        //        //    throw new InvalidOperationException(String.Format(
        //        //        "Column {0} must contain unique values.", columnToSortBy));
        //        //}               





        //        string querymodification = querystr.Trim().Substring(6).Replace("Distinct", "").Replace("DISTINCT", "").Replace("distinct", "");
                
        //        //if (_query.Trim().Substring(6).Contains("distinct") == true
        //            //            || _query.Trim().Substring(6).Contains("DISTINCT") == true
        //            //            || _query.Trim().Substring(6).Contains("Distinct") == true)

        //        string FilterCondition = dtSearchSetup.Rows[0]["FilterCondition"].ToString() != string.Empty ?
        //            txtfilter != string.Empty ?
        //            dtSearchSetup.Rows[0]["FilterCondition"].ToString() + " AND " +txtfilter + " AND "
        //            : dtSearchSetup.Rows[0]["FilterCondition"].ToString() + " AND "
        //            : txtfilter != string.Empty ? " WHERE " + txtfilter + " AND " : " WHERE ";



        //        command.CommandText = "Select distinct Top " + rowsPerPage + " " + querymodification +
        //            FilterCondition
        //             + columnToSortBy + " NOT IN (SELECT TOP " +
        //            lowerPageBoundary + " " + columnToSortBy + " From " +
        //            tableName +" "+ dtSearchSetup.Rows[0]["OrderBy"].ToString() +
        //            ") " + dtSearchSetup.Rows[0]["OrderBy"].ToString();
                               
        //        adapter.SelectCommand = command;

        //        DataTable table = new DataTable();
        //        table.Locale = System.Globalization.CultureInfo.InvariantCulture;
        //        adapter.Fill(table);
                
        //        //if (_dttable.Columns.Count == 0)
        //        //{
        //        //    _dttable = table.Clone();
        //        //    //foreach (DataColumn dc in table.Columns)
        //        //    //{
        //        //    //    try
        //        //    //    {
        //        //    //        _dttable.AcceptChanges();
        //        //    //        _dttable.Columns.Add(dc);
        //        //    //    }
        //        //    //    catch (Exception ex) { }
        //        //    //}
        //        //}

        //        //foreach (DataRow dr in table.Rows)
        //        //{
        //        //    _dttable.ImportRow(dr);
        //        //}
        //        return table;
        //    }

        //}
        //public static int _RowCount;
        //public class Cache
        //{
        //    private static int RowsPerPage;

        //    // Represents one page of data.  
        //    public struct DataPage
        //    {
        //        public DataTable table;
        //        private int lowestIndexValue;
        //        private int highestIndexValue;

        //        public DataPage(DataTable table, int rowIndex)
        //        {
        //            this.table = table;
        //            lowestIndexValue = MapToLowerBoundary(rowIndex);
        //            highestIndexValue = MapToUpperBoundary(rowIndex);
        //            System.Diagnostics.Debug.Assert(lowestIndexValue >= 0);
        //            System.Diagnostics.Debug.Assert(highestIndexValue >= 0);
        //        }

        //        public int LowestIndex
        //        {
        //            get
        //            {
        //                return lowestIndexValue;
        //            }
        //        }

        //        public int HighestIndex
        //        {
        //            get
        //            {
        //                return highestIndexValue;
        //            }
        //        }

        //        public static int MapToLowerBoundary(int rowIndex)
        //        {
        //            // Return the lowest index of a page containing the given index.
        //            return (rowIndex / RowsPerPage) * RowsPerPage;
        //        }

        //        private static int MapToUpperBoundary(int rowIndex)
        //        {
        //            // Return the highest index of a page containing the given index.
        //            return MapToLowerBoundary(rowIndex) + RowsPerPage - 1;
        //        }
        //    }
        //    private DataPage[] cachePages;
        //    private IDataPageRetriever dataSupply;

        //    public Cache(IDataPageRetriever dataSupplier, int rowsPerPage)
        //    {
        //        dataSupply = dataSupplier;
        //        Cache.RowsPerPage = rowsPerPage;
        //        LoadFirstTwoPages();

        //    }
            
        //    private bool IfPageCached_ThenSetElement(int rowIndex, int columnIndex, ref string element)
        //    {

        //        if (IsRowCachedInPage(0, rowIndex))
        //        {
        //            if (columnIndex == 59)
        //                return false;

        //           // if(rowIndex<=cachePages[0].table.Rows.Count-1)
        //            try
        //            {
        //                if (rowIndex < _RowCount - 1)
        //                {
        //                    //if(rowIndex % RowsPerPage<cachePages[0].table.Rows.Count-1)
        //                    element = cachePages[0].table
        //                          .Rows[rowIndex % RowsPerPage][columnIndex].ToString();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                element = null;
        //            }
        //            return true;

        //        }
        //        else if (IsRowCachedInPage(1, rowIndex))
        //        {
        //            //if (rowIndex <= cachePages[1].table.Rows.Count - 1)
        //            try
        //            {
        //                if (rowIndex < _RowCount - 1)
        //                {
        //                    //if (rowIndex % RowsPerPage < cachePages[1].table.Rows.Count - 1)
        //                    element = cachePages[1].table
        //                        .Rows[rowIndex % RowsPerPage][columnIndex].ToString();

        //                }
        //            }
        //            catch (Exception ex) { element = null; 
        //            }
        //            columnIndex = columnIndex - 1;
        //            return true;
        //        }


        //        return false;
        //    }

        //    public string RetrieveElement(int rowIndex, int columnIndex)
        //    {

        //        string element = null;

        //        if (IfPageCached_ThenSetElement(rowIndex, columnIndex, ref element))
        //        {
        //            return element;
        //        }
        //        else
        //        {
        //            return RetrieveData_CacheIt_ThenReturnElement(
        //                rowIndex, columnIndex);
        //        }
        //    }

        //    private void LoadFirstTwoPages()
        //    {
        //        cachePages = new DataPage[]{
        //    new DataPage(dataSupply.SupplyPageOfData(
        //        DataPage.MapToLowerBoundary(0), RowsPerPage), 0), 
        //    new DataPage(dataSupply.SupplyPageOfData(
        //        DataPage.MapToLowerBoundary(RowsPerPage), 
        //        RowsPerPage), RowsPerPage)};
        //    }

        //    private string RetrieveData_CacheIt_ThenReturnElement(
        //    int rowIndex, int columnIndex)
        //    {
        //        // Retrieve a page worth of data containing the requested value.
        //        DataTable table = dataSupply.SupplyPageOfData(
        //            DataPage.MapToLowerBoundary(rowIndex), RowsPerPage);

        //        // Replace the cached page furthest from the requested cell
        //        // with a new page containing the newly retrieved data.
        //        cachePages[GetIndexToUnusedPage(rowIndex)] = new DataPage(table, rowIndex);

        //        return RetrieveElement(rowIndex, columnIndex);
        //    }
           
        //    private int GetIndexToUnusedPage(int rowIndex)
        //    {
        //        if (rowIndex > cachePages[0].HighestIndex &&
        //            rowIndex > cachePages[1].HighestIndex)
        //        {
        //            int offsetFromPage0 = rowIndex - cachePages[0].HighestIndex;
        //            int offsetFromPage1 = rowIndex - cachePages[1].HighestIndex;
        //            if (offsetFromPage0 < offsetFromPage1)
        //            {
        //                return 1;
        //            }
        //            return 0;
        //        }
        //        else
        //        {
        //            int offsetFromPage0 = cachePages[0].LowestIndex - rowIndex;
        //            int offsetFromPage1 = cachePages[1].LowestIndex - rowIndex;
        //            if (offsetFromPage0 < offsetFromPage1)
        //            {
        //                return 1;
        //            }
        //            return 0;
        //        }

        //    }

        //    // Returns a value indicating whether the given row index is contained
        //    // in the given DataPage. 
        //    private bool IsRowCachedInPage(int pageNumber, int rowIndex)
        //    {
        //        return rowIndex <= cachePages[pageNumber].HighestIndex &&
        //            rowIndex >= cachePages[pageNumber].LowestIndex;
        //    }
        //}
        #endregion

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellValueNeeded_1(object sender, DataGridViewCellValueEventArgs e)
        {
            if (blnStopRepaint)
            {
                if (e.RowIndex < dtRetrive._Rowcounts)
                    //if (dgvRecordSearch.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null && dgvRecordSearch.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString()!=string.Empty)
                    e.Value = memoryCache.RetrieveElement(e.RowIndex, e.ColumnIndex);
            }
        }

        private void dgvRecordSearch_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {
            memoryCache.SetRowElement(e.RowIndex, e.ColumnIndex, e.Value);
        }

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
            LoadGrid();
            if (!blnSortDirection)
            {
                dgvRecordSearch.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = System.Windows.Forms.SortOrder.Ascending;
            }
            else
            {
                dgvRecordSearch.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = System.Windows.Forms.SortOrder.Descending;
            }
        }        

        
        
    }
}