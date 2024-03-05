
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
//Imports System.Data.SqlClient

namespace Security
{
    public class DataRetriever : IDataPageRetriever
    {

        private string tableName;
        private SqlCommand command;
        private string _searchString = null;

        DataTable dt;
        private DataTable dtSearchSetup;
        private DataTable dtRecordSearch;
        SearchSetup objSearchSetup = new SearchSetup();
        SearchSetupDB objSearchSetupDB = new SearchSetupDB();
        SearchSetupDetail objSearchSetupDetail = new SearchSetupDetail();
        SearchSetupDetailDB objSearchSetupDetailDB = new SearchSetupDetailDB();
        private string _query = string.Empty;
        private string _sortString = string.Empty;
        public string SortString
        {
            get { return _sortString; }
            set { _sortString = value; }
        }

        public string SearchString
        {
            get { return _searchString; }
            set { _searchString = value; }
        }
        static int _TageID = 0;

        public DataRetriever(string connectionString, int TagID)
        {


            dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(TagID, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
            _TageID = TagID;
            _query = string.Empty;
            _query = dtSearchSetup.Rows[0]["SelectStatement"].ToString();

            string[] strr;
            string[] table_;

            strr = Regex.Split(_query, "From"); 
            if (strr.Length == 1)
                strr = Regex.Split(_query, "from");
            if (strr.Length == 1)
                strr = Regex.Split(_query, "FROM");

            table_ = Regex.Split(strr[1].Trim(), " ");

            this.tableName = table_[0].ToString() == "" ? table_[1] : table_[0];


            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            command = connection.CreateCommand();
            //this.tableName = tableName;

        }


        private int rowCountValue = -1;
        public int _Rowcounts = 0;
        public int RowCount
        {
            get
            {
                // Return the existing value if it has already been determined.

                if (!(rowCountValue == -1))
                {
                    return rowCountValue;
                }
                string FilterCondition = dtSearchSetup.Rows[0]["FilterCondition"].ToString();

                if (command.Connection.State == ConnectionState.Closed)
                    command.Connection.Open();

                string cmd = "SELECT COUNT(*) FROM " + tableName;
                string FilterCond = string.Empty;
                FilterCond = (FilterCondition != string.Empty ? FilterCondition : string.Empty);
                cmd += FilterCond;
                // Retrieve the row count from the database.
                if (!string.IsNullOrEmpty(_searchString) && (_searchString != null) && FilterCondition != null)
                {
                    cmd += (FilterCond != string.Empty ? " AND " : " WHERE ") + _searchString;
                    //command.CommandText = "SELECT COUNT(*) FROM " + tableName + " where " + _searchString;
                }
                //else
                //{
                //    command.CommandText = "SELECT COUNT(*) FROM " + tableName;
                //}
                command.CommandText = cmd;
                rowCountValue = Convert.ToInt32(command.ExecuteScalar());
                _Rowcounts = rowCountValue;
                command.Connection.Close();
                return rowCountValue;
            }
        }


        private DataColumnCollection columnsValue;
        public DataColumnCollection Columns
        {
            get
            {
                // Return the existing value if it has already been determined.
                if ((columnsValue != null))
                {
                    return columnsValue;
                }

                // Retrieve the column information from the database.
                if (command.Connection.State == ConnectionState.Closed)
                    command.Connection.Open();
                command.CommandText = _query; //"SELECT * FROM " + tableName;
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                DataTable table = new DataTable();
                table.Locale = System.Globalization.CultureInfo.InvariantCulture;
                adapter.FillSchema(table, SchemaType.Source);
                columnsValue = table.Columns;


                command.Connection.Close();
                return columnsValue;
            }
        }


        private string commaSeparatedListOfColumnNamesValue = null;
        private string CommaSeparatedListOfColumnNames
        {
            get
            {
                // Return the existing value if it has already been determined.
                if ((commaSeparatedListOfColumnNamesValue != null))
                {
                    return commaSeparatedListOfColumnNamesValue;
                }

                // Store a list of column names for use in the
                // SupplyPageOfData method.
                System.Text.StringBuilder commaSeparatedColumnNames = new System.Text.StringBuilder();
                bool firstColumn = true;
                foreach (DataColumn column in Columns)
                {
                    if (!firstColumn)
                    {
                        commaSeparatedColumnNames.Append(", ");
                    }
                    commaSeparatedColumnNames.Append(column.ColumnName);
                    firstColumn = false;
                }

                commaSeparatedListOfColumnNamesValue = commaSeparatedColumnNames.ToString();
                return commaSeparatedListOfColumnNamesValue;
            }
        }

        // Declare variables to be reused by the SupplyPageOfData method.
        private string columnToSortBy;

        private SqlDataAdapter adapter = new SqlDataAdapter();
        public DataTable SupplyPageOfData(int lowerPageBoundary, int rowsPerPage)
        {

            // Store the name of the ID column. This column must contain unique 
            // values so the SQL below will work properly.
            DataTable table = new DataTable();
            if (lowerPageBoundary == 0 || previousCount == 0 || previousCount == rowsPerPage)
            //  if (lowerPageBoundary ==0 || previousCount == 0 || previousCount == 5000)
            {
                if (columnToSortBy == null)
                {
                    columnToSortBy = dtSearchSetup.Rows[0]["ReturnColumn"].ToString();//this.Columns[0].ColumnName;
                }

                if (command.Connection.State == ConnectionState.Closed)
                    command.Connection.Open();

                string querymodification = _query.Trim().Substring(6).Replace("Distinct", "").Replace("DISTINCT", "").Replace("distinct", "");

                string FilterCondi = dtSearchSetup.Rows[0]["FilterCondition"].ToString() != string.Empty ?
                     dtSearchSetup.Rows[0]["FilterCondition"].ToString() : string.Empty;

                querymodification += FilterCondi;

                string cmd = string.Empty;

                if ((!string.IsNullOrEmpty(_searchString) && (_searchString != null)) || (!string.IsNullOrEmpty(_sortString) && (_sortString != null)))
                {

                    cmd = "Select Top " + rowsPerPage + " " + querymodification +
                        (FilterCondi != string.Empty ? " AND " : " WHERE ") + ((!string.IsNullOrEmpty(_searchString) && (_searchString != null)) ? _searchString + " AND " : string.Empty) +
                          columnToSortBy + " NOT IN (SELECT TOP " +
                          lowerPageBoundary + " " + columnToSortBy + " From " +
                           tableName + (FilterCondi != string.Empty ? FilterCondi : string.Empty) + " " + dtSearchSetup.Rows[0]["OrderBy"].ToString() +
                           ") " + ((_sortString == string.Empty || _sortString == null) ? dtSearchSetup.Rows[0]["OrderBy"].ToString() : _sortString);

                    #region old
                    //if (!string.IsNullOrEmpty(_sortString) && (_sortString != null))
                    //{
                    //    command.CommandText = "Select distinct Top " + rowsPerPage + " " + CommaSeparatedListOfColumnNames + " From " + tableName +  
                    //    " where " + _searchString + " And " +
                    //     columnToSortBy + " NOT IN (SELECT TOP " +
                    //    lowerPageBoundary + " " + columnToSortBy + " From " +
                    //    tableName + " order by " + columnToSortBy +
                    //    ") " + " order by " + columnToSortBy;

                    //    //command.CommandText = "Select " + CommaSeparatedListOfColumnNames + " From " + tableName +
                    //    //    " where " + _searchString + " And RowNum <= " + rowsPerPage + " And " + columnToSortBy +
                    //    //    " Not In ( " + "Select " + columnToSortBy + " from ( Select " + columnToSortBy + " from " + tableName + " order by "
                    //    //    + _sortString + " ) where RowNum<=" + lowerPageBoundary + " ) Order By " + _sortString;
                    //}
                    //else
                    //{
                    //    command.CommandText = "Select distinct Top " + rowsPerPage + " " + CommaSeparatedListOfColumnNames + " From " + tableName +
                    //    " where " + _searchString + " And " +
                    //     columnToSortBy + " NOT IN (SELECT TOP " +
                    //    lowerPageBoundary + " " + columnToSortBy + " From " +
                    //    tableName + " order by " + columnToSortBy +
                    //    ") " + " order by " + columnToSortBy;

                    //    //command.CommandText = "Select " + CommaSeparatedListOfColumnNames + " From " + tableName +
                    //    //    " where " + _searchString + " And RowNum <= " + rowsPerPage + " And " + columnToSortBy +
                    //    //    " Not In ( " + "Select " + columnToSortBy + " from ( Select " + columnToSortBy + " from " + tableName + " order by "
                    //    //    + columnToSortBy + " ) where RowNum<=" + lowerPageBoundary + " ) Order By " + columnToSortBy;
                    //}
                    #endregion

                }
                else
                {
                    if (_TageID != -176 && _TageID != -825)
                    {
                        cmd = "Select Top " + rowsPerPage + " " + querymodification +
                             (FilterCondi != string.Empty ? " AND " : " WHERE ") +
                              columnToSortBy + " NOT IN (SELECT TOP " +
                              lowerPageBoundary + " " + columnToSortBy + " From " +
                               tableName + (FilterCondi != string.Empty ? FilterCondi : string.Empty) + " " + dtSearchSetup.Rows[0]["OrderBy"].ToString() +
                               ") " + ((_sortString == string.Empty || _sortString == null) ? dtSearchSetup.Rows[0]["OrderBy"].ToString() : _sortString);
                    }
                    else if (_TageID == -825)
                    {
                        //rowsPerPage = 3000;

                        cmd = "Select Top " + rowsPerPage + " " + querymodification + " " + ((_sortString == string.Empty || _sortString == null) ? dtSearchSetup.Rows[0]["OrderBy"].ToString() : _sortString);



                    }
                    else
                    {
                        cmd = "Select Top " + rowsPerPage + " " + querymodification +
                                 (FilterCondi != string.Empty ? " AND " : " WHERE ") +
                                  columnToSortBy + " NOT IN (SELECT TOP " +
                                  lowerPageBoundary + " " + columnToSortBy + " From " +
                                   tableName + ") " + ((_sortString == string.Empty || _sortString == null) ? dtSearchSetup.Rows[0]["OrderBy"].ToString() : _sortString);
                    }

                    #region old
                    //if (!string.IsNullOrEmpty(_sortString) && (_sortString != null))
                    //{
                    //    command.CommandText = "Select distinct Top " + rowsPerPage + " " + CommaSeparatedListOfColumnNames + " From " + tableName +
                    //    " where " +
                    //     columnToSortBy + " NOT IN (SELECT TOP " +
                    //    lowerPageBoundary + " " + columnToSortBy + " From " +
                    //    tableName + " order by " + columnToSortBy +
                    //    ") " + " order by " + columnToSortBy;

                    //    //command.CommandText = "Select " + CommaSeparatedListOfColumnNames +
                    //    //    " From ( Select " + CommaSeparatedListOfColumnNames + " from " + tableName + " Order By " + _sortString +
                    //    //    ") where RowNum <= " + rowsPerPage + " And " + columnToSortBy + " Not In ( " + "Select " + columnToSortBy +
                    //    //    " from ( Select " + columnToSortBy + " from " + tableName + " order by "
                    //    //    + _sortString + " ) where RowNum<=" + lowerPageBoundary + " ) Order By " + _sortString;
                    //}
                    //else
                    //{
                    //    command.CommandText = "Select " + CommaSeparatedListOfColumnNames +
                    //        " From " + tableName + " where RowNum <= " + rowsPerPage + " And " + columnToSortBy +
                    //        " Not In ( " + "Select " + columnToSortBy + " from ( Select " + columnToSortBy + " from " + tableName +
                    //        " order by " + columnToSortBy + " ) where RowNum<=" + lowerPageBoundary + " ) Order By " + columnToSortBy;
                    //}
                    #endregion
                }
                command.CommandText = cmd;
                adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;


                table.Locale = System.Globalization.CultureInfo.InvariantCulture;
                adapter.Fill(table);

                PreviousTable = table.Clone();

                previousCount = table.Rows.Count;
                command.Connection.Close();
            }
            else
            {
                table = PreviousTable;
            }

            return table;

        }
        static int previousCount = 0;
        static DataTable PreviousTable;
        static int CountRepeatQuery = 0;
    }

}
