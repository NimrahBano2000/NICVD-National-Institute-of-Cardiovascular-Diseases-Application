using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Utilities;


namespace Security
{
    public partial class frmReqforPRLookup : RadForm
    {
        //public Dictionary<string,string> searchValues { get; set; }
        public List<string> searchValues { get; set; }
        string storeProcedure = String.Empty;
        private string optionalParameterOne = null;
        private string optionalParameterTwo = null;
        public frmReqforPRLookup(object sp=null, object opParam1 = null, object opParam2 = null)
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
            }
            //   _setDataGrid();
        }

        private void _setDataGrid()
        {
            GridViewTextBoxColumn id = new GridViewTextBoxColumn();
            id.FieldName = "genericID";
            id.Name = "id";
            id.HeaderText = "Generic ID";
            id.TextAlignment = ContentAlignment.MiddleCenter;
            id.Width = 55;
            id.IsVisible = false;
            this.dgvResults.Columns.Add(id);
            

            GridViewTextBoxColumn ItemCode = new GridViewTextBoxColumn();
            ItemCode.FieldName = "GenericName";
            ItemCode.Name = "ItemCode";
            ItemCode.HeaderText = "Generic Item Name";
            ItemCode.Width = 158;
            ItemCode.ReadOnly = true;
            ItemCode.TextAlignment = ContentAlignment.MiddleCenter;
            ItemCode.IsVisible = true;
            this.dgvResults.Columns.Add(ItemCode);

            GridViewTextBoxColumn ItemName = new GridViewTextBoxColumn();
            ItemName.FieldName = "CategoryName";
            ItemName.Name = "ItemName";
            ItemName.HeaderText = "Category Name";
            ItemName.TextAlignment = ContentAlignment.MiddleCenter;
            ItemName.Width = 158;
            ItemName.IsVisible = true;
            ItemName.ReadOnly = true;
            this.dgvResults.Columns.Add(ItemName);

            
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
                //dgvResults.Columns.Clear();
            }
        }

        private void GetSearchResults()
        {
            try
            {
                
                DataTable dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, storeProcedure,optionalParameterOne,optionalParameterTwo);
                if (dt.Rows.Count > 0)
                {
                    //OLD BAQAR'S CODE Commented by Shayan
                    //for (int i = dt.Rows.Count - 1; i >= 0; i--)
                    //{
                    //    DataRow row = dt.Rows[i];
                    //    if (Convert.ToInt32(row["quantity"]) == 0)
                    //    {
                    //        dt.Rows.Remove(row);
                            
                    //    }
                    //}
                    dgvResults.DataSource = dt;
                    CultureInfo culture = new CultureInfo("en-US"); // Specify the culture (US English in this case)
                    string formattedAmount = dt.Rows.Count.ToString("N0", culture);
                    radLabel1.Text = $"{formattedAmount} RECORDS FOUND";
                   // GridFormatting();
                    

                }
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }

        private void GridFormatting()
        {
            try
            {
                foreach (GridViewDataRowInfo row in dgvResults.Rows)
                {
                   
                    ConditionalFormattingObject Purchased = new ConditionalFormattingObject("isReferedToPurchase",
                        ConditionTypes.Equal, "True", "", true);
                    //Purchased.CellForeColor = Color.GreenYellow;
                    //Purchased.CellBackColor = Color.ForestGreen;
                    Purchased.RowBackColor = Color.SkyBlue;
                    
                    dgvResults.Columns["isReferedToPurchase"].ConditionalFormattingObjectList.Add(Purchased);
                    

                }
            }
            catch (Exception )
            {
            }
        }


        private void dgvResult_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                // searchValues = new Dictionary<string, string>();
                searchValues = new List<string>();
                for (int i = 0; i < dgvResults.Columns.Count; i++)
                {
                    searchValues.Add(dgvResults.Rows[e.RowIndex].Cells[i].Value.ToString());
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
        //    try
        //    {
        //        if (e.KeyCode == Keys.Enter)
        //        {
        //            GetSearchResults();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        Helper.ErrorMessage(ex);
        //    }
        }

        private void frmReqforPRLookup_Load(object sender, EventArgs e)
        {
            GetSearchResults();
        }
    }
}
