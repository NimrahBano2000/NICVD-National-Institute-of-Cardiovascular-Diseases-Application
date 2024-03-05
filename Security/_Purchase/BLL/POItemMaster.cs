using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class POItemMaster
    {
		#region  Attributes

        private Int32 m_nId = 0;
        public int ReqCostCenter { get; set; } = 0;
        public string ReqNo { get; set; } = string.Empty;

		private String m_strPurchaseOrderNo = String.Empty;

		private Int32 m_nPOTypeID = 0;

		private Int32 m_nPayTermID = 0;

		private Int32 m_nVendorID = 0;
        public decimal DiscountAmount { get; set; } = 0;
        public decimal TaxAmount { get; set; } = 0;
        public bool IsAdvancePayment { get; set; } = false;
        public bool IsSalesTaxApplied { get; set; } = false;
        public bool IsSEDApplied { get; set; } = false;
        public decimal AdvanceAmount { get; set; }=0;
        public bool IsAuditApproved { get; set; } = false;
        public bool IsAuditRejected { get; set; } = false;
        public int AuditApprovalBy { get; set; } = 0;
		public decimal FreightCharge { get; set; } = 0;
        public decimal HandlingCharge { get; set; } = 0;
        public decimal OtherCharges { get; set; } = 0;
        public string AmountInWords { get; set; }
		public bool isApproved { get; set; } = false;
        public bool isRejected { get; set; } = false;
		public DateTime POApprovedOn { get; set; }
		private String m_strRemarks = String.Empty;

		private Decimal m_dTotalAmount = 0;

		private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

        private Int16 m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

		

		#endregion

		#region  Constructors 

		#endregion

		#region  Properties 

		public Int32 Id
		{
			get
			{
				return m_nId;

			}
			set
			{
				m_nId = value;

			}
		}

		public String PurchaseOrderNo
		{
			get
			{
				return m_strPurchaseOrderNo;

			}
			set
			{
				m_strPurchaseOrderNo = value;

			}
		}

		public Int32 POTypeID
		{
			get
			{
				return m_nPOTypeID;

			}
			set
			{
				m_nPOTypeID = value;

			}
		}

		public Int32 PayTermID
		{
			get
			{
				return m_nPayTermID;

			}
			set
			{
				m_nPayTermID = value;

			}
		}

		public Int32 VendorID
		{
			get
			{
				return m_nVendorID;

			}
			set
			{
				m_nVendorID = value;

			}
		}

		public String Remarks
		{
			get
			{
				return m_strRemarks;

			}
			set
			{
				m_strRemarks = value;

			}
		}

		public Decimal TotalAmount
		{
			get
			{
				return m_dTotalAmount;

			}
			set
			{
				m_dTotalAmount = value;

			}
		}

		public Boolean IsActive
		{
			get
			{
				return m_bIsActive;

			}
			set
			{
				m_bIsActive = value;

			}
		}

		public Int32 CreatedBy
		{
			get
			{
				return m_nCreatedBy;

			}
			set
			{
				m_nCreatedBy = value;

			}
		}

		public DateTime CreatedOn
		{
			get
			{
				return m_dtCreatedOn;

			}
			set
			{
				m_dtCreatedOn = value;

			}
		}

		public Int32 UpdatedBy
		{
			get
			{
				return m_nUpdatedBy;

			}
			set
			{
				m_nUpdatedBy = value;

			}
		}

		public DateTime UpdatedOn
		{
			get
			{
				return m_dtUpdatedOn;

			}
			set
			{
				m_dtUpdatedOn = value;

			}
		}

		public String InsertedTerminal
		{
			get
			{
				return m_strInsertedTerminal;

			}
			set
			{
				m_strInsertedTerminal = value;

			}
		}

		public String UpdatedTerminal
		{
			get
			{
				return m_strUpdatedTerminal;

			}
			set
			{
				m_strUpdatedTerminal = value;

			}
		}

		public String InsertedTerminalIP
		{
			get
			{
				return m_strInsertedTerminalIP;

			}
			set
			{
				m_strInsertedTerminalIP = value;

			}
		}

		public String UpdatedTerminalIP
		{
			get
			{
				return m_strUpdatedTerminalIP;

			}
			set
			{
				m_strUpdatedTerminalIP = value;

			}
		}

		public Int16 BranchId
		{
			get
			{
				return m_nBranchId;

			}
			set
			{
                m_nBranchId = value;

			}
		}

		#endregion

		#region  Methods 

		#endregion

	}
}
