using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class LeavePolicy
    {
        public int  ID {get;set;} = 0;
        public string PolicyName { get; set; } = string.Empty;
        public int EmployeeTypeID {get;set;}= 0;
        public int LeaveTypeID {get;set;}= 0;
        public int MaxDays {get;set;}= 0;
        public int BackYearAllowed { get; set; } = 0;
        public int NoOfAttendanceMax {get;set;}= 0;
        public int MinDays {get;set;}= 0;
        public int TotalDays {get;set;}= 0;
        public int ResetTypeId {get;set; } = 0;
        public  bool IsActive { get;set;} = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();

        public bool FemaleOnly {get; set;} = false;
    }
}
