using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class PRWorkRequestMaster
    {
		#region  Attributes

        private Int32 m_nId = 0;

		private String m_strPRWOR = String.Empty;

		private Int32 m_nUserReqNo = 0;

		private Int32 m_nPRPayCategory = 0;

		private Int32 m_nCostCenterID = 0;
        
		private String m_strRemarks = String.Empty;
        public int SupplierID { get; set; } = 0;
        public string TotalAmount { get; set; }
        //public bool IsWOMade { get; set; } = false;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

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

		public String PRWOR
		{
			get
			{
				return m_strPRWOR;

			}
			set
			{
				m_strPRWOR = value;

			}
		}

		public Int32 UserReqNo
		{
			get
			{
				return m_nUserReqNo;

			}
			set
			{
				m_nUserReqNo = value;

			}
		}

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

		public Int32 CostCenterID
		{
			get
			{
				return m_nCostCenterID;

			}
			set
			{
				m_nCostCenterID = value;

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

		public int BranchID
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
