using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    //public class Leaves 
    //{
    //    public Int32 Id { get; set; } = 0;
    //    public Int32 EmpID { get; set; } = 0;
    //    public int LeaveID { get; set; } = 0;
    //    public DateTime Startdate { get; set; } = Helper.GetDefaultDateTime();
    //    public DateTime Enddate { get; set; } = Helper.GetDefaultDateTime();
    //    public int TotalDays { get; set; } = 0;
    //    public String Remarks { get; set; } = String.Empty;
    //    public bool IsActive { get; set; } = true;
    //    public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
    //    public DateTime CreatedOn { get; set; } =DateTime.Today;
    //    public String Terminal { get; set; }  =  Helper.Terminal;
    //    public String TerminalIP { get; set; }  =  Helper.TerminalIP;
    //    public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

    //}

    public class LeaveRequests
    {
        public int Id {get;set;}= 0;
        public int EmpID {get;set;}= 0;
        public int LeaveTypeID {get;set;}= 0;
        public string Startdate {get;set;}= String.Empty;
        public string Enddate {get;set;}= String.Empty;
        public string Remarks {get;set;}= String.Empty;
        public int TotalDays {get;set;}= 0;
        public int SessionID_Create {get;set;}= Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn {get;set;}= DateTime.Today;
        public Boolean IsActive {get;set;}= true;
        public int BranchId {get;set;}=  Security.Session.getObject(null).MasterUserCreation.BranchID;       
        public int ApprovalStatusID {get;set; } = 0;


    }

    public class PLData
    {
        public int TotalPL { get; set; } =0;
        public int PLTaken { get; set; } =0;
        public int PLBalance { get; set; } =0;
    }

}
