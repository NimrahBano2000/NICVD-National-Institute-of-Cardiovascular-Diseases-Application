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
            DataTable dt = _companyMasterDB.GetAllCompanyMaster();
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
                DataTable duplicate = _companyMasterDB.GetAllCompanyMaster(companyName:txtCompanyName.Text);
               
                if (duplicate.Rows.Count>0)
                {
                    Helper.CustomMessage("Company with that name already Exists!","Duplicate",RadMessageIcon.Exclamation);

                }
                else
                { 
                    if (companyUpdate)
                    {
                        _companyMasterDB.UpdateCompanyMaster(_company);
                        Helper.UpdateMessage("Company");
                    }
                    else
                    {
                        _companyMasterDB.InsertCompanyMaster(_company);
                         Helper.SaveMessage("Company");
                    }
                }
                
                LoadCompanyData();
                btnClear_Click(null,null);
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
                    
                    _company = new CompanyMaster();
                    _company.CompanyName = txtCompanyName.Text;
                    _company.CompanyID = companyID;

                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Company", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {

                            _companyMasterDB.ToggleCompanyStatus(_company, !isCompanyActive);
                            if (isCompanyActive)
                            {
                                Helper.CustomMessage("The Company is not Active Anymore", "Info", RadMessageIcon.Exclamation);
                            }
                            else
                            {
                                Helper.CustomMessage("The Company is Active now", "Info", RadMessageIcon.Info);
                            }
                            //ClearControls();
                            LoadCompanyData();
                        }
                        catch (Exception ex)
                        {

                        }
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
            if (e.RowIndex < 0)
                return;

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
