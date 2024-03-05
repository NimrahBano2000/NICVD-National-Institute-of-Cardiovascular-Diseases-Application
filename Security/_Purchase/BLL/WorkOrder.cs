using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class WorkOrder
    {
		#region  Attributes 

		private Int32 m_nId = 0;
        public int ApprovalCycleID { get; set; } = 0;
        public int PRWOID { get; set; } = 0;
        public int CostCenterID { get; set; } = 0;

		private String m_strWorkOrderNo = String.Empty;
        
		private DateTime m_dtWorkOrderDate = Helper.GetDefaultDateTime();

		private Int32 m_nWorkOrderTypeID = 0;

		private Int32 m_nSupplierID = 0;

		private Int32 m_nPayTermID = 0;

		private String m_strWorkScope = String.Empty;
        public decimal TaxPercent { get; set; } = 0;
        public decimal TaxAmount { get; set; } = 0;

		//private Decimal m_dRate = 0;
        public Boolean IsJobCompleted { get; set; } = false;
        public Boolean IsPHODApproves { get; set; } = false;
        public Boolean IsPHODRejects { get; set; } = false;
        public Boolean IsBilled { get; set; } = false;

		//private Int32 m_nNoofJobs = 0;

		private Decimal m_dAmount = 0;

		private Decimal m_dDiscountPercentage = 0;

		private Decimal m_dDiscountAmount = 0;

		private Decimal m_dNetAmount = 0;

		private DateTime m_dtJobCompleteDate = Helper.GetDefaultDateTime();

		private Int32 m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private String m_strInsertedTerminal = Helper.Terminal;

		private String m_strInsertedTerminalIP = Helper.TerminalIP;
        private Int32 m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private String m_strUpdatedTerminal = Helper.Terminal;

        private String m_strUpdatedTerminalIP = Helper.TerminalIP;

		private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

		private Boolean m_bIsActive = true;

		private Int32 m_nBranchID = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

		public String WorkOrderNo
		{
			get
			{
				return m_strWorkOrderNo;

			}
			set
			{
				m_strWorkOrderNo = value;

			}
		}

		public DateTime WorkOrderDate
		{
			get
			{
				return m_dtWorkOrderDate;

			}
			set
			{
				m_dtWorkOrderDate = value;

			}
		}

		public Int32 WorkOrderTypeID
		{
			get
			{
				return m_nWorkOrderTypeID;

			}
			set
			{
				m_nWorkOrderTypeID = value;

			}
		}

		public Int32 SupplierID
		{
			get
			{
				return m_nSupplierID;

			}
			set
			{
				m_nSupplierID = value;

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

		public String WorkScope
		{
			get
			{
				return m_strWorkScope;

			}
			set
			{
				m_strWorkScope = value;

			}
		}

		//public Decimal Rate
		//{
		//	get
		//	{
		//		return m_dRate;

		//	}
		//	set
		//	{
		//		m_dRate = value;

		//	}
		//}

		//public Int32 NoofJobs
		//{
		//	get
		//	{
		//		return m_nNoofJobs;

		//	}
		//	set
		//	{
		//		m_nNoofJobs = value;

		//	}
		//}

		public Decimal Amount
		{
			get
			{
				return m_dAmount;

			}
			set
			{
				m_dAmount = value;

			}
		}

		public Decimal DiscountPercentage
		{
			get
			{
				return m_dDiscountPercentage;

			}
			set
			{
				m_dDiscountPercentage = value;

			}
		}

		public Decimal DiscountAmount
		{
			get
			{
				return m_dDiscountAmount;

			}
			set
			{
				m_dDiscountAmount = value;

			}
		}

		public Decimal NetAmount
		{
			get
			{
				return m_dNetAmount;

			}
			set
			{
				m_dNetAmount = value;

			}
		}

		public DateTime JobCompleteDate
		{
			get
			{
				return m_dtJobCompleteDate;

			}
			set
			{
				m_dtJobCompleteDate = value;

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

		public Int32 BranchID
		{
			get
			{
				return m_nBranchID;

			}
			set
			{
				m_nBranchID = value;

			}
		}

		#endregion

		#region  Methods 

		#endregion

	}
}

