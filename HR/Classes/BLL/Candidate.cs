/***************************************************************************************
'*
'*      Class Name         :    Candidate
'*      Class Description  :    Provides the Entity Level Functionality of table Candidate
'*      Task Owned By      :    PC-3019
'*      Creation Date      : 10/09/2021 4:16:08 PM   10/09/2021 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Utilities;


namespace HRMS
{
    public class Candidate
    {
		#region  Attributes

        public int CandidateID { get; set; } = 0;
        public int AdvertisementID { get; set; } = 0;

        public string Name { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public int PosReqID { get; set; }
        public int DomicileLocationID { get; set; }
        public int SubmissionModeID { get; set; }
        public bool IsAccepted { get; set; } = false;
        public bool IsRejected { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; } =DateTime.Today;
        public string InsertedTerminal { get; set; }  =  Helper.Terminal;
        public string InsertedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int UpdatedBy { get; set; }  = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime UpdatedOn { get; set; } = DateTime.Today;
        public string UpdatedTerminal { get; set; }  =  Helper.Terminal;
        public string UpdatedTerminalIP { get; set; }  =  Helper.TerminalIP;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

		#endregion

		#region  Constructors 

		#endregion

	
	}
}