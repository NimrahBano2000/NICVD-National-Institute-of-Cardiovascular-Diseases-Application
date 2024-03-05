using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    internal class EmployeeBeneficiaries
    {
        #region  Attributes 

		private Int32 m_nBeneficiaryId = 0;

		private String m_strName = String.Empty;

		private String m_strCNIC = String.Empty;

		private Int16 m_shAge = 0;

		private String m_strRelationship = String.Empty;

		private Int16 m_shShare = 0;

		private String m_strAddress = String.Empty;

		private Int32 m_nCandidateID = 0;

        private Int32 m_nEmployeeId = 0;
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

		public Int32 BeneficiaryId
		{
			get
			{
				return m_nBeneficiaryId;

			}
			set
			{
				m_nBeneficiaryId = value;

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

		public String CNIC
		{
			get
			{
				return m_strCNIC;

			}
			set
			{
				m_strCNIC = value;

			}
		}

		public Int16 Age
		{
			get
			{
				return m_shAge;

			}
			set
			{
				m_shAge = value;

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

		public Int16 Share
		{
			get
			{
				return m_shShare;

			}
			set
			{
				m_shShare = value;

			}
		}

		public String Address
		{
			get
			{
				return m_strAddress;

			}
			set
			{
				m_strAddress = value;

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

		public Int32 EmployeeId
		{
			get
			{
				return m_nEmployeeId;

			}
			set
			{
				m_nEmployeeId = value;

			}
		}

		

	#endregion 

	#region  Methods 

	#endregion 

    }
}
