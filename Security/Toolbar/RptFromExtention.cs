using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Globalization;
using Telerik.WinControls;
using Telerik.WinControls.Themes;
using Telerik.WinControls.UI;
namespace Security
{
    public class RptFromExtention: RadForm
    {

        #region Class Variable

        public int _computerID = 0;
        public int _departmentID = 0;
        //public UCAUDIT.ucToolBar ucToolBar2;
        public ucReportToolBar ucReportToolBar1;

        public bool bUpdateMode = false;
        public static bool IsLoaded = false;
        public int LoginComputerDeparmentID = 0;
        public int LoginUserDeparmentID = 0;
        public int MenuID = -1000;//IDRMenuID 
        public CrystalDecisions.CrystalReports.Engine.ReportClass rpt;
        public frmReportViewer objReportViewer;
        public bool ApplyFormatOnDateTime = true;

        #endregion

        #region Form Event and Methods

        private void _setReportViewer(SecurityManagerDB objSecManagerDB, MasterUserCreation m_objUser)
        {
            if (objSecManagerDB.CanExport(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID,m_objUser.BranchID))
                objReportViewer.crystalReportViewer1.ShowExportButton = true;
            else
                objReportViewer.crystalReportViewer1.ShowExportButton = false;

            
            if (objSecManagerDB.CanPrintAfterPreview(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                objReportViewer.crystalReportViewer1.ShowPrintButton = true;
            else
                objReportViewer.crystalReportViewer1.ShowPrintButton = false;

            objReportViewer.crystalReportViewer1.ShowRefreshButton = false;
        }

        private void IntializeFormDefaultSetting()
        {
            //System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            objReportViewer = new frmReportViewer();

            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            //this.MaximumSize = this.MinimumSize = this.Size;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        public virtual void Frm_OnLoad()
        {

            ClearControls();

           
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
            MasterUserCreation  m_objUser = GetUser();

            BindCombos();

            _setReportViewer(objSecManagerDB, m_objUser);
            
        }

        public virtual void InitiailizeUC() { }

        public virtual void Frm_OnClosed()
        {

        }

        public virtual void BindCombos()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public void Frm_KeyDownShortcut(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                this.SelectNextControl(this.ActiveControl, true, true, true, true);

            else if (e.KeyCode == Keys.X && e.Modifiers == Keys.Alt)
            {
                this.btnClose_Click(null, null);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.btnClear_Click(null, null);
                Form_Inital_Position();
                this.Frm_OnLoad();
            }
            else if (e.KeyCode == Keys.P && e.Modifiers == Keys.Alt)
            {
                /////////////Print////////////////
                btnPrint_Click(null, null);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.V && e.Modifiers == Keys.Alt)
            {
                /////////////Preview////////////////
                btnPreview_Click(null, null);
                e.Handled = true;
            }
        }

        public virtual bool isAnyCritariaSelected()
        {
            foreach (object var in this.Controls)
            {
                if (var is ReportAbstractClass)
                {
                    if (((ReportAbstractClass)var).isSet())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public virtual void Form_Inital_Position()
        {

        }

        #endregion

        #region UCToolBar Events and Methods

        public virtual MasterUserCreation  GetUser()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual SecurityManagerDB GetSecurityManagerDB()
        {
            throw new Exception("The method or operation is not implemented.");
        }
        public virtual void toolbtnExport_Click(object sender, EventArgs e) 
        {
        
        }
        public virtual void cmbpnlComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public virtual void btnPreview_Click(object sender, EventArgs e)
        {
            if (!isAnyCritariaSelected())
            {
                if (MessageBox.Show("You have not selected any criteria. This will show you all the records and may cause deadly slow performance." +
                                    Environment.NewLine + Environment.NewLine +
                                    " Do you want to continue anyway?",
                                    "No Criteria Entered", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation,MessageBoxDefaultButton.Button2) == DialogResult.No)
                    return;
            } 
            if (ValidateParameters())
            {
                SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
                MasterUserCreation m_objUser = GetUser();

                if (objSecManagerDB.CanPreview(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID,m_objUser.BranchID))
                {
                    if (rpt != null)
                    {
                        System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
                        
                        rpt = (CrystalDecisions.CrystalReports.Engine.ReportClass)
                                   Activator.CreateInstance(rpt.GetType());

                    }
                    if (ValidateParameters())
                    {
                        if (FillReport() == true)
                        {
                            #region Hide "PRINTTIME1" Filed and Add time in "TIME" Filed
                            
                            //((CrystalDecisions.CrystalReports.Engine.FieldObject)rpt.ReportDefinition.Sections[3].ReportObjects["PrintTime1"]).Left = 2950;                          
                            //((CrystalDecisions.CrystalReports.Engine.FieldObject)rpt.ReportDefinition.Sections[3].ReportObjects["PrintTime1"]).EnableSuppress = 2950;
                            CultureInfo ci = new CultureInfo("en-US");

                            try
                            {
                                string time = DateTime.Now.ToShortTimeString();
                                rpt.DataDefinition.FormulaFields["Time"].Text = "\"" +
                                DateTime.Now.ToString("D", ci) + " " + time + "\"";
                                ((FieldObject)rpt.ReportDefinition.ReportObjects["Time1"]).Width += 1000;

                                ReportObject reportObject = rpt.ReportDefinition.ReportObjects["PrintTime1"];
                                if (reportObject != null && reportObject.Kind == ReportObjectKind.FieldObject)
                                {
                                    FieldObject fieldObject = (FieldObject)reportObject;
                                    //fieldObject.Top = top;
                                    //fieldObject.Left = left;
                                    //fieldObject.Height = height;
                                    //fieldObject.Width = width;

                                    //if (fieldObject.Font.Bold)
                                    //{
                                    //    fieldObject.Color = Color.Blue;
                                    //}

                                    //Border border = fieldObject.Border;
                                    //border.BackgroundColor = Color.White;
                                    //border.BorderColor = Color.Red;

                                    ObjectFormat objectFormat = fieldObject.ObjectFormat;
                                    //objectFormat.EnableCanGrow = false;
                                    objectFormat.EnableSuppress = true;
                                    //objectFormat.EnableCloseAtPageBreak = true;
                                    //objectFormat.EnableKeepTogether = true; \

                                }

                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Develper Note: In this Report you have missed Time Formula or PrintTime Field."+Environment.NewLine+"Name the Fields as 'Time1' and 'PrintTime1'.");
                            }
                            #endregion

                            #region Change All dateTime Format to 00/00/0000 00:00

                            if (ApplyFormatOnDateTime)
                            {
                                try
                                {
                                    foreach (ReportObject var in rpt.ReportDefinition.ReportObjects)
                                    {
                                        if (!(var is FieldObject))
                                            continue;
                                        FieldObject fieldObject1 = (FieldObject)var;
                                        if (fieldObject1.DataSource.ValueType == FieldValueType.DateTimeField)
                                        {
                                            if (fieldObject1.FieldFormat.DateTimeFormat.DateFormat.DayFormat == DayFormat.NumericDay)
                                                fieldObject1.FieldFormat.DateTimeFormat.DateFormat.DayFormat = DayFormat.LeadingZeroNumericDay;

                                            if (fieldObject1.FieldFormat.DateTimeFormat.DateFormat.MonthFormat == MonthFormat.NumericMonth)
                                                fieldObject1.FieldFormat.DateTimeFormat.DateFormat.MonthFormat = MonthFormat.LeadingZeroNumericMonth;
                                            //Year is Normally Correct

                                            if (fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.TimeBase == TimeBase.On12Hour)
                                            {
                                                fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.TimeBase = TimeBase.On24Hour;

                                                if (fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.HourFormat == HourFormat.NumericHourNoLeadingZero)
                                                    fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.HourFormat = HourFormat.NumericHour;
                                                if (fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.MinuteFormat == MinuteFormat.NumericMinuteNoLeadingZero)
                                                    fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.MinuteFormat = MinuteFormat.NumericMinute;

                                                fieldObject1.FieldFormat.DateTimeFormat.TimeFormat.SecondFormat = SecondFormat.NumericNoSecond;

                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                { } 
                            }
                            #endregion
                            objReportViewer.ShowDialog();
                            
                            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("ur-PK");
                        }
                    }
                }
                else
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                
            }

        }

        public virtual void btnPrint_Click(object sender, EventArgs e)
        {
            if (!isAnyCritariaSelected())
            {
                if (MessageBox.Show("You have not selected any criteria. This will show you all the records and may cause deadly slow performance." +
                                    Environment.NewLine + Environment.NewLine +
                                    " Do you want to continue anyway?",
                                    "No Criteria Entered", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    return;
            }
            {
                SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
                MasterUserCreation m_objUser = GetUser();

                if (objSecManagerDB.CanPrint(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID,m_objUser.BranchID))
                {
                    if (ValidateParameters())
                    {
                        if (FillReport() == true)
                            objReportViewer.crystalReportViewer1.PrintReport();
                    }
                }
                else
                {
                    //MessageBox.Show("You are not Authorized to perform this Action. Please contact your System Administrator", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

        }
        public virtual void btnClear_Click(object sender, EventArgs e)
        {
            this.Controls[1].Focus();
            this.Controls[0].Focus();
            foreach (object var in this.Controls)
            {
                if (var is ReportAbstractClass)
                {
                    ((ReportAbstractClass)var).ClearControl();
                }
                else if (var is ComboBox)
                {
                    ((ComboBox)var).SelectedIndex=0;
                }
                else if (var is CheckBox)
                {
                    ((CheckBox)var).Checked = false;
                }
            }
            ClearControls();
        }

        public virtual void ClearControls()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Events

        public void KeyPressDigit(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        public void KeyPressDigit(object sender, KeyEventArgs e)
        {
            if (!char.IsDigit(Convert.ToChar(e.KeyCode)) && !char.IsControl(Convert.ToChar(e.KeyCode)))
                e.Handled = true;
        }

        #endregion

        #region Method

        public virtual bool ValidateParameters()
        {
            bool result = true;
            return result;
        }

        public virtual bool FillReport()
        {
            try
            {
                throw new Exception("The method Fill Report or operation is not implemented.");
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public void InitializeFromExtention(int menuID, Panel gb)
        {
            // 
            // ucReportToolBar1
            // 
            this.ucReportToolBar1 = new ucReportToolBar();

            ucReportToolBar1.toolbtnPreview.Click += new EventHandler(btnPreview_Click);
            ucReportToolBar1.toolbtnPrint.Click += new EventHandler(btnPrint_Click);
            ucReportToolBar1.toolbtnClear.Click += new EventHandler(btnClear_Click);
            ucReportToolBar1.toolbtnExit.Click += new EventHandler(btnClose_Click);
            ucReportToolBar1.toolbtnExport.Click +=new EventHandler(toolbtnExport_Click);
            this.ucReportToolBar1.Location = new System.Drawing.Point(-4, -1);
            this.ucReportToolBar1.Name = "ucToolBar2";
            this.ucReportToolBar1.Size = new System.Drawing.Size(862, 25);
            this.ucReportToolBar1.TabIndex = 153;


            MenuID = menuID;
            gb.Controls.Add(this.ucReportToolBar1);
            IntializeFormDefaultSetting();
        }

        public void InitializeFromExtention(int menuID, Panel gb, bool IsComboVisible, int LoginId)
        {
            // 
            // ucReportToolBar1
            // 
            this.ucReportToolBar1 = new ucReportToolBar();

            ucReportToolBar1.toolbtnPreview.Click += new EventHandler(btnPreview_Click);
            ucReportToolBar1.toolbtnPrint.Click += new EventHandler(btnPrint_Click);
            ucReportToolBar1.toolbtnClear.Click += new EventHandler(btnClear_Click);
            ucReportToolBar1.toolbtnExit.Click += new EventHandler(btnClose_Click);
            ucReportToolBar1.toolbtnExport.Click += new EventHandler(toolbtnExport_Click);
           
            ucReportToolBar1.cmbUserType.Visible = IsComboVisible;
            ucReportToolBar1.cmbUserType.ComboBox.SelectedIndexChanged += new EventHandler(cmbpnlComboBox_SelectedIndexChanged);
            this.ucReportToolBar1.Location = new System.Drawing.Point(-4, -1);
            this.ucReportToolBar1.Name = "ucToolBar2";
            this.ucReportToolBar1.Size = new System.Drawing.Size(862, 25);
            this.ucReportToolBar1.TabIndex = 153;


            MenuID = menuID;
            gb.Controls.Add(this.ucReportToolBar1);
            IntializeFormDefaultSetting();
        }
        protected void MakeItDisable(object sender, EventArgs e)
        {
            this.SelectNextControl(this.ActiveControl, true, true, true, true);
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // RptFromExtention
            // 
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "RptFromExtention";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        public void SetControlValue(string Value)
        {
            Control c = (this.Controls)[0];
            ((ReportAbstractClass)c).SetValue(Value);
        }
        
        public void SetControlValue(string ControlName, string Value)
        {
            Control c = (this.Controls.Find(ControlName, true))[0];
            ((ReportAbstractClass)c).SetValue(Value);
        }

        public void SetControlValue(string[] ControlNames, string[] Values)
        {
            int i = 0;
            foreach (string ControlName in ControlNames)
            {
                string Value = Values[i];
                Control c = (this.Controls.Find(ControlName, true))[0];
                ((ReportAbstractClass)c).SetValue(Value);
                i++;
            }
            
        }

       

        internal void SelectReport(int rptNo,string ReportTypeCombo)
        {
            Control c = (this.Controls.Find(ReportTypeCombo, true))[0] ;
            ((ComboBox)c).SelectedValue =rptNo ;
        }
    }
}