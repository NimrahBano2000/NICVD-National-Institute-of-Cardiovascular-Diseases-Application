/***************************************************************************************
'*
'*      Class Name         :    MenuItem
'*      Class Description  :    Provides the Entity Level Functionality of table MenuItem
'*      Task Owned By      :    CRISS
'*      Creation Date      :   11/7/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;

namespace Security
{
	public class MenuItemBLL
	{
	#region  Attributes 

		private Int32 m_nMenuItemId = 0; //Utilities.Helper.NullValue.INTEGER_NULL;

		private String m_strName = String.Empty;


        private String m_strParentAssembly = String.Empty;

		private String m_strDescription = String.Empty;

		private Int16 m_shSequenceOrder = 0;

		private Int32 m_nIconNo = 0;

		private Boolean m_bIsAssignable = false;

		private String m_strMenuName = String.Empty;

		private String m_strShortcutKey = String.Empty;

		private Boolean m_bDeleted = false;

		private Int32 m_nInsertedBy = 0;

		private DateTime m_dtInsertedOn = Utilities.Helper.GetDefaultDateTime();

		private Int32 m_nEditedBy = 0;

		private DateTime m_dtEditedOn = Utilities.Helper.GetDefaultDateTime();

		private Int32 m_nApplicationID = 0;

		private Int32 m_nComputerID = 0;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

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

		public String Name
		{
			get
			{
				return m_strName;

			}
			set
			{
				m_strName = value;

			}
		}


        public String ParentAssembly
        {
            get
            {
                return m_strParentAssembly;

            }
            set
            {
                m_strParentAssembly = value;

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

		public Int16 SequenceOrder
		{
			get
			{
				return m_shSequenceOrder;

			}
			set
			{
				m_shSequenceOrder = value;

			}
		}

		public Int32 IconNo
		{
			get
			{
				return m_nIconNo;

			}
			set
			{
				m_nIconNo = value;

			}
		}

		public Boolean IsAssignable
		{
			get
			{
				return m_bIsAssignable;

			}
			set
			{
				m_bIsAssignable = value;

			}
		}

		public String MenuName
		{
			get
			{
				return m_strMenuName;

			}
			set
			{
				m_strMenuName = value;

			}
		}

		public String ShortcutKey
		{
			get
			{
				return m_strShortcutKey;

			}
			set
			{
				m_strShortcutKey = value;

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

	#endregion 

	#region  Methods 
        public bool IsUniqueDescription
        {
            get
            {
                MenuItemDB objComputerDB = new MenuItemDB();
                DataTable dtComputer = objComputerDB.GetAllMenuItem_Unique(null, null, null, null, null, null, m_strMenuName, null, false, null, null, null, null, m_nApplicationID, null);

                if (dtComputer.Rows.Count == 0)
                {
                    return true;

                }
                else if (dtComputer.Rows.Count == 1 & int.Parse(dtComputer.Rows[0]["MenuItemId"].ToString()) == this.m_nMenuItemId)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
	#endregion 

	}
}