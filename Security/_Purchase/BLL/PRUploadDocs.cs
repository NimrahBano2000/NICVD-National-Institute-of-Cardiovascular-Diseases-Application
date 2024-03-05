using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security
{
    public class PRUploadDocs
    {
        public int Id { get; set; } = 0;
        public string PRNo { get; set; } = string.Empty;
        public int PRID { get; set; } = 0;
        public string DocUploadPath  { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; } =DateTime.Now;
        public int CreatedBy { get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;
        public bool IsActive { get; set; } = true;
        public int BranchID { get; set; } = Security.Session.getObject(null).MasterUserCreation.BranchID;
    }
}
