/***************************************************************************************
'*
'*      Class Name         :    Application
'*      Class Description  :    Provides the Entity Level Functionality of table Application
'*      Task Owned By      :    CRISS
'*      Creation Date      :   04/02/2008 12:00:00 AM
'***************************************************************************************/
using System;
using System.Data;
using Utilities;

namespace Security
{
	public class ApplicationBLL
	{
	#region  Attributes 

		private Int64 m_lApplicationID = 0;

		private String m_strCode = String.Empty;

		private String m_strName = String.Empty;

		private Int32 m_nParentID = 0;

		private Int32 m_nDepartmentID = 0;

		private String m_strDecription = String.Empty;

		private String m_strInsertedBy = String.Empty;

		private DateTime m_dtInsertedOn = Helper.GetDefaultDateTime();

		private String m_strEditedBy = String.Empty;

		private DateTime m_dtEditedOn = Utilities.Helper.GetDefaultDateTime();

		private Boolean m_bDeleted = false;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int64 ApplicationID
		{
			get
			{
				return m_lApplicationID;

			}
			set
			{
				m_lApplicationID = value;

			}
		}

		public String Code
		{
			get
			{
				return m_strCode;

			}
			set
			{
				m_strCode = value;

			}
		}

		public String Name
		{
			get
			{
				return m_strName;

			}
			set
			{
				m_strName = value;

			}
		}

		public Int32 ParentID
		{
			get
			{
				return m_nParentID;

			}
			set
			{
				m_nParentID = value;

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

		public String Decription
		{
			get
			{
				return m_strDecription;

			}
			set
			{
				m_strDecription = value;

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

	#endregion 

	#region  Methods 

	#endregion 

    #region UserDefinedMethods
       
        public bool IsUniqueCode
        {
            get
            {
                ApplicationDB objApplicationDB = new ApplicationDB();
                DataTable dtApplication = objApplicationDB.GetAllApplication(null, this.m_strCode, null, null, null, null, null, null, null, null, false);

                if (dtApplication.Rows.Count == 0)
                {
                    return true;

                }
                else if (dtApplication.Rows.Count == 1 & int.Parse(dtApplication.Rows[0]["ApplicationId"].ToString()) == this.m_lApplicationID)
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
                ApplicationDB objApplicationDB = new ApplicationDB();
                DataTable dtApplication = objApplicationDB.GetAllApplication(null, null, this.m_strName, m_nParentID, null, null, null, null, null, null, false);

                if (dtApplication.Rows.Count == 0)
                {
                    return true;

                }
                else if (dtApplication.Rows.Count == 1 & int.Parse(dtApplication.Rows[0]["ApplicationId"].ToString()) == this.m_lApplicationID)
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