using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;

namespace Security
{
    public class StockAdjustment
    {
        #region  Attributes

        private Int32 m_nId = 0;
        public string AdjustmentNo { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;

        private Byte m_byAdjustID = 0;

        private int m_shItemID = 0;

        private int m_shDeptID = 0;

        private Int32 m_nQuantity = 0;
        public int OldBalance { get; set; } = 0;
        public int AdjustedBalance { get; set; } = 0;
        public string LotNo { get; set; }
        public string BatchNo { get; set; }
        public DateTime ExpiryDate { get; set; } = DateTime.Now;
        private Int32 m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Today;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private Boolean m_bIsActive = true;

        private int m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

        public Byte AdjustID
        {
            get
            {
                return m_byAdjustID;

            }
            set
            {
                m_byAdjustID = value;

            }
        }

        public int ItemID
        {
            get
            {
                return m_shItemID;

            }
            set
            {
                m_shItemID = value;

            }
        }

        public int DeptID
        {
            get
            {
                return m_shDeptID;

            }
            set
            {
                m_shDeptID = value;

            }
        }

        public Int32 Quantity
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

        public Int32 CreatedBy
        {
            get
            {
                return m_nCreatedBy;

            }
            set
            {
                m_nCreatedBy = value;

            }
        }

        public DateTime CreatedOn
        {
            get
            {
                return m_dtCreatedOn;

            }
            set
            {
                m_dtCreatedOn = value;

            }
        }

        public String InsertedTerminal
        {
            get
            {
                return m_strInsertedTerminal;

            }
            set
            {
                m_strInsertedTerminal = value;

            }
        }

        public String InsertedTerminalIP
        {
            get
            {
                return m_strInsertedTerminalIP;

            }
            set
            {
                m_strInsertedTerminalIP = value;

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

        public Int32 BranchID
        {
            get
            {
                return m_nBranchId;

            }
            set
            {
                m_nBranchId = value;

            }
        }

        #endregion

        #region  Methods 

        #endregion

    }
}
