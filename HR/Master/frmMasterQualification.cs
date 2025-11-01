using HRMS.Master;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Telerik.WinControls;
using Utilities;

namespace HRMS.MasterSetup
{
    public partial class frmMasterQualification : FormExtention
    {
        public static bool IsLoaded = false;
        QualificationMaster _qualification = null;
        QualificationMasterDB _qualificationMasterDB = new QualificationMasterDB();
        
        int educationID;
        bool companyUpdate=false;
        bool isGradeActive;
        List<string> existingValues = new List<string>();
        

        public frmMasterQualification()
        {
            InitializeComponent();
        }
        public frmMasterQualification(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterQualification_Load(object sender, EventArgs e)
        {
            IsLoaded = true;

            LoadQualificationData();
        }

        private void LoadQualificationData()
        {
            DataTable dt = _qualificationMasterDB.GetAllQualificationMaster();
            dtMasterQualification.AutoGenerateColumns = false;
            dtMasterQualification.DataSource = dt;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        

        private void frmMasterQualification_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            txtQualification.Text = "";
            txtQualification.Focus();
            companyUpdate = false;
        }

               

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtQualification.Text == "")
            {
                Helper.CustomMessage("Qualification is not selected!","Blank",RadMessageIcon.Exclamation);
                
            }
            else
            {
                _qualification = new QualificationMaster();
                _qualification.EducationLevel = txtQualification.Text;
                _qualification.EducationID = educationID;

                DataTable duplicate = _qualificationMasterDB.GetAllQualificationMaster(educationLevel:txtQualification.Text);
                
                if (duplicate.Rows.Count>0)
                {
                    Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                }
                else
                {
                    if (companyUpdate)
                    {

                        _qualificationMasterDB.UpdateQualificationMaster(_qualification);
                        Helper.UpdateMessage("Qualification");
                    }
                    else
                    {
                        _qualificationMasterDB.InsertQualificationMaster(_qualification);
                        Helper.SaveMessage("Qualification");
                   
                    }

                    btnClear_Click(null,null);
                }

                
            }

            LoadQualificationData();
        }

        private void dgvMasterDepartment_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            isGradeActive = false;
            try
            {
                if (dtMasterQualification.Columns[e.ColumnIndex].Name == "IsActive")
                {
                    educationID = Convert.ToInt32(dtMasterQualification.Rows[e.RowIndex].Cells[0].Value);
                    isGradeActive = Convert.ToBoolean(dtMasterQualification.Rows[e.RowIndex].Cells[2].Value);

                    _qualification = new QualificationMaster();
                    _qualification.EducationLevel = txtQualification.Text;
                    _qualification.EducationID = educationID;


                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Qualification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _qualificationMasterDB.ToggleQualificationActive(_qualification, !isGradeActive);
                        LoadQualificationData();
                    }
                    else
                    {
                        dtMasterQualification.Rows[e.RowIndex].Cells["IsActive"].Value = !isGradeActive;
                    }

                }
            }
            catch (Exception)
            {

            }
            
        }

        private void dgvMasterDepartment_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                txtQualification.Text = dtMasterQualification.Rows[e.RowIndex].Cells[1].Value.ToString();
                educationID = Convert.ToInt32(dtMasterQualification.Rows[e.RowIndex].Cells[0].Value);

                btnSave.Text = "Update";
                companyUpdate = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
