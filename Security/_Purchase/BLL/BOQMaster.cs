using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class BOQMaster
    {
        public int BOQId { get; set; } = 0;
        public int RequestId { get; set; } = 0;
        public string Remarks { get; set; }=String.Empty;
        public bool IsPRMade { get; set; } = false;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

        private int m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;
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

        public DateTime UpdatedOn
        {
            get
            {
                return m_dtUpdatedOn;

            }
            set
            {
                m_dtUpdatedOn = value;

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

        public int BranchID
        {
            get
            {
                return m_nBranchId;

            }
            set
            {
                m_nBranchId = value;

            }
        }

       
        #region  Methods 

        #endregion

	}
}
