using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    #region  Attributes 

	public class GRNReturn
    {
        private Int32 m_nId = 0;

		private String m_strGRNReturnNo = String.Empty;
        public bool IsPurchaseReturned { get; set; } = false;

		private String m_strGRNo = String.Empty;

		private String m_strPONumber = String.Empty;

		private Int32 m_nVendorID = 0;

        private Int32 m_nGRNType = 0;
        public decimal ReturnAmount { get; set; } = 0;

        private String m_strRemarks = String.Empty;
		
        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

		private Boolean m_bIsReturned = false;

        private bool m_bIsActive = true;
        public int BranchID { get; set; } = Security.Session.getObject(null).MasterUserCreation.BranchID;
		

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

		public String GRNReturnNo
		{
			get
			{
				return m_strGRNReturnNo;

			}
			set
			{
				m_strGRNReturnNo = value;

			}
		}

		public String GRNo
		{
			get
			{
				return m_strGRNo;

			}
			set
			{
				m_strGRNo = value;

			}
		}

		public String PONumber
		{
			get
			{
				return m_strPONumber;

			}
			set
			{
				m_strPONumber = value;

			}
		}

		public Int32 VendorID
		{
			get
			{
				return m_nVendorID;

			}
			set
			{
				m_nVendorID = value;

			}
		}

        public Int32 GRNType
        {
            get
            {
                return m_nGRNType;

            }
            set
            {
                m_nGRNType = value;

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

		public Boolean IsReturned
		{
			get
			{
				return m_bIsReturned;

			}
			set
			{
				m_bIsReturned = value;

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

        
		#endregion

		#region  Methods 
		#endregion
	}
}
