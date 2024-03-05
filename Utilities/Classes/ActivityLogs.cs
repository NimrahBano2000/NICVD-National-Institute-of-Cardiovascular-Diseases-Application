/***************************************************************************************
'*
'*      Class Name         :    ActivityLogs
'*      Class Description  :    Provides the Entity Level Functionality of table ActivityLogs
'*      Task Owned By      :    PC-0790
'*      Creation Date      : 11/17/2023 11:31:41 AM   11/17/2023 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
    public class ActivityLogs
    {
        #region  Attributes 

        private Int32 m_nID = 0;

        private Int16 m_shUserID = 0;

        private Byte m_byModuleID = 0;

        private Int16 m_shMenuID = 0;

        private String m_strReportName = String.Empty;

        private String m_strRPTName = String.Empty;

        private String m_strSQLQuery = String.Empty;

        private DateTime m_strActivityStart = Helper.GetDefaultDateTime();

        private DateTime m_strActivityEnd = Helper.GetDefaultDateTime();

        private DateTime m_dtInsertedOn = Helper.GetDefaultDateTime();

        private String m_strTerminalName = String.Empty;

        private String m_strTerminalIP = String.Empty;

        private Boolean m_bIsActive = false;

        private Byte m_byStatusID = 0;

        private Byte m_byBranchID = 0;

        #endregion

        #region  Constructors 

        #endregion

        #region  Properties 

        public Int32 ID
        {
            get
            {
                return m_nID;

            }
            set
            {
                m_nID = value;

            }
        }

        public Int16 UserID
        {
            get
            {
                return m_shUserID;

            }
            set
            {
                m_shUserID = value;

            }
        }

        public Byte ModuleID
        {
            get
            {
                return m_byModuleID;

            }
            set
            {
                m_byModuleID = value;

            }
        }

        public Int16 MenuID
        {
            get
            {
                return m_shMenuID;

            }
            set
            {
                m_shMenuID = value;

            }
        }

        public String ReportName
        {
            get
            {
                return m_strReportName;

            }
            set
            {
                m_strReportName = value;

            }
        }

        public String RPTName
        {
            get
            {
                return m_strRPTName;

            }
            set
            {
                m_strRPTName = value;

            }
        }

        public String SQLQuery
        {
            get
            {
                return m_strSQLQuery;

            }
            set
            {
                m_strSQLQuery = value;

            }
        }

        public DateTime ActivityStart
        {
            get
            {
                return m_strActivityStart;

            }
            set
            {
                m_strActivityStart = value;

            }
        }

        public DateTime ActivityEnd
        {
            get
            {
                return m_strActivityEnd;

            }
            set
            {
                m_strActivityEnd = value;

            }
        }

        public DateTime InsertedOn
        {
            get
            {
                return m_dtInsertedOn;

            }
            set
            {
                m_dtInsertedOn = value;

            }
        }

        public String TerminalName
        {
            get
            {
                return m_strTerminalName;

            }
            set
            {
                m_strTerminalName = value;

            }
        }

        public String TerminalIP
        {
            get
            {
                return m_strTerminalIP;

            }
            set
            {
                m_strTerminalIP = value;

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

        public Byte StatusID
        {
            get
            {
                return m_byStatusID;

            }
            set
            {
                m_byStatusID = value;

            }
        }

        public Byte BranchID
        {
            get
            {
                return m_byBranchID;

            }
            set
            {
                m_byBranchID = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

    }

}
