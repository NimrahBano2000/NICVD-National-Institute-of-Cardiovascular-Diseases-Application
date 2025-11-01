using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class MasterLocation
    {
        #region  Attributes 

		public int Id {get;set;}= 0;
		public int OrganizationID {get;set;}= 0;
        public int ParentId { get; set; } = 0;
		public string LocationName {get;set;}= string.Empty;
        public string Address {get;set;}= string.Empty;
        public int CityId { get; set; } = 0;
        public int AreaId { get; set; } = 0;
        public string ContactPerson {get;set;}= string.Empty;
        public string ContactPersonNumber {get;set;}= string.Empty;
        public string PhoneNumber {get;set;}= string.Empty;
        public string LocationCode {get;set;}= string.Empty;
        public bool IsSubLocation { get; set; } = false;
		public int SessionID_Create { get; set; }  = Security.Session.getObject(null).MasterUserCreation.SesssionId;
		public int SessionID_Update { get; set; } = Security.Session.getObject(null).MasterUserCreation.SesssionId;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public DateTime UpdatedOn { get; set; } = Helper.GetDefaultDateTime();
        public bool IsActive { get; set; } = true;
        public int BranchId { get; set; } =  Security.Session.getObject(null).MasterUserCreation.BranchID;

        #endregion




    }
}
