/***************************************************************************************
'*
'*      Class Name         :    Employee
'*      Class Description  :    Provides the Entity Level Functionality of table Employee
'*      Task Owned By      :    CRISS
'*      Creation Date      :   12/16/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using System.Windows.Forms;
using Utilities;
namespace Security
{
    public class Employee
    {
        #region  Attributes

        private Int32 m_nEmployeeID = 0;

        private String m_strEmployeeCode = String.Empty;

        private String m_strEmployeeName = String.Empty;

        private String m_strNICNo = String.Empty;

        private Int16 m_shDepartmentID = 0;

        private Int16 m_shDesignationID = 0;

        private Boolean m_bIsActive = false;

        private Int16 m_shComputerID = 0;

        private String m_strTerminal = String.Empty;

        private String m_strUpdatedTerminal = String.Empty;

        private String m_strTerminalIP = String.Empty;

        private String m_strUpdatedTerminalIP = String.Empty;

        private String m_strCreatedBy = String.Empty;

        private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

        private String m_strUpdatedBy = String.Empty;

        private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

        private Int16 m_shBranchId = 1;

        #endregion

        #region  Constructors

        #endregion

        #region  Properties

        public Int32 EmployeeID
        {
            get
            {
                return m_nEmployeeID;

            }
            set
            {
                m_nEmployeeID = value;

            }
        }

        public String EmployeeCode
        {
            get
            {
                return m_strEmployeeCode;

            }
            set
            {
                m_strEmployeeCode = value;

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

        public String NICNo
        {
            get
            {
                return m_strNICNo;

            }
            set
            {
                m_strNICNo = value;

            }
        }

        public Int16 DepartmentID
        {
            get
            {
                return m_shDepartmentID;

            }
            set
            {
                m_shDepartmentID = value;

            }
        }

        public Int16 DesignationID
        {
            get
            {
                return m_shDesignationID;

            }
            set
            {
                m_shDesignationID = value;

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


        public Int16 ComputerID
        {
            get
            {
                return m_shComputerID;

            }
            set
            {
                m_shComputerID = value;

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

        public String CreatedBy
        {
            get
            {
                return m_strCreatedBy;

            }
            set
            {
                m_strCreatedBy = value;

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

        public String UpdatedBy
        {
            get
            {
                return m_strUpdatedBy;

            }
            set
            {
                m_strUpdatedBy = value;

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

        public Int16 BranchId
        {
            get
            {
                return m_shBranchId;

            }
            set
            {
                m_shBranchId = value;

            }
        }

        #endregion

        #region  Methods

        #endregion

    }

}