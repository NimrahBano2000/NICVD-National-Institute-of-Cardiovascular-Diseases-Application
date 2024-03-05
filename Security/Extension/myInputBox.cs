using System;
using System.Windows.Forms;
using Telerik.WinControls;
using Utilities;


namespace Security
{
    public partial class myInputBox : FormExtention
    {
        public myInputBox()
        {
            InitializeComponent();
        }

        public bool isOK = false;
        public string reason;

        private void btnCancel_Click(object sender, EventArgs e)
        {
            reason = txtReason.Text;

            isOK = false;
            Hide();
            
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            isOK = true;

            reason = txtReason.Text;
            if (reason == "")
            {
                Helper.CustomMessage("\n Enter leave cancellation Reason,\nField cannot be left empty", "Information", RadMessageIcon.Exclamation);
             
            }
            else
            {
                Hide();
            }
           
        }
    }
}
