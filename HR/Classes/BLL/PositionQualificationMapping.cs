using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class PositionQualificationMapping
    {
        public int Id { get; set; } = 0;

        public int PosReqID { get; set; } = 0;
        public int QualificationId { get; set; } = 0;

        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;
        public DateTime CreatedOn { get; set; } = DateTime.Today;
        public String InsertedTerminal { get; set; }  =  Helper.Terminal;
        public String InsertedTerminalIP { get; set; }  =  Helper.TerminalIP;
    }
}
