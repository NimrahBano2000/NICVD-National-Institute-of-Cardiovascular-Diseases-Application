using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class PR_ItemDetail
    {
        #region  Attributes

        private Int32 m_nId = 0;

        private String m_strPRINo = String.Empty;

        public int ItemID { get; set; } = 0;

        public string ReqNo { get; set; } = string.Empty;
        public decimal PRQty { get; set; } = 0;
        
        private Decimal m_dRequiredQty = 0;

        private DateTime m_dtRequiredDate = DateTime.Today;
        public string PurchaseOrderNo { get; set; }

        private Decimal m_dRate = 0;

        private Decimal m_dPoQty = 0;

        private Decimal m_dPoRate = 0;
        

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

        public String PRINo
        {
            get
            {
                return m_strPRINo;

            }
            set
            {
                m_strPRINo = value;

            }
        }

       
        public Decimal RequiredQty
        {
            get
            {
                return m_dRequiredQty;

            }
            set
            {
                m_dRequiredQty = value;

            }
        }

        public DateTime RequiredDate
        {
            get
            {
                return m_dtRequiredDate;

            }
            set
            {
                m_dtRequiredDate = value;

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

        public Decimal PoQty
        {
            get
            {
                return m_dPoQty;

            }
            set
            {
                m_dPoQty = value;

            }
        }

        public Decimal PoRate
        {
            get
            {
                return m_dPoRate;

            }
            set
            {
                m_dPoRate = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

	}
}
