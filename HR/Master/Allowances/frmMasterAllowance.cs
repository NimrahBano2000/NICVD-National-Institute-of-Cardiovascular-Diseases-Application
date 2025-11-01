using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterAllowance :FormExtention
    {
        public static bool IsLoaded = false;
        int allowanceID;
         public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        AllowanceMaster _allowance=null;
        AllowanceMasterDB allowanceDB = new AllowanceMasterDB();
        bool companyUpdate=false;
        bool isGradeActive;
        List<string> existingValues = new List<string>();
        

        public frmMasterAllowance()
        {
            InitializeComponent();
        }
        public frmMasterAllowance(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterAllowance_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
            LoadGradeData();
        }

        public override void BindCombos()
        {
            Helper.TelerikFillCombo(1, cmbAllowType, 301, m_objUser.BranchID);
            
        }

        private void LoadGradeData()
        {
            DataTable dataTable = allowanceDB.GetAllAllowanceMaster();
            dtGradeMaster.DataSource = dataTable;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterAllowance_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            txtAllowance.Text = "";
            txtAllowance.Focus();
            companyUpdate = false;
            btnSave.Enabled = true ;
            cmbAllowType.Enabled = true;
            txtAllowance.Enabled = true;
        }

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtAllowance.Text == "")
            {
                Helper.CustomMessage("Allowance is not selected!","Blank",RadMessageIcon.Exclamation);
            }
            else
            {
                _allowance = new AllowanceMaster();
                _allowance.AllowanceName = txtAllowance.Text;
                _allowance.AllowanceId = allowanceID;
                _allowance.AllowanceTypeId = Convert.ToInt32(cmbAllowType.SelectedValue);
                if (companyUpdate)
                {
                    allowanceDB.ToggleActiveAllowanceMaster(_allowance);
                    Helper.UpdateMessage("Allowance");
                }
                else
                {
                    DataTable duplicate = allowanceDB.GetAllAllowanceMaster(allowanceName:txtAllowance.Text);
                    if (duplicate.Rows.Count>0)
                    {
                        Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                    }
                    else
                    {
                        allowanceDB.InsertAllowanceMaster(_allowance);
                         Helper.SaveMessage("Allowance");
                         btnClear_Click(null,null);
                    }
                }
                
            }

            LoadGradeData();
        }


        private void dgvCompanyMaster_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                if (dtGradeMaster.Columns[e.ColumnIndex].Name == "IsActive")
                {
                    _allowance = new AllowanceMaster();

                    _allowance.AllowanceId = Convert.ToInt32(dtGradeMaster.Rows[e.RowIndex].Cells[0].Value);
                    _allowance.IsActive = !Convert.ToBoolean(dtGradeMaster.Rows[e.RowIndex].Cells[4].Value);
                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Allowance", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        allowanceDB.ToggleActiveAllowanceMaster(_allowance);
                        LoadGradeData();
                    }
                    else
                    {
                        dtGradeMaster.Rows[e.RowIndex].Cells["IsActive"].Value = !isGradeActive;
                    }

                }
            }
            catch (Exception)
            {

            }
        }

        private void dgvCompanyMaster_CellDoubleClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                txtAllowance.Text = dtGradeMaster.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbAllowType.SelectedValue = dtGradeMaster.Rows[e.RowIndex].Cells[2].Value;
                cmbAllowType.Enabled = false;
                txtAllowance.Enabled = false;

                allowanceID = Convert.ToInt32(dtGradeMaster.Rows[e.RowIndex].Cells[0].Value);
                btnSave.Enabled = false;
                //btnSave.Text = "Update";
                //companyUpdate = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
