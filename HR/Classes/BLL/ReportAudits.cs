using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Utilities;

namespace HRMS
{
    public class ReportAudits
    {
        #region  Attributes

        private Int32 m_nId = 0;

        private Int32 m_nUserID = 0;

        private Int32 m_nEmpID = 0;

        private String m_strUserName = String.Empty;

        private String m_strLoginID = String.Empty;

        public String Terminal { get; set; }  =  Helper.Terminal;
        public String TerminalIP { get; set; }  =  Helper.TerminalIP;

        private Object m_dtActivityTime = null;

        private Object m_dtInsertedOn = null;

        private Object m_nParamEmployee = null;

        private Object m_nParamLocation = null;

        private Object m_dtParamFromDate = null;

        private Object m_dtParamToDate = null;

        private Object m_strParamDepartment = null;

        private Object m_strParamReport = null;

        private Object m_strParamDesignation = null;

        private Object m_strParamLeaveType = null;

        #endregion

        #region  Constructors

        #endregion

        #region  Properties

        public Int32 Id
        {
            get
            {
                return m_nId;

            }
            set
            {
                m_nId = value;

            }
        }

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

        public Int32 EmpID
        {
            get
            {
                return m_nEmpID;

            }
            set
            {
                m_nEmpID = value;

            }
        }

        public String UserName
        {
            get
            {
                return m_strUserName;

            }
            set
            {
                m_strUserName = value;

            }
        }

        public String LoginID
        {
            get
            {
                return m_strLoginID;

            }
            set
            {
                m_strLoginID = value;

            }
        }


        public Object ActivityTime
        {
            get
            {
                return m_dtActivityTime;

            }
            set
            {
                m_dtActivityTime = value;

            }
        }

        public Object InsertedOn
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

        public Object ParamEmployee
        {
            get
            {
                return m_nParamEmployee;

            }
            set
            {
                m_nParamEmployee = value;

            }
        }

        public Object ParamLocation
        {
            get
            {
                return m_nParamLocation;

            }
            set
            {
                m_nParamLocation = value;

            }
        }

        public Object ParamFromDate
        {
            get
            {
                return m_dtParamFromDate;

            }
            set
            {
                m_dtParamFromDate = value;

            }
        }

        public Object ParamToDate
        {
            get
            {
                return m_dtParamToDate;

            }
            set
            {
                m_dtParamToDate = value;

            }
        }

        public Object ParamDepartment
        {
            get
            {
                return m_strParamDepartment;

            }
            set
            {
                m_strParamDepartment = value;

            }
        }

        public Object ParamReport
        {
            get
            {
                return m_strParamReport;

            }
            set
            {
                m_strParamReport = value;

            }
        }

        public Object ParamDesignation
        {
            get
            {
                return m_strParamDesignation;

            }
            set
            {
                m_strParamDesignation = value;

            }
        }

        public Object ParamLeaveType
        {
            get
            {
                return m_strParamLeaveType;

            }
            set
            {
                m_strParamLeaveType = value;

            }
        }

        #endregion

        #region  Methods

        #endregion
        //ok server per jao ab
    }

}
