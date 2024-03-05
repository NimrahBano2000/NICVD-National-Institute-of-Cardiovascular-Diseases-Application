using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class BOQDetail
    {
        #region  Attributes

        public int ID { get; set; } = 0;

        private Int32 m_nBOQId = 0;

        private String m_strDescription = String.Empty;

        private String m_strUnit = String.Empty;

        private String m_strQuantity = String.Empty;

        private String m_strRate = String.Empty;

        private String m_strAmount = String.Empty;

        #endregion

        #region  Constructors 

        #endregion

        #region  Properties 

        public Int32 BOQId
        {
            get
            {
                return m_nBOQId;

            }
            set
            {
                m_nBOQId = value;

            }
        }

        public String Description
        {
            get
            {
                return m_strDescription;

            }
            set
            {
                m_strDescription = value;

            }
        }

        public String Unit
        {
            get
            {
                return m_strUnit;

            }
            set
            {
                m_strUnit = value;

            }
        }

        public String Quantity
        {
            get
            {
                return m_strQuantity;

            }
            set
            {
                m_strQuantity = value;

            }
        }

        public String Rate
        {
            get
            {
                return m_strRate;

            }
            set
            {
                m_strRate = value;

            }
        }

        public String Amount
        {
            get
            {
                return m_strAmount;

            }
            set
            {
                m_strAmount = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

	}
}
