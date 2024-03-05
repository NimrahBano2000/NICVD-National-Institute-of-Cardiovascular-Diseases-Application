/***************************************************************************************
'*
'*      Class Name         :    Computer
'*      Class Description  :    Provides the Entity Level Functionality of table Computer
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/6/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using Utilities;
namespace Security
{
	public class Computer
	{
        #region  Attributes

        private Int16 m_shComputerID = 0;

        private String m_strComputerName = String.Empty;

        private String m_strComputerDescription = String.Empty;

        private Boolean m_bIsActive = false;

        private Int32 m_strCreatedBy = 0;

        private DateTime m_dtCreatedOn = Helper.GetDefaultDateTime();

        private Int32 m_strUpdatedBy = 0;

        private DateTime m_dtUpdatedOn = Helper.GetDefaultDateTime();

        private Int32 m_nDepartmentID = 0;

        private String m_strIPAddress = String.Empty;

        private String m_strMACAddress = String.Empty;

        private Boolean m_bIsSoftwareUpdate = false;

        private String m_strTerminal = String.Empty;

        private String m_strUpdatedTerminal = String.Empty;

        private String m_strTerminalIP = String.Empty;

        private String m_strUpdatedTerminalIP = String.Empty;

        private Int16 m_shBranchId = 0;

        #endregion

        #region  Constructors

        #endregion

        #region  Properties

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

        public String ComputerName
        {
            get
            {
                return m_strComputerName;

            }
            set
            {
                m_strComputerName = value;

            }
        }

        public String ComputerDescription
        {
            get
            {
                return m_strComputerDescription;

            }
            set
            {
                m_strComputerDescription = value;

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

        public Int32 CreatedBy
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

        public Int32 UpdatedBy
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

        public Int32 DepartmentID
        {
            get
            {
                return m_nDepartmentID;

            }
            set
            {
                m_nDepartmentID = value;

            }
        }

        public String IPAddress
        {
            get
            {
                return m_strIPAddress;

            }
            set
            {
                m_strIPAddress = value;

            }
        }

        public String MACAddress
        {
            get
            {
                return m_strMACAddress;

            }
            set
            {
                m_strMACAddress = value;

            }
        }

        public Boolean IsSoftwareUpdate
        {
            get
            {
                return m_bIsSoftwareUpdate;

            }
            set
            {
                m_bIsSoftwareUpdate = value;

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

        //public string SetStatus(Utilities.Helper.Status enStatus, int nItemTypeId)
        //{


        //    // Declare the variabels locally
        //    string strMessage = "";

        //    // check for the status
        //    if (enStatus == Utilities.Helper.Status.DISABLED | enStatus == Utilities.Helper.Status.DELETED)
        //    {

        //        // Initializes the Objects and Collection
        //        //Dim objItemSubTypeDB As New ItemSubtypeDB
        //        DataTable dtItemSubType = new DataTable();

        //        // Get the Enabled ItemSubType for paricular ItemType
        //        if (enStatus == Utilities.Helper.Status.DISABLED)
        //        {
        //            // Get all the Enabled ItemSubType

        //            //dtItemSubType = objItemSubTypeDB.GetAllItemSubtype(Nothing, Nothing, Nothing, Nothing, _
        //            //Nothing, Nothing, Nothing, nItemTypeId, Utilities.Helper.Status.ENABLED, Nothing, Nothing, _
        //            //Nothing)


        //        }
        //        else if (enStatus == Utilities.Helper.Status.DELETED)
        //        {
        //            // Get all the Enabled & Disabled ItemSubTypes
        //            bool bShowEnabledDisabledOnly = true;

        //            //dtItemSubType = objItemSubTypeDB.GetAllItemSubtype(Nothing, Nothing, Nothing, Nothing, _
        //            //    Nothing, Nothing, Nothing, nItemTypeId, Nothing, Nothing, Nothing, _
        //            //    Nothing)

        //        }

        //        // Check for the count and get the Message
        //        if (dtItemSubType.Rows.Count > 0)
        //        {
        //            // Get the Message to Display
        //            if (enStatus == Utilities.Helper.Status.DISABLED)
        //            {
        //                strMessage = Utilities.Helper.GetDisableDeleteMessage("ItemType", "ItemSubType (s)", Utilities.Helper.Status.DISABLED, Utilities.Helper.ErrorTypes.CHILD_EXISTS);
        //            }
        //            else if (enStatus == Utilities.Helper.Status.DELETED)
        //            {
        //                strMessage = Utilities.Helper.GetDisableDeleteMessage("ItemType", "ItemSubType (s)", Utilities.Helper.Status.DELETED, Utilities.Helper.ErrorTypes.CHILD_EXISTS);
        //            }

        //        }

        //    }

        //    // Return the Message
        //    return strMessage;

        //}

        public bool IsUniqueCode
        {
            get
            {
                ComputerDB objComputerDB = new ComputerDB();
                DataTable dtComputer = objComputerDB.GetAllComputer(null, this.m_strComputerName, null, true, null, null,null, null, null, null,null,null,null,null,null,null,null);

                if (dtComputer.Rows.Count == 0)
                {
                    return true;

                }
                else if (dtComputer.Rows.Count == 1 & int.Parse(dtComputer.Rows[0]["ComputerId"].ToString()) == this.m_shComputerID)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
        public bool IsUniqueDescription
        {
            get
            {
                ComputerDB objComputerDB = new ComputerDB();
                DataTable dtComputer = objComputerDB.GetAllComputer(null, null, m_strComputerDescription, false, null, null, null, null, null);

                if (dtComputer.Rows.Count == 0)
                {
                    return true;

                }
                else if (dtComputer.Rows.Count == 1 & int.Parse(dtComputer.Rows[0]["ComputerId"].ToString()) == this.m_shComputerID)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
	}
}