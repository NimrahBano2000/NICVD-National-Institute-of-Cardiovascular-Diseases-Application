using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Security
{
    public class ReportAbstractClass : UserControl
    {
        public virtual void ClearControl()
        {
            foreach (object var in this.Controls)
            {
                clearvalues(var);
                if (var is Panel)
                    clearPanelvalues((Panel)var);
            }
        }

        private void clearPanelvalues(Panel pnl)
        {
            foreach (object var in pnl.Controls)
            {
                clearvalues(var);
                if (var is Panel)
                    clearPanelvalues((Panel)var);
            }
        }

        private static void clearvalues(object var)
        {
            if (var is TextBox)
            {
                ((TextBox)var).Text = string.Empty;
            }
            else if (var is ComboBox)
            {
                if (((ComboBox)var).Items.Count > 0)
                    ((ComboBox)var).SelectedIndex = 0;
            }
            else if (var is DateTimePicker)
            {
                ((DateTimePicker)var).Value = DateTime.Now;
            }
            else if (var is CheckBox)
            {
                ((CheckBox)var).Checked = false;
            }
        }

        public virtual void SetValue(string value) { /*Treat like a Abract Method*/ }

        public virtual bool isSet()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
