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

namespace HRMS
{
    public partial class frmCandidateEvaluation : FormExtention
    {
        int _menuID = Utilities.UserMenu.CandidateEvaluation;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private int candidateID = 0;
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        CandidateDB candidateDB = new CandidateDB();
        
        QualificationsDetailDB qualificationsDB = new QualificationsDetailDB();
        EmploymentHistoryDetailDB employmentDB = new EmploymentHistoryDetailDB();

        public frmCandidateEvaluation()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmCandidateEvaluation(int menuID)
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
            candidateID = 0;
            bUpdateMode = false;
            LoadAllCandidates();
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;
           
        }

        public bool Save()
        {
           
            if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, _menuID,
                    m_objUser.BranchID))
            {  
                UpdateCandidateEvaluation();
                //Helper.CustomMessage("Item with same name exists!", "Alert", RadMessageIcon.Exclamation);
         
            }
            else
            {
                return false;
            }
       

            ClearControls();
            return true;
            
        }

        
        private void Update()
        {
            try
            {
                ////codeDB.UpdateMasterItemCode(code);
                //positionDB.UpdatePositionRequirements(position);
                //Helper.UpdateMessage("Position Requirement");

            }

            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        #endregion
      

        public override void BindCombos()
        {
           
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            LoadAllCandidates();
            BindCombos();

            //if (m_objUser.CostCenterID == 33)
            //{
            //    chkIsPGPosition.Checked = true;
            //}
            //else
            //{
            //    chkIsPGPosition.Checked = false;
            //}
        }

     
        private void LoadAllCandidates()
        {
            try
            {
                //Condition for only that department see, their department candidate
                //DataTable dt = candidateDB.GetAllCandidate(isaccepted:0, isrejected:0, DeptID:Helper.DepartmentIDByEmployeeID(m_objUser.EmployeeId));
                DataTable dt = candidateDB.GetAllCandidate(isaccepted:0, isrejected:0);
                if (dt.Rows.Count > 0)
                {
                    dgvEvaluation.DataSource = dt;
                }
            }
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
                
            }
        }

        
       private void dgvEvaluation_CellClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex < 7)
                    {
                        candidateID = Convert.ToInt32(dgvEvaluation.Rows[e.RowIndex].Cells["CandidateID"].Value);

                        DataTable dtEmployment = employmentDB.GetAllEmploymentHistoryDetail(candidateID: candidateID);
                        DataTable dtQualificaiton =qualificationsDB.GetAllQualificationsDetail(candidateID:candidateID);
                        if (dtEmployment.Rows.Count > 0)
                        {
                            dgvEmployement.DataSource = dtEmployment;
                        }
                        else
                        {
                            dgvEmployement.DataSource = null;
                        }

                        if (dtQualificaiton.Rows.Count > 0)
                        {
                            dgvQualification.DataSource = dtQualificaiton;
                        }
                        else
                        {
                            dgvQualification.DataSource = null;
                        }
                    }
                   

                }
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }

       private void UpdateCandidateEvaluation()
        {
            try
            {
                Candidate candidate = new Candidate();
                foreach (GridViewRowInfo dgve in dgvEvaluation.Rows)
                {
                    if (!(Convert.ToBoolean(dgve.Cells["Selected"].Value) && Convert.ToBoolean(dgve.Cells["Rejected"].Value)))
                    {
                        if (Convert.ToBoolean(dgve.Cells["Selected"].Value) || Convert.ToBoolean(dgve.Cells["Rejected"].Value))
                        {
                            candidate.CandidateID = Convert.ToInt32(dgve.Cells["CandidateID"].Value);
                            candidate.IsAccepted= Convert.ToBoolean(dgve.Cells["Selected"].Value);
                            candidate.IsRejected= Convert.ToBoolean(dgve.Cells["Rejected"].Value);

                            candidateDB.UpdateCandidateForInterview(candidate);
                        }
                    }
                    else
                    { 
                        if (Convert.ToBoolean(dgve.Cells["Selected"].Value) && Convert.ToBoolean(dgve.Cells["Rejected"].Value))
                        {
                            Helper.CustomMessage($"Candidate {dgve.Cells["Name"].Value} having CNIC {dgve.Cells["CNIC"].Value} \nwas approved and rejected at the same time, select one option", "Information", RadMessageIcon.Exclamation);
                        }
                    }
                    
                }
                

            }
            catch (Exception exception)
            {
                Helper.ErrorMessage(exception);

            }
        }
    }
}
