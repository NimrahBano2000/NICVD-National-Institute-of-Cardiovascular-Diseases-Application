/***************************************************************************************
'*
'*      Class Name         :    SecurityManager
'*      Class Description  :    Provides the Entity Level Functionality of table SecurityManager
'*      Task Owned By      :    AZADAR
'*      Creation Date      :   26/02/2020 10:00:00 AM
'***************************************************************************************/
using System;

namespace Security
{
	public class SecurityManager
	{
	#region  Attributes 

		private Int32 m_nRightsID = 0;

		private Int32 m_nEmployeeID = 0;

		private Int32 m_nMenuItemId = 0; //Utilities.Helper.NullValue.INTEGER_NULL;

		private Boolean m_bRghtInsert = false;

		private Boolean m_bRghtUpdate = false;

		private Boolean m_bRghtDelete = false;

		private Boolean m_bRghtPrint = false;

        private Boolean m_bRghtSuperUser = false;

        private Boolean m_bRghtUser = false;

        private Boolean m_bRghtAdmin = false;

        private Boolean m_bRghtSpecial = false;

		private Int32 m_nApplicationId = 0; //Utilities.Helper.NullValue.INTEGER_NULL;

		private Int32 m_nComputerId = 0; //Utilities.Helper.NullValue.INTEGER_NULL;        

        private System.Data.DataTable _dtRights;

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

		public Int32 ApplicationId
		{
			get
			{
				return m_nApplicationId;

			}
			set
			{
				m_nApplicationId = value;

			}
		}

		public Int32 ComputerId
		{
			get
			{
				return m_nComputerId;

			}
			set
			{
				m_nComputerId = value;

			}
		}

        public System.Data.DataTable  dtRights
        {
            get
            {
                return _dtRights;

            }
            set
            {
                _dtRights = value;

            }
        }

	#endregion 

	#region  Methods 
        
        public void canView()
        {
            SecurityManagerDB objSecurityManagerDB = new SecurityManagerDB();
            //objSecurityManagerDB.d
        }
	#endregion 

	}
}