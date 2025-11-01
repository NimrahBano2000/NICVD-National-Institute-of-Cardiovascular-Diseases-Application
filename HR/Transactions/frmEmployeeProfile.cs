using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Security;
using Utilities;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using System.Collections.Generic;

namespace HRMS
{
    public partial class frmEmployeeProfile : FormExtention
    {
        string missingMessage = String.Empty;
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        bool qualificationUpdate = false;
        bool employementUpdate = false;
        bool beneficiaryUpdate = false;
        bool dependantUpdate = false;
        Candidate candidate = new Candidate();
        CandidateDB candidateDB = new CandidateDB();
        Employee employee = new Employee();
        EmployeeContactInfo empContact = new EmployeeContactInfo();
        EmployeeContactInfoDB empContactDB = new EmployeeContactInfoDB();
        EmployeeBankInfo empBank = new EmployeeBankInfo();
        EmployeeBankInfoDB empBankDB = new EmployeeBankInfoDB();
        EmployeeDB employeeDB = new EmployeeDB();
        QualificationsDetailDB qualificationsDB = new QualificationsDetailDB();
        EmploymentHistoryDetailDB employmentHistoryDB = new EmploymentHistoryDetailDB();
        EmployeeBeneficiariesDB beneficiariesDB = new EmployeeBeneficiariesDB();
        EmployeeDependentsDB dependentsDb = new EmployeeDependentsDB();
        int qualificationID, empHistoryID, beneficiaryID, dependantID = 0;
        List<int> orgList = new List<int>();

        public frmEmployeeProfile()
        {
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmEmployeeProfile(int menuID)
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
            txtEmployeeID.Text = string.Empty;
            txtCandidateID.Text = string.Empty;
            ClearPersonalInformation();
            ClearEmploymentStatus();
            radQualifications.Enabled = false;
            pgEmployeeHistory.Enabled = false;
            pgBeneficiary.Enabled = false;
            pgDependant.Enabled = false;
            qualificationID = empHistoryID = beneficiaryID = dependantID = 0;
            dgvEmploymentHistory.DataSource = null;
            dgvQualification.DataSource = null;
            dgvBenificiary.DataSource = null;
            dgvDependant.DataSource = null;

            dtContractEnd.Value = DateTime.Now; 
            dtContractStart.Value = DateTime.Now;

            dgvUpdateTrack.DataSource = null;

            bUpdateMode = false;
            txtEmployeeID.Enabled = true;


            ClearControl();
            PageEmpProfile.SelectedPage = pgPersonal;

            //cmbPermanentCountry.SelectedValue = 131;
            //cmbPresentCountry.SelectedValue = 131;
            //cmbNationality.SelectedValue = 156;
            //cmbPresentCity.SelectedValue = 60;
            //cmbPermanentCity.SelectedValue = 60;
            //cmbDomicileCity.SelectedValue = 60;


            GetNewEmployeeID();
        }

        private void ClearControl()
        {
            picEmployee.Image = null;

            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;

            btnClearHistory_Click(null, null);
            btnClearDependant_Click(null, null);
            btnClearBeneficiary_Click(null, null);
            btnClearQualification_Click(null, null);


        }

        private void GetNewEmployeeID()
        {
            txtEmployeeID.Text = "0";
            if (cmbOrganization.SelectedIndex < 0)
                return;

            try
            {
                var orgId = Convert.ToInt32(cmbOrganization.SelectedValue.ToString());
                var id = employeeDB.GetEmployeeNewID(orgId);

                txtEmployeeID.Text = id.ToString();
            }
            catch (Exception ex)
            {
                Helper.CustomMessage(ex.Message, "Error", RadMessageIcon.Error);
            }
        }


        bool MappDataWithObject()
        {
            try
            {
                //Mapping Personal Information

                missingMessage = string.Empty;
                employee.EmployeeName = txtEmployeeName.Text;
                employee.FatherOrHusbandName = txtGuardianName.Text;
                employee.EmpCNIC = txtCNIC.Text;
                if (!string.IsNullOrWhiteSpace(txtCNIC.Text))
                {
                    employee.CNICIssueDate = dtIssue.Value;
                    employee.CNICExpiryDate = dtExpiry.Value;
                }
                if (m_objUser.CostCenterID == 126)
                {
                    employee.IsPG = true;
                }
                else employee.IsPG = false;

                empContact.PrimaryContact = txtPrimaryContact.Text;
                if (cmbDomicileCity.SelectedIndex >= 0)
                    empContact.DomicileCityId = (int)cmbDomicileCity.SelectedValue;


                employee.TitleID = Convert.ToInt16(cmbTitle.SelectedValue);
                employee.RelatioshipId = Convert.ToInt16(cmbRelation.SelectedValue);
                employee.FatherOrHusbandName = txtGuardianName.Text;
                employee.FatherOrHusbandCNIC = txtGuardianCNIC.Text;
                employee.GenderId = Convert.ToInt16(cmbGender.SelectedValue);
                if (employee.DoBirth.HasValue)
                    employee.DoBirth = dtDateofBirth.Value;
                else
                    employee.DoBirth = null;
                employee.PlaceOBirth = txtPlaceOfBirth.Text;
                employee.MaritalStatus = Convert.ToInt16(cmbMaritalStatus.SelectedValue);
                employee.NationalityID = Convert.ToInt16(cmbNationality.SelectedValue);
                employee.ReligionID = Convert.ToInt16(cmbReligion.SelectedValue);
                employee.IsDualNational = chkIsDualNational.Checked;

                if (employee.IsDualNational)
                {
                    employee.DualNationalityID = Convert.ToInt16(cmbDualNational.SelectedValue);
                }


                empContact.DomicileProvinceId = Convert.ToInt16(cmbDomicileProvince.SelectedValue);
                empContact.DomicileCityId = Convert.ToInt32(cmbDomicileCity.SelectedValue);
                empContact.SecondaryContact = txtSecondaryContact.Text;
                employee.BloodID = Convert.ToInt16(cmbBloodGroup.SelectedValue);
                empContact.PresentAddress = txtPresentAddress.Text;
                empContact.PresentProvinceID = Convert.ToInt16(cmbPresentProvince.SelectedValue);
                empContact.PresentCityID = Convert.ToInt32(cmbPresentCity.SelectedValue);
                empContact.PresentCountryID = Convert.ToInt32(cmbPresentCountry.SelectedValue);
                empContact.PermanentAddress = txtPermanentAddress.Text;
                empContact.PermanentProvinceID = Convert.ToInt16(cmbPermanentProvince.SelectedValue);
                empContact.PermanentCityID = Convert.ToInt32(cmbPermanentCity.SelectedValue);
                empContact.PermanentCountryID = Convert.ToInt32(cmbPermanentCountry.SelectedValue);

                empContact.EmergencyContact = txtEmergencyContact.Text;
                empContact.EmergencyContactName = txtEmergencyContactName.Text;
                empContact.EmergencyContactRelation = txtEmergencyContactRelation.Text;

                //Mapping Employment Information
                if (cmbDepartment.SelectedValue.ToString() == "0")
                {
                    missingMessage = "Department not Selected";
                    return false;
                }
                employee.DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
                if (cmbSubDepartment.SelectedIndex >= 0)
                    employee.SubDepartmentID = Convert.ToInt32(cmbSubDepartment.SelectedValue);
                if (cmbDesignation.SelectedValue.ToString() == "0")
                {
                    missingMessage = "Designation not Selected";
                    return false;
                }
                employee.DesignationID = Convert.ToInt32(cmbDesignation.SelectedValue);
                if (cmbEmpType.SelectedValue.ToString() == "0")
                {
                    missingMessage = "Type of Employment not Selected";
                    return false;
                }
                employee.EmployementTypeID = Convert.ToInt32(cmbEmpType.SelectedValue);
                if (cmbGrade.SelectedIndex < 0)
                {
                    missingMessage = "BPS Grade not Selected";
                    return false;
                }
                employee.GradeID = Convert.ToInt16(cmbGrade.SelectedValue);
                if (lblManagerID.Text != String.Empty)
                {
                    employee.ManagerID = Convert.ToInt32(lblManagerID.Text);
                }
                else
                {
                    employee.ManagerID = 0;
                }

                employee.LocationID = Convert.ToInt32(cmbLocation.SelectedValue);
                employee.DateOfJoining = dtDateofJoin.Value;
                employee.ProbationPeriodID = Convert.ToInt32(cmbProbationPeriod.SelectedValue);
                employee.DateofConfirmation = Convert.ToDateTime(dtConfirmationDate.Value);

                empContact.Email = txtEmail.Text;
                employee.StatusID = Convert.ToInt32(cmbEmpStatus.SelectedValue);
                employee.Statusdate = Convert.ToDateTime(dtEmpStatusTime.Value);

                employee.PmdcNo = txtPmdcno.Text;
                if ((int)cmbEmpType.SelectedValue == 3) //Contract
                {
                    employee.ContractStartDate = dtContractStart.Value;
                    employee.ContractEndDate = dtContractEnd.Value;
                }
                else
                {
                    employee.ContractStartDate = null;
                    employee.ContractEndDate = null;
                }

                //MappingType Banking Information
                empBank.BankName = txtBankName.Text;
                empBank.BranchName = txtBranchName.Text;
                empBank.BranchCode = txtBranchCode.Text;
                empBank.AccountTitle = txtBankAccountTitle.Text;
                empBank.AccountNumber = txtAccountNumber.Text;


                if (cmbOrganization.SelectedIndex >= 0)
                    employee.OrganizationID = Convert.ToUInt16(cmbOrganization.SelectedValue.ToString());


                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }

        }

        private bool NullFieldsTested()
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text) || string.IsNullOrWhiteSpace(txtGuardianName.Text)
                || txtCNIC.Text == string.Empty || txtCNIC.MaskCompleted == false
                || txtPrimaryContact.MaskCompleted == false //|| txtEmergencyContact.MaskCompleted == false
                || string.IsNullOrWhiteSpace(txtPermanentAddress.Text) || string.IsNullOrWhiteSpace(txtPresentAddress.Text)
                || cmbOrganization.SelectedIndex < 0 || cmbTitle.SelectedIndex < 0 || cmbRelation.SelectedIndex < 0
                || cmbReligion.SelectedIndex < 0 || cmbMaritalStatus.SelectedIndex < 0 || cmbDomicileProvince.SelectedIndex < 0
                //|| cmbDomicileCity.SelectedIndex < 0 || cmbPermanentCity.SelectedIndex < 0 || cmbPresentCity.SelectedIndex < 0
                || cmbLocation.SelectedIndex < 0 || cmbDesignation.SelectedIndex < 0 || cmbDepartment.SelectedIndex < 0
                || cmbEmpType.SelectedIndex < 0 || cmbEmpStatus.SelectedIndex < 0
                )
            {
                return false;
            }
            return true;
        }

        public bool Save()
        {
            if(string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                Helper.CustomMessage("Employee ID is required", "Warning", RadMessageIcon.Error);
                return false;
            }

            if (txtEmployeeID.Text.All(char.IsDigit) == false)
            {
                Helper.CustomMessage("Invalid Employee ID, please eneter numbers only", "Warning", RadMessageIcon.Error);
                return false;
            }

            if (NullFieldsTested() == false)
            {
                Helper.CustomMessage("Required fields are Missing, Please Check", "Warning", RadMessageIcon.Error);
                return false;
            }

            //if (!string.IsNullOrWhiteSpace(txtCNIC.Text))
            //{
            //    if (string.IsNullOrWhiteSpace(dtExpiry.Text) || string.IsNullOrWhiteSpace(dtExpiry.Text))
            //    {
            //        Helper.CustomMessage("CNIC Issue and Expiry Dates are required", "Warning", RadMessageIcon.Error);
            //        return false;
            //    }

            //}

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
                        var duplicates = employeeDB.GetAllEmployee(employeeID: Convert.ToInt32(txtEmployeeID.Text));
                        if (duplicates.Rows.Count > 0)
                        {
                            Helper.CustomMessage("Employee ID already exist", "Duplicate Employee ID", RadMessageIcon.Error);
                            return false;
                        }
                        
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

            Helper.CustomMessage($"{missingMessage}, Please Check", "Warning", RadMessageIcon.Error);
            return false;


        }

        private void SaveData()
        {
            //Insert statement
            try
            {
                employee.EmployeeID = Convert.ToInt32(txtEmployeeID.Text);
                employee.EmployeeID = employeeDB.InsertEmployee(employee, empContact, empBank);
                Helper.SaveMessage("Employee");
                bUpdateMode = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        private void Update()
        {
            try
            {
                employeeDB.UpdateEmployee(employee);
                new EmployeeContactInfoDB().UpdateEmployeeContactInfo(empContact);
                new EmployeeBankInfoDB().UpdateEmpBankAccountInformation(empBank);

                Helper.UpdateMessage("Employee");

            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion


        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbTitle, 131, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbRelation, 132, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbGender, 133, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbMaritalStatus, 134, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbNationality, 135, m_objUser.BranchID, null, 1);

            Helper.TelerikFillCombo(1, cmbReligion, 136, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbDomicileProvince, 137, m_objUser.BranchID, "131", 1);
            //cmbDomicileProvince.SelectedValue = 4;
            //cmbDomicileCity.SelectedValue = 60;
            //Helper.TelerikFillCombo(1, cmbPresentProvince, 137, m_objUser.BranchID, null, 1);
            //Helper.TelerikFillCombo(1, cmbPermanentCity, 138, m_objUser.BranchID, null, 1);
            //Helper.TelerikFillCombo(1, cmbPresentCity, 138, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbBloodGroup, 139, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbPermanentCountry, 140, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbPresentCountry, 140, m_objUser.BranchID, null, 1);
            //cmbPresentCity.SelectedValue = 60;
            //cmbPermanentCity.SelectedValue = 60;
            //EmployeeStatus DropDowns
            Helper.TelerikFillCombo(1, cmbDepartment, 6, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbSubDepartment, 316, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbEmpType, 115, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbGrade, 111, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbLocation, 19, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbEmpStatus, 144, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbProbationPeriod, 145, m_objUser.BranchID);
            //Helper.FillCombo(1, cmbOrganization, 18, m_objUser.BranchID);
            //cmbOrganization.SelectedValue = m_objUser.
            Helper.TelerikFillCombo(1, cmbUniversityID, 129, m_objUser.BranchID, null, 1);
            //Employment
            Helper.TelerikFillCombo(1, cmbCompany, 128, m_objUser.BranchID, null, 1);
            //Qualification
            Helper.TelerikFillCombo(1, cmbQualification, 127, m_objUser.BranchID, null, 1);


        }

        private void GetUserOrganizations()
        {
            orgList = employeeDB.GetEmployeeOrganizations(m_objUser.EmployeeId, cmbOrganization);

            if (orgList.Count >= 1)
                cmbOrganization.SelectedValue = orgList.FirstOrDefault();

            if (orgList.Count > 1)
                cmbOrganization.Enabled = true;
            else
                cmbOrganization.Enabled = false;
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            GetUserOrganizations();
            ClearControls();
        }

        private void chkIsDualNational_ToggleStateChanged(object sender, StateChangedEventArgs args)
        {
            try
            {

                if (chkIsDualNational.Checked)
                {
                    //cmbNationality.SelectedValue = 156;
                    lblDualNational.Visible = true;
                    cmbDualNational.Visible = true;
                    Helper.TelerikFillCombo(1, cmbDualNational, 135, m_objUser.BranchID, null, 1);
                }
                else
                {
                    lblDualNational.Visible = false;
                    cmbDualNational.Visible = false;

                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private void cmbDomicileProvince_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {
                if (cmbDomicileProvince.SelectedValue != null)
                {
                    if (cmbDomicileProvince.SelectedValue.GetType().Name == "Int16")
                    {
                        Helper.TelerikFillCombo(1, cmbDomicileCity, 138, m_objUser.BranchID, cmbDomicileProvince.SelectedValue.ToString(), 1);
                    }
                }
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }

        private void cmbPresentCountry_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbPresentCountry.SelectedValue != null)
            {
                if (cmbPresentCountry.SelectedValue.Equals(131))
                {
                    Helper.TelerikFillCombo(1, cmbPresentProvince, 137, m_objUser.BranchID, cmbPresentCountry.SelectedValue.ToString(), 1);
                    cmbPresentProvince.SelectedValue = 4;

                }

            }
        }

        private void cmbPermanentCountry_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbPermanentCountry.SelectedValue != null)
            {
                if (cmbPermanentCountry.SelectedValue.Equals(131))
                {
                    Helper.TelerikFillCombo(1, cmbPermanentProvince, 137, m_objUser.BranchID, cmbPermanentCountry.SelectedValue.ToString(), 1);
                    cmbPermanentProvince.SelectedValue = 4;

                }

            }
        }

        private void cmbPresentProvince_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbPresentProvince.SelectedValue != null)
            {
                Helper.TelerikFillCombo(1, cmbPresentCity, 138, m_objUser.BranchID, cmbPresentProvince.SelectedValue.ToString(), 1);

            }
        }

        private void cmbPermanentProvince_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbPermanentProvince.SelectedValue != null)
            {
                Helper.TelerikFillCombo(1, cmbPermanentCity, 138, m_objUser.BranchID, cmbPermanentProvince.SelectedValue.ToString(), 1);
            }

        }



        private void btnUploadPic_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Title = "Select Image", Filter = "jpeg files(*.jpg)|*.jpg|All files(*.*)|*.*", ValidateNames = true, Multiselect = false })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        picEmployee.Image = new Bitmap(ofd.FileName);
                        empContact.EmployeeImage = savePhoto(picEmployee);
                    }
                }
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }

        public byte[] savePhoto(PictureBox pb)
        {
            MemoryStream ms = new MemoryStream();
            picEmployee.Image.Save(ms, pb.Image.RawFormat);
            return ms.GetBuffer();
        }

        public Image displayImage(byte[] photo)
        {
            MemoryStream ms = new MemoryStream(photo);
            return Image.FromStream(ms);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(91);
                objRecordSearch.ShowDialog();
                ClearControls();
                //panelextrasection.Visible = true;
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    radQualifications.Enabled = false;
                    pgEmployeeHistory.Enabled = false;
                    pgBeneficiary.Enabled = false;
                    pgDependant.Enabled = false;

                    pnlHide.Visible = false;
                    employee = new Employee();
                    empContact = new EmployeeContactInfo();
                    empBank = new EmployeeBankInfo();

                    txtCandidateID.Text = objRecordSearch.ReturnColumn;
                    candidate = candidateDB.GetCandidate(Convert.ToInt32(objRecordSearch.ReturnColumn));
                    employee.CandidateID = candidate.CandidateID;
                    employee.IsPG = Convert.ToBoolean(objRecordSearch.ReturnColumn1);
                    lblIsPGCandidate.Visible = employee.IsPG;

                    txtEmployeeName.Text = employee.EmployeeName = candidate.Name;
                    txtGuardianName.Text = employee.FatherOrHusbandName = candidate.FatherName;
                    txtCNIC.Text = employee.EmpCNIC = candidate.CNIC;
                    txtPrimaryContact.Text = empContact.PrimaryContact = candidate.ContactNo;
                    //cmbDomicileProvince.SelectedValue = 4;
                    //cmbDomicileProvince_SelectedIndexChanged(null, null);
                    cmbDomicileCity.SelectedValue = empContact.DomicileCityId = candidate.DomicileLocationID;
                    txtPmdcno.Text = employee.PmdcNo;
                    if (employee.EmployementTypeID == 3) //Contract
                    {
                        dtContractStart.Text = employee.ContractStartDate.ToString();
                        dtContractEnd.Text = employee.ContractEndDate.ToString();
                    }
                    //DataTable qualificationTable  = qualificationsDB.GetAllQualificationsDetail(candidateID: candidate.CandidateID);
                    //dgvQualification.DataSource = qualificationTable;
                    //DataTable employeeHistory = employmentHistoryDB.GetAllEmploymentHistoryDetail(
                    //        candidateID: candidate.CandidateID);
                    //dgvEmploymentHistory.DataSource = employeeHistory;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void cmbEmpType_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbEmpType.SelectedIndex < 0)
                return;

            if ((int)cmbEmpType.SelectedValue == 4) // Daily Wages
            {
                cmbProbationPeriod.Visible = false;
                dtConfirmationDate.Visible = false;
                label38.Visible = false;
                label39.Visible = false;

                pnlContract.Enabled = false;
                pnlContract.Visible = false;
            }
            else
            {

                if ((int)cmbEmpType.SelectedValue == 3) //Contract
                {
                    pnlContract.Enabled = true;
                    pnlContract.Visible = true;
                    dtContractStart.Enabled = true;
                    dtContractStart.Visible = true;
                    dtContractEnd.Enabled = true;
                    dtContractEnd.Visible = true;
                    cmbProbationPeriod.Visible = false;
                    dtConfirmationDate.Visible = false;
                    //cmbGrade.Enabled = false;
                    label38.Visible = false;
                    label39.Visible = false;
                }
                else
                {
                    cmbGrade.Enabled = true;
                    pnlContract.Enabled = false;
                    pnlContract.Visible = false;
                    dtContractStart.Enabled = false;
                    dtContractStart.Visible = false;
                    dtContractEnd.Enabled = false;
                    dtContractEnd.Visible = false;
                    cmbProbationPeriod.Visible = true;
                    dtConfirmationDate.Visible = true;
                    label38.Visible = true;
                    label39.Visible = true;
                }
            }
        }

        private void cmbEmpStatus_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbEmpStatus.SelectedIndex < 0)
                return;

            if ((int)cmbEmpStatus.SelectedValue != 5 && (int)cmbEmpStatus.SelectedValue != 6 && (int)cmbEmpStatus.SelectedValue != 7)
            {
                if ((int)cmbEmpStatus.SelectedValue == 1) //"ONDUTY")
                {
                    label36.Text = " ";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }
                else
                {
                    dtEmpStatusTime.Enabled = true;
                    dtEmpStatusTime.Visible = true;
                }

                if ((int)cmbEmpStatus.SelectedValue == 2) //"RETIRED"
                {
                    label36.Text = "Date Of\nRetirement";
                    //label36.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    //label36.Location = new System.Drawing.Point(295, 334);
                }

                if ((int)cmbEmpStatus.SelectedValue == 3) //"RESIGNED"
                {
                    label36.Text = "Date Of\nResignation";
                    //label36.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    //label36.Location = new System.Drawing.Point(290, 334);
                }

                if ((int)cmbEmpStatus.SelectedValue == 4) //"TERMINATED"
                {
                    label36.Text = "Date Of\nTermination";
                    //label36.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    //label36.Location = new System.Drawing.Point(288, 334);
                }
            }
            else
            {
                if ((int)cmbEmpStatus.SelectedValue == 5) //ABSCONDER
                {
                    label36.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }


                if ((int)cmbEmpStatus.SelectedValue == 6) //DEATH
                {
                    label36.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }

                if ((int)cmbEmpStatus.SelectedValue == 7) //NOT JOINED
                {
                    label36.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                //objSecManagerDB.UpdateLov(93, $" where isactive=1");
                var filter = " where isactive=1 and OrganizationID in (";
                foreach (var l in orgList)
                {
                    filter += l.ToString() + ",";
                }
                filter = filter.TrimEnd(',');
                filter += ") ";

                objRecordSearch.Filter = filter;

                objSecManagerDB.UpdateLov(93, filter);


                objRecordSearch.ShowDialog();
                objSecManagerDB.UpdateLov(93, $" where isactive=1");
                ClearControls();

                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    int employeeID = Convert.ToInt32(objRecordSearch.ReturnColumn);

                    radQualifications.Enabled = true;
                    pgEmployeeHistory.Enabled = true;
                    pgBeneficiary.Enabled = true;
                    pgDependant.Enabled = true;

                    bUpdateMode = true;
                    txtEmployeeID.Enabled = false;

                    //txtCandidateID.Text = objRecordSearch.ReturnColumn1;
                    //if (objRecordSearch.ReturnColumn1 != string.Empty)
                    //{  
                    //    candidate = candidateDB.GetCandidate(Convert.ToInt32(objRecordSearch.ReturnColumn1));
                    //}

                    employee = employeeDB.GetEmployee(employeeID);
                    DataTable dtBank = empBankDB.GetAllEmpBankAccountInformation(empID: employeeID);
                    if (dtBank.Rows.Count > 0)
                    {
                        empBank = empBankDB.GetEmpBankAccountInformation(employeeID);
                    }

                    empContact = empContactDB.GetEmployeeContactInfo(employeeID);


                    FillEmployeeValuetoForm();

                    pnlHide.Visible = false;
                    //panelextrasection.Visible = false;
                    ucToolBar2.btnSave.Enabled = true;
                    ucToolBar2.btnSavenClose.Enabled = false;

                    if (empContact.EmployeeImage != null)
                    {
                        picEmployee.Image = displayImage(empContact.EmployeeImage);
                    }
                    else
                    {
                        picEmployee.Image = null;
                    }

                    DataTable qualificationTable = qualificationsDB.GetAllQualificationsDetail(employeeID: employee.EmployeeID);
                    dgvQualification.DataSource = qualificationTable;
                    DataTable employeeHistory = employmentHistoryDB.GetAllEmploymentHistoryDetail(
                        employeeID: employee.EmployeeID);
                    dgvEmploymentHistory.DataSource = employeeHistory;
                    DataTable beneficaiaryTable = beneficiariesDB.GetAllEmployeeBeneficiaries(employeeId: employee.EmployeeID);
                    dgvBenificiary.DataSource = beneficaiaryTable;
                    DataTable dependanTable = dependentsDb.GetAllEmployeeDependents(employeeID: employee.EmployeeID);
                    dgvDependant.DataSource = dependanTable;

                    var updateTrack = employeeDB.GetUpdateTrack(employeeID);
                    if (updateTrack.Rows.Count > 0)
                    {
                        dgvUpdateTrack.DataSource = updateTrack;
                    }
                    else
                    {
                        dgvUpdateTrack.DataSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void FillEmployeeValuetoForm()
        {
            try
            {
                // Organiszation Mapping
                cmbOrganization.SelectedValue = employee.OrganizationID;

                //Mapping Personal Information
                txtEmployeeID.Text = employee.EmployeeID.ToString();

                cmbTitle.SelectedValue = employee.TitleID;

                txtEmployeeName.Text = employee.EmployeeName;
                txtGuardianName.Text = employee.FatherOrHusbandName;
                txtGuardianCNIC.Text = employee.FatherOrHusbandCNIC;
                txtCNIC.Text = employee.EmpCNIC;
                if (employee.CNICIssueDate.HasValue)
                    dtIssue.Value = employee.CNICIssueDate.Value;
                if (employee.CNICExpiryDate.HasValue)
                    dtExpiry.Value = employee.CNICExpiryDate.Value;
                cmbRelation.SelectedValue = Convert.ToInt16(employee.RelatioshipId);
                cmbGender.SelectedValue = employee.GenderId;
                if (employee.DoBirth.HasValue)
                    dtDateofBirth.Value = employee.DoBirth.Value;
                txtPlaceOfBirth.Text = employee.PlaceOBirth;
                cmbMaritalStatus.SelectedValue = Convert.ToInt16(employee.MaritalStatus);
                cmbNationality.SelectedValue = employee.NationalityID;
                cmbReligion.SelectedValue = employee.ReligionID;
                chkIsDualNational.Checked = employee.IsDualNational;
                if (employee.IsDualNational)
                {
                    cmbDualNational.SelectedValue = employee.DualNationalityID;
                }

                txtPrimaryContact.Text = empContact.PrimaryContact;
                cmbDomicileProvince.SelectedValue = Convert.ToInt16(empContact.DomicileProvinceId);
                cmbDomicileProvince_SelectedIndexChanged(null, null);
                cmbDomicileCity.SelectedValue = empContact.DomicileCityId;


                txtSecondaryContact.Text = empContact.SecondaryContact;
                cmbBloodGroup.SelectedValue = employee.BloodID;
                txtPresentAddress.Text = empContact.PresentAddress;
                cmbPresentCountry.SelectedValue = empContact.PresentCountryID;
                cmbPresentProvince.SelectedValue = Convert.ToInt16(empContact.PresentProvinceID);
                cmbPresentCity.SelectedValue = empContact.PresentCityID;
                txtPermanentAddress.Text = empContact.PermanentAddress;
                cmbPermanentCountry.SelectedValue = empContact.PermanentCountryID;
                cmbPermanentProvince.SelectedValue = Convert.ToInt16(empContact.PermanentProvinceID);
                cmbPermanentCity.SelectedValue = empContact.PermanentCityID;
                txtEmergencyContact.Text = empContact.EmergencyContact;
                txtEmergencyContactName.Text = empContact.EmergencyContactName;
                txtEmergencyContactRelation.Text = empContact.EmergencyContactRelation;

                //Mapping Employment Information
                cmbDepartment.SelectedValue = employee.DepartmentID;
                cmbSubDepartment.SelectedValue = Convert.ToByte(employee.SubDepartmentID);
                cmbDesignation.SelectedValue = employee.DesignationID;
                cmbEmpType.SelectedValue = employee.EmployementTypeID;
                cmbGrade.SelectedValue = Convert.ToByte(employee.GradeID);

                if (employee.ManagerID > 0)
                {
                    var managerTable = employeeDB.GetAllEmployee(employeeID: employee.ManagerID);
                    DataRow manager = managerTable.Rows[0];
                    lblManagerID.Text = manager["EmployeeID"].ToString();
                    txtManagerName.Text = manager["EmployeeName"].ToString();
                    txtManagerDesignation.Text = manager["Designation"].ToString();
                }

                cmbLocation.SelectedValue = employee.LocationID;
                dtDateofJoin.Value = employee.DateOfJoining;
                cmbProbationPeriod.SelectedValue = employee.ProbationPeriodID;
                dtConfirmationDate.Value = employee.DateofConfirmation;
                txtEmail.Text = empContact.Email;
                cmbEmpStatus.SelectedValue = employee.StatusID;
                dtEmpStatusTime.Value = employee.Statusdate;

                txtPmdcno.Text = employee.PmdcNo;
                if (employee.EmployementTypeID == 3)
                {
                    dtContractStart.Text = employee.ContractStartDate.ToString();
                    dtContractEnd.Text = employee.ContractEndDate.ToString();
                }

                //MappingType Banking Information
                txtBankName.Text = empBank.BankName;
                txtBranchName.Text = empBank.BranchName;
                txtBranchCode.Text = empBank.BranchCode;
                txtBankAccountTitle.Text = empBank.AccountTitle;
                txtAccountNumber.Text = empBank.AccountNumber;

            }
            catch (Exception e)
            {
                Console.WriteLine(e);

            }
        }

        private void cmbDepartment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            if (cmbDepartment.SelectedValue != null)
            {
                if (cmbDepartment.SelectedValue.GetType().Name == "Int32")
                {

                    Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID, cmbDepartment.SelectedValue.ToString(), 1);
                }
            }
        }

        private void cmbProbationPeriod_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {
                if (cmbProbationPeriod.SelectedValue != null)
                {
                    int whatvalue = (int)cmbProbationPeriod.SelectedValue;
                    switch (whatvalue)
                    {
                        case 1:
                            dtConfirmationDate.Value = dtDateofJoin.Value.AddMonths(3);
                            break;

                        case 2:
                            dtConfirmationDate.Value = dtDateofJoin.Value.AddMonths(6);
                            break;

                        case 3:
                            dtConfirmationDate.Value = dtDateofJoin.Value.AddYears(1);
                            break;


                    }
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);

            }
        }

        private void ClearPersonalInformation()
        {
            cmbTitle.SelectedValue = 1;
            cmbRelation.SelectedValue = 0;

            txtEmployeeName.Text = String.Empty;
            txtCNIC.Text = String.Empty;
            dtIssue.Value = DateTime.Now;
            cmbRelation.SelectedValue = 0;
            txtGuardianName.Text = String.Empty;
            txtGuardianCNIC.Text = String.Empty;
            dtExpiry.Value = DateTime.Now;
            cmbGender.SelectedIndex = 0;
            dtDateofBirth.Value = DateTime.Now;
            txtPlaceOfBirth.Text = String.Empty;
            cmbMaritalStatus.SelectedValue = 0;
            cmbNationality.SelectedValue = 0;
            cmbReligion.SelectedValue = 0;
            chkIsDualNational.Checked = false;
            cmbDualNational.SelectedValue = 0;
            cmbDomicileProvince.SelectedValue = -1;
            cmbDomicileCity.SelectedIndex = -1;
            txtPrimaryContact.Text = String.Empty;
            txtSecondaryContact.Text = String.Empty;
            cmbBloodGroup.SelectedIndex = 0;
            txtPresentAddress.Text = String.Empty;
            cmbPresentProvince.SelectedValue = 0;
            cmbPermanentProvince.SelectedValue = 0;
            cmbPresentCity.SelectedIndex = -1;
            cmbPermanentCity.SelectedIndex = -1;
            txtEmergencyContact.Text = String.Empty;
            txtEmergencyContactName.Text = String.Empty;
            txtEmergencyContactRelation.Text = String.Empty;
            txtPermanentAddress.Text = String.Empty;
            txtPmdcno.Text = String.Empty;
            dtContractStart.Text = String.Empty;
            dtContractEnd.Text = String.Empty;
        }

        private void ClearEmploymentStatus()
        {
            cmbDepartment.SelectedIndex = 0;
            cmbSubDepartment.SelectedIndex = 0;
            cmbDesignation.SelectedIndex = 0;
            cmbEmpType.SelectedIndex = 0;
            cmbGrade.SelectedIndex = 0;
            lblManagerID.Text = String.Empty;
            cmbLocation.SelectedIndex = 0;
            dtDateofJoin.Value = DateTime.Now;
            cmbProbationPeriod.SelectedIndex = 0;
            dtConfirmationDate.Value = DateTime.Now;
            txtManagerName.Text = String.Empty;
            txtManagerDesignation.Text = String.Empty;
            txtEmail.Text = String.Empty;
            cmbEmpStatus.SelectedIndex = 0;
            dtEmpStatusTime.Value = DateTime.Now;
            txtBankName.Text = String.Empty;
            txtBranchName.Text = String.Empty;
            txtBranchCode.Text = String.Empty;
            txtBankAccountTitle.Text = String.Empty;
            txtAccountNumber.Text = String.Empty;

        }

        private void cmbUniversityID_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {
                //Helper.TelerikFillCombo(1, cmbQualification, 127, m_objUser.BranchID, "0", 1);

                //if (cmbUniversityID.SelectedIndex > -1)
                //{
                //    if ((int)cmbUniversityID.SelectedValue <= 1)
                //    {
                //        Helper.TelerikFillCombo(1, cmbQualification, 127, m_objUser.BranchID, "0", 1);
                //    }
                //    else
                //    {
                //        Helper.TelerikFillCombo(1, cmbQualification, 127, m_objUser.BranchID, "", 1);
                //    }

                //}
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);

            }
        }

        private void btnAddQualification_Click(object sender, EventArgs e)
        {
            var errMsg = "";
            if (cmbUniversityID.SelectedIndex <= 0)
            {
                errMsg += "University not selected, ";
            }
            if (cmbQualification.SelectedIndex <= 0)
            {
                errMsg += "Qualification not selected, ";
            }
            if (txtStudyField.Text == "")
            {
                errMsg += "Study Field not entered, ";
            }
            if (txtGrade.Text == "")
            {
                errMsg += "CGPA/Grade not entered, ";
            }
            if (txtPassingYear.Text == "" || txtPassingYear.Text.All(char.IsDigit) == false)
            {
                errMsg += "Invalid Passing Year, ";
            }

            if (errMsg != "")
            {
                Helper.CustomMessage($"{errMsg}, Please Check", "Warning", RadMessageIcon.Error);
                return;
            }

            try
            {
                QualificationsDetail qualifications = new QualificationsDetail();
                qualifications.QualificationID = qualificationID;
                qualifications.CandidateID = employee.CandidateID == 0 ? candidate.CandidateID : employee.CandidateID;
                qualifications.EmployeeID = employee.EmployeeID == 0 ? 0 : employee.EmployeeID;
                qualifications.UniversityID = Convert.ToInt32(cmbUniversityID.SelectedValue);
                qualifications.DegreeID = Convert.ToInt16(cmbQualification.SelectedValue);
                qualifications.GradeCGPA = txtGrade.Text;
                qualifications.PassingYear = Convert.ToInt32(txtPassingYear.Text);
                qualifications.StudyField = txtStudyField.Text;


                if (qualificationUpdate)
                {
                    qualificationsDB.UpdateQualificationsDetail(qualifications);
                }
                else
                {
                    qualificationsDB.InsertQualificationsDetail(qualifications);
                }

                if (employee.CandidateID == 0)
                {
                    dgvQualification.DataSource = qualificationsDB.GetAllQualificationsDetail(employeeID: employee.EmployeeID);
                }
                else
                {
                    dgvQualification.DataSource = qualificationsDB.GetAllQualificationsDetail(employeeID: employee.EmployeeID);
                }

                btnClearQualification_Click(null, null);

            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);

            }
        }

        private void btnClearQualification_Click(object sender, EventArgs e)
        {
            btnAddQualification.Text = "Add Qualification";
            qualificationID = 0;
            cmbUniversityID.SelectedIndex = 0;
            cmbQualification.SelectedIndex = 0;
            txtGrade.Text = String.Empty;
            txtStudyField.Text = String.Empty;
            txtPassingYear.Text = String.Empty;

            qualificationUpdate = false;
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            cmbCompany.SelectedIndex = 0;
            empHistoryID = 0;
            btnAddEmployeeHistory.Text = "Add Employment \nHistory";
            dtServiceStart.Value = DateTime.Today;
            dtServiceEnd.Value = DateTime.Today;
            txtDesignationHistory.Text = String.Empty;

            employementUpdate = false;

        }

        private void btnAddEmployeeHistory_Click(object sender, EventArgs e)
        {
            var errMsg = "";
            if (cmbCompany.SelectedIndex <= 0)
            {
                errMsg += "Company/Organisation not selected, ";
            }
            if (txtDesignationHistory.Text == "")
            {
                errMsg += "Designation not entered, ";
            }

            if (errMsg != "")
            {
                Helper.CustomMessage($"{errMsg}, Please Check", "Warning", RadMessageIcon.Error);
                return;
            }


            try
            {
                if (cmbOrganization.SelectedValue.ToString() == "0" || txtDesignationHistory.Text == String.Empty)
                {
                    return;
                }

                EmploymentHistoryDetail employmentHistory = new EmploymentHistoryDetail();
                employmentHistory.EmpHistID = empHistoryID;
                employmentHistory.CandidateID = employee.CandidateID == 0 ? candidate.CandidateID : employee.CandidateID;
                employmentHistory.EmployeeID = employee.EmployeeID == 0 ? 0 : employee.EmployeeID;
                employmentHistory.CompanyID = Convert.ToInt16(cmbCompany.SelectedValue);
                employmentHistory.ServiceStart = dtServiceStart.Value;
                employmentHistory.ServiceEnd = dtServiceEnd.Value;
                employmentHistory.Designation = txtDesignationHistory.Text;

                if (employementUpdate)
                {
                    employmentHistoryDB.UpdateEmploymentHistoryDetail(employmentHistory);
                }
                else
                {
                    employmentHistoryDB.InsertEmploymentHistoryDetail(employmentHistory);
                }



                if (employee.CandidateID == 0)
                {
                    dgvEmploymentHistory.DataSource = employmentHistoryDB.GetAllEmploymentHistoryDetail(employeeID: employee.EmployeeID);
                }
                else
                {
                    dgvEmploymentHistory.DataSource = employmentHistoryDB.GetAllEmploymentHistoryDetail(employeeID: employee.EmployeeID);
                }

                btnClearHistory_Click(null, null);

            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);
            }
        }

        private void btnClearBeneficiary_Click(object sender, EventArgs e)
        {
            btnAddBeneficiary.Text = "Add Beneficiary";
            beneficiaryID = 0;
            txtNomineeName.Text = String.Empty;
            txtAddressNominee.Text = String.Empty;
            txtCNICNominee.Text = String.Empty;
            txtShareNominee.Text = String.Empty;
            txtAgeNominee.Text = String.Empty;
            txtRelationNominee.Text = String.Empty;

            beneficiaryUpdate = false;

        }

        private void btnAddBeneficiary_Click(object sender, EventArgs e)
        {
            var errMsg = "";
            if (txtNomineeName.Text == "")
            {
                errMsg += "Nominee not entered, ";
            }
            if (txtCNICNominee.MaskCompleted == false)
            {
                errMsg += "Nominee CNIC not entered, ";
            }

            if (txtAddressNominee.Text == "")
            {
                errMsg += "Nominee Address not entered, ";
            }
            if (txtAgeNominee.Text == "" || txtAgeNominee.Text.All(char.IsDigit) == false)
            {
                errMsg += "Invalid Nominee Age, ";
            }
            if (txtRelationNominee.Text == "")
            {
                errMsg += "Nominee Relation not entered, ";
            }
            if (txtShareNominee.Text == "" || txtShareNominee.Text.All(char.IsDigit) == false)
            {
                errMsg += "invalid Nominee Share, ";
            }


            if (errMsg != "")
            {
                Helper.CustomMessage($"{errMsg}, Please Check", "Warning", RadMessageIcon.Error);
                return;
            }


            try
            {
                EmployeeBeneficiaries beneficiaries = new EmployeeBeneficiaries();
                beneficiaries.BeneficiaryId = beneficiaryID;
                beneficiaries.EmployeeId = employee.EmployeeID == 0 ? 0 : employee.EmployeeID;
                beneficiaries.Name = txtNomineeName.Text;
                beneficiaries.CNIC = txtCNICNominee.Text;
                beneficiaries.Share = Convert.ToInt16(txtShareNominee.Text);
                beneficiaries.Address = txtAddressNominee.Text;
                beneficiaries.Age = Convert.ToInt16(txtAgeNominee.Text);
                beneficiaries.Relationship = txtRelationNominee.Text;


                if (beneficiaryUpdate)
                {
                    beneficiariesDB.UpdateEmployeeBeneficiaries(beneficiaries);
                }
                else
                {
                    beneficiariesDB.InsertEmployeeBeneficiaries(beneficiaries);
                }

                if (employee.CandidateID == 0)
                {
                    dgvBenificiary.DataSource = beneficiariesDB.GetAllEmployeeBeneficiaries(employeeId: employee.EmployeeID);
                }
                else
                {
                    dgvBenificiary.DataSource = beneficiariesDB.GetAllEmployeeBeneficiaries(employeeId: employee.EmployeeID);
                }

                btnClearBeneficiary_Click(null, null);
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }

        private void btnClearDependant_Click(object sender, EventArgs e)
        {
            dependantID = 0;
            btnAddDependant.Text = "Add Dependent";
            txtDependantName.Text = String.Empty;
            txtRelationDependant.Text = String.Empty;
            txtCNICDependant.Text = String.Empty;
            dtDateofBirthDependant.Value = DateTime.Now;

            dependantUpdate = false;

        }

        private void btnAddDependant_Click(object sender, EventArgs e)
        {
            var errMsg = "";
            if (txtDependantName.Text == "")
            {
                errMsg += "Dependent Name not entered, ";
            }
            if (txtRelationDependant.Text == "")
            {
                errMsg += "Dependent Relationship not entered, ";
            }
            if (txtCNICDependant.MaskCompleted == false)
            {
                errMsg += "Invalid CNIC,";
            }

            if (errMsg != "")
            {
                Helper.CustomMessage($"{errMsg}, Please Check", "Warning", RadMessageIcon.Error);
                return;
            }

            try
            {
                EmployeeDependents dependants = new EmployeeDependents();
                dependants.DependentId = dependantID;
                dependants.CandidateID = employee.CandidateID == 0 ? candidate.CandidateID : employee.CandidateID;
                dependants.EmployeeID = employee.EmployeeID == 0 ? 0 : employee.EmployeeID;
                dependants.Name = txtDependantName.Text;
                dependants.Relationship = txtRelationDependant.Text;
                dependants.CNICorBForm = txtCNICDependant.Text;
                dependants.DofBirth = dtDateofBirthDependant.Value;

                if (dependantUpdate)
                {
                    dependentsDb.UpdateEmployeeDependents(dependants);
                }
                else
                {
                    dependentsDb.InsertEmployeeDependents(dependants);
                }


                if (employee.CandidateID == 0)
                {
                    dgvDependant.DataSource = dependentsDb.GetAllEmployeeDependents(employeeID: employee.EmployeeID);
                }
                else
                {
                    dgvDependant.DataSource = dependentsDb.GetAllEmployeeDependents(employeeID: employee.EmployeeID);
                }

                btnClearDependant_Click(null, null);
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                //objSecManagerDB.UpdateLov(93,$" where DepartmentID={cmbDepartment.SelectedValue}");
                objRecordSearch.ShowDialog();

                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtManagerName.Text = objRecordSearch.ReturnColumn2;
                    txtManagerDesignation.Text = objRecordSearch.ReturnColumn3;
                    lblManagerID.Text = objRecordSearch.ReturnColumn;

                }
                else
                {
                    txtManagerName.Text = "";
                    txtManagerDesignation.Text = "";
                    lblManagerID.Text = "";
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }

        }

        private void cmbDomicileProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                if (cmbDomicileProvince.SelectedValue != null)
                {
                    Helper.TelerikFillCombo(1, cmbDomicileCity, 138, m_objUser.BranchID, cmbDomicileProvince.SelectedValue.ToString(), 1);

                }
            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }

        private void cmbPermanentProvince1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPermanentProvince.SelectedValue != null)
            {
                Helper.TelerikFillCombo(1, cmbPermanentCity, 138, m_objUser.BranchID, cmbPermanentProvince.SelectedValue.ToString(), 1);
            }

        }

        private void dgvDependant_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                dependantID = Convert.ToInt32(dgvDependant.Rows[e.RowIndex].Cells["DependentId"].Value);
                DataTable DependantTable = new EmployeeDependentsDB().GetAllEmployeeDependents(dependantID: dependantID);
                DataRow row = DependantTable.Rows[0];
                if (row != null)
                {
                    dependantUpdate = true;
                    btnAddDependant.Text = "Update Dependent";
                    txtDependantName.Text = row["Name"].ToString();
                    txtCNICDependant.Text = row["CNICorBForm"].ToString(); ;
                    txtRelationDependant.Text = row["Relationship"].ToString();
                    dtDateofBirthDependant.Value = Convert.ToDateTime(row["DofBirth"]);
                }
            }
        }

        private void cmbPresentProvince_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {

                if (cmbPresentProvince.SelectedIndex >= 0)
                {
                    Helper.TelerikFillCombo(1, cmbPresentCity, 138, m_objUser.BranchID, cmbPresentProvince.SelectedValue.ToString(), 1);

                }
            }
            catch (Exception exception)
            {

                //Helper.ErrorMessage(exception);
            }
        }

        private void dtDateofJoin_ValueChanged(object sender, EventArgs e)
        {
            cmbProbationPeriod_SelectedIndexChanged(null, null);

        }

        private void dgvQualification_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                qualificationID = Convert.ToInt32(dgvQualification.Rows[e.RowIndex].Cells["QualificationID"].Value);
                DataTable QualificationTable = new QualificationsDetailDB().GetAllQualificationsDetail(qualificationID: qualificationID);
                DataRow row = QualificationTable.Rows[0];
                if (row != null)
                {
                    qualificationUpdate = true;
                    btnAddQualification.Text = "Update Qualification";

                    cmbUniversityID.SelectedValue = row["UniversityID"];
                    cmbQualification.SelectedValue = row["DegreeID"];
                    txtStudyField.Text = row["StudyField"].ToString();
                    txtPassingYear.Text = row["PassingYear"].ToString();
                    txtGrade.Text = row["GradeCGPA"].ToString();
                }

            }
        }

        private void dgvEmploymentHistory_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                empHistoryID = Convert.ToInt32(dgvEmploymentHistory.Rows[e.RowIndex].Cells["EmpHistID"].Value);
                DataTable empHistoryTable = new EmploymentHistoryDetailDB().GetAllEmploymentHistoryDetail(empHistID: empHistoryID);
                DataRow row = empHistoryTable.Rows[0];
                if (row != null)
                {
                    employementUpdate = true;
                    btnAddEmployeeHistory.Text = "Update Employment \nHistory";
                    cmbCompany.SelectedValue = Convert.ToInt16(row["CompanyID"]);
                    dtServiceStart.Value = Convert.ToDateTime(row["ServiceStart"]);
                    dtServiceEnd.Value = Convert.ToDateTime(row["ServiceEnd"]);
                    txtDesignationHistory.Text = row["Designation"].ToString();
                }

            }
        }

        private void dgvBenificiary_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                beneficiaryID = Convert.ToInt32(dgvBenificiary.Rows[e.RowIndex].Cells["BeneficiaryId"].Value);
                DataTable beneficiaryTable = new EmployeeBeneficiariesDB().GetAllEmployeeBeneficiaries(beneficiaryId: beneficiaryID);
                DataRow row = beneficiaryTable.Rows[0];
                if (row != null)
                {
                    beneficiaryUpdate = true;
                    btnAddBeneficiary.Text = "Update Beneficiary";
                    txtNomineeName.Text = row["Name"].ToString();
                    txtCNICNominee.Text = row["Cnic"].ToString();
                    txtShareNominee.Text = row["Share"].ToString();
                    txtAddressNominee.Text = row["Address"].ToString();
                    txtAgeNominee.Text = row["Age"].ToString();
                    txtRelationNominee.Text = row["Relationship"].ToString();


                }

            }
        }
    }
}
