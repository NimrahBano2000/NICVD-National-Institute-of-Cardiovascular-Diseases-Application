using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class WorkRequest
    {
        public int ID { get; set; } 
        public string WorkRequestNo { get; set; } = string.Empty;
        public int WorkOrderType { get; set; }
        public string WorkScope { get; set; }
        public string MaintainanceWorkDescription { get; set; }
        public bool IsJobCompleted { get; set; } = false;
        public bool IsHodApproved { get; set; }=false;
        public bool IsHodRejected { get; set; }=false;
        public bool IsDeptSatisfied { get; set; } = false;
        public bool IsDeptNOTSatisfied { get; set; }= false;
        public bool IsPRMade { get; set; }= false;
        public bool IsInHouse { get; set; }= false;
        public bool IsByVendor { get; set; }= false;
        public bool isBOQMade { get; set; }= false;
        public int CostCenterID { get; set; }
        public DateTime JobCompletionDate { get; set; }
        public bool IsCancelled { get; set; } = false;

        private Int32 m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private String m_strInsertedTerminal = Helper.Terminal;

        private String m_strInsertedTerminalIP = Helper.TerminalIP;

        private Int32 m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private String m_strUpdatedTerminal = Helper.Terminal;

        private String m_strUpdatedTerminalIP = Helper.TerminalIP;

        private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

        private Boolean m_bIsActive = true;

        private Int32 m_nBranchID = Security.Session.getObject(null).MasterUserCreation.BranchID;


        public Int32 UpdatedBy
        {
            get
            {
                return m_nUpdatedBy;

            }
            set
            {
                m_nUpdatedBy = value;

            }
        }

        public String UpdatedTerminal
        {
            get
            {
                return m_strUpdatedTerminal;

            }
            set
            {
                m_strUpdatedTerminal = value;

            }
        }

        public String UpdatedTerminalIP
        {
            get
            {
                return m_strUpdatedTerminalIP;

            }
            set
            {
                m_strUpdatedTerminalIP = value;

            }
        }

        public Int32 CreatedBy
        {
            get
            {
                return m_nCreatedBy;

            }
            set
            {
                m_nCreatedBy = value;

            }
        }

        public String InsertedTerminal
        {
            get
            {
                return m_strInsertedTerminal;

            }
            set
            {
                m_strInsertedTerminal = value;

            }
        }

        public String InsertedTerminalIP
        {
            get
            {
                return m_strInsertedTerminalIP;

            }
            set
            {
                m_strInsertedTerminalIP = value;

            }
        }

        public DateTime CreatedOn
        {
            get
            {
                return m_dtCreatedOn;

            }
            set
            {
                m_dtCreatedOn = value;

            }
        }


        public Boolean IsActive
        {
            get
            {
                return m_bIsActive;

            }
            set
            {
                m_bIsActive = value;

            }
        }

        public Int32 BranchID
        {
            get
            {
                return m_nBranchID;

            }
            set
            {
                m_nBranchID = value;

            }
        }
    }
}
