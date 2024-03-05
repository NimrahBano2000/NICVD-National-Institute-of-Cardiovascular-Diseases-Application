using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace HRMS
{
    public class CandidateEvaluation
    {
        public int CandidateID { get; set; } = 0;
        public Byte Understanding { get; set; } = 0;
        public Byte SpecialSkills { get; set; } = 0;
        public Byte Professional { get; set; } = 0;
        public Byte Motivation { get; set; } = 0;
        public Byte Communication { get; set; } = 0;
        public Byte Flexibility { get; set; } = 0;
        public Byte OrganizationalFit { get; set; } = 0;
        public Byte OverallEvaluation { get; set; } = 0;
        public Int32 RecommendationID { get; set; } = 0;
        public Int32 FirstMemberID { get; set; } = 0;
        public DateTime FirstMemberSignatureOn = Helper.ServerTime();
        public Int32 SecondMemberID { get; set; } = 0;
        public DateTime SecondMemberSignatureOn = Helper.ServerTime();
        public Int32 ThirdMemberID { get; set; } = 0;
        public DateTime ThirdMemberSignatureOn = Helper.ServerTime();
        public Boolean IsActive = true;
        public int BranchID { get; set; }  = Security.Session.getObject(null).MasterUserCreation.BranchID;

    }
}
