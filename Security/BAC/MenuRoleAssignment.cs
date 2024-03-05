/***************************************************************************************
'*
'*      Class Name         :    MenuInRole
'*      Class Description  :    Provides the Entity Level Functionality of table MenuInRole
'*      Task Owned By      :    PC-3019
'*      Creation Date      :    08/15/2022 10:44:15 AM   
'***************************************************************************************/
using System;
using System.Data;
using Utilities;
namespace Security
{
	public class MenuRoleAssignment
	{
		#region  Attributes 

		private Int32 m_nID = 0;

		private Int32 m_nUserID = 0;

		private Int32 m_nRoleID = 0;

		private Boolean m_bIsActive = false;

		private String m_strTerminal = String.Empty;

		private String m_strUpdatedTerminal = String.Empty;

		private String m_strTerminalIP = String.Empty;

		private String m_strUpdatedTerminalIP = String.Empty;

		private Int32 m_nCreatedBy = 0;

		private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

		private Int32 m_nUpdatedBy = 0;

		private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

		private Int16 m_shBranchID = 0;

		#endregion

		#region  Constructors 

		#endregion

		#region  Properties 

		public Int32 ID
		{
			get
			{
				return m_nID;

			}
			set
			{
				m_nID = value;

			}
		}

		public Int32 UserID
		{
			get
			{
				return m_nUserID;

			}
			set
			{
				m_nUserID = value;

			}
		}

		public Int32 RoleID
		{
			get
			{
				return m_nRoleID;

			}
			set
			{
				m_nRoleID = value;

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

		public Int16 BranchID
		{
			get
			{
				return m_shBranchID;

			}
			set
			{
				m_shBranchID = value;

			}
		}

		#endregion

		#region  Methods 

		#endregion


	}
}