using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    internal class EmployeeDependents
    {
        #region  Attributes 

		private Int32 m_nDependentId = 0;

		private String m_strName = String.Empty;

		private String m_strRelationship = String.Empty;

		private DateTime m_strDofBirth = DateTime.Today;

		private String m_strCNICorBForm = String.Empty;

		private Int32 m_nEmployeeID = 0;

		private Int32 m_nCandidateID = 0;

        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public String Terminal { get; set; }  =  Helper.Terminal;
        public String TerminalIP { get; set; }  =  Helper.TerminalIP;
        public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime UpdatedOn { get; set; } = DateTime.Today;
        public String UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public String UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchId { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int32 DependentId
		{
			get
			{
				return m_nDependentId;

			}
			set
			{
				m_nDependentId = value;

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

		public String Relationship
		{
			get
			{
				return m_strRelationship;

			}
			set
			{
				m_strRelationship = value;

			}
		}

		public DateTime DofBirth
		{
			get
			{
				return m_strDofBirth;

			}
			set
			{
				m_strDofBirth = value;

			}
		}

		public String CNICorBForm
		{
			get
			{
				return m_strCNICorBForm;

			}
			set
			{
				m_strCNICorBForm = value;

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

		public Int32 CandidateID
		{
			get
			{
				return m_nCandidateID;

			}
			set
			{
				m_nCandidateID = value;

			}
		}
		

	#endregion 

	#region  Methods 

	#endregion 

    }
}
