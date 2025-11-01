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
    public partial class frmMasterGrade :FormExtention
    {
        public static bool IsLoaded = false;
        int gradeID;
        MasterGrade _grade=null;
        MasterGradeDB gradeDB = new MasterGradeDB();
        bool companyUpdate=false;
        bool isGradeActive;
        List<string> existingValues = new List<string>();
        

        public frmMasterGrade()
        {
            InitializeComponent();
        }
        public frmMasterGrade(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterGrade_Load(object sender, EventArgs e)
        {
            IsLoaded = true;

            LoadGradeData();
        }

        private void LoadGradeData()
        {
            DataTable dataTable = gradeDB.GetAllMasterGrade();
            dtGradeMaster.DataSource = dataTable;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMasterGrade_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnSave.Text = "Save";
            txtGrade.Text = "";
            txtGrade.Focus();
            companyUpdate = false;
        }

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtGrade.Text == "")
            {
                Helper.CustomMessage("Grade is not selected!","Blank",RadMessageIcon.Exclamation);
            }
            else
            {
                _grade = new MasterGrade();
                _grade.Grade = txtGrade.Text;
                _grade.Id = gradeID;

                DataTable duplicate = gradeDB.GetAllMasterGrade(grade:txtGrade.Text);
                if (duplicate.Rows.Count>0)
                {
                    Helper.CustomMessage("Value already Exists!","Duplicate",RadMessageIcon.Exclamation);

                }
                else
                {
                    if (companyUpdate)
                    {
                        gradeDB.UpdateMasterGrade(_grade);
                        Helper.UpdateMessage("Grade");
                    }
                    else
                    {
                        gradeDB.InsertMasterGrade(_grade);
                        Helper.SaveMessage("Grade");
                    }

                    btnClear_Click(null,null);
                  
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
                    gradeID = Convert.ToInt32(dtGradeMaster.Rows[e.RowIndex].Cells[0].Value);
                    isGradeActive = Convert.ToBoolean(dtGradeMaster.Rows[e.RowIndex].Cells[2].Value);
                    if (MessageBox.Show("Are you sure you want to Enable/Disable this Record", "Activate/Deactivate Grade", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        gradeDB.ToggleGradeStatus(gradeID, !isGradeActive, Security.Session.getObject(null).MasterUserCreation.SesssionId);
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
            if (e.RowIndex < 0)
                return;

            try
            {
                txtGrade.Text = dtGradeMaster.Rows[e.RowIndex].Cells[1].Value.ToString();
                gradeID = Convert.ToInt32(dtGradeMaster.Rows[e.RowIndex].Cells[0].Value);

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
