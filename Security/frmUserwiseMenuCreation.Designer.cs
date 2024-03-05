namespace Security
{
    partial class frmUserwiseMenuCreation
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
            this.lblSearch = new Telerik.WinControls.UI.RadButton();
            this.txtUserID = new Telerik.WinControls.UI.RadTextBox();
            this.txtUserName = new Telerik.WinControls.UI.RadTextBox();
            this.chkExport = new Telerik.WinControls.UI.RadCheckBox();
            this.chkPreview = new Telerik.WinControls.UI.RadCheckBox();
            this.chkPrint = new Telerik.WinControls.UI.RadCheckBox();
            this.chkDelete = new Telerik.WinControls.UI.RadCheckBox();
            this.chkUpdate = new Telerik.WinControls.UI.RadCheckBox();
            this.chkInsert = new Telerik.WinControls.UI.RadCheckBox();
            this.chkView = new Telerik.WinControls.UI.RadCheckBox();
            this.chkSelect = new Telerik.WinControls.UI.RadCheckBox();
            this.radSeparator3 = new Telerik.WinControls.UI.RadSeparator();
            this.radSeparator4 = new Telerik.WinControls.UI.RadSeparator();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.cmbModule = new Telerik.WinControls.UI.RadDropDownList();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.radSeparator2 = new Telerik.WinControls.UI.RadSeparator();
            this.dgvMenu = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.lblSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkExport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkInsert)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator3)).BeginInit();
            this.radSeparator3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            this.radSeparator1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSearch
            // 
            this.lblSearch.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSearch.Location = new System.Drawing.Point(733, 59);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(50, 20);
            this.lblSearch.TabIndex = 271;
            this.lblSearch.TabStop = false;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.lblSearch.Click += new System.EventHandler(this.lblSearch_Click);
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(737, 59);
            this.txtUserID.MaxLength = 5;
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(43, 20);
            this.txtUserID.TabIndex = 270;
            this.txtUserID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(431, 59);
            this.txtUserName.MaxLength = 5;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(296, 20);
            this.txtUserName.TabIndex = 269;
            this.txtUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtUserName_KeyDown);
            // 
            // chkExport
            // 
            this.chkExport.Location = new System.Drawing.Point(1037, 125);
            this.chkExport.Name = "chkExport";
            this.chkExport.Size = new System.Drawing.Size(52, 18);
            this.chkExport.TabIndex = 265;
            this.chkExport.Text = "Export";
            this.chkExport.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkExport_ToggleStateChanged);
            // 
            // chkPreview
            // 
            this.chkPreview.Location = new System.Drawing.Point(970, 125);
            this.chkPreview.Name = "chkPreview";
            this.chkPreview.Size = new System.Drawing.Size(59, 18);
            this.chkPreview.TabIndex = 264;
            this.chkPreview.Text = "Preview";
            this.chkPreview.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkPreview_ToggleStateChanged);
            // 
            // chkPrint
            // 
            this.chkPrint.Location = new System.Drawing.Point(926, 125);
            this.chkPrint.Name = "chkPrint";
            this.chkPrint.Size = new System.Drawing.Size(43, 18);
            this.chkPrint.TabIndex = 263;
            this.chkPrint.Text = "Print";
            this.chkPrint.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkPrint_ToggleStateChanged);
            // 
            // chkDelete
            // 
            this.chkDelete.Location = new System.Drawing.Point(871, 125);
            this.chkDelete.Name = "chkDelete";
            this.chkDelete.Size = new System.Drawing.Size(52, 18);
            this.chkDelete.TabIndex = 262;
            this.chkDelete.Text = "Delete";
            this.chkDelete.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkDelete_ToggleStateChanged);
            // 
            // chkUpdate
            // 
            this.chkUpdate.Location = new System.Drawing.Point(816, 125);
            this.chkUpdate.Name = "chkUpdate";
            this.chkUpdate.Size = new System.Drawing.Size(57, 18);
            this.chkUpdate.TabIndex = 261;
            this.chkUpdate.Text = "Update";
            this.chkUpdate.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkUpdate_ToggleStateChanged);
            // 
            // chkInsert
            // 
            this.chkInsert.Location = new System.Drawing.Point(770, 125);
            this.chkInsert.Name = "chkInsert";
            this.chkInsert.Size = new System.Drawing.Size(48, 18);
            this.chkInsert.TabIndex = 260;
            this.chkInsert.Text = "Insert";
            this.chkInsert.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkInsert_ToggleStateChanged);
            // 
            // chkView
            // 
            this.chkView.Location = new System.Drawing.Point(719, 125);
            this.chkView.Name = "chkView";
            this.chkView.Size = new System.Drawing.Size(44, 18);
            this.chkView.TabIndex = 258;
            this.chkView.Text = "View";
            this.chkView.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkView_ToggleStateChanged);
            // 
            // chkSelect
            // 
            this.chkSelect.Location = new System.Drawing.Point(19, 125);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.Size = new System.Drawing.Size(66, 18);
            this.chkSelect.TabIndex = 256;
            this.chkSelect.Text = "Select All";
            this.chkSelect.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkSelect_ToggleStateChanged);
            // 
            // radSeparator3
            // 
            this.radSeparator3.Controls.Add(this.radSeparator4);
            this.radSeparator3.Location = new System.Drawing.Point(16, 117);
            this.radSeparator3.Name = "radSeparator3";
            this.radSeparator3.Size = new System.Drawing.Size(1095, 10);
            this.radSeparator3.TabIndex = 196;
            // 
            // radSeparator4
            // 
            this.radSeparator4.Location = new System.Drawing.Point(0, -17);
            this.radSeparator4.Name = "radSeparator4";
            this.radSeparator4.Size = new System.Drawing.Size(935, 10);
            this.radSeparator4.TabIndex = 195;
            // 
            // radLabel1
            // 
            this.radLabel1.BackColor = System.Drawing.Color.Transparent;
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.Location = new System.Drawing.Point(358, 85);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(45, 18);
            this.radLabel1.TabIndex = 1;
            this.radLabel1.Text = "Module";
            this.radLabel1.ThemeName = "Breeze";
            // 
            // radLabel5
            // 
            this.radLabel5.BackColor = System.Drawing.Color.Transparent;
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(359, 59);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(29, 18);
            this.radLabel5.TabIndex = 202;
            this.radLabel5.Text = "User";
            this.radLabel5.ThemeName = "Breeze";
            // 
            // cmbModule
            // 
            this.cmbModule.BackColor = System.Drawing.Color.AliceBlue;
            this.cmbModule.DropDownAnimationEnabled = true;
            this.cmbModule.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbModule.Location = new System.Drawing.Point(431, 85);
            this.cmbModule.Name = "cmbModule";
            this.cmbModule.Size = new System.Drawing.Size(296, 20);
            this.cmbModule.TabIndex = 200;
            this.cmbModule.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbModule_SelectedIndexChanged);
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(1, 2);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(1113, 27);
            this.pnlUCToolBar.TabIndex = 195;
            // 
            // radSeparator1
            // 
            this.radSeparator1.Controls.Add(this.radSeparator2);
            this.radSeparator1.Location = new System.Drawing.Point(16, 141);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(1095, 10);
            this.radSeparator1.TabIndex = 194;
            // 
            // radSeparator2
            // 
            this.radSeparator2.Location = new System.Drawing.Point(0, -17);
            this.radSeparator2.Name = "radSeparator2";
            this.radSeparator2.Size = new System.Drawing.Size(935, 10);
            this.radSeparator2.TabIndex = 195;
            // 
            // dgvMenu
            // 
            this.dgvMenu.Location = new System.Drawing.Point(19, 149);
            // 
            // 
            // 
            this.dgvMenu.MasterTemplate.AutoGenerateColumns = false;
            this.dgvMenu.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.Size = new System.Drawing.Size(1092, 423);
            this.dgvMenu.TabIndex = 0;
            // 
            // frmUserwiseMenuCreation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(1114, 556);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtUserID);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.chkExport);
            this.Controls.Add(this.chkPreview);
            this.Controls.Add(this.chkPrint);
            this.Controls.Add(this.chkDelete);
            this.Controls.Add(this.chkUpdate);
            this.Controls.Add(this.chkInsert);
            this.Controls.Add(this.chkView);
            this.Controls.Add(this.chkSelect);
            this.Controls.Add(this.radSeparator3);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.cmbModule);
            this.Controls.Add(this.pnlUCToolBar);
            this.Controls.Add(this.radSeparator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmUserwiseMenuCreation";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Rights Userwise";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCurrentMedicineChart_FormClosed);
            this.Load += new System.EventHandler(this.frmCurrentMedicineChart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.lblSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkExport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPrint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkInsert)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator3)).EndInit();
            this.radSeparator3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbModule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            this.radSeparator1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadDropDownList cmbModule;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadSeparator radSeparator2;
        private Telerik.WinControls.UI.RadSeparator radSeparator3;
        private Telerik.WinControls.UI.RadSeparator radSeparator4;
        private Telerik.WinControls.UI.RadCheckBox chkSelect;
        private Telerik.WinControls.UI.RadCheckBox chkView;
        private Telerik.WinControls.UI.RadCheckBox chkInsert;
        private Telerik.WinControls.UI.RadCheckBox chkUpdate;
        private Telerik.WinControls.UI.RadCheckBox chkDelete;
        private Telerik.WinControls.UI.RadCheckBox chkPrint;
        private Telerik.WinControls.UI.RadCheckBox chkPreview;
        private Telerik.WinControls.UI.RadCheckBox chkExport;
        private Telerik.WinControls.UI.RadTextBox txtUserID;
        private Telerik.WinControls.UI.RadTextBox txtUserName;
        private Telerik.WinControls.UI.RadButton lblSearch;
        private Telerik.WinControls.UI.RadGridView dgvMenu;
    }
}
