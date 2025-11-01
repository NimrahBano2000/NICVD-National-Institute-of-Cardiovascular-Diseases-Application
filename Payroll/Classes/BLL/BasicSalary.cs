using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Payroll
{
    public class BasicSalary
    {

        public int Id {get;set;} = 0;
        public int EmployeeId {get;set;} = 0;
        public int BaseSalary {get;set;} = 0;
        public DateTime EffectedDate {get;set; } = Helper.GetDefaultDateTime();
        public DateTime ExpiryDate {get;set; } = Helper.GetDefaultDateTime();

        public int SessionID_Created { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Updated { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
    }
}
