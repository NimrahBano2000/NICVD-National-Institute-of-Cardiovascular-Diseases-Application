using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class ITNDetail
    {
        #region Attributes

        private Int32 m_nId = 0;



        private String m_strITNo = String.Empty;
        public decimal TradePrice { get; set; } = 0;
        public decimal RetailPrice { get; set; } = 0;
        public int ITNId { get; set; } = 0;
        public string LotNo { get; set; } = string.Empty;
        public string BatchNo { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; } = DateTime.Now.AddYears(10);
        public int StockTableId { get; set; }
        public int GenericID { get; set; } = 0;
        public int ItemID { get; set; } = 0;

        private Decimal m_dQuantity = 0;

        private Decimal m_dAvailableQty = 0;

        private Decimal m_dIssueQty = 0;

        private Decimal m_dBalanceQty = 0;

        public int QtyUpdatedBy {get; set; } = Security.Session.getObject(null).MasterUserCreation.UserID;
        public DateTime QtyUpdatedOn {get; set; } = DateTime.Now;
        public string QtyUpdatedTerminal {get; set; } = Helper.Terminal;
        public string QtyUpdatedTerminalIP {get; set; } = Helper.TerminalIP;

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

        public String ITNo
        {
            get
            {
                return m_strITNo;

            }
            set
            {
                m_strITNo = value;

            }
        }
        
        public Decimal Quantity
        {
            get
            {
                return m_dQuantity;

            }
            set
            {
                m_dQuantity = value;

            }
        }

        public Decimal AvailableQty
        {
            get
            {
                return m_dAvailableQty;

            }
            set
            {
                m_dAvailableQty = value;

            }
        }

        public Decimal IssueQty
        {
            get
            {
                return m_dIssueQty;

            }
            set
            {
                m_dIssueQty = value;

            }
        }

        public Decimal BalanceQty
        {
            get
            {
                return m_dBalanceQty;

            }
            set
            {
                m_dBalanceQty = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

    }
}
