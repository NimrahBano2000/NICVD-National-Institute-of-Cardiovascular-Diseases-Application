using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class QualificationsDetail
    {
        public int QualificationID { get; set; } = 0;
        public int UniversityID  { get; set; } = 0;
        public int DegreeID  { get; set; } = 0;
        public int PassingYear { get; set; } = 0;
        public int CandidateID { get; set; } = 0;
        public int EmployeeID { get; set; } = 0;
        public string StudyField { get; set; } = string.Empty;
        public string GradeCGPA { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } =Helper.DEFAULT_DATE;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

    }
}
