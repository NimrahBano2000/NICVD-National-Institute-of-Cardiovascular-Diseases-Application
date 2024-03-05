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
using Telerik.WinControls;
using Telerik.WinControls.UI;
using Utilities;


namespace Security
{
    public partial class frmPharmacyInvoiceRequisitionSearch : RadForm
    {
        int _BranchID = 0;
        int _DepartmentID = 0;
        bool _IsHospitalService =false;
        bool _IsRefund = false;
        bool IsFromMenu = false;
        string _CostCenter =string.Empty;
        int ConsultantID = 0;
        int ProfileID = 0;
        int Priority = 0;
        int FacilityID = 0;
        int _InvoiceID = 0;
        GridViewRowInfo gridRow;
        public List<string> searchValues { get; set; }
        DataTable dtPharmacy = new DataTable();
        public frmPharmacyInvoiceRequisitionSearch(int BranchID, int DepartmentID)
        {
            InitializeComponent();
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;

            _setDataTable();
            _setDataGrid();
            
        }
     

     

        public frmPharmacyInvoiceRequisitionSearch(int BranchID, int DepartmentID,GridViewRowInfo GridRow)
        {

            InitializeComponent();
            gridRow = GridRow;
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _setDataTable();
            _setDataGrid();
            
        }

        public frmPharmacyInvoiceRequisitionSearch(int BranchID, int DepartmentID,int InvoiceID, bool IsRefund)
        {

            InitializeComponent();
            _IsRefund = IsRefund;
            _BranchID = BranchID;
            _DepartmentID = DepartmentID;
            _InvoiceID = InvoiceID;
            _setDataTable();
            _setDataGrid();

        }
        private void _setDataGrid()
        {
            dgvResult.AutoGenerateColumns = false;
            dgvResult.Columns.Clear();
            dgvResult.DataSource = dtPharmacy;
            //0
            GridViewTextBoxColumn ItemCode = new GridViewTextBoxColumn();
            ItemCode.FieldName = "ItemCode";
            ItemCode.Name = "ItemCode";
            ItemCode.HeaderText = "ItemCode";
            ItemCode.Width = 55;
            ItemCode.IsVisible = false;
            this.dgvResult.Columns.Add(ItemCode);

            //1
            GridViewTextBoxColumn GenericID = new GridViewTextBoxColumn();
            GenericID.FieldName = "GenericID";
            GenericID.Name = "GenericID";
            GenericID.HeaderText = "GenericID";
            GenericID.Width = 158;
            GenericID.ReadOnly = true;
            GenericID.TextAlignment = ContentAlignment.MiddleCenter;
            GenericID.IsVisible = false;
            this.dgvResult.Columns.Add(GenericID);

            //2
            GridViewTextBoxColumn GenericName = new GridViewTextBoxColumn();
            GenericName.FieldName = "GenericName";
            GenericName.Name = "GenericName";
            GenericName.HeaderText = "GenericName";
            GenericName.TextAlignment = ContentAlignment.MiddleCenter;
            GenericName.Width = 180;
            GenericName.IsVisible = true;
            GenericName.ReadOnly = true;
            this.dgvResult.Columns.Add(GenericName);

            //3
            GridViewTextBoxColumn ItemName = new GridViewTextBoxColumn();
            ItemName.FieldName = "ItemName";
            ItemName.Name = "ItemName";
            ItemName.HeaderText = "ItemName";
            ItemName.TextAlignment = ContentAlignment.MiddleCenter;
            ItemName.Width = 180;
            ItemName.IsVisible = true;
            ItemName.ReadOnly = true;
            this.dgvResult.Columns.Add(ItemName);



            //4
            GridViewTextBoxColumn Balance = new GridViewTextBoxColumn();
            Balance.FieldName = "Balance";
            Balance.Name = "Balance";
            Balance.HeaderText = "Qty";
            Balance.TextAlignment = ContentAlignment.MiddleCenter;
            Balance.Width = 40;
            Balance.IsVisible = true;
            Balance.ReadOnly = true;
            this.dgvResult.Columns.Add(Balance);

            //5
            GridViewTextBoxColumn CostCenterID = new GridViewTextBoxColumn();
            CostCenterID.FieldName = "CostCenterID";
            CostCenterID.Name = "CostCenterID";
            CostCenterID.HeaderText = "CostCenterID";
            CostCenterID.Width = 50;
            CostCenterID.ReadOnly = false;
            CostCenterID.IsVisible = false;
            this.dgvResult.Columns.Add(CostCenterID);


            //6
            GridViewTextBoxColumn FacilityID = new GridViewTextBoxColumn();
            FacilityID.FieldName = "FacilityID";
            FacilityID.Name = "FacilityID";
            FacilityID.HeaderText = "FacilityID";
            FacilityID.TextAlignment = ContentAlignment.MiddleCenter;
            FacilityID.Width = 60;
            FacilityID.IsVisible = false;
            FacilityID.ReadOnly = false;
            this.dgvResult.Columns.Add(FacilityID);


            //7
            GridViewTextBoxColumn Dose = new GridViewTextBoxColumn();
            Dose.FieldName = "Dose";
            Dose.Name = "Dose";
            Dose.HeaderText = "Dose";
            Dose.TextAlignment = ContentAlignment.MiddleCenter;
            Dose.Width = 30;
            Dose.IsVisible = false;
            Dose.ReadOnly = true;
            this.dgvResult.Columns.Add(Dose);


            //8
            GridViewTextBoxColumn RouteID = new GridViewTextBoxColumn();
            RouteID.FieldName = "RouteID";
            RouteID.Name = "RouteID";
            RouteID.HeaderText = "RouteID";
            RouteID.TextAlignment = ContentAlignment.MiddleCenter;
            RouteID.Width = 40;
            RouteID.IsVisible = false;
            RouteID.ReadOnly = true;
            this.dgvResult.Columns.Add(RouteID);

            //9
            GridViewTextBoxColumn Route = new GridViewTextBoxColumn();
            Route.FieldName = "Route";
            Route.Name = "Route";
            Route.HeaderText = "Route";
            Route.TextAlignment = ContentAlignment.MiddleCenter;
            Route.Width = 36;
            Route.IsVisible = false;
            Route.ReadOnly = true;
            this.dgvResult.Columns.Add(Route);

            //10
            GridViewTextBoxColumn DurationID = new GridViewTextBoxColumn();
            DurationID.FieldName = "DurationID";
            DurationID.Name = "DurationID";
            DurationID.HeaderText = "DurationID";
            DurationID.TextAlignment = ContentAlignment.MiddleCenter;
            DurationID.Width = 40;
            DurationID.IsVisible = false;
            DurationID.ReadOnly = true;
            this.dgvResult.Columns.Add(DurationID);

            //11
            GridViewTextBoxColumn SignaID = new GridViewTextBoxColumn();
            SignaID.FieldName = "SignaID";
            SignaID.Name = "SignaID";
            SignaID.HeaderText = "SignaID";
            SignaID.TextAlignment = ContentAlignment.MiddleCenter;
            SignaID.Width = 40;
            SignaID.IsVisible = false;
            SignaID.ReadOnly = true;
            this.dgvResult.Columns.Add(SignaID);

            //12
            GridViewTextBoxColumn Rate = new GridViewTextBoxColumn();
            Rate.FieldName = "Rate";
            Rate.Name = "Rate";
            Rate.HeaderText = "Rate";
            Rate.TextAlignment = ContentAlignment.MiddleCenter;
            Rate.Width = 65;
            Rate.IsVisible = true;
            Rate.ReadOnly = true;
            this.dgvResult.Columns.Add(Rate);

            //13
            GridViewTextBoxColumn ReQty = new GridViewTextBoxColumn();
            ReQty.FieldName = "Qty";
            ReQty.Name = "ReqQty";
            ReQty.HeaderText = "ReqQty";
            ReQty.Width = 44;
            ReQty.ReadOnly = true;
            ReQty.IsVisible = false;
            this.dgvResult.Columns.Add(ReQty);

            //14
            GridViewTextBoxColumn ExpiryDate = new GridViewTextBoxColumn();
            ExpiryDate.FieldName = "ExpiryDate";
            ExpiryDate.Name = "ExpiryDate";
            ExpiryDate.HeaderText = "ExpiryDate";
            ExpiryDate.TextAlignment = ContentAlignment.MiddleCenter;
            ExpiryDate.Width = 80;
            ExpiryDate.IsVisible = true;
            ExpiryDate.ReadOnly = false;
            this.dgvResult.Columns.Add(ExpiryDate);

            //15
            GridViewTextBoxColumn BatchNo = new GridViewTextBoxColumn();
            BatchNo.FieldName = "BatchNo";
            BatchNo.Name = "BatchNo";
            BatchNo.HeaderText = "BatchNo";
            BatchNo.TextAlignment = ContentAlignment.MiddleCenter;
            BatchNo.Width = 80;
            BatchNo.IsVisible = true;
            BatchNo.ReadOnly = true;
            this.dgvResult.Columns.Add(BatchNo);

            //16
            GridViewTextBoxColumn LotNo = new GridViewTextBoxColumn();
            LotNo.FieldName = "LotNo";
            LotNo.Name = "LotNo";
            LotNo.HeaderText = "LotNo";
            LotNo.Width = 80;
            LotNo.ReadOnly = true;
            LotNo.IsVisible = true;
            this.dgvResult.Columns.Add(LotNo);

            //17
            GridViewTextBoxColumn TradePrice = new GridViewTextBoxColumn();
            TradePrice.FieldName = "TradePrice";
            TradePrice.Name = "TradePrice";
            TradePrice.HeaderText = "TradePrice";
            TradePrice.Width = 80;
            TradePrice.ReadOnly = true;
            TradePrice.IsVisible = true;
            this.dgvResult.Columns.Add(TradePrice);
        }

        private void _setDataTable()
        {
            dtPharmacy.Rows.Clear();
            dtPharmacy = new DataTable();

            //dtEmergency.Columns.Add("SNo", typeof(int));
            //dtEmergency.Columns.Add("RequisitionHID", typeof(int));
            //dtEmergency.Columns.Add("SlipNo", typeof(string));
            dtPharmacy.Columns.Add("ItemCode", typeof(int));
            dtPharmacy.Columns.Add("GenericID", typeof(int));
            dtPharmacy.Columns.Add("GenericName", typeof(string));
            dtPharmacy.Columns.Add("ItemName", typeof(string));
            dtPharmacy.Columns.Add("Balance", typeof(decimal));
            dtPharmacy.Columns.Add("ExpiryDate", typeof(DateTime));
            dtPharmacy.Columns.Add("BatchNo", typeof(string));
            dtPharmacy.Columns.Add("LotNo", typeof(string));
            dtPharmacy.Columns.Add("CostCenterID", typeof(int));
            dtPharmacy.Columns.Add("FacilityID", typeof(int));
            dtPharmacy.Columns.Add("MeasurementUnit", typeof(string));
            dtPharmacy.Columns.Add("DurationID", typeof(int));
            dtPharmacy.Columns.Add("Dose", typeof(decimal));
            dtPharmacy.Columns.Add("Qty", typeof(decimal));
            dtPharmacy.Columns.Add("RouteID", typeof(int));
            dtPharmacy.Columns.Add("SignaID", typeof(int));
            dtPharmacy.Columns.Add("Route", typeof(string));
            dtPharmacy.Columns.Add("SignaDuration", typeof(string));
            dtPharmacy.Columns.Add("Rate", typeof(decimal));
            dtPharmacy.Columns.Add("TradePrice", typeof(decimal));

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

        private DataTable SearchResultsForPharmacy(int searchByID, string textvalue, int ItemID, int DepartmentID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchLookupPharmacyAllItem", dbConn);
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

        private DataTable SearchRequestedItemPharmacy(int ReqID, int DepartmentID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionItemPharmacy", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

      
            if (ReqID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReqID", ReqID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@ReqID", System.DBNull.Value);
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

        private DataTable SearchInvoiceItemPharmacy(int InvoiceID, int DepartmentID, int branchid)
        {
            if (Connection.HMSConnection.State == ConnectionState.Open)
                Connection.HMSConnection.Close();
            SqlConnection dbConn = Utilities.Connection.HMSConnection;
            SqlDataAdapter dbAdapter = new SqlDataAdapter("usp_SearchRequisitionItemPharmacyRefund", dbConn);
            dbAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


            if (InvoiceID != 0)
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceID", InvoiceID);
            }
            else
            {
                dbAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceID", System.DBNull.Value);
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
        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((int)cmbSearchBy.SelectedIndex).ToString().Equals("1"))
            {
                if (txtValue.Text.Length >= 3)
                {



                    dtPharmacy = SearchResultsForPharmacy((int)cmbSearchBy.SelectedIndex, txtValue.Text, 0, _DepartmentID, 0);


                    if (dtPharmacy.Rows.Count > 0)
                    {

                        dgvResult.DataSource = dtPharmacy.DefaultView.ToTable(true, "ItemCode", "GenericID", "GenericName", "ItemName", "Balance", "ExpiryDate", "BatchNo", "LotNo", "CostCenterID", "FacilityID", "MeasurementUnit", "DurationID", "Dose", "Qty", "RouteID", "SignaID", "Route", "SignaDuration", "Rate", "TradePrice");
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
                    dtPharmacy.Rows.Clear();
                    dgvResult.DataSource = dtPharmacy;
                }
            }
            else 
            {
                if (txtValue.Text.Length >= 13)
                {



                    dtPharmacy = SearchResultsForPharmacy((int)cmbSearchBy.SelectedIndex, txtValue.Text, 0, _DepartmentID, 0);


                    if (dtPharmacy.Rows.Count > 0)
                    {

                        dgvResult.DataSource = dtPharmacy.DefaultView.ToTable(true, "ItemCode", "GenericID", "GenericName", "ItemName", "Balance", "ExpiryDate", "BatchNo", "LotNo", "CostCenterID", "FacilityID", "MeasurementUnit", "DurationID", "Dose", "Qty", "RouteID", "SignaID", "Route", "SignaDuration", "Rate", "TradePrice");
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
                    dtPharmacy.Rows.Clear();
                    dgvResult.DataSource = dtPharmacy;
                }

            }
        }

        
        private void dgvResult_CellDoubleClick(object sender, GridViewCellEventArgs e)
        {
            try
            {
                if (Convert.ToDecimal(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString()) > 0) 
                { 
                searchValues = new List<string>();
               // ItemCode
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[0].Value.ToString());
               // GenericID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[1].Value.ToString());
               // GenericName
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[2].Value.ToString());
              //  ItemName
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[3].Value.ToString());
                //Balance
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[4].Value.ToString());
               // CostCenterID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[5].Value.ToString());
                //FacilityID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[6].Value.ToString());
               // Dose
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[7].Value.ToString());
                //RouteID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[8].Value.ToString());
               // Route
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[9].Value.ToString());
              //  DurationID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[10].Value.ToString());
                // SignaID
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[11].Value.ToString());
                // Rate
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[12].Value.ToString());
                //ReqQty
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[13].Value.ToString());
                //Exipry
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[14].Value.ToString());
                //BatchNo
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[15].Value.ToString());
                //LatNo
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[16].Value.ToString());
               //Trade Price
                searchValues.Add(dgvResult.Rows[e.RowIndex].Cells[17].Value.ToString());
                    this.Close();
                }
                else 
                {
                    Helper.CustomMessage("Stock not Available for the Item. ", "Stock Information", RadMessageIcon.Info, MessageBoxButtons.OK);
                }
            }
            catch (Exception )
            {
                
            }
            
        }

        private void frmPharmacyInvoiceRequisitionSearch_Load(object sender, EventArgs e)
        {

            if (_IsRefund) 
            {
                try
                {
                    tgRecord.Enabled = false;
                        int InvoiceID = _InvoiceID;
                        dtPharmacy = SearchInvoiceItemPharmacy(Convert.ToInt32(_InvoiceID), _DepartmentID, _BranchID);

                        if (dtPharmacy.Rows.Count > 0)
                        {
                            dgvResult.DataSource = dtPharmacy;
                        }
                    
                }
                catch (Exception)
                {

                }
            }
            try 
            {
                if (gridRow != null)
                {
                    object PharmacyRequisition = gridRow.Cells["RequisitionHID"].Value.ToString();
                    dtPharmacy = SearchRequestedItemPharmacy(Convert.ToInt32(PharmacyRequisition), _DepartmentID, _BranchID);

                    if (dtPharmacy.Rows.Count > 0)
                    {
                        dgvResult.DataSource = dtPharmacy;
                    }
                }
            }
            catch (Exception ) 
            { 
            
            }
           
        }

        private void tgRecord_ValueChanged(object sender, EventArgs e)
        {
            if (tgRecord.Value == true)
            {
                pnlFilter.Visible = false;
            }
            else 
            {
                pnlFilter.Visible = true;
            }
        }

        private void dgvResult_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    searchValues = new List<string>();
                    // ItemCode
                    searchValues.Add(dgvResult.CurrentRow.Cells[0].Value.ToString());
                    // GenericID
                    searchValues.Add(dgvResult.CurrentRow.Cells[1].Value.ToString());
                    // GenericName
                    searchValues.Add(dgvResult.CurrentRow.Cells[2].Value.ToString());
                    //  ItemName
                    searchValues.Add(dgvResult.CurrentRow.Cells[3].Value.ToString());
                    //Balance
                    searchValues.Add(dgvResult.CurrentRow.Cells[4].Value.ToString());
                    // CostCenterID
                    searchValues.Add(dgvResult.CurrentRow.Cells[5].Value.ToString());
                    //FacilityID
                    searchValues.Add(dgvResult.CurrentRow.Cells[6].Value.ToString());
                    // Dose
                    searchValues.Add(dgvResult.CurrentRow.Cells[7].Value.ToString());
                    //RouteID
                    searchValues.Add(dgvResult.CurrentRow.Cells[8].Value.ToString());
                    // Route
                    searchValues.Add(dgvResult.CurrentRow.Cells[9].Value.ToString());
                    //  DurationID
                    searchValues.Add(dgvResult.CurrentRow.Cells[10].Value.ToString());
                    // SignaID
                    searchValues.Add(dgvResult.CurrentRow.Cells[11].Value.ToString());
                    // Rate
                    searchValues.Add(dgvResult.CurrentRow.Cells[12].Value.ToString());
                    //ReqQty
                    searchValues.Add(dgvResult.CurrentRow.Cells[13].Value.ToString());
                    //Exipry
                    searchValues.Add(dgvResult.CurrentRow.Cells[14].Value.ToString());
                    //BatchNo
                    searchValues.Add(dgvResult.CurrentRow.Cells[15].Value.ToString());
                    //LatNo
                    searchValues.Add(dgvResult.CurrentRow.Cells[16].Value.ToString());

                    this.Close();
                }
                catch (Exception)
                {

                }
            }
        }
    }
}
