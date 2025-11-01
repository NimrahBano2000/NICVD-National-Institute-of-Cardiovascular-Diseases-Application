using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class Loan
    {
        #region  Attributes 

		public int LoanId {get;set;}= 0;
		public int EmployeeID {get;set;}= 0;
		public string LoanName {get;set;}= string.Empty;
		public DateTime LoanDate {get;set;}
		public int Amount { get; set; } = 0;
		public int Balance { get; set; } = 0;
		public int Installment {get;set;}= 0;
		public string Remarks { get; set; } = string.Empty;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();

	#endregion 

	#region  Constructors 

	#endregion 

	

	#region  Methods 

	#endregion 


    }
}
