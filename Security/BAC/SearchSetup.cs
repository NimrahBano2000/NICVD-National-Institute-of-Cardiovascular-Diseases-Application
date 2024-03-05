/***************************************************************************************
'*
'*      Class Name         :    SearchSetup
'*      Class Description  :    Provides the Entity Level Functionality of table Lov
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/13/2007 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;

namespace Security
{
	public class SearchSetup
	{
	#region  Attributes 

		private Int32 m_nLovID = 0;

		private String m_strTagName = String.Empty;

		private String m_strTitle = String.Empty;

		private String m_strSelectStatement = String.Empty;

		private String m_strFilterCondition = String.Empty;

		private String m_strGroupBy = String.Empty;

		private String m_strOrderBy = String.Empty;

		private String m_strReturnColumn = String.Empty;

		private String m_strGridProperty = String.Empty;

		private String m_strGridMethod = String.Empty;

		private String m_strRemarks = String.Empty;

		private Boolean m_bDeleted = false;

		private String m_strInsertedBy = String.Empty;

		private DateTime m_dtInsertedOn = Utilities.Helper.GetDefaultDateTime();

		private String m_strEditedBy = String.Empty;

		private DateTime m_dtEditedOn = Utilities.Helper.GetDefaultDateTime();

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int32 LovID
		{
			get
			{
				return m_nLovID;

			}
			set
			{
				m_nLovID = value;

			}
		}

		public String TagName
		{
			get
			{
				return m_strTagName;

			}
			set
			{
				m_strTagName = value;

			}
		}

		public String Title
		{
			get
			{
				return m_strTitle;

			}
			set
			{
				m_strTitle = value;

			}
		}

		public String SelectStatement
		{
			get
			{
				return m_strSelectStatement;

			}
			set
			{
				m_strSelectStatement = value;

			}
		}

		public String FilterCondition
		{
			get
			{
				return m_strFilterCondition;

			}
			set
			{
				m_strFilterCondition = value;

			}
		}

		public String GroupBy
		{
			get
			{
				return m_strGroupBy;

			}
			set
			{
				m_strGroupBy = value;

			}
		}

		public String OrderBy
		{
			get
			{
				return m_strOrderBy;

			}
			set
			{
				m_strOrderBy = value;

			}
		}

		public String ReturnColumn
		{
			get
			{
				return m_strReturnColumn;

			}
			set
			{
				m_strReturnColumn = value;

			}
		}

		public String GridProperty
		{
			get
			{
				return m_strGridProperty;

			}
			set
			{
				m_strGridProperty = value;

			}
		}

		public String GridMethod
		{
			get
			{
				return m_strGridMethod;

			}
			set
			{
				m_strGridMethod = value;

			}
		}

		public String Remarks
		{
			get
			{
				return m_strRemarks;

			}
			set
			{
				m_strRemarks = value;

			}
		}

		public Boolean Deleted
		{
			get
			{
				return m_bDeleted;

			}
			set
			{
				m_bDeleted = value;

			}
		}

		public String InsertedBy
		{
			get
			{
				return m_strInsertedBy;

			}
			set
			{
				m_strInsertedBy = value;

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

		public String EditedBy
		{
			get
			{
				return m_strEditedBy;

			}
			set
			{
				m_strEditedBy = value;

			}
		}

		public DateTime EditedOn
		{
			get
			{
				return m_dtEditedOn;

			}
			set
			{
				m_dtEditedOn = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

    #region User Defined Functions
        // The property checks the status of entities, either Enabled, Disabled or Deleted
        // and returns the message

        //ORIGINAL LINE: Public ReadOnly Property SetStatus(ByVal enStatus As Utilities.Helper.Status, ByVal nItemTypeId As Integer) As String
        //INSTANT C# NOTE: C# does not support parameterized properties - the following property has been rewritten as a function:
        //////public string SetStatus(Utilities.Helper.Status enStatus, int nItemTypeId)
        //////{


        //////    // Declare the variabels locally
        //////    string strMessage = "";

        //////    // check for the status
        //////    if (enStatus == Utilities.Helper.Status.DISABLED | enStatus == Utilities.Helper.Status.DELETED)
        //////    {

        //////        // Initializes the Objects and Collection
        //////        //Dim objItemSubTypeDB As New ItemSubtypeDB
        //////        DataTable dtItemSubType = new DataTable();

        //////        // Get the Enabled ItemSubType for paricular ItemType
        //////        if (enStatus == Utilities.Helper.Status.DISABLED)
        //////        {
        //////            // Get all the Enabled ItemSubType

        //////            //dtItemSubType = objItemSubTypeDB.GetAllItemSubtype(Nothing, Nothing, Nothing, Nothing, _
        //////            //Nothing, Nothing, Nothing, nItemTypeId, Utilities.Helper.Status.ENABLED, Nothing, Nothing, _
        //////            //Nothing)


        //////        }
        //////        else if (enStatus == Utilities.Helper.Status.DELETED)
        //////        {
        //////            // Get all the Enabled & Disabled ItemSubTypes
        //////            bool bShowEnabledDisabledOnly = true;

        //////            //dtItemSubType = objItemSubTypeDB.GetAllItemSubtype(Nothing, Nothing, Nothing, Nothing, _
        //////            //    Nothing, Nothing, Nothing, nItemTypeId, Nothing, Nothing, Nothing, _
        //////            //    Nothing)

        //////        }

        //////        // Check for the count and get the Message
        //////        if (dtItemSubType.Rows.Count > 0)
        //////        {
        //////            // Get the Message to Display
        //////            if (enStatus == Utilities.Helper.Status.DISABLED)
        //////            {
        //////                strMessage = Utilities.Helper.GetDisableDeleteMessage("ItemType", "ItemSubType (s)", Utilities.Helper.Status.DISABLED, Utilities.Helper.ErrorTypes.CHILD_EXISTS);
        //////            }
        //////            else if (enStatus == Utilities.Helper.Status.DELETED)
        //////            {
        //////                strMessage = Utilities.Helper.GetDisableDeleteMessage("ItemType", "ItemSubType (s)", Utilities.Helper.Status.DELETED, Utilities.Helper.ErrorTypes.CHILD_EXISTS);
        //////            }

        //////        }

        //////    }

        //////    // Return the Message
        //////    return strMessage;

        //////}

        public bool IsUniqueCode
        {
            get
            {
                SearchSetupDB objSearchSetupDB = new SearchSetupDB();
                DataTable dtSearchSetup = objSearchSetupDB.GetAllSearchSetup(null, this.m_strTagName, null, null, null, null, null, null, null, null, null, null, null, null, null, null);

                if (dtSearchSetup.Rows.Count == 0)
                {
                    return true;

                }
                
                else
                {
                    return false;
                }

            }
        }

        #endregion

	}
}