using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class IDTDetail
    {
        #region  Attributes 

        private Int32 m_nId = 0;

        private Int32 m_nITDId = 0;

        private Int32 m_nItemID = 0;
        public string LotNo { get; set; } = string.Empty;
        public string BatchNo { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; } = DateTime.Now.AddYears(10);
        public decimal TradePrice { get; set; } = 0;
        public decimal RetailPrice { get; set; } = 0;

        private Int32 m_nStockQty = 0;

        private Int32 m_nTransferQty = 0;

        public int StockTableID { get; set; } = 0;

        public int CreatedBy { get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public string InsertedTerminal { get; set; } = Helper.Terminal;
        public string InsertedTerminalIP { get; set; } = Helper.TerminalIP;
        public int UpdatedBy { get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime UpdatedOn { get; set; } = DateTime.Now;
        public string UpdatedTerminal { get; set; } = Helper.Terminal;
        public string UpdatedTerminalIP { get; set; } = Helper.TerminalIP;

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

        public Int32 ITDId
        {
            get
            {
                return m_nITDId;

            }
            set
            {
                m_nITDId = value;

            }
        }

        public Int32 ItemID
        {
            get
            {
                return m_nItemID;

            }
            set
            {
                m_nItemID = value;

            }
        }

        public Int32 StockQty
        {
            get
            {
                return m_nStockQty;

            }
            set
            {
                m_nStockQty = value;

            }
        }

        public Int32 TransferQty
        {
            get
            {
                return m_nTransferQty;

            }
            set
            {
                m_nTransferQty = value;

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


        #endregion

        #region  Methods 

        #endregion

    }
}
