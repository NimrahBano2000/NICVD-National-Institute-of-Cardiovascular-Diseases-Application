namespace Payroll
{
    partial class frmStopSalary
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
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.cmbMonth = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.cbYear = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.txtReason = new Telerik.WinControls.UI.RadTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(143, 198);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(101, 27);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(247, 198);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(101, 27);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Stop Salary";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dgvSalayData
            // 
            this.dgvSalayData.Location = new System.Drawing.Point(12, 239);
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
            gridViewTextBoxColumn3.Width = 198;
            gridViewTextBoxColumn4.FieldName = "nameofm";
            gridViewTextBoxColumn4.HeaderText = "Month";
            gridViewTextBoxColumn4.Name = "nameofm";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 64;
            gridViewTextBoxColumn5.FieldName = "Year";
            gridViewTextBoxColumn5.HeaderText = "Year";
            gridViewTextBoxColumn5.Name = "Year";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 54;
            gridViewTextBoxColumn6.FieldName = "Month";
            gridViewTextBoxColumn6.HeaderText = "MonthID";
            gridViewTextBoxColumn6.IsVisible = false;
            gridViewTextBoxColumn6.Name = "Month";
            gridViewTextBoxColumn6.Width = 54;
            this.dgvSalayData.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6});
            this.dgvSalayData.MasterTemplate.EnableFiltering = true;
            this.dgvSalayData.MasterTemplate.ShowFilteringRow = false;
            this.dgvSalayData.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvSalayData.Name = "dgvSalayData";
            this.dgvSalayData.ReadOnly = true;
            this.dgvSalayData.ShowGroupPanel = false;
            this.dgvSalayData.Size = new System.Drawing.Size(335, 322);
            this.dgvSalayData.TabIndex = 5;
            this.dgvSalayData.ThemeName = "ControlDefault";
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 8);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(94, 25);
            this.radLabel1.TabIndex = 61;
            this.radLabel1.Text = "Stop Salary ";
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
            this.txtEmployeeName.ReadOnly = true;
            this.txtEmployeeName.Size = new System.Drawing.Size(224, 20);
            this.txtEmployeeName.TabIndex = 235;
            this.txtEmployeeName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmployeeName.ThemeName = "ControlDefault";
            // 
            // radLabel6
            // 
            this.radLabel6.BackColor = System.Drawing.Color.Transparent;
            this.radLabel6.Location = new System.Drawing.Point(17, 96);
            this.radLabel6.Name = "radLabel6";
            // 
            // 
            // 
            this.radLabel6.RootElement.ControlBounds = new System.Drawing.Rectangle(44, 96, 100, 18);
            this.radLabel6.Size = new System.Drawing.Size(40, 18);
            this.radLabel6.TabIndex = 239;
            this.radLabel6.Text = "Month";
            this.radLabel6.ThemeName = "ControlDefault";
            // 
            // cmbMonth
            // 
            this.cmbMonth.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbMonth.DropDownAnimationEnabled = true;
            this.cmbMonth.DropDownHeight = 220;
            this.cmbMonth.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbMonth.Location = new System.Drawing.Point(90, 95);
            this.cmbMonth.Name = "cmbMonth";
            // 
            // 
            // 
            this.cmbMonth.RootElement.ControlBounds = new System.Drawing.Rectangle(84, 95, 125, 20);
            this.cmbMonth.RootElement.StretchVertically = true;
            this.cmbMonth.Size = new System.Drawing.Size(115, 20);
            this.cmbMonth.TabIndex = 238;
            this.cmbMonth.ThemeName = "ControlDefault";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(216, 96);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(34, 18);
            this.radLabel3.TabIndex = 237;
            this.radLabel3.Text = "Year :";
            this.radLabel3.ThemeName = "ControlDefault";
            // 
            // cbYear
            // 
            this.cbYear.DropDownAnimationEnabled = true;
            this.cbYear.EnableAlternatingItemColor = true;
            this.cbYear.Location = new System.Drawing.Point(258, 95);
            this.cbYear.Name = "cbYear";
            this.cbYear.Size = new System.Drawing.Size(89, 20);
            this.cbYear.TabIndex = 240;
            this.cbYear.ThemeName = "ControlDefault";
            // 
            // radLabel2
            // 
            this.radLabel2.BackColor = System.Drawing.Color.Transparent;
            this.radLabel2.Location = new System.Drawing.Point(17, 128);
            this.radLabel2.Name = "radLabel2";
            // 
            // 
            // 
            this.radLabel2.RootElement.ControlBounds = new System.Drawing.Rectangle(17, 128, 100, 18);
            this.radLabel2.Size = new System.Drawing.Size(48, 18);
            this.radLabel2.TabIndex = 239;
            this.radLabel2.Text = "Reason :";
            this.radLabel2.ThemeName = "ControlDefault";
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.Transparent;
            this.txtReason.Location = new System.Drawing.Point(90, 128);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            // 
            // 
            // 
            this.txtReason.RootElement.StretchVertically = true;
            this.txtReason.Size = new System.Drawing.Size(257, 59);
            this.txtReason.TabIndex = 235;
            this.txtReason.ThemeName = "ControlDefault";
            // 
            // frmStopSalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(360, 573);
            this.Controls.Add(this.cbYear);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.txtEmployeeName);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dgvSalayData);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.MaximizeBox = false;
            this.Name = "frmStopSalary";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Basic Salary | Payroll";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmStopSalary_FormClosed);
            this.Load += new System.EventHandler(this.frmStopSalary_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalayData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtReason)).EndInit();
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
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadDropDownList cmbMonth;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadDropDownList cbYear;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadTextBox txtReason;
    }
}