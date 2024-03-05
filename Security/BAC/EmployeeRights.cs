/***************************************************************************************
'*
'*      Class Name         :    EmployeeRights
'*      Class Description  :    Provides the Entity Level Functionality of table EmployeeRights
'*      Task Owned By      :    CRISS
'*      Creation Date      :   10/28/2008 12:00:00 AM
'***************************************************************************************/
using System;

namespace Security
{
	public class EmployeeRights
	{
	#region  Attributes 

		private Int32 m_nRightsID = 0;

		private Int32 m_nEmployeeID = 0;

		private Int32 m_nMenuItemId = 0;

		private Int32 m_nComputerRightsID = 0;

		private Boolean m_bRghtView = false;

		private Boolean m_bRghtInsert = false;

		private Boolean m_bRghtUpdate = false;

		private Boolean m_bRghtDelete = false;

		private Boolean m_bRghtPrint = false;

		private Boolean m_bRghtPreview = false;

		private Boolean m_bRghtQuery = false;

		private Boolean m_bRghtExport = false;

        private Boolean m_bRghtSuperUser = false;

        private Boolean m_bRghtUser = false;

        private Boolean m_bRghtAdmin = false;

        private Boolean m_bRghtSpecial = false;

		private Int32 m_nInsertedBy = 0;

		private DateTime m_dtInsertedOn = Utilities.Helper.GetDefaultDateTime();

		private Int32 m_nEditedBy = 0;

		private DateTime m_dtEditedOn = Utilities.Helper.GetDefaultDateTime();

		private Boolean m_bDeleted = false;

		private Int32 m_nApplicationID = 0;

		private Int32 m_nComputerID = 0;

		private Int32 m_nDeletedBy = 0;

		private DateTime m_dtDeletedOn = Utilities.Helper.GetDefaultDateTime();

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int32 RightsID
		{
			get
			{
				return m_nRightsID;

			}
			set
			{
				m_nRightsID = value;

			}
		}

		public Int32 EmployeeID
		{
			get
			{
				return m_nEmployeeID;

			}
			set
			{
				m_nEmployeeID = value;

			}
		}

		public Int32 MenuItemId
		{
			get
			{
				return m_nMenuItemId;

			}
			set
			{
				m_nMenuItemId = value;

			}
		}

		public Int32 ComputerRightsID
		{
			get
			{
				return m_nComputerRightsID;

			}
			set
			{
				m_nComputerRightsID = value;

			}
		}

		public Boolean RghtView
		{
			get
			{
				return m_bRghtView;

			}
			set
			{
				m_bRghtView = value;

			}
		}

		public Boolean RghtInsert
		{
			get
			{
				return m_bRghtInsert;

			}
			set
			{
				m_bRghtInsert = value;

			}
		}

		public Boolean RghtUpdate
		{
			get
			{
				return m_bRghtUpdate;

			}
			set
			{
				m_bRghtUpdate = value;

			}
		}

		public Boolean RghtDelete
		{
			get
			{
				return m_bRghtDelete;

			}
			set
			{
				m_bRghtDelete = value;

			}
		}

		public Boolean RghtPrint
		{
			get
			{
				return m_bRghtPrint;

			}
			set
			{
				m_bRghtPrint = value;

			}
		}

		public Boolean RghtPreview
		{
			get
			{
				return m_bRghtPreview;

			}
			set
			{
				m_bRghtPreview = value;

			}
		}

		public Boolean RghtQuery
		{
			get
			{
				return m_bRghtQuery;

			}
			set
			{
				m_bRghtQuery = value;

			}
		}

		public Boolean RghtExport
		{
			get
			{
				return m_bRghtExport;

			}
			set
			{
				m_bRghtExport = value;

			}
		}

        public Boolean RghtSuperUser
        {
            get
            {
                return m_bRghtSuperUser;

            }
            set
            {
                m_bRghtSuperUser = value;

            }
        }

        public Boolean RghtUser
        {
            get
            {
                return m_bRghtUser;

            }
            set
            {
                m_bRghtUser = value;

            }
        }

        public Boolean RghtAdmin
        {
            get
            {
                return m_bRghtAdmin;

            }
            set
            {
                m_bRghtAdmin = value;

            }
        }

        public Boolean RghtSpecial
        {
            get
            {
                return m_bRghtSpecial;

            }
            set
            {
                m_bRghtSpecial = value;

            }
        }

		public Int32 InsertedBy
		{
			get
			{
				return m_nInsertedBy;

			}
			set
			{
				m_nInsertedBy = value;

			}
		}

		public DateTime InsertedOn
		{
			get
			{
				return m_dtInsertedOn;

			}
			set
			{
				m_dtInsertedOn = value;

			}
		}

		public Int32 EditedBy
		{
			get
			{
				return m_nEditedBy;

			}
			set
			{
				m_nEditedBy = value;

			}
		}

		public DateTime EditedOn
		{
			get
			{
				return m_dtEditedOn;

			}
			set
			{
				m_dtEditedOn = value;

			}
		}

		public Boolean Deleted
		{
			get
			{
				return m_bDeleted;

			}
			set
			{
				m_bDeleted = value;

			}
		}

		public Int32 ApplicationID
		{
			get
			{
				return m_nApplicationID;

			}
			set
			{
				m_nApplicationID = value;

			}
		}

		public Int32 ComputerID
		{
			get
			{
				return m_nComputerID;

			}
			set
			{
				m_nComputerID = value;

			}
		}

		public Int32 DeletedBy
		{
			get
			{
				return m_nDeletedBy;

			}
			set
			{
				m_nDeletedBy = value;

			}
		}

		public DateTime DeletedOn
		{
			get
			{
				return m_dtDeletedOn;

			}
			set
			{
				m_dtDeletedOn = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

	}
}