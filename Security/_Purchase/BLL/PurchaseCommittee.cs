using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Security
{
    public class PurchaseCommittee
    {
        #region  Attributes

        private Int32 m_nId = 0;

        private String m_strCommitteeType = String.Empty;

        public string ItemCategory { get; set; }

        private Boolean m_bIsActive = false;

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

        public String CommitteeType
        {
            get
            {
                return m_strCommitteeType;

            }
            set
            {
                m_strCommitteeType = value;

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

        #endregion

        #region  Methods 

        #endregion

	}
}
