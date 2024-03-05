using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PositionRequirements
    {
        #region  Attributes

        private Int32 m_nPosReqId = 0;

		private Int32 m_nDeptID = 0;

		private Int32 m_nDesignationID = 0;

		private Int32 m_nEmploymentTypeID = 0;

		private Int32 m_nGradeID = 0;

		private Int32 m_byNoOfPositions = 0;
        public int ApprovedPositions { get; set; } = 0;

		private String m_strCriteria = String.Empty;

		private Boolean m_bIsPGPosition = false;
        public bool IsApproved { get; set; } = false;
        public DateTime ApprovedOn { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; }
        public String Terminal { get; set; }  =  Helper.Terminal;
        public String TerminalIP { get; set; }  =  Helper.TerminalIP;
        public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime UpdatedOn { get; set; } = DateTime.Now;
        public String UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public String UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchId { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int32 PosReqId
		{
			get
			{
				return m_nPosReqId;

			}
			set
			{
				m_nPosReqId = value;

			}
		}

		public Int32 DeptID
		{
			get
			{
				return m_nDeptID;

			}
			set
			{
				m_nDeptID = value;

			}
		}

		public Int32 DesignationID
		{
			get
			{
				return m_nDesignationID;

			}
			set
			{
				m_nDesignationID = value;

			}
		}

		public Int32 EmploymentTypeID
		{
			get
			{
				return m_nEmploymentTypeID;

			}
			set
			{
				m_nEmploymentTypeID = value;

			}
		}

		public Int32 GradeID
		{
			get
			{
				return m_nGradeID;

			}
			set
			{
				m_nGradeID = value;

			}
		}

		public Int32 NoOfPositions
		{
			get
			{
				return m_byNoOfPositions;

			}
			set
			{
				m_byNoOfPositions = value;

			}
		}

		public String Criteria
		{
			get
			{
				return m_strCriteria;

			}
			set
			{
				m_strCriteria = value;

			}
		}

		public Boolean IsPGPosition
		{
			get
			{
				return m_bIsPGPosition;

			}
			set
			{
				m_bIsPGPosition = value;

			}
		}

		
	#endregion 

	#region  Methods 

	#endregion 

    }
}
