/***************************************************************************************
'*
'*      Class Name         :    Menu
'*      Class Description  :    Provides the Entity Level Functionality of table Menu
'*      Task Owned By      :    PC-3019
'*      Creation Date      : 08/22/2022 2:33:03 PM   08/22/2022 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using Utilities;
namespace Security
{
	public class Menu
    {
		#region  Attributes 

		private Int64 m_lMenuID = 0;

		private Int32 m_nApplicationID = 0;

		private String m_strAssembly = String.Empty;

		private String m_strFormName = String.Empty;

		private String m_strCaption = String.Empty;

		private Int32 m_nParentID = 0;

		private Boolean m_bIsScreen = false;

		private Int32 m_nOrderNo = 0;

		private Boolean m_bDeleted = false;

		private String m_strHelpFilePath = String.Empty;

		private Int16 m_shBranchId = 0;

		private Int32 m_nCreatedBy = 0;

		private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

		private Int32 m_nUpdatedBy = 0;

		private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

		private String m_strInsertedTerminal = String.Empty;

		private String m_strUpdatedTerminal = String.Empty;

		private String m_strInsertedTerminalIP = String.Empty;

		private String m_strUpdatedTerminalIP = String.Empty;

		private Boolean m_bIsActive = false;

		#endregion

		#region  Constructors 

		#endregion

		#region  Properties 

		public Int64 MenuID
		{
			get
			{
				return m_lMenuID;

			}
			set
			{
				m_lMenuID = value;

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

		public String Assembly
		{
			get
			{
				return m_strAssembly;

			}
			set
			{
				m_strAssembly = value;

			}
		}

		public String FormName
		{
			get
			{
				return m_strFormName;

			}
			set
			{
				m_strFormName = value;

			}
		}

		public String Caption
		{
			get
			{
				return m_strCaption;

			}
			set
			{
				m_strCaption = value;

			}
		}

		public Int32 ParentID
		{
			get
			{
				return m_nParentID;

			}
			set
			{
				m_nParentID = value;

			}
		}

		public Boolean IsScreen
		{
			get
			{
				return m_bIsScreen;

			}
			set
			{
				m_bIsScreen = value;

			}
		}

		public Int32 OrderNo
		{
			get
			{
				return m_nOrderNo;

			}
			set
			{
				m_nOrderNo = value;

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

		public String HelpFilePath
		{
			get
			{
				return m_strHelpFilePath;

			}
			set
			{
				m_strHelpFilePath = value;

			}
		}

		public Int16 BranchId
		{
			get
			{
				return m_shBranchId;

			}
			set
			{
				m_shBranchId = value;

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