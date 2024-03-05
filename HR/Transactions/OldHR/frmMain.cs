using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Reflection;
//using Telerik.WinControls.Docking;
using System.Threading;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Timers;
using System.IO;
using Tulpep.NotificationWindow;
using Telerik.WinControls.UI;
using System.Net;

namespace HRMS
{
    public partial class frmMain : Telerik.WinControls.UI.RadForm
    {
        private bool IsLoaded = false;
        private bool isClosed = false;
        string messageList = "";
        List<int> PermanentEmployee = new List<int>();
        string releaseDate = "29 Jan - 2024";
        string releaseVersion = "1.0.0.101";
        DateTime LastPL_Date;

        private Dictionary<string, Int16> EmpListContract = new Dictionary<string, Int16>();
        private Dictionary<string, Int16> EmpListPMDC = new Dictionary<string, Int16>();
        private Dictionary<string, Int16> EmpListPNC = new Dictionary<string, Int16>();


        DataTable dt_Menus = new DataTable();
        public frmMain()
        {
            InitializeComponent();
            //_dtMenus = MenuDB.GetMenusNew(1455, 18);
            ////objSecManagerDB.SetMenuRights(_dtMenus);
            //dt_Menus = _dtMenus.Clone();
            //FillMenus();
        }


        public frmMain(object LoginID)
        {
            InitializeComponent();
           
            _dtMenus = MenuDB.GetMenusNew(Convert.ToInt32(LoginID), 18);
            //objSecManagerDB.SetMenuRights(_dtMenus);
            dt_Menus = _dtMenus.Clone();
            FillMenus();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblLoggedUser.Text = "User Login: " + Global.dtUserLoginInfo.Rows[0]["username"].ToString();
            Cursor.Current = Cursors.WaitCursor;
            LoadTopMenu();
            lblVersion.Text += releaseVersion + " - Updated on "+releaseDate;
            //DateTime dateForPLAdd = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 27);
            //CheckLastPLEntry();
            //if (LastPL_Date.Day >= 27 && LastPL_Date.Day <= DateTime.DaysInMonth(DateTime.Now.Year,DateTime.Now.Month) 
            //    && DateTime.Now.Day >=27 && DateTime.Now.Day<= DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month))
            //{
            //    AddPLonMonthEnd();
            //    foreach (int i in PermanentEmployee)
            //    {
            //        AddPLonAgainstEmployee(i, dateForPLAdd.Month, dateForPLAdd.Year);
            //    }
            //}

            // SetApplicationName();
            Cursor.Current = Cursors.Default;

            //To run the task 1 time if any contract employee contract is ending
            //CheckContractExpiry();
        }
        

        private void CheckContractExpiry()
        {
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                SqlDataReader reader = null;
                SqlCommand cmd = new SqlCommand("usp_GetContractTermEnd", conn);
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if ((Convert.ToInt16(reader["ContractEndsIn"])) > 0)
                    {
                        EmpListContract.Add(reader["EmployeeId"].ToString(), Convert.ToInt16(reader["ContractEndsIn"]));
                    }
                }

                reader.NextResult();
                while (reader.Read())
                {
                    if ((Convert.ToInt16(reader["PMDCExpiresIn"])) > 0)
                    {
                        EmpListPMDC.Add(reader["EmployeeId"].ToString(), Convert.ToInt16(reader["PMDCExpiresIn"]));
                    }
                }

                reader.NextResult();
                while (reader.Read())
                {
                    if ((Convert.ToInt16(reader["PNCExpiresIn"])) > 0)
                    {
                        EmpListPNC.Add(reader["EmployeeId"].ToString(), Convert.ToInt16(reader["PNCExpiresIn"]));
                    }
                }

                reader.Close();
                cmd.Dispose();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                conn.Close();
            }

            if ((EmpListContract.Count + EmpListPMDC.Count + EmpListPNC.Count) > 0)
            {
                PopupNotifier popup = new PopupNotifier()
                {
                    Size = new Size(400, 200),
                    TitleText = "           Expiring Contracts",
                    TitlePadding = new Padding(95, 7, 0, 0),
                    Delay = 15500, // milliseconds
                    AnimationInterval = 10,
                    AnimationDuration = 1000,

                    ShowCloseButton = true,
                    ShowOptionsButton = false,
                    ShowGrip = true,
                    Scroll = true,
                    GradientPower = 200,

                    ContentFont = new Font("Tahoma", 10),
                    TitleFont = new Font("Tahoma", 11),

                    ContentPadding = new Padding(60, 10, 0, 0),
                    ImagePadding = new Padding(0),

                    TitleColor = Color.White,
                    BorderColor = Color.SlateGray,
                    BodyColor = Color.SlateGray,

                    ContentColor = Color.Black,        // should be
                    ContentHoverColor = Color.Black,   // the same

                    HeaderColor = Color.LightBlue,
                    ButtonHoverColor = Color.CadetBlue
                };

                foreach (KeyValuePair<string, Int16> emp in EmpListContract)
                {
                    messageList += "Employee no: " + emp.Key + " contract will expire in " + emp.Value + " Days\n";
                }
                foreach (KeyValuePair<string, Int16> emp in EmpListPMDC)
                {
                    messageList += "Employee no: " + emp.Key + " PMDC expire in " + emp.Value + " Days\n";
                }
                foreach (KeyValuePair<string, Int16> emp in EmpListPNC)
                {
                    messageList += "Employee no: " + emp.Key + " PNC will expire in " + emp.Value + " Days\n";
                }
                popup.ContentText = messageList;

                popup.Click += new EventHandler(popup_ClickForm);
                popup.Popup();
            }
        }

        //public void CheckLastPLEntry()
        //{
        //    SqlConnection conn = Connection.FACEIDConnectionString;
        //    try
        //    {
                
        //        {
        //            conn.Open();
        //            SqlCommand cmd = new SqlCommand("select TOP 1 EntryOn from tblEmployeePLBalance  ORDER BY ID DESC", conn);
        //            LastPL_Date = Convert.ToDateTime(cmd.ExecuteScalar());
        //            cmd.Dispose();
        //        }
        //    }
        //    catch (Exception exception)
        //    {
                
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }
        //}
        //private void AddPLonMonthEnd()
        //{
        //    SqlConnection conn = Connection.FACEIDConnectionString;
        //    {
        //        DateTime dateForPLAdd = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 3);
        //        try
        //        {
        //            if (DateTime.Now >= dateForPLAdd)
        //            {
        //                conn.Open();
        //                SqlCommand cmd = new SqlCommand("select EmployeeID from Employee where statusid=5", conn);
        //                SqlDataReader reader = cmd.ExecuteReader();
        //                while (reader.Read())
        //                {
        //                    PermanentEmployee.Add(Convert.ToInt32(reader["EmployeeID"]));
        //                }
        //                reader.Close();
        //                cmd.Dispose();
        //            }

                 

        //        }
        //        catch (Exception exception)
        //        {
        //        }
        //        finally
        //        {
        //            conn.Close();
        //        }

        //    }

        //}
        //private void AddPLonAgainstEmployee(int empid, int month, int year)
        //{
        //    SqlConnection conn = Connection.FACEIDConnectionString;
        //    {
        //        try
        //        {
        //            conn.Open();
                    
        //            SqlCommand cmd = new SqlCommand("usp_SavePLagainstEmployee", conn);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@empid", empid);
        //            cmd.Parameters.AddWithValue("@month", month);
        //            cmd.Parameters.AddWithValue("@year", year);

        //            cmd.ExecuteNonQuery();
        //        }
        //        catch (Exception exception)
        //        {
        //            MessageBox.Show(exception.Message);
        //        }
        //        finally
        //        {
        //            conn.Close();
        //        }
        //    }
        //}

            public static List<string> CheckDataIfExists(RadGridView dt, string colname)
            {
            List<string> existingValues = new List<string>();
            foreach (GridViewRowInfo row in dt.Rows)
            {
                existingValues.Add(row.Cells[colname].Value.ToString());
            }

            
            return existingValues;
            
        }

        public static int CheckTransactionsBeforeDeletion(string deptOrDesignation, int id)
        {
            int value = 0;
            SqlConnection conn = Connection.FACEIDConnectionString;
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ups_CheckBeforeInactivating", conn);
                cmd.Parameters.AddWithValue("@deactive", deptOrDesignation);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.CommandType = CommandType.StoredProcedure;
                value = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                conn.Close();
            }
            return value;
        }


        private void popup_ClickForm(object sender, EventArgs args)
        {
            MessageBox.Show(messageList," List of Expiring Contracts",MessageBoxButtons.OK,MessageBoxIcon.Information);
            
        }

        private void FormOpen(ToolStripMenuItem ChildMenu)
        {

            if (ChildMenu.Tag != null)
            {
                if (ChildMenu.Tag.ToString().Split('Φ').Length > 1)
                {
                    //Check dll 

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
                                    catch (Exception ex)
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

                ToolStripMenuItem ChildMenu = (ToolStripMenuItem)sender;
                FormOpen(ChildMenu);

            }

        }
        void ChildMenu_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem ChildMenu = (ToolStripMenuItem)sender;
            FormOpen(ChildMenu);


        }
        void ChildMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ToolStripMenuItem ChildMenu = (ToolStripMenuItem)sender;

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
                                catch (Exception ex)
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

           
                _dt.DefaultView.RowFilter = "ParentID=0";

            _dt.DefaultView.Sort = "OrderNo asc";


            
            foreach (DataRow dr in _dt.DefaultView.ToTable().Rows)
            {

                ToolStripMenuItem NewMenu = new ToolStripMenuItem();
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

        private void FillMenus(int ParentID, ToolStripMenuItem ParentMenu, TreeNode ParentNode)
        {
            DataTable _dtChild = new DataTable();
            _dtChild = dt_Menus.Copy();
            foreach (DataRow dr in SortTable(_dtChild, "ParentID ASC,OrderNo ASC").Select("ParentID=" + ParentID))
            {
                ToolStripMenuItem ChildMenu = new ToolStripMenuItem();

                ToolStripSeparator separter = new ToolStripSeparator();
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
                            ParentMenu.DropDownItems.Add(ChildMenu);
                            goto CALLRECURSIVE;
                        //}
                        //else
                        //{
                        //    goto CALLRECURSIVE;
                        //}


                    }

                    ParentMenu.DropDownItems.Add(ChildMenu);
                    ParentNode.Nodes.Add(tn);

                CALLRECURSIVE:
                    FillMenus(Convert.ToInt32(dr["MenuID"]), ChildMenu, tn);
                }
                else
                {
                    ParentMenu.DropDownItems.Add(separter);
                }
            }
        }


        private void FillMenus(int ParentID, ToolStripMenuItem ParentMenu)
        {
            DataTable _dtChild = new DataTable();
            _dtChild = dt_Menus.Copy();
            foreach (DataRow dr in SortTable(_dtChild, "ParentID ASC,OrderNo ASC").Select("ParentID=" + ParentID))
            {
                ToolStripMenuItem ChildMenu = new ToolStripMenuItem();

                ToolStripSeparator separter = new ToolStripSeparator();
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
                        ParentMenu.DropDownItems.Add(ChildMenu);
                        goto CALLRECURSIVE;
                        //}
                        //else
                        //{
                        //    goto CALLRECURSIVE;
                        //}


                    }

                    ParentMenu.DropDownItems.Add(ChildMenu);
                   

                CALLRECURSIVE:
                    FillMenus(Convert.ToInt32(dr["MenuID"]), ChildMenu, tn);
                }
                else
                {
                    ParentMenu.DropDownItems.Add(separter);
                }
            }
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
            foreach (DataRow dr in SortTable(HRMS.MenuDB.GetAllMenusNew(), "ParentID ASC,OrderNo ASC").Select("MenuID=" + ParentID))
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

                if (_f.Name == "frmExitApplication")
                {
                    DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to exit NICVD Employee Leave Management",
                 "Confirmation", MessageBoxButtons.YesNo);
                    if (confirmSave == DialogResult.Yes)
                    {
                        Application.Exit();
                    }
                }
                else if (_f.Name == "frmLogin")
                {
                    DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to Log Out",
               "Confirmation", MessageBoxButtons.YesNo);
                    if (confirmSave == DialogResult.Yes)
                    {
                        if (Dns.GetHostName() != "PC-0388" || Dns.GetHostName() != "PC-3019")
                        {
                            frmLogin.InsertLoginLogoutAudit(true);
                        }
                            
                        _f.FormClosed += new FormClosedEventHandler(frmMain_FormClosed);
                        _f.Show();
                        IsLoaded = false;
                        this.Hide();
                    }
                    
                }
                else
                {
                   _f.Show();
                    _f.BringToFront();
                }
                
            }
            catch (Exception ex)
            {

            }

        }
        
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            
            if (isClosed)
            {
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult confirmSave = System.Windows.Forms.MessageBox.Show("Are you sure you want to exit NICVD Employee Leave Management",
                "Confirmation",MessageBoxButtons.YesNo);
            if (confirmSave == DialogResult.Yes)
            {
                Application.Exit();
            }
            
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Dns.GetHostName() != "PC-0388" || Dns.GetHostName() != "PC-3019")
            {
                frmLogin.InsertLoginLogoutAudit(true);
            }
        }



        //private void button2_Click(object sender, EventArgs e)
        //{
        //    frmUser objUser = new frmUser();
        //    objUser.Show();
        //}
    }
}
