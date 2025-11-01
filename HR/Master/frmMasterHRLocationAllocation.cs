using HRMS;
using HRMS.Classes.DLL;
using Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Telerik.WinControls;
using Telerik.WinControls.Extensions;
using Telerik.WinControls.UI;
using Utilities;

namespace HRMS.Master
{
    public partial class frmMasterHRLocationAllocation : FormExtention
    {
        int _menuID = Utilities.UserMenu.HRLocationAllocation;
        int employeeID;
        private SecurityManagerDB objSecManagerDB = new SecurityManagerDB();
        private RosterAllocationDB allocationDb = new RosterAllocationDB();
        private LocationAllocated locationAllocated;
        private MasterLocationDB _locDb = new MasterLocationDB();
        public static bool IsLoaded = false;
        private List<string> itemList = new List<string>();
      
        

        public frmMasterHRLocationAllocation()
        {
            InitializeComponent();
        }
        public frmMasterHRLocationAllocation(int menuID)
        {
            InitializeComponent();
        }

        private void frmMasterHRLocationAllocation_Load(object sender, EventArgs e)
        {
            IsLoaded = true;
            LoadAllLocations();
        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        
        //public override void ClearControls()
        //{
            // employeeID = 0;
            // txtEmployeeName.Text = string.Empty;
            // txtEmployeeName.Focus();
            // dgvMappedLocations.DataSource = null;
            
        //}


        private void frmMasterHRLocationAllocation_FormClosed(object sender, FormClosedEventArgs e)
        {
            IsLoaded = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            employeeID = 0;
            btnSave.Enabled = false;
            txtEmployeeName.Text = string.Empty;
            txtEmployeeName.Focus();
            dgvSelectedItems.DataSource = null;
            dgvSelectedItems.Rows.Clear();
            itemList.Clear();
        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvSelectedItems.Rows.Count == 0)
            {
                Helper.CustomMessage("Location is not selected!", "Blank", RadMessageIcon.Exclamation);
            }
            else
            {
                try
                {

                locationAllocated = new LocationAllocated();
                locationAllocated.EmployeeId = employeeID;
                allocationDb.DeleteLocationAllocated(locationAllocated.EmployeeId);

                foreach (GridViewRowInfo dgve in dgvSelectedItems.Rows)
                {
                    locationAllocated.LocationId = Convert.ToInt32(dgve.Cells["LocationID"].Value);
                    allocationDb.InsertLocationAllocated(locationAllocated);

                }
                
                Helper.SaveMessage("Location Allocated");
                btnClear_Click(null,null);
                }

                catch (Exception ex)
                {
                    Helper.ErrorMessage(ex);
                }

            }

        }
        
        private void LoadAllLocations()
        {
            DataTable dt = _locDb.GetAllMasterLocation(isActive:true);
            dgvMasterLocation.AutoGenerateColumns = false;
            dgvMasterLocation.DataSource = dt;

        }

        private void dtMasterLocation_CellContentClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                var row = dgvSelectedItems.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);
                string locationID = dgvMasterLocation.Rows[e.RowIndex].Cells["LocationID"].Value.ToString();

                if (!itemList.Contains(locationID))
                {
                    rowInfo.Cells[0].Value = locationID;
                    rowInfo.Cells[1].Value = dgvMasterLocation.Rows[e.RowIndex].Cells["LocationName"].Value.ToString();
                
                    var index = dgvSelectedItems.Rows.IndexOf(row);
                    dgvSelectedItems.Rows.Insert(index + 1, rowInfo);
                    itemList.Add(locationID);
                }
            }
            
            
        }
        private bool GetMappedLocationAgainstUser(int empid)
        {
            DataTable table = allocationDb.GetAllLocationAllocated(empID: empid, isActive:true);
            foreach (DataRow allocatedRow in table.Rows)
            {
                var row = dgvSelectedItems.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);

                
                rowInfo.Cells[0].Value = allocatedRow["LocationId"];
                rowInfo.Cells[1].Value = allocatedRow["LocationName"];
                var index = dgvSelectedItems.Rows.IndexOf(row);
                dgvSelectedItems.Rows.Insert(index + 1, rowInfo);
                itemList.Add(rowInfo.Cells[0].Value.ToString());

            }

            return false;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                frmRecordSearch objRecordSearch = new frmRecordSearch(93);
                objSecManagerDB.UpdateLov(93,$" where isactive=1");
                objRecordSearch.ShowDialog();
                btnClear_Click(null,null);
                
                if (objRecordSearch.ReturnColumn != string.Empty)
                {
                    employeeID = Convert.ToInt32(objRecordSearch.ReturnColumn);
                    txtEmployeeName.Text = objRecordSearch.ReturnColumn2;
                    GetMappedLocationAgainstUser(employeeID);

                    btnSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Helper.ErrorMessage(ex);
            }
        
        }

        private void txtEmployeeName_TextChanged(object sender, EventArgs e)
        {
            if (txtEmployeeName.Text == string.Empty)
            {
                btnSave.Enabled = false;
            }
        }

        private void dgvSelectedItems_CellClick(object sender, GridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                var row = dgvSelectedItems.CurrentRow;
                var rowInfo = new GridViewDataRowInfo(this.dgvSelectedItems.MasterView);
                string locationID = dgvSelectedItems.Rows[e.RowIndex].Cells["LocationID"].Value.ToString();
             
                var index = dgvSelectedItems.Rows.IndexOf(row);
                dgvSelectedItems.Rows.RemoveAt(index);
                itemList.Remove(locationID);
            }
            
            
        }
    }
}
