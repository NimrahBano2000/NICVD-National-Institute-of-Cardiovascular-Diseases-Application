using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class AllowancesByDepartment
    {

        public int Id {get;set;} = 0;
        public int AllowanceId {get;set;} = 0;
        public int DepartmentId {get;set;} = 0;
        public bool IsPercentage {get;set;} = false;
        public bool isCalulatedOnGross {get;set;} = false;
        public decimal Value {get;set;} = 0;
        public DateTime AffectedDate {get;set; } = Helper.GetDefaultDateTime();
        public DateTime? ExpirtyDate {get;set; } =  null;

        public bool IsActive { get;set;} = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
    }
}
