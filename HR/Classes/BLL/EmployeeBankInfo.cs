using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public  class EmployeeBankInfo
    {
        public int  ID {get;set;} = 0;
        
        public int EmployeeID { get;set;} = 0;
        public string BankName { get;set;} = String.Empty;
        public string BranchName {get;set;} = String.Empty;
        public string BranchCode {get;set;} = String.Empty;
        public string AccountTitle {get;set;} = String.Empty;
        public string AccountNumber {get;set;} = String.Empty;
        public  Boolean IsActive = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
    }
}
