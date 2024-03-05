using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class CostCenter
    {
        public int Id { get; set; } = 0;
        public string CostCenterName { get; set; }=string.Empty;
        public string Code { get; set; }=string.Empty;
        public int DepartmentID { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Session.getObject(null).MasterUserCreation.BranchID;
        public DateTime CreatedOn { get; set; }
        public String InsertedTerminal { get; set; }  =  Helper.Terminal;
        public String InsertedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int UpdatedBy { get; set; }  = 0;
        public DateTime UpdatedOn { get; set; }
        public String UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public String UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        
        public int BranchId { get; set; }  = Session.getObject(null).MasterUserCreation.BranchID;
    }
}
