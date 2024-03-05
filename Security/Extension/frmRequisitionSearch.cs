using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Utilities;


namespace Security
{ 
    public partial class frmRequisitionSearch : RadForm
    {
        int _BranchID = 0;
        int _DepartmentID = 0;
        bool _IsHospitalService =false;
        bool _IsFromAdmission = false;
        bool IsFromMenu = false;
        string _CostCenter =string.Empty;
        int ConsultantID = 0;
        int ProfileID = 0;
        int Priority = 0;
        int FacilityID = 0;
        GridViewRowInfo gridRow;
        public List<string> searchValues { get; set; }
        public frmRequisitionSearch()
        {
            InitializeComponent();
            _setDataGrid();
        }


        public frmRequisitionSearch(int BranchID, int ConsulantId, int ProfileId, int Priority, int FacilityId, bool Isfrommenu)
        {
            InitializeComponent();
            _BranchID = BranchID;
            ConsultantID = ConsulantId;
            ProfileID = ProfileId;
            this.Priority = Priority;
            FacilityID = FacilityId;
            IsFromMenu = Isfrommenu;
            _setDataGrid();
        }

        public frmRequisitionSearch(int BranchID, int ConsulantId, int ProfileId, int Priority, int FacilityId, bool Isfrommenu,bool IsFromAdmission)
        {
            InitializeComponent();
            _BranchID = BranchID;
            ConsultantID = ConsulantId;
            ProfileID = ProfileId;
            this.Priority = Priority;
            FacilityID = FacilityId;
            _IsFromAdmission = IsFromAdmission;
            IsFromMenu = Isfrommenu;
            _setDataGrid();
        }
        public frmRequisitionSearch(int BranchID, int DepartmentID)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
           
           
            _setDataGrid();
        }
        public frmRequisitionSearch(int BranchID, string CostCenter,bool IsHospitalServices)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _CostCenter = CostCenter;
            _IsHospitalService = IsHospitalServices;
            _setDataGrid();
        }

        public frmRequisitionSearch(int BranchID, int DepartmentID,  string CostCenter,  bool IsHospitalServices)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _CostCenter = CostCenter;
            _IsHospitalService = IsHospitalServices;
            _setDataGrid();
        }

        public frmRequisitionSearch(int BranchID, int DepartmentID,GridViewRowInfo GridRow, bool IsHospitalServices)
        {

            InitializeComponent();
            gridRow = GridRow;
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _IsHospitalService = IsHospitalServices;
            _setDataGrid();
        }

        public frmRequisitionSearch(int BranchID, int DepartmentID, GridViewRowInfo GridRow,int Priority, bool IsHospitalServices,bool IsFromAdmission)
        {

            InitializeComponent();
            gridRow = GridRow;
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _IsHospitalService = IsHospitalServices;
            _IsFromAdmission = IsFromAdmission;
            this.Priority = Priority;
            _setDataGrid();
        }
      
        private void _setDataGrid()
        {
            GridViewTextBoxColumn ServiceID = new GridViewTextBoxColumn();
            ServiceID.FieldName = "ServiceID";
            ServiceID.Name = "ServiceID";
            ServiceID.HeaderText = "ServiceID";
            ServiceID.Width = 55;
            ServiceID.IsVisible = false;
            this.dgvResult.Columns.Add(ServiceID);
            

            GridViewTextBoxColumn ServiceCode = new GridViewTextBoxColumn();
            ServiceCode.FieldName = "ServiceCode";
            ServiceCode.Name = "ServiceCode";
            ServiceCode.HeaderText = "ServiceCode";
            ServiceCode.Width = 158;
            ServiceCode.ReadOnly = true;
            ServiceCode.TextAlignment = ContentAlignment.MiddleCenter;
            ServiceCode.IsVisible = false;
            this.dgvResult.Columns.Add(ServiceCode);

            GridViewTextBoxColumn Service = new GridViewTextBoxColumn();
            Service.FieldName = "Service";
            Service.Name = "Service";
            Service.HeaderText = "Service";
            Service.TextAlignment = ContentAlignment.MiddleCenter;
            Service.Width = 158;
            Service.IsVisible = true;
            Service.ReadOnly = true;
            this.dgvResult.Columns.Add(Service);


            GridViewTextBoxColumn ChargeMasterID = new GridViewTextBoxColumn();
            ChargeMasterID.FieldName = "ChargeMasterID";
            ChargeMasterID.Name = "ChargeMasterID";
            ChargeMasterID.HeaderText = "ChargeMasterID";
            ChargeMasterID.TextAlignment = ContentAlignment.MiddleCenter;
            ChargeMasterID.Width = 40;
            ChargeMasterID.IsVisible = false;
            ChargeMasterID.ReadOnly = true;
            this.dgvResult.Columns.Add(ChargeMasterID);

            GridViewTextBoxColumn DepartmentID = new GridViewTextBoxColumn();
            DepartmentID.FieldName = "DepartmentID";
            DepartmentID.Name = "DepartmentID";
            DepartmentID.HeaderText = "DepartmentID";
            DepartmentID.TextAlignment = ContentAlignment.MiddleCenter;
            DepartmentID.Width = 40;
            DepartmentID.IsVisible = false;
            DepartmentID.ReadOnly = true;
            this.dgvResult.Columns.Add(DepartmentID);


            GridViewTextBoxColumn Rate = new GridViewTextBoxColumn();
            Rate.FieldName = "Rate";
            Rate.Name = "Rate";
            Rate.HeaderText = "Rate";
            Rate.TextAlignment = ContentAlignment.MiddleCenter;
            Rate.Width = 40;
            Rate.IsVisible = false;
            Rate.ReadOnly = true;
            this.dgvResult.Columns.Add(Rate);

            GridViewTextBoxColumn FacilityID = new GridViewTextBoxColumn();
            FacilityID.FieldName = "FacilityID";
            FacilityID.Name = "FacilityID";
            FacilityID.HeaderText = "FacilityID";
            FacilityID.TextAlignment = ContentAlignment.MiddleCenter;
            FacilityID.Width = 40;
            FacilityID.IsVisible = false;
            FacilityID.ReadOnly = true;
            this.dgvResult.Columns.Add(FacilityID);

        }

        private DataTable SearchResults(int searchByID, string textvalue, string CostCenter, int ConsultantID, int Priority, int Profile, int Facility, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookup", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
           
           dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
           dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
           if (ConsultantID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", ConsultantID);
            }
            else 
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID",  System.DBNull.Value);
            }
            
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Priority", Priority);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Profile", Profile);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Facility", Facility);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", CostCenter);
           dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

           dbAdapter.Fill(dtMasterItemSetup);

           return dtMasterItemSetup;
        }

        private DataTable SearchResultsForMenu(int searchByID, string textvalue, int ConsultantID, int Priority, int Profile, int Facility, int branchid)
        {
           if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookupFromMenu", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
            if (ConsultantID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", ConsultantID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@Priority", Priority);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Profile", Profile);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Facility", Facility);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;
        }


        private DataTable SearchResultsForMenuAdmission(int searchByID, string textvalue, int ConsultantID, int Priority, int Profile, int Facility, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookupFromMenuAdmission", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
            if (ConsultantID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", ConsultantID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", System.DBNull.Value);
            }

            dbAdapter.SelectCommand.Parameters.AddWithValue("@Priority", Priority);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Profile", Profile);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Facility", Facility);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;
        }
        private DataTable SearchResultsHS(int searchByID, string textvalue, string CostCenter, int ConsultantID, int Priority, int Profile, int Facility, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookupHS", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@ConsultantID", ConsultantID);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Priority", Priority);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Profile", Profile);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@Facility", Facility);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", CostCenter);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;
        }
        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
             {
            try
            {
                    if (txtValue.Text.Length >= 3)
                   {
                     if (!_IsFromAdmission)
                    { 
                    DataTable dt;
                    if (IsFromMenu)
                    {

                        dt = SearchResultsForMenu((int)cmbSearchBy.SelectedIndex, txtValue.Text, ConsultantID, Priority, ProfileID, FacilityID, _BranchID);


                        if (dt.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dt;
                        }
                    }
                    else
                    {
                        dgvResult.Columns.Clear();
                        if (_IsHospitalService)
                        {
                            dt = SearchResultsHS((int)cmbSearchBy.SelectedIndex, txtValue.Text, "HS", Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                        }
                        else
                        {
                            //if (gridRow.Cells["ConsultantID"].Value != null)
                            if (gridRow.Cells["ConsultantID"].Value.Equals("0") || gridRow.Cells["ConsultantID"].Value.Equals("null"))
                                dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                            else
                                {
                            //////if (_DepartmentID.ToString().Equals("44"))
                            //////{
                            //////    dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                            //////}
                            //////else
                            //////{
                                dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                                }
                                //////}

                         }
                        if (dt.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dt;
                        }
                    }
                    }
                    else 
                    {
                        DataTable dt;
                       if (IsFromMenu)
                        {

                            dt = SearchResultsForMenuAdmission((int)cmbSearchBy.SelectedIndex, txtValue.Text, ConsultantID, Priority, ProfileID, FacilityID, _BranchID);


                            if (dt.Rows.Count > 0)
                            {
                                dgvResult.DataSource = dt;
                            }
                        }
                        else
                        {
                            dgvResult.Columns.Clear();
                            if (_IsHospitalService)
                            {
                                dt = SearchResultsHS((int)cmbSearchBy.SelectedIndex, txtValue.Text, "HS", Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(Priority), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                            }
                            else
                            {
                                //if (gridRow.Cells["ConsultantID"].Value != null)
                                if (gridRow.Cells["ConsultantID"].Value.Equals("0"))
                                    dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(Priority), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                                else
                                //////if (_DepartmentID.ToString().Equals("44"))
                                //////{
                                //////    dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(Priority), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                                //////}
                                //////else
                                //////{
                                    dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(Priority), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                                //////}

                            }
                            if (dt.Rows.Count > 0)
                            {
                                dgvResult.DataSource = dt;
                            }
                        }
                    }
                }
                else if (txtValue.Text.Length < 3)
                {
                    dgvResult.Columns.Clear();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
        private void dgvResult_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                searchValues = new List<string>();
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[0].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[1].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString());
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[6].Value.ToString());
                this.Close();
            }
            catch (Exception )
            {
                
            }
            
        }

        private void frmRequisitionSearch_Load(object sender, EventArgs e)
        {

        }

        private void dgvResult_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {
                try
                {
                    searchValues = new List<string>();
                    searchValues.Add(dgvResult.CurrentRow.Cells[0].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[1].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[2].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[3].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[4].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[5].Value.ToString());
                    searchValues.Add(dgvResult.CurrentRow.Cells[6].Value.ToString());
                    this.Close();
                }
                catch (Exception)
                {

                }
            }

        }
    }
}
