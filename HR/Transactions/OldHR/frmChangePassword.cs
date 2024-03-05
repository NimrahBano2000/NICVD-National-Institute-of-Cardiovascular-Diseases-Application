using System;

using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using DBOperations;
namespace HRMS
{

   
    public partial class frmChangePassword : Form
    {
        public static bool IsLoaded = false;
        public frmChangePassword()
        {
            InitializeComponent();
        }

        public frmChangePassword(int MenuID)
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(Application.StartupPath+"\\");
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            SqlConnection conn = (SqlConnection)new DBOperations.DBRepository().Get_SQLClient_All_Prod_DB_Connections()[11, 2];
            Global.dtUserLoginInfo.Rows.Clear();

            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;

            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select *  from att_user WHERE userlogin='" + lblUserLogin.Text + "' and pasword= '" + txtOldPassword.Text + "'";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(Global.dtUserLoginInfo);
            conn.Close();
            if (Global.dtUserLoginInfo.Rows.Count == 0)
            {
                
                MessageBox.Show("Invalid current password", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtNewPassword.Text = "";
                txtOldPassword.Focus();

            }
            else
            {
                new Attendance().ChangePassword(lblUserLogin.Text, txtOldPassword.Text, txtNewPassword.Text); 
               MessageBox.Show("Password changed successfully", "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               txtNewPassword.Text = "";
               txtOldPassword.Text = "";
               this.Close();
            }
           
           
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            lblUserLogin.Text = Global.dtUserLoginInfo.Rows[0]["userlogin"].ToString();
        }

        private void frmChangePassword_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}
