namespace Payroll
{
    partial class frmBasicSalary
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.dgvSalayData = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtEmployeeName = new Telerik.WinControls.UI.RadTextBox();
            this.txtSalary = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.dtEffectedDate = new Telerik.WinControls.UI.RadDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtEffectedDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(297, 128);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(101, 36);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(297, 86);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(101, 36);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dgvSalayData
            // 
            this.dgvSalayData.Location = new System.Drawing.Point(12, 180);
            // 
            // 
            // 
            this.dgvSalayData.MasterTemplate.AllowAddNewRow = false;
            this.dgvSalayData.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "Id";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "Id";
            gridViewTextBoxColumn2.FieldName = "EmployeeID";
            gridViewTextBoxColumn2.HeaderText = "EmployeeID";
            gridViewTextBoxColumn2.IsVisible = false;
            gridViewTextBoxColumn2.Name = "EmployeeID";
            gridViewTextBoxColumn2.Width = 44;
            gridViewTextBoxColumn3.FieldName = "EmployeeName";
            gridViewTextBoxColumn3.HeaderText = "Employee Name";
            gridViewTextBoxColumn3.Name = "EmployeeName";
            gridViewTextBoxColumn3.ReadOnly = true;
            gridViewTextBoxColumn3.Width = 145;
            gridViewTextBoxColumn4.FieldName = "BasicSalary";
            gridViewTextBoxColumn4.HeaderText = "Basic Salary";
            gridViewTextBoxColumn4.Name = "BasicSalary";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 80;
            gridViewTextBoxColumn5.DataType = typeof(System.DateTime);
            gridViewTextBoxColumn5.FieldName = "EffectedDate";
            gridViewTextBoxColumn5.FormatString = "{0: dd/MM/yyyy}";
            gridViewTextBoxColumn5.HeaderText = "EffectedDate";
            gridViewTextBoxColumn5.Name = "EffectedDate";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 73;
            gridViewTextBoxColumn6.DataType = typeof(System.DateTime);
            gridViewTextBoxColumn6.FieldName = "ExpiryDate";
            gridViewTextBoxColumn6.FormatString = "{0: dd/MM/yyyy}";
            gridViewTextBoxColumn6.HeaderText = "ExpiryDate";
            gridViewTextBoxColumn6.Name = "ExpiryDate";
            gridViewTextBoxColumn6.Width = 70;
            this.dgvSalayData.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6});
            this.dgvSalayData.MasterTemplate.EnableFiltering = true;
            this.dgvSalayData.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvSalayData.Name = "dgvSalayData";
            this.dgvSalayData.ReadOnly = true;
            this.dgvSalayData.ShowGroupPanel = false;
            this.dgvSalayData.Size = new System.Drawing.Size(386, 381);
            this.dgvSalayData.TabIndex = 5;
            this.dgvSalayData.ThemeName = "ControlDefault";
            this.dgvSalayData.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvSalaryData_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 8);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(131, 25);
            this.radLabel1.TabIndex = 61;
            this.radLabel1.Text = "Add Basic Salary ";
            this.radLabel1.ThemeName = "ControlDefault";
            // 
            // radSeparator1
            // 
            this.radSeparator1.Location = new System.Drawing.Point(-21, 37);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(568, 10);
            this.radSeparator1.TabIndex = 66;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(17, 58);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(67, 18);
            this.radLabel4.TabIndex = 237;
            this.radLabel4.Text = "Select Emp :";
            this.radLabel4.ThemeName = "ControlDefault";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Payroll.Properties.Resources.animated_search;
            this.pictureBox1.Location = new System.Drawing.Point(90, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 236;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtEmployeeName
            // 
            this.txtEmployeeName.BackColor = System.Drawing.Color.Transparent;
            this.txtEmployeeName.Location = new System.Drawing.Point(123, 57);
            this.txtEmployeeName.Name = "txtEmployeeName";
            this.txtEmployeeName.NullText = "Employee Name";
            this.txtEmployeeName.Size = new System.Drawing.Size(275, 20);
            this.txtEmployeeName.TabIndex = 235;
            this.txtEmployeeName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmployeeName.ThemeName = "ControlDefault";
            // 
            // txtSalary
            // 
            this.txtSalary.Location = new System.Drawing.Point(102, 127);
            this.txtSalary.Mask = "D";
            this.txtSalary.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(91, 20);
            this.txtSalary.TabIndex = 0;
            this.txtSalary.TabStop = false;
            this.txtSalary.Text = "0";
            this.txtSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSalary.ThemeName = "ControlDefault";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(26, 128);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(70, 18);
            this.radLabel5.TabIndex = 62;
            this.radLabel5.Text = "Basic Salary :";
            this.radLabel5.ThemeName = "ControlDefault";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(17, 95);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(79, 18);
            this.radLabel2.TabIndex = 237;
            this.radLabel2.Text = "Effected Date :";
            this.radLabel2.ThemeName = "ControlDefault";
            // 
            // dtEffectedDate
            // 
            this.dtEffectedDate.Location = new System.Drawing.Point(102, 94);
            this.dtEffectedDate.Name = "dtEffectedDate";
            this.dtEffectedDate.Size = new System.Drawing.Size(167, 20);
            this.dtEffectedDate.TabIndex = 1;
            this.dtEffectedDate.TabStop = false;
            this.dtEffectedDate.Text = "Wednesday, May 22, 2024";
            this.dtEffectedDate.ThemeName = "ControlDefault";
            this.dtEffectedDate.Value = new System.DateTime(2024, 5, 22, 13, 44, 18, 451);
            // 
            // frmBasicSalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(410, 573);
            this.Controls.Add(this.dtEffectedDate);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtEmployeeName);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dgvSalayData);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.MaximizeBox = false;
            this.Name = "frmBasicSalary";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Basic Salary | Payroll";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBasicSalary_FormClosed);
            this.Load += new System.EventHandler(this.frmBasicSalary_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtEffectedDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadGridView dgvSalayData;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Telerik.WinControls.UI.RadTextBox txtEmployeeName;
        private Telerik.WinControls.UI.RadMaskedEditBox txtSalary;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadDateTimePicker dtEffectedDate;
    }
}