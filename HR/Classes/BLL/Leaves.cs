using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    internal class Leaves 
    {
        public Int32 Id { get; set; } = 0;
        public Int32 EmpID { get; set; } = 0;
        public Byte LeaveID { get; set; } = 0;
        public DateTime Startdate { get; set; } = Helper.GetDefaultDateTime();
        public DateTime Enddate { get; set; } = Helper.GetDefaultDateTime();
        public Byte TotalDays { get; set; } = 0;
        public String Remarks { get; set; } = String.Empty;
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public String Terminal { get; set; }  =  Helper.Terminal;
        public String TerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

    }
}
