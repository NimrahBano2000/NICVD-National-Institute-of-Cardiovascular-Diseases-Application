using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;

namespace HRMS.MasterSetup
{
    public partial class frmMasterCompany : FormExtention
    {
        public static bool IsLoaded = false;
        int companyID;
        bool companyUpdate=false;
        bool isCompanyActive;
        CompanyMaster _company=null;
        CompanyMasterDB _companyMasterDB = new CompanyMasterDB();

        public frmMasterCompany()
        {
            InitializeComponent();
        }
        public frmMasterCompany(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterCompany_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            
            LoadCompanyData();
        }

        private void LoadCompanyData()
        {
            DataTable dt = _companyMasterDB.GetAllCompanyMaster(isActive:true);
            dgvCompanyMaster.AutoGenerateColumns = false;
            dgvCompanyMaster.DataSource = dt;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dtCompanyMaster_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void frmMasterCompany_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            txtCompanyName.Text = "";
            txtCompanyName.Focus();
            companyUpdate = false;
        }

        
        private void dtCompanyMaster_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "")
            {
                Helper.CustomMessage("Company is not selected!","Blank",RadMessageIcon.Exclamation);
            }
            else
            {
               _company = new CompanyMaster();
                _company.CompanyName = txtCompanyName.Text;
                _company.CompanyID = companyID;
                if (companyUpdate)
                {
                    _companyMasterDB.UpdateCompanyMaster(_company);
                    Helper.UpdateMessage("Company");
                }
                else
                {
                    DataTable duplicate = _companyMasterDB.GetAllCompanyMaster(companyName:txtCompanyName.Text);
                    if (duplicate.Rows.Count>0)
                    {
                        Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                    }
                    else
                    {
                        _companyMasterDB.InsertCompanyMaster(_company);
                         Helper.SaveMessage("Company");
                    }
                }
                
                LoadCompanyData();   
                
            }
        }

        private void dgvMasterDepartment_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                if (dgvCompanyMaster.Columns[e.ColumnIndex].Name == "IsActive")
                {
                    companyID = Convert.ToInt32(dgvCompanyMaster.Rows[e.RowIndex].Cells[0].Value);
                    isCompanyActive = Convert.ToBoolean(dgvCompanyMaster.Rows[e.RowIndex].Cells[2].Value);

                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Company", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _companyMasterDB.ToggleCompanyStatus(companyID, isCompanyActive);
                        LoadCompanyData();
                    }
                    else
                    {
                        dgvCompanyMaster.Rows[e.RowIndex].Cells["IsActive"].Value = !isCompanyActive;
                    }

                }
            }
            catch (Exception)
            {
                
            }
            
        }

        private void dgvMasterDepartment_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                txtCompanyName.Text = dgvCompanyMaster.Rows[e.RowIndex].Cells[1].Value.ToString();
                companyID = Convert.ToInt32(dgvCompanyMaster.Rows[e.RowIndex].Cells[0].Value);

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
