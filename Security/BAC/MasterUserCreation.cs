/***************************************************************************************
'*
'*      Class Name         :    MasterUserCreation
'*      Class Description  :    Provides the Entity Level Functionality of table MasterUserCreation
'*      Task Owned By      :    PC-3019
'*      Creation Date      : 08/04/2022 11:08:54 AM   08/04/2022 12:00:00 AM
'***************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using System.Data;
namespace Security
{
    public class MasterUserCreation
    {
        #region  Attributes 

        private Int32 m_nUserID = 0;
        public bool IsPurchaseHOD { get; set; } = false;
        public bool IsHOD { get; set; } = false;
        public int SesssionId { get; set; }=0;
        private String m_strLoginName = String.Empty;
        public short OrganizationID { get; set; } = 0;
        private Int32 m_nEmployeeId = 0;

        private String m_strEmployeeName = String.Empty;

        private String m_strPassword = String.Empty;

        private Int32 m_nCommitteeTypeID = 0;

        private Boolean m_bIsADUser = false;

        private Int16 m_shCostCenterID = 0;

        private Int16 m_shUserTypeID = 0;

        private Boolean m_bIsActive = false;

        private Int16 m_shDefaultApplicationID = 0;

        private String m_strTerminal = String.Empty;

        private String m_strUpdatedTerminal = String.Empty;

        private String m_strTerminalIP = String.Empty;

        private String m_strUpdatedTerminalIP = String.Empty;

        private Int32 m_nCreatedBy = 0;

        private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

        private Int32 m_nUpdatedBy = 0;

        private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

        private Int16 m_shBranchID = 0;

        #endregion

        #region  Constructors 

        #endregion

        #region  Properties 

        public Int32 UserID
        {
            get
            {
                return m_nUserID;

            }
            set
            {
                m_nUserID = value;

            }
        }

        public String LoginName
        {
            get
            {
                return m_strLoginName;

            }
            set
            {
                m_strLoginName = value;

            }
        }

        public Int32 EmployeeId
        {
            get
            {
                return m_nEmployeeId;

            }
            set
            {
                m_nEmployeeId = value;

            }
        }

        public String EmployeeName
        {
            get
            {
                return m_strEmployeeName;

            }
            set
            {
                m_strEmployeeName = value;

            }
        }

        public String Password
        {
            get
            {
                return m_strPassword;

            }
            set
            {
                m_strPassword = value;

            }
        }

        public Int32 CommitteeTypeID
        {
            get
            {
                return m_nCommitteeTypeID;

            }
            set
            {
                m_nCommitteeTypeID = value;

            }
        }

        public Boolean IsADUser
        {
            get
            {
                return m_bIsADUser;

            }
            set
            {
                m_bIsADUser = value;

            }
        }

        public Int16 CostCenterID
        {
            get
            {
                return m_shCostCenterID;

            }
            set
            {
                m_shCostCenterID = value;

            }
        }

        public Int16 UserTypeID
        {
            get
            {
                return m_shUserTypeID;

            }
            set
            {
                m_shUserTypeID = value;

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

        public Int16 DefaultApplicationID
        {
            get
            {
                return m_shDefaultApplicationID;

            }
            set
            {
                m_shDefaultApplicationID = value;

            }
        }

        public String Terminal
        {
            get
            {
                return m_strTerminal;

            }
            set
            {
                m_strTerminal = value;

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

        public Int16 BranchID
        {
            get
            {
                return m_shBranchID;

            }
            set
            {
                m_shBranchID = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion



    }
}
