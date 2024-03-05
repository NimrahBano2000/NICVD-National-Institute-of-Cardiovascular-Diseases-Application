using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class StockTable
    {
        #region  Attributes 

        private Int32 m_nId = 0;

        public int ItemID { get; set; } = 0;
        public int GenericID { get; set; } = 0;
        public Decimal TradePrice { get; set; } = 0;
        public Decimal RetailPrice { get; set; } = 0;

        public String BatchNo { get; set; }
        public String LotNo { get; set; }
        public DateTime ExpiryDate { get; set; }

        private Int32 m_nDeptID = 0;

        private Int32 m_nQuantity = 0;

        private Int32 m_nTransferTypeID = 0;

        private String m_strRefDocNo = String.Empty;

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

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

       
        public Int32 DeptID
        {
            get
            {
                return m_nDeptID;

            }
            set
            {
                m_nDeptID = value;

            }
        }

        public Int32 Quantity
        {
            get
            {
                return m_nQuantity;

            }
            set
            {
                m_nQuantity = value;

            }
        }

        public Int32 TransferTypeID
        {
            get
            {
                return m_nTransferTypeID;

            }
            set
            {
                m_nTransferTypeID = value;

            }
        }

        public String RefDocNo
        {
            get
            {
                return m_strRefDocNo;

            }
            set
            {
                m_strRefDocNo = value;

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

        public int BranchID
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

        #endregion

        #region  Methods 

        #endregion

    }
}
