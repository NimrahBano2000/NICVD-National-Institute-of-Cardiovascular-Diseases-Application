using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class PurchaseReturnDetail
    {
        private Int32 m_nId = 0;

        private Int32 m_nPurchaseReturnID = 0;

        private Int32 m_nItemID = 0;

        private Int32 m_nReturnQty = 0;

        private Decimal m_dRate = 0;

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

        public Int32 PurchaseReturnID
        {
            get
            {
                return m_nPurchaseReturnID;

            }
            set
            {
                m_nPurchaseReturnID = value;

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

        public Int32 ReturnQty
        {
            get
            {
                return m_nReturnQty;

            }
            set
            {
                m_nReturnQty = value;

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

        #endregion 


    }
}
