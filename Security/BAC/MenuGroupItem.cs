/***************************************************************************************
'*
'*      Class Name         :    MenuGroupItem
'*      Class Description  :    Provides the Entity Level Functionality of table MenuGroupItem
'*      Task Owned By      :    CRISS
'*      Creation Date      :   9/3/2007 12:00:00 AM
'***************************************************************************************/
using System;

namespace Security
{
	public class MenuGroupItem
	{
	#region  Attributes 

		private Int64 m_lMenuGroupItemId = 0;   //Utilities.Helper.NullValue.INTEGER_NULL;

		private Int64 m_lMenuGroupId = 0;   //Utilities.Helper.NullValue.INTEGER_NULL;

		private Int32 m_nMenuItemId = 0;    //Utilities.Helper.NullValue.INTEGER_NULL;

	#endregion 

	#region  Constructors 

	#endregion 

	#region  Properties 

		public Int64 MenuGroupItemId
		{
			get
			{
				return m_lMenuGroupItemId;

			}
			set
			{
				m_lMenuGroupItemId = value;

			}
		}

		public Int64 MenuGroupId
		{
			get
			{
				return m_lMenuGroupId;

			}
			set
			{
				m_lMenuGroupId = value;

			}
		}

		public Int32 MenuItemId
		{
			get
			{
				return m_nMenuItemId;

			}
			set
			{
				m_nMenuItemId = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

	}
}