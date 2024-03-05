using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Utilities;


namespace Security
{
    public partial class frmLookup : RadForm
    {
        //public Dictionary<string,string> searchValues { get; set; }
        public List<string> searchValues { get; set; }
        string storeProcedure = String.Empty;
        private string optionalParameterOne = null;
        private string optionalParameterTwo = null;
        public frmLookup(object sp=null, object opParam1 = null, object opParam2 = null)
        {
            InitializeComponent();
            storeProcedure = sp.ToString();
            if (opParam1 != null)
            {
                optionalParameterOne = opParam1.ToString();
                if (opParam2 != null)
                {
                    optionalParameterTwo = opParam2.ToString();
                }

                GetSearchResults();
            }
            //   _setDataGrid();
        }

        private DataTable SearchResults(int searchByID, string textvalue, string sp, string opParam1, string opParam2)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter(sp, dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
           
           dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
           dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
           if (opParam1 != null)
           {
               dbAdapter.SelectCommand.Parameters.AddWithValue("@OptionalParam1", opParam1);
           }
           else
           {
               dbAdapter.SelectCommand.Parameters.AddWithValue("@OptionalParam1", DBNull.Value);
           }
           if (opParam2 != null)
           {
               dbAdapter.SelectCommand.Parameters.AddWithValue("@OptionalParam2", opParam2);
           }
           else
           {
               dbAdapter.SelectCommand.Parameters.AddWithValue("@OptionalParam2", DBNull.Value);
           }
           
          
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

           dbAdapter.Fill(dtMasterItemSetup);

           return dtMasterItemSetup;
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (txtValue.Text.Length >= 3)
            {
                GetSearchResults();
            }
            else if (txtValue.Text.Length < 1)
            {
                dgvResult.Columns.Clear();
            }
        }

        private void GetSearchResults()
        {
            try
            {
                dgvResult.Columns.Clear();
                DataTable dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, storeProcedure,optionalParameterOne,optionalParameterTwo);
                if (dt.Rows.Count > 0)
                {
                    dgvResult.DataSource = dt;
                 
                }
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }


        private void dgvResult_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                // searchValues = new Dictionary<string, string>();
                searchValues = new List<string>();
                for (int i = 0; i < dgvResult.Columns.Count; i++)
                {
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[i].Value.ToString());
                    //searchValues.Add(dgvResult.Rows[e.ColumnIndex].Cells[i].Value.ToString(),dgvResult.Rows[e.RowIndex].Cells[i].Value.ToString());
                }
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[0].Value.ToString());
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[1].Value.ToString());
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString() == "" ? "0" :dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString());
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString() == "" ? "0" :dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString());
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString() == "" ? "0" :dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString());
                //searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString() == "" ? "0" :dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString());
                this.Close();
            }
            catch (Exception )
            {
                
            }
            
        }

        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    GetSearchResults();
                }
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }
    }
}
