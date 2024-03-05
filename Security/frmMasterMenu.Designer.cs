namespace Security
{
    partial class frmMasterMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.chkIsScreen = new Telerik.WinControls.UI.RadCheckBox();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.cmbModule = new Telerik.WinControls.UI.RadDropDownList();
            this.btnUpdate = new Telerik.WinControls.UI.RadButton();
            this.chkIsActive = new Telerik.WinControls.UI.RadCheckBox();
            this.txtMenuID = new Telerik.WinControls.UI.RadTextBox();
            this.txtCaption = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.txtOrderNo = new Telerik.WinControls.UI.RadTextBox();
            this.txtFormName = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.cmbParent = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.btnSearch = new Telerik.WinControls.UI.RadButton();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.dgvMenuC = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsScreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMenuID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCaption)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrderNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFormName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbParent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuC.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radLabel3
            // 
            this.radLabel3.BackColor = System.Drawing.Color.Transparent;
            this.radLabel3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel3.Location = new System.Drawing.Point(70, 49);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(49, 18);
            this.radLabel3.TabIndex = 204;
            this.radLabel3.Text = "Menu ID";
            this.radLabel3.ThemeName = "Breeze";
            // 
            // chkIsScreen
            // 
            this.chkIsScreen.Location = new System.Drawing.Point(377, 50);
            this.chkIsScreen.Name = "chkIsScreen";
            this.chkIsScreen.Size = new System.Drawing.Size(54, 18);
            this.chkIsScreen.TabIndex = 2;
            this.chkIsScreen.Text = "Screen";
            this.chkIsScreen.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkIsScreen_ToggleStateChanged);
            // 
            // radLabel1
            // 
            this.radLabel1.BackColor = System.Drawing.Color.Transparent;
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.Location = new System.Drawing.Point(70, 75);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(45, 18);
            this.radLabel1.TabIndex = 203;
            this.radLabel1.Text = "Module";
            this.radLabel1.ThemeName = "Breeze";
            // 
            // cmbModule
            // 
            this.cmbModule.BackColor = System.Drawing.Color.AliceBlue;
            this.cmbModule.DropDownAnimationEnabled = true;
            this.cmbModule.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbModule.Location = new System.Drawing.Point(135, 75);
            this.cmbModule.Name = "cmbModule";
            this.cmbModule.Size = new System.Drawing.Size(296, 20);
            this.cmbModule.TabIndex = 3;
            this.cmbModule.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbModule_SelectedIndexChanged);
            // 
            // btnUpdate
            // 
            this.btnUpdate.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdate.Location = new System.Drawing.Point(568, 185);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(46, 20);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.TabStop = false;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // chkIsActive
            // 
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Location = new System.Drawing.Point(337, 179);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(62, 18);
            this.chkIsActive.TabIndex = 7;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            // 
            // txtMenuID
            // 
            this.txtMenuID.Location = new System.Drawing.Point(135, 48);
            this.txtMenuID.MaxLength = 5;
            this.txtMenuID.Name = "txtMenuID";
            this.txtMenuID.ReadOnly = true;
            this.txtMenuID.Size = new System.Drawing.Size(110, 20);
            this.txtMenuID.TabIndex = 0;
            this.txtMenuID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCaption
            // 
            this.txtCaption.Location = new System.Drawing.Point(135, 151);
            this.txtCaption.MaxLength = 100;
            this.txtCaption.Name = "txtCaption";
            this.txtCaption.Size = new System.Drawing.Size(296, 20);
            this.txtCaption.TabIndex = 6;
            this.txtCaption.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCaption.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoleName_KeyDown);
            // 
            // radLabel2
            // 
            this.radLabel2.BackColor = System.Drawing.Color.Transparent;
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel2.Location = new System.Drawing.Point(70, 151);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(45, 18);
            this.radLabel2.TabIndex = 272;
            this.radLabel2.Text = "Caption";
            this.radLabel2.ThemeName = "Breeze";
            // 
            // txtOrderNo
            // 
            this.txtOrderNo.Location = new System.Drawing.Point(312, 48);
            this.txtOrderNo.MaxLength = 5;
            this.txtOrderNo.Name = "txtOrderNo";
            this.txtOrderNo.Size = new System.Drawing.Size(33, 20);
            this.txtOrderNo.TabIndex = 270;
            this.txtOrderNo.Text = "1";
            this.txtOrderNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFormName
            // 
            this.txtFormName.Location = new System.Drawing.Point(135, 125);
            this.txtFormName.MaxLength = 100;
            this.txtFormName.Name = "txtFormName";
            this.txtFormName.Size = new System.Drawing.Size(296, 20);
            this.txtFormName.TabIndex = 5;
            this.txtFormName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFormName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserName_KeyDown);
            // 
            // radLabel5
            // 
            this.radLabel5.BackColor = System.Drawing.Color.Transparent;
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(70, 126);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(65, 18);
            this.radLabel5.TabIndex = 202;
            this.radLabel5.Text = "Form Name";
            this.radLabel5.ThemeName = "Breeze";
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(0, 2);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(647, 27);
            this.pnlUCToolBar.TabIndex = 195;
            // 
            // cmbParent
            // 
            this.cmbParent.BackColor = System.Drawing.Color.AliceBlue;
            this.cmbParent.DropDownAnimationEnabled = true;
            this.cmbParent.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbParent.Location = new System.Drawing.Point(135, 100);
            this.cmbParent.Name = "cmbParent";
            this.cmbParent.Size = new System.Drawing.Size(296, 20);
            this.cmbParent.TabIndex = 4;
            // 
            // radLabel4
            // 
            this.radLabel4.BackColor = System.Drawing.Color.Transparent;
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel4.Location = new System.Drawing.Point(70, 102);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(38, 18);
            this.radLabel4.TabIndex = 204;
            this.radLabel4.Text = "Parent";
            this.radLabel4.ThemeName = "Breeze";
            // 
            // btnSearch
            // 
            this.btnSearch.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.Location = new System.Drawing.Point(516, 185);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(46, 20);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.TabStop = false;
            this.btnSearch.Text = "Search";
            this.btnSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // radLabel6
            // 
            this.radLabel6.BackColor = System.Drawing.Color.Transparent;
            this.radLabel6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel6.Location = new System.Drawing.Point(251, 50);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(53, 18);
            this.radLabel6.TabIndex = 1;
            this.radLabel6.Text = "Order No";
            this.radLabel6.ThemeName = "Breeze";
            // 
            // dgvMenuC
            // 
            this.dgvMenuC.Location = new System.Drawing.Point(2, 211);
            // 
            // 
            // 
            this.dgvMenuC.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvMenuC.Name = "dgvMenuC";
            this.dgvMenuC.Size = new System.Drawing.Size(645, 348);
            this.dgvMenuC.TabIndex = 282;
            // 
            // frmMasterMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(647, 554);
            this.Controls.Add(this.dgvMenuC);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.cmbParent);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.chkIsScreen);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.cmbModule);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.txtMenuID);
            this.Controls.Add(this.txtCaption);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.txtOrderNo);
            this.Controls.Add(this.txtFormName);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmMasterMenu";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Creation";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRoleAssignment_FormClosed);
            this.Load += new System.EventHandler(this.frmRoleAssignment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsScreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMenuID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCaption)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrderNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFormName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbParent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuC.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadTextBox txtOrderNo;
        private Telerik.WinControls.UI.RadTextBox txtFormName;
        private Telerik.WinControls.UI.RadTextBox txtCaption;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadTextBox txtMenuID;
        private Telerik.WinControls.UI.RadCheckBox chkIsActive;
        private Telerik.WinControls.UI.RadButton btnUpdate;
        private Telerik.WinControls.UI.RadDropDownList cmbModule;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadCheckBox chkIsScreen;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadDropDownList cmbParent;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadButton btnSearch;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadGridView dgvMenuC;
    }
}
