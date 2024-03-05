namespace HRMS
{
    partial class frmEmployeeTransfer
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
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn1 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployeeTransfer));
           
            this.dtTransferDate = new Telerik.WinControls.UI.RadDateTimePicker();
            this.cbTransferDept = new Telerik.WinControls.UI.RadDropDownList();
            this.cbTransferLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.metroButton1 = new Telerik.WinControls.UI.RadButton();
            this.dtTransferHistory = new Telerik.WinControls.UI.RadGridView();
        
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTransferDept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTransferLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferHistory.MasterTemplate)).BeginInit();
            this.SuspendLayout();
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel1.Location = new System.Drawing.Point(48, 85);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(107, 25);
            this.metroLabel1.TabIndex = 0;
            this.metroLabel1.Text = "Employee ID";
            // 
            // lbltransferdate
            // 
            this.lbltransferdate.AutoSize = true;
            this.lbltransferdate.Location = new System.Drawing.Point(63, 156);
            this.lbltransferdate.Name = "lbltransferdate";
            this.lbltransferdate.Size = new System.Drawing.Size(101, 19);
            this.lbltransferdate.TabIndex = 0;
            this.lbltransferdate.Text = "Date of Transfer";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(49, 215);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(129, 19);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Transfer Department";
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.LightSkyBlue;
            // 
            // 
            // 
            //this.txtEmpID.CustomButton.Image = null;
            //this.txtEmpID.CustomButton.Location = new System.Drawing.Point(82, 1);
            //this.txtEmpID.CustomButton.Name = "";
            //this.txtEmpID.CustomButton.Size = new System.Drawing.Size(21, 21);
            //this.txtEmpID.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            //this.txtEmpID.CustomButton.TabIndex = 1;
            //this.txtEmpID.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            //this.txtEmpID.CustomButton.UseSelectable = true;
            //this.txtEmpID.CustomButton.Visible = false;
            this.txtEmpID.FontSize = MetroFramework.MetroTextBoxSize.Medium;
            //this.txtEmpID.Lines = new string[0];
            this.txtEmpID.Location = new System.Drawing.Point(51, 113);
            this.txtEmpID.MaxLength = 5;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.PasswordChar = '\0';
            this.txtEmpID.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtEmpID.SelectedText = "";
            //this.txtEmpID.SelectionLength = 0;
            //this.txtEmpID.SelectionStart = 0;
            //this.txtEmpID.ShortcutsEnabled = true;
            this.txtEmpID.Size = new System.Drawing.Size(104, 23);
            this.txtEmpID.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtEmpID.TabIndex = 0;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //this.txtEmpID.UseCustomBackColor = true;
            //this.txtEmpID.UseSelectable = true;
            this.txtEmpID.UseStyleColors = true;
            //this.txtEmpID.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            //this.txtEmpID.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // lblHiringDept
            // 
            this.lblHiringDept.AutoSize = true;
            this.lblHiringDept.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHiringDept.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblHiringDept.Location = new System.Drawing.Point(685, 60);
            this.lblHiringDept.Name = "lblHiringDept";
            this.lblHiringDept.Size = new System.Drawing.Size(0, 0);
            this.lblHiringDept.Style = MetroFramework.MetroColorStyle.Lime;
            this.lblHiringDept.TabIndex = 0;
            this.lblHiringDept.UseStyleColors = true;
            // 
            // lblHiringLocation
            // 
            this.lblHiringLocation.AutoSize = true;
            this.lblHiringLocation.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHiringLocation.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblHiringLocation.Location = new System.Drawing.Point(685, 60);
            this.lblHiringLocation.Name = "lblHiringLocation";
            this.lblHiringLocation.Size = new System.Drawing.Size(0, 0);
            this.lblHiringLocation.TabIndex = 0;
            this.lblHiringLocation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblHiringLocation.UseStyleColors = true;
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(60, 269);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(107, 19);
            this.metroLabel4.TabIndex = 0;
            this.metroLabel4.Text = "Transfer Location";
            // 
            // lblOldDeptID
            // 
            this.lblOldDeptID.AutoSize = true;
            this.lblOldDeptID.Location = new System.Drawing.Point(302, 31);
            this.lblOldDeptID.Name = "lblOldDeptID";
            this.lblOldDeptID.Size = new System.Drawing.Size(128, 19);
            this.lblOldDeptID.TabIndex = 0;
            this.lblOldDeptID.Text = "Current Department";
            this.lblOldDeptID.Visible = false;
            // 
            // lblOldLocationID
            // 
            this.lblOldLocationID.AutoSize = true;
            this.lblOldLocationID.Location = new System.Drawing.Point(302, 50);
            this.lblOldLocationID.Name = "lblOldLocationID";
            this.lblOldLocationID.Size = new System.Drawing.Size(106, 19);
            this.lblOldLocationID.TabIndex = 0;
            this.lblOldLocationID.Text = "Current Location";
            this.lblOldLocationID.Visible = false;
            // 
            // lblEmpName
            // 
            this.lblEmpName.AutoSize = true;
            this.lblEmpName.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblEmpName.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblEmpName.Location = new System.Drawing.Point(20, 60);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(0, 0);
            this.lblEmpName.Style = MetroFramework.MetroColorStyle.Orange;
            this.lblEmpName.TabIndex = 0;
            this.lblEmpName.UseStyleColors = true;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.metroLabel2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.metroLabel2.Location = new System.Drawing.Point(222, 85);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(129, 25);
            this.metroLabel2.TabIndex = 0;
            this.metroLabel2.Text = "Transfer History";
            // 
            // dtTransferDate
            // 
            this.dtTransferDate.Location = new System.Drawing.Point(25, 181);
            this.dtTransferDate.Name = "dtTransferDate";
            this.dtTransferDate.Size = new System.Drawing.Size(177, 20);
            this.dtTransferDate.TabIndex = 1;
            this.dtTransferDate.TabStop = false;
            this.dtTransferDate.Text = "Thursday, May 14, 2020";
            this.dtTransferDate.Value = new System.DateTime(2020, 5, 14, 11, 13, 41, 711);
            // 
            // cbTransferDept
            // 
            this.cbTransferDept.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbTransferDept.Location = new System.Drawing.Point(25, 237);
            this.cbTransferDept.Name = "cbTransferDept";
            this.cbTransferDept.Size = new System.Drawing.Size(177, 20);
            this.cbTransferDept.TabIndex = 2;
            // 
            // cbTransferLocation
            // 
            this.cbTransferLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbTransferLocation.Location = new System.Drawing.Point(25, 291);
            this.cbTransferLocation.Name = "cbTransferLocation";
            this.cbTransferLocation.Size = new System.Drawing.Size(177, 20);
            this.cbTransferLocation.TabIndex = 3;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(39, 329);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 30);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // metroButton1
            // 
            this.metroButton1.Location = new System.Drawing.Point(115, 329);
            this.metroButton1.Name = "metroButton1";
            this.metroButton1.Size = new System.Drawing.Size(70, 30);
            this.metroButton1.TabIndex = 5;
            this.metroButton1.Text = "Exit";
            this.metroButton1.Click += new System.EventHandler(this.metroButton1_Click);
            // 
            // dtTransferHistory
            // 
            this.dtTransferHistory.Location = new System.Drawing.Point(222, 113);
            // 
            // 
            // 
            this.dtTransferHistory.MasterTemplate.AllowAddNewRow = false;
            this.dtTransferHistory.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "id";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "id";
            gridViewTextBoxColumn2.FieldName = "Department";
            gridViewTextBoxColumn2.HeaderText = "To Department";
            gridViewTextBoxColumn2.Name = "Department";
            gridViewTextBoxColumn2.ReadOnly = true;
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 133;
            gridViewTextBoxColumn3.FieldName = "Location";
            gridViewTextBoxColumn3.HeaderText = "To Location";
            gridViewTextBoxColumn3.Name = "Location";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 133;
            gridViewDateTimeColumn1.DateTimeKind = System.DateTimeKind.Local;
            gridViewDateTimeColumn1.ExcelExportType = Telerik.WinControls.UI.Export.DisplayFormatType.LongDate;
            gridViewDateTimeColumn1.FieldName = "TransferDate";
            gridViewDateTimeColumn1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            gridViewDateTimeColumn1.FormatString = "{0:dddd, dd MMM, yyyy}";
            gridViewDateTimeColumn1.HeaderText = "Date of Transfer";
            gridViewDateTimeColumn1.Name = "TransferDate";
            gridViewDateTimeColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn1.Width = 175;
            gridViewTextBoxColumn4.FieldName = "DepartmentTransferred";
            gridViewTextBoxColumn4.HeaderText = "deptID";
            gridViewTextBoxColumn4.IsVisible = false;
            gridViewTextBoxColumn4.Name = "DepartmentTransferred";
            gridViewTextBoxColumn4.Width = 43;
            gridViewTextBoxColumn5.FieldName = "LocationTransferred";
            gridViewTextBoxColumn5.HeaderText = "LocationID";
            gridViewTextBoxColumn5.IsVisible = false;
            gridViewTextBoxColumn5.Name = "LocationTransferred";
            gridViewTextBoxColumn5.Width = 43;
            this.dtTransferHistory.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewDateTimeColumn1,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5});
            this.dtTransferHistory.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dtTransferHistory.Name = "dtTransferHistory";
            this.dtTransferHistory.ShowGroupPanel = false;
            this.dtTransferHistory.Size = new System.Drawing.Size(460, 246);
            this.dtTransferHistory.TabIndex = 56;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel3.Location = new System.Drawing.Point(613, 39);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(66, 19);
            this.metroLabel3.TabIndex = 0;
            this.metroLabel3.Text = "Hired For";
            // 
            // frmEmployeeTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 377);
            this.Controls.Add(this.dtTransferHistory);
            this.Controls.Add(this.metroButton1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cbTransferLocation);
            this.Controls.Add(this.cbTransferDept);
            this.Controls.Add(this.dtTransferDate);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.metroLabel4);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.lbltransferdate);
            this.Controls.Add(this.metroLabel3);
            this.Controls.Add(this.lblOldLocationID);
            this.Controls.Add(this.lblHiringLocation);
            this.Controls.Add(this.lblEmpName);
            this.Controls.Add(this.lblOldDeptID);
            this.Controls.Add(this.lblHiringDept);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.metroLabel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmEmployeeTransfer";
            //this.Resizable = false;
            this.Text = "Employee Transfer Screen";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmEmployeeTransfer_FormClosed);
            this.Load += new System.EventHandler(this.frmEmployeeTransfer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTransferDept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTransferLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferHistory.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTransferHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLabel lbltransferdate;
        private MetroFramework.Controls.MetroLabel lbl1;
        private MetroFramework.Controls.MetroTextBox txtEmpID;
        private MetroFramework.Controls.MetroLabel lblHiringDept;
        private MetroFramework.Controls.MetroLabel lblHiringLocation;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private MetroFramework.Controls.MetroLabel lblOldDeptID;
        private MetroFramework.Controls.MetroLabel lblOldLocationID;
        private MetroFramework.Controls.MetroLabel lblEmpName;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private Telerik.WinControls.UI.RadDateTimePicker dtTransferDate;
        private Telerik.WinControls.UI.RadDropDownList cbTransferDept;
        private Telerik.WinControls.UI.RadDropDownList cbTransferLocation;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadButton metroButton1;
        private Telerik.WinControls.UI.RadGridView dtTransferHistory;
        private MetroFramework.Controls.MetroLabel metroLabel3;
    }
}