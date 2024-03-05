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
namespace HRMS
{
    public partial class frmMainBackup : Form
    {
        DataTable dt_Menus = new DataTable();
        public frmMainBackup()
        {
            InitializeComponent();
            _dtMenus = MenuDB.GetMenusNew(1455, 18);
            //objSecManagerDB.SetMenuRights(_dtMenus);
            dt_Menus = _dtMenus.Clone();
            FillMenus();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            LoadTopMenu();
           // SetApplicationName();
            Cursor.Current = Cursors.Default;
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

           
                _dt.DefaultView.RowFilter = "ParentID=150";

            _dt.DefaultView.Sort = "OrderNo asc";


            #region TreeView
            if (pnlMenus.Controls.Count > 0)
                pnlMenus.Controls.Clear();
            TreeView tree_menu = new TreeView();

            tree_menu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            tree_menu.Dock = DockStyle.Fill;
            tree_menu.Scrollable = true;
            tree_menu.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(tree_menu_NodeMouseDoubleClick);
            tree_menu.ContextMenuStrip = Menu_ShortCut;
            tree_menu.NodeMouseClick += new TreeNodeMouseClickEventHandler(tree_menu_NodeMouseClick);
            TreeNode trnode = new TreeNode();

            #endregion
            foreach (DataRow dr in _dt.DefaultView.ToTable().Rows)
            {

                ToolStripMenuItem NewMenu = new ToolStripMenuItem();
                NewMenu.Name = dr["MenuID"].ToString();
                NewMenu.Text = dr["Caption"].ToString() + "   ";
                trnode = new TreeNode();
                trnode.Text = dr["Caption"].ToString();
                trnode.Name = dr["MenuID"].ToString();
                //NewMenu.AutoSize = true;                   
                FillMenus(int.Parse(dr["MenuID"].ToString()), NewMenu, trnode);
                this.radMenu1.Items.Add(NewMenu);
                tree_menu.Nodes.Add(trnode);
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
            pnlMenus.Controls.Add(tree_menu);
            tree_menu.CollapseAll();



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


        private void FillMenus()
        {

            foreach (DataRow dr in SortTable(_dtMenus, "ParentID ASC,OrderNo ASC").Rows)
            {
                dt_Menus.ImportRow(dr);
                FillTopMenus_Menus(int.Parse(dr["ParentID"].ToString()));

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
                _f.Show();
                _f.BringToFront();
            }
            catch (Exception ex)
            {

            }

        }
    }
}
