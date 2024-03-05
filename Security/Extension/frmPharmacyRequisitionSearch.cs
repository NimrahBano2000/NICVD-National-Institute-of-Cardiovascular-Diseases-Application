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
    public partial class frmPharmacyRequisitionSearch : RadForm
    {
        int _BranchID = 0;
        int _DepartmentID = 0;
        bool _IsHospitalService =false;
        bool IsFromMenu = false;
        bool _IsConsumption = false;
        bool _IsRefund = false;
        string _CostCenter =string.Empty;
        int ConsultantID = 0;
        int _ConsumptionID = 0;
        int ProfileID = 0;
        int Priority = 0;
        int FacilityID = 0;
        GridViewRowInfo gridRow;
        DataTable dtResult = new DataTable();
        public List<string> searchValues { get; set; }
   
        public frmPharmacyRequisitionSearch(int BranchID, int DepartmentID)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;

            _setDataTable();
            _setDataGrid();
        }

        public frmPharmacyRequisitionSearch(int BranchID, int DepartmentID, bool IsConsumption, int ComboIndex)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _IsConsumption= IsConsumption;
            _setDataTableConsumption();
            _setDataGridConsumption();
            cmbSearchBy.SelectedIndex = ComboIndex;
        }

        public frmPharmacyRequisitionSearch(int ConsumptionID , int BranchID, int DepartmentID,bool IsRefund)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _ConsumptionID = ConsumptionID;
            _IsRefund = IsRefund;
            _setDataTableConsumption();
            _setDataGridConsumption();
        }
        public frmPharmacyRequisitionSearch(int BranchID, string CostCenter,bool IsHospitalServices)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _CostCenter = CostCenter;
            _IsHospitalService = IsHospitalServices;
            _setDataTable();
            _setDataGrid();
        }

        public frmPharmacyRequisitionSearch(int BranchID, int DepartmentID,  string CostCenter,  bool IsHospitalServices)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _CostCenter = CostCenter;
            _IsHospitalService = IsHospitalServices;
            _setDataTable();
            _setDataGrid();
        }

        public frmPharmacyRequisitionSearch(int BranchID, int DepartmentID,GridViewRowInfo GridRow, bool IsHospitalServices)
        {

            InitializeComponent();
            gridRow = GridRow;
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _IsHospitalService = IsHospitalServices;
            _setDataTable();
            _setDataGrid();
        }

        private void _setDataTable()
        {
            dtResult.Rows.Clear();
            dtResult = new DataTable();

            dtResult.Columns.Add("ServiceID", typeof(int));
            dtResult.Columns.Add("GenericID", typeof(int));
           
            dtResult.Columns.Add("GenericName", typeof(string));
            //dtResult.Columns.Add("ItemCategoryID", typeof(int));
            dtResult.Columns.Add("ItemCategory", typeof(string));
            dtResult.Columns.Add("Balance", typeof(decimal));
            dtResult.Columns.Add("UoMID", typeof(int));
            dtResult.Columns.Add("MeasurementUnit", typeof(string));
            dtResult.Columns.Add("RouteID", typeof(int));
            dtResult.Columns.Add("Route", typeof(string));

        }
        private void _setDataGrid()
        {

            dgvResult.AutoGenerateColumns = false;
            dgvResult.Columns.Clear();
            dgvResult.DataSource = dtResult;

            GridViewTextBoxColumn ID = new GridViewTextBoxColumn();
            ID.FieldName = "ID";
            ID.Name = "ID";
            ID.HeaderText = "ID";
            ID.Width = 55;
            ID.IsVisible = false;
            this.dgvResult.Columns.Add(ID);
            

            GridViewTextBoxColumn GenericID = new GridViewTextBoxColumn();
            GenericID.FieldName = "GenericID";
            GenericID.Name = "GenericID";
            GenericID.HeaderText = "GenericID";
            GenericID.Width = 158;
            GenericID.ReadOnly = true;
            GenericID.TextAlignment = ContentAlignment.MiddleCenter;
            GenericID.IsVisible = false;
            this.dgvResult.Columns.Add(GenericID);

            GridViewTextBoxColumn GenericName = new GridViewTextBoxColumn();
            GenericName.FieldName = "GenericName";
            GenericName.Name = "GenericName";
            GenericName.HeaderText = "Item";
            GenericName.TextAlignment = ContentAlignment.MiddleCenter;
            GenericName.Width = 158;
            GenericName.IsVisible = true;
            GenericName.ReadOnly = true;
            this.dgvResult.Columns.Add(GenericName);

          

            GridViewTextBoxColumn Balance = new GridViewTextBoxColumn();
            Balance.FieldName = "Balance";
            Balance.Name = "Balance";
            Balance.HeaderText = "Balance";
            Balance.TextAlignment = ContentAlignment.MiddleCenter;
            Balance.Width = 40;
            Balance.IsVisible = false;
            Balance.ReadOnly = true;
            this.dgvResult.Columns.Add(Balance);

            GridViewTextBoxColumn UoMID = new GridViewTextBoxColumn();
            UoMID.FieldName = "UoMID";
            UoMID.Name = "UoMID";
            UoMID.HeaderText = "UoMID";
            UoMID.TextAlignment = ContentAlignment.MiddleCenter;
            UoMID.Width = 40;
            UoMID.IsVisible = false;
            UoMID.ReadOnly = true;
            this.dgvResult.Columns.Add(UoMID);

            GridViewTextBoxColumn MeasurementUnit = new GridViewTextBoxColumn();
            MeasurementUnit.FieldName = "MeasurementUnit";
            MeasurementUnit.Name = "MeasurementUnit";
            MeasurementUnit.HeaderText = "MeasurementUnit";
            MeasurementUnit.TextAlignment = ContentAlignment.MiddleCenter;
            MeasurementUnit.Width = 40;
            MeasurementUnit.IsVisible = false;
            MeasurementUnit.ReadOnly = true;
            this.dgvResult.Columns.Add(MeasurementUnit);

            GridViewTextBoxColumn ItemCategory = new GridViewTextBoxColumn();
            ItemCategory.FieldName = "ItemCategory";
            ItemCategory.Name = "ItemCategory";
            ItemCategory.HeaderText = "ItemCategory";
            ItemCategory.TextAlignment = ContentAlignment.MiddleCenter;
            ItemCategory.Width = 100;
            ItemCategory.IsVisible = true;
            ItemCategory.ReadOnly = true;
            this.dgvResult.Columns.Add(ItemCategory);

            GridViewTextBoxColumn ItemCategoryID = new GridViewTextBoxColumn();
            ItemCategoryID.FieldName = "ItemCategoryID";
            ItemCategoryID.Name = "ItemCategoryID";
            ItemCategoryID.HeaderText = "ItemCategoryID";
            ItemCategoryID.TextAlignment = ContentAlignment.MiddleCenter;
            ItemCategoryID.Width = 40;
            ItemCategoryID.IsVisible = false;
            ItemCategoryID.ReadOnly = true;
            this.dgvResult.Columns.Add(ItemCategoryID);


            GridViewTextBoxColumn RouteID = new GridViewTextBoxColumn();
            RouteID.FieldName = "RouteID";
            RouteID.Name = "RouteID";
            RouteID.HeaderText = "RouteID";
            RouteID.TextAlignment = ContentAlignment.MiddleCenter;
            RouteID.Width = 40;
            RouteID.IsVisible = false;
            RouteID.ReadOnly = true;
            this.dgvResult.Columns.Add(RouteID);

            GridViewTextBoxColumn Route = new GridViewTextBoxColumn();
            Route.FieldName = "Route";
            Route.Name = "Route";
            Route.HeaderText = "Route";
            Route.TextAlignment = ContentAlignment.MiddleCenter;
            Route.Width = 40;
            Route.IsVisible = false;
            Route.ReadOnly = true;
            this.dgvResult.Columns.Add(Route);

          
        }

        private void _setDataTableConsumption()
        {
            dtResult.Rows.Clear();
            dtResult = new DataTable();

            dtResult.Columns.Add("ItemCode", typeof(int));
            dtResult.Columns.Add("GenericID", typeof(int));
            dtResult.Columns.Add("ItemName", typeof(string));
            //dtResult.Columns.Add("ItemCategory", typeof(string));
            dtResult.Columns.Add("Balance", typeof(decimal));
            dtResult.Columns.Add("Qty", typeof(decimal));
            dtResult.Columns.Add("Rate", typeof(decimal));
            dtResult.Columns.Add("TradePrice", typeof(decimal));
            dtResult.Columns.Add("ExpiryDate", typeof(DateTime));
            dtResult.Columns.Add("BatchNo", typeof(string));
            dtResult.Columns.Add("LotNo", typeof(string));
           

        }
        private void _setDataGridConsumption()
        {

            dgvResult.AutoGenerateColumns = false;
            dgvResult.Columns.Clear();
            dgvResult.DataSource = dtResult;

            GridViewTextBoxColumn ItemCode = new GridViewTextBoxColumn();
            ItemCode.FieldName = "ItemCode";
            ItemCode.Name = "ItemCode";
            ItemCode.HeaderText = "ItemCode";
            ItemCode.Width = 55;
            ItemCode.IsVisible = false;
            this.dgvResult.Columns.Add(ItemCode);


            GridViewTextBoxColumn GenericID = new GridViewTextBoxColumn();
            GenericID.FieldName = "GenericID";
            GenericID.Name = "GenericID";
            GenericID.HeaderText = "GenericID";
            GenericID.Width = 158;
            GenericID.ReadOnly = true;
            GenericID.TextAlignment = ContentAlignment.MiddleCenter;
            GenericID.IsVisible = false;
            this.dgvResult.Columns.Add(GenericID);

            GridViewTextBoxColumn ItemName = new GridViewTextBoxColumn();
            ItemName.FieldName = "ItemName";
            ItemName.Name = "ItemName";
            ItemName.HeaderText = "ItemName";
            ItemName.TextAlignment = ContentAlignment.MiddleCenter;
            ItemName.Width = 158;
            ItemName.IsVisible = true;
            ItemName.ReadOnly = true;
            this.dgvResult.Columns.Add(ItemName);



            GridViewTextBoxColumn Balance = new GridViewTextBoxColumn();
            Balance.FieldName = "Balance";
            Balance.Name = "Balance";
            Balance.HeaderText = "Balance";
            Balance.TextAlignment = ContentAlignment.MiddleCenter;
            Balance.Width = 40;
            Balance.IsVisible = true;
            Balance.ReadOnly = true;
            this.dgvResult.Columns.Add(Balance);

            GridViewTextBoxColumn ExpiryDate = new GridViewTextBoxColumn();
            ExpiryDate.FieldName = "ExpiryDate";
            ExpiryDate.Name = "ExpiryDate";
            ExpiryDate.HeaderText = "ExpiryDate";
            ExpiryDate.TextAlignment = ContentAlignment.MiddleCenter;
            ExpiryDate.Width = 40;
            ExpiryDate.IsVisible = true;
            ExpiryDate.ReadOnly = true;
            this.dgvResult.Columns.Add(ExpiryDate);

            GridViewTextBoxColumn BatchNo = new GridViewTextBoxColumn();
            BatchNo.FieldName = "BatchNo";
            BatchNo.Name = "BatchNo";
            BatchNo.HeaderText = "BatchNo";
            BatchNo.TextAlignment = ContentAlignment.MiddleCenter;
            BatchNo.Width = 40;
            BatchNo.IsVisible = true;
            BatchNo.ReadOnly = true;
            this.dgvResult.Columns.Add(BatchNo);

            //GridViewTextBoxColumn ItemCategory = new GridViewTextBoxColumn();
            //ItemCategory.FieldName = "ItemCategory";
            //ItemCategory.Name = "ItemCategory";
            //ItemCategory.HeaderText = "ItemCategory";
            //ItemCategory.TextAlignment = ContentAlignment.MiddleCenter;
            //ItemCategory.Width = 100;
            //ItemCategory.IsVisible = true;
            //ItemCategory.ReadOnly = true;
            //this.dgvResult.Columns.Add(ItemCategory);

            GridViewTextBoxColumn LotNo = new GridViewTextBoxColumn();
            LotNo.FieldName = "LotNo";
            LotNo.Name = "LotNo";
            LotNo.HeaderText = "LotNo";
            LotNo.TextAlignment = ContentAlignment.MiddleCenter;
            LotNo.Width = 40;
            LotNo.IsVisible = true;
            LotNo.ReadOnly = true;
            this.dgvResult.Columns.Add(LotNo);


            GridViewTextBoxColumn Qty = new GridViewTextBoxColumn();
            Qty.FieldName = "Qty";
            Qty.Name = "Qty";
            Qty.HeaderText = "Qty";
            Qty.TextAlignment = ContentAlignment.MiddleCenter;
            Qty.Width = 40;
            Qty.IsVisible = true;
            Qty.ReadOnly = true;
            this.dgvResult.Columns.Add(Qty);

            GridViewTextBoxColumn Rate = new GridViewTextBoxColumn();
            Rate.FieldName = "Rate";
            Rate.Name = "Rate";
            Rate.HeaderText = "Rate";
            Rate.TextAlignment = ContentAlignment.MiddleCenter;
            Rate.Width = 40;
            Rate.IsVisible = true;
            Rate.ReadOnly = true;
            this.dgvResult.Columns.Add(Rate);

            GridViewTextBoxColumn TradePrice = new GridViewTextBoxColumn();
            TradePrice.FieldName = "TradePrice";
            TradePrice.Name = "TradePrice";
            TradePrice.HeaderText = "TradePrice";
            TradePrice.TextAlignment = ContentAlignment.MiddleCenter;
            TradePrice.Width = 40;
            TradePrice.IsVisible = true;
            TradePrice.ReadOnly = true;
            this.dgvResult.Columns.Add(TradePrice);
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
       // usp_SearchRequisitionLookupFromPharmacy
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

        private DataTable SearchResultsForPharmacy(int searchByID, string textvalue, int ItemID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookupFromPharmacy", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
            if (ItemID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", ItemID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", System.DBNull.Value);
            }
            dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;
        }

        private DataTable SearchResultsForConsumptions(int searchByID, string textvalue, int DepartmentID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionLookupForConsumption", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            dbAdapter.SelectCommand.Parameters.AddWithValue("@txtValue", textvalue);
            dbAdapter.SelectCommand.Parameters.AddWithValue("@searchBy", searchByID);
           
            if (DepartmentID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", DepartmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", System.DBNull.Value);
            }
            dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            DataTable dtMasterItemSetup = new DataTable("MasterItemSetup");

            dbAdapter.Fill(dtMasterItemSetup);

            return dtMasterItemSetup;
        }

        private DataTable SearchRefundConsumption(int ConsumptionID, int DepartmentID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionConsumptionRefund", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (ConsumptionID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("ConsumptionID", ConsumptionID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("ConsumptionID", System.DBNull.Value);
            }
            if (DepartmentID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", DepartmentID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", System.DBNull.Value);
            }
            if (branchid != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", branchid);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@branchId", System.DBNull.Value);
            }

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
            if (!((int)cmbSearchBy.SelectedIndex).ToString().Equals("1"))
            {
                if (txtValue.Text.Length >= 3)
                {

                    // DataTable dt;
                    if (_IsConsumption)
                    {
                        dtResult = SearchResultsForConsumptions((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID, _BranchID);

                        if (dtResult.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dtResult;
                        }
                    }
                    else
                    {
                        dtResult = SearchResultsForPharmacy((int)cmbSearchBy.SelectedIndex, txtValue.Text, 0, _BranchID);

                        if (dtResult.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dtResult;
                        }
                    }
                    //else 
                    //{
                    //    dgvResult.Columns.Clear();
                    //    if (_IsHospitalService)
                    //    {
                    //        dt = SearchResultsHS((int)cmbSearchBy.SelectedIndex, txtValue.Text, "HS", Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //    }
                    //    else
                    //    {
                    //        if (gridRow.Cells["ConsultantID"].Value != null)
                    //            dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //        else
                    //            dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //    }
                    //    if (dt.Rows.Count > 0)
                    //    {
                    //        dgvResult.DataSource = dt;
                    //    }
                    //}



                }
                else if (txtValue.Text.Length < 3)
                {
                    //dgvResult.Columns.Clear();
                }

            }
            else 
                {
                if (txtValue.Text.Length >= 13)
                {

                    // DataTable dt;
                    if (_IsConsumption)
                    {
                        dtResult = SearchResultsForConsumptions((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID, _BranchID);

                        if (dtResult.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dtResult;
                        }
                    }
                    else
                    {
                        dtResult = SearchResultsForPharmacy((int)cmbSearchBy.SelectedIndex, txtValue.Text, 0, _BranchID);

                        if (dtResult.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dtResult;
                        }
                    }
                    //else 
                    //{
                    //    dgvResult.Columns.Clear();
                    //    if (_IsHospitalService)
                    //    {
                    //        dt = SearchResultsHS((int)cmbSearchBy.SelectedIndex, txtValue.Text, "HS", Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //    }
                    //    else
                    //    {
                    //        if (gridRow.Cells["ConsultantID"].Value != null)
                    //            dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), 0, Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //        else
                    //            dt = SearchResults((int)cmbSearchBy.SelectedIndex, txtValue.Text, _DepartmentID.ToString(), Convert.ToInt32(gridRow.Cells["ConsultantID"].Value), Convert.ToInt32(gridRow.Cells["Priority"].Value), Convert.ToInt32(gridRow.Cells["ProfileID"].Value), Convert.ToInt32(gridRow.Cells["FacilityID"].Value), _BranchID);
                    //    }
                    //    if (dt.Rows.Count > 0)
                    //    {
                    //        dgvResult.DataSource = dt;
                    //    }
                    //}



                }
                else if (txtValue.Text.Length < 13)
                {
                    //dgvResult.Columns.Clear();
                }

            }
        }

        
        private void dgvResult_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (_IsConsumption)
                {
                    if (Convert.ToInt32(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString())>0) 
                    {
                        searchValues = new List<string>();
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[0].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[1].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[6].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[7].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[8].Value.ToString());
                        searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[9].Value.ToString());
                        this.Close();
                    }
                    else 
                    {
                        Helper.CustomMessage("Balance not avaialable for this Item", "Information");
                    }
                    
                }
                else
                {
                    searchValues = new List<string>();
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[0].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[1].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[6].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[7].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[8].Value.ToString());
                    searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[9].Value.ToString());
                    this.Close();
                }
            }
            catch (Exception )
            {
                
            }
            
        }

        private void frmPharmacyRequisitionSearch_Load(object sender, EventArgs e)
        {
            if (_IsRefund)
            {
                dtResult = SearchRefundConsumption(_ConsumptionID, _DepartmentID, _BranchID);

                cmbSearchBy.Visible = false;
                txtValue.Visible = false;
                if (dtResult.Rows.Count > 0)
                {
                    dgvResult.DataSource = dtResult;
                }
            }
        }
        private void dgvResult_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                try
                {
                    if (_IsConsumption)
                    {
                        if (Convert.ToInt32(dgvResult.CurrentRow.Cells[3].Value.ToString()) > 0)
                        {
                            searchValues = new List<string>();
                            searchValues.Add(dgvResult.CurrentRow.Cells[0].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[1].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[2].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[3].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[4].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[5].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[6].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[7].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[8].Value.ToString());
                            searchValues.Add(dgvResult.CurrentRow.Cells[9].Value.ToString());
                            this.Close();
                        }
                        else
                        {
                            Helper.CustomMessage("Balance not avaialable for this Item", "Information");
                        }

                    }
                    else 
                    {
                        searchValues = new List<string>();
                        searchValues.Add(dgvResult.CurrentRow.Cells[0].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[1].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[2].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[3].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[4].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[5].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[6].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[7].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[8].Value.ToString());
                        searchValues.Add(dgvResult.CurrentRow.Cells[9].Value.ToString());
                        this.Close();
                    }
                    
                }
                catch (Exception)
                {

                }
            }
        }

        private void txtValue_Validated(object sender, EventArgs e)
        {
           
        }

        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            //////if (e.KeyCode == Keys.Enter)
            //////{
               
            //////}
        }
    }
}
