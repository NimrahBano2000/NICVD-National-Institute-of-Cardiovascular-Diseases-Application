 using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
//using Telerik.WinControls.Docking;
using Telerik.WinControls.UI;
using System.Threading;
using System.Data.SqlClient;
using System.Diagnostics;
using Security;
using Telerik.WinControls;
using System.IO;
using System.Net;
using Utilities;


namespace ERP
{
    public partial class frmMain : RadForm
    {
        DataTable dt_Menus = new DataTable();
        public static DataTable dtEmployee = new DataTable();
        public static bool IsLoaded;
        public static string DomainName;
        public static string SateliteCenter = "KARACHI";
        public static string SateliteCenterID;
        Size screenzSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
        private MasterUserCreation m_objUser;
        


        //DataTable dtComputer;
        //ComputerDB objComputerDB = new ComputerDB();
        public frmMain()
        {

            this.Hide();
            Thread splashthread = new Thread(new ThreadStart(SplashScreen.ShowSplashScreen));
            splashthread.IsBackground = true;
            splashthread.Start();
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Code here for Show the main form with Login screen
            // this.Show();
            try
            {
                this.ClientSize = screenzSize;
                Cursor.Current = Cursors.WaitCursor;
                //Thread.Sleep(3000);
                SplashScreen.CloseSplashScreen();
                this.Activate();

                InitializeApplication();
                // Code here for show the main form after login
                this.Show();
                string a = $"{lblHeading.Text} \n{System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(frmMain.SateliteCenter.ToLower())}";
                lblHeading.Text = a;
                Helper.ActiveFinancialYear();
               
            }
            catch (Exception)
            {

            }
           
        }


        private void radImageButtonElement3_Click(object sender, EventArgs e)
        {
            DialogResult dResult = MessageBox.Show("Checking for updated software. This will close all your unsaved applications \n\n Are you sure, you want to continue ?", "Confirmation closing applications", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (dResult == DialogResult.Yes)
            {

                Process ieProcess = Process.Start(@"\\filesrv02\SOFTWARE_UPDATES\NICVDNewERP\ERP.application");
                ieProcess.WaitForExit(6000);
                Application.Exit();
            }


        }
   
   //   \\filesrv02\SOFTWARE_UPDATES\NICVDNewERP\

      public void InitializeApplication()
        {
            try
            {
                frmLogin objFrmLogin = new frmLogin();
                objFrmLogin.ShowDialog();

                if(m_objUser == null)
                {

                    m_objUser = Session.getObject(null).MasterUserCreation;
                }
                else 
                {
                    m_objUser = Session.getObject(null).MasterUserCreation;
                }
               
                string fontName = "Segoe UI";
                float fontSize = 9f;
                //objComputerDB = new ComputerDB();
                //dtComputer = objComputerDB.GetAllComputer(null, Helper.Terminal, null, true, null, null, null, null, null);

                _ = this.Invoke(new MethodInvoker(delegate
                  {
                      //_dtMenus = MenuDB.GetMenusNew(m_objUser.EmployeeId, 0, m_objUser.BranchID)
                    _dtMenus = MenuDB.GetMenusNew(m_objUser.EmployeeId, 0, m_objUser.BranchID).DefaultView.ToTable(true, "MenuId", "ParentID", "Caption", "Assembly", "FormName", "orderNo"); 
                    //objSecManagerDB.SetMenuRights(_dtMenus);
                    dt_Menus = _dtMenus.Clone();
                      FillMenus();
                      DataTable dt_ = dt_Menus.Copy();
                      if (dt_.Rows.Count > 0) 
                      { 
                          dt_.DefaultView.RowFilter = "ParentID=0";
                          dt_.DefaultView.Sort = " Caption asc";
                          cbo_Application.DataSource = dt_;
                          cbo_Application.DisplayMember = "Caption";
                          cbo_Application.ValueMember = "MenuID";
                         // cbo_Application.SelectedIndex = 1;

                          cbo_Application.SelectedIndex = 0;
                      }
                      #region New Status Strip
                      if (this.radStatusStrip1.Items.Count > 0)
                          this.radStatusStrip1.Items.Clear();

                    #region _statusApplicationsCombox
                      RadDropDownListElement cmbAppSelector = new RadDropDownListElement();
                      cmbAppSelector.DisplayMember = "Caption";
                      cmbAppSelector.ValueMember = "MenuID";
                      cmbAppSelector.BindingContext = BindingContext;
                      cmbAppSelector.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler (_with1_MouseEnter);
                      cmbAppSelector.DataSource = dt_;
                      cmbAppSelector.AutoSize = false;
                      cmbAppSelector.Size = new Size(110,25);
                      cmbAppSelector.Name = "statusApplicationsCombox";
                      cmbAppSelector.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      cmbAppSelector.DropDownStyle = RadDropDownStyle.DropDownList;
                      radStatusStrip1.Items.Add(cmbAppSelector);
                      #endregion

                    #region setDefaultButton
                      this._btnSetDefult = new RadButtonElement();

                      this._btnSetDefult.Text = "Set Default";
                      this._btnSetDefult.Name = "_btnSetDefult";
                      _btnSetDefult.AutoSize = false;
                      _btnSetDefult.Size = new Size(80, 25);
                     
                      this._btnSetDefult.Click += new EventHandler(_btnSetDefult_Click);
                      radStatusStrip1.Items.Add(_btnSetDefult);
                      #endregion


                     // this.radLabelElement1.Image = ((System.Drawing.Image)(resources.GetObject("radLabelElement1.Image")));

                    #region publish
                      this.publishSpace = new RadLabelElement();
                      this.publishSpace.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      this.publishSpace.Name = "publishSpace";
                      this.publishSpace.Size = new Size(15, 17);
                      this.publishSpace.Font = new System.Drawing.Font(fontName, 9F, System.Drawing.FontStyle.Bold);
                      publishSpace.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Regular);
                      this.publishSpace.Text = "     ";

                      this.publishImage = new RadLabelElement();
                      this.publishImage.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      this.publishImage.Name = "publishImage";
                      this.publishImage.Image = Properties.Resources._1320136154_publish;
                      
                      this.publishImage.Size = new System.Drawing.Size(25, 17);
                      this.publishImage.Click += new EventHandler(this.radImageButtonElement3_Click);

                      this.publishlbl = new RadLabelElement();
                      this.publishlbl.ForeColor = Color.Black;// System.Drawing.SystemColors.ActiveCaptionText;
                    this.publishlbl.Name = "publishlbl";
                      this.publishlbl.Size = new Size(20, 17);
                      this.publishlbl.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      this.publishlbl.Text = "Version:";
                      this.publishlbl.Click += new EventHandler(this.radImageButtonElement3_Click);

                      this.publishName = new RadLabelElement();
                      this.publishName.ForeColor = Color.Black;// System.Drawing.SystemColors.ActiveCaptionText;
                    this.publishName.Name = "publishName";
                      this.publishName.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Regular);
                      this.publishName.AutoSize = true;
                      this.publishName.Click += new EventHandler(this.radImageButtonElement3_Click);
                    #endregion

                    #region Database
                    this.databaseSpace = new RadLabelElement();
                      this.databaseSpace.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      this.databaseSpace.Name = "databaseSpace";
                      this.databaseSpace.Size = new Size(15, 17);
                      this.databaseSpace.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Regular);
                      this.databaseSpace.Text = "     ";

                      ////this.databaseImage = new RadLabelElement();
                      ////this.databaseImage.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      ////this.databaseImage.Name = "databaseImage";
                      ////this.databaseImage.Image = Properties.Resources.Monitor_icon;
                      ////this.databaseImage.Size = new System.Drawing.Size(25, 17);

                      ////this.ComputerName = new RadLabelElement();
                      ////this.ComputerName.ForeColor = Color.Black;// System.Drawing.SystemColors.ActiveCaptionText;
                      ////this.ComputerName.Name = "ComputerName";
                      ////this.ComputerName.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      ////this.ComputerName.AutoSize = true;
                      ////this.ComputerName.Text = Dns.GetHostName();

                      ////this.ComputerIP = new RadLabelElement();
                      ////this.ComputerIP.ForeColor = Color.Black;// System.Drawing.SystemColors.ActiveCaptionText;
                      ////this.ComputerIP.Name = "IP Address";
                      ////this.ComputerIP.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      ////this.ComputerIP.AutoSize = true;
                      ////this.ComputerIP.Text = " IP Address: " + Helper.TerminalIP;
                      

                      this.databaselbl = new RadLabelElement();
                      this.databaselbl.ForeColor = Color.Black;// System.Drawing.SystemColors.ActiveCaptionText;
                      this.databaselbl.Name = "databaselbl";
                      this.databaselbl.Size = new Size(20, 17);
                      this.databaselbl.Font = new System.Drawing.Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                    //Empty Space
                      this.databaselbl.Text = "Release Date:";

                      this.databaseName = new RadLabelElement();
                      this.databaseName.ForeColor = Color.Black;//System.Drawing.SystemColors.ActiveCaptionText;
                      this.databaseName.Name = "databaseName";
                      this.databaseName.Font = new Font(fontName, fontSize, System.Drawing.FontStyle.Regular);
                      this.databaseName.AutoSize = true;
                      ////this.databaseName.Text = Connection.HMSConnection.ConnectionString.Split(";".ToCharArray())[0].Split("=".ToCharArray())[1];
                      this.databaseName.Text = "24/01/2024";
                    /////  this.databaseName.Visibility = ElementVisibility.Hidden;
                    //////this.databaseName.ForeColor = this.databaseName.Text.ToLower().Trim() == "HODB01" ||
                    //////    this.databaseName.Text.ToLower().Trim() == "NICVDSRV02" ? Color.Red : Color.Black;

                    //////lblLoginInStatus.Text = "You are Connected to " + (this.databaseName.Text.ToLower().Trim() == "NICVDSRV02" ||
                    //////    this.databaseName.Text.ToLower().Trim() == "HODB01" ? " LIVE SERVER" : "Testing Server").ToString();
                    /////lblLoginInStatus.Text = "You are Connected to " + (this.databaseName.Text.ToLower().Trim() == Connection.HMSConnection.ConnectionString.Split(";".ToCharArray())[0].Split("=".ToCharArray())[1].ToLower().Trim() ? " Testing Server " : " LIVE SERVER ").ToString();
                      string DataBaseName = Connection.HMSConnection.ConnectionString.Split(";".ToCharArray())[0].Split("=".ToCharArray())[1];
                     // lblLoginInStatus.Text = "You are Connected to " + (DataBaseName.ToUpper().Trim() == "HODBSERVER-02" ||
                     //     DataBaseName.ToUpper().Trim() == "SQLTEST01" ? " LIVE SERVER" : "Testing Server").ToString();
                      lblLoginInStatus.Text = "You are Connected to " + (DataBaseName.ToUpper().Trim() == "SQLTEST01" ? "TEST SERVER " : "LIVE SERVER ").ToString() + "from " + Dns.GetHostName() + " (" + Helper.TerminalIP.ToString() + ")";
                      lblLoginInStatus.ForeColor  =  (DataBaseName.ToUpper().Trim() == "SQLTEST01" ?  Color.Blue : Color.Red);

                      lblLogin.Text = "Login: " + $"{DomainName.ToUpper()} | {Helper.userDesignation.ToUpper()}";
                      lblLogin.ForeColor = (DataBaseName.ToUpper().Trim() == "SQLTEST01" ? Color.Blue : Color.Red);
                      #region seLogout
                      this._btnLogOut = new RadButtonElement();

                      this._btnLogOut.Text = "Logout";
                      this._btnLogOut.Name = "_btnLogout";
                     
                      _btnLogOut.AutoSize = false;
                      _btnLogOut.Size = new Size(80, 25);
                      
                      this._btnLogOut.Click += new EventHandler(_btnLogOut_Click);
                    #endregion

                    #region ChangePassword
                    this._btnChangePassword = new RadButtonElement();

                      this._btnChangePassword.Text = "Change Password";
                      this._btnChangePassword.Name = "_btnChangePassword";

                      //this._btnChangePassword.BackColor = Color.Gray;
                      //this._btnChangePassword.ForeColor = Color.White;
                      _btnChangePassword.AutoSize = false;
                      _btnChangePassword.Size = new Size(110, 25);
                      this._btnChangePassword.Click += new EventHandler(_btnChangePassword_Click);
                      
                    #endregion

                    #region Application Exit
                    this._btnExit = new RadButtonElement();

                      this._btnExit.Text = "Close Application";
                      this._btnExit.Name = "_btnExit";
                      _btnExit.AutoSize = false;
                      _btnExit.Size = new Size(110, 25);
                      this._btnExit.Click += new EventHandler(_btnExit_Click);
                    #endregion
                    #endregion

                    #region User
                      this.UserSpace = new RadLabelElement();
                      this.UserSpace.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      this.UserSpace.Name = "UserSpace";
                      this.UserSpace.Size = new Size(15, 17);
                      this.UserSpace.Font = new System.Drawing.Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      this.UserSpace.Text = "   ";

                      this.UserImage = new RadLabelElement();
                      this.UserImage.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
                      this.UserImage.Name = "UserImage";
                      this.UserImage.Image = Properties.Resources.personal;
                      this.UserImage.Size = new System.Drawing.Size(25, 17);

                      ////////this.Userlbl = new RadLabelElement();
                      ////////this.Userlbl.ForeColor = Color.Black; //System.Drawing.SystemColors.ActiveCaptionText;
                      ////////this.Userlbl.Name = "Userlbl";
                      ////////this.Userlbl.Size = new Size(20, 17);
                      ////////this.Userlbl.Font = new System.Drawing.Font(fontName, fontSize, System.Drawing.FontStyle.Bold);

                      ////////this.Userlbl.Text = "Login:";

                      ////////this.UserName = new RadLabelElement();
                      ////////this.UserName.ForeColor = Color.Black; //System.Drawing.SystemColors.ActiveCaptionText;
                      ////////this.UserName.Name = "UserName";
                      ////////this.UserName.Font = new System.Drawing.Font(fontName, fontSize, System.Drawing.FontStyle.Bold);
                      ////////this.UserName.AutoSize = true;
                      ////////this.UserName.Text = $"{DomainName.ToUpper()} | {Helper.userDesignation.ToUpper()}";
                      
                     
                      #endregion

                      publishName.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();

                      
                      CommandBarSeparator separator1 = new CommandBarSeparator();
                      CommandBarSeparator separator2 = new CommandBarSeparator();
                      CommandBarSeparator separator3 = new CommandBarSeparator();
                      CommandBarSeparator separator4 = new CommandBarSeparator();
                      CommandBarSeparator separator5 = new CommandBarSeparator();
                      CommandBarSeparator separator6 = new CommandBarSeparator();

                      this.radStatusStrip1.Items.AddRange(new RadLabelElement[] {
                                   this.publishSpace, this.publishImage,this.publishlbl,this.publishName });
                      radStatusStrip1.Items.Add(separator1);
                      ////radStatusStrip1.Items.Add(databaseImage);
                      ////radStatusStrip1.Items.Add(separator2);
                      ////radStatusStrip1.Items.Add(ComputerName);
                      ////radStatusStrip1.Items.Add(separator3);
                      ////radStatusStrip1.Items.Add(ComputerIP);
                      ////radStatusStrip1.Items.Add(separator4);
                      this.radStatusStrip1.Items.AddRange(new RadLabelElement[] { this.databaselbl,this.databaseName});
                      radStatusStrip1.Items.Add(separator5);
                      //////this.radStatusStrip1.Items.AddRange(new RadLabelElement[] {  this.UserSpace, this.UserImage, this.Userlbl, this.UserName });
                      //////radStatusStrip1.Items.Add(separator6);
                       // radStatusStrip1.Items.Add(_btnChangePassword);
                        radStatusStrip1.Items.Add(_btnLogOut);
                        radStatusStrip1.Items.Add(_btnExit);

                      #endregion
                      Cursor.Current = Cursors.WaitCursor;
                      LoadTopMenu();
                      SetApplicationName();
                      Cursor.Current = Cursors.Default;
                    ////////tsslUserName.Text = dtEmployee.Rows[0]["EmployeeName"].ToString();
                    ////////tssslPCName.Text = Utilities.Helper.Terminal;
                    ////////tsslPCIPAddress.Text = Utilities.Helper.TerminalIP;
                    ////////tsslLocationName.Text = dtEmployee.Rows[0]["Acronym"].ToString();
                    this.Show();
                  }));
                int DefaultApplicationID = MenuDB.GetDefaultApplicationID(m_objUser.EmployeeId);
                if (DefaultApplicationID != 0)
                {
                    cbo_Application.SelectedValue = DefaultApplicationID;
                }
                else
                {
                    if (cbo_Application.Items.Count > 0)
                        cbo_Application.SelectedIndex = 0;
                }

               
            }
            catch (NullReferenceException)
            {

            }
            catch(Exception ex)
            {

                Helper.ErrorMessage(ex);
            }
        }

          #region StatusStrip
        private RadLabelElement publishSpace;

        private RadLabelElement publishImage;
        private RadLabelElement publishlbl;
        private RadLabelElement publishName;

        private RadLabelElement databaseSpace;
        private RadLabelElement databaseImage;
        private RadLabelElement ComputerName;
        private RadLabelElement ComputerIP;
        private RadLabelElement databaselbl;
        private RadLabelElement databaseName;

        private RadLabelElement UserSpace;
        private RadLabelElement UserImage;
        private RadLabelElement Userlbl;
        private RadLabelElement UserName;




        //private System.Windows.Forms.ToolStripComboBox _statusApplicationsCombox;
        private RadButtonElement _btnSetDefult;

        private RadButtonElement _btnLogOut;

        private RadButtonElement _btnExit;

        private RadButtonElement _btnChangePassword;
        #endregion

        void _btnSetDefult_Click(object sender, EventArgs e)
        {
            Security.UserDB objUserDB = new Security.UserDB();
            objUserDB.UpdateUser_Aganist_application(m_objUser.EmployeeId,
                       Convert.ToInt32(cbo_Application.SelectedValue));
            MessageBox.Show("Update default application successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        void _btnLogOut_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Do you want to log out from the software", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                foreach (Form f in this.OwnedForms)
                {
                    f.Close();
                }

                Security.Session.EndSession();
                this.Hide();
                InitializeApplication();




                this.Focus();
            }
        }


        void _btnChangePassword_Click(object sender, EventArgs e)
        {


            //if (!HMS.frmChangePassword.IsLoaded)
            //{
            //    new HMS.frmChangePassword().ShowDialog();
            //}
        }

        void _btnExit_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        void _with1_MouseEnter(object sender, EventArgs e)
        {
            RadDropDownListElement cl = (RadDropDownListElement)sender;
            //dgvPurchaseDetail.DataSource = objReqMasterDB.GetallPurchaseDetailByItem(int.Parse(cl.SelectedValue.ToString()));
        }
        private void FormOpen(RadMenuItem ChildMenu)
        {
            if (ChildMenu.ToString().Equals("LOGOUT") || ChildMenu.ToString().Equals("Logout"))
            {

                if (MessageBox.Show("Do you want to log out from the software", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    foreach (Form f in this.OwnedForms)
                    {
                        f.Close();
                    }

                    Security.Session.EndSession();
                    this.Hide();
                    InitializeApplication();
                   




                    this.Focus();
                }
            }
            if (ChildMenu.ToString().Equals("EXIT") || ChildMenu.ToString().Equals("Exit"))
            {
                DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to exit ?", "Confirmation", MessageBoxButtons.YesNo);
                if (confirmSave == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            if (ChildMenu.Tag != null)
            {
                if (ChildMenu.Tag.ToString().Split('Φ').Length > 1)
                {
                    //Check dll 
                    try
                    {
                        if (ChildMenu.Tag.ToString().Split('Φ')[0].ToString().Trim() != string.Empty)
                        {
                            #region DLL
                            Assembly assem = Assembly.Load(ChildMenu.Tag.ToString().Split('Φ')[0]);
                            Type[] types = assem.GetTypes();

                            // Type t = assem.GetType(ChildMenu.Tag.ToString().Split('Φ')[0] + "." + ChildMenu.Tag.ToString().Split('Φ')[1]);

                            foreach (Type t in types)
                            {
                                if (t.Name == ChildMenu.Tag.ToString().Split('Φ')[1])
                                {
                                    try
                                    {
                                        object form = new object();
                                        try
                                        {
                                            form = Activator.CreateInstance(t, new object[] { int.Parse(ChildMenu.Tag.ToString().Split('Φ')[2]) });
                                        }
                                        catch (Exception )
                                        {
                                            form = Activator.CreateInstance(t, new object[] { int.Parse(ChildMenu.Tag.ToString().Split('Φ')[2]), ChildMenu.Text });
                                        }

                                        FieldInfo _field = t.GetField("isLoaded");
                                        FieldInfo _nfield = t.GetField("IsLoaded");
                                        PropertyInfo _property = t.GetProperty("isLoaded");
                                        PropertyInfo _nproperty = t.GetProperty("IsLoaded");

                                        Type[] _ty = new Type[1];
                                        _ty[0] = form.GetType();

                                        //Type getconstrutor = Type.GetType(t.Name);


                                        ConstructorInfo _constructor = t.GetConstructor(_ty);
                                        // ConstructorInfo _constructor = t.GetConstructor(Type.EmptyTypes);
                                        //object formname = _constructor.Invoke(new object[] { int.Parse(ChildMenu.Tag.ToString().Split('Φ')[2]) });

                                        // check field in object
                                        if (_field != null || _nfield != null)
                                        {
                                            if (_field != null && Convert.ToBoolean(_field.GetValue(null)) == false)
                                            {
                                                DisplayForm(form);
                                                break;
                                            }
                                            if (_nfield != null && Convert.ToBoolean(_nfield.GetValue(null)) == false)
                                            {
                                                DisplayForm(form);
                                                break;
                                            }
                                        }
                                        // check property in object
                                        if (_property != null || _nproperty != null)
                                        {
                                            if (_property != null && Convert.ToBoolean(_property.GetValue(null, null)) == false)
                                            {
                                                DisplayForm(form);
                                                break;
                                            }
                                            if (_nproperty != null && Convert.ToBoolean(_nproperty.GetValue(null, null)) == false)
                                            {
                                                DisplayForm(form);
                                                break;

                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        continue;
                                    }


                                }
                            }
                            #endregion
                        }
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                    
                }
            }
        }

        void ChildMenu_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                //RadMenuItem menu = (RadMenuItem)sender;
                // DoDragDrop(menu, DragDropEffects.Copy);
            }
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {

                RadMenuItem ChildMenu = (RadMenuItem)sender;
                FormOpen(ChildMenu);

            }

        }
        void ChildMenu_Click(object sender, EventArgs e)
        {
            RadMenuItem ChildMenu = (RadMenuItem)sender;
            FormOpen(ChildMenu);


        }
        void ChildMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                RadMenuItem ChildMenu = (RadMenuItem)sender;

                FormOpen(ChildMenu);
            }
        }
        void tree_menu_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                if (e.Node.Tag.ToString().Split('Φ').Length > 1)
                {
                    //Check dll 

                    if (e.Node.Tag.ToString().Split('Φ')[0].ToString().Trim() != string.Empty)
                    {
                        #region DLL
                        Assembly assem = Assembly.Load(e.Node.Tag.ToString().Split('Φ')[0]);
                        Type[] types = assem.GetTypes();

                        foreach (Type t in types)
                        {
                            if (t.Name == e.Node.Tag.ToString().Split('Φ')[1])
                            {
                                //object form = Activator.CreateInstance(t);
                                object form = new object();
                                try
                                {
                                    form = Activator.CreateInstance(t, new object[] { int.Parse(e.Node.Tag.ToString().Split('Φ')[2]) });
                                }
                                catch (Exception )
                                {
                                    form = Activator.CreateInstance(t, new object[] { int.Parse(e.Node.Tag.ToString().Split('Φ')[2]), e.Node.Text });
                                }

                                // object form = Activator.CreateInstance(t, new object[] { int.Parse(e.Node.Tag.ToString().Split('Φ')[2]) });

                                FieldInfo _field = t.GetField("isLoaded");
                                FieldInfo _nfield = t.GetField("IsLoaded");
                                PropertyInfo _property = t.GetProperty("isLoaded");
                                PropertyInfo _nproperty = t.GetProperty("IsLoaded");

                                Type[] _ty = new Type[1];

                                _ty[0] = form.GetType();
                                ConstructorInfo _constructor = t.GetConstructor(_ty);

                                // check field in object
                                if (_field != null || _nfield != null)
                                {
                                    if (_field != null && Convert.ToBoolean(_field.GetValue(null)) == false)
                                    {
                                        DisplayForm(form);
                                        break;
                                    }
                                    if (_nfield != null && Convert.ToBoolean(_nfield.GetValue(null)) == false)
                                    {
                                        DisplayForm(form);
                                        break;
                                    }
                                }
                                // check property in object
                                if (_property != null || _nproperty != null)
                                {
                                    if (_property != null && Convert.ToBoolean(_property.GetValue(null, null)) == false)
                                    {
                                        DisplayForm(form);
                                        break;
                                    }
                                    if (_nproperty != null && Convert.ToBoolean(_nproperty.GetValue(null, null)) == false)
                                    {
                                        DisplayForm(form);
                                        break;

                                    }
                                }


                            }
                        }
                        #endregion
                    }
                    else if (e.Node.Tag.ToString().Split('Φ')[2] == "Log Off")//Utilities.Helper.MenuText.CLEARING_AGENT)
                    {
                        if (System.Windows.Forms.MessageBox.Show("Do you want to Log Off from the System", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                        {
                            foreach (Form f in this.OwnedForms)
                            {
                                f.Close();
                            }
                            //Executor.Session.EndSession();
                            //Security.Session.EndSession();
                            //InitializeApplication();

                        }
                    }
                    else if (e.Node.Tag.ToString().Split('Φ')[2] == "Exit")//Utilities.Helper.MenuText.CLEARING_AGENT)
                    {
                        this.Close();
                    }


                }
            }
        }


        int shortcutid;
        string shortcutName = string.Empty;
        DataTable AllMenus = new DataTable();
        DataTable _dtMenus = new DataTable();
        void tree_menu_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeView tv = (TreeView)sender;
            if (tv.SelectedNode != null)
            {
                tv.SelectedNode = tv.GetNodeAt(e.X, e.Y);
                shortcutName = tv.GetNodeAt(e.X, e.Y).Text;
                shortcutid = Convert.ToInt32(tv.GetNodeAt(e.X, e.Y).Tag.ToString().Split('Φ')[2]);

            }

        }
        public static DataTable SortTable(DataTable dtSource, string SortExpression)
        {
            // SortExpression -- e.g 'description DESC' , 'MasterId ASC'
            DataView dView = new DataView(dtSource, " ", SortExpression, DataViewRowState.CurrentRows);
            if (dtSource.Rows.Count > 0)
                return dView.ToTable();
            else
                return dtSource;
        }

        private void LoadTopMenu()
        {


            DataView dw = dt_Menus.DefaultView; //MenuDB.GetMenusNew(34.ToString(), 34.ToString() != -1 ? Utilities.Helper.GetComputerID() : 18).DefaultView;
            dw.Sort = "MenuID asc";
            DataTable _dt = dw.ToTable(true, "MenuID", "ParentID", "Caption", "Assembly", "FormName", "OrderNo");

            //_dtMenus = MenuDB.GetAllMenusNew();

            //264DataTable dt_ = dt_Menus.Copy();

            if (radMenu1.Items.Count > 0)
                radMenu1.Items.Clear();


            if (cbo_Application.SelectedValue != null)
            { 
               
                _dt.DefaultView.RowFilter = "ParentID =" + cbo_Application.SelectedValue.ToString();
            }
            else
                _dt.DefaultView.RowFilter = "ParentID=0";

            _dt.DefaultView.Sort = "OrderNo asc";



            foreach (DataRow dr in _dt.DefaultView.ToTable().Rows)
            {

                RadMenuItem NewMenu = new RadMenuItem();
                NewMenu.Name = dr["MenuID"].ToString();
                NewMenu.Text = dr["Caption"].ToString() + "   ";

                //NewMenu.AutoSize = true;                   
                FillMenus(int.Parse(dr["MenuID"].ToString()), NewMenu);
                this.radMenu1.Items.Add(NewMenu);

            }
            //int menuewidth = 1600;
            //int menuitemwidth = 0;
            //foreach (ToolStripItem item_ in this.radMenu1.Items)
            //{
            //    menuitemwidth += item_.Width;
            //}
            //int lblWidth = 1600 - menuitemwidth - btnHide.Width;
            //ToolStripLabel lbl = new ToolStripLabel("lbl");
            //lbl.Width = lblWidth;
            ////lbl.Visible = false;
            //this.radMenu1.Items.Add(lbl);
            //ToolStripControlHost c = new ToolStripControlHost(btnHide);
            //this.radMenu1.Items.Add(c);




        }

        private void FillMenus(int ParentID, RadMenuItem ParentMenu, TreeNode ParentNode)
        {
            DataTable _dtChild = new DataTable();
            _dtChild = dt_Menus.Copy();
            foreach (DataRow dr in SortTable(_dtChild, "ParentID ASC,OrderNo ASC").Select("ParentID=" + ParentID))
            {
                RadMenuItem ChildMenu = new RadMenuItem();

                RadMenuSeparatorItem separter = new RadMenuSeparatorItem();
                if (dr["Caption"].ToString().Trim() != string.Empty)
                {
                    ChildMenu.AutoSize = true;
                    // ChildMenu.DefaultSize = new System.Drawing.Size(100, 250);
                    ChildMenu.Tag = dr["Assembly"].ToString() + "Φ" + dr["FormName"].ToString() + "Φ" + dr["MenuID"].ToString();
                    ChildMenu.Text = dr["Caption"].ToString();
                    TreeNode tn = new TreeNode(dr["Caption"].ToString().Trim());
                    tn.Tag = dr["Assembly"].ToString() + "Φ" + dr["FormName"].ToString() + "Φ" + dr["MenuID"].ToString();
                    tn.Name = dr["MenuID"].ToString();
                    if (dr["Assembly"].ToString() != string.Empty)
                    {

                        ChildMenu.Click += new EventHandler(ChildMenu_Click);
                        //ChildMenu. = Keys.Enter; //KeyDown += new KeyEventHandler(ChildMenu_KeyDown);
                        ChildMenu.MouseDown += new MouseEventHandler(ChildMenu_MouseDown);
                        ParentNode.Nodes.Add(tn);

                        //if (objSecManagerDB.CanViewMenus(34.ToString(), SystemInformation.ComputerName, int.Parse(dr["MenuID"].ToString())))
                        //{
                        ParentMenu.Items.Add(ChildMenu);
                        goto CALLRECURSIVE;
                        //}
                        //else
                        //{
                        //    goto CALLRECURSIVE;
                        //}


                    }

                    ParentMenu.Items.Add(ChildMenu);
                    ParentNode.Nodes.Add(tn);

                    CALLRECURSIVE:
                    FillMenus(Convert.ToInt32(dr["MenuID"]), ChildMenu, tn);
                }
                else
                {
                    ParentMenu.Items.Add(separter);
                }
            }
        }


        private void FillMenus(int ParentID, RadMenuItem ParentMenu)
        {
            DataTable _dtChild = new DataTable();
            _dtChild = dt_Menus.Copy();
            foreach (DataRow dr in SortTable(_dtChild, "ParentID ASC,OrderNo ASC").Select("ParentID=" + ParentID))
            {
                RadMenuItem ChildMenu = new RadMenuItem();

                RadMenuSeparatorItem separter = new RadMenuSeparatorItem();
                if (dr["Caption"].ToString().Trim() != string.Empty)
                {
                    ChildMenu.AutoSize = true;
                    // ChildMenu.DefaultSize = new System.Drawing.Size(100, 250);
                    ChildMenu.Tag = dr["Assembly"].ToString() + "Φ" + dr["FormName"].ToString() + "Φ" + dr["MenuID"].ToString();
                    ChildMenu.Text = dr["Caption"].ToString();
                    TreeNode tn = new TreeNode(dr["Caption"].ToString().Trim());
                    tn.Tag = dr["Assembly"].ToString() + "Φ" + dr["FormName"].ToString() + "Φ" + dr["MenuID"].ToString();
                    tn.Name = dr["MenuID"].ToString();
                    if (dr["Assembly"].ToString() != string.Empty)
                    {

                        ChildMenu.Click += new EventHandler(ChildMenu_Click);
                        //ChildMenu. = Keys.Enter; //KeyDown += new KeyEventHandler(ChildMenu_KeyDown);
                        ChildMenu.MouseDown += new MouseEventHandler(ChildMenu_MouseDown);


                        //if (objSecManagerDB.CanViewMenus(34.ToString(), SystemInformation.ComputerName, int.Parse(dr["MenuID"].ToString())))
                        //{
                        ParentMenu.Items.Add(ChildMenu);
                        goto CALLRECURSIVE;
                        //}
                        //else
                        //{
                        //    goto CALLRECURSIVE;
                        //}


                    }

                    ParentMenu.Items.Add(ChildMenu);


                    CALLRECURSIVE:
                    FillMenus(Convert.ToInt32(dr["MenuID"]), ChildMenu, tn);
                }
                else
                {
                    ParentMenu.Items.Add(separter);
                }
            }
        }

        private void SetApplicationName()
        {


            //DataTable dtApplicationName = TKC.MenuDB.GetApplicationName_Against_ID(ApplicationID);
            //if (dtApplicationName.Rows.Count > 0)
            //{
            //string applicationname = cbo_Application.Text;
            //new async(delegate
            //{


            /////////string mainFormHeading = applicationname + " - NICVD - HMS";

            //string mainFormHeading = " NICVD - HIS ";
            //this.Text = mainFormHeading;
           
            //transparentLabel1.Text = applicationname;
            //transparentLabel2.Text = applicationname;
            //CenterControlInParent(transparentLabel1);
            //CenterControlInParent(transparentLabel2);
            //transparentLabel2.Left -= 1;
            //transparentLabel2.Top += 1;
            //});
        }
        private void FillMenus()
        {
            try
            {

                foreach (DataRow dr in SortTable(_dtMenus, "ParentID ASC,OrderNo ASC").Rows)
                {
                    dt_Menus.ImportRow(dr);
                    FillTopMenus_Menus(int.Parse(dr["ParentID"].ToString()));

                }
            }
            catch (Exception Ex)
            {
                System.Windows.Forms.MessageBox.Show(Ex.ToString());
            }
        }

        private void FillTopMenus_Menus(int ParentID)
        {
            bool Isvalid = false;
            foreach (DataRow dr in SortTable(Security.MenuDB.GetAllMenusNew(m_objUser.BranchID), "ParentID ASC,OrderNo ASC").Select("MenuID=" + ParentID))
            {
                foreach (DataRow dr_ in SortTable(dt_Menus, "ParentID ASC,OrderNo ASC").Select("MenuID=" + ParentID))
                {
                    Isvalid = true;
                    break;
                }
                if (Isvalid == false)
                {
                    dt_Menus.ImportRow(dr);
                    FillTopMenus_Menus(int.Parse(dr["ParentID"].ToString()));

                }
            }
        }

        private void DisplayForm(object form)
        {
            try
            {

                Form _f = form as Form;
                _f.Owner = this;

                _f.Show();
                _f.BringToFront();
            }
            catch (Exception )
            {

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to exit ?", "Confirmation", MessageBoxButtons.YesNo);
            if (confirmSave == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to log out from the software", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                foreach (Form f in this.OwnedForms)
                {
                    f.Close();
                }

                Security.Session.EndSession();

                InitializeApplication();




                this.Focus();
            }
        }

        private void cbo_Application_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbo_Application.ValueMember != string.Empty)
            {
                Cursor.Current = Cursors.WaitCursor;
                
                LoadTopMenu();
                SetApplicationName();
                lblModuleName.Text = $"Currently logged in to {cbo_Application.Text} Module" ;
                Cursor.Current = Cursors.Default;
            }
        }


        //this.ClientSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
        //private void button2_Click(object sender, EventArgs e)
        //{
        //    frmUser objUser = new frmUser();
        //    objUser.Show();
        //}
    }
}
