using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class DeptDesignationMapping
    {
        
        public int Id {get;set;} = 0;
        public int DesignationId {get;set;}= 0;
        public int DepartmentId {get;set;}= 0;
        public int DivisionId {get;set;}= 0;
        public int ApprovedPositions {get;set; }  = 0;


        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public String InsertedTerminal { get; set; }  =  Helper.Terminal;
        public String InsertedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime UpdatedOn { get; set; } = DateTime.Today;
        public String UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public String UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;
    }
}
