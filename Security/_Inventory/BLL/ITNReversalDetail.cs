using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class ITNReversalDetail
    {
        #region  Attributes

        private Int32 m_nId = 0;

        public int ITNRevNoID { get; set; } = 0;

        private String m_strITNo = String.Empty;

        private Int32 m_nItemID = 0;

        private Int32 m_nGenericItemID = 0;
        public string LotNo { get; set; }
        public string Batch { get; set; }
        public Decimal ReturnQty { get; set; } = 0;
        public Decimal IssueQty { get; set; } = 0;
        public Decimal BalanceQty { get; set; } = 0;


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

        public Int32 GenericItemID
        {
            get
            {
                return m_nGenericItemID;

            }
            set
            {
                m_nGenericItemID = value;

            }
        }

      

        #endregion

        #region  Methods 

        #endregion

	}
}
