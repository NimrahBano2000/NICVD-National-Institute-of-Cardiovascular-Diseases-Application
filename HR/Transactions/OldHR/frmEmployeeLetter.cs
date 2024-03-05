using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using Telerik.WinControls.UI;

using System.Text;
//using Org.BouncyCastle.Asn1.Ocsp;

namespace HRMS.MasterSetup
{
    public partial class frmEmployeeLetter : MetroFramework.Forms.MetroForm
    {
        public static bool IsLoaded = false;
        private int employeeID;
        string filename;
        SqlConnection conn = Connection.FACEIDConnectionString;
        public frmEmployeeLetter()
        {
            InitializeComponent();
        }
        public frmEmployeeLetter(int menuID)
        {
            InitializeComponent();
        }

        private void frmEmployeeLetter_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
        }


        private void frmEmployeeLetter_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
        public static void FillCombo(RadDropDownList cb, int type)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);
                cb.DataSource = dt;
                cb.ValueMember = "Value";
                cb.DisplayMember = "Key";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmEmployeeLetter_Load_1(object sender, EventArgs e)
        {
            FillCombo(cbLetter, 19);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog() { ValidateNames = true, Multiselect = false, Filter = "Word and PDFs|*.doc;*.docx;*.pdf" })
            {
                dlg.ShowDialog();
                filename = dlg.FileName;
                
            }
        } 

        private void radTextBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        public void GetEmployeeInfo()
        {
            try
            {
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("usp_GetDepartmentForEmpTransfer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@empID", employeeID);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lblDept.Text = reader["DepartmentName"].ToString();
                        lblDesignation.Text = reader["Designation"].ToString();
                        lblEmpName.Text = reader["EmployeeName"].ToString();
                    }
                    
                    conn.Close();

                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public void LoadIssuedLetters()
        {
            try
            {
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("usp_LoadHREmpIssuedLetters", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", employeeID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                dgvLetters.AutoGenerateColumns = false;
                dgvLetters.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtEmpID_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmpID.Text == "")
                {
                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();
                    btnSave.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    employeeID = Convert.ToInt32(txtEmpID.Text);
                    GetEmployeeInfo();
                    LoadIssuedLetters();
                    lblEmpName.Visible = true;
                    lblDept.Visible = true;
                    lblDesignation.Visible = true;
                }
            }
        }
        public void SaveLetterToDB(string file)
        {
            conn.Open();
            FileStream fs = File.OpenRead(file);
            byte[] contents = new byte[fs.Length];
            fs.Read(contents,0, (int)fs.Length);
            fs.Close();

            using (var cmd = new SqlCommand("usp_SaveEmployeeLettersIssued", conn))
            {
                
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_nEmpID", employeeID);
                cmd.Parameters.AddWithValue("@p_nLetterID", cbLetter.SelectedValue);
                cmd.Parameters.AddWithValue("@p_byLetterData", contents);
                cmd.Parameters.AddWithValue("@nameOfFile", Path.GetFileName(file));
                cmd.Parameters.AddWithValue("@p_letterRef", txtLetterRef.Text);
                cmd.Parameters.AddWithValue("@p_strExtension", Path.GetExtension(file));
                //Audit Params
                cmd.Parameters.AddWithValue("@p_nCreatedBy", 1);
                cmd.Parameters.AddWithValue("@p_strInsertedTerminal", 1);
                cmd.Parameters.AddWithValue("@p_strInsertedTerminalIP", 1);

                cmd.ExecuteNonQuery();
                conn.Close();
            }
            
        }
        public void GetLetterFromDB(int id, string filepath)
        {
            try
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("select LetterData from tblHRLetterIssued where id=" + id, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.Default))
                    {
                        if (reader.Read())
                        {
                            byte[] fileData = (byte[])reader.GetValue(0);
                            using (FileStream fs = new FileStream(filepath, FileMode.Create, FileAccess.ReadWrite))
                            {
                                using (BinaryWriter bw = new BinaryWriter(fs))
                                {
                                    bw.Write(fileData);
                                    bw.Close();
                                }
                            }
                        }
                        reader.Close();
                    }
                }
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (filename != "" && filename !=null)
            {
                SaveLetterToDB(filename);
                myMessageBox msg = new myMessageBox("\nEmployee Letter Saved", true);
                msg.ShowDialog();
                msg.Dispose();
                LoadIssuedLetters();
                
            }
            else
            {
                MessageBox.Show("No Document was attached");
            }
        }

       

        private void dgvLetters_CommandCellClick(object sender, GridViewCellEventArgs e)
        {
            if (dgvLetters.Columns[e.ColumnIndex].Name == "openletter")
            {
               
                int letterid = Convert.ToInt32(dgvLetters.Rows[e.RowIndex].Cells[0].Value);
                string folderBase = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string letterpath = folderBase + "\\" + dgvLetters.Rows[e.RowIndex].Cells[3].Value.ToString();
                string extension = dgvLetters.Rows[e.RowIndex].Cells[5].Value.ToString();
                GetLetterFromDB(letterid, letterpath);
                frmDocumentViewer viewer = new frmDocumentViewer(letterpath, extension);
                viewer.ShowDialog();
                viewer.Dispose();

            }
        }




    }
}
