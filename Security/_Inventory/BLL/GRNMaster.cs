using System;
using Utilities;

namespace Security
{
    public class GRNMaster
    {
        #region  Attributes 

        private Int32 m_nId = 0;

        private String m_strGrNO = String.Empty;
        public string ReqNo { get; set; } = string.Empty;
        public int CostCenterID { get; set; } = 0;
        private String m_strDocNo = String.Empty;

        private DateTime m_strGrnDate = Helper.GetDefaultDateTime();

        private String m_strInvoiceNo = String.Empty;

        private DateTime m_strInvoiceDate = Helper.GetDefaultDateTime();
        public decimal GSTAmount { get; set; } = 0;

        private String m_strPONumber = String.Empty;

        private DateTime m_strPODate = Helper.GetDefaultDateTime();
        public string DocUploadPath { get; set; }=string.Empty;

        private Int32 m_nSupplierID = 0;

        private Int32 m_nPayTermID = 0;

        private String m_strRemarks = String.Empty;

        private String m_strTotalAmount = String.Empty;

        private Boolean m_bIsGRNPosted = false;
        public Boolean IsAuditInspected { get; set; }

        private int m_nCreatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtCreatedOn = DateTime.Now;

        private string m_strInsertedTerminal = Helper.Terminal;

        private string m_strInsertedTerminalIP = Helper.TerminalIP;

        private int m_nUpdatedBy = Security.Session.getObject(null).MasterUserCreation.UserID;

        private DateTime m_dtUpdatedOn = DateTime.Now;

        private string m_strUpdatedTerminal = Helper.Terminal;

        private string m_strUpdatedTerminalIP = Helper.TerminalIP;

        private bool m_bIsActive = true;

        private bool m_bIsDirectGRN = true;

        private Int32 m_nGRNType = 0;

        private Int32 m_nBranchId = Security.Session.getObject(null).MasterUserCreation.BranchID;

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

        public String DocNo
        {
            get
            {
                return m_strDocNo;
            }
            set
            {
                m_strDocNo = value;
            }
        }

        public DateTime GrnDate
        {
            get
            {
                return m_strGrnDate;

            }
            set
            {
                m_strGrnDate = value;

            }
        }

        public String InvoiceNo
        {
            get
            {
                return m_strInvoiceNo;

            }
            set
            {
                m_strInvoiceNo = value;

            }
        }

        public DateTime InvoiceDate
        {
            get
            {
                return m_strInvoiceDate;

            }
            set
            {
                m_strInvoiceDate = value;

            }
        }

        public String PONumber
        {
            get
            {
                return m_strPONumber;

            }
            set
            {
                m_strPONumber = value;

            }
        }

        public DateTime PODate
        {
            get
            {
                return m_strPODate;

            }
            set
            {
                m_strPODate = value;

            }
        }

        public Int32 SupplierID
        {
            get
            {
                return m_nSupplierID;

            }
            set
            {
                m_nSupplierID = value;

            }
        }

        public Int32 PayTermID
        {
            get
            {
                return m_nPayTermID;

            }
            set
            {
                m_nPayTermID = value;

            }
        }

        public String Remarks
        {
            get
            {
                return m_strRemarks;

            }
            set
            {
                m_strRemarks = value;

            }
        }

        public String TotalAmount
        {
            get
            {
                return m_strTotalAmount;

            }
            set
            {
                m_strTotalAmount = value;

            }
        }

        public Boolean IsGRNPosted
        {
            get
            {
                return m_bIsGRNPosted;

            }
            set
            {
                m_bIsGRNPosted = value;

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

        public Int32 UpdatedBy
        {
            get
            {
                return m_nUpdatedBy;

            }
            set
            {
                m_nUpdatedBy = value;

            }
        }

        public String UpdatedTerminal
        {
            get
            {
                return m_strUpdatedTerminal;

            }
            set
            {
                m_strUpdatedTerminal = value;

            }
        }

        public String UpdatedTerminalIP
        {
            get
            {
                return m_strUpdatedTerminalIP;

            }
            set
            {
                m_strUpdatedTerminalIP = value;

            }
        }

        public DateTime UpdatedOn
        {
            get
            {
                return m_dtUpdatedOn;

            }
            set
            {
                m_dtUpdatedOn = value;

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

        public Boolean IsDirectGRN
        {
            get
            {
                return m_bIsDirectGRN;

            }
            set
            {
                m_bIsDirectGRN = value;

            }
        }

        public Int32 GRNType
        {
            get
            {
                return m_nGRNType;

            }
            set
            {
                m_nGRNType = value;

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
