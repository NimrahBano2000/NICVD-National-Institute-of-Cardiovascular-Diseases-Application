using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class MasterPurchaseReturn
    {
        private Int32 m_nId =0;

        private String m_strPReturnNo = String.Empty;

        private Int32 m_nGRNRetID = 0;

        private Int32 m_nSupplierID = 0;
        
        private Int32 m_nPOId = 0;


        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        public DateTime CreatedOn { get; set; }
        
        public string InsertedTerminal { get; set; } = Helper.Terminal;

        public string InsertedTerminalIP { get; set; } = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

        private int m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

		public String PReturnNo
		{
			get
			{
				return m_strPReturnNo;

			}
			set
			{
				m_strPReturnNo = value;

			}
		}

		public Int32 GRNRetID
		{
			get
			{
				return m_nGRNRetID;

			}
			set
			{
				m_nGRNRetID = value;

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
				return m_nBranchId;

			}
			set
			{
                m_nBranchId = value;

			}
		}

		public Int32 POId
		{
			get
			{
				return m_nPOId;

			}
			set
			{
				m_nPOId = value;

			}
		}

	#endregion 

    }
}
