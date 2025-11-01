using Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utilities;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Payroll
{
    public partial class PayrollSalaryRegsiter : FormExtention
    {
        int _menuID = Utilities.UserMenu.RolesinMenu;
        public MasterUserCreation m_objUser = Security.Session.getObject(null).MasterUserCreation;
        public SecurityManagerDB objSecManagerDB = new SecurityManagerDB();

        HeadsMaster HMaster = new HeadsMaster();
        HeadsMasterDB HMasterDB = new HeadsMasterDB();
        public static bool IsLoaded = false;
        List<int> orgList = new List<int>();
        EmployeeDB employeeDB = new EmployeeDB();
        PayrollRegisterDB payrollRegisterDB = new PayrollRegisterDB();
        public PayrollSalaryRegsiter()
        {
            InitializeComponent();
        }

        private void cmbStartDate_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

        }
        public PayrollSalaryRegsiter(int menuID)
        {
            InitializeComponent();
            //Also Set the Form Default Setting
        }

        
        private void frmSalaryRegister_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            GetUserOrganizations();
        }
       
        private void GetUserOrganizations()
        {
            orgList = employeeDB.GetEmployeeOrganizations(m_objUser.EmployeeId, cmbOrganization);

            if (orgList.Count >= 1)
                cmbOrganization.SelectedValue = orgList.FirstOrDefault();

            if (orgList.Count > 1)
                cmbOrganization.Enabled = true;
            else
                cmbOrganization.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
                PayrollRegister  payrollRegister =  new PayrollRegister();
                DateTime recDate = dateTimePicker1.Value;
                DateTime startDate = dateTimePicker1.Value;
                DateTime endDate = dateTimePicker2.Value;
                DateTime CreatedOn = DateTime.Now;
                int workingDays, empCount;
                int organizationId=Convert.ToInt32(cmbOrganization.SelectedValue.ToString());
                if (startDate >= endDate)
                {
                    MessageBox.Show("Start Date must be earlier than End Date.");
                    return;
                }

                if (!int.TryParse(textBox2.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out workingDays) ||
                    !int.TryParse(textBox1.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out empCount)  )
                    {
                        MessageBox.Show("Please enter valid numeric values for Working Days, Employee Count, and Organization ID.");
                        return;
                    }

                string recName = textBox3.Text;
                string remarks = textBox4.Text;
                payrollRegister.Remarks = remarks;
                payrollRegister.StartDate = startDate;
                payrollRegister.EndDate = endDate;
                payrollRegister.RecDate = recDate;
                payrollRegister.CreatedOn = CreatedOn;
                payrollRegister.EmpCount = empCount;
                payrollRegister.OrganistaionId = organizationId;
                payrollRegister.RecName = recName;
                payrollRegister.WorkingDays = workingDays;
                payrollRegisterDB.InsertHRPayrollSalaryRegister(payrollRegister);
            }
        private void PayrollSalaryRegsiter_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }
    }
}
