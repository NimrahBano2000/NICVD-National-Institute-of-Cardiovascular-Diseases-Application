using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class UserRoles
    {
		#region  Attributes 

		private Int32 m_nRoleID = 0;

		private String m_strRoleName = String.Empty;

		private Boolean m_bDeleted = false;

		private Int16 m_shBranchId = 0;
		private Int32 m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.EmployeeId;

		private DateTime m_dtCreatedOn = DateTime.Now;

		private Int32 m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.EmployeeId;

		private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

		private String m_strInsertedTerminal = Helper.Terminal;

		private String m_strUpdatedTerminal = Helper.Terminal;

		private String m_strInsertedTerminalIP = Helper.GetLocalIPAddress();

		private String m_strUpdatedTerminalIP = Helper.GetLocalIPAddress();

		private Boolean m_bIsActive = false;

		#endregion

		#region  Constructors 

		#endregion

		#region  Properties 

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

		public String RoleName
		{
			get
			{
				return m_strRoleName;

			}
			set
			{
				m_strRoleName = value;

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
