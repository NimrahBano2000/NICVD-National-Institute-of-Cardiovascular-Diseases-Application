using CrystalDecisions.ReportSource;
using HRMS.Classes;
using HRMS.Classes.Employee_Registeration;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace HRMS
{
    public partial class frmEmployeeUpdateMain : MetroFramework.Forms.MetroForm
    {
        int employeeID;
       
        int supervisorID;
        bool autoGenerateEMPID;
        bool saveStatusIDinEmployee;
        
        public static bool IsLoaded = false;
        EmployeeRegisteration employee;
        EmpPersonalInfo empPersonal;
        EmpStatus status;
        EmpQualification qualification;
        EmpDependant dependant;
        EmpJobHistory previousJobs;
        EmpWorkingRelative bloodRelative;
        EmpBeneficiary beneficiary;


        public frmEmployeeUpdateMain()
        {
            InitializeComponent();
        }
        public frmEmployeeUpdateMain(int MenuID)
        {
            InitializeComponent();
        }

        private void frmEmployeeRegisteration_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void frmEmployeeRegisteration_Load(object sender, EventArgs e)
        {
            ActiveControl = txtEmpID;
            btnSavePersonalInfo.Enabled = false;
            btnBrowsePicture.Enabled = false;
            mainTabContainer.SelectedIndex = 0;
            mainTabContainer.TabIndex = 0;

            IsLoaded = true;
            LoadMasterData();
            cbMaritalStatus.Text = "SINGLE";
            if (radioNewPosition.Checked)
            {
                txtReplaceEmpDept.Enabled = false;
                txtReplaceEmpDesignation.Enabled = false;
            }

            //Default ComboBox Values
            cbCurrentCountry.SelectedValue = 131;
            cbCurrentProvince.SelectedValue = 4;
            cbPermCountry.SelectedValue = 131;
            cbPermProvince.SelectedValue = 4;
            cbDomicileProvince.SelectedValue = 4;

            cbTitle.Text = "MR.";
            cbReligion.Text = "Islam";
            // cbNational.SelectedValue = 156;
        }


        private void InformationBinder()
        {
            //Binding retrieved value to the registeration form
            empPersonal.GetPersonalInformation();
            {
                cbTitle.SelectedValue = empPersonal.Title;
                txtName.Text = empPersonal.EmpName;

                //Setting up EmpID for all tab containers 

                //Setting Up Picture / Image on the form


                txtEmpID_Dependant.Text = employeeID.ToString();
                txtEmpID_EmpHistory.Text = employeeID.ToString();
                txtEmpID_Qualification.Text = employeeID.ToString();
                txtEmpID_Beneficiary.Text = employeeID.ToString();
                txtEmpID_EmpStatus.Text = employeeID.ToString();

                label4.Text += " OF " + empPersonal.EmpName;
                label5.Text += " OF " + empPersonal.EmpName;
                label7.Text += " OF " + empPersonal.EmpName;
                label8.Text += " OF " + empPersonal.EmpName;
                label9.Text += " OF " + empPersonal.EmpName;

                txtCNIC.Text = empPersonal.EmpCNIC;
                dtCNICIssue.Value = empPersonal.CNICIssueDate;
                dtCNICExpiry.Value = empPersonal.CNICExpiryDate;
                cbRelationOf.SelectedValue = empPersonal.RelationOf;
                txtFatherOrHusband.Text = empPersonal.FatherOrHusbandName;
                txtFatherOrHusbandCNIC.Text = empPersonal.FatherOrHusbandCNIC;
                cbGender.SelectedValue = empPersonal.Gender;
                dtDateOfBirth.Value = empPersonal.DateOfBirth;
                txtBirthPlace.Text = empPersonal.PlaceOfBirth;
                cbMaritalStatus.SelectedValue = empPersonal.MaritalStatus;
                cbReligion.SelectedValue = empPersonal.Religion;
                cbNational.SelectedValue = empPersonal.Nationality;
                checkDualNational.Checked = empPersonal.isDualNational;
                cbdualNational.SelectedValue = empPersonal.DualNationality;
                cbBloodGroup.SelectedValue = empPersonal.BloodGroup;
                cbDomicileProvince.SelectedValue = empPersonal.DomicileProvince;
                cbDomicileCity.SelectedValue = empPersonal.DomicileCity;
                txtContactMain.Text = empPersonal.Contact1;
                txtContactOther.Text = empPersonal.Contact2;
                txtPMDCno.Text = empPersonal.PMDC_Number;
                dtPMDCexpiry.Value = empPersonal.PMDCExpiryDate;
                txtPNCReg.Text = empPersonal.PNC_Number;
                dtPNCexpiry.Value = empPersonal.PNCExpiryDate;

                txtCurrentAddress.Text = empPersonal.PresentAddress;
                cbCurrentCountry.SelectedValue = empPersonal.PresentCountry;
                cbCurrentProvince.SelectedValue = empPersonal.PresentProvince;
                cbCurrentCity.SelectedValue = empPersonal.PresentCity;

                txtPermanentAddress.Text = empPersonal.PermanentAddress;
                cbPermCountry.SelectedValue = empPersonal.PermanentCountry;
                cbPermProvince.SelectedValue = empPersonal.PermanentProvince;
                cbPermCity.SelectedValue = empPersonal.PermanentCity;

                txtEmergencyNumber.Text = empPersonal.EmergencyContactNumber;
                txtEmergencyContact.Text = empPersonal.EmergencyContactName;
                txtEmergencyContactRelation.Text = empPersonal.EmergencyRelation;

            }
        }
        private void ClearEmploymentStatus()
        {

            //lblSupervisorName.Text = "SUPERVISOR NAME";
            //lblSupervisorDesignation.Text = "SUPERVISOR DESIGNATION";


            txtReplacedEmployeeID.Text = "";
            txtReplaceEmpDept.Text = "";
            txtReplaceEmpDesignation.Text = "";
            txtReplaceEmployeeName.Text = "";
            txtEmpEmail.Text = "";
            txtBankName.Text = "";
            txtBankBranchName.Text = "";
            txtBankBranchCode.Text = "";
            txtBankAccountTitle.Text = "";
            txtBankAccountNumber.Text = "";
        }

        public void BindEmployeeStatus()
        {
            cbEmpDepartment.SelectedValue = status.EmpDepartment;
            cbEmpDesignation.SelectedValue = status.EmpDesignation;
            txtSupervisorID.Text = status.EmpManagerID.ToString();
            radioNewPosition.Checked = status.isNewHiring;
            radioReplacement.Checked = status.isReplacement;
            if (radioReplacement.Checked)
            {
                txtReplacedEmployeeID.Text = status.ExEmpID.ToString();
                txtReplaceEmployeeName.Text = status.ExEmployeeName.ToString();
                txtReplaceEmpDept.Text = status.ExEmpDept;
                txtReplaceEmpDesignation.Text = status.ExEmpDesignation;
            }

            cbEmpLocation.SelectedValue = status.LocationID;
            cbEmployeeGrade.SelectedValue = status.GradeID;
            cbEmpStatus.SelectedValue = status.EmpStatusID;
            dtJoinDate.Value = Convert.ToDateTime(status.JoiningDate);
            cbProbationPeriod.SelectedValue = status.ProbationPeriodID;
            dtConfirmationDate.Value = Convert.ToDateTime(status.ConfirmationDate);
            txtEmpEmail.Text = status.Email;
            cbEmployeeType.SelectedValue = status.EmpTypeIDNew;
            if (cbEmployeeType.Text == "Contract" || cbEmployeeType.Text == "CONTRACT")
            {
                dtContractStart.Enabled = true;
                dtContractStart.Visible = true;
                dtContractEnd.Enabled = true;
                dtContractEnd.Visible = true;
                dtContractStart.Value = Convert.ToDateTime(status.ContractStarts);
                dtContractEnd.Value = Convert.ToDateTime(status.ContractEnds);
            }
            else
            {
                dtContractStart.Enabled = false;
                dtContractStart.Visible = false;
                dtContractEnd.Enabled = false;
                dtContractEnd.Visible = false;
            }
            cbEmployeeType.SelectedValue = status.EmpTypeIDNew;
            if (cbEmpStatus.Text != "ABSCONDER")
            {
                dtEmpStatusTime.Value = Convert.ToDateTime(status.DateOfStatusChange);
            }
            
            txtBankName.Text = status.BankName;
            txtBankBranchName.Text = status.BranchName;
            txtBankBranchCode.Text = status.BranchCode;
            txtBankAccountTitle.Text = status.BankAccountTitle;
            txtBankAccountNumber.Text = status.BankAccountNumber;


        }
        private void DisableSaveButtons()
        {
            btnSavePersonalInfo.Enabled = false;
            btnAddBeneficiary.Enabled = false;
            btnAddDependants.Enabled = false;
            btnAddEmpHistory.Enabled = false; ;
            btnAddEmpRelative.Enabled = false; ;
            btnEmpAddqualification.Enabled = false; ;
            btnSaveEmpStatus.Enabled = false; ;
            btnSaveEmpBanking.Enabled = false;
        }
        private void EnableSaveButtons()
        {
            btnBrowsePicture.Enabled = true;
            btnSavePersonalInfo.Enabled = true;
            btnAddBeneficiary.Enabled = true;
            btnAddDependants.Enabled = true;
            btnAddEmpHistory.Enabled = true; ;
            btnAddEmpRelative.Enabled = true; ;
            btnEmpAddqualification.Enabled = true; ;
            btnSaveEmpStatus.Enabled = true; ;
            btnSaveEmpBanking.Enabled = true;
        }
        //Starting point of Application
        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                if (txtEmpID.Text == "")
                {
                    ClearTextBoxes(Controls);
                    DisableSaveButtons();


                    myMessageBox message = new myMessageBox("\n\nPlease input Employee Number", false);
                    message.ShowDialog();
                    message.Dispose();
                    empPersonal = null;

                }
                else
                {
                    EnableSaveButtons();

                    label4.Text = "DEPENDANTS INFORMATION";
                    label5.Text = "EMPLOYMENT HISTORY";
                    label7.Text = "QUALIFICATIONS";
                    label8.Text = "BENEFICIARIES' INFORMATION";
                    label9.Text = "EMPLOYMENT STATUS";

                    picEmployee.Image = null;

                    employeeID = Convert.ToInt32(txtEmpID.Text);

                    //Initiating Employee Registeration Class
                    employee = new EmployeeRegisteration(employeeID);
                    panelHidePersonal.Visible = false;
                    metroPanel1.Visible = false;
                    

                    if (employee.CheckIfEmployExists())
                    {
                        //Update mode on when Employee is found
                        myMessageBox msg = new myMessageBox("\n\tEmployee Found!\nInformation will be updated", true);
                        msg.ShowDialog();
                        msg.Dispose();
                        empPersonal = null;
                        empPersonal = new EmpPersonalInfo(employeeID);
                        LoadEmployeeImage();
                        dtCNICIssue.CustomFormat = " ";
                        dtCNICExpiry.CustomFormat = " ";
                        dtDateOfBirth.CustomFormat = " ";
                        dtPMDCexpiry.CustomFormat = " ";
                        dtPNCexpiry.CustomFormat = " ";
                        dtJoinDate.CustomFormat = " ";
                        dtConfirmationDate.CustomFormat = " ";
                        dtContractStart.CustomFormat = " ";
                        dtContractEnd.CustomFormat = " ";
                        dtEmpStatusTime.CustomFormat = " ";

                        //Filling in with Employee Information Tabs
                        InformationBinder();
                        DependantInformationTab();
                        EmploymentHistoryTab();
                        BloodRelativesinHospital();
                        EmployeeQualifications();
                        EmployeeBeneficiaryInfo();

                        ClearEmploymentStatus();

                        status = new EmpStatus(employeeID);

                        status.GetEmploymentStatus();

                        BindEmployeeStatus();
                    }
                    else
                    {
                        //New Record mode

                        if (autoGenerateEMPID)
                        {
                            string message = "This will create a new Employee ID";
                            string title = "Generate new Employee Number?";
                            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show(message, title, buttons, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                EnableSaveButtons();
                                ClearTextBoxes(Controls);
                                employee.AutoGenerateEmpNumber();
                                employeeID = employee.getEmpID();
                                txtEmpID.Text = employeeID.ToString();
                                myMessageBox msg = new myMessageBox("\nNew Employee ID Generated!\nEmployee ID is " + employeeID, true);
                                msg.ShowDialog();
                                msg.Dispose();
                                empPersonal = null;
                                empPersonal = new EmpPersonalInfo(employeeID);

                                dtCNICIssue.CustomFormat = " ";
                                dtCNICExpiry.CustomFormat = " ";
                                dtDateOfBirth.CustomFormat = " ";
                                dtPMDCexpiry.CustomFormat = " ";
                                dtPNCexpiry.CustomFormat = " ";
                                dtJoinDate.CustomFormat = " ";
                                dtConfirmationDate.CustomFormat = " ";
                                dtContractStart.CustomFormat = " ";
                                dtContractEnd.CustomFormat = " ";
                                dtEmpStatusTime.CustomFormat = " ";

                                InformationBinder();
                                DependantInformationTab();
                                EmploymentHistoryTab();
                                BloodRelativesinHospital();
                                EmployeeQualifications();
                                EmployeeBeneficiaryInfo();

                                ClearEmploymentStatus();

                                status = new EmpStatus(employeeID);
                                status.GetEmploymentStatus();
                                BindEmployeeStatus();
                            }
                            else
                            {
                                DisableSaveButtons();
                            }

                        }
                        else
                        {
                            string message = "This will create a new Employee ID: " + employeeID;
                            string title = "Generate new Employee Number?";
                            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show(message, title, buttons, MessageBoxIcon.Question);
                            if (result == DialogResult.Yes)
                            {
                                EnableSaveButtons();
                                ClearTextBoxes(Controls);
                                myMessageBox msg = new myMessageBox("\nNew Employee ID Generated!\nEmployee ID is " + employeeID, true);
                                employee.GenerateEmpNumber(employeeID);
                                msg.ShowDialog();
                                msg.Dispose();
                                empPersonal = null;
                                empPersonal = new EmpPersonalInfo(employeeID);
                               

                                //Filling in with Employee Information Tabs
                                InformationBinder();
                                DependantInformationTab();
                                EmploymentHistoryTab();
                                BloodRelativesinHospital();
                                EmployeeQualifications();
                                EmployeeBeneficiaryInfo();

                                ClearEmploymentStatus();

                                status = new EmpStatus(employeeID);
                                status.GetEmploymentStatus();
                                BindEmployeeStatus();
                            }
                            else
                            {
                                DisableSaveButtons();
                            }
                        }
                    }
                }
            }
        }

        public void ClearTextBoxes(Control.ControlCollection ctrlCollection)
        {
            foreach (Control ctrl in ctrlCollection)
            {
                if (ctrl is TextBoxBase)
                {
                    ctrl.Text = String.Empty;
                }
                else if (ctrl is ComboBox)
                {

                }
                else
                {
                    ClearTextBoxes(ctrl.Controls);
                }
            }
        }

        private void cbRelationOf_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRelationOf.Text == "D/O")
            {
                cbGender.Text = "FEMALE";
                lblGuardianRelation.Text = " FATHER'S CNIC";
                lblGuardianName.Text = "FATHER NAME";
            }
            else if (cbRelationOf.Text == "W/O")
            {
                cbGender.Text = "FEMALE";
                lblGuardianRelation.Text = "HUSBAND'S CNIC";
                lblGuardianName.Text = "HUSBAND NAME";
            }
            else
            {
                cbGender.Text = "MALE";
                lblGuardianRelation.Text = " FATHER'S CNIC";
                lblGuardianName.Text = "FATHER NAME";

            }
        }

        private void cbTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTitle.Text == "MRS.")
            {
                cbRelationOf.Text = "W/O";
            }
            if (cbTitle.Text == "MISS.")
            {
                cbRelationOf.Text = "D/O";
            }
            if (cbTitle.Text == "MR.")
            {
                cbRelationOf.Text = "S/O";
            }
        }


        bool MainFieldValidator()
        {
            bool flag = true;
            //CNIC Validator
            if (txtCNIC.Text == "     -       -")
            {
                txtCNIC.Focus();
                errorProvider1.SetError(txtCNIC, "CNIC should not be left blank!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtCNIC, "");
                
            }

            //Name Validator
            if (txtName.Text == "")
            {

                txtName.Focus();
                errorProvider1.SetError(txtName, "Name should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtName, "");
                
            }


            //Guardian CNIC Validator
            if (txtFatherOrHusbandCNIC.Text == "     -       -")
            {
                txtFatherOrHusbandCNIC.Focus();
                errorProvider1.SetError(txtFatherOrHusbandCNIC, "Guardian CNIC should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtFatherOrHusbandCNIC, "");
               
            }

            //Father Name Validator
            if (txtFatherOrHusband.Text == "")
            {

                txtFatherOrHusband.Focus();
                errorProvider1.SetError(txtFatherOrHusband, "Name should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtFatherOrHusband, "");
                
            }

            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool DependantValidator()
        {
            bool flag = true;
            //Relation Validator
            if (txtRelationwithDependant.Text == "")
            {
                txtRelationwithDependant.Focus();
                errorProvider1.SetError(txtRelationwithDependant, "Relationship with Dependant is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtRelationwithDependant, "");
               
            }

            //Name Validator
            if (txtDependantName.Text == "")
            {

                txtDependantName.Focus();
                errorProvider1.SetError(txtDependantName, "Name should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtDependantName, "");
            }


            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool EmpHistoryValidator()
        {
            bool flag = true;
            //Company Validator
            if (txtCompanyName.Text == "")
            {
                txtCompanyName.Focus();
                errorProvider1.SetError(txtCompanyName, "Organization / Company name is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtCompanyName, "");
                
            }

            //Department Validator
            if (txtHisotyDept.Text == "")
            {
                flag = false;
                txtHisotyDept.Focus();
                errorProvider1.SetError(txtHisotyDept, "Department should not be left blank!");
            }
            else
            {
                errorProvider1.SetError(txtHisotyDept, "");
                
            }

            // Designation Validator
            if (txtHistoryDesignation.Text == "")
            {
                flag = false;
                txtHistoryDesignation.Focus();
                errorProvider1.SetError(txtHistoryDesignation, "Designation should not be left blank!");
            }
            else
            {
                errorProvider1.SetError(txtHistoryDesignation, "");
            }
            //Company Location
            if (txtHistoryLocation.Text == "")
            {
                txtHistoryLocation.Focus();
                flag = false;
                errorProvider1.SetError(txtHistoryLocation, "Work Location is missing!");
            }
            else
            {
                errorProvider1.SetError(txtHistoryLocation, "");
            }
            //Company Salary
            if (txtlastSalary.Text == "")
            {
                txtlastSalary.Focus();
                flag = false;
                errorProvider1.SetError(txtlastSalary, "Please put Salary Amount here.");
            }
            else
            {
                errorProvider1.SetError(txtlastSalary, "");
            }


            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool BldRelativeValidator()
        {
            bool flag = true;
            //Relation Validator
            if (txtBRelativeRelation.Text == "")
            {
                txtBRelativeRelation.Focus();
                errorProvider1.SetError(txtBRelativeRelation, "Relationship with Blood Relative is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtBRelativeRelation, "");

            }
            //CNIC Validator
            if (txtBRelCNIC.Text == "     -       -")
            {
                txtBRelCNIC.Focus();
                errorProvider1.SetError(txtBRelCNIC, "CNIC should not be left blank!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtBRelCNIC, "");

            }
            //Relative Name Validator
            if (txtBRelativeName.Text == "")
            {

                txtBRelativeName.Focus();
                errorProvider1.SetError(txtBRelativeName, "Relative Name should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBRelativeName, "");
            }

            
            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool QualificationValidator()
        {
           bool flag = true;
           
            //Year Validator
            if (cbPassingYear.Text == "")
            {

                cbPassingYear.Focus();
                errorProvider1.SetError(cbPassingYear, "Select Passing Year!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(cbPassingYear, "");
            }

            //Institute Name Validator
            if (txtQualificationInstitute.Text == "")
            {
                txtQualificationInstitute.Focus();
                errorProvider1.SetError(txtQualificationInstitute, "Insititution name is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtQualificationInstitute, "");

            }
            //Major Validator
            if (txtQualificationMajor.Text == "")
            {
                txtQualificationMajor.Focus();
                errorProvider1.SetError(txtQualificationMajor, "Subjects can not be left blank!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtQualificationMajor, "");

            }
            //QualificationDivison Validator
            if (txtQualificationDivision.Text == "")
            {

                txtQualificationDivision.Focus();
                errorProvider1.SetError(txtQualificationDivision, "Division should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtQualificationDivision, "");
            }


            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool BeneficiaryValidator()
        {
           
            bool flag = true;
            //Share % Validator
            if (txtBeneficiaryShare.Text == "")
            {
                txtBeneficiaryShare.Focus();
                errorProvider1.SetError(txtBeneficiaryShare, "Share % is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtBeneficiaryShare, "");

            }
            //CNIC Validator
            if (txtBeneficiaryCNIC.Text == "     -       -")
            {
                txtBeneficiaryCNIC.Focus();
                errorProvider1.SetError(txtBeneficiaryCNIC, "CNIC should not be left blank!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtBRelCNIC, "");

            }
            //Beneficiary Name Validator
            if (txtBeneficiaryName.Text == "")
            {

                txtBeneficiaryName.Focus();
                errorProvider1.SetError(txtBeneficiaryName, "Nominee Name should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBeneficiaryName, "");
            }

            //Beneficiary Relation Validator
            if (txtBeneficiaryRelation.Text == "")
            {

                txtBeneficiaryRelation.Focus();
                errorProvider1.SetError(txtBeneficiaryRelation, "Beneficiary Relationship is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBeneficiaryRelation, "");
            }


            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool EmpStatusValidator()
        {

            bool flag = true;
            //Location Validator
            if (cbEmpLocation.Text == "")
            {
                cbEmpLocation.Focus();
                errorProvider1.SetError(cbEmpLocation, "Location is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(cbEmpLocation, "");

            }

            //Emp Grade Validator
            //if (cbEmployeeGrade.Text == "" && cbEmployeeGrade.Enabled==true)
            //{

            //    cbEmployeeGrade.Focus();
            //    errorProvider1.SetError(cbEmployeeGrade, "Employee Assigned Grade is required!");
            //    flag = false;
            //}
            //else
            //{
            //    errorProvider1.SetError(cbEmployeeGrade, "");
            //}

            //Date of Joining Validator
            if (dtJoinDate.Text == "")
            {

                dtJoinDate.Focus();
                errorProvider1.SetError(dtJoinDate, "Joining Date is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(dtJoinDate, "");
            }

            //Probation Period Validator
            //if (cbProbationPeriod.Text == "")
            //{

            //    cbProbationPeriod.Focus();
            //    errorProvider1.SetError(cbProbationPeriod, "Select Probation period for the Employee!");
            //    flag = false;
            //}
            //else
            //{
            //    errorProvider1.SetError(cbProbationPeriod, "");
            //}
            //Emp Status Validator
            if (cbEmpStatus.Text == "")
            {

                cbEmpStatus.Focus();
                errorProvider1.SetError(cbEmpStatus, "Employee Job Status is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(cbEmpStatus, "");
            }
            //Emp Type Validator
            if (cbEmployeeType.Text == "")
            {

                cbEmployeeType.Focus();
                errorProvider1.SetError(cbEmployeeType, "Employee Type is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(cbEmployeeType, "");
            }

            if (flag == true)
            {
                return true;
            }
            else return false;
        }
        bool BankDetailValidator()
        {

            bool flag = true;
            //Bank Validator
            if (txtBankName.Text == "")
            {
                txtBankName.Focus();
                errorProvider1.SetError(txtBankName, "Bank Name is required!");
                flag = false;
            }
            else
            {

                errorProvider1.SetError(txtBankName, "");

            }
           
            //Branch Code Validator
            if (txtBankBranchCode.Text == "")
            {

                txtBankBranchCode.Focus();
                errorProvider1.SetError(txtBankBranchCode, "Branch Code should not be left blank!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBankBranchCode, "");
            }

            //Bank Account Title Validator
            if (txtBankAccountTitle.Text == "")
            {

                txtBankAccountTitle.Focus();
                errorProvider1.SetError(txtBankAccountTitle, "Bank Account Title is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBankAccountTitle, "");
            }

            //Bank Account Number Validator
            if (txtBankAccountNumber.Text == "")
            {

                txtBankAccountNumber.Focus();
                errorProvider1.SetError(txtBankAccountNumber, "Bank Account Number is required!");
                flag = false;
            }
            else
            {
                errorProvider1.SetError(txtBankAccountNumber, "");
            }


            if (flag == true)
            {
                return true;
            }
            else return false;
        }

        private void btnBrowsePicture_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Title = "Select Image", Filter = "jpeg files(*.jpg)|*.jpg|All files(*.*)|*.*", ValidateNames = true, Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.Image = new Bitmap(ofd.FileName);
                }
            }
        }
        private void SaveImageinDB()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("usp_saveEmployeeImageInRegisteration", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@employeeID", employeeID);
                cmd.Parameters.AddWithValue("@Image", savePhoto(picEmployee));
                cmd.ExecuteNonQuery();

            }
            catch (Exception)
            {
                //myMessageBox msg = new myMessageBox("\nNo Image was selected\nImage not Saved", false);
                //msg.ShowDialog();
            }
            finally
            {
                conn.Close();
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

        public void LoadEmployeeImage()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select EmployeeImage from employee where EmployeeID=" + employeeID, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!DBNull.Value.Equals(reader["EmployeeImage"]))
                    {
                        picEmployee.Image = displayImage((byte[])reader["EmployeeImage"]);
                    }
                }
                reader.Close();
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.Message);
            }
            finally
            {
                conn.Close();
            }
        }


        private void btnAddDependants_Click(object sender, EventArgs e)
        {

            myMessageBox msg;
            if (!DependantValidator())
            {
                msg = new myMessageBox("\nRequired fields are left blank\nPlease complete the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                dependant.Name = txtDependantName.Text;
                dependant.Relationship = txtRelationwithDependant.Text;
                dependant.DateOfBirth = dtDateofBirthOfDependant.Value;
                dependant.CNIC = txtDependantCNIC.Text;

                dependant.SaveUpdateDependant();
                DependantInformationTab();
            }


        }


        public static void FillCombo(ComboBox cb, int type)
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                SqlCommand cmd = new SqlCommand("usp_Master_RegisterationFillCombo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@type", type);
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

        public static void FillCombo(ComboBox cb, int type, int thirdParameter)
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

        private void LoadQualificationYears()
        {
            //Year Section
            DateTime current = DateTime.Now;
            int yearnow = current.Year;

            cbPassingYear.Items.Clear();

            for (int i = yearnow; i >= yearnow - 35; i--)
            {
                cbPassingYear.Items.Add(i);
            }
            
        }

        public void LoadMasterData()
        {
            try
            {
                //Getting Data from Master Table
                
                LoadDataViaMasterTable();
                LoadQualificationYears();

                FillCombo(cbTitle, 1);
                FillCombo(cbRelationOf, 2);
                FillCombo(cbGender, 3);
                FillCombo(cbMaritalStatus, 4);
                FillCombo(cbReligion, 5);
                FillCombo(cbNational, 6, 0);
                FillCombo(cbBloodGroup, 7);
                FillCombo(cbCurrentCountry, 8);
                FillCombo(cbPermCountry, 8);
                FillCombo(cbDomicileProvince, 9);
                FillCombo(cbBloodRelDept, 12);
                FillCombo(cbEmpDepartment, 12);
                FillCombo(cbEmpLocation, 13);
                
                FillCombo(cbQualificationLevel, 14);
                FillCombo(cbEmpStatus, 15);
                FillCombo(cbEmployeeGrade, 16);
                FillCombo(cbProbationPeriod, 17);
                FillCombo(cbEmployeeType, 18);
                

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);

            }
        }

        private void DependantInformationTab()
        {
            //Continuing from the next Tab (!Dependant Information!)
            SqlConnection conn = Connection.FACEIDConnectionString;
            ClearDependantInformation();
            dependant = new EmpDependant(employeeID);
            dependant.LoadDependantInfo();
            dtDependantInfo.AutoGenerateColumns = false;
            dtDependantInfo.DataSource = dependant.dt;
        }

        private void EmploymentHistoryTab()
        {
            //Continuing from the next Tab (!Dependant Information!)
            ClearEmploymentHistory();
            previousJobs = new EmpJobHistory(employeeID);
            previousJobs.LoadEmpHistory();
            dtEmpHistory.AutoGenerateColumns = false;
            dtEmpHistory.DataSource = previousJobs.dt;

        }

        private void BloodRelativesinHospital()
        {
            //Continuing from the next Tab (!Dependant Information!)
            ClearWorkingBloodRelatives();
            bloodRelative = new EmpWorkingRelative(employeeID);
            bloodRelative.LoadBloodRelative();
            dtBloodRelatives.AutoGenerateColumns = false;
            dtBloodRelatives.DataSource = bloodRelative.dt;
        }

        private void EmployeeQualifications()
        {
            //Continuing from the next Tab (!Dependant Information!)
            ClearQualificationDetails();
            qualification = new EmpQualification(employeeID);
            qualification.LoadQualification();
            dtQualifications.AutoGenerateColumns = false;
            dtQualifications.DataSource = qualification.dt;

        }

        private void EmployeeBeneficiaryInfo()
        {
            //Continuing from the next Tab (!Beneficiary Information!)
            ClearBeneficiaryDetails();
            beneficiary = new EmpBeneficiary(employeeID);
            beneficiary.LoadBeneficiary();
            dtBeneficiaryInfo.AutoGenerateColumns = false;
            dtBeneficiaryInfo.DataSource = beneficiary.dt;
        }

        private void btnClearBeneficiaryInfo_Click(object sender, EventArgs e)
        {
            ClearBeneficiaryDetails();
        }

        private void txtEmpID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void picSupervisorSearch_Click(object sender, EventArgs e)
        {
            frmEmployeeSearch form = new frmEmployeeSearch();
            form.ShowDialog();
            supervisorID = Int32.Parse(form.getPinNumber);
            if (supervisorID != 0)
            {
                txtSupervisorID.Text = supervisorID.ToString();
            }
            


        }



        private void cbCurrentCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCurrentCountry.SelectedValue != null)
            {
                if (cbCurrentCountry.SelectedValue.Equals(131))
                {
                    cbCurrentProvince.Enabled = true;
                    FillCombo(cbCurrentProvince, 9);
                    cbCurrentCity.Enabled = true;
                }
                else
                {

                    cbCurrentProvince.Enabled = false;
                    cbCurrentCity.Enabled = false;
                }
            }
        }

        private void cbCurrentProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCurrentProvince.SelectedValue != null)
            {
                if (cbCurrentProvince.SelectedValue.GetType().Name == "Int16")
                {
                    int provinceid = Int32.Parse(cbCurrentProvince.SelectedValue.ToString());
                    FillCombo(cbCurrentCity, 10, provinceid);
                }
            }


        }

        private void cbPermCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPermCountry.SelectedValue != null)
            {
                if (cbPermCountry.SelectedValue.Equals(131))
                {
                    cbPermProvince.Enabled = true;
                    FillCombo(cbPermProvince, 9);
                    cbPermCity.Enabled = true;
                }
                else
                {
                    cbPermProvince.Enabled = false;
                    cbPermCity.Enabled = false;
                }
            }
        }

        private void cbPermProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPermProvince.SelectedValue != null)
            {
                if (cbPermProvince.SelectedValue.GetType().Name == "Int16")
                {
                    int provinceid = Int32.Parse(cbPermProvince.SelectedValue.ToString());
                    FillCombo(cbPermCity, 10, provinceid);
                }
            }
        }

        private void cbDomicileProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDomicileProvince.SelectedValue != null)
            {
                if (cbDomicileProvince.SelectedValue.GetType().Name == "Int16")
                {
                    int provinceid = Int32.Parse(cbDomicileProvince.SelectedValue.ToString());
                    FillCombo(cbDomicileCity, 10, provinceid);
                }
            }
        }

        private void checkDualNational_CheckedChanged(object sender, EventArgs e)
        {
            if (checkDualNational.Checked == true)
            {
                cbNational.SelectedValue = 156;
                lblDualNational.Visible = true;
                cbdualNational.Visible = true;
                FillCombo(cbdualNational, 6, 1);
            }
            else
            {
                lblDualNational.Visible = false;
                cbdualNational.Visible = false;

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Save the values in the class 
            empPersonal.Title = Convert.ToInt32(cbTitle.SelectedValue);
            empPersonal.EmpName = txtName.Text;
            empPersonal.EmpCNIC = txtCNIC.Text;
            empPersonal.CNICIssueDate = dtCNICIssue.Value;
            empPersonal.CNICExpiryDate = dtCNICExpiry.Value;
            empPersonal.RelationOf = Convert.ToInt32(cbRelationOf.SelectedValue);
            empPersonal.FatherOrHusbandName = txtFatherOrHusband.Text;
            empPersonal.FatherOrHusbandCNIC = txtFatherOrHusbandCNIC.Text;
            empPersonal.Gender = Convert.ToInt32(cbGender.SelectedValue);
            empPersonal.DateOfBirth = dtDateOfBirth.Value;
            empPersonal.PlaceOfBirth = txtBirthPlace.Text;
            empPersonal.MaritalStatus = Convert.ToInt32(cbMaritalStatus.SelectedValue);
            empPersonal.Religion = Convert.ToInt32(cbReligion.SelectedValue);
            empPersonal.Nationality = Convert.ToInt32(cbNational.SelectedValue);
            empPersonal.isDualNational = checkDualNational.Checked;
            if (checkDualNational.Checked)
            {
                empPersonal.DualNationality = Convert.ToInt32(cbdualNational.SelectedValue);
            }
            else
            {
                empPersonal.DualNationality = 0;
            }
            empPersonal.BloodGroup = Convert.ToInt32(cbBloodGroup.SelectedValue);
            empPersonal.DomicileProvince = Convert.ToInt32(cbDomicileProvince.SelectedValue);
            empPersonal.DomicileCity = Convert.ToInt32(cbDomicileCity.SelectedValue);
            empPersonal.Contact1 = txtContactMain.Text;
            empPersonal.Contact2 = txtContactOther.Text;
            empPersonal.PMDC_Number = txtPMDCno.Text;
            empPersonal.PMDCExpiryDate = dtPMDCexpiry.Value;
            empPersonal.PNC_Number = txtPNCReg.Text;
            empPersonal.PNCExpiryDate = dtPNCexpiry.Value;
            empPersonal.PresentAddress = txtCurrentAddress.Text;
            empPersonal.PresentCountry = Convert.ToInt32(cbCurrentCountry.SelectedValue);
            if (empPersonal.PresentCountry != 131)
            {
                empPersonal.PresentCity = 0;
                empPersonal.PresentProvince = 0;
            }
            else
            {
                empPersonal.PresentCity = Convert.ToInt32(cbCurrentCity.SelectedValue);
                empPersonal.PresentProvince = Convert.ToInt32(cbCurrentProvince.SelectedValue);
            }
            empPersonal.PermanentAddress = txtPermanentAddress.Text;
            empPersonal.PermanentCountry = Convert.ToInt32(cbPermCountry.SelectedValue);
            if (empPersonal.PermanentCountry != 131)
            {
                empPersonal.PermanentCity = 0;
                empPersonal.PermanentProvince = 0;
            }
            else
            {
                empPersonal.PermanentCity = Convert.ToInt32(cbPermCity.SelectedValue);
                empPersonal.PermanentProvince = Convert.ToInt32(cbPermProvince.SelectedValue);
            }

            empPersonal.EmergencyContactNumber = txtEmergencyNumber.Text;
            empPersonal.EmergencyContactName = txtEmergencyContact.Text;
            empPersonal.EmergencyRelation = txtEmergencyContactRelation.Text;

            if (!MainFieldValidator()) 
            { 
                myMessageBox msg = new myMessageBox("\nIncomplete Employee Information\nPlease fill the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                if (dtCNICExpiry.Value.Date < dtCNICIssue.Value.Date)
                {
                    myMessageBox msg = new myMessageBox("\nCNIC Expiry cant be less than \nCNIC Issue date!", false);
                    msg.ShowDialog();
                    msg.Dispose();
                    dtCNICExpiry.CustomFormat = " ";
                }
                else
                {
                    //Save Data
                    empPersonal.UpdatePersonalInformation();

                    // Image Save
                    SaveImageinDB();

                    myMessageBox msg = new myMessageBox("\nEmployee Information \nSuccessfully Saved!", true);
                    msg.ShowDialog();
                    msg.Dispose();
                    empPersonal.GetPersonalInformation();
                    mainTabContainer.SelectedTab = mainTabContainer.TabPages["pageDependantsInfo"];

                }
                
            }
          
        }

        private void dtDependantInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (employeeID > 1)
                {
                    dependant.DependantID = Convert.ToInt32(dtDependantInfo.Rows[e.RowIndex].Cells[0].Value);
                    txtDependantName.Text = dtDependantInfo.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtRelationwithDependant.Text = dtDependantInfo.Rows[e.RowIndex].Cells[3].Value.ToString();
                    dtDateofBirthOfDependant.Value = Convert.ToDateTime(dtDependantInfo.Rows[e.RowIndex].Cells[2].Value);
                    txtDependantCNIC.Text = dtDependantInfo.Rows[e.RowIndex].Cells[4].Value.ToString();

                    dependant.isDependantUpdate = true;
                    btnAddDependants.Text = "UPDATE DEPENDANT";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        void ClearDependantInformation()
        {
            btnAddDependants.Text = "ADD DEPENDANT";
            if (dependant != null)
            {
                dependant.isDependantUpdate = false;
            }
            txtDependantName.Text = "";
            txtRelationwithDependant.Text = "";
            dtDateofBirthOfDependant.CustomFormat = " ";
            txtDependantCNIC.Text = "";
        }

        void ClearEmploymentHistory()
        {
            btnAddEmpHistory.Text = "ADD EMPLOYMENT HISTORY";
            if (previousJobs != null)
            {
                previousJobs.isJobHistoryUpdate = false;
            }
            txtCompanyName.Text = "";
            txtHisotyDept.Text = "";
            txtHistoryDesignation.Text = "";
            txtlastSalary.Text = "";
            dtServiceFrom.CustomFormat = " ";
            dtServiceTo.CustomFormat = " ";
            txtSeparationReason.Text = "";
            txtHistoryLocation.Text = "";
        }
        private void dtBeneficiaryInfo_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (employeeID > 1)
                {
                    beneficiary.BeneficiaryID = Convert.ToInt32(dtBeneficiaryInfo.Rows[e.RowIndex].Cells[0].Value);
                    txtBeneficiaryName.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtBeneficiaryCNIC.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtBeneficiaryAddress.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[6].Value.ToString();
                    txtBeneficiaryAge.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtBeneficiaryRelation.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtBeneficiaryShare.Text = dtBeneficiaryInfo.Rows[e.RowIndex].Cells[3].Value.ToString();

                    btnAddBeneficiary.Text = "UPDATE BENEFICIARY";
                    beneficiary.isBeneficiaryUpdated = true;
                }
            }
            catch (Exception)
            {

                //MessageBox.Show(ex.Message);
            }

        }
        void ClearBeneficiaryDetails()
        {
            btnAddBeneficiary.Text = "ADD BENEFICIARY";
            if (beneficiary != null)
            {
                beneficiary.isBeneficiaryUpdated = false;
            }

            txtBeneficiaryName.Text = "";
            txtBeneficiaryCNIC.Text = "";
            txtBeneficiaryAddress.Text = "";
            txtBeneficiaryAge.Text = "";
            txtBeneficiaryRelation.Text = "";
            txtBeneficiaryShare.Text = "";

        }

        private void metroButton2_Click_1(object sender, EventArgs e)
        {
            ClearDependantInformation();
        }

        private void btnEmpHistoryClear_Click(object sender, EventArgs e)
        {
            ClearEmploymentHistory();
        }

        private void btnAddEmpHistory_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (!EmpHistoryValidator())
            {
                msg = new myMessageBox("\nRequired fields are left blank\nPlease complete the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                if (dtServiceTo.Value.Date < dtServiceFrom.Value.Date)
                {
                    myMessageBox msg1 = new myMessageBox("\nService end date cant be less \nthan Service start date!", false);
                    msg1.ShowDialog();
                    msg1.Dispose();
                    dtServiceTo.CustomFormat = " ";
                }
                else
                {
                    previousJobs.CompanyName = txtCompanyName.Text;
                    previousJobs.ServiceFrom = dtServiceFrom.Value;
                    previousJobs.ServiceTo = dtServiceTo.Value;
                    previousJobs.Designation = txtHistoryDesignation.Text;
                    previousJobs.Department = txtHisotyDept.Text;
                    previousJobs.Location = txtHistoryLocation.Text;
                    previousJobs.LastSalary = txtlastSalary.Text;
                    previousJobs.SeparationReason = txtSeparationReason.Text;

                    previousJobs.AddUpdateJobHistory();
                    EmploymentHistoryTab();
                }
            }
        }

        private void dtEmpHistory_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (employeeID > 1)
                {
                    previousJobs.JobID = Convert.ToInt32(dtEmpHistory.Rows[e.RowIndex].Cells[0].Value);
                    txtCompanyName.Text = dtEmpHistory.Rows[e.RowIndex].Cells[1].Value.ToString();
                    dtServiceFrom.CustomFormat = "dd/MM/yyyy";
                    dtServiceFrom.Value = Convert.ToDateTime(dtEmpHistory.Rows[e.RowIndex].Cells[2].Value);
                    dtServiceTo.CustomFormat = "dd/MM/yyyy";
                    dtServiceTo.Value = Convert.ToDateTime(dtEmpHistory.Rows[e.RowIndex].Cells[3].Value);
                    txtHistoryDesignation.Text = dtEmpHistory.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtHisotyDept.Text = dtEmpHistory.Rows[e.RowIndex].Cells[5].Value.ToString();
                    txtHistoryLocation.Text = dtEmpHistory.Rows[e.RowIndex].Cells[6].Value.ToString();
                    txtlastSalary.Text = dtEmpHistory.Rows[e.RowIndex].Cells[7].Value.ToString();
                    txtSeparationReason.Text = dtEmpHistory.Rows[e.RowIndex].Cells[8].Value.ToString();

                    previousJobs.isJobHistoryUpdate = true;
                    btnAddEmpHistory.Text = "UPDATE EMPLOYMENT HISTORY";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        private void cbBloodRelDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbBloodRelDept.SelectedValue.GetType().Name == "Int32")
                {
                    int departmentId = Int32.Parse(cbBloodRelDept.SelectedValue.ToString());
                    FillCombo(cbBRelDesignation, 11, departmentId);
                }
            }
            catch (Exception)
            {

            }
            
        }

        private void cbEmpDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
           if (cbEmpDepartment.SelectedValue != null)
            {
                if (cbEmpDepartment.SelectedValue.GetType().Name == "Int32")
                {
                    int departmentId = Int32.Parse(cbEmpDepartment.SelectedValue.ToString());
                    FillCombo(cbEmpDesignation, 11, departmentId);
                }
            }
        }

        private void btnAddEmpRelative_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (!BldRelativeValidator())
            {
                msg = new myMessageBox("\nRequired fields are left blank\nPlease complete the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                bloodRelative.RelativeName = txtBRelativeName.Text;
                bloodRelative.Relationship = txtBRelativeRelation.Text;
                bloodRelative.Department = Convert.ToInt32(cbBloodRelDept.SelectedValue);
                bloodRelative.Designation = Convert.ToInt32(cbBRelDesignation.SelectedValue);
                bloodRelative.CNIC = txtBRelCNIC.Text;

                bloodRelative.AddUpdateBloodRelative();
                BloodRelativesinHospital();
            }
        }

        private void dtBloodRelatives_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (employeeID > 1)
                {
                    bloodRelative.RelativeID = Convert.ToInt32(dtBloodRelatives.Rows[e.RowIndex].Cells[0].Value);
                    txtBRelativeName.Text = dtBloodRelatives.Rows[e.RowIndex].Cells[1].Value.ToString();
                    txtBRelativeRelation.Text = dtBloodRelatives.Rows[e.RowIndex].Cells[2].Value.ToString();
                    cbBloodRelDept.Text = dtBloodRelatives.Rows[e.RowIndex].Cells[3].Value.ToString();
                    cbBRelDesignation.Text= dtBloodRelatives.Rows[e.RowIndex].Cells[4].Value.ToString();
                    txtBRelCNIC.Text = dtBloodRelatives.Rows[e.RowIndex].Cells[5].Value.ToString();

                    bloodRelative.isRelativeBeingUpdated = true;
                    btnAddEmpRelative.Text = "UPDATE BLOOD RELATIVE";
                }
            }
            catch (Exception)
            {

                //MessageBox.Show(ex.Message);
            }

        }
        void ClearWorkingBloodRelatives()
        {
            btnAddEmpRelative.Text = "ADD BLOOD RELATIVE";
            if (bloodRelative != null)
            {
                bloodRelative.isRelativeBeingUpdated = false;
            }
            
            txtBRelativeName.Text = "";
            txtBRelativeRelation.Text = "";
            txtBRelCNIC.Text = "";
            cbBloodRelDept.SelectedValue = 0;
            cbBRelDesignation.SelectedValue = 0;

        }
        private void btnClearBloodRelative_Click(object sender, EventArgs e)
        {
            ClearWorkingBloodRelatives();
        }


        private void ClearQualificationDetails()
        {
            btnEmpAddqualification.Text = "ADD \nQUALIFICATION";
            btnEmpAddqualification.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            if (qualification != null)
            {
                qualification.isQualificationUpdate = false;
            }
            

            txtQualificationInstitute.Text = "";
            txtQualificationDivision.Text = "";
            txtQualificationMajor.Text = "";
            txtOtherQualification.Text = "";
            cbQualificationLevel.SelectedIndex = -1;
            cbPassingYear.SelectedIndex = -1;

        }
        private void btnQualificationClear_Click(object sender, EventArgs e)
        {
            ClearQualificationDetails();

        }

        private void dtQualifications_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (employeeID >= 1)
                {
                    qualification.QualificationID = Convert.ToInt32(dtQualifications.Rows[e.RowIndex].Cells[0].Value);
                    txtQualificationInstitute.Text = dtQualifications.Rows[e.RowIndex].Cells[1].Value.ToString();
                    cbQualificationLevel.Text = dtQualifications.Rows[e.RowIndex].Cells[2].Value.ToString();
                    txtQualificationMajor.Text = dtQualifications.Rows[e.RowIndex].Cells[3].Value.ToString();
                    txtQualificationDivision.Text = dtQualifications.Rows[e.RowIndex].Cells[4].Value.ToString();
                    cbPassingYear.Text = dtQualifications.Rows[e.RowIndex].Cells[5].Value.ToString();
                    
                    if (dtQualifications.Rows[e.RowIndex].Cells[6].Value == null)
                    {

                    }else
                    {
                        qualification.OtherQualification = txtOtherQualification.Text = dtQualifications.Rows[e.RowIndex].Cells[6].Value.ToString();
                    }
                    
                    qualification.isQualificationUpdate = true;
                    btnEmpAddqualification.Text = "UPDATE \nQUALIFICATION";
                    btnEmpAddqualification.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                }
            }
            catch (Exception)
            {

                //MessageBox.Show(ex.Message);
            }

        }

        private void btnEmpAddqualification_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (!QualificationValidator())
            {
                msg = new myMessageBox("\nRequired fields are left blank\nPlease complete the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                qualification.InstituteName = txtQualificationInstitute.Text;
                qualification.QualificationLevel = cbQualificationLevel.SelectedValue.ToString();
                qualification.Major = txtQualificationMajor.Text;
                qualification.Division = txtQualificationDivision.Text;
                qualification.PassingYear = cbPassingYear.Text;
                qualification.OtherQualification = txtOtherQualification.Text;

                qualification.AddQualification();
                EmployeeQualifications();
            }
        }

        private void btnAddBeneficiary_Click(object sender, EventArgs e)
        {
            myMessageBox msg;
            if (!BeneficiaryValidator())
            {
                msg = new myMessageBox("\nRequired fields are left blank\nPlease complete the form!", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                beneficiary.BeneficiaryName = txtBeneficiaryName.Text;
                beneficiary.CNIC = txtBeneficiaryCNIC.Text;
                beneficiary.Address = txtBeneficiaryAddress.Text;
                beneficiary.Age = Convert.ToInt16(txtBeneficiaryAge.Text);
                beneficiary.Relationship = txtBeneficiaryRelation.Text;
                beneficiary.Share = Convert.ToInt16(txtBeneficiaryShare.Text);

                beneficiary.AddUpdateBeneficiary();
                EmployeeBeneficiaryInfo();
            }
        }

        private void radioNewPosition_CheckedChanged(object sender, EventArgs e)
        {
            if (radioNewPosition.Checked)
            {
                panelReplace.BackColor = Color.Transparent;
                panelReplace.BorderStyle = System.Windows.Forms.BorderStyle.None;
                lblReplaceID.BackColor = Color.White;
                lblReplaceName.BackColor = Color.White;
                lblReplaceDept.BackColor = Color.White;
                lblReplaceDesignation.BackColor = Color.White;


                txtReplacedEmployeeID.Enabled = false;
                txtReplaceEmployeeName.Enabled = false;
                txtReplaceEmpDesignation.Enabled = false;
                txtReplaceEmpDept.Enabled = false;
                picXEmpSearch.Enabled = false;
                txtReplacedEmployeeID.Text = "";
                txtReplaceEmployeeName.Text = "";
                txtReplaceEmpDesignation.Text = "";
                txtReplaceEmpDept.Text = "";
                picXEmpSearch.Text = "";

            }
            else
            {
                lblReplaceID.Size = new Size(50, 15);
                panelReplace.BackColor = Color.Azure;
                panelReplace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                lblReplaceID.BackColor = Color.Azure;
                lblReplaceName.BackColor = Color.Azure;
                lblReplaceDept.BackColor = Color.Azure;
                lblReplaceDesignation.BackColor = Color.Azure;



                txtReplacedEmployeeID.Enabled = true;
                txtReplaceEmployeeName.Enabled = true;
                txtReplaceEmpDesignation.Enabled = true;
                txtReplaceEmpDept.Enabled = true;
                picXEmpSearch.Enabled = true;

            }
        }

        private void txtlastSalary_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtPassingYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBeneficiaryShare_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void txtBeneficiaryAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar))
            {

            }
            else e.Handled = e.KeyChar != (char)Keys.Back;
        }

        private void cbEmpStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbEmpStatus.Text != "ABSCONDER" && cbEmpStatus.Text != "NOT JOINED" && cbEmpStatus.Text != "DEATH")
            {
                if (cbEmpStatus.Text == "ON-DUTY")
                {
                    metroLabel41.Text = " ";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }
                else
                {
                    dtEmpStatusTime.Enabled = true;
                    dtEmpStatusTime.Visible = true;
                }

                if (cbEmpStatus.Text == "RETIRED")
                {
                    metroLabel41.Text = "DATE OF\nRETIREMENT";
                    metroLabel41.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    metroLabel41.Location = new System.Drawing.Point(295, 334);
                }

                if (cbEmpStatus.Text == "RESIGNED")
                {
                    metroLabel41.Text = "DATE OF\nRESIGNATION";
                    metroLabel41.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    metroLabel41.Location = new System.Drawing.Point(290, 334);
                }

                if (cbEmpStatus.Text == "TERMINATED")
                {
                    metroLabel41.Text = "DATE OF\nTERMINATION";
                    metroLabel41.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    metroLabel41.Location = new System.Drawing.Point(288, 334);
                }
            }
            else
            {
                if (cbEmpStatus.Text == "ABSCONDER")
                {
                    metroLabel41.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }


                if (cbEmpStatus.Text == "DEATH")
                {
                    metroLabel41.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }

                if (cbEmpStatus.Text == "NOT JOINED")
                {
                    metroLabel41.Text = "";
                    dtEmpStatusTime.Enabled = false;
                    dtEmpStatusTime.Visible = false;
                }

            }


        }

        private void cbEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbEmployeeType.Text == "DAILY WAGES" || cbEmployeeType.Text == "Daily Wages")
            {
                cbProbationPeriod.Visible = false;
                dtConfirmationDate.Visible = false;
                metroLabel73.Visible = false;
                metroLabel74.Visible = false;
                
                groupBox2.Enabled = false;
                groupBox2.Visible = false;
            }
            else
            {
                
                if (cbEmployeeType.Text == "CONTRACT" || cbEmployeeType.Text == "Contract")
                {
                    groupBox2.Enabled = true;
                    groupBox2.Visible = true;
                    dtContractStart.Enabled = true;
                    dtContractStart.Visible = true;
                    dtContractEnd.Enabled = true;
                    dtContractEnd.Visible = true;
                    cbProbationPeriod.Visible = false;
                    dtConfirmationDate.Visible = false;
                    cbEmployeeGrade.Enabled = false;
                    metroLabel73.Visible = false;
                    metroLabel74.Visible = false;
                }
                else
                {
                    cbEmployeeGrade.Enabled = true;
                    groupBox2.Enabled = false;
                    groupBox2.Visible = false;
                    dtContractStart.Enabled = false;
                    dtContractStart.Visible = false;
                    dtContractEnd.Enabled = false;
                    dtContractEnd.Visible = false;
                    cbProbationPeriod.Visible = true;
                    dtConfirmationDate.Visible = true;
                    metroLabel73.Visible = true;
                    metroLabel74.Visible = true;
                }
            }

            
        }


        private void picXEmpSearch_Click(object sender, EventArgs e)
        {
            frmEmployeeSearch form = new frmEmployeeSearch();
            form.ShowDialog();
            supervisorID = Int32.Parse(form.getPinNumber);
            txtReplacedEmployeeID.Text = supervisorID.ToString();
            txtReplaceEmployeeName.Text = form.getEmpName;
            txtReplaceEmpDesignation.Text = form.getEmpDesignation;
            txtReplaceEmpDept.Text = form.getEmpDept;
        }

        private void txtReplacedEmployeeID_TextChanged(object sender, EventArgs e)
        {
            if (txtReplacedEmployeeID.Text == "0")
            {
                txtReplacedEmployeeID.Text = "";
                radioNewPosition.Checked = true;
            }
        }

        private void txtSupervisorID_TextChanged(object sender, EventArgs e)
        {
            if (txtSupervisorID.Text == "0")
            {
                txtSupervisorID.Text = "";
            }

            if (txtSupervisorID.Text.Length >= 2)
            {
                try
                {
                    status.EmpManagerID = Convert.ToInt32(txtSupervisorID.Text);
                    status.GetManagerDetails();
                    lblSupervisorName.Text = status.ManagerName;
                    lblSupervisorDesignation.Text = status.ManagerDesignation;
                }
                catch (Exception msg)
                {
                    MessageBox.Show(msg.Message);
                }

            }
        }

        private void btnSaveEmpBanking_Click(object sender, EventArgs e)
        {
            if (!BankDetailValidator())
            {
                myMessageBox msg = new myMessageBox("\n\tIncomplete Banking Details", false);
                msg.ShowDialog();
                msg.Dispose();
            }
            else
            {
                status.BankName = txtBankName.Text;
                status.BranchName = txtBankBranchName.Text;
                status.BranchCode = txtBankBranchCode.Text;
                status.BankAccountTitle = txtBankAccountTitle.Text;
                status.BankAccountNumber = txtBankAccountNumber.Text;
                status.SaveEmpBankDetails();
                myMessageBox msg = new myMessageBox("\nBanking Information \nSuccessfully Saved!", true);
                msg.ShowDialog();
                msg.Dispose();

            }
        }

        private void LoadDataViaMasterTable()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("select AutoGenerateEmpID, SaveStatusInEmp from tblLeaveMaster", conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    autoGenerateEMPID = Convert.ToBoolean(reader["AutoGenerateEmpID"]);
                    saveStatusIDinEmployee = Convert.ToBoolean(reader["SaveStatusInEmp"]);
                }

                conn.Close();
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

        private void btnSaveEmpStatus_Click(object sender, EventArgs e)
        {
            //Employee Table Values
            status.SaveInEmployeeTable = saveStatusIDinEmployee;
            status.EmpDepartment = Convert.ToInt32(cbEmpDepartment.SelectedValue);
            status.EmpDesignation = Convert.ToInt32(cbEmpDesignation.SelectedValue);
            if (txtSupervisorID.Text == "")
            {
                status.EmpManagerID = -1;
            }
            else
            {
                status.EmpManagerID = Convert.ToInt32(txtSupervisorID.Text);
            }
            
            status.LocationID = Convert.ToInt32(cbEmpLocation.SelectedValue);
            status.JoiningDate = dtJoinDate.Value;
            status.EmpTypeIDNew = Convert.ToInt32(cbEmployeeType.SelectedValue);

            //EmployeeRegDetails Table Values
            if (cbEmployeeGrade.Enabled == false)
            {
                status.GradeID = -1;
            }
            else
            {
                status.GradeID = Convert.ToInt32(cbEmployeeGrade.SelectedValue);
            }
            
            status.isNewHiring = Convert.ToBoolean(radioNewPosition.Checked);
            status.isReplacement = Convert.ToBoolean(radioReplacement.Checked);
            status.ProbationPeriodID = Convert.ToInt32(cbProbationPeriod.SelectedValue);
            status.ConfirmationDate = Convert.ToDateTime(dtConfirmationDate.Value);
            status.EmpStatusID = Convert.ToInt32(cbEmpStatus.SelectedValue);
            status.DateOfStatusChange = Convert.ToDateTime(dtEmpStatusTime.Value);
            status.Email = txtEmpEmail.Text;
            status.ContractStarts = Convert.ToDateTime(dtContractStart.Value);
            status.ContractEnds = Convert.ToDateTime(dtContractEnd.Value);

            //ReplacementHiringDetails Table Values                        
            status.ExEmpID = txtReplacedEmployeeID.Text;
            status.ExEmployeeName = txtReplaceEmployeeName.Text;
            status.ExEmpDept = txtReplaceEmpDept.Text;
            status.ExEmpDesignation = txtReplaceEmpDesignation.Text;

            switch (status.EmpTypeIDNew)
            {

                case 1:
                    status.EmpTypeIDOld = 5;
                    break;

                case 2:
                    status.EmpTypeIDOld = 5;
                    break;
                case 3:
                    status.EmpTypeIDOld = 7;
                    break;

                case 4:
                    status.EmpTypeIDOld = 6;
                    break;

                default:
                    status.EmpTypeIDOld = null;
                    break;
            }
            if (status.EmpStatusID != 1)
            {
                switch (status.EmpStatusID)
                {
                    case 2:
                        status.EmpTypeIDOld = 1;
                        break;
                    case 3:
                        status.EmpTypeIDOld = 4;
                        break;

                    case 4:
                        status.EmpTypeIDOld = 2;
                        break;

                    default:
                        status.EmpTypeIDOld = 4;
                        break;
                }
            }
         

            if (radioReplacement.Checked == true)
            {
                if (txtReplacedEmployeeID.Text == "" || txtReplacedEmployeeID.Text == null)
                {
                    myMessageBox replacemsg = new myMessageBox("\nPlease Provide Ex-Employee\nTo proceed further", false);
                    replacemsg.ShowDialog();
                    replacemsg.Dispose();
                }
                else
                {
                    if (EmpStatusValidator()) 
                    {
                        status.SaveEmpStatus();
                        myMessageBox msg = new myMessageBox("\nEmployee Status Information \nSuccessfully Saved!", true);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    else
                    {
                        myMessageBox msg = new myMessageBox("\nForm contains incomplete Data\nInformation will not be saved!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }

                }
            }
            else
            {
                if (dtContractEnd.Value.Date < dtContractStart.Value.Date)
                {
                    myMessageBox msg = new myMessageBox("\nContract end date cant be less \nthan Contract begin date!", false);
                    msg.ShowDialog();
                    msg.Dispose();
                    dtContractEnd.CustomFormat = " ";
                }
                else
                {
                    if (EmpStatusValidator())
                    {
                        status.SaveEmpStatus();
                        myMessageBox msg = new myMessageBox("\nEmployee Status Information \nSuccessfully Saved!", true);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                    else
                    {
                        myMessageBox msg = new myMessageBox("\nForm contains incomplete Data\nInformation will not be saved!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                    }
                        
                }
                
            }

        }

        private void cbQualificationLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbQualificationLevel.Text == "OTHER")
            {
                txtOtherQualification.Enabled = true;
                txtOtherQualification.Visible = true;
            }
            else
            {
                txtOtherQualification.Enabled = false;
                txtOtherQualification.Visible = false;
            }
        }

        private void DateTimeCommon_ValueChanged_1(object sender, EventArgs e)
        {
            object NULL = null;
            DateTimePicker dt = sender as DateTimePicker;
            if (cbEmployeeType.SelectedValue != NULL)
            {
                if (cbEmployeeType.SelectedValue.ToString() == "3")
                {
                    dtContractStart.Value = dt.Value;
                }
            }
            switch (dt.Name)
            {
                case "dtCNICExpiry":
                    if (dt.Value.Date < dtCNICIssue.Value.Date)
                    {
                        myMessageBox msg = new myMessageBox("\nCNIC Expiry cant be less than \nCNIC Issue date!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        dt.CustomFormat = " ";
                    }
                    break;
                case "dtServiceTo":
                    if (dt.Value.Date < dtServiceFrom.Value.Date)
                    {
                        myMessageBox msg = new myMessageBox("\nService end date cant be less \nthan Service start date!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        dt.CustomFormat = " ";
                    }
                    break;
                case "dtContractEnd":
                    if (dt.Value.Date < dtContractStart.Value.Date)
                    {
                        myMessageBox msg = new myMessageBox("\nContract end date cant be less \nthan Contract begin date!", false);
                        msg.ShowDialog();
                        msg.Dispose();
                        dt.CustomFormat = " ";
                    }
                    break;
            }

            if (dt.Value != DateTime.Today.Date)
            {
                dt.CustomFormat = "dd/MM/yyyy";

            }

        }

        private void DateTimeCommon_KeyDown(object sender, KeyEventArgs e)
        {
            DateTimePicker dt = sender as DateTimePicker;
            if ((e.KeyCode == Keys.Back) || (e.KeyCode == Keys.Delete))
            {
                dt.CustomFormat = " ";
            }
        }

        private void cbProbationPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(employeeID > 0 && cbProbationPeriod.SelectedValue != null)
            {
                string whatvalue = cbProbationPeriod.SelectedValue.ToString();
                switch (whatvalue)
                {
                    case "1":
                        dtConfirmationDate.Value = dtJoinDate.Value;
                        dtConfirmationDate.Value = dtConfirmationDate.Value.AddMonths(3);
                        break;
                    case "2":
                        dtConfirmationDate.Value = dtJoinDate.Value;
                        dtConfirmationDate.Value = dtConfirmationDate.Value.AddMonths(6);
                        break;
                    case "3":
                        dtConfirmationDate.Value = dtJoinDate.Value;
                        dtConfirmationDate.Value = dtConfirmationDate.Value.AddYears(1);
                        break;
                    case "4":
                        dtConfirmationDate.Value = dtJoinDate.Value;
                        dtConfirmationDate.Value = dtConfirmationDate.Value.AddYears(2);
                        break;

                }
            }
        }

        private void btnNext_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.PageUp)
            {
                MessageBox.Show("Page Up pressed");
            }
        }

        private void DeleteOn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (sender== dtDependantInfo && dtDependantInfo.Columns[e.ColumnIndex].Name== "DeleteDependant")
            {
                //qualificationID = Convert.ToInt32(dtQualifications.Rows[e.RowIndex].Cells[0].Value);
                if (MessageBox.Show("Are you sure you want to Delete this Record?","Delete Dependant Information",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {
                    dependant.DependantID = Convert.ToInt32(dtDependantInfo.Rows[e.RowIndex].Cells[0].Value);
                    dependant.DeleteDependant();
                    DependantInformationTab();
                }
            }

            if (sender == dtEmpHistory && dtEmpHistory.Columns[e.ColumnIndex].Name == "DeleteCompany")
            {
                if (MessageBox.Show("Are you sure you want to Delete this Record?", "Delete Employment History", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    previousJobs.JobID = Convert.ToInt32(dtEmpHistory.Rows[e.RowIndex].Cells[0].Value);
                    previousJobs.DeleteJob();
                    EmploymentHistoryTab();
                }
            }

            if (sender == dtBloodRelatives && dtBloodRelatives.Columns[e.ColumnIndex].Name == "DeleteRelativeWork")
            {

                if (MessageBox.Show("Are you sure you want to Delete this Record?", "Delete Working Relative Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bloodRelative.RelativeID = Convert.ToInt32(dtBloodRelatives.Rows[e.RowIndex].Cells[0].Value);
                    bloodRelative.DeleteRelative();
                    BloodRelativesinHospital();
                }
            }

            if (sender == dtQualifications && dtQualifications.Columns[e.ColumnIndex].Name == "DeleteQualification")
            {
                if (MessageBox.Show("Are you sure you want to Delete this Record?", "Delete Qualification Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    qualification.QualificationID = Convert.ToInt32(dtQualifications.Rows[e.RowIndex].Cells[0].Value);
                    qualification.DeleteQualification();
                    EmployeeQualifications();
                }
            }

            if (sender == dtBeneficiaryInfo && dtBeneficiaryInfo.Columns[e.ColumnIndex].Name == "DeleteBeneficiary")
            {

                if (MessageBox.Show("Are you sure you want to Delete this Record?", "Delete Beneficiary Information", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    beneficiary.BeneficiaryID = Convert.ToInt32(dtBeneficiaryInfo.Rows[e.RowIndex].Cells[0].Value);
                    beneficiary.DeleteBeneficiary();
                    EmployeeBeneficiaryInfo();
                }
            }
        }
    }
}