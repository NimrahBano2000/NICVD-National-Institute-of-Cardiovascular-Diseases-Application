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
using Security;
using Telerik.WinControls;
using Utilities;

namespace HRMS.Transactions
{
       public partial class frmMaternityLeavesTable : FormExtention
    {
        LeavesDB leavedb = new LeavesDB();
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
            DataTable dt = leavedb.MaternityLoadGrid(empNo);
            dataGridView1.DataSource = dt;

            lastLeaveType = dataGridView1.Rows[0].Cells[1].Value.ToString();
            HRUserlast = dataGridView1.Rows[0].Cells[5].Value.ToString().Trim();
            lastLeaveEndDate = Convert.ToDateTime(dataGridView1.Rows[0].Cells[3].Value);
            
            if (dataGridView1.RowCount > 1)
            {
                secondlastLeaveType = dataGridView1.Rows[1].Cells[1].Value.ToString();
                HRUserSecondLast = dataGridView1.Rows[1].Cells[5].Value.ToString().Trim();
                if (secondlastLeaveType == lastLeaveType && HRUserlast == HRUserSecondLast)
                {
                    Helper.CustomMessage(HRUserlast + " didnt selected proper \nsequence for Maternity Leaves", "Information", RadMessageIcon.Exclamation);
                }
            }
        }
    }
}
