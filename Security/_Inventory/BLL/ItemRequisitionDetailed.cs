using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class ItemRequisitionDetailed
    {
		#region  Attributes

        private Int32 m_nId = 0;

		private String m_strReqNo = String.Empty;
        public int ReqID { get; set; } = 0;
        public int ItemID { get; set; }
        public bool IsCancelled { get; set; } = false;
		private Decimal m_dRequiredQty = 0;
		public decimal IssueQtyBalance { get; set; } = 0;
        public int PRQty { get; set; } = 0;
        public string Remarks { get; set; } = string.Empty;

		private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

		private string m_strInsertedTerminal = Helper.Terminal;

		private string m_strInsertedTerminalIP = Helper.TerminalIP;

		//      private Boolean m_bIsHODApproved = false;

		//      private Boolean m_bIsHODRejected = false;

		//      public Decimal HODQty { get; set; }
		//      public string HODTerminal { get; set; } = Helper.Terminal;
		//public string HODTerminalIP { get; set; } = Helper.TerminalIP;
		//      public DateTime HODStatusUpdateOn { get; set; }
		//      public int HODApprovalBy { get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;

		//private Boolean m_bIsAuditApproved = false;
		//      private Boolean m_bIsAuditRejected = false;
		//private Decimal m_dAuditQty = 0;
		//      public string AuditTerminal { get; set; } = Helper.Terminal;
		//      public string AuditTerminalIP { get; set; } = Helper.TerminalIP;
		//      public DateTime AuditStatusUpdateOn { get; set; }
		//      public int AuditedBy { get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;

		//private Boolean m_bIsCOOApproved = false;
		//      private Boolean m_bIsCommitteeRejects = false;
		//      public DateTime COOStatusUpdateOn { get; set; }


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

		public String ReqNo
		{
			get
			{
				return m_strReqNo;

			}
			set
			{
				m_strReqNo = value;

			}
		}

		

		public Decimal RequiredQty
		{
			get
			{
				return m_dRequiredQty;

			}
			set
			{
				m_dRequiredQty = value;

			}
		}

		//public Decimal AuditQty
		//{
		//	get
		//	{
		//		return m_dAuditQty;

		//	}
		//	set
		//	{
		//		m_dAuditQty = value;

		//	}
		//}

		//public Boolean IsHODApproved
		//{
		//	get
		//	{
		//		return m_bIsHODApproved;

		//	}
		//	set
		//	{
		//		m_bIsHODApproved = value;

		//	}
		//}

		//public Boolean IsAuditApproved
		//{
		//	get
		//	{
		//		return m_bIsAuditApproved;

		//	}
		//	set
		//	{
		//		m_bIsAuditApproved = value;

		//	}
		//}

		//public Boolean IsCOOApproved
		//{
		//	get
		//	{
		//		return m_bIsCOOApproved;

		//	}
		//	set
		//	{
		//		m_bIsCOOApproved = value;

		//	}
		//}

		//public Boolean IsHODRejected
		//{
		//	get
		//	{
		//		return m_bIsHODRejected;

		//	}
		//	set
		//	{
		//		m_bIsHODRejected = value;

		//	}
		//}

		//public Boolean IsAuditRejected
		//{
		//	get
		//	{
		//		return m_bIsAuditRejected;

		//	}
		//	set
		//	{
		//		m_bIsAuditRejected = value;

		//	}
		//}

		//public Boolean IsCommitteeRejects
		//{
		//	get
		//	{
		//		return m_bIsCommitteeRejects;

		//	}
		//	set
		//	{
		//		m_bIsCommitteeRejects = value;

		//	}
		//}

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

		#endregion

		#region  Methods 

		#endregion
	}
}
