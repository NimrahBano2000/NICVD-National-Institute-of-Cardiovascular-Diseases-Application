namespace HRMS.Master
{
    partial class frmMasterAllowance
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.dtGradeMaster = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.cmbAllowType = new Telerik.WinControls.UI.RadDropDownList();
            this.txtAllowance = new Telerik.WinControls.UI.RadTextBox();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGradeMaster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGradeMaster.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAllowType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAllowance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 95);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 51;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(251, 95);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 52;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dtGradeMaster
            // 
            this.dtGradeMaster.Location = new System.Drawing.Point(12, 137);
            // 
            // 
            // 
            this.dtGradeMaster.MasterTemplate.AllowAddNewRow = false;
            this.dtGradeMaster.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "AllowanceId";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "AllowanceId";
            gridViewTextBoxColumn2.FieldName = "AllowanceName";
            gridViewTextBoxColumn2.HeaderText = "Allowance Name";
            gridViewTextBoxColumn2.Name = "AllowanceName";
            gridViewTextBoxColumn2.ReadOnly = true;
            gridViewTextBoxColumn2.Width = 249;
            gridViewTextBoxColumn3.FieldName = "AllowanceTypeId";
            gridViewTextBoxColumn3.HeaderText = "AllowanceTypeId";
            gridViewTextBoxColumn3.IsVisible = false;
            gridViewTextBoxColumn3.Name = "AllowanceTypeId";
            gridViewTextBoxColumn3.Width = 44;
            gridViewTextBoxColumn4.FieldName = "AllowanceTypeName";
            gridViewTextBoxColumn4.HeaderText = "Allowance Type";
            gridViewTextBoxColumn4.Name = "AllowanceTypeName";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 124;
            gridViewCheckBoxColumn1.AllowFiltering = false;
            gridViewCheckBoxColumn1.AllowReorder = false;
            gridViewCheckBoxColumn1.AllowSearching = false;
            gridViewCheckBoxColumn1.AllowSort = false;
            gridViewCheckBoxColumn1.CheckFilteredRows = false;
            gridViewCheckBoxColumn1.EditMode = Telerik.WinControls.UI.EditMode.OnValueChange;
            gridViewCheckBoxColumn1.EnableExpressionEditor = false;
            gridViewCheckBoxColumn1.FieldName = "IsActive";
            gridViewCheckBoxColumn1.HeaderCheckBoxPosition = System.Windows.Forms.HorizontalAlignment.Left;
            gridViewCheckBoxColumn1.HeaderText = "Is Active";
            gridViewCheckBoxColumn1.IsVisible = false;
            gridViewCheckBoxColumn1.Name = "IsActive";
            gridViewCheckBoxColumn1.Width = 79;
            this.dtGradeMaster.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewCheckBoxColumn1});
            this.dtGradeMaster.MasterTemplate.EnableFiltering = true;
            this.dtGradeMaster.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dtGradeMaster.Name = "dtGradeMaster";
            this.dtGradeMaster.ShowGroupPanel = false;
            this.dtGradeMaster.Size = new System.Drawing.Size(393, 424);
            this.dtGradeMaster.TabIndex = 57;
            this.dtGradeMaster.ThemeName = "ControlDefault";
            this.dtGradeMaster.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvCompanyMaster_CellClick);
            this.dtGradeMaster.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvCompanyMaster_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 12);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(123, 25);
            this.radLabel1.TabIndex = 61;
            this.radLabel1.Text = "Add Allowances";
            this.radLabel1.ThemeName = "ControlDefault";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(27, 97);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(90, 18);
            this.radLabel2.TabIndex = 62;
            this.radLabel2.Text = "Allowance Type :";
            this.radLabel2.ThemeName = "ControlDefault";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(21, 60);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(96, 18);
            this.radLabel3.TabIndex = 62;
            this.radLabel3.Text = "Allowance Name :";
            this.radLabel3.ThemeName = "ControlDefault";
            // 
            // cmbAllowType
            // 
            this.cmbAllowType.DropDownAnimationEnabled = true;
            this.cmbAllowType.Location = new System.Drawing.Point(123, 96);
            this.cmbAllowType.Name = "cmbAllowType";
            this.cmbAllowType.Size = new System.Drawing.Size(122, 20);
            this.cmbAllowType.TabIndex = 63;
            this.cmbAllowType.ThemeName = "ControlDefault";
            // 
            // txtAllowance
            // 
            this.txtAllowance.Location = new System.Drawing.Point(123, 59);
            this.txtAllowance.Name = "txtAllowance";
            this.txtAllowance.Size = new System.Drawing.Size(282, 20);
            this.txtAllowance.TabIndex = 65;
            this.txtAllowance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAllowance.ThemeName = "ControlDefault";
            // 
            // radSeparator1
            // 
            this.radSeparator1.Location = new System.Drawing.Point(-21, 37);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(490, 10);
            this.radSeparator1.TabIndex = 66;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // frmMasterAllowance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(417, 573);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.txtAllowance);
            this.Controls.Add(this.cmbAllowType);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dtGradeMaster);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.MaximizeBox = false;
            this.Name = "frmMasterAllowance";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Allowances | Master Setup";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterAllowance_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterAllowance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGradeMaster.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGradeMaster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAllowType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAllowance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadGridView dtGradeMaster;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadDropDownList cmbAllowType;
        private Telerik.WinControls.UI.RadTextBox txtAllowance;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
    }
}