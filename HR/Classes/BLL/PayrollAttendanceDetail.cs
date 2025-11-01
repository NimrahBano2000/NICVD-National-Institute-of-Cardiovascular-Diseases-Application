using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PayrollAttendanceDetail
    {
        public  int Id {get;set;} = 0;
        public  int EmployeeID {get;set;} = 0;

        public  string EmployeeName {get;set;} = String.Empty;
        public  string Designation {get;set;} = String.Empty;

        public  int DaysPresent {get;set;} = 0;
        public  int DaysAbsent {get;set;} = 0;
        public  int PaidLeaves {get;set;} = 0;
        public  int UnPaidLeaves {get;set;} = 0;
        public  int HRDays {get;set;} = 0;
        public  string HRRemarks {get;set;} = String.Empty;
        public  int SalaryDays {get;set;} = 0;
        public  int Holidays {get;set;} = 0;
        public  int SessionID_Create {get;set;} =  Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn {get;set;}  =DateTime.Today;
        public  int SessionID_Update {get;set;} =  Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime UpdatedOn {get;set;}=Helper.DEFAULT_DATE;
        
        
    }
}
