
using Microsoft.VisualBasic;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterDesignationMapping : FormExtention
    {
        public static bool IsLoaded = false;
        int designationID = 0;
        int deptid = 0;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        DesignationMaster designationMaster = null;
        DesignationMasterDB DesignationMasterDB = new DesignationMasterDB();
        DeptDesignationMapping _deptDesignationMapping = null;
        DeptDesignationMappingDB _deptDesignationMappingDB = new DeptDesignationMappingDB(); 
        bool isDesignationActive;
     

        public frmMasterDesignationMapping()
        {
            InitializeComponent();
        }
        public frmMasterDesignationMapping(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterDesignation_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            Helper.TelerikFillCombo(1, cbDepartment, 109, m_objUser.BranchID, null, 1);
          
            txtApproved.Text = "";

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
        private void frmMasterDesignation_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void Clear()
        {
            txtDesignation.Text = "";
            txtApproved.Text = "";
            txtFilledPositions.Text = "";
            txtVacantPos.Text = "";
            cbDepartment.SelectedIndex = 0;
            //cbDivisions.SelectedIndex = -1;
            btnSave.Text = "Save";
            designationID = 0;
            btnAdd.Text = "Add";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (designationID!=0 && cbDepartment.SelectedIndex > 0)
            {
                if (txtDesignation.Text == "")
                {
                    Helper.CustomMessage("Cant save with blank Designation","Blank",RadMessageIcon.Exclamation);
                }
                else
                {
                    if (cbDepartment.SelectedValue == null || cbDepartment.SelectedValue == (object)0)
                    {
                        Helper.CustomMessage("Department is not selected!","Blank",RadMessageIcon.Exclamation);
                    }
                    else
                    {
                        MappingDepartmentDesignationData();
                        if (CheckDuplicateMapping())
                        {
                            //From here we will update the mapping approved position if it changes.
                           _deptDesignationMappingDB.UpdateDeptDesignationMapping(_deptDesignationMapping);
                            Helper.UpdateMessage("Designation Mapping");
                        }
                        else
                        {
                           // Helper.CustomMessage("Cant save blank Designation","Blank",RadMessageIcon.Exclamation);
                            _deptDesignationMappingDB.InsertDeptDesignationMapping(_deptDesignationMapping);
                            Helper.SaveMessage("Designation Mapping");
                        }

                        Clear();
                    }

                    cbDepartment_SelectedValueChanged(null,null);

                }

            }
        }
        private void MappingDepartmentDesignationData()
        {
            try
            {
                _deptDesignationMapping = new DeptDesignationMapping();
                _deptDesignationMapping.DesignationId = designationID;
                _deptDesignationMapping.DepartmentId = (int)cbDepartment.SelectedValue;
                _deptDesignationMapping.ApprovedPositions = (txtApproved.Text == string.Empty) ? 0 : Convert.ToInt32(txtApproved.Text);

              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
       
        private bool CheckDuplicateDesignations(string designation)
        {
            
            try
            {
                DataTable data = DesignationMasterDB.GetAllDesignationMaster(designation:designation);

                if (data.Rows.Count <= 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
           
        }

        private bool CheckDuplicateMapping()
        {
            
            try
            {
                DataTable data = _deptDesignationMappingDB.GetAllDeptDesignationMapping(departmentId:cbDepartment.SelectedValue, designationId: designationID);
                if (data.Rows.Count > 0)
                {
                    return true;
                }
                return false;
                
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                return false;
            }
          
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            frmRecordSearch objRecordSearch = new frmRecordSearch(135);
            objRecordSearch.ShowDialog();
            Clear();

            if (objRecordSearch.ReturnColumn != string.Empty)
            { 
                designationID =Convert.ToInt32(objRecordSearch.ReturnColumn);
                txtDesignation.Text = objRecordSearch.ReturnColumn1;
                btnAdd.Text = "Update";
            }
            
            
           
        }


        private void cbDepartment_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbDepartment.SelectedIndex > -1)
            {
                try
                {
                   DataTable data = _deptDesignationMappingDB.GetAllDeptDesignationMapping(departmentId: cbDepartment.SelectedValue);
                   dgvDesignations.DataSource = data;

                }
                catch (Exception ex)
                {
                    
                }
                
                    
            }
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtDesignation.Text == "")
            {
                Helper.CustomMessage("Cant save blank Designation","Blank",RadMessageIcon.Exclamation);
            }
            else
            {

                if (CheckDuplicateDesignations(txtDesignation.Text))
                {
                     Helper.CustomMessage("Designation already exist, \nplease search and update","Already Exists", RadMessageIcon.Error);
                }
                else
                {
                    try
                    {

                    DesignationData();
                    if (designationID == 0)
                    {
                        DesignationMasterDB.InsertDesignationMaster(designationMaster);
                        Helper.SaveMessage("Designation");
                        
                    }
                    else
                    {
                        designationMaster.DesignationID = designationID;
                        DesignationMasterDB.UpdateDesignationMaster(designationMaster);
                        Helper.UpdateMessage("Designation");
                    }

                    txtDesignation.Text = "";
                    txtApproved.Text = "";
                    txtFilledPositions.Text = "";
                    txtVacantPos.Text = "";

                    Clear();
                    }
                    catch (Exception ex)
                    {
                        Helper.CustomMessage(ex.Message, caption: "Error");
                    }

                }

            }
        }

        private void DesignationData()
        {
            designationMaster = new DesignationMaster();
            designationMaster.IsActive = chkActive.Checked;
            designationMaster.Designation = txtDesignation.Text;
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void dgvDesignations_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (dgvDesignations.Columns[e.ColumnIndex].Name == "IsActive")
            {
                isDesignationActive = false;
                try
                {
                    int Id = Convert.ToInt32(dgvDesignations.Rows[e.RowIndex].Cells[0].Value);
                    designationID = Convert.ToInt32(dgvDesignations.Rows[e.RowIndex].Cells[1].Value);
                    deptid = Convert.ToInt32(dgvDesignations.Rows[e.RowIndex].Cells[2].Value);
                    isDesignationActive = Convert.ToBoolean(dgvDesignations.Rows[e.RowIndex].Cells[5].Value);
                    
                    MappingDepartmentDesignationData();

                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Designation Mapping", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _deptDesignationMappingDB.ChangeActiveDeptDesignationMapping(_deptDesignationMapping,!isDesignationActive, Id);
                    
                        
                    }
                    else
                    {
                        dgvDesignations.Rows[e.RowIndex].Cells["IsActive"].Value = !isDesignationActive;
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }



    }
        
}
