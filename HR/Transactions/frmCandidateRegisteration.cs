using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Security;
using Utilities;
using Telerik.WinControls;
using Telerik.WinControls.UI;


namespace HRMS
{
    public partial class frmCandidateRegisteration : FormExtention
    {
        int _menuID = Utilities.UserMenu.CandidateRegister;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        Candidate candidate = new Candidate();
        CandidateDB candidateDB = new CandidateDB();
        EmploymentHistoryDetail history = new EmploymentHistoryDetail();
        QualificationsDetail qualifications = new QualificationsDetail();
       
     

        public frmCandidateRegisteration()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmCandidateRegisteration(int menuID)
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);
        }


        private void frmBinCard_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        public override MasterUserCreation GetUser()
        {
            return m_objUser;
        }

        public override SecurityManagerDB GetSecurityManagerDB()
        {
            return objSecManagerDB;
        }

           #region UCToolBar_Event

        public override bool Save_Document()
        {
            try
            {
                //if (isValidated)
                Save();
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
                return false;
            }

            return true;
        }

        public override bool UpdateRecord()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            return true;
        }
       
        private bool canUpdate()
        {
            return true;
        }

        public override void ClearControls()
        {
            cmbPositionApplied.DataSource = null;
            cmbDomicile.SelectedIndex = -1;
            txtAdNumber.Text =  String.Empty;
            txtAdId.Text = String.Empty;
            candidate = new Candidate();
            qualifications = new QualificationsDetail();
            history = new EmploymentHistoryDetail();
            txtServerTime.Text = Helper.ServerTime().ToString();
            txtID.Text = string.Empty;
            txtName.Text = string.Empty;
            txtFatherName.Text = string.Empty;
            txtContact.Text = "____-_______";
            txtCNIC.Text = "_____-_______-_";
            cmbModeSubmit.SelectedValue = 0;
            cmbCompany.SelectedValue = 0;
            cmbDegree.SelectedValue = 0;
            txtField.Text = string.Empty;
            txtGrade.Text = string.Empty;
            txtYear.Text = string.Empty;
            
            dtEmpFrom.Value = DateTime.Now;
            dtEmpto.Value = DateTime.Now;
            txtDesignation.Text = string.Empty;
            cmbUniversity.SelectedValue = 0;
           

            bUpdateMode = false;
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;
           
        }

        
        bool MappDataWithObject()
        {
            try
            {
                //Candidate Information
                candidate.Name = txtName.Text;
                candidate.FatherName = txtFatherName.Text;
                candidate.ContactNo = txtContact.Text;
                candidate.CNIC = txtCNIC.Text;
                candidate.SubmissionModeID = Convert.ToInt32(cmbModeSubmit.SelectedValue);
                candidate.DomicileLocationID = Convert.ToInt32(cmbDomicile.SelectedValue);
                candidate.PosReqID = Convert.ToInt32(cmbPositionApplied.SelectedValue.ToString());
                candidate.AdvertisementID = Convert.ToInt32(txtAdId.Text);
                //Qualification Information
                qualifications.UniversityID = Convert.ToInt32(cmbUniversity.SelectedValue);
                qualifications.DegreeID = Convert.ToInt32(cmbDegree.SelectedValue);
                qualifications.StudyField = txtField.Text;
                qualifications.PassingYear = Convert.ToInt32(txtYear.Text);
                qualifications.GradeCGPA = txtGrade.Text;
                //Employment History Information
                history.CompanyID = Convert.ToInt32(cmbCompany.SelectedValue);
                history.ServiceStart = dtEmpFrom.Value;
                history.ServiceEnd = dtEndDate.Value;
                history.Designation = txtDesignation.Text;
                
                return true;

            }
            catch (Exception ex)
            {
                ex.ToString();
                return false;
            }

        }

        public bool Save()
        {
            if (MappDataWithObject())
            {
               
                if (bUpdateMode)
                {
                    if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                            m_objUser.BranchID))
                    {
                        Update();

                        bUpdateMode = false;
                        ClearControl();
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                            m_objUser.BranchID))
                    {  
                        SaveData();
                        //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);
                       
                    }
                    else
                    {
                        return false;
                    }
                }


                ClearControls();
                return true;
            }
            else 
            { 
                Helper.CustomMessage("Required fields are Missing, Please Check", "Warning", RadMessageIcon.Error); 
            }

            return true;
        }

        private void SaveData()
        {
            try
            {
                ////////Insert statement
                int  a = candidateDB.InsertCandidate(candidate,  history, qualifications);

                Helper.SaveMessage("Candidate No "+ a );
                bUpdateMode = true;
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }

        }

        private void Update()
        {
            try
            {
                
                //positionDB.UpdatePositionRequirements(position);
                Helper.UpdateMessage("Position Requirement");

            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion
      

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbModeSubmit, 121, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbDomicile, 122, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbUniversity, 129, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbCompany, 128, m_objUser.BranchID, null, 1);

         
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            txtServerTime.Text = Helper.ServerTime().ToString();
            //cmbUniversityID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //cmbUniversityID.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
            //cmbCompanyID.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //cmbCompanyID.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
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
            if (cmbPositionApplied.SelectedIndex == -1)
            {

                cmbPositionApplied.Focus();
                errorProvider1.SetError(cmbPositionApplied, "Applied Position should not be left blank!");
                return false;
            }
            else
            {
                errorProvider1.SetError(cmbPositionApplied, "");

            }


            if (candidateDB.GetAllCandidate(name: txtName.Text, father: txtFatherName.Text, cNIC: txtCNIC.Text,posReqID: cmbPositionApplied.SelectedValue, advertisementID :txtAdId.Text ).Rows.Count > 0)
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
      

      

     



        private void txtAdID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtAdNumber.Text != string.Empty)
                {
                    Helper.TelerikFillCombo(1, cmbPositionApplied, 123, m_objUser.BranchID, txtAdId.Text, 1);
                }
            }
            catch (Exception exception)
            {

                //Helper.ErrorMessage(exception);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(84);
                objRecordSearch.ShowDialog();
                ClearControls();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    
                    txtAdNumber.Text  = objRecordSearch.ReturnColumn1;
                    txtAdId.Text = objRecordSearch.ReturnColumn;
                    dtEndDate.Value = Convert.ToDateTime(objRecordSearch.ReturnColumn2);
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void cmbUniversityID_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {
                if (cmbUniversity.SelectedIndex > -1)
                {
                    if ((int)cmbUniversity.SelectedValue <= 1)
                    {
                        Helper.TelerikFillCombo(1, cmbDegree, 127, m_objUser.BranchID, "0", 1);
                    }
                    else
                    {
                        Helper.TelerikFillCombo(1, cmbDegree, 127, m_objUser.BranchID, "1", 1);
                    }
                    
                }
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
                
            }
        }

        private void GetCandidateDetails(int id)
        {
            try
            {
                candidate = candidateDB.GetCandidate(id);
                txtAdId.Text = candidate.AdvertisementID.ToString();
                txtName.Text = candidate.Name;
                txtFatherName.Text = candidate.FatherName;
                cmbPositionApplied.SelectedValue = candidate.PosReqID;
                txtContact.Text = candidate.ContactNo;
                txtCNIC.Text = candidate.CNIC;
                cmbDomicile.SelectedValue = candidate.DomicileLocationID;
                cmbModeSubmit.SelectedValue = candidate.SubmissionModeID;

                EmploymentHistoryDetailDB historyDB = new EmploymentHistoryDetailDB();
                QualificationsDetailDB qualificationsDB = new QualificationsDetailDB();

                DataTable dtHistoryDetail = historyDB.GetAllEmploymentHistoryDetail(candidateID: candidate.CandidateID);
                DataRow rowHistory = dtHistoryDetail.Rows[0];

              
                txtDesignation.Text = rowHistory["Designation"].ToString();
                dtEmpFrom.Value = Convert.ToDateTime(rowHistory["ServiceStart"]);
                dtEmpto.Value = Convert.ToDateTime(rowHistory["ServiceEnd"]);
                cmbCompany.SelectedValue = rowHistory["companyID"];

                
                DataTable dtQualification = qualificationsDB.GetAllQualificationsDetail(candidateID: candidate.CandidateID);
                DataRow rowQualification = dtQualification.Rows[0];

                cmbUniversity.SelectedValue = rowQualification["UniversityID"];
                cmbDegree.SelectedValue =rowQualification["DegreeID"];
                txtField.Text = rowQualification["StudyField"].ToString();
                txtGrade.Text = rowQualification["GradeCGPA"].ToString();
                txtYear.Text =  rowQualification["PassingYear"].ToString();

            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(89);
                objRecordSearch.ShowDialog();
                ClearControls();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtID.Text = objRecordSearch.ReturnColumn;
                    txtAdNumber.Text = objRecordSearch.ReturnColumn1;
                    GetCandidateDetails(Convert.ToInt32(objRecordSearch.ReturnColumn));
                    
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }
    }
}
