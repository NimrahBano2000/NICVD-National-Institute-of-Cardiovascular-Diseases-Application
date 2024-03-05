using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace HRMS
{
    public partial class frmHelperSearch : MetroFramework.Forms.MetroForm
    {
        string queryString = "";
        public List<string> searchValues { get; set; }
        SqlConnection connection;
        SqlCommand cmd;
        

        public frmHelperSearch()
        {
            InitializeComponent();
        }
        public frmHelperSearch(string title, string sqlcommand, SqlConnection conn)
        {
            InitializeComponent();
            this.Text = "Search "+title;
            queryString = sqlcommand;
            connection = conn;
           
        }

        private void GridSearch()
        {
            

            try
            {
                SqlCommand cmd = new SqlCommand(queryString, connection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                radSearch.AutoGenerateColumns = true;
                radSearch.DataSource = dt;
                radSearch.Columns[0].IsVisible = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmHelperSearch_Load(object sender, EventArgs e)
        {
            GridSearch();
        }

        private void radSearch_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                searchValues = new List<string>();
                for (int i = 0; i < radSearch.ColumnCount; i++)
                {
                    searchValues.Add(radSearch.Rows[e.RowIndex].Cells[i].Value.ToString());
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
