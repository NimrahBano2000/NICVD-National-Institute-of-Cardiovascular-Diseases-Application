using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Utilities;
//using Microsoft.Office.Interop.Word;
namespace Security
{
    public partial class ucTransactionToolBar : UserControl
    {
        public ucTransactionToolBar()
        {
            InitializeComponent();
            if (SystemInformation.ComputerName.ToString().Contains("MIS"))
            {
                btnUploadFile.Visible = true;
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            //string filePath;
            //if (this.Parent.GetType().Name != "Panel")
            //{
            //    filePath= GetFilePath(this.Parent.Name);
            //    if (filePath != string.Empty)
            //    {
            //        frmHelp frm = new frmHelp(filePath,this.Parent.Text);
            //        frm.Show(this.Parent);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Help File does not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    }
            //}
            //else
            //{
            //    filePath = GetFilePath(this.Parent.Parent.Name);
            //    if (filePath != string.Empty)
            //    {
            //        frmHelp frm = new frmHelp(filePath, this.Parent.Parent.Text);
            //        frm.Show(this.Parent.Parent);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Help File does not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }

            //}
        }
        public string GetFilePath(object FormName)
        {

            SqlConnection dbConn = Connection.HMSConnection;
            SqlCommand dbCom = new SqlCommand("GetFilePath", dbConn);
            dbCom.CommandType = CommandType.StoredProcedure;
            /*Input Parameters*/
            dbCom.Parameters.AddWithValue("@FormName", FormName);

            SqlParameter pFilePath = new SqlParameter();
            pFilePath.ParameterName = "@n_pFilePath";
            pFilePath.SqlDbType = SqlDbType.NVarChar;
            pFilePath.Size = 100;
            pFilePath.Direction = ParameterDirection.Output;
            dbCom.Parameters.Add(pFilePath);

            dbConn.Open();
            dbCom.ExecuteNonQuery();
            dbConn.Close();


            return pFilePath.Value.ToString() != string.Empty ? pFilePath.Value.ToString() : string.Empty;

        }
        public void HelpClick(string strFormName)
        {

            //string filePath = GetFilePath(strFormName);
            //    if (filePath != string.Empty)
            //    {
            //        frmHelp frm = new frmHelp(filePath, strFormName);
            //        frm.ShowDialog();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Help File does not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    }

        }
        private void ucTransactionToolBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                btnHelp_Click(new object(), new EventArgs());
            }
        }

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            //OpenFileDialog dlg = new OpenFileDialog();
            //// Filter by All Files
            //dlg.Filter = "All Files|*.*";
            //dlg.ShowDialog();
            //try
            //{
            //    string FileName = dlg.SafeFileName;
            //    File.Copy(dlg.FileName, @"\\wd-01\d$\ServerFolders\SoftwareHelp\" + dlg.SafeFileName,true);               

            //    if (this.Parent.GetType().Name != "Panel")
            //        UpdateHelpFile(this.Parent.GetType().Name, FileName);
            //    else
            //        UpdateHelpFile(this.Parent.Parent.Name, FileName); 


            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}


        }

        public void UpdateHelpFile(string FormName, string FileName)
        {

            //SqlConnection objConn = Connection.HMSConnection;
            //SqlCommand cmdMenuGroup = new SqlCommand("usp_UpdateHelpFile", objConn);
            //cmdMenuGroup.CommandType = CommandType.StoredProcedure;

            //cmdMenuGroup.Parameters.Add("@p_FormName", FormName);
            //cmdMenuGroup.Parameters.Add("@p_HelpFilePath", @"\\wd-01\ServerFolders\SoftwareHelp\"+FileName);


            //objConn.Open();
            //cmdMenuGroup.ExecuteNonQuery();
            //objConn.Close();

        }
    }
}
