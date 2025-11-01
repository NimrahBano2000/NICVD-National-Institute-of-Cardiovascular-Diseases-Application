using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class MasterGrade
	{
	#region  Attributes 
	

		private Int32 m_nId = 0;

		private String m_strGrade = String.Empty;

		public bool IsActive { get; set; } = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public DateTime CreatedOn { get; set; } =DateTime.Today;
        public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime UpdatedOn { get; set; } = DateTime.Today;
      
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

		public String Grade
		{
			get
			{
				return m_strGrade;

			}
			set
			{
				m_strGrade = value;

			}
		}


		#endregion

		#region  Methods 

		#endregion
	}
}
