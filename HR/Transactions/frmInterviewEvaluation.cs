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
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace HRMS
{
    public partial class frmInterviewEvaluation : FormExtention
    {
        int _menuID = Utilities.UserMenu.InterviewEvaluation;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        Candidate candidate = new Candidate();
        CandidateDB candidateDB = new CandidateDB();
        CandidateEvaluation evaluation = new CandidateEvaluation();
        CandidateEvaluationDB evaluationDB = new CandidateEvaluationDB();

        public frmInterviewEvaluation()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmInterviewEvaluation(int menuID)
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
            evaluation = new CandidateEvaluation();
            ratSpecialSkills.ReadOnly = false;
            ratUnderstanding.ReadOnly = false;
            ratProfessional.ReadOnly = false;
            ratMotivation.ReadOnly = false;
            ratCommunication.ReadOnly = false;
            ratFlexible.ReadOnly = false;
            ratOrganizationalFit.ReadOnly = false;
           
            ratSpecialSkills.Value = 0;
            ratUnderstanding.Value = 0;
            ratProfessional.Value = 0;
            ratMotivation.Value = 0;
            ratCommunication.Value = 0;
            ratFlexible.Value = 0;
            ratOrganizationalFit.Value = 0;
            ratOverAll.Value = 0;
            bUpdateMode = false;

            txtCandidateName.Text = string.Empty;
            txtID.Text = string.Empty;
            cmbPositionApplied.SelectedValue = 0;
            txtFirstMember.Text = string.Empty;
            txtSecondMember.Text = string.Empty;
            txtThirdMember.Text = string.Empty;
            cmbRecommendation.SelectedValue = 0;
            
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
                if (txtSecondMember.Text == String.Empty && txtThirdMember.Text == String.Empty)
                {
                    evaluation.FirstMemberID = m_objUser.UserID;

                }else if (txtThirdMember.Text == String.Empty)
                {
                    evaluation.SecondMemberID = m_objUser.UserID;
                }
                else
                {
                    evaluation.ThirdMemberID = m_objUser.UserID;
                }

                evaluation.CandidateID = Convert.ToInt32(txtID.Text);
                evaluation.SpecialSkills = Convert.ToByte(ratSpecialSkills.Value);
                evaluation.Understanding = Convert.ToByte(ratUnderstanding.Value);
                evaluation.Professional = Convert.ToByte(ratProfessional.Value);
                evaluation.Motivation = Convert.ToByte(ratMotivation.Value);
                evaluation.Communication = Convert.ToByte(ratCommunication.Value);      
                evaluation.Flexibility = Convert.ToByte(ratFlexible.Value);
                evaluation.OrganizationalFit = Convert.ToByte(ratOrganizationalFit.Value);
                evaluation.OverallEvaluation = Convert.ToByte(ratOverAll.Value);
                evaluation.RecommendationID = Convert.ToByte(cmbRecommendation.SelectedValue);
                
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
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
            //Insert statement
            try
            {
                evaluationDB.InsertCandidateEvaluation(evaluation);
                Helper.SaveMessage("Position Requirement");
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
                //codeDB.UpdateMasterItemCode(code);
               // positionDB.UpdatePositionRequirements(position);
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
            Helper.TelerikFillCombo(1, cmbRecommendation, 130, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbPositionApplied, 123, m_objUser.BranchID, null, 1);
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            
           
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
                    candidate = candidateDB.GetCandidate(Convert.ToInt32(txtID.Text));
                    txtCandidateName.Text = candidate.Name;
                    cmbPositionApplied.SelectedValue = candidate.PosReqID;
                    txtFirstMember.Text = m_objUser.EmployeeName;

                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(89);
                objRecordSearch.ShowDialog();
                ClearControls();
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    txtID.Text = objRecordSearch.ReturnColumn;
                    evaluation = evaluationDB.GetCandidateEvaluation(Convert.ToInt32(txtID.Text));
                    candidate = candidateDB.GetCandidate(Convert.ToInt32(txtID.Text));
                    txtCandidateName.Text = candidate.Name;
                    cmbPositionApplied.SelectedValue = candidate.PosReqID;

                    if (evaluation.SecondMemberID == 0 && evaluation.ThirdMemberID == 0)
                    {
                        evaluation.SecondMemberID = m_objUser.UserID;
                        txtSecondMember.Text = m_objUser.EmployeeName;

                    }else if (evaluation.SecondMemberID != 0 && evaluation.ThirdMemberID == 0)
                    {
                        evaluation.ThirdMemberID = m_objUser.UserID;
                        txtThirdMember.Text = m_objUser.EmployeeName;
                    }

                    ratSpecialSkills.ReadOnly = true;
                    ratUnderstanding.ReadOnly = true;
                    ratProfessional.ReadOnly = true;
                    ratMotivation.ReadOnly = true;
                    ratCommunication.ReadOnly = true;
                    ratFlexible.ReadOnly = true;
                    ratOrganizationalFit.ReadOnly = true;
                    ratOverAll.ReadOnly = true;

                    bUpdateMode = true;

                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void ComputerForFinalEvaluation_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double? sum = 0;
                sum = ratSpecialSkills.Value + ratUnderstanding.Value + ratProfessional.Value + ratMotivation.Value +
                      ratCommunication.Value + ratFlexible.Value + ratOrganizationalFit.Value;

                double overall = Convert.ToDouble(sum)/7;

                ratOverAll.Value = overall;

            }
            catch (Exception exception)
            {

                Helper.ErrorMessage(exception);
            }
        }
    }
}
