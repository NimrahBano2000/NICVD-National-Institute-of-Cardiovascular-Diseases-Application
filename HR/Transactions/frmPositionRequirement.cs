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
    public partial class frmPositionRequirement : FormExtention
    {
        int _menuID = Utilities.UserMenu.PositionRequired;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        PositionRequirements position = new PositionRequirements();
        PositionRequirementsDB positionDB = new PositionRequirementsDB();

        public frmPositionRequirement()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmPositionRequirement(int menuID)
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
            cmbQualification.SelectedIndex = -1;
            cmbDiploma.SelectedIndex = -1;
            cmbCertification.SelectedIndex = -1;
            cmbGrade.SelectedValue = 0;
            cmbDesignation.SelectedValue = 0;
            cmbDepartment.SelectedValue = 0;
            cmbEmploymentType.SelectedValue = 0;
            txtCriteria.Text = String.Empty;
            txtPositions.Text = String.Empty;
            
            cmbQualification.CheckedItems.Clear();
            cmbDiploma.CheckedItems.Clear();
            cmbCertification.CheckedItems.Clear();

            bUpdateMode = false;
            chkIsPGPosition.Checked = false;
            ClearControl();
        }

        private void ClearControl()
        {
            ucToolBar2.btnSave.Enabled = false;
            ucToolBar2.btnSavenClose.Enabled = true;
            ucToolBar2.btnDelete.Enabled = false;
           
        }

        //private bool CheckDuplicateItem(string itemname)
        //{
        //    DataTable dt = codeDB.GetAllMasterItemCode(itemName: itemname);
        //    if (dt.Rows.Count > 0)
        //    {
        //        return false;
        //    }
        //    else return true;
        //}

        bool MappDataWithObject()
        {
            try
            {
                if (Convert.ToInt16(cmbDepartment.SelectedValue) <= 0 ||
                    Convert.ToInt16(cmbDesignation.SelectedValue) <= 0 || txtPositions.Text==String.Empty)
                {
                    return false;
                }

                position.DeptID = Convert.ToInt16(cmbDepartment.SelectedValue);
                position.DesignationID = Convert.ToInt16(cmbDesignation.SelectedValue);
                position.EmploymentTypeID = Convert.ToInt16(cmbEmploymentType.SelectedValue);
                position.GradeID = Convert.ToInt16(cmbGrade.SelectedValue);
                position.NoOfPositions = Convert.ToInt16(txtPositions.Text);
                position.Criteria = txtCriteria.Text;
                position.IsPGPosition = chkIsPGPosition.Checked;
                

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
                positionDB.InsertPositionRequirements(position,cmbQualification,cmbDiploma,cmbCertification);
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
                positionDB.UpdatePositionRequirements(position);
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
            Helper.TelerikFillCombo(1, cmbDepartment, 109, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbGrade, 111, m_objUser.BranchID, null, 1);
            Helper.TelerikFillCombo(1, cmbQualification, 112, m_objUser.BranchID);
            Helper.TelerikFillCombo(1, cmbEmploymentType, 115, m_objUser.BranchID,null,1);
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();

            if (m_objUser.CostCenterID == 33)
            {
                chkIsPGPosition.Checked = true;
            }
            else
            {
                chkIsPGPosition.Checked = false;
            }
        }

     
        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

      

     

        private void cmbDepartment_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            try
            {  
                if (cmbDepartment.SelectedIndex > 0)
                {
                    Helper.TelerikFillCombo(1, cmbDesignation, 110, m_objUser.BranchID, cmbDepartment.SelectedValue.ToString(), 1);
                    Helper.TelerikFillCombo(1, cmbDiploma, 114, m_objUser.BranchID,cmbDepartment.SelectedValue.ToString());
                    Helper.TelerikFillCombo(1, cmbCertification, 113, m_objUser.BranchID,cmbDepartment.SelectedValue.ToString());
                }
               
            }
            catch (Exception ex)
            {

                Helper.ErrorMessage(ex);
                
            }
        }

        private void picSearchPosition_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(81);
                //objSecManagerDB.UpdateLov(74, $" where costcenterid not in {storeIDQuery}");
                objRecordSearch.ShowDialog();
                ClearControls();

                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    int posreqID = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    position = positionDB.GetPositionRequirements(posreqID);

                    cmbDepartment.SelectedValue = position.DeptID;
                    cmbDesignation.SelectedValue = position.DesignationID;
                    cmbEmploymentType.SelectedValue = position.EmploymentTypeID;
                    cmbGrade.SelectedValue = position.GradeID;
                    txtPositions.Text = position.NoOfPositions.ToString();
                    txtCriteria.Text = position.Criteria;
                    chkIsPGPosition.Checked = position.IsPGPosition;

                    DataTable qualificationList = positionDB.GetAllPositionQualificationMapping(posReqID: posreqID);
                    DataTable diplomaList = positionDB.GetAllPositionDiplomaMapping(posReqID: posreqID);
                    DataTable certificateList = positionDB.GetAllPositionCertifiacteMapping(posReqID: posreqID);

                    //Getting Qualification Mappings
                    foreach (var qualification in cmbQualification.Items)
                    {
                        for (int i = 0; i < qualificationList.Rows.Count; i++)
                        {
                            if (qualificationList.Rows[i]["QualificationID"].ToString() == qualification.Value.ToString())
                            {
                                cmbQualification.SelectedValue = qualification.Value;

                            }
                        }
                    }

                    //Getting Certificate Mappings
                    foreach (var certification in cmbCertification.Items)
                    {
                        for (int i = 0; i < diplomaList.Rows.Count; i++)
                        {
                            if (diplomaList.Rows[i]["DiplomaID"].ToString() == certification.Value.ToString())
                            {
                                cmbCertification.SelectedValue = certification.Value;

                            }
                        }
                    }

                    //Getting Diploma Mappings
                    foreach (var diploma in cmbDiploma.Items)
                    {
                        for (int i = 0; i < certificateList.Rows.Count; i++)
                        {
                            if (certificateList.Rows[i]["CertificateID"].ToString() == diploma.Value.ToString())
                            {
                                cmbDiploma.SelectedValue = diploma.Value;

                            }
                        }
                    }

                    
                    bUpdateMode = true;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }
    }
}
