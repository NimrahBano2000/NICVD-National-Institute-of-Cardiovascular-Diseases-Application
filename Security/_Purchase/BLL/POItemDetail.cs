using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security
{
    public class POItemDetail
    {
        #region  Attributes

        private Int32 m_nId = 0;
        public int POId { get; set; } = 0;

        private String m_strPurchaseOrderNo = String.Empty;
        public int POBalanceQty { get; set; }

        public Decimal TradePrice { get; set; } = 0;

        public Decimal RetailPrice { get; set; } = 0;

        public Decimal GST { get; set; } = 0;

        public Decimal Discount { get; set; } = 0;

        private String m_strItemCode = String.Empty;
        public int ItemID { get; set; } = 0;

        private int m_nQuantity = 0;

        private Decimal m_dUnitPrice = 0;

        private Decimal m_dAmount = 0;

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

        public String PurchaseOrderNo
        {
            get
            {
                return m_strPurchaseOrderNo;

            }
            set
            {
                m_strPurchaseOrderNo = value;

            }
        }


        public String ItemCode
        {
            get
            {
                return m_strItemCode;

            }
            set
            {
                m_strItemCode = value;

            }
        }

        public int Quantity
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

        public Decimal UnitPrice
        {
            get
            {
                return m_dUnitPrice;

            }
            set
            {
                m_dUnitPrice = value;

            }
        }

        public Decimal Amount
        {
            get
            {
                return m_dAmount;

            }
            set
            {
                m_dAmount = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

	}
}
