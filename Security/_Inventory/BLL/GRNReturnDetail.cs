using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security
{
    public class GRNReturnDetail
	{
        #region  Attributes

        private Int32 m_nId = 0;

        private Int32 m_nGRNReturnID = 0;

        private String m_strGRNo = String.Empty;
        public string BatchNo { get; set; } = string.Empty;
        public string LotNo { get; set; } = string.Empty;
        private Int32 m_nItemID = 0;

        private Int32 m_nIssuedQty = 0;

        private Int32 m_nReturnQty = 0;

        private Decimal m_dRate = 0;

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

        public Int32 GRNReturnID
        {
            get
            {
                return m_nGRNReturnID;

            }
            set
            {
                m_nGRNReturnID = value;

            }
        }

        public String GRNo
        {
            get
            {
                return m_strGRNo;

            }
            set
            {
                m_strGRNo = value;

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

        public Int32 IssuedQty
        {
            get
            {
                return m_nIssuedQty;

            }
            set
            {
                m_nIssuedQty = value;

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

        #region  Methods 

        #endregion

	}
}
