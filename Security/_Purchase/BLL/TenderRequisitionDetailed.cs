/***************************************************************************************
'*
'*      Class Name         :    TenderRequisitionDetailed
'*      Class Description  :    Provides the Entity Level Functionality of table TenderRequisitionDetailed
'*      Task Owned By      :    PC-3008
'*      Creation Date      : 08/22/2023 12:15:37 PM   08/22/2023 12:00:00 AM
'***************************************************************************************/
using System;
using Utilities;

namespace Security
{
	public class TenderRequisitionDetailed
	{
	#region  Attributes 

		private Int32 m_nId = 0;

		private Int32 m_nTReqID = 0;

		private String m_strTenderReqNo = String.Empty;

		private Int32 m_nItemID = 0;

		private Decimal m_dQty = 0;

		private String m_strRemarks = String.Empty;

		private Boolean m_bIsActive = false;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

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

		public Int32 TReqID
		{
			get
			{
				return m_nTReqID;

			}
			set
			{
				m_nTReqID = value;

			}
		}

		public String TenderReqNo
		{
			get
			{
				return m_strTenderReqNo;

			}
			set
			{
				m_strTenderReqNo = value;

			}
		}

		public Int32 ItemID
		{
			get
			{
				return m_nItemID;

			}
			set
			{
				m_nItemID = value;

			}
		}

		public Decimal Qty
		{
			get
			{
				return m_dQty;

			}
			set
			{
				m_dQty = value;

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

	#endregion 

	#region  Methods 

	#endregion 

	}
}