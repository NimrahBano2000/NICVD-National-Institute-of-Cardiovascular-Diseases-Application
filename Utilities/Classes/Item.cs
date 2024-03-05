using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utilities
{
    public class Item
    {
        #region  Attributes and Properties

        private int _itemDetailID;
        public int ItemDetailID
        {
            get { return _itemDetailID; }
            set { _itemDetailID = value; }
        }

        private Double _qty;
        public Double Qty
        {
            get { return _qty; }
            set { _qty = value; }
        }

        private int _dozeID;
        public int DozeID
        {
            get { return _dozeID; }
            set { _dozeID = value; }
        }

        private Double _Rate;
        public Double Rate
        {
            get { return _Rate; }
            set { _Rate = value; }
        }

        private string _doze;
        public string Doze
        {
            get { return _doze; }
            set { _doze = value; }
        }

        private string _remarks;
        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }

        private bool _isNewItem = false;
        public bool IsNewItem
        {
            get { return _isNewItem; }
            set { _isNewItem = value; }
        }

        private int _ServiceID;
        public int ServiceID
        {
            get { return _ServiceID; }
            set { _ServiceID = value; }
        }
        private int _IssueID;
        public int IssueQty
        {
            get { return _IssueID; }
            set { _IssueID = value; }
        }
        private string _Description;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private string _DetailID;
        public string DetailID
        {
            get { return _DetailID; }
            set { _DetailID = value; }
        }

        private string _BillingInOrOut;
        /// <summary>
        /// For Pharmacy Purpose
        /// </summary>
        public string BillingInOrOut
        {
            get { return _BillingInOrOut; }
            set { _BillingInOrOut = value; }
        }

        private bool _IsCharged = true;
        /// <summary>
        /// For Pharmacy Purpose
        /// Default Value True
        /// </summary>
        public bool IsCharged
        {
            get { return _IsCharged; }
            set { _IsCharged = value; }
        }

        #endregion
    }
}
