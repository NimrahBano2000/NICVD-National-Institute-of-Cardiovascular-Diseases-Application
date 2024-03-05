/***************************************************************************************
'*
'*      Class Name         :    User
'*      Class Description  :    Provides the Entity Level Functionality of table User
'*      Task Owned By      :    CRISS
'*      Creation Date      :   11/08/2022 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using Utilities;
namespace Security
{
	public class User
	{
        #region  Attributes

        private Int32 m_nUserID = 0;

        private Int32 m_nLoginId = 0;

        private Int32 m_nEmployeeId = 0;

        private String m_strPassword = String.Empty;

        private Int32 m_nUserTypeID = 0;

        private String m_strStatusID = String.Empty;

        private Boolean m_bIsActive = false;

        private String m_strTerminal = String.Empty;

        private String m_strUpdatedTerminal = String.Empty;

        private String m_strTerminalIP = String.Empty;

        private String m_strUpdatedTerminalIP = String.Empty;

        private int m_nCreatedBy = 0;

        private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

        private int m_nUpdatedBy = 0;

        private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

        private Int16 m_shBranchId = 0;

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

        public Int32 LoginId
        {
            get
            {
                return m_nLoginId;

            }
            set
            {
                m_nLoginId = value;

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

        public Int32 UserTypeID
        {
            get
            {
                return m_nUserTypeID;

            }
            set
            {
                m_nUserTypeID = value;

            }
        }

        public String StatusID
        {
            get
            {
                return m_strStatusID;

            }
            set
            {
                m_strStatusID = value;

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

        public int CreatedBy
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

        public int UpdatedBy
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
        public static User Authenticate(string LoginId, string Password)
        {
            //'Declaring Local Variables
            User objUser;
            UserDB objUserDB;

            IDataReader drUser = UserDB.Authenticate(LoginId, Password);
            //User objUser = null;
            objUser = null;

            if (drUser.Read())
            {
                //'Instantiate UserDB Object
                objUserDB = new UserDB();

                //'Get the Current Logined User Object
                objUser = objUserDB.GetUser(int.Parse(drUser["UserId"].ToString()));
            }
            return objUser;
        }
        //**************************************************************
        //New Code For Disable the PC Checking Restriction on Administrator
        //**************************************************************
        public static User Authenticate(string LoginId=null, string Password=null, string ComputerName=null)
        {
            //'Declaring Local Variables
            User objUser;
            UserDB objUserDB;

            IDataReader drUser = UserDB.Authenticate(LoginId, Password,ComputerName);
            //User objUser = null;
            objUser = null;

            if (drUser.Read())
            {
                //'Instantiate UserDB Object
                objUserDB = new UserDB();

                //'Get the Current Logined User Object
                objUser = objUserDB.GetUser(int.Parse(drUser["UserId"].ToString()));
            }
            return objUser;
        }
      
        #endregion 

	}
}