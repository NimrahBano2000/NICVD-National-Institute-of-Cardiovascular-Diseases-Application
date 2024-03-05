using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using DBOperations;
using System.Net;
using System.Net.Sockets;

namespace HRMS
{

   
    public partial class frmLogin : Form
    {
        public static bool IsLoaded = false;
        
        public frmLogin()
        {
            InitializeComponent();
        }
        public frmLogin(int MenuID)
        {
            InitializeComponent();
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(Application.StartupPath+"\\");
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //SqlConnection conn = new SqlConnection();
            //object[,] connection = new DBOperations.DBRepository().Get_SQLClient_All_Prod_DB_Connections();
            
            //SqlConnection conn = (SqlConnection)connection[11,2];
            SqlConnection conn = Connection.FACEIDConnectionString;
            
            //SqlConnection conn = (SqlConnection)new DBOperations.DBRepository().Get_SQLClient_All_Prod_DB_Connections()[11, 2];
            Global.dtUserLoginInfo.Rows.Clear();
           
            //conn.ConnectionString = ConfigurationManager.ConnectionStrings["HRMSConnectionString"].ConnectionString;
            conn.Open();
            SqlCommand cmd2 = new SqlCommand();
            cmd2.Connection = conn;
            
            //cmd2.CommandText = "SELECT max (registration) from tblMax_Regis WHERE BranchId = '" + cmbBranch.SelectedValue + "' ";
            cmd2.CommandText = "Select *  from att_user WHERE userlogin='" + txtUserName.Text + "' and pasword= '" + txtPassword.Text + "'";
            SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
            //dtUserLogin = new DataTable();
            sda2.Fill(Global.dtUserLoginInfo);
            conn.Close();
            if (Global.dtUserLoginInfo.Rows.Count > 0)
            {
             
                frmMain objfrmMain = new frmMain(Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                objfrmMain.FormClosed += new FormClosedEventHandler(objfrmMain_FormClosed);
                if (Dns.GetHostName() != "PC-0388" || Dns.GetHostName() != "PC-0790")
                {
                    InsertLoginLogoutAudit(false);
                }
                
                objfrmMain.Show();
                IsLoaded = false;
                this.Hide();

            }
            else 
            {
                //System.Windows.Forms.MessageBox.Show("Invalid User Name or Password, Please try again","User Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    myMessageBox msg = new myMessageBox("\nInvalid User Name or Password, \nPlease try again!",false);
                    msg.ShowDialog();
                msg.Dispose();
                    txtPassword.Text = "";
                    //txtUserName.Focus();
            }
        }

        public static void InsertLoginLogoutAudit(bool isLogOff)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_InsertLoginAudit", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_nUserID", Global.dtUserLoginInfo.Rows[0]["userid"].ToString());
                cmd.Parameters.AddWithValue("@p_nUserName", Global.dtUserLoginInfo.Rows[0]["username"].ToString());
                cmd.Parameters.AddWithValue("@p_nLoginID", Global.dtUserLoginInfo.Rows[0]["userlogin"].ToString());
                cmd.Parameters.AddWithValue("@p_nEmpID", Global.dtUserLoginInfo.Rows[0]["fkEmployeeID"].ToString());
                cmd.Parameters.AddWithValue("@p_strTerminal", Dns.GetHostName());
                cmd.Parameters.AddWithValue("@p_strTerminalIP", Global.GetLocalIPAddress());
                cmd.Parameters.AddWithValue("@p_bisLogOff", isLogOff);
                cmd.Parameters.AddWithValue("@p_dtActivityTime", DateTime.Now);
                cmd.ExecuteNonQuery();
                conn.Close();
            } 
        }

        private void objfrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}
