using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PositionApprovalCycle
    {
        #region  Attributes 
        
        private Int32 m_nId = 0;

		private Int32 m_nPosReqID = 0;

		private int m_byHRQty = 0;

		private int m_byCOOQty = 0;

		private int m_byAuditQty = 0;

		private int m_byCFOQty = 0;

		private int m_byEDQty = 0;

		private String m_strHRHODComment = String.Empty;

		private String m_strAuditComment = String.Empty;

		private String m_strCOOComment = String.Empty;

		private String m_strCFOComment = String.Empty;

		private String m_strEDComment = String.Empty;

		private Boolean m_bIsHRApproved = false;

		private Boolean m_bIsHRRejected = false;

		private Boolean m_bIsAuditApproved = false;

		private Boolean m_bIsAuditRejected = false;

		private Boolean m_bIsCOOApproves = false;

		private Boolean m_bIsCOORejects = false;

		private Boolean m_bIsCFOApproves = false;

		private Boolean m_bIsCFORejects = false;

		private Boolean m_bIsEDApproves = false;

		private Boolean m_bIsEDRejects = false;

		private Int32 m_nHRStatusUpdateBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        public DateTime	 HRStatusUpdateOn  { get; set; }

		private String m_strHRTerminal = Helper.Terminal;

		private String m_strHRTerminalIP = Helper.TerminalIP;

		private Int32 m_nAuditedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private DateTime m_dtAuditedOn = Helper.GetDefaultDateTime();

		private String m_strAuditTerminal = Helper.Terminal;

		private String m_strAuditTerminalIP = Helper.TerminalIP;

		private Int32 m_nCOOBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private DateTime m_dtCOOUpdatesOn = Helper.GetDefaultDateTime();

		private String m_strCOOTerminal = Helper.Terminal;

		private String m_strCOOTerminalIP = Helper.TerminalIP;

		private Int32 m_nCFOApprovedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private DateTime m_dtCFOStatusUpdatesOn = Helper.GetDefaultDateTime();

		private String m_strCFOTerminal = Helper.Terminal;

		private String m_strCFOTerminalIP = Helper.TerminalIP;

		private Int32 m_nEDApprovedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private DateTime m_dtEDStatusUpdatesOn = Helper.GetDefaultDateTime();

		private String m_strEDTerminal = Helper.Terminal;

		private String m_strEDTerminalIP = Helper.TerminalIP;

		private Boolean m_bIsActive = false;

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

		public Int32 PosReqID
		{
			get
			{
				return m_nPosReqID;

			}
			set
			{
				m_nPosReqID = value;

			}
		}

		public int HRQty
		{
			get
			{
				return m_byHRQty;

			}
			set
			{
				m_byHRQty = value;

			}
		}

		public int COOQty
		{
			get
			{
				return m_byCOOQty;

			}
			set
			{
				m_byCOOQty = value;

			}
		}

		public int AuditQty
		{
			get
			{
				return m_byAuditQty;

			}
			set
			{
				m_byAuditQty = value;

			}
		}

		public int CFOQty
		{
			get
			{
				return m_byCFOQty;

			}
			set
			{
				m_byCFOQty = value;

			}
		}

		public int EDQty
		{
			get
			{
				return m_byEDQty;

			}
			set
			{
				m_byEDQty = value;

			}
		}

		public String HRHODComment
		{
			get
			{
				return m_strHRHODComment;

			}
			set
			{
				m_strHRHODComment = value;

			}
		}

		public String AuditComment
		{
			get
			{
				return m_strAuditComment;

			}
			set
			{
				m_strAuditComment = value;

			}
		}

		public String COOComment
		{
			get
			{
				return m_strCOOComment;

			}
			set
			{
				m_strCOOComment = value;

			}
		}

		public String CFOComment
		{
			get
			{
				return m_strCFOComment;

			}
			set
			{
				m_strCFOComment = value;

			}
		}

		public String EDComment
		{
			get
			{
				return m_strEDComment;

			}
			set
			{
				m_strEDComment = value;

			}
		}

		public Boolean IsHRApproved
		{
			get
			{
				return m_bIsHRApproved;

			}
			set
			{
				m_bIsHRApproved = value;

			}
		}

		public Boolean IsHRRejected
		{
			get
			{
				return m_bIsHRRejected;

			}
			set
			{
				m_bIsHRRejected = value;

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

		public Boolean IsCOOApproves
		{
			get
			{
				return m_bIsCOOApproves;

			}
			set
			{
				m_bIsCOOApproves = value;

			}
		}

		public Boolean IsCOORejects
		{
			get
			{
				return m_bIsCOORejects;

			}
			set
			{
				m_bIsCOORejects = value;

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

		public Int32 HRStatusUpdateBy
		{
			get
			{
				return m_nHRStatusUpdateBy;

			}
			set
			{
				m_nHRStatusUpdateBy = value;

			}
		}

		public String HRTerminal
		{
			get
			{
				return m_strHRTerminal;

			}
			set
			{
				m_strHRTerminal = value;

			}
		}

		public String HRTerminalIP
		{
			get
			{
				return m_strHRTerminalIP;

			}
			set
			{
				m_strHRTerminalIP = value;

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

		public DateTime AuditedOn
		{
			get
			{
				return m_dtAuditedOn;

			}
			set
			{
				m_dtAuditedOn = value;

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

		public Int32 COOBy
		{
			get
			{
				return m_nCOOBy;

			}
			set
			{
				m_nCOOBy = value;

			}
		}

		public DateTime COOUpdatesOn
		{
			get
			{
				return m_dtCOOUpdatesOn;

			}
			set
			{
				m_dtCOOUpdatesOn = value;

			}
		}

		public String COOTerminal
		{
			get
			{
				return m_strCOOTerminal;

			}
			set
			{
				m_strCOOTerminal = value;

			}
		}

		public String COOTerminalIP
		{
			get
			{
				return m_strCOOTerminalIP;

			}
			set
			{
				m_strCOOTerminalIP = value;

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
