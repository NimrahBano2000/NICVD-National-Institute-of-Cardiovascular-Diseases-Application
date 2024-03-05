using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmMaternityLeavesTable : Form
    {
        //readonly string cs = ConfigurationManager.ConnectionStrings["TestConnectionString"].ConnectionString;
        SqlConnection conn = Connection.FACEIDConnectionString;
        public static string lastLeaveType = "";
        private string secondlastLeaveType;
        private string HRUserlast;
        private string HRUserSecondLast;
        public static DateTime lastLeaveEndDate;
        private int empNo;
        public frmMaternityLeavesTable()
        {
            InitializeComponent();
        }
        public frmMaternityLeavesTable(int emp)
        {
            empNo = emp;
            InitializeComponent();
        }

        private void frmMaternityLeavesTable_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlDataAdapter data = new SqlDataAdapter("usp_getMaternetityLeavesGrid", conn);
                data.SelectCommand.CommandType = CommandType.StoredProcedure;
                data.SelectCommand.Parameters.Add("@employeeID", empNo);
                DataTable dt = new DataTable();
                data.Fill(dt);
                dataGridView1.DataSource = dt;

                lastLeaveType = dataGridView1.Rows[0].Cells[1].Value.ToString();
                HRUserlast = dataGridView1.Rows[0].Cells[5].Value.ToString().Trim();
                lastLeaveEndDate = Convert.ToDateTime(dataGridView1.Rows[0].Cells[3].Value);

            }
            finally
            {
                conn.Close();
            }
            
            
            if (dataGridView1.RowCount > 1)
            {
                secondlastLeaveType = dataGridView1.Rows[1].Cells[1].Value.ToString();
                HRUserSecondLast = dataGridView1.Rows[1].Cells[5].Value.ToString().Trim();
                if (secondlastLeaveType == lastLeaveType && HRUserlast == HRUserSecondLast)
                {
                    myMessageBox msg = new myMessageBox(HRUserlast + " didnt selected proper \nsequence for Maternity Leaves",false);
                    msg.ShowDialog();
                }
            }
        }
    }
}
