/***************************************************************************************
'*
'*      Class Name         :    LovDetail
'*      Class Description  :    Provides the Entity Level Functionality of table LovDetail
'*      Task Owned By      :    CRISS
'*      Creation Date      :   11/13/2007 12:00:00 AM
'***************************************************************************************/
using System;

namespace Security
{
    public class SearchSetupDetail
	{
	#region  Attributes 

		private Int32 m_nLovID = 0;

		private Int32 m_nColumnOrder = 0;

		private String m_strHeaderCaption = String.Empty;

		private String m_strFieldName = String.Empty;

		private String m_strColumnWidth = String.Empty;

		private String m_strColumnAlignment = String.Empty;

		private String m_strColumnMask = String.Empty;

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

		public Int32 ColumnOrder
		{
			get
			{
				return m_nColumnOrder;

			}
			set
			{
				m_nColumnOrder = value;

			}
		}

		public String HeaderCaption
		{
			get
			{
				return m_strHeaderCaption;

			}
			set
			{
				m_strHeaderCaption = value;

			}
		}

		public String FieldName
		{
			get
			{
				return m_strFieldName;

			}
			set
			{
				m_strFieldName = value;

			}
		}

		public String ColumnWidth
		{
			get
			{
				return m_strColumnWidth;

			}
			set
			{
				m_strColumnWidth = value;

			}
		}

		public String ColumnAlignment
		{
			get
			{
				return m_strColumnAlignment;

			}
			set
			{
				m_strColumnAlignment = value;

			}
		}

		public String ColumnMask
		{
			get
			{
				return m_strColumnMask;

			}
			set
			{
				m_strColumnMask = value;

			}
		}

	#endregion 

	#region  Methods 

	#endregion 

	}
}