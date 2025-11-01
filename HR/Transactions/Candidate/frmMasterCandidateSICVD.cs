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
    public partial class frmMasterCandidateSICVD : FormExtention
    {
        public static bool IsLoaded = false;
        int loginID = Convert.ToInt32(Global.dtUserLoginInfo.Rows[0]["userid"]);
        int candidateID = 0;
        List<string> SearchRetrievedValues = new List<string>();
        Candidate objCandidate = new Candidate();
        CandidateDB objCandidateDB = new CandidateDB();
        JobAdvertisement objJobAdvertisement = new JobAdvertisement();
        JobAdvertisementDB objJobAdvertisementDB = new JobAdvertisementDB();
        PositionAgainstAdvertisement objPositionAgainstAdvertisement = new PositionAgainstAdvertisement();
        PositionAgainstAdvertisementDB objPositionAgainstAdvertisementDB = new PositionAgainstAdvertisementDB();
        int AdvertisementID = 0;
        public frmMasterCandidateSICVD()
        {
            InitializeComponent();
        }
        public frmReportViewer objReportViewer = new frmReportViewer();
        public frmMasterCandidateSICVD(int menuid)
        {
            InitializeComponent();
        }
        private void ClearAllFields()
        {
            cmbJobApplied.SelectedIndex = -1;
            cmbDomicile.SelectedIndex = -1;
            objCandidate = new Candidate();
            txtID.Text = string.Empty;
            txtName.Text = string.Empty;
            txtFatherName.Text = string.Empty;
            txtContact.Text = "____-_______";
            txtCNIC.Text = "_____-_______-_";
            txtRemarks.Text = "";
            cmbModeSubmit.SelectedIndex = -1;
            //cmbDepartment.SelectedIndex = -1;
            cmbJobApplied.SelectedIndex = -1;
            btnUpdate.Enabled = false;
            btnSave.Enabled = true;
           // dtStartDate.Value = DateTime.Now;
            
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
            if (txtName.Text == "")
            {

                txtName.Focus();
                errorProvider1.SetError(txtName, "Name should not be left blank!");
                return false;
            }
            else
            {
                errorProvider1.SetError(txtName, "");

            }



            //////////////// Father Name Validator
            if (txtFatherName.Text == "")
            {

                txtFatherName.Focus();
                errorProvider1.SetError(txtName, "Father Name should not be left blank!");
                return false;
            }
            else
            {
                errorProvider1.SetError(txtFatherName, "");

            }



            //////////////// Father Name Validator
            if (cmbJobApplied.SelectedIndex == -1)
            {

                cmbJobApplied.Focus();
                errorProvider1.SetError(cmbJobApplied, "Applied Position should not be left blank!");
                return false;
            }
            else
            {
                errorProvider1.SetError(cmbJobApplied, "");

            }


            if (objCandidateDB.GetAllCandidate(name: txtName.Text, fatherName: txtFatherName.Text, cNIC: txtCNIC.Text,designationID: cmbJobApplied.SelectedValue,AdvertisementID:txtAdId.Text,IsSICVD:true ).Rows.Count > 0)
            {
               
                MessageBox.Show("Candidate already apply for this Position ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return false;
            }


            DateTime LimitDateTime = dtEndDate.Value.AddDays(Convert.ToInt32(txtLockLimit.Text)).Date;
            if (LimitDateTime >= Convert.ToDateTime(txtServerTime.Text).Date)
            {
                return true;
            }
            else
            {
                MessageBox.Show("Candidate can not enter after Ad last date of submission ! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            return true;
        }
        private void frmMasterUserCreation_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            FillCombo(cmbModeSubmit, 25, 0);
            FillCombo(cmbJobApplied, 24,0);
            FillCombo(cmbDomicile, 29, 0);
            ////cmbJobApplied.SelectedIndex = -1;
            cmbModeSubmit.SelectedIndex = -1;
            // GetAllRecord();
            pnlCandidate.Enabled = false;
            cmbJobApplied_SelectedIndexChanged(null,null);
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
                    objCandidate.Name = txtName.Text;
                    objCandidate.FatherName = txtFatherName.Text;
                    objCandidate.ContactNo = txtContact.Text;
                    objCandidate.CNIC = txtCNIC.Text;
                    objCandidate.SubmissionMode = Convert.ToInt32(cmbModeSubmit.SelectedValue);
                    objCandidate.DomicileID = Convert.ToInt32(cmbDomicile.SelectedValue);
                    objCandidate.ApplyingAgainstAdOn = Convert.ToDateTime(dtStartDate.Value);
                    objCandidate.DesignationID = Convert.ToInt32(cmbJobApplied.SelectedValue.ToString());
                    objCandidate.Remarks = txtRemarks.Text;
                    objCandidate.AdvertisementID = Convert.ToInt32(txtAdId.Text);
                    objCandidate.IsActive = true;
                    objCandidate.IsSICVD = true;
                    objCandidate.Terminal = SystemInformation.ComputerName;
                    objCandidate.TerminalIP = Global.GetLocalIPAddress();
                    objCandidate.CreatedBy = loginID;

                    ////////Insert statement
                    int  a = objCandidateDB.InsertCandidateII((objCandidate));

                    MessageBox.Show("Candidate No "+ a + " Added successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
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

                dtComputer = objCandidateDB.GetAllCandidate(id: txtID.Text,IsSICVD:true);

                if (dtComputer.Rows.Count == 0)
                {

                    DialogResult dResult = MessageBox.Show("Candidate doesn't exist!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dResult == DialogResult.OK)
                    {
                      //  ClearControl();
                        return;
                    }

                }
                else
                {

                    objCandidate = objCandidateDB.GetCandidate(Convert.ToInt16(dtComputer.Rows[0]["ID"]));
                    txtName.Text = objCandidate.Name.ToString();
                    txtFatherName.Text = objCandidate.FatherName.ToString();
                    txtRemarks.Text = objCandidate.Remarks.ToString();
                    cmbDomicile.SelectedValue = objCandidate.DomicileID;
                    txtContact.Text = objCandidate.ContactNo.ToString();
                    txtCNIC.Text = objCandidate.CNIC.ToString();
                    cmbJobApplied.SelectedValue = objCandidate.DesignationID;
                    
                   
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

       
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if (Convert.ToBoolean(Global.dtUserLoginInfo.Rows[0]["IsRecordUpdationAllow"]))
                {
                   
                        objCandidate.Id = Convert.ToInt32(txtID.Text);
                        objCandidate.Name = txtName.Text;
                        objCandidate.FatherName = txtFatherName.Text;
                        objCandidate.ContactNo = txtContact.Text;
                        objCandidate.CNIC = txtCNIC.Text;
                        objCandidate.SubmissionMode = Convert.ToInt32(cmbModeSubmit.SelectedValue);
                        objCandidate.ApplyingAgainstAdOn = Convert.ToDateTime(dtStartDate.Value);
                        objCandidate.DesignationID = Convert.ToInt32(cmbJobApplied.SelectedValue);
                        objCandidate.DomicileID = Convert.ToInt32(cmbDomicile.SelectedValue);
                    // objCandidate.DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
                        objCandidate.Remarks = txtRemarks.Text;
                        objCandidate.AdvertisementID = Convert.ToInt32(txtAdId.Text);

                        objCandidate.IsActive = true;
                        objCandidate.IsSICVD = true;
                        objCandidate.UpdatedBy = loginID;
                        objCandidate.UpdatedTerminal = SystemInformation.ComputerName;
                        objCandidate.UpdatedTerminalIP = Global.GetLocalIPAddress();


                        ////////Insert statement
                        objCandidateDB.UpdateCandidate((objCandidate));
                        MessageBox.Show("Candidate updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
                else
                {
                    objCandidate.Id = Convert.ToInt32(txtID.Text);
                    objCandidate.Remarks = txtRemarks.Text;
                    objCandidate.UpdatedBy = loginID;
                    objCandidate.UpdatedTerminal = SystemInformation.ComputerName;
                    objCandidate.UpdatedTerminalIP = Global.GetLocalIPAddress();
                    objCandidateDB.UpdateCandidate((objCandidate));
                    MessageBox.Show("Remarks updated successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

               
            }

            catch (Exception Ex)
            {
                Ex.ToString();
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

   
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            frmHelperSearch search = new frmHelperSearch("Applying Candidates", "SELECT Tc.Id,Tc.Id AS SubmissionID,Name,ContactNo,CNIC,cv.SubmissionMode,  Position FROM tblCandidate TC join tblMasterPositionApplied MPA on Mpa.Id=TC.DesignationID join tblCVSubmissionModes CV on Tc.SubmissionMode=Cv.id Where TC.IsSICVD=1 order by Tc.id desc", conn);
            search.ShowDialog();
            if (search.searchValues != null)
            {
                if (search.searchValues.Count > 0)
                {
                    SearchRetrievedValues.Clear();
                    SearchRetrievedValues = search.searchValues;
                    candidateID = Convert.ToInt32(SearchRetrievedValues[0]);
                    FillCombo(cmbJobApplied, 24, 0);
                    objCandidate = objCandidateDB.GetCandidate(candidateID);

                   btnUpdate.Enabled = true;
                    btnSave.Enabled = false;
                    txtID.Text = candidateID.ToString();
                    txtName.Text = objCandidate.Name;
                    txtFatherName.Text = objCandidate.FatherName;
                    txtContact.Text = objCandidate.ContactNo;
                    txtCNIC.Text = objCandidate.CNIC;
                    cmbDomicile.SelectedValue = objCandidate.DomicileID;
                    txtRemarks.Text = objCandidate.Remarks;
                    dtStartDate.Value = objCandidate.ApplyingAgainstAdOn;
                    //cmbDepartment.SelectedValue = objCandidate.DepartmentID;
                    cmbJobApplied.SelectedValue = objCandidate.DesignationID;
                    cmbModeSubmit.SelectedValue = objCandidate.SubmissionMode;
                    
                }

            }

            search.Dispose();

           

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            frmHelperSearch search = new frmHelperSearch("Adding Advertisement", "SELECT ID, [Description], StartDate, FinalDate, Remarks FROM  tblJobAdvertisement Where IsSICVD=1 ", conn);
            search.ShowDialog();
            if (search.searchValues != null)
            {
                if (search.searchValues.Count > 0)
                {
                    SearchRetrievedValues.Clear();
                    SearchRetrievedValues = search.searchValues;
                    AdvertisementID = Convert.ToInt32(SearchRetrievedValues[0]);
                    txtAdId.Text = AdvertisementID.ToString();
                    objJobAdvertisement = objJobAdvertisementDB.GetJobAdvertisement(AdvertisementID);
                    DataTable dtdetail = new DataTable();
                    dtdetail = objPositionAgainstAdvertisementDB.GetAllPositionAgainstAdvertisement(advertisementID: AdvertisementID);


                    txtLockLimit.Text = objJobAdvertisement.PostingLockLimit.ToString();
                    dtStartDate.Value = objJobAdvertisement.StartDate;
                    dtEndDate.Value = objJobAdvertisement.FinalDate;
                    txtServerTime.Text = dtdetail.Rows[0]["ServerDate"].ToString();
                    cmbJobApplied.DataSource = dtdetail;
                    cmbJobApplied.DisplayMember = "Position";
                    cmbJobApplied.ValueMember = "ApplyPositionID";
                    //cmbDepartment.SelectedValue = objCandidate.DepartmentID;


                }

            }

            pnlCandidate.Enabled = true;
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            DateTime LimitDateTime = dtEndDate.Value.AddDays(Convert.ToInt32(txtLockLimit.Text)).Date;
            if ( LimitDateTime  >= Convert.ToDateTime(txtServerTime.Text).Date)
            {
                MessageBox.Show("Valid Date");
            }
            else 
            {
                MessageBox.Show("In Valid Date");
            }

        }

        private void btnClearAd_Click(object sender, EventArgs e)
        {
            txtAdId.Text = string.Empty;
            dtEndDate.Value = DateTime.Now;
            pnlCandidate.Enabled = false;
            ClearAllFields();
        }

        private void cmbJobApplied_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

        }

        private void radButton1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(cmbJobApplied.SelectedValue.ToString());

            MessageBox.Show(cmbDomicile.SelectedValue.ToString());
        }
    }
}
