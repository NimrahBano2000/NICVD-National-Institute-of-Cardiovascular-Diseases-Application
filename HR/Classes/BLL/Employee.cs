using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    internal class Employee
    {
        #region  Attributes 

		
		public int EmployeeID {get;set;}= 0;
		public int TitleID {get;set;}= 0;
		public string EmployeeName {get;set;}= string.Empty;
		public string EmpCNIC {get;set;}= string.Empty;
		public DateTime? CNICIssueDate {get;set;}
		public DateTime? CNICExpiryDate {get;set;}

		public int RelatioshipId {get;set;}= 0;
		public string FatherOrHusbandName {get;set;}= string.Empty;
		public string FatherOrHusbandCNIC {get;set;}= string.Empty;
		public int OrganizationID { get; set; } = 0;
		public int GenderId {get;set;}= 0;
		public DateTime? DoBirth {get;set;}
		public string PlaceOBirth {get;set;}= string.Empty;
		public int MaritalStatus {get;set;}= 0;
		public int NationalityID {get;set;}= 0;
		public Boolean IsDualNational {get;set;}= false;
		public int DualNationalityID {get;set;}= 0;
		public int ReligionID {get;set;}= 0;
		public int BloodID {get;set;}= 0;
		public int DepartmentID {get;set;}= 0;
		public int LocationID {get;set;}= 0;
		public int DesignationID {get;set;}= 0;
		public int StatusID {get;set;}= 0;
		public DateTime Statusdate {get;set;} = Helper.GetDefaultDateTime();
        public int EmployementTypeID {get;set;}= 0;
		public int GradeID {get;set;}= 0;
		public int HODID {get;set;}= 0;
		public int ManagerID {get;set;} = 0;
		public DateTime DateOfJoining {get;set;}
		public int ProbationPeriodID {get;set;} = 0;
		public DateTime DateofConfirmation {get;set; }  = Helper.GetDefaultDateTime();

		public DateTime? ContractStartDate { get; set; } //= DateTime.Now;
		public DateTime? ContractEndDate { get; set; } //= DateTime.Now;

        public int? SubDepartmentID { get; set; } = 0;


        public int CandidateID { get; set; } = 0;
        public bool IsPG { get; set; } = false;
        public string PmdcNo { get; set; } = "";
        public bool IsActive { get; set; } = true;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

	#endregion 

	#region  Constructors 

	#endregion 

	

	#region  Methods 

	#endregion 


    }
}
