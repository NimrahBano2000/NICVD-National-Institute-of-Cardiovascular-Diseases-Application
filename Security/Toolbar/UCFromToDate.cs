using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Security
{
    public partial class UCFromToDate : ReportAbstractClass
    {
        private bool isEssential;

        public bool IsEssential
        {
            get { return isEssential; }
            set { isEssential = value;
            if (isEssential)
            {
                chkFrom.Checked = true;
                chkFrom.Enabled = false;
                chkTo.Checked = true;
                chkTo.Enabled = false;
            }
            }
        }

        public UCFromToDate()
        {
            InitializeComponent();
        }

        private void chkFrom_CheckedChanged(object sender, EventArgs e)
        {
            //pnlFrom.Enabled = chkFrom.Checked;
            if (chkFrom.Checked)
            {
                pnlFrom.Enabled = true;
               
            }
            else
            {
                pnlFrom.Enabled = false;
                dtFromDate.ResetText();
                
            }
           
        }

        private void chkTo_CheckedChanged(object sender, EventArgs e)
        {
           // pnlTo.Enabled = chkTo.Checked;

            if (chkTo.Checked)
            {
                pnlTo.Enabled = true;
            }
            else
            {
                pnlTo.Enabled = false;
                dtToDate.ResetText();
            }
        }

        public string WhereClause(string DBVarName)
        {
            string retValue = " ";

            if (chkFrom.Checked)
                retValue += " AND " + DBVarName + " >= CONVERT(datetime, '" + dtFromDate.Value.ToString("dd/MM/yyyy") + " 00:00:00" + "') ";
            if (chkTo.Checked)
                retValue += " AND " + DBVarName + " <= CONVERT(datetime, '" + dtToDate.Value.ToString("dd/MM/yyyy") + " 23:59:59" + "') ";                
                //retValue += " AND " + DBVarName + " <= '" + dtToDate.Value.ToShortDateString() + "' ";

            return retValue;
        }

        public string Critaria(string DBDisplayMemberName)
        {
            string retValue = "";

            if (chkFrom.Checked)
                retValue += " " + DBDisplayMemberName + " >= '" + dtFromDate.Value.ToString("dd/MM/yyyy") + "' " + Environment.NewLine;
            if (chkTo.Checked)
                retValue += " " + DBDisplayMemberName + " <= '" + dtFromDate.Value.ToString("dd/MM/yyyy") + "' " + Environment.NewLine;

            return retValue; 
            
        }

        private void Enter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((sender is CheckBox) && ((((CheckBox)sender).Name == chkTo.Name && !chkTo.Checked)))
                return;
            if (e.KeyChar == (char)Keys.Enter)
            {
                this.ActiveControl = (Control)sender;
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
            }
        }
        
        private void ResetState()
        {
            chkFrom.Checked = false;
            chkTo.Checked = false;
            dtFromDate.Text = "";
            dtToDate.Text = "";
        }

        public override void SetValue(string value)
        {
            dtFromDate.Value = DateTime.Parse(value);
            dtToDate.Value = DateTime.Parse(value);
        }

        public override bool isSet()
        {
            bool retVal = true;
            if (!chkFrom.Checked && !chkTo.Checked)
                retVal = false;
            return retVal;
        }

        public object FromValue()
        {
            if (chkFrom.Checked)
                return Convert.ToDateTime(dtFromDate.Value.ToString("dd/MM/yyyy") + " 00:00:00") ;
            return null;
        }

        public object ToValue()
        {
            if (chkTo.Checked)
                return Convert.ToDateTime(dtToDate.Value.ToString("dd/MM/yyyy") + " 23:59:59");
            return null;
        }

        private void dtToDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
