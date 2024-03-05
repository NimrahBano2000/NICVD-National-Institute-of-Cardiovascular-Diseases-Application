/***************************************************************************************
'*
'*      Class Name         :    ApplicationRights
'*      Class Description  :    Provides the Entity Level Functionality of table ApplicationRights
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/7/2007 12:00:00 AM
'***************************************************************************************/
using System;
using Utilities;
namespace Security
{
	public class ApplicationRights
	{
	#region  Attributes 

		private Int64 m_lApplicationRightsID = 0;

		private Int64 m_lApplicationID = 0;

		private Int64 m_lComputerID = 0;

		private Int64 m_lEmployeeID = 0;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int64 ApplicationRightsID
		{
			get
			{
				return m_lApplicationRightsID;

			}
			set
			{
				m_lApplicationRightsID = value;

			}
		}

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

		public Int64 ComputerID
		{
			get
			{
				return m_lComputerID;

			}
			set
			{
				m_lComputerID = value;

			}
		}

		public Int64 EmployeeID
		{
			get
			{
				return m_lEmployeeID;

			}
			set
			{
				m_lEmployeeID = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

	}
}