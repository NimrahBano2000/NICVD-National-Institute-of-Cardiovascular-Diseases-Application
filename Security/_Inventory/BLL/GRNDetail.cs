using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class GRNDetail
    {
        #region  Attributes 

        private Int32 m_nId = 0;

        private String m_strGrNO = String.Empty;

        private String m_strItemCode = String.Empty;

        private Int32 m_nPOQuantity = 0;

        private Int32 m_nGRNQuantity = 0;

        private Decimal m_dRate = 0;

        //private Decimal m_dTradePrice = 0;

        private Decimal m_dRetailPrice = 0;

        //private Decimal m_dGST = 0;

        private Decimal m_dDiscount = 0;
        public String BatchNo { get; set; }
        public String LotNo { get; set; }
        public DateTime ExpiryDate { get; set; }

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

        public String GrNO
        {
            get
            {
                return m_strGrNO;

            }
            set
            {
                m_strGrNO = value;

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

        public Int32 POQuantity
        {
            get
            {
                return m_nPOQuantity;

            }
            set
            {
                m_nPOQuantity = value;

            }
        }

        public Int32 GRNQuantity
        {
            get
            {
                return m_nGRNQuantity;

            }
            set
            {
                m_nGRNQuantity = value;

            }
        }

        public Decimal Rate
        {
            get
            {
                return m_dRate;

            }
            set
            {
                m_dRate = value;

            }
        }

        //public Decimal TradePrice
        //{
        //    get
        //    {
        //        return m_dTradePrice;

        //    }
        //    set
        //    {
        //        m_dTradePrice = value;

        //    }
        //}

        public Decimal RetailPrice
        {
            get
            {
                return m_dRetailPrice;

            }
            set
            {
                m_dRetailPrice = value;

            }
        }

        //public Decimal GST
        //{
        //    get
        //    {
        //        return m_dGST;

        //    }
        //    set
        //    {
        //        m_dGST = value;

        //    }
        //}

        public Decimal Discount
        {
            get
            {
                return m_dDiscount;

            }
            set
            {
                m_dDiscount = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

    }
}
