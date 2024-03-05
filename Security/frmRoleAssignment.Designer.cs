namespace Security
{
    partial class frmRoleAssignment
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
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            this.txtRoleID = new Telerik.WinControls.UI.RadTextBox();
            this.txtRoleName = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.lblSearch = new Telerik.WinControls.UI.RadButton();
            this.txtUserID = new Telerik.WinControls.UI.RadTextBox();
            this.txtUserName = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.txtID = new Telerik.WinControls.UI.RadTextBox();
            this.chkIsActive = new Telerik.WinControls.UI.RadCheckBox();
            this.radButton2 = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radButton1
            // 
            this.radButton1.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.radButton1.Location = new System.Drawing.Point(437, 146);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new System.Drawing.Size(46, 20);
            this.radButton1.TabIndex = 275;
            this.radButton1.TabStop = false;
            this.radButton1.Text = "Search";
            this.radButton1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.radButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.radButton1.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // txtRoleID
            // 
            this.txtRoleID.Location = new System.Drawing.Point(439, 146);
            this.txtRoleID.MaxLength = 5;
            this.txtRoleID.Name = "txtRoleID";
            this.txtRoleID.Size = new System.Drawing.Size(33, 20);
            this.txtRoleID.TabIndex = 274;
            this.txtRoleID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtRoleName
            // 
            this.txtRoleName.Location = new System.Drawing.Point(133, 146);
            this.txtRoleName.MaxLength = 5;
            this.txtRoleName.Name = "txtRoleName";
            this.txtRoleName.Size = new System.Drawing.Size(296, 20);
            this.txtRoleName.TabIndex = 273;
            this.txtRoleName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtRoleName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRoleName_KeyDown);
            // 
            // radLabel2
            // 
            this.radLabel2.BackColor = System.Drawing.Color.Transparent;
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel2.Location = new System.Drawing.Point(98, 147);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(28, 18);
            this.radLabel2.TabIndex = 272;
            this.radLabel2.Text = "Role";
            this.radLabel2.ThemeName = "Breeze";
            // 
            // lblSearch
            // 
            this.lblSearch.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSearch.Location = new System.Drawing.Point(437, 120);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(46, 20);
            this.lblSearch.TabIndex = 271;
            this.lblSearch.TabStop = false;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.lblSearch.Click += new System.EventHandler(this.lblSearch_Click);
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(439, 120);
            this.txtUserID.MaxLength = 5;
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(33, 20);
            this.txtUserID.TabIndex = 270;
            this.txtUserID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(133, 120);
            this.txtUserName.MaxLength = 5;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(296, 20);
            this.txtUserName.TabIndex = 269;
            this.txtUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserName_KeyDown);
            // 
            // radLabel5
            // 
            this.radLabel5.BackColor = System.Drawing.Color.Transparent;
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(97, 121);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(29, 18);
            this.radLabel5.TabIndex = 202;
            this.radLabel5.Text = "User";
            this.radLabel5.ThemeName = "Breeze";
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(2, 2);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(547, 27);
            this.pnlUCToolBar.TabIndex = 195;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(134, 95);
            this.txtID.MaxLength = 5;
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(110, 20);
            this.txtID.TabIndex = 276;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtID_KeyDown);
            this.txtID.Validated += new System.EventHandler(this.txtID_Validated);
            // 
            // chkIsActive
            // 
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Location = new System.Drawing.Point(135, 174);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(62, 18);
            this.chkIsActive.TabIndex = 277;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            // 
            // radButton2
            // 
            this.radButton2.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.radButton2.Location = new System.Drawing.Point(250, 95);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new System.Drawing.Size(46, 20);
            this.radButton2.TabIndex = 272;
            this.radButton2.TabStop = false;
            this.radButton2.Text = "Search";
            this.radButton2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.radButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.radButton2.Click += new System.EventHandler(this.radButton2_Click);
            // 
            // frmRoleAssignment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(549, 215);
            this.Controls.Add(this.radButton2);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.radButton1);
            this.Controls.Add(this.txtRoleID);
            this.Controls.Add(this.txtRoleName);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.txtUserID);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmRoleAssignment";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Role Assignment";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRoleAssignment_FormClosed);
            this.Load += new System.EventHandler(this.frmRoleAssignment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadTextBox txtUserID;
        private Telerik.WinControls.UI.RadTextBox txtUserName;
        private Telerik.WinControls.UI.RadButton lblSearch;
        private Telerik.WinControls.UI.RadButton radButton1;
        private Telerik.WinControls.UI.RadTextBox txtRoleID;
        private Telerik.WinControls.UI.RadTextBox txtRoleName;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadTextBox txtID;
        private Telerik.WinControls.UI.RadCheckBox chkIsActive;
        private Telerik.WinControls.UI.RadButton radButton2;
    }
}
