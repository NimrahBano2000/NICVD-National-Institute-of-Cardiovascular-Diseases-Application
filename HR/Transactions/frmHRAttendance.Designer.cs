
namespace HRMS
{
    partial class frmHRAttendance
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
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn1 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn2 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn3 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn4 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn5 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn6 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn7 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn8 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewDecimalColumn gridViewDecimalColumn9 = new Telerik.WinControls.UI.GridViewDecimalColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHRAttendance));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.dgvAttendance = new Telerik.WinControls.UI.RadGridView();
            this.radSeparator2 = new Telerik.WinControls.UI.RadSeparator();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblMonth = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.radLabel8 = new Telerik.WinControls.UI.RadLabel();
            this.lblOrganistaion = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalDays = new System.Windows.Forms.Label();
            this.lblWorkingDays = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(0, 3);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(1297, 27);
            this.pnlUCToolBar.TabIndex = 224;
            // 
            // dgvAttendance
            // 
            this.dgvAttendance.Location = new System.Drawing.Point(12, 86);
            // 
            // 
            // 
            this.dgvAttendance.MasterTemplate.AllowAddNewRow = false;
            this.dgvAttendance.MasterTemplate.AllowColumnReorder = false;
            this.dgvAttendance.MasterTemplate.AllowDeleteRow = false;
            this.dgvAttendance.MasterTemplate.AllowSearchRow = true;
            this.dgvAttendance.MasterTemplate.AutoGenerateColumns = false;
            this.dgvAttendance.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewDecimalColumn1.FieldName = "Id";
            gridViewDecimalColumn1.HeaderText = "Id";
            gridViewDecimalColumn1.IsVisible = false;
            gridViewDecimalColumn1.Name = "Id";
            gridViewDecimalColumn2.DataType = typeof(int);
            gridViewDecimalColumn2.DecimalPlaces = 0;
            gridViewDecimalColumn2.FieldName = "EmployeeID";
            gridViewDecimalColumn2.HeaderText = "Emp ID";
            gridViewDecimalColumn2.Name = "EmployeeID";
            gridViewDecimalColumn2.ReadOnly = true;
            gridViewDecimalColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn2.Width = 52;
            gridViewTextBoxColumn1.FieldName = "EmployeeName";
            gridViewTextBoxColumn1.HeaderText = "Employee Name";
            gridViewTextBoxColumn1.Name = "EmployeeName";
            gridViewTextBoxColumn1.Width = 106;
            gridViewTextBoxColumn2.FieldName = "Designation";
            gridViewTextBoxColumn2.HeaderText = "Designation";
            gridViewTextBoxColumn2.Name = "Designation";
            gridViewTextBoxColumn2.Width = 80;
            gridViewDecimalColumn3.DataType = typeof(int);
            gridViewDecimalColumn3.DecimalPlaces = 0;
            gridViewDecimalColumn3.FieldName = "DaysPresent";
            gridViewDecimalColumn3.HeaderText = "Days Present";
            gridViewDecimalColumn3.Name = "DaysPresent";
            gridViewDecimalColumn3.ReadOnly = true;
            gridViewDecimalColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn3.Width = 84;
            gridViewDecimalColumn4.DataType = typeof(int);
            gridViewDecimalColumn4.DecimalPlaces = 0;
            gridViewDecimalColumn4.FieldName = "DaysAbsent";
            gridViewDecimalColumn4.HeaderText = "Days Absent";
            gridViewDecimalColumn4.Name = "DaysAbsent";
            gridViewDecimalColumn4.ReadOnly = true;
            gridViewDecimalColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn4.Width = 82;
            gridViewDecimalColumn5.DataType = typeof(int);
            gridViewDecimalColumn5.DecimalPlaces = 0;
            gridViewDecimalColumn5.FieldName = "Holidays";
            gridViewDecimalColumn5.HeaderText = "Holidays";
            gridViewDecimalColumn5.Name = "Holidays";
            gridViewDecimalColumn5.ReadOnly = true;
            gridViewDecimalColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn5.Width = 60;
            gridViewDecimalColumn6.DataType = typeof(int);
            gridViewDecimalColumn6.DecimalPlaces = 0;
            gridViewDecimalColumn6.FieldName = "PaidLeaves";
            gridViewDecimalColumn6.HeaderText = "Paid Leaves";
            gridViewDecimalColumn6.Name = "PaidLeaves";
            gridViewDecimalColumn6.ReadOnly = true;
            gridViewDecimalColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn6.Width = 77;
            gridViewDecimalColumn7.DataType = typeof(int);
            gridViewDecimalColumn7.DecimalPlaces = 0;
            gridViewDecimalColumn7.FieldName = "UnPaidLeaves";
            gridViewDecimalColumn7.HeaderText = "UnPaid Leaves";
            gridViewDecimalColumn7.Name = "UnPaidLeaves";
            gridViewDecimalColumn7.ReadOnly = true;
            gridViewDecimalColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn7.Width = 94;
            gridViewDecimalColumn8.DataType = typeof(short);
            gridViewDecimalColumn8.DecimalPlaces = 0;
            gridViewDecimalColumn8.FieldName = "SalaryDays";
            gridViewDecimalColumn8.HeaderText = "Salary Days";
            gridViewDecimalColumn8.Name = "SalaryDays";
            gridViewDecimalColumn8.ReadOnly = true;
            gridViewDecimalColumn8.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn8.Width = 76;
            gridViewDecimalColumn9.DecimalPlaces = 0;
            gridViewDecimalColumn9.FieldName = "HRDays";
            gridViewDecimalColumn9.HeaderText = "HR Days";
            gridViewDecimalColumn9.Name = "HRDays";
            gridViewDecimalColumn9.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDecimalColumn9.Width = 59;
            gridViewTextBoxColumn3.FieldName = "HRRemarks";
            gridViewTextBoxColumn3.HeaderText = "HR Remarks";
            gridViewTextBoxColumn3.Name = "HRRemarks";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 312;
            this.dgvAttendance.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewDecimalColumn1,
            gridViewDecimalColumn2,
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewDecimalColumn3,
            gridViewDecimalColumn4,
            gridViewDecimalColumn5,
            gridViewDecimalColumn6,
            gridViewDecimalColumn7,
            gridViewDecimalColumn8,
            gridViewDecimalColumn9,
            gridViewTextBoxColumn3});
            this.dgvAttendance.MasterTemplate.EnableGrouping = false;
            this.dgvAttendance.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.Size = new System.Drawing.Size(1093, 572);
            this.dgvAttendance.TabIndex = 225;
            this.dgvAttendance.ThemeName = "ControlDefault";
            this.dgvAttendance.CellValueChanged += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvAttendance_CellValueChanged);
            // 
            // radSeparator2
            // 
            this.radSeparator2.Location = new System.Drawing.Point(0, 70);
            this.radSeparator2.Name = "radSeparator2";
            this.radSeparator2.Size = new System.Drawing.Size(1248, 10);
            this.radSeparator2.TabIndex = 226;
            this.radSeparator2.ThemeName = "ControlDefault";
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblYear.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblYear.Location = new System.Drawing.Point(15, 45);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(78, 19);
            this.lblYear.TabIndex = 227;
            this.lblYear.Text = "Year : 2024";
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonth.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblMonth.Location = new System.Drawing.Point(105, 45);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(121, 19);
            this.lblMonth.TabIndex = 229;
            this.lblMonth.Text = "Month: December";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::HRMS.Properties.Resources.animated_search;
            this.pictureBox1.Location = new System.Drawing.Point(1074, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 24);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 232;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // radLabel8
            // 
            this.radLabel8.Location = new System.Drawing.Point(937, 45);
            this.radLabel8.Name = "radLabel8";
            this.radLabel8.Size = new System.Drawing.Size(131, 18);
            this.radLabel8.TabIndex = 231;
            this.radLabel8.Text = "Open Payroll Attendance";
            this.radLabel8.ThemeName = "ControlDefault";
            // 
            // lblOrganistaion
            // 
            this.lblOrganistaion.AutoSize = true;
            this.lblOrganistaion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrganistaion.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblOrganistaion.Location = new System.Drawing.Point(464, 45);
            this.lblOrganistaion.Name = "lblOrganistaion";
            this.lblOrganistaion.Size = new System.Drawing.Size(103, 19);
            this.lblOrganistaion.TabIndex = 233;
            this.lblOrganistaion.Text = "Orgainsation: 1";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblStatus.Location = new System.Drawing.Point(815, 45);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(114, 19);
            this.lblStatus.TabIndex = 234;
            this.lblStatus.Text = "Status: Unlocked";
            // 
            // lblTotalDays
            // 
            this.lblTotalDays.AutoSize = true;
            this.lblTotalDays.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalDays.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblTotalDays.Location = new System.Drawing.Point(234, 45);
            this.lblTotalDays.Name = "lblTotalDays";
            this.lblTotalDays.Size = new System.Drawing.Size(95, 19);
            this.lblTotalDays.TabIndex = 235;
            this.lblTotalDays.Text = "Total Days: 31";
            // 
            // lblWorkingDays
            // 
            this.lblWorkingDays.AutoSize = true;
            this.lblWorkingDays.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblWorkingDays.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblWorkingDays.Location = new System.Drawing.Point(338, 45);
            this.lblWorkingDays.Name = "lblWorkingDays";
            this.lblWorkingDays.Size = new System.Drawing.Size(120, 19);
            this.lblWorkingDays.TabIndex = 236;
            this.lblWorkingDays.Text = "Working Days: 26";
            // 
            // frmHRAttendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1117, 670);
            this.Controls.Add(this.lblWorkingDays);
            this.Controls.Add(this.lblTotalDays);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblOrganistaion);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.radLabel8);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.radSeparator2);
            this.Controls.Add(this.dgvAttendance);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmHRAttendance";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " HR Payroll Attendance";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBinCard_FormClosed);
            this.Load += new System.EventHandler(this.frmBinCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadGridView dgvAttendance;
        private Telerik.WinControls.UI.RadSeparator radSeparator2;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Telerik.WinControls.UI.RadLabel radLabel8;
        private System.Windows.Forms.Label lblOrganistaion;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotalDays;
        private System.Windows.Forms.Label lblWorkingDays;
    }
}