using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Payroll
{
    public class PayrollRegister
    {

        public int Id { get; set; } = 0;
        public DateTime RecDate { get; set; }
        public int OrganistaionId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RecMonth { get; set; }
        public int RecYear { get; set; }
        public int WorkingDays { get; set; }
        public int EmpCount { get; set; }
        public string RecName { get; set; }
        public string Remarks { get; set; }
        public bool? IsCompleted { get; set; }
        public bool? IsApproved { get; set; }
        
        public int SessionID_Created { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public int SessionID_Updated { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } = DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
    }
}
