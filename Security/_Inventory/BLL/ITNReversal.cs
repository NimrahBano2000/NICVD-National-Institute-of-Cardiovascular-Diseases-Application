using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class ITNReversal
    {
		#region  Attributes

        private Int32 m_nId = 0;

		private String m_strITNRevNo = String.Empty;

		private String m_strITNNo = String.Empty;

		private String m_strReqNo = String.Empty;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

		private DateTime m_dtCreatedOn = DateTime.Today;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

		private Boolean m_bIsActive = true;
        public string Remarks { get; set; }
        public bool isReveresed { get; set; } = false;
        public int CostCenterID { get; set; } = 0;
        //public int ToDeptID { get; set; } = 0;

		private int m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

		public String ITNRevNo
		{
			get
			{
				return m_strITNRevNo;

			}
			set
			{
				m_strITNRevNo = value;

			}
		}

		public String ITNNo
		{
			get
			{
				return m_strITNNo;

			}
			set
			{
				m_strITNNo = value;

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
