using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class EmploymentHistoryDetail
    {
        public int EmpHistID { get; set; } = 0;
        public int CompanyID { get; set; }= 0;
        public DateTime ServiceStart { get; set; } = DateTime.Now;
        public DateTime ServiceEnd { get; set; } = DateTime.Now;
        public string  Designation  { get; set; }
        public int CandidateID { get; set; }= 0;
        public int EmployeeID { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } =Helper.DEFAULT_DATE;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;
    }
}
