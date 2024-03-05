using System;
using System.Data;
namespace Security
{
    public class Cache
    {


        private static int RowsPerPage;
        // Represents one page of data.  
        public struct DataPage
        {

            public DataTable table;
            private int lowestIndexValue;

            private int highestIndexValue;

            public DataPage(DataTable table, int rowIndex)
            {
                this.table = table;
                lowestIndexValue = MapToLowerBoundary(rowIndex);
                highestIndexValue = MapToUpperBoundary(rowIndex);
                System.Diagnostics.Debug.Assert(lowestIndexValue >= 0);
                System.Diagnostics.Debug.Assert(highestIndexValue >= 0);

            }

            public int LowestIndex
            {
                get { return lowestIndexValue; }
            }

            public int HighestIndex
            {
                get { return highestIndexValue; }
            }

            public static int MapToLowerBoundary(int rowIndex)
            {

                // Return the lowest index of a page containing the given index.
                return (rowIndex / Cache.RowsPerPage) * Cache.RowsPerPage;

            }

            private static int MapToUpperBoundary(int rowIndex)
            {

                // Return the highest index of a page containing the given index.
                return MapToLowerBoundary(rowIndex) + Cache.RowsPerPage - 1;

            }

        }

        private DataPage[] cachePages;

        private IDataPageRetriever dataSupply;

        public Cache(IDataPageRetriever dataSupplier, int rowsPerPage)
        {
            dataSupply = dataSupplier;
            Cache.RowsPerPage = rowsPerPage;
            LoadFirstTwoPages();

        }

        // Sets the value of the element parameter if the value is in the cache.
        private bool IfPageCached_ThenSetElement(int rowIndex, int columnIndex, ref string element)
        {

            if (IsRowCachedInPage(0, rowIndex))
            {
                element = cachePages[0].table.Rows[rowIndex % RowsPerPage][columnIndex].ToString();
                return true;
            }
            else if (IsRowCachedInPage(1, rowIndex))
            {
                element = cachePages[1].table.Rows[rowIndex % RowsPerPage][columnIndex].ToString();
                return true;
            }
            //If rowIndex < cachePages.Length * RowsPerPage Then
            //End If
            return false;
           
        }
        public delegate void UpdateChangeHandler(object sender, UpdateDataArgs e);
        public event UpdateChangeHandler UpdateChangesToDB;
        private void UpdateCahnges()
        {
            DataTable dtUpdate = cachePages[0].table.GetChanges();
            if ((dtUpdate != null) && dtUpdate.Rows.Count > 0)
            {
                UpdateDataArgs _updateArgs = new UpdateDataArgs(dtUpdate);
                if (UpdateChangesToDB != null)
                {
                    UpdateChangesToDB(this, _updateArgs);
                }
                //MessageBox.Show(dtUpdate.Rows.Count.ToString & " Rows are chaged in Page 0")
            }
            dtUpdate = cachePages[1].table.GetChanges();
            if ((dtUpdate != null) && dtUpdate.Rows.Count > 0)
            {
                UpdateDataArgs _updateArgs = new UpdateDataArgs(dtUpdate);
                if (UpdateChangesToDB != null)
                {
                    UpdateChangesToDB(this, _updateArgs);
                }
                //MessageBox.Show(dtUpdate.Rows.Count.ToString & " Rows are chaged in Page 1")
            }
        }

        public string RetrieveElement(int rowIndex, int columnIndex)
        { 
            //// Adding Try Catch to Avoid Cross Mark on Grid on 15022023
            try {
            string element = null;
            if (IfPageCached_ThenSetElement(rowIndex, columnIndex, ref element))
            {
                return element;
            }
            else
            {
                UpdateCahnges();
                return RetrieveData_CacheIt_ThenReturnElement(rowIndex, columnIndex);
            }
            }
            catch(Exception ex) 
            {
                return string.Empty;
            }
        }

        public void SetRowElement(int rowIndex, int colIndex, object cellValue)
        {
            if (IsRowCachedInPage(0, rowIndex))
            {
                cachePages[0].table.Rows[rowIndex % RowsPerPage][colIndex] = cellValue;
            }
            else if (IsRowCachedInPage(1, rowIndex))
            {
                cachePages[1].table.Rows[rowIndex % RowsPerPage][colIndex] = cellValue;
            }
        }

        public void RemoveRow(int rowIndex)
        {
            ResetCache(rowIndex);
            //If IsRowCachedInPage(0, rowIndex) Then
            //    'cachePages(0).table.Rows.RemoveAt(rowIndex)
            //End If
        }

        private void ResetCache(int rowToDelete)
        {
            //rowToDelete = rowToDelete - 1
            if (cachePages[0].LowestIndex > cachePages[1].LowestIndex)
            {
                DataTable table = dataSupply.SupplyPageOfData(cachePages[0].LowestIndex, RowsPerPage);
                DataPage tempDataPage1 = new DataPage(table, cachePages[0].LowestIndex);
                cachePages[0] = tempDataPage1;

                table = dataSupply.SupplyPageOfData(cachePages[1].LowestIndex, RowsPerPage);
                DataPage tempDataPage2 = new DataPage(table, cachePages[1].LowestIndex);
                cachePages[1] = tempDataPage2;
            }
            else
            {
                DataTable table = dataSupply.SupplyPageOfData(cachePages[1].LowestIndex, RowsPerPage);
                DataPage tempDataPage2 = new DataPage(table, cachePages[1].LowestIndex);
                cachePages[1] = tempDataPage2;
            }
            //MessageBox.Show(DataPage.MapToLowerBoundary(rowToDelete).ToString)
            //MessageBox.Show(GetCurrentRowPage(rowToDelete).ToString)
        }
        private int GetCurrentRowPage(int rowIndex)
        {

            int valToReturn = 0;
            if (rowIndex >= cachePages[0].LowestIndex && rowIndex <= cachePages[0].HighestIndex)
            {
                valToReturn = 0;
            }
            else
            {
                valToReturn = 1;
            }
            return valToReturn;
        }


        private void LoadFirstTwoPages()
        {
            cachePages = new DataPage[] {
            new DataPage(dataSupply.SupplyPageOfData(DataPage.MapToLowerBoundary(0), RowsPerPage), 0),
            new DataPage(dataSupply.SupplyPageOfData(DataPage.MapToLowerBoundary(RowsPerPage), RowsPerPage), RowsPerPage)
        };

        }

        private string RetrieveData_CacheIt_ThenReturnElement(int rowIndex, int columnIndex)
        {

            // Retrieve a page worth of data containing the requested value.
            DataTable table = dataSupply.SupplyPageOfData(DataPage.MapToLowerBoundary(rowIndex), RowsPerPage);

            // Replace the cached page furthest from the requested cell
            // with a new page containing the newly retrieved data.
            cachePages[GetIndexToUnusedPage(rowIndex)] = new DataPage(table, rowIndex);

            return RetrieveElement(rowIndex, columnIndex);

        }

        // Returns the index of the cached page most distant from the given index
        // and therefore least likely to be reused.
        private int GetIndexToUnusedPage(int rowIndex)
        {


            if (rowIndex > cachePages[0].HighestIndex && rowIndex > cachePages[1].HighestIndex)
            {
                int offsetFromPage0 = rowIndex - cachePages[0].HighestIndex;
                int offsetFromPage1 = rowIndex - cachePages[1].HighestIndex;
                if (offsetFromPage0 < offsetFromPage1)
                {
                    return 1;
                }
                return 0;
            }
            else
            {
                int offsetFromPage0 = cachePages[0].LowestIndex - rowIndex;
                int offsetFromPage1 = cachePages[1].LowestIndex - rowIndex;
                if (offsetFromPage0 < offsetFromPage1)
                {
                    return 1;
                }
                return 0;
            }

        }

        // Returns a value indicating whether the given row index is contained
        // in the given DataPage. 
        private bool IsRowCachedInPage(int pageNumber, int rowIndex)
        {

            return rowIndex <= cachePages[pageNumber].HighestIndex && rowIndex >= cachePages[pageNumber].LowestIndex;

        }

    }
    public class UpdateDataArgs : EventArgs
    {
        private DataTable _DbToUpdate;
        public DataTable DBToUpdate
        {
            get { return _DbToUpdate; }
            set { _DbToUpdate = value; }
        }

        public UpdateDataArgs(DataTable DbToUpdateArgs)
        {
            this._DbToUpdate = DbToUpdateArgs;
        }

    }
}
