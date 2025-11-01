using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using Utilities;
using Telerik.WinControls.UI;
using Security;
using System.DirectoryServices.AccountManagement;
using System.Reflection;
using Telerik.WinControls;


namespace ERP
{

   
    public partial class frmLogin : RadForm
    {
        //private DialogResult m_dResult = DialogResult.Cancel;
       
        private MasterUserCreation m_objUser;
      
        public static string ComputerName;
       
     
       
        public frmLogin()
        {
            InitializeComponent();
            //txtLoginId.LostFocus += new EventHandler(txtLoginId_LostFocus);
        }

        ACTDirectory objACD = new ACTDirectory();
       
        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }

        }

        void txtLoginId_LostFocus(object sender, EventArgs e)
        {

        }
       

        private void frmLogin_Load(object sender, EventArgs e)
        {
            
            
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            // ' dictionary.Add("Select", 0)
            // ' dictionary.Add("Larkana", 2)
            dictionary.Add("KARACHI", 1);
            dictionary.Add("SUKKUR", 2);
            dictionary.Add("KHAIRPUR", 3);
            dictionary.Add("SEHWAN", 4);
            dictionary.Add("LARKANA", 5);
            dictionary.Add("NAWABSHAH", 6);
            dictionary.Add("HYDERABAD", 7);
            dictionary.Add("TMK", 8);
            dictionary.Add("MITHI", 9);
            dictionary.Add("LIYARI", 10);

            // 'Initialize DisplayMember and ValueMember of an existing combobox to be filled with dictionary values

            cmbBranch.DisplayMember = "Key";
            cmbBranch.ValueMember = "Value";

            // 'Bind the combobox to dictionary

            cmbBranch.DataSource = new BindingSource(dictionary, null);

            string userName = Environment.UserName;
            txtADLogin.Text = userName;
            txtADLogin.Text = "baqar.hussain";
            //txtADLogin_Validated(null,null);
            txtAdPassword.Focus();
            lblRights.Text = $"Powered By IT Department \n (C) {DateTime.Today.Year - 1} - {DateTime.Today.Year} NICVD. All Rights are Reserved";
        }

        private void txtLoginId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                txtPassword.Focus();
            }
        }

        private void txtLoginId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((TextBox)sender).Text.Contains("-"))
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;

            }
            else
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.Equals(e.KeyChar, '-'))
                    e.Handled = true;
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.Focus();
            }
        }

        private void swSignOption_ValueChanged(object sender, EventArgs e)
        {
            if (swSignOption.Value == true)
            {
                pnlNoAD.Visible = false;
                pnlActiveD.Visible = true;
            }
            else
            {
                pnlNoAD.Visible = true;
                pnlActiveD.Visible = false;
            }
        }

    

        private void txtADLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //txtADLogin_Validated(null, null);
            }

            
        }

        private void txtADLogin_Validated(object sender, EventArgs e)
        {
            //if (!string.IsNullOrWhiteSpace(txtADLogin.Text)) 
            //{ 
            // ACTDirectory objAD = new ACTDirectory();
            //string Label = string.Empty;
            //if (objAD.ValidateUser(objAD.Reterieve_DirectoryObject(objAD.Decrypt(ConfigurationSettings.AppSettings.Get("Domain").ToString())), txtADLogin.Text, out Label))
            //{
            //    if (!Label.Equals(string.Empty))
            //    {
            //         //lblUserInformation.Text = Helper.userDesignation = Label;
            //    }
            //    txtAdPassword.Enabled = true;
            //    btnAdLogin.Enabled = true;
            //}
            //else
            //{
            //    lblUserInformation.Text = Label;
            //    txtAdPassword.Enabled = false;
            //    btnAdLogin.Enabled = false;
            //}
            //}
        }

        private void btnAdLogin_Click(object sender, EventArgs e)
        {
            //DataTable dtLogin = new MasterUserCreationDB().GetAllMasterUserCreation(loginName: txtADLogin.Text, branchID: cmbBranch.SelectedValue.ToString());
            DataTable dtLogin = new MasterUserCreationDB().GetAllMasterUserCreation(loginName: txtADLogin.Text, branchID: cmbBranch.SelectedValue.ToString());
            

            //if (new ACTDirectory().AuthenticateUser(new ACTDirectory().Decrypt(ConfigurationSettings.AppSettings.Get("Domain").ToString()), txtADLogin.Text, txtAdPassword.Text))
            {
                //if (dtLogin.Rows.Count > 0)
                {
                    //m_objUser = new MasterUserCreationDB().GetMasterUserCreation(Convert.ToInt32(dtLogin.Rows[0]["UserID"].ToString()));
                    m_objUser = new MasterUserCreationDB().GetMasterUserCreation(1118);

                    lblMessage.Text = "Login Successfully";
                    Security.Session.getObject(m_objUser);
                    this.Close();
                    frmMain.IsLoaded = true;
                    frmMain.DomainName = m_objUser.LoginName;
                    frmMain.SateliteCenter = cmbBranch.Text;
                    frmMain.SateliteCenterID = cmbBranch.SelectedValue.ToString();


                    ActivityLogs objAL = new ActivityLogs();
                    ActivityLogsDB objALDB = new ActivityLogsDB();

                    objAL.ActivityStart = Helper.ServerTime();
                    objAL.UserID = Convert.ToInt16(m_objUser.UserID);
                    objAL.MenuID = Convert.ToInt16(0);
                    objAL.BranchID = Convert.ToByte(m_objUser.BranchID);
                    objAL.ActivityEnd = Helper.ServerTime();
                    objAL.SQLQuery = "Active Directory";
                    objAL.IsActive = true;
                    objAL.TerminalName = Helper.Terminal;
                    objAL.TerminalIP = Helper.TerminalIP;
                    objAL.ReportName = "Login Screen";
                    objAL.RPTName = "Login Screen";
                    objAL.StatusID = 1;
                    objALDB.InsertActivityLogs(objAL);
                    #region Code for Update Checking
                    DataTable dtbranch = new UserDB().GetBranchInformation(branchId: m_objUser.BranchID);
                    if (Convert.ToInt32(dtbranch.Rows[0]["BuildNo"].ToString()) > Convert.ToInt32(Assembly.GetExecutingAssembly().GetName().Version.Revision.ToString())) 
                    {
                        //Helper.CustomMessage("A new version of ERP is available. Please update to latest version.", "New Version Available", RadMessageIcon.Info, MessageBoxButtons.OK);

                        RadTaskDialogPage page = new RadTaskDialogPage()
                         {
                            Caption = "New Version Available",
                            Heading = "A new version of ERP is available." + System.Environment.NewLine + "Please update to latest version. ",
                            Text = "Application will restart after click on Continue. Restart the application",
                            Icon = RadTaskDialogIcon.ShieldBlueBar,
                            AllowCancel = false,
                            Footnote = new RadTaskDialogFootnote("Note: If update not running automatically" + System.Environment.NewLine + "Contact IT Support Department (Ext 383|384)."   ),
                            CommandAreaButtons = {
                             RadTaskDialogButton.Continue
                         // ,RadTaskDialogButton.No
                          }
                        };


                        RadTaskDialogButton result = RadTaskDialog.ShowDialog(page, RadTaskDialogStartupLocation.CenterScreen);
                        if (result == null || result == RadTaskDialogButton.No)
                        {
                            Application.Exit();
                        }
                        else
                        {
                            Application.Exit();
                        }
                        
                    }
                    #endregion
                }
                //else
                //{
                //    lblMessage.Text = "Login not register in software " + Environment.NewLine + "Contact to relevent department.";
                //}


            }
            //else
            //{
            //    ActivityLogs objAL = new ActivityLogs();
            //    ActivityLogsDB objALDB = new ActivityLogsDB();

            //    objAL.ActivityStart = Helper.ServerTime();
            //    objAL.UserID = Convert.ToInt16(0);
            //    objAL.MenuID = Convert.ToInt16(0);
            //    objAL.BranchID = Convert.ToByte(cmbBranch.SelectedValue);
            //    objAL.ActivityEnd = Helper.ServerTime();
            //    objAL.SQLQuery = "Active Directory";
            //    objAL.IsActive = true;
            //    objAL.TerminalName = Helper.Terminal;
            //    objAL.TerminalIP = Helper.TerminalIP;
            //    objAL.ReportName = "Login Screen";
            //    objAL.RPTName = txtADLogin.Text;
            //    objAL.StatusID = 0;
            //    objALDB.InsertActivityLogs(objAL);
            //    lblMessage.Text = "Password is incorrect Try Again";

            //}
            #region Alternate Login
            //////if (dtLogin.Rows.Count > 0)
            //////{
            //////    if (this.txtAdPassword.Text.Trim() != string.Empty)
            //////    {


            //////        m_objUser = MasterUserCreation.Authenticate(LoginId: this.txtADLogin.Text, Password: this.txtAdPassword.Text, ComputerName: string.Empty);

            //////    }

            //////    //'If the Employee Object is not instantiated, Employee is not authenticated
            //////    if (m_objUser == null)
            //////    {
            //////        // LoginCancel
            //////        MessageBox.Show("\nInvalid User Name or Password, \nPlease try again!");

            //////    }
            //////    else
            //////    {
            //////        frmMain.DomainName = m_objUser.LoginName;
            //////        frmMain.SateliteCenter = cmbBranch.Text;
            //////        frmMain.SateliteCenterID = cmbBranch.SelectedValue.ToString();
            //////        Security.Session.getObject(m_objUser);
            //////        this.Close();
            //////    }
            //////}
            #endregion
        }
        private void btnAdExit_Click(object sender, EventArgs e)
        {
            
            Application.ExitThread();
        }

        private void txtAdPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdLogin_Click(null, null);
            }
        }

        private void btnShow_MouseUp(object sender, MouseEventArgs e)
        {
            txtAdPassword.PasswordChar = Convert.ToChar("*");
            txtAdPassword.Focus();
        }

        private void btnShow_MouseDown(object sender, MouseEventArgs e)
        {
            txtAdPassword.PasswordChar = new char();// Convert.ToChar("");
            txtAdPassword.Focus();
        }

        private void pnlActiveD_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
