using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.Themes;
using Telerik.WinControls.UI;
using System.Drawing;
namespace Security
{
    public class FormExtention : RadForm
    {

        #region Class Variable

        public int _computerID = 0;
        public int _departmentID = 0;
        public ucTransactionToolBar ucToolBar2;

        public bool bUpdateMode = false;
        public static bool IsLoaded = false;
        public int LoginComputerDeparmentID = 0;
        public int LoginUserDeparmentID = 0;
        
        public int MenuID = -1000;//IDRMenuID 

        #endregion

        #region Form Event and Methods

        private void IntializeFormDefaultSetting()
        {
            this.KeyPreview = false;
            this.MaximizeBox = false;
            //this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            //this.ShowInTaskbar = false;
            ////this.MaximumSize = this.MinimumSize = this.Size;
            //this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        public virtual void Frm_OnLoad()
        {


            //ComputerDB objComputerDB = new ComputerDB();
            //EmployeeDB objEmployeeDB = new EmployeeDB();
            //DataTable dtComputer = objComputerDB.GetAllComputer(computerName: SystemInformation.ComputerName,isActive:  true);

            //if (dtComputer.Rows.Count > 0)
            //{
            //    _computerID = int.Parse(dtComputer.Rows[0]["ComputerID"].ToString());
            //    _departmentID = objEmployeeDB.GetDepartmentID(GetUser().LoginId); 
            //    LoginComputerDeparmentID = objEmployeeDB.GetDepartmentID(GetUser().LoginId); 
            //    // code for TFS Comment
            //}
            //else
            //{
            //    _computerID = 0;
            //    MessageBox.Show("You are not Authorize", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    this.Close();
            //}
        
            //////////////
            MasterUserCreation m_objUser = GetUser();
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
            if (objSecManagerDB.CanViewRights(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
            {
                BindCombos();
                //ClearControls();
            }
            else
            {
               // MessageBox.Show("You are not Authorize", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
           
        }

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

            else if (e.KeyCode == Keys.W && e.Modifiers == Keys.Alt)
            {           
                this.btnSaveClose_Click(null, null);
            }
            else if (e.KeyCode == Keys.S && e.Modifiers == Keys.Alt)
            {
                this.btnSave_Click(null, null);
            }
            else if (e.KeyCode == Keys.X && e.Modifiers == Keys.Alt)
            {
                this.btnClose_Click(null, null);
            }
            else if (e.KeyCode == Keys.D && e.Modifiers == Keys.Alt)
            {
                 this.btnDelete_Click(null, null);
                 this.btnClear_Click(null, null);
            }
            else if (e.KeyCode == Keys.P && e.Modifiers == Keys.Alt)
            {
                this.btnPrint_Click(null, null);
            }

            else if (e.KeyCode == Keys.P && e.Modifiers == Keys.Alt)
            {
                this.btnRePrint_Click(null, null);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.btnClear_Click(null, null);
                //Form_Inital_Position();//pasted these line in "btnClear_Click"
                //this.Frm_OnLoad();
            }
            else if (e.KeyCode == Keys.Z && e.Modifiers == Keys.Alt)
            {
                this.btnContinue_Click(null, null);
            }
            else if (e.KeyCode == Keys.N && e.Modifiers == Keys.Alt)
            {
                this.btnSavenContinue_Click(null, null);

            }
        }

        public virtual void Form_Inital_Position()
        {

        }

        #endregion

        #region UCToolBar Events and Methods

        


        public virtual void btnSaveClose_Click(object sender, EventArgs e)
        {
            MasterUserCreation m_objUser = GetUser();
            //if (Save(m_objUser))
            //    this.Close();
            Save(m_objUser);
        }

        public virtual void btnSavenContinue_Click(object sender, EventArgs e)
        {
            MasterUserCreation m_objUser = GetUser();
            if (Save(m_objUser))
            {
                if (Continue())
                    this.Close();
            }
        }

        public virtual void btnSave_Click(object sender, EventArgs e)
        {
            // Comment Code to Avoid By Default Update Mode in Save Button
            bUpdateMode = true;
            MasterUserCreation m_objUser = GetUser();
            Save(m_objUser);
            //if (Save(m_objUser))
               // ClearControls(); Comment By IRafn - As already Clearing.in SAVe so dont need.
        }

        public virtual void btnDelete_Click(object sender, EventArgs e)
        {
            MasterUserCreation m_objUser = GetUser();
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB(); 
            if (objSecManagerDB.CanDelete(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID,m_objUser.BranchID))
            {
                if (bUpdateMode)
                {                    
                    if (DeleteRecord())
                        ClearControls();                    
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_NoRecordFoundOrBelong, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else
            {
                //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public virtual void btnClear_Click(object sender, EventArgs e)
        {
            this.Controls[0].Focus();
              ClearControls(); 
            //By IRfan as frm_OnLoad also calling ClearControl(). so no need over here. 
            
            Form_Inital_Position();
            //Comment to Avoid Clear Combos on Invoice Screens on 19102022
            //this.Frm_OnLoad();
        }

        public virtual void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public virtual void btnPrint_Click(object sender, EventArgs e)
        {
            MasterUserCreation m_objUser = GetUser();
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
            if (MenuID == -1000)
                throw new Exception("You Not Initalize the Menu ID on Form Load Do this");

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                    if (UpdateRecord())
                    {
                        PrintRecord();
                        btnClear_Click(null, null); //ClearControls();
                        return ;
                    }
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID,m_objUser.BranchID))
                {
                    if (Save_Document())
                    {
                        PrintRecord();
                        btnClear_Click(null, null); //ClearControls();
                        return ;
                    }
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public virtual void btnRePrint_Click(object sender, EventArgs e)
        {
            MasterUserCreation m_objUser = GetUser();
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
            if (MenuID == -1000)
                throw new Exception("You Not Initalize the Menu ID on Form Load Do this");

          
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                    
                        RePrintRecord();
                        btnClear_Click(null, null); //ClearControls();
                        return;
                    
                }
             
            
            else
            {
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                   
                        RePrintRecord();
                        btnClear_Click(null, null); //ClearControls();
                        return;
                   
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public virtual void btnContinue_Click(object sender, EventArgs e)
        {
            if(Continue())
            this.Close();
        }

        

        #endregion

        #region Events

        public void KeyPressDigit(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        public void KeyPressDecimal(object sender, KeyPressEventArgs e)
        {
            if (sender is TextBox)
            {
                //		If we already have a decimal point in the string,
                //		only accept control keys or digits
                if (((TextBox)sender).Text.Contains("."))
                {
                    if (!char.IsControl(e.KeyChar) &&
                        !char.IsDigit(e.KeyChar))
                        e.Handled = true;
                }
                //		If we don't already have a decimal point,
                //		accept control keys, digits, OR a decimal point
                else
                    if (!char.IsControl(e.KeyChar) &&
                        !char.IsDigit(e.KeyChar) &&
                        !char.Equals(e.KeyChar, '.') &&
                        !char.Equals(e.KeyChar, '-'))
                        e.Handled = true;
            }

            if (sender is Telerik.WinControls.UI.RadTextBox)
            {
                //		If we already have a decimal point in the string,
                //		only accept control keys or digits
                if (((Telerik.WinControls.UI.RadTextBox)sender).Text.Contains("."))
                {
                    if (!char.IsControl(e.KeyChar) &&
                        !char.IsDigit(e.KeyChar))
                        e.Handled = true;
                }
                //		If we don't already have a decimal point,
                //		accept control keys, digits, OR a decimal point
                else
                    if (!char.IsControl(e.KeyChar) &&
                        !char.IsDigit(e.KeyChar) &&
                        !char.Equals(e.KeyChar, '.') &&
                        !char.Equals(e.KeyChar, '-'))
                        e.Handled = true;
            }
        }

        public void KeyPressDigit(object sender, KeyEventArgs e)
        {
            if (!char.IsDigit(Convert.ToChar(e.KeyCode)) && !char.IsControl(Convert.ToChar(e.KeyCode)))
                e.Handled = true;
        }

        #endregion

        #region Method

        public virtual void PrintRecord()
        {
            //Work like abstract
            //MessageBox.Show("Print Button");
            ucToolBar2.btnPrint.Enabled = false;
        }

        public virtual void RePrintRecord()
        {
            //Work like abstract
            //MessageBox.Show("Print Button");
            ucToolBar2.btnRePrint.Enabled = false;
        }
        

        public virtual MasterUserCreation GetUser()
        {
            throw new Exception("The method or operation is not implemented.");

        }

        public virtual SecurityManagerDB GetSecurityManagerDB()
        {
            throw new Exception("The method or operation is not implemented.");

        }

        public virtual bool Save(MasterUserCreation user)
        {
            //using (TransactionScope txScope = new TransactionScope())
            //{
            MasterUserCreation m_objUser = GetUser();
            SecurityManagerDB objSecManagerDB = GetSecurityManagerDB();
            if (MenuID == -1000)
                throw new Exception("You Not Initalize the Menu ID on Form Load Do this");

            if (bUpdateMode)
            {
                if (objSecManagerDB.CanUpdate(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                    if (UpdateRecord())
                    {
                        //ClearControls();
                        /////btnClear_Click(null, null);
                        //txScope.Complete();
                        return true;
                    }
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                if (objSecManagerDB.CanInsert(m_objUser.EmployeeId, SystemInformation.ComputerName, MenuID, m_objUser.BranchID))
                {
                    if (Save_Document())
                    {
                        //ClearControls();
                        //btnClear_Click(null, null);
                        //txScope.Complete();
                        return true;
                    }
                }
                else
                {
                    //MessageBox.Show(DISUtility.M1_UnAuthoruzed, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            //txScope.Complete();
            return false;

            //}
        }

        public virtual bool Save_Document()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual void ClearControls()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual bool UpdateRecord()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual bool DeleteRecord()
        {
            throw new Exception("The method or operation is not implemented.");
        }


        public void InitializeFromExtention(int menuID, Panel gb)
        {
            // 
            // ucToolBar2
            // 
            
            this.ucToolBar2 = new ucTransactionToolBar();

            this.ucToolBar2.Location = new System.Drawing.Point(-4, -1);
            this.ucToolBar2.Name = "ucToolBar2";
            this.ucToolBar2.Size = new System.Drawing.Size(862, 25);
            this.ucToolBar2.TabIndex = 153;
            
            this.Dock = DockStyle.Top;
            //gb.Dock = DockStyle.Top;
            this.ucToolBar2.Dock = DockStyle.Top; 

            ucToolBar2.btnSavenClose.Click += new EventHandler(btnSaveClose_Click);
            ucToolBar2.btnSave.Click += new EventHandler(btnSave_Click);
            ucToolBar2.btnDelete.Click += new EventHandler(btnDelete_Click);
            ucToolBar2.btnClear.Click += new EventHandler(btnClear_Click);
            ucToolBar2.btnClose.Click += new EventHandler(btnClose_Click);
            ucToolBar2.btnPrint.Click += new EventHandler(btnPrint_Click);
            ucToolBar2.btnRePrint.Click += new EventHandler(btnRePrint_Click);
            ucToolBar2.btnSavenContinue.Click += new EventHandler(btnSavenContinue_Click);
            ucToolBar2.btnContinue.Click += new EventHandler(btnContinue_Click);
            ThemeResolutionService.ApplicationThemeName = "Office2019Gray";
            MenuID = menuID;
            gb.Controls.Add(this.ucToolBar2);
            IntializeFormDefaultSetting();
        }

        public virtual bool Continue()
        {
            //throw new Exception("The method or operation is not implemented.");
            return true;
        }

        protected void MakeItDisable(object sender, EventArgs e)
        {
            this.SelectNextControl(this.ActiveControl, true, true, true, true);
        }
        
        #endregion

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // FormExtention
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "FormExtention";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }
        
    }
}
