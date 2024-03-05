using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Telerik.Data;
using Telerik.WinControls.Export;
using Telerik.WinControls.UI.Export;

namespace HRMS
{
    public partial class frmLeavesCrossCheck : MetroFramework.Forms.MetroForm
    {
        SqlConnection conn = Connection.FACEIDConnectionString;
        private string loginID = Global.dtUserLoginInfo.Rows[0]["username"].ToString();
        private static int loginUserID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
        public static bool IsLoaded = false;
        private string userTemplate = " has marked ";
        private int recordsFound;
        
        public frmLeavesCrossCheck()
        {
            InitializeComponent();
        }

        public frmLeavesCrossCheck(int menuID)
        {
            InitializeComponent();
        }

        private void Load_UserInputLeaves(DateTime datenow)
        {
            dgvLeavesGrid.DataSource = null;
            String DateforLeaves = Convert.ToString(datenow.ToString("u"));
            
            DateforLeaves = DateforLeaves.Remove(DateforLeaves.IndexOf(' '));
            string dateOne = DateforLeaves + " 00:00:00";
            string dateTwo = DateforLeaves + " 23:23:59";
            LeaveRecordsFound(dateOne, dateTwo);
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetLeavesFrom_UsernDate", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@loginID",loginUserID);
                cmd.Parameters.AddWithValue("@LeavesForDate0", dateOne);
                cmd.Parameters.AddWithValue("@LeavesForDate1", dateTwo);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLeavesGrid.AutoGenerateColumns = false;
                dgvLeavesGrid.DataSource = dt;

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LeaveRecordsFound(string date_One, string date_Two)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_GetLeavesCountFrom_UsernDate", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@loginID", loginUserID);
                cmd.Parameters.AddWithValue("@LeavesForDate0", date_One);
                cmd.Parameters.AddWithValue("@LeavesForDate1", date_Two);
                recordsFound = Convert.ToInt32(cmd.ExecuteScalar());
                lblUser.Text = (loginID + userTemplate + recordsFound + " Leaves").ToUpper();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void frmLeavesCrossCheck_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            lblUser.Text += loginID;
            Load_UserInputLeaves(DateTime.Today);
        }

        private void frmLeavesCrossCheck_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void radCalendar_SelectionChanged(object sender, EventArgs e)
        {
            Load_UserInputLeaves(radCalendar.SelectedDate);
            radButton1.Enabled = true;

        }

        private void radButton1_Click(object sender, EventArgs e)
        {


            
            DialogResult dr = radSaveFileDialog1.ShowDialog();
            if (dr == System.Windows.Forms.DialogResult.OK)
            {
                string selectedFileName = radSaveFileDialog1.FileName;
                ExportToExcelML exporter = new ExportToExcelML(this.dgvLeavesGrid);
                exporter.RunExport(selectedFileName);
            }




        }
    }
}
