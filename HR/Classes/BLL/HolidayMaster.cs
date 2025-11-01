using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class HolidayMaster
    {
        #region  Attributes 

		public int Id {get;set;}= 0;
		public string HolidayName {get;set;}= string.Empty;
		public DateTime StartDate {get;set;} = DateTime.Now;
		public DateTime EndDate {get;set;} = new DateTime();
		public int TotalDays { get; set; } = 0;
        public bool IsLunar { get; set; } = false;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();

	#endregion 

	#region  Constructors 

	#endregion 

	

	


    }
}
