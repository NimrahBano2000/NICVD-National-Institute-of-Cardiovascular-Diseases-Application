using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
   public class MasterItemSetup
    {
		#region  Attributes 

		private Int32 m_nId = 0;
        public int ItemID { get; set; } = 0;
        public string ItemCode { get; set; }
        public int DepartmentID { get; set; }
        public int CategoryID { get; set; }

		private Int32 m_nUoMID = 0;

		private Int32 m_nPackSizeID = 0;

		private Int32 m_nGenericID = 0;

		private Int32 m_nRouteID = 0;

		private Int32 m_nClassID = 0;

		private String m_strReorderLevel = String.Empty;

        private String m_strBarcode = String.Empty;

        //private String m_strLotNumber = String.Empty;

        //private String m_strBatchNumber = String.Empty;

        //private String m_strShelfNumber = String.Empty;

        //public DateTime ExpiryDate { get; set; }

        private Int32 m_nManufacturerID = 0;

		private Boolean m_bIsFixedAsset = false;

		private Boolean m_bIsCompund = false;

		private Boolean m_bIsStock = false;

		private Boolean m_bIsCritical = false;

		private Boolean m_bIsRefrigirationItem = false;

		private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

        private int m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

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
		

		public Int32 UoMID
		{
			get
			{
				return m_nUoMID;

			}
			set
			{
				m_nUoMID = value;

			}
		}

		public Int32 BranchId
		{
			get
			{
				return m_nBranchId;

			}
			set
			{
				m_nBranchId = value;

			}
		}

		public Int32 PackSizeID
		{
			get
			{
				return m_nPackSizeID;

			}
			set
			{
				m_nPackSizeID = value;

			}
		}

		public Int32 GenericID
		{
			get
			{
				return m_nGenericID;

			}
			set
			{
				m_nGenericID = value;

			}
		}

		public Int32 RouteID
		{
			get
			{
				return m_nRouteID;

			}
			set
			{
				m_nRouteID = value;

			}
		}

		public Int32 ClassID
		{
			get
			{
				return m_nClassID;

			}
			set
			{
				m_nClassID = value;

			}
		}

		public String ReorderLevel
		{
			get
			{
				return m_strReorderLevel;

			}
			set
			{
				m_strReorderLevel = value;

			}
		}

        public String Barcode
        {
            get
            {
                return m_strBarcode;

            }
            set
            {
                m_strBarcode = value;

            }
        }

        //public String LotNumber
        //{
        //	get
        //	{
        //		return m_strLotNumber;

        //	}
        //	set
        //	{
        //		m_strLotNumber = value;

        //	}
        //}

        //public String BatchNumber
        //{
        //	get
        //	{
        //		return m_strBatchNumber;

        //	}
        //	set
        //	{
        //		m_strBatchNumber = value;

        //	}
        //}

        //public String ShelfNumber
        //{
        //	get
        //	{
        //		return m_strShelfNumber;

        //	}
        //	set
        //	{
        //		m_strShelfNumber = value;

        //	}
        //}

        public Int32 ManufacturerID
		{
			get
			{
				return m_nManufacturerID;

			}
			set
			{
				m_nManufacturerID = value;

			}
		}

		public Boolean IsFixedAsset
		{
			get
			{
				return m_bIsFixedAsset;

			}
			set
			{
				m_bIsFixedAsset = value;

			}
		}

		public Boolean IsCompund
		{
			get
			{
				return m_bIsCompund;

			}
			set
			{
				m_bIsCompund = value;

			}
		}

		public Boolean IsStock
		{
			get
			{
				return m_bIsStock;

			}
			set
			{
				m_bIsStock = value;

			}
		}

		public Boolean IsCritical
		{
			get
			{
				return m_bIsCritical;

			}
			set
			{
				m_bIsCritical = value;

			}
		}

		public Boolean IsRefrigirationItem
		{
			get
			{
				return m_bIsRefrigirationItem;

			}
			set
			{
				m_bIsRefrigirationItem = value;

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

		public String InsertedTerminal
		{
			get
			{
				return m_strInsertedTerminal;

			}
			set
			{
				m_strInsertedTerminal = value;

			}
		}

		public String InsertedTerminalIP
		{
			get
			{
				return m_strInsertedTerminalIP;

			}
			set
			{
				m_strInsertedTerminalIP = value;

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

		#endregion

		#region  Methods 

		#endregion

	}
}
