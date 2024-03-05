using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Security
{
    public partial class frmRightsRolesReport : FormExtention
    {
        int _menuID = Utilities.UserMenu.RightsRolesReport;
        int employeeid = 0;
       
        private frmReportViewer objReportViewer = new frmReportViewer();
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        public frmRightsRolesReport()
        {
            InitializeComponent();
        }

        public frmRightsRolesReport(int menuID)
        {
            InitializeComponent();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtUserName.Text = string.Empty;
            employeeid = 0;
            cmbDepartment.SelectedIndex = 0;
            cmbRoleName.SelectedIndex = 0;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            frmRecordSearch objRecordSearch = new frmRecordSearch(2);
            objRecordSearch.ShowDialog();
            if (objRecordSearch.ReturnColumn != string.Empty)
            {
                employeeid= Convert.ToInt32(objRecordSearch.ReturnColumn);
                txtUserName.Text = objRecordSearch.ReturnColumn1;
                
            }
        }

        private void frmRightsRolesReport_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            BindCombos();
        }

        public override void BindCombos()
        {
            Utilities.Helper.TelerikFillCombo(cmbRoleName, 3, m_objUser.BranchID, null, 1);
            Utilities.Helper.TelerikFillCombo(cmbDepartment, 6, m_objUser.BranchID, null, 1);
        }

        private void frmRightsRolesReport_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
        private void GetReport()
        {
            DataTable dtMenuReport = new DataTable();
            IFormatProvider format = new System.Globalization.CultureInfo("en-US", true);


            dtMenuReport = new MenuRightsDB().Get_MenuRightsandRoleReport();

            if (dtMenuReport.Rows.Count > 0)
            {
                System.Globalization.CultureInfo ci = new System.Globalization.CultureInfo("en-US");
                ReportDocument rdc_do = new ReportDocument();
                //  ReportDocument rdc_do = new  PRS.Report.Nutrition.rptPatientNutrition();

                rdc_do = new ReportDocument();

                rdc_do.Load(Application.StartupPath + "\\" + "Reports" + "\\" + "ReportRightsList.rpt");
                rdc_do.SetDataSource(dtMenuReport);
                objReportViewer.crystalReportViewer1.ReportSource = rdc_do;
                
                objReportViewer.ShowDialog();

            }
            else
            {
                MessageBox.Show("Data doesn't exist", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            GetReport();
        }
    }
}
