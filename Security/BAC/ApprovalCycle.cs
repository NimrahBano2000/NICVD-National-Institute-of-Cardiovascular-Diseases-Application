using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Security;
using Utilities;

namespace Security
{
    public class ApprovalCycle
	{
		#region  Attributes 

		private Int32 m_nId = 0;

		private String m_strDocumentNo = String.Empty;

		private Boolean m_bIsReferedToPurchase = false;

		private Boolean m_bIsReferedToStore = false;

		private Decimal m_dHODQty = 0;
        public string ReqNo { get; set; }=String.Empty;

		private Decimal m_dAuditQty = 0;
        public int ItemGenericID { get; set; } = 0;
        public int ItemID { get; set; } = 0;
        public Decimal PRBalance { get; set; } = 0;
		public Decimal ITNBalanceQty { get; set; } = 0;

		private Boolean m_bIsHODApproved = false;

		private Boolean m_bIsHODRejected = false;

		private Boolean m_bIsReferedToDept = false;

		private Int32 m_nReferDeptID = 0;
        public string AuditRemarks { get; set; }=String.Empty;

		private String m_strDeptComment = String.Empty;

		private Boolean m_bReferDeptApproves = false;

		private Boolean m_bReferDeptRejects = false;

		private Boolean m_bIsPHODApproves = false;

		private Boolean m_bIsPHODRejects = false;

		private Boolean m_bIsAuditApproved = false;

		private Boolean m_bIsAuditRejected = false;

		private Int32 m_nAuditedBy = 0;

		private Boolean m_bIsCommitteeApproves = false;

		private Boolean m_bIsCommitteeRejects = false;

		private Boolean m_bIsCFOApproves = false;

		private Boolean m_bIsCFORejects = false;

		private Boolean m_bIsEDApproves = false;

		private Boolean m_bIsEDRejects = false;

		private DateTime m_dtHODStatusUpdateOn = Helper.GetDefaultDateTime();

		private DateTime m_dtPHODStatusUpdateOn = Helper.GetDefaultDateTime();

		private DateTime m_dtAuditStatusUpdateOn = Helper.GetDefaultDateTime();

		private DateTime m_dtPCommitteeStatusUpdatesOn = Helper.GetDefaultDateTime();

		private DateTime m_dtCFOStatusUpdatesOn = Helper.GetDefaultDateTime();

		private DateTime m_dtEDStatusUpdatesOn = Helper.GetDefaultDateTime();

		private String m_strHODTerminal = String.Empty;

		private String m_strPHODTerminal = String.Empty;

		private String m_strAuditTerminal = String.Empty;

		private String m_strCommitteeTerminal = String.Empty;

		private String m_strCFOTerminal = String.Empty;

		private String m_strEDTerminal = String.Empty;

		private String m_strHODTerminalIP = String.Empty;

		private String m_strPHODTerminalIP = String.Empty;

		private String m_strAuditTerminalIP = String.Empty;

		private String m_strCommitteeTerminalIP = String.Empty;

		private String m_strCFOTerminalIP = String.Empty;

		private String m_strEDTerminalIP = String.Empty;

		private Int32 m_nHODApprovalBy = Session.getObject(null).MasterUserCreation.UserID;

		private Int32 m_nPHODApproveBy = Session.getObject(null).MasterUserCreation.UserID;

		private Int32 m_nCommitteeApprovedBy = Session.getObject(null).MasterUserCreation.UserID;

		private Int32 m_nCFOApprovedBy = Session.getObject(null).MasterUserCreation.UserID;

		private Int32 m_nEDApprovedBy = Session.getObject(null).MasterUserCreation.UserID;
		public int ApprovalStepID { get; set; }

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

		public String DocumentNo
		{
			get
			{
				return m_strDocumentNo;

			}
			set
			{
				m_strDocumentNo = value;

			}
		}
		
		public Boolean IsReferedToPurchase
		{
			get
			{
				return m_bIsReferedToPurchase;

			}
			set
			{
				m_bIsReferedToPurchase = value;

			}
		}

		public Boolean IsReferedToStore
		{
			get
			{
				return m_bIsReferedToStore;

			}
			set
			{
				m_bIsReferedToStore = value;

			}
		}

		public Decimal HODQty
		{
			get
			{
				return m_dHODQty;

			}
			set
			{
				m_dHODQty = value;

			}
		}

		public Decimal AuditQty
		{
			get
			{
				return m_dAuditQty;

			}
			set
			{
				m_dAuditQty = value;

			}
		}

		public Boolean IsHODApproved
		{
			get
			{
				return m_bIsHODApproved;

			}
			set
			{
				m_bIsHODApproved = value;

			}
		}

		public Boolean IsHODRejected
		{
			get
			{
				return m_bIsHODRejected;

			}
			set
			{
				m_bIsHODRejected = value;

			}
		}

		public Boolean IsReferedToDept
		{
			get
			{
				return m_bIsReferedToDept;

			}
			set
			{
				m_bIsReferedToDept = value;

			}
		}

		public Int32 ReferDeptID
		{
			get
			{
				return m_nReferDeptID;

			}
			set
			{
				m_nReferDeptID = value;

			}
		}

		public String DeptComment
		{
			get
			{
				return m_strDeptComment;

			}
			set
			{
				m_strDeptComment = value;

			}
		}

		public Boolean ReferDeptApproves
		{
			get
			{
				return m_bReferDeptApproves;

			}
			set
			{
				m_bReferDeptApproves = value;

			}
		}

		public Boolean ReferDeptRejects
		{
			get
			{
				return m_bReferDeptRejects;

			}
			set
			{
				m_bReferDeptRejects = value;

			}
		}

		public Boolean IsPHODApproves
		{
			get
			{
				return m_bIsPHODApproves;

			}
			set
			{
				m_bIsPHODApproves = value;

			}
		}

		public Boolean IsPHODRejects
		{
			get
			{
				return m_bIsPHODRejects;

			}
			set
			{
				m_bIsPHODRejects = value;

			}
		}

		public Boolean IsAuditApproved
		{
			get
			{
				return m_bIsAuditApproved;

			}
			set
			{
				m_bIsAuditApproved = value;

			}
		}

		public Boolean IsAuditRejected
		{
			get
			{
				return m_bIsAuditRejected;

			}
			set
			{
				m_bIsAuditRejected = value;

			}
		}

		public Int32 AuditedBy
		{
			get
			{
				return m_nAuditedBy;

			}
			set
			{
				m_nAuditedBy = value;

			}
		}

		public Boolean IsCommitteeApproves
		{
			get
			{
				return m_bIsCommitteeApproves;

			}
			set
			{
				m_bIsCommitteeApproves = value;

			}
		}

		public Boolean IsCommitteeRejects
		{
			get
			{
				return m_bIsCommitteeRejects;

			}
			set
			{
				m_bIsCommitteeRejects = value;

			}
		}

		public Boolean IsCFOApproves
		{
			get
			{
				return m_bIsCFOApproves;

			}
			set
			{
				m_bIsCFOApproves = value;

			}
		}

		public Boolean IsCFORejects
		{
			get
			{
				return m_bIsCFORejects;

			}
			set
			{
				m_bIsCFORejects = value;

			}
		}

		public Boolean IsEDApproves
		{
			get
			{
				return m_bIsEDApproves;

			}
			set
			{
				m_bIsEDApproves = value;

			}
		}

		public Boolean IsEDRejects
		{
			get
			{
				return m_bIsEDRejects;

			}
			set
			{
				m_bIsEDRejects = value;

			}
		}

		public DateTime HODStatusUpdateOn
		{
			get
			{
				return m_dtHODStatusUpdateOn;

			}
			set
			{
				m_dtHODStatusUpdateOn = value;

			}
		}

		public DateTime PHODStatusUpdateOn
		{
			get
			{
				return m_dtPHODStatusUpdateOn;

			}
			set
			{
				m_dtPHODStatusUpdateOn = value;

			}
		}

		public DateTime AuditStatusUpdateOn
		{
			get
			{
				return m_dtAuditStatusUpdateOn;

			}
			set
			{
				m_dtAuditStatusUpdateOn = value;

			}
		}

		public DateTime PCommitteeStatusUpdatesOn
		{
			get
			{
				return m_dtPCommitteeStatusUpdatesOn;

			}
			set
			{
				m_dtPCommitteeStatusUpdatesOn = value;

			}
		}

		public DateTime CFOStatusUpdatesOn
		{
			get
			{
				return m_dtCFOStatusUpdatesOn;

			}
			set
			{
				m_dtCFOStatusUpdatesOn = value;

			}
		}

		public DateTime EDStatusUpdatesOn
		{
			get
			{
				return m_dtEDStatusUpdatesOn;

			}
			set
			{
				m_dtEDStatusUpdatesOn = value;

			}
		}

		public String HODTerminal
		{
			get
			{
				return m_strHODTerminal;

			}
			set
			{
				m_strHODTerminal = value;

			}
		}

		public String PHODTerminal
		{
			get
			{
				return m_strPHODTerminal;

			}
			set
			{
				m_strPHODTerminal = value;

			}
		}

		public String AuditTerminal
		{
			get
			{
				return m_strAuditTerminal;

			}
			set
			{
				m_strAuditTerminal = value;

			}
		}

		public String CommitteeTerminal
		{
			get
			{
				return m_strCommitteeTerminal;

			}
			set
			{
				m_strCommitteeTerminal = value;

			}
		}

		public String CFOTerminal
		{
			get
			{
				return m_strCFOTerminal;

			}
			set
			{
				m_strCFOTerminal = value;

			}
		}

		public String EDTerminal
		{
			get
			{
				return m_strEDTerminal;

			}
			set
			{
				m_strEDTerminal = value;

			}
		}

		public String HODTerminalIP
		{
			get
			{
				return m_strHODTerminalIP;

			}
			set
			{
				m_strHODTerminalIP = value;

			}
		}

		public String PHODTerminalIP
		{
			get
			{
				return m_strPHODTerminalIP;

			}
			set
			{
				m_strPHODTerminalIP = value;

			}
		}

		public String AuditTerminalIP
		{
			get
			{
				return m_strAuditTerminalIP;

			}
			set
			{
				m_strAuditTerminalIP = value;

			}
		}

		public String CommitteeTerminalIP
		{
			get
			{
				return m_strCommitteeTerminalIP;

			}
			set
			{
				m_strCommitteeTerminalIP = value;

			}
		}

		public String CFOTerminalIP
		{
			get
			{
				return m_strCFOTerminalIP;

			}
			set
			{
				m_strCFOTerminalIP = value;

			}
		}

		public String EDTerminalIP
		{
			get
			{
				return m_strEDTerminalIP;

			}
			set
			{
				m_strEDTerminalIP = value;

			}
		}

		public Int32 HODApprovalBy
		{
			get
			{
				return m_nHODApprovalBy;

			}
			set
			{
				m_nHODApprovalBy = value;

			}
		}

		public Int32 PHODApproveBy
		{
			get
			{
				return m_nPHODApproveBy;

			}
			set
			{
				m_nPHODApproveBy = value;

			}
		}

		public Int32 CommitteeApprovedBy
		{
			get
			{
				return m_nCommitteeApprovedBy;

			}
			set
			{
				m_nCommitteeApprovedBy = value;

			}
		}

		public Int32 CFOApprovedBy
		{
			get
			{
				return m_nCFOApprovedBy;

			}
			set
			{
				m_nCFOApprovedBy = value;

			}
		}

		public Int32 EDApprovedBy
		{
			get
			{
				return m_nEDApprovedBy;

			}
			set
			{
				m_nEDApprovedBy = value;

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

