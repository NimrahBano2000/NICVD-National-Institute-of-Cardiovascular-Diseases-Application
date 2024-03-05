using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class WorkOrderDetail
    {
        #region  Attributes

        private Int32 m_nId = 0;

        private Int32 m_nWorkOrderID = 0;

        private String m_strDetails = String.Empty;

        private String m_strUnit = String.Empty;

        private Int32 m_nNoofJobs = 0;

        private Decimal m_dRate = 0;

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

        public int WorkOrderID
        {
            get
            {
                return m_nWorkOrderID;

            }
            set => m_nWorkOrderID = value;
        }

        public String Details
        {
            get
            {
                return m_strDetails;

            }
            set
            {
                m_strDetails = value;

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

        public Int32 NoofJobs
        {
            get
            {
                return m_nNoofJobs;

            }
            set
            {
                m_nNoofJobs = value;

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
