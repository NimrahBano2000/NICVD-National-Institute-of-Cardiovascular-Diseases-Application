using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class EmployeeRoster
    {
        #region  Attributes

        public int Id { get; set; } = 0;
        public int EmpNo {get;set;}= 0;
        public int Year {get;set;}= 0;
        public int Month {get;set;}= 0;
        public DateTime Date { get; set; } = DateTime.Now;
        public string DayName {get;set;}= String.Empty;
        public string ShiftName {get;set;}= String.Empty;
        public int ShiftId {get;set;}= 0;
        public bool Dayoff {get;set;}= false;
        public string Wp {get;set;}= String.Empty;
        public DateTime Shifttimein {get;set;}= DateTime.Now;
        public DateTime Shifttimeout {get;set;}= DateTime.Now;
        public int SessionID_Create {get;set;}= Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn {get;set;}= DateTime.Today;
        public int SessionID_Update {get;set;}= Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime UpdatedOn {get;set; } = DateTime.Today;


	#endregion 



	#region  Methods 

	#endregion 


    }
}
