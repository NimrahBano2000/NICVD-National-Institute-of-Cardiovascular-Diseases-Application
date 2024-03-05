using System.Windows.Forms;

namespace Security
{
    public partial class ucReportToolBar : UserControl
    {

        public ucReportToolBar()
        {
            InitializeComponent();
            ToolStripControlHost dtTScomponent = new ToolStripControlHost(dateTimePicker1);
            toolStripBTS.Items.Add(dtTScomponent);
            dtTScomponent.Visible = false;
            //cmbUserType.ComboBox.SelectedValueChanged += new EventHandler(ComboBox_SelectedValueChanged);
        }

        //void ComboBox_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (cmbUserType.ComboBox.ValueMember != string.Empty)
        //    {
        //        Control con = this.Parent;
        //        if (cmbUserType.ComboBox.SelectedValue.ToString().Equals("2"))
        //        {
        //            ComboBox cmbStore = (ComboBox)con.Controls["groupBox3"].Controls["cmbStore"];

        //            FieldInfo f= con.GetType().GetField("objStoreDB");
        //            foreach (Type ty in Assembly.Load("Inventory").GetTypes())
        //            {
        //                if (ty.Name == "StoreSetupDB")
        //                {

        //                    object ObjectStore = new object();
        //                    ObjectStore = Activator.CreateInstance(ty);
        //                    MethodInfo info = ty.GetMethod("IsStoreAllocatedToDept",);

        //                }
        //            }




        //        }



        //        //if (cmbRole.SelectedValue.ToString().Equals("2"))
        //        //{
        //        //    StoreSetupDB objStoreDB = new StoreSetupDB();
        //        //    dtCustomStore = objStoreDB.IsStoreAllocatedToDept(m_objUser.EmployeeId);
        //        //    cmbStore.DataSource = dtCustomStore;
        //        //    cmbStore.DisplayMember = "Description";
        //        //    cmbStore.ValueMember = "StoreID";
        //        //    TKC.DepartmentDB objDeparmentDB = new DepartmentDB();

        //        //    dtCustomDepartment = objDeparmentDB.GetAllDepartmentForLibrary(null, null, false);

        //        //    AddingCustomDepartmentRow();
        //        //    cmbDepartment.DataSource = dtCustomDepartment;
        //        //    cmbDepartment.DisplayMember = "Description";
        //        //    cmbDepartment.ValueMember = "DepartmentID";
        //        //}
        //        //else if (cmbRole.SelectedValue.ToString().Equals("3"))
        //        //{
        //        //    TKC.DepartmentDB objDeparmentDB = new DepartmentDB();

        //        //    dtCustomDepartment = objDeparmentDB.GetAllDepartmentForLibrary(null, null, false);

        //        //    AddingCustomDepartmentRow();
        //        //    cmbDepartment.DataSource = dtCustomDepartment;
        //        //    cmbDepartment.DisplayMember = "Description";
        //        //    cmbDepartment.ValueMember = "DepartmentID";


        //        //    StoreSetupDB objStoreDB = new StoreSetupDB();
        //        //    dtCustomStore = objStoreDB.GetAllStoreSetup(null, null, true, false, null, null, null, null, null, null, null, null);
        //        //    AddingCustomStoreRow();
        //        //    cmbStore.DataSource = dtCustomStore;
        //        //    cmbStore.DisplayMember = "Description";
        //        //    cmbStore.ValueMember = "StoreID";
        //        //}
        //        //else if (cmbRole.SelectedValue.ToString().Equals("1"))
        //        //{

        //        //    TKC.EmployeeDB objEmpDB = new TKC.EmployeeDB();
        //        //    TKC.Employee objEmp = objEmpDB.GetEmployee(m_objUser.LoginId);
        //        //    DeptAssignmentSetupDB objDeptDB = new DeptAssignmentSetupDB();

        //        //    dtCustomDepartment = objDeptDB.GetAllDeptAssignmentSetupWithParent(objEmp.DepartmentID);
        //        //    //    AddingCustomDepartmentRow();
        //        //    cmbDepartment.DataSource = dtCustomDepartment;
        //        //    cmbDepartment.DisplayMember = "Description";
        //        //    cmbDepartment.ValueMember = "DepartmentID";

        //        //    StoreSetupDB objStoreDB = new StoreSetupDB();
        //        //    dtCustomStore = objStoreDB.GetAllStoreSetup(null, null, true, false, null, null, null, null, null, null, null, null);
        //        //    cmbStore.DataSource = dtCustomStore;
        //        //    cmbStore.DisplayMember = "Description";
        //        //    cmbStore.ValueMember = "StoreID";
        //        //}

        //    }

        //}
    }
}
