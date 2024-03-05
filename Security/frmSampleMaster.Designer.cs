
namespace Security
{
    partial class frmSampleMaster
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dgvMenu = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.txtRoleName = new Telerik.WinControls.UI.RadTextBox();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.chkIsActive = new Telerik.WinControls.UI.RadCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvMenu
            // 
            this.dgvMenu.AutoGenerateHierarchy = true;
            this.dgvMenu.BackColor = System.Drawing.Color.GhostWhite;
            this.dgvMenu.Cursor = System.Windows.Forms.Cursors.Default;
            this.dgvMenu.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dgvMenu.ForeColor = System.Drawing.Color.Black;
            this.dgvMenu.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvMenu.Location = new System.Drawing.Point(10, 83);
            // 
            // 
            // 
            this.dgvMenu.MasterTemplate.AllowAddNewRow = false;
            this.dgvMenu.MasterTemplate.AllowColumnResize = false;
            this.dgvMenu.MasterTemplate.AllowSearchRow = true;
            this.dgvMenu.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.DataType = typeof(int);
            gridViewTextBoxColumn1.EnableExpressionEditor = false;
            gridViewTextBoxColumn1.FieldName = "roleId";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "dgvId";
            gridViewTextBoxColumn1.ReadOnly = true;
            gridViewTextBoxColumn2.EnableExpressionEditor = false;
            gridViewTextBoxColumn2.FieldName = "RoleName";
            gridViewTextBoxColumn2.HeaderText = "Role Name";
            gridViewTextBoxColumn2.Name = "dgvFormName";
            gridViewTextBoxColumn2.Width = 190;
            gridViewCheckBoxColumn1.FieldName = "isActive";
            gridViewCheckBoxColumn1.HeaderText = "Is Active";
            gridViewCheckBoxColumn1.Name = "activerole";
            gridViewCheckBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCheckBoxColumn1.Width = 63;
            this.dgvMenu.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewCheckBoxColumn1});
            this.dgvMenu.MasterTemplate.ShowFilteringRow = false;
            this.dgvMenu.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvMenu.ShowGroupPanel = false;
            this.dgvMenu.ShowGroupPanelScrollbars = false;
            this.dgvMenu.Size = new System.Drawing.Size(273, 377);
            this.dgvMenu.TabIndex = 197;
            this.dgvMenu.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvMenu_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(4, 48);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(67, 18);
            this.radLabel1.TabIndex = 198;
            this.radLabel1.Text = "Role Name :";
            // 
            // txtRoleName
            // 
            this.txtRoleName.Location = new System.Drawing.Point(77, 46);
            this.txtRoleName.Name = "txtRoleName";
            this.txtRoleName.Size = new System.Drawing.Size(140, 20);
            this.txtRoleName.TabIndex = 199;
            this.txtRoleName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(-1, 2);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(313, 27);
            this.pnlUCToolBar.TabIndex = 200;
            // 
            // chkIsActive
            // 
            this.chkIsActive.Location = new System.Drawing.Point(223, 48);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(62, 18);
            this.chkIsActive.TabIndex = 202;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.radCheckBox1_ToggleStateChanged);
            // 
            // frmUserRolesAssignment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GhostWhite;
            this.ClientSize = new System.Drawing.Size(293, 476);
            this.Controls.Add(this.chkIsActive);
            this.Controls.Add(this.pnlUCToolBar);
            this.Controls.Add(this.txtRoleName);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dgvMenu);
            this.Name = "frmUserRolesAssignment";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Roles Assignment";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCreateLocalUser_FormClosed);
            this.Load += new System.EventHandler(this.frmCreateLocalUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRoleName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadGridView dgvMenu;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadTextBox txtRoleName;
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadCheckBox chkIsActive;
    }
}