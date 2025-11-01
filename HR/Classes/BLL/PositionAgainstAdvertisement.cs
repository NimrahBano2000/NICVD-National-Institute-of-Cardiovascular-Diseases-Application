using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Utilities;

namespace HRMS
{
	public class PositionAgainstAdvertisement
	{
		#region  Attributes 

		private Int32 m_nId = 0;

		private Int32 m_nAdvertisementID = 0;

		private Int32 m_nApplyPositionID = 0;

		private Boolean m_bIsActive = false;

		private Boolean m_bIsDeleted = false;

		private Int32 m_nCreatedBy = 0;

		private DateTime m_dtCreatedOn = DateTime.Now;

		private Int32 m_nUpdatedBy = 0;

		private DateTime m_dtUpdatedOn = DateTime.Now;
        public string Terminal { get; set; } = Helper.Terminal;
        public string TerminalIP { get; set; } = Helper.TerminalIP;

		

		private String m_strUpdatedTerminal = String.Empty;

		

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

		public Int32 AdvertisementID
		{
			get
			{
				return m_nAdvertisementID;

			}
			set
			{
				m_nAdvertisementID = value;

			}
		}

		public Int32 ApplyPositionID
		{
			get
			{
				return m_nApplyPositionID;

			}
			set
			{
				m_nApplyPositionID = value;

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
