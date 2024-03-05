using System;
using Utilities;

namespace Security
{
    public class PR_ItemMaster
    {
		#region  Attributes

        private Int32 m_nId = 0;
		
        private String m_strPRINo = String.Empty;

		private String m_strItemReqNo = String.Empty;

		private Int32 m_nPRPayCategory = 0;

		//private Int32 m_nCostCenterID = 0;
        public int SupplierID { get; set; } = 0;
        public string DocumentNo { get; set; } = string.Empty;
        public DateTime DocumentDate { get; set; } = Helper.ServerTime();

		private String m_strRemarks = String.Empty;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;
        public bool IsHODApproved { get; set; } = false;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;
        public string CancellationTerminal { get; set; }=Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;
        public bool IsCancelled { get; set; } = false;
        public string CancellationReason { get; set; } = String.Empty;
        public int CancellationApprovedBy { get; set; } = 0;
        public DateTime CancelledOn { get; set; }

        private bool m_bIsActive = true;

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

		public String PRINo
		{
			get
			{
				return m_strPRINo;

			}
			set
			{
				m_strPRINo = value;

			}
		}

		//public String ItemReqNo
		//{
		//	get
		//	{
		//		return m_strItemReqNo;

		//	}
		//	set
		//	{
		//		m_strItemReqNo = value;

		//	}
		//}

		public Int32 PRPayCategory
		{
			get
			{
				return m_nPRPayCategory;

			}
			set
			{
				m_nPRPayCategory = value;

			}
		}

		//public Int32 CostCenterID
		//{
		//	get
		//	{
		//		return m_nCostCenterID;

		//	}
		//	set
		//	{
		//		m_nCostCenterID = value;

		//	}
		//}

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
