using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HRMS
{
	public class JobAdvertisement
    {
		#region  Attributes 

		private Int32 m_nId = 0;

		private String m_strDescription = String.Empty;

		private DateTime m_dtStartDate = DateTime.Now;

		private DateTime m_dtFinalDate = DateTime.Now;

		private String m_strRemarks = String.Empty;

		private Int32 m_nPostingLockLimit = 0;

		private Boolean m_bIsActive = false;

		private Boolean m_bIsDeleted = false;

        private Boolean m_bIsSICVD = false;

        private Int32 m_nCreatedBy = 0;

		private DateTime m_dtCreatedOn = DateTime.Now;

		private Int32 m_nUpdatedBy = 0;

		private DateTime m_dtUpdatedOn = DateTime.Now;

		private String m_strTerminal = String.Empty;

		private String m_strUpdatedTerminal = String.Empty;

		private String m_strTerminalIP = String.Empty;

		private String m_strUpdatedTerminalIP = String.Empty;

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

		public String Description
		{
			get
			{
				return m_strDescription;

			}
			set
			{
				m_strDescription = value;

			}
		}

		public DateTime StartDate
		{
			get
			{
				return m_dtStartDate;

			}
			set
			{
				m_dtStartDate = value;

			}
		}

		public DateTime FinalDate
		{
			get
			{
				return m_dtFinalDate;

			}
			set
			{
				m_dtFinalDate = value;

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


		public Int32 PostingLockLimit
		{
			get
			{
				return m_nPostingLockLimit;

			}
			set
			{
				m_nPostingLockLimit = value;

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

		public Boolean IsDeleted
		{
			get
			{
				return m_bIsDeleted;

			}
			set
			{
				m_bIsDeleted = value;

			}
		}

        public Boolean IsSICVD
        {
            get
            {
                return m_bIsSICVD;

            }
            set
            {
                m_bIsSICVD = value;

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

		public String Terminal
		{
			get
			{
				return m_strTerminal;

			}
			set
			{
				m_strTerminal = value;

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

		public String TerminalIP
		{
			get
			{
				return m_strTerminalIP;

			}
			set
			{
				m_strTerminalIP = value;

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
