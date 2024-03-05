using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmPasswordChange : MetroFramework.Forms.MetroForm
    {
        public static bool IsLoaded = false;
        string username;
        public frmPasswordChange()
        {
            InitializeComponent();
        }
        public frmPasswordChange(int MenuID)
        {
            InitializeComponent();
        }

        private void frmPasswordChange_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void frmPasswordChange_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            username = Global.dtUserLoginInfo.Rows[0]["userlogin"].ToString();
            lblUserLogin.Text = "User Name:  "+username;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text != txtRetypeNewPass.Text)
            {
                myMessageBox msg = new myMessageBox("\nNew password does not match", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                SqlConnection conn = Connection.FACEIDConnectionString;
                try
                {
                    conn.Open();
                    SqlCommand cmd2 = new SqlCommand();
                    cmd2.Connection = conn;
                    cmd2.CommandText = "Select *  from att_user WHERE userlogin='" + username + "' and pasword= '" + txtOldPassword.Text + "'";
                    SqlDataAdapter sda2 = new SqlDataAdapter(cmd2);
                    DataTable dtUserLoginInfo = new DataTable();
                    sda2.Fill(dtUserLoginInfo);
                    conn.Close();



                    if (dtUserLoginInfo.Rows.Count == 0)
                    {

                        myMessageBox msg = new myMessageBox("\nInvalid current password", false);
                        msg.ShowDialog();
                        msg.Dispose();

                        txtNewPassword.Text = "";
                        txtRetypeNewPass.Text = "";
                        txtOldPassword.Focus();

                    }
                    else
                    {
                        new Attendance().ChangePassword(username, txtOldPassword.Text, txtNewPassword.Text);
                        myMessageBox msg = new myMessageBox("\nPassword changed successfully", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        txtNewPassword.Text = "";
                        txtOldPassword.Text = "";
                        txtRetypeNewPass.Text = "";
                        this.Close();
                    }


                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            
        }
    }
}
