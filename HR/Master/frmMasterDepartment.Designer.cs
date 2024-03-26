namespace HRMS.Master
{
    partial class frmMasterDepartment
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.btnClose = new Telerik.WinControls.UI.RadButton();
            this.dgvMasterDepartment = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.txtDept = new Telerik.WinControls.UI.RadTextBox();
            this.txtDeptCode = new Telerik.WinControls.UI.RadTextBox();
            this.checkDeptActive = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterDepartment.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeptCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(269, 90);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 50;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(188, 90);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 50;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(307, 527);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 54;
            this.btnClose.Text = "Exit";
            this.btnClose.ThemeName = "ControlDefault";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgvMasterDepartment
            // 
            this.dgvMasterDepartment.Location = new System.Drawing.Point(12, 128);
            // 
            // 
            // 
            this.dgvMasterDepartment.MasterTemplate.AllowAddNewRow = false;
            this.dgvMasterDepartment.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn4.FieldName = "DepartmentID";
            gridViewTextBoxColumn4.HeaderText = "DepartmentID";
            gridViewTextBoxColumn4.IsVisible = false;
            gridViewTextBoxColumn4.Name = "DepartmentID";
            gridViewTextBoxColumn5.FieldName = "DepartmentName";
            gridViewTextBoxColumn5.HeaderText = "Department Name";
            gridViewTextBoxColumn5.Name = "Description";
            gridViewTextBoxColumn5.ReadOnly = true;
            gridViewTextBoxColumn5.Width = 200;
            gridViewTextBoxColumn6.FieldName = "Code";
            gridViewTextBoxColumn6.HeaderText = "Code";
            gridViewTextBoxColumn6.Name = "Code";
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 91;
            gridViewCheckBoxColumn2.AllowFiltering = false;
            gridViewCheckBoxColumn2.AllowReorder = false;
            gridViewCheckBoxColumn2.AllowSearching = false;
            gridViewCheckBoxColumn2.AllowSort = false;
            gridViewCheckBoxColumn2.CheckFilteredRows = false;
            gridViewCheckBoxColumn2.EditMode = Telerik.WinControls.UI.EditMode.OnValueChange;
            gridViewCheckBoxColumn2.EnableExpressionEditor = false;
            gridViewCheckBoxColumn2.FieldName = "IsActive";
            gridViewCheckBoxColumn2.HeaderCheckBoxPosition = System.Windows.Forms.HorizontalAlignment.Left;
            gridViewCheckBoxColumn2.HeaderText = "Is Active";
            gridViewCheckBoxColumn2.Name = "IsActive";
            gridViewCheckBoxColumn2.Width = 60;
            this.dgvMasterDepartment.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewCheckBoxColumn2});
            this.dgvMasterDepartment.MasterTemplate.EnableFiltering = true;
            this.dgvMasterDepartment.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.dgvMasterDepartment.Name = "dgvMasterDepartment";
            this.dgvMasterDepartment.ShowGroupPanel = false;
            this.dgvMasterDepartment.Size = new System.Drawing.Size(370, 387);
            this.dgvMasterDepartment.TabIndex = 55;
            this.dgvMasterDepartment.ThemeName = "ControlDefault";
            this.dgvMasterDepartment.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dtMasterDepartment_CellContentClick);
            this.dgvMasterDepartment.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvDivisons_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 12);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(130, 25);
            this.radLabel1.TabIndex = 61;
            this.radLabel1.Text = "Add Department";
            // 
            // txtDept
            // 
            this.txtDept.BackColor = System.Drawing.Color.Transparent;
            this.txtDept.Location = new System.Drawing.Point(12, 55);
            this.txtDept.Name = "txtDept";
            this.txtDept.NullText = "Department Name";
            this.txtDept.Size = new System.Drawing.Size(251, 20);
            this.txtDept.TabIndex = 62;
            this.txtDept.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDept.ThemeName = "ControlDefault";
            // 
            // txtDeptCode
            // 
            this.txtDeptCode.BackColor = System.Drawing.Color.Transparent;
            this.txtDeptCode.Location = new System.Drawing.Point(269, 55);
            this.txtDeptCode.Name = "txtDeptCode";
            this.txtDeptCode.NullText = "Code";
            this.txtDeptCode.Size = new System.Drawing.Size(66, 20);
            this.txtDeptCode.TabIndex = 62;
            this.txtDeptCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDeptCode.ThemeName = "ControlDefault";
            // 
            // checkDeptActive
            // 
            this.checkDeptActive.AutoSize = true;
            this.checkDeptActive.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.checkDeptActive.Checked = true;
            this.checkDeptActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkDeptActive.Location = new System.Drawing.Point(341, 49);
            this.checkDeptActive.Name = "checkDeptActive";
            this.checkDeptActive.Size = new System.Drawing.Size(41, 31);
            this.checkDeptActive.TabIndex = 63;
            this.checkDeptActive.Text = "Active";
            this.checkDeptActive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkDeptActive.UseVisualStyleBackColor = true;
            // 
            // frmMasterDepartment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(394, 562);
            this.ControlBox = false;
            this.Controls.Add(this.checkDeptActive);
            this.Controls.Add(this.txtDeptCode);
            this.Controls.Add(this.txtDept);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dgvMasterDepartment);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Name = "frmMasterDepartment";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Department | Master Setup";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterDepartment_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterDepartment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterDepartment.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasterDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDeptCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadButton btnClose;
        private Telerik.WinControls.UI.RadGridView dgvMasterDepartment;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadTextBox txtDept;
        private Telerik.WinControls.UI.RadTextBox txtDeptCode;
        private System.Windows.Forms.CheckBox checkDeptActive;
    }
}