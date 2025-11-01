using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Security;


namespace HRMS
{
    public partial class frmMasterAdvertisement : FormExtention
    {
        public static bool IsLoaded = false;
        int loginID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
        int AdvertisementID = 0;
        List<string> SearchRetrievedValues = new List<string>();
        JobAdvertisement objJobAdvertisement = new JobAdvertisement();
        JobAdvertisementDB objJobAdvertisementDB = new JobAdvertisementDB();
        PositionAgainstAdvertisement objPositionAgainstAdvertisement = new PositionAgainstAdvertisement();
        PositionAgainstAdvertisementDB objPositionAgainstAdvertisementDB = new PositionAgainstAdvertisementDB();
        public frmMasterAdvertisement()
        {
            InitializeComponent();
        }
        public frmReportViewer objReportViewer = new frmReportViewer();
        public frmMasterAdvertisement(int menuid)
        {
            InitializeComponent();
        }
        private void ClearAllFields()
        {

            objJobAdvertisement = new JobAdvertisement();
            txtID.Text = string.Empty;
            txtName.Text = string.Empty;
            dtEndDate.Value = DateTime.Now;
            dtStartDate.Value = DateTime.Now;
            txtRemarks.Text = "";
           
            //cmbDepartment.SelectedIndex = -1;
            
            btnUpdate.Enabled = false;
            btnSave.Enabled = true;
            UnSelectAll();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllFields();
        }
        private void CreateNewUser()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
               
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
        private void LoadAllUsers()
        {
            
            try
            {
               
                
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MainFieldValidator())
            {
                
                                    CreateNewUser();
                    LoadAllUsers();
                    ClearAllFields();
                }                     
            
        }


        bool MainFieldValidator()
        {


            if (dtStartDate.Value > dtEndDate.Value)
            {
                MessageBox.Show("Start Date shoud not be greater than End Date", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            ////if (txtEmpID.Text == "")
            ////{
            ////    txtEmpID.Focus();
            ////    errorProvider1.SetError(txtEmpID, "Employee ID should not be left blank!");
            ////    flag = false;
            ////}
            ////else
            ////{

            ////    errorProvider1.SetError(txtEmpID, "");

            ////}

           //////////////// Name Validator
            //if (txtName.Text == "")
            //{

            //    txtName.Focus();
            //    errorProvider1.SetError(txtName, "Name should not be left blank!");
            //    return false;
            //}
            //else
            //{
            //    errorProvider1.SetError(txtName, "");

            //}



            


          


           

            return true;
        }

        private void frmMasterUserCreation_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }


        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (MainFieldValidator())
            {
                try
                {
                    objJobAdvertisement.Description = txtName.Text;


                    objJobAdvertisement.StartDate = Convert.ToDateTime(dtStartDate.Value);
                    objJobAdvertisement.FinalDate = Convert.ToDateTime(dtEndDate.Value);
                    objJobAdvertisement.Remarks = txtRemarks.Text;
                    objJobAdvertisement.IsSICVD = false;
                    objJobAdvertisement.IsActive = true;
                    objJobAdvertisement.Terminal = SystemInformation.ComputerName;
                    objJobAdvertisement.TerminalIP = Global.GetLocalIPAddress();
                    objJobAdvertisement.CreatedBy = loginID;
                    objJobAdvertisement.UpdatedOn = Convert.ToDateTime("1900-01-01 00:00:00");
                    ////////Insert statement
                    objJobAdvertisementDB.InsertJobAdvertisement((objJobAdvertisement),dgvAdvertisement);

                    MessageBox.Show("Advertisement Added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                    ClearAllFields();
                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
            }
        }

        
        public static void FillCombo(Telerik.WinControls.UI.RadDropDownList cb, int type, int thirdParameter)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@thirdParam", thirdParameter);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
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

        private void txtD_Validated(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty)
            {
                Search();
            }
        }


        private void Search()
        {
            try
            {
                
                DataTable dtComputer = new DataTable();

                dtComputer = objJobAdvertisementDB.GetAllJobAdvertisement(id: txtID.Text,isSICVD:false);

                if (dtComputer.Rows.Count == 0)
                {

                    DialogResult dResult = MessageBox.Show("Advertisement doesn't exist!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dResult == DialogResult.OK)
                    {
                      //  ClearControl();
                        return;
                    }

                }
                else
                {

                    objJobAdvertisement = objJobAdvertisementDB.GetJobAdvertisement(Convert.ToInt16(dtComputer.Rows[0]["ID"]));
                    txtName.Text = objJobAdvertisement.Description.ToString();
                    dtEndDate.Value = objJobAdvertisement.FinalDate;
                    dtStartDate.Value = objJobAdvertisement.StartDate;
                    txtRemarks.Text = objJobAdvertisement.Remarks.ToString();
                    
                    
                    
                   
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

       
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MainFieldValidator())
            {
                try
                {


                    objJobAdvertisement.Id = Convert.ToInt32(txtID.Text);
                    objJobAdvertisement.Description = txtName.Text;

                    objJobAdvertisement.StartDate = Convert.ToDateTime(dtStartDate.Value);
                    objJobAdvertisement.FinalDate = Convert.ToDateTime(dtEndDate.Value);
                    // objCandidate.DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
                    objJobAdvertisement.Remarks = txtRemarks.Text;

                    objJobAdvertisement.IsSICVD = false;
                    objJobAdvertisement.IsActive = true;
                    objJobAdvertisement.UpdatedBy = loginID;
                    objJobAdvertisement.UpdatedTerminal = SystemInformation.ComputerName;
                    objJobAdvertisement.UpdatedTerminalIP = Global.GetLocalIPAddress();


                    ////////Insert statement
                    objJobAdvertisementDB.UpdateJobAdvertisement((objJobAdvertisement), dgvAdvertisement);
                    MessageBox.Show("Advertisement updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);




                }

                catch (Exception Ex)
                {
                    Ex.ToString();
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearAllFields();

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
           // PrintRecord();
        }

        //public  void PrintRecord()
        //{

        //    DataTable dtReports = new DataTable();

        //    if (txtID.Text == string.Empty)
        //    {
        //        dtReports = new CandidateDB().GetAllCandidate();
        //    }
        //    else
        //    {
        //        dtReports = new  CandidateDB().GetAllCandidate(id:txtID.Text);
        //    }

        //    if (dtReports.Rows.Count > 0)
        //    {

        //        objReportViewer.crystalReportViewer1.ReportSource = LoadReport("rptCandidateReport.rpt", "Candidate Report", dtReports);

        //        objReportViewer.ShowDialog();
        //    }
        //    else
        //    {


        //    }
        //}


        public  ReportDocument LoadReport(string reportName, string reportHeader, DataTable dtRadAppt)
        {
            // DataTable dtRadAppt = new DataTable();
            //this.reportTitle = reportTitle;
            System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
            ReportDocument rdc_do = new ReportDocument();
            string time = DateTime.Now.ToShortTimeString();

            rdc_do = new ReportDocument();
            //  rdc_do.Load(@"C:\NewReportCache\V101\" + reportName);
            try
            {
                //// rdc_do.Load(System.Configuration.ConfigurationSettings.AppSettings["ReportPath"].ToString() + "\\" + reportName);
                rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + reportName);
                rdc_do.DataDefinition.FormulaFields["Time"].Text = "\"" + DateTime.Now.ToString("D", ci) + " " + time + "\"";

                ////////rdc_do.DataDefinition.FormulaFields["ReportHeader"].Text = "'" + reportHeader + "'";



                rdc_do.SetDataSource(dtRadAppt);

                return rdc_do;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }


        }

        private void txtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }


        private void UnSelectAll() 
        {
            foreach (Telerik.WinControls.UI.GridViewRowInfo row in dgvAdvertisement.Rows)
            {

                

                        row.Cells["dgvSelect"].Value = false;
                

            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UnSelectAll();
            SqlConnection conn = Connection.FACEIDConnectionString;
            frmHelperSearch search = new frmHelperSearch("Adding Advertisement", "SELECT ID, [Description], StartDate, FinalDate, Remarks FROM  tblJobAdvertisement Where IsSICVD=0 ", conn);
            search.ShowDialog();
            if (search.searchValues != null)
            {
                if (search.searchValues.Count > 0)
                {
                    SearchRetrievedValues.Clear();
                    SearchRetrievedValues = search.searchValues;
                    AdvertisementID = Convert.ToInt32(SearchRetrievedValues[0]);
                    objJobAdvertisement = objJobAdvertisementDB.GetJobAdvertisement(AdvertisementID);
                    DataTable dtdetail = new DataTable();
                    dtdetail = objPositionAgainstAdvertisementDB.GetAllPositionAgainstAdvertisement(advertisementID: AdvertisementID);


                    foreach (Telerik.WinControls.UI.GridViewRowInfo row in dgvAdvertisement.Rows)
                    {

                        foreach (DataRow dr in dtdetail.Rows)
                        {
                            if (dr["ApplyPositionID"].ToString() == row.Cells["dgvID"].Value.ToString())
                            {

                                row.Cells["dgvSelect"].Value = true;
                            }
                        }

                    }
                    btnUpdate.Enabled = true;
                    btnSave.Enabled = false;
                    txtID.Text = AdvertisementID.ToString();
                    txtName.Text = objJobAdvertisement.Description;
                 
                    txtRemarks.Text = objJobAdvertisement.Remarks;
                    dtStartDate.Value = objJobAdvertisement.StartDate;
                    dtEndDate.Value = objJobAdvertisement.FinalDate;
                    //cmbDepartment.SelectedValue = objCandidate.DepartmentID;


                }

            }

            search.Dispose();

           

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmMasterAdvertisement_Load(object sender, EventArgs e)
        {
            dtStartDate.Value = DateTime.Now;
            dtEndDate.Value = DateTime.Now;
            IsLoaded = true;
            DataTable dt = new CandidateDB().GetAllPositionApply();
            dgvAdvertisement.DataSource = dt;
            // GetAllRecord();
        }
    }
}
