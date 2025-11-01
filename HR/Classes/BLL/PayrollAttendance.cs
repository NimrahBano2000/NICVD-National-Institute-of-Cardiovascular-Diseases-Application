using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PayrollAttendance
    {
        public int Id {get;set;} = 0;
        public int PayrollYear {get;set;} = 0;
        public int PayrollMonth {get;set;} = 0;
        public int OraganizationID {get;set;} = 0;
        public int TotalDays {get;set;} = 0;
        public int WorkingDays {get;set;} = 0;
        public bool IsLocked {get;set; } = false;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } =Helper.DEFAULT_DATE;
    }
}
