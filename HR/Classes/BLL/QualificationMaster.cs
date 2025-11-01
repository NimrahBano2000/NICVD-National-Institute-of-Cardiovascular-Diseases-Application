using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class QualificationMaster
    {
        public int EducationID {get;set;} = 0;
        public string EducationLevel {get;set;} = String.Empty;
        public int UniversityID {get;set; } = 0;

        public bool IsActive { get; set; } = true;
        //public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public String Terminal { get; set; }  =  Helper.Terminal;
        public String TerminalIP { get; set; }  =  Helper.TerminalIP;
        //public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime UpdatedOn { get; set; } = DateTime.Today;
        public String UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public String UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchId { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;
    }
}
