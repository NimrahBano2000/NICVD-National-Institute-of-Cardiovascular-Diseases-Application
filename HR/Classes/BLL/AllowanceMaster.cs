using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class AllowanceMaster
    {
        public int AllowanceId {get;set;} = 0;
		public string AllowanceName {get;set;} = String.Empty;
		public int AllowanceTypeId {get;set;} = 0;
        public  int SessionID_Create {get;set;} =  Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn {get;set;}  =DateTime.Today;
        public bool IsActive { get;set;} = true;

    }
}
