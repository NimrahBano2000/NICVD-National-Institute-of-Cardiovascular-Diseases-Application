/***************************************************************************************
'*
'*      Class Name         :    R_tblHeadsMaster
'*      Class Description  :    Provides the Entity Level Functionality of table R_tblHeadsMaster
'*      Task Owned By      :    PC-0871
'*      Creation Date      : 01/25/2024 11:39:24 AM   01/25/2024 12:00:00 AM
'***************************************************************************************/
using System;
using Utilities;

namespace Payroll
{
	public class HeadsMaster
	{
	#region  Attributes 

		private Int32 m_nID = 0;

		private String m_strHeadName = String.Empty;

		private String m_strHeadDescription = String.Empty;

		private Int32 m_nSeqNo = 0;

		private Boolean m_bShowOnPSlip = false;

		private Boolean m_bIsTaxable = false;

		private Int32 m_nHeadSectionID = 0;

		private Boolean m_bIsActive = false;

		private Int32 m_nCreatedBy = 0;

		private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

		private String m_strInsertedTerminal = String.Empty;

		private String m_strInsertedTerminalIP = String.Empty;

		private Int32 m_nUpdatedBy = 0;

		private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

		private String m_strUpdatedTerminal = String.Empty;

		private String m_strUpdatedTerminalIP = String.Empty;

		private Int16 m_shBranchId = 0;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int32 ID
		{
			get
			{
				return m_nID;

			}
			set
			{
				m_nID = value;

			}
		}

		public String HeadName
		{
			get
			{
				return m_strHeadName;

			}
			set
			{
				m_strHeadName = value;

			}
		}

		public String HeadDescription
		{
			get
			{
				return m_strHeadDescription;

			}
			set
			{
				m_strHeadDescription = value;

			}
		}

		public Int32 SeqNo
		{
			get
			{
				return m_nSeqNo;

			}
			set
			{
				m_nSeqNo = value;

			}
		}

		public Boolean ShowOnPSlip
		{
			get
			{
				return m_bShowOnPSlip;

			}
			set
			{
				m_bShowOnPSlip = value;

			}
		}

		public Boolean IsTaxable
		{
			get
			{
				return m_bIsTaxable;

			}
			set
			{
				m_bIsTaxable = value;

			}
		}

		public Int32 HeadSectionID
		{
			get
			{
				return m_nHeadSectionID;

			}
			set
			{
				m_nHeadSectionID = value;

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

		public Int16 BranchId
		{
			get
			{
				return m_shBranchId;

			}
			set
			{
				m_shBranchId = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

	}
}