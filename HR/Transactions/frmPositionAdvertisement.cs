using System;
using System.Collections.Generic;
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
    public partial class frmPositionAdvertisement : FormExtention
    {
        int _menuID = Utilities.UserMenu.HRAdvertisements;
        private byte isPG = 0;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public UserDB objUserDB = new UserDB();
        public static bool IsLoaded = false;
        private string posreqID;
        //PositionRequirements position = new PositionRequirements();
        HRMasterData hrData = new HRMasterData();
        HRHRMasterDataDB HRDB = new HRHRMasterDataDB();
        private int AdValidityDays = 0;
        PositionRequirementsDB positionDB = new PositionRequirementsDB();
        private List<string> PositionInAdvertisement = new List<string>();
        private List<DataRow> PositionsListList=new List<DataRow>();
        private Advertisement advert = new Advertisement();
        AdvertisementDB adDB = new AdvertisementDB();

        public frmPositionAdvertisement()
        { 
            InitializeComponent();
            InitializeFromExtention(_menuID, pnlUCToolBar);

        }

        public frmPositionAdvertisement(int menuID)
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
           
            cmbNewspaper.SelectedIndex = -1;
            cmbNewspaper.CheckedItems.Clear();
            dgvPO.Rows.Clear();
            txtAdvetisementNo.Text = string.Empty;
            dgvPO.DataSource = null;
            PositionInAdvertisement.Clear();
            bUpdateMode = false;
          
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

        //bool MappDataWithObject()
        //{
        //    try
        //    {
        //        if (Convert.ToInt16(cmbDepartment.SelectedValue) <= 0 ||
        //            Convert.ToInt16(cmbDesignation.SelectedValue) <= 0 || txtPositions.Text==String.Empty)
        //        {
        //            return false;
        //        }

        //        position.DeptID = Convert.ToInt16(cmbDepartment.SelectedValue);
        //        position.DesignationID = Convert.ToInt16(cmbDesignation.SelectedValue);
        //        position.EmploymentTypeID = Convert.ToInt16(cmbEmploymentType.SelectedValue);
        //        position.GradeID = Convert.ToInt16(cmbGrade.SelectedValue);
        //        position.NoOfPositions = Convert.ToInt16(txtPositions.Text);
        //        position.Criteria = txtCriteria.Text;
        //        position.IsPGPosition = chkIsPGPosition.Checked;


        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e);
        //       return false;
        //    }

        //}

        public bool Save()
        {
            //if (MappDataWithObject())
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
            //else 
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
                //positionDB.InsertPositionRequirements(position,cmbQualification,cmbDiploma,cmbNewspaper);
                DataTable dt = Helper.ExportGridViewToTable(dgvPO);
                
                adDB.InsertAdvertisement(advert,cmbNewspaper,dt);
                dt = null;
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
           
            Helper.TelerikFillCombo(1, cmbNewspaper, 120, m_objUser.BranchID);
            
        }

        private void frmBinCard_Load(object sender, EventArgs e)
        {
            try
            {

                IsLoaded = true;
                BindCombos();
                if (m_objUser.CostCenterID == 38)
                {
                    isPG = 1;
                } else if (m_objUser.CostCenterID == 37)
                {
                    isPG = 0;
                }
                hrData = HRDB.GetHRMasterData("AdValidityDays");
                AdValidityDays = Convert.ToInt32(hrData.Value);
                dtAdStart.Value = DateTime.Now;
                //dtAdClosing.Value = DateTime.Now.AddDays(AdValidityDays);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                
            }
          
        }


    
        private void picSearchPosition_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(83);
                if (isPG==1)
                {
                    objSecManagerDB.UpdateLov(83, $" where isPGPosition = {isPG} and BalancePositions>0");
                }
                else
                {
                    objSecManagerDB.UpdateLov(83, $" where BalancePositions>0");
                }
                
                objRecordSearch.ShowDialog();
                
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    posreqID = objRecordSearch.ReturnColumn;
                   
                    if (PositionInAdvertisement.Contains(objRecordSearch.ReturnColumn))
                    {
                        Helper.CustomMessage(
                            "Position already Exists in the Advertisement, Duplicate positions are not allowed in same Advertisement",
                            "Information", RadMessageIcon.Exclamation);
                    }
                    else
                    {
                        DataTable dt = positionDB.GetAllPositionRequirements(posReqId: posreqID);
                        DataRow row = dt.Rows[0];
                   
                        PositionsListList.Add(row);

                        AddRowInGrid(dgvPO.Rows.Count, row);
                        
                    }
                    
                    
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }

        private void AddRowInGrid(int rowIndex, DataRow datarow)
        {
            try
            {
                var row = dgvPO.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvPO.MasterView);
                var index = dgvPO.Rows.IndexOf(row);

                rowInfo.Cells["Sno"].Value = rowIndex + 1;
                rowInfo.Cells["PosReqId"].Value = datarow["PosReqId"].ToString();
                rowInfo.Cells["DepartmentName"].Value = datarow["DepartmentName"].ToString();
                rowInfo.Cells["Designation"].Value = datarow["Designation"].ToString();
                rowInfo.Cells["ApprovedPositions"].Value = datarow["BalancePositions"].ToString();
                rowInfo.Cells["EmployeementType"].Value = datarow["EmployeementType"].ToString();
                rowInfo.Cells["grade"].Value = datarow["grade"].ToString();
                rowInfo.Cells["AdPositionQty"].Value = 0;//datarow["AdPositionQty"].ToString();
                
                dgvPO.Rows.Insert(index + 1, rowInfo);
                
                PositionInAdvertisement.Add(posreqID);
            }
               
            catch (Exception e)
            {
                Helper.ErrorMessage(e);
            }
        }

        private void dgvPO_CellValueChanged(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if(dgvPO.Rows.Count>0)
                {
                    if (Convert.ToDecimal(dgvPO.Rows[e.RowIndex].Cells["AdPositionQty"].Value) > Convert.ToDecimal(dgvPO.Rows[e.RowIndex].Cells["ApprovedPositions"].Value)
                    || Convert.ToDecimal(dgvPO.Rows[e.RowIndex].Cells["AdPositionQty"].Value) < 0)
                    {
                        if(Convert.ToDecimal(dgvPO.Rows[e.RowIndex].Cells["AdPositionQty"].Value) < 0)
                        {
                            Helper.CustomMessage("Ad Position quantity cant be less than Zero - 0", 
                                "Invalid Approved Position", RadMessageIcon.Exclamation);
                            dgvPO.Rows[e.RowIndex].Cells["AdPositionQty"].Value = 0;
                            return;
                        }
                        else
                        {
                            Helper.CustomMessage(
                                "Ad Position quantity cant be greater than the Approved Position Quantity",
                                "Issue exceed Approved Position", RadMessageIcon.Exclamation);
                            dgvPO.Rows[e.RowIndex].Cells["AdPositionQty"].Value = 0;
                            return;
                        }
                    }
                    
                    
                    
                }

            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
                
            }
        }

        private void dtAdStart_ValueChanged(object sender, EventArgs e)
        {
            try
            {
             
                //TimeSpan difference = dtAdStart.Value - DateTime.Now.Date;
                //if (difference.Days <  0 && dtAdStart.Value.Date !=DateTime.Now.Date)
                if (dtAdStart.Value.Date < DateTime.Now.Date)
                {   
                    Helper.CustomMessage("Back date adds positing is not allowed", 
                        "Not Allowed", RadMessageIcon.Exclamation);
                    
                    dtAdStart.Value = DateTime.Now.Date;
                }

                
                dtAdClosing.Value = dtAdStart.Value.AddDays(AdValidityDays);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
               
            }
        }

        private void picOpenAd_Click(object sender, EventArgs e)
        {
            try
            {
                //frmRecordSearch objRecordSearch = new frmRecordSearch(83);
                //objRecordSearch.ShowDialog();
                //ClearControls();

                //if (objRecordSearch.ReturnColumn != string.Empty)
                //{
                //    DataTable dt = positionDB.GetAllPositionRequirements(posReqId: posreqID);
                //    DataRow row = dt.Rows[0];
               
                //    PositionsListList.Add(row);

                //    DataTable newspaper = positionDB.GetAllPositionDiplomaMapping(posReqID: posreqID);


                //    //Getting NewsPapers Mappings
                //    //foreach (var certification in cmbNewspaper.Items)
                //    //{
                //    //    for (int i = 0; i < diplomaList.Rows.Count; i++)
                //    //    {
                //    //        if (diplomaList.Rows[i]["DiplomaID"].ToString() == certification.Value.ToString())
                //    //        {
                //    //            cmbNewspaper.SelectedValue = certification.Value;

                //    //        }
                //    //    }
                //    //}
                    
                //    AddRowInGrid(dgvPO.Rows.Count, row);
                //    bUpdateMode = true;
                    
                //}
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        }
    }
}
