namespace HRMS
{
    partial class frmRousterUpdate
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
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn1 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn3 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn2 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn3 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRousterUpdate));
            this.radGridEmployee = new Telerik.WinControls.UI.RadGridView();
            this.radGridRoster = new Telerik.WinControls.UI.RadGridView();
            this.chk_AllEmployee = new Telerik.WinControls.UI.RadCheckBox();
            this.cmbMonth = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.chk_AllRouster = new Telerik.WinControls.UI.RadCheckBox();
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            this.btnUpdate = new Telerik.WinControls.UI.RadButton();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.cmbShift = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.cmbTimeIn = new Telerik.WinControls.UI.RadTimePicker();
            this.cmbTimeOut = new Telerik.WinControls.UI.RadTimePicker();
            this.cmbLocationList = new Telerik.WinControls.UI.RadDropDownList();
            this.lblloc = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.radGridEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridEmployee.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridRoster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridRoster.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_AllEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_AllRouster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTimeIn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTimeOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocationList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblloc)).BeginInit();
            this.SuspendLayout();
            // 
            // radGridEmployee
            // 
            this.radGridEmployee.Location = new System.Drawing.Point(12, 84);
            // 
            // 
            // 
            this.radGridEmployee.MasterTemplate.AllowAddNewRow = false;
            this.radGridEmployee.MasterTemplate.AllowDeleteRow = false;
            this.radGridEmployee.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewCheckBoxColumn1.FieldName = "Select";
            gridViewCheckBoxColumn1.HeaderText = "Select";
            gridViewCheckBoxColumn1.Name = "chkSelect";
            gridViewCheckBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCheckBoxColumn1.Width = 67;
            gridViewTextBoxColumn1.FieldName = "EmpNo";
            gridViewTextBoxColumn1.HeaderText = "EmpNo";
            gridViewTextBoxColumn1.Name = "empno";
            gridViewTextBoxColumn1.ReadOnly = true;
            gridViewTextBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn1.Width = 80;
            gridViewTextBoxColumn2.FieldName = "EmployeeName";
            gridViewTextBoxColumn2.HeaderText = "EmployeeName";
            gridViewTextBoxColumn2.Name = "EmployeeName";
            gridViewTextBoxColumn2.ReadOnly = true;
            gridViewTextBoxColumn2.Width = 280;
            gridViewTextBoxColumn3.FieldName = "Designation";
            gridViewTextBoxColumn3.HeaderText = "Designation";
            gridViewTextBoxColumn3.Name = "Designation";
            gridViewTextBoxColumn3.ReadOnly = true;
            gridViewTextBoxColumn3.Width = 226;
            this.radGridEmployee.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewCheckBoxColumn1,
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3});
            this.radGridEmployee.MasterTemplate.ShowFilteringRow = false;
            this.radGridEmployee.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.radGridEmployee.Name = "radGridEmployee";
            this.radGridEmployee.ShowGroupPanel = false;
            this.radGridEmployee.Size = new System.Drawing.Size(671, 169);
            this.radGridEmployee.TabIndex = 33;
            this.radGridEmployee.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.radGridEmployee_CellDoubleClick);
            // 
            // radGridRoster
            // 
            this.radGridRoster.Location = new System.Drawing.Point(13, 287);
            // 
            // 
            // 
            this.radGridRoster.MasterTemplate.AllowAddNewRow = false;
            this.radGridRoster.MasterTemplate.AllowColumnReorder = false;
            this.radGridRoster.MasterTemplate.AllowColumnResize = false;
            this.radGridRoster.MasterTemplate.AllowDeleteRow = false;
            this.radGridRoster.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewCheckBoxColumn2.FieldName = "Select";
            gridViewCheckBoxColumn2.HeaderText = "Select";
            gridViewCheckBoxColumn2.Name = "Select";
            gridViewCheckBoxColumn2.Width = 61;
            gridViewTextBoxColumn4.FieldName = "nameoy";
            gridViewTextBoxColumn4.HeaderText = "Year";
            gridViewTextBoxColumn4.Name = "nameoy";
            gridViewTextBoxColumn4.ReadOnly = true;
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 53;
            gridViewDateTimeColumn1.CustomFormat = "";
            gridViewDateTimeColumn1.FieldName = "date";
            gridViewDateTimeColumn1.FormatString = "{0:MM/dd/yyyy}";
            gridViewDateTimeColumn1.HeaderText = "Date";
            gridViewDateTimeColumn1.Name = "date";
            gridViewDateTimeColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn1.Width = 103;
            gridViewTextBoxColumn5.FieldName = "dayname";
            gridViewTextBoxColumn5.HeaderText = "Day";
            gridViewTextBoxColumn5.Name = "dayname";
            gridViewTextBoxColumn5.ReadOnly = true;
            gridViewTextBoxColumn5.Width = 90;
            gridViewTextBoxColumn6.FieldName = "nameom";
            gridViewTextBoxColumn6.HeaderText = "Month";
            gridViewTextBoxColumn6.Name = "nameom";
            gridViewTextBoxColumn6.ReadOnly = true;
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 56;
            gridViewTextBoxColumn7.FieldName = "shiftname";
            gridViewTextBoxColumn7.HeaderText = "Shift";
            gridViewTextBoxColumn7.Name = "Shift";
            gridViewTextBoxColumn7.ReadOnly = true;
            gridViewTextBoxColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn7.Width = 77;
            gridViewCheckBoxColumn3.FieldName = "dayoff";
            gridViewCheckBoxColumn3.HeaderText = "Day Off";
            gridViewCheckBoxColumn3.Name = "dayoff";
            gridViewCheckBoxColumn3.Width = 65;
            gridViewDateTimeColumn2.FieldName = "shifttimein";
            gridViewDateTimeColumn2.HeaderText = "Time In";
            gridViewDateTimeColumn2.Name = "shifttimein";
            gridViewDateTimeColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn2.Width = 75;
            gridViewDateTimeColumn3.FieldName = "shifttimeout";
            gridViewDateTimeColumn3.HeaderText = "Time Out";
            gridViewDateTimeColumn3.Name = "shifttimeout";
            gridViewDateTimeColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn3.Width = 77;
            this.radGridRoster.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewCheckBoxColumn2,
            gridViewTextBoxColumn4,
            gridViewDateTimeColumn1,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewTextBoxColumn7,
            gridViewCheckBoxColumn3,
            gridViewDateTimeColumn2,
            gridViewDateTimeColumn3});
            this.radGridRoster.MasterTemplate.EnableGrouping = false;
            this.radGridRoster.MasterTemplate.EnableSorting = false;
            this.radGridRoster.MasterTemplate.ShowFilteringRow = false;
            this.radGridRoster.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.radGridRoster.Name = "radGridRoster";
            this.radGridRoster.Size = new System.Drawing.Size(670, 428);
            this.radGridRoster.TabIndex = 33;
            // 
            // chk_AllEmployee
            // 
            this.chk_AllEmployee.Location = new System.Drawing.Point(23, 63);
            this.chk_AllEmployee.Name = "chk_AllEmployee";
            this.chk_AllEmployee.Size = new System.Drawing.Size(66, 18);
            this.chk_AllEmployee.TabIndex = 34;
            this.chk_AllEmployee.Text = "Select All";
            this.chk_AllEmployee.CheckStateChanged += new System.EventHandler(this.radCheckBox1_CheckStateChanged);
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownHeight = 220;
            this.cmbMonth.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbMonth.Location = new System.Drawing.Point(422, 29);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(261, 20);
            this.cmbMonth.TabIndex = 35;
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownHeight = 100;
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.Location = new System.Drawing.Point(502, 57);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(181, 20);
            this.cmbDeparment.TabIndex = 35;
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.radDropDownList2_SelectedIndexChanged);
            // 
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(376, 30);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(40, 18);
            this.radLabel1.TabIndex = 36;
            this.radLabel1.Text = "Month";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(430, 57);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(66, 18);
            this.radLabel2.TabIndex = 36;
            this.radLabel2.Text = "Department";
            // 
            // chk_AllRouster
            // 
            this.chk_AllRouster.Location = new System.Drawing.Point(13, 262);
            this.chk_AllRouster.Name = "chk_AllRouster";
            this.chk_AllRouster.Size = new System.Drawing.Size(66, 18);
            this.chk_AllRouster.TabIndex = 34;
            this.chk_AllRouster.Text = "Select All";
            this.chk_AllRouster.CheckStateChanged += new System.EventHandler(this.radCheckBox1_CheckStateChanged_1);
            // 
            // radButton1
            // 
            this.radButton1.Location = new System.Drawing.Point(627, 258);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new System.Drawing.Size(48, 24);
            this.radButton1.TabIndex = 37;
            this.radButton1.Text = "Clear";
            this.radButton1.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(576, 258);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(48, 24);
            this.btnUpdate.TabIndex = 37;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click_1);
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(78, 262);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(29, 18);
            this.radLabel3.TabIndex = 36;
            this.radLabel3.Text = "Shift";
            // 
            // cmbShift
            // 
            this.cmbShift.DropDownHeight = 80;
            this.cmbShift.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbShift.Location = new System.Drawing.Point(108, 261);
            this.cmbShift.Name = "cmbShift";
            this.cmbShift.Size = new System.Drawing.Size(171, 20);
            this.cmbShift.TabIndex = 35;
            this.cmbShift.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbShift_SelectedIndexChanged);
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(285, 261);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(43, 18);
            this.radLabel4.TabIndex = 36;
            this.radLabel4.Text = "Time In";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(424, 261);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(52, 18);
            this.radLabel5.TabIndex = 36;
            this.radLabel5.Text = "Time Out";
            // 
            // cmbTimeIn
            // 
            this.cmbTimeIn.ClockPosition = Telerik.WinControls.UI.ClockPosition.ClockAboveTables;
            this.cmbTimeIn.Location = new System.Drawing.Point(332, 260);
            this.cmbTimeIn.MaxValue = new System.DateTime(9999, 12, 31, 23, 59, 59, 0);
            this.cmbTimeIn.MinValue = new System.DateTime(((long)(0)));
            this.cmbTimeIn.Name = "cmbTimeIn";
            this.cmbTimeIn.ReadOnly = true;
            this.cmbTimeIn.Size = new System.Drawing.Size(85, 20);
            this.cmbTimeIn.TabIndex = 5;
            this.cmbTimeIn.TabStop = false;
            this.cmbTimeIn.Value = new System.DateTime(2021, 4, 5, 8, 0, 0, 0);
            // 
            // cmbTimeOut
            // 
            this.cmbTimeOut.ClockPosition = Telerik.WinControls.UI.ClockPosition.ClockAboveTables;
            this.cmbTimeOut.Location = new System.Drawing.Point(482, 261);
            this.cmbTimeOut.MaxValue = new System.DateTime(9999, 12, 31, 23, 59, 59, 0);
            this.cmbTimeOut.MinValue = new System.DateTime(((long)(0)));
            this.cmbTimeOut.Name = "cmbTimeOut";
            this.cmbTimeOut.ReadOnly = true;
            this.cmbTimeOut.Size = new System.Drawing.Size(85, 20);
            this.cmbTimeOut.TabIndex = 5;
            this.cmbTimeOut.TabStop = false;
            this.cmbTimeOut.Value = new System.DateTime(2021, 4, 5, 17, 0, 0, 0);
            // 
            // cmbLocationList
            // 
            this.cmbLocationList.DropDownAnimationEasing = Telerik.WinControls.RadEasingType.InElastic;
            this.cmbLocationList.DropDownHeight = 290;
            this.cmbLocationList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocationList.Location = new System.Drawing.Point(285, 57);
            this.cmbLocationList.Name = "cmbLocationList";
            this.cmbLocationList.Size = new System.Drawing.Size(139, 20);
            this.cmbLocationList.TabIndex = 64;
            this.cmbLocationList.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.radDropDownList2_SelectedIndexChanged);
            // 
            // lblloc
            // 
            this.lblloc.Location = new System.Drawing.Point(233, 57);
            this.lblloc.Name = "lblloc";
            this.lblloc.Size = new System.Drawing.Size(49, 18);
            this.lblloc.TabIndex = 37;
            this.lblloc.Text = "Location";
            // 
            // frmRousterUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 722);
            this.Controls.Add(this.lblloc);
            this.Controls.Add(this.cmbLocationList);
            this.Controls.Add(this.cmbTimeOut);
            this.Controls.Add(this.cmbTimeIn);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.radButton1);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbShift);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.chk_AllRouster);
            this.Controls.Add(this.chk_AllEmployee);
            this.Controls.Add(this.radGridRoster);
            this.Controls.Add(this.radGridEmployee);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmRousterUpdate";
            this.Resizable = false;
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.DropShadow;
            this.ShowIcon = false;
            this.Style = MetroFramework.MetroColorStyle.Red;
            this.Text = "Roster Update";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmRousterUpdate_FormClosed);
            this.Load += new System.EventHandler(this.frmRousterUpdate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radGridEmployee.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridRoster.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGridRoster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_AllEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chk_AllRouster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTimeIn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTimeOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocationList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblloc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadGridView radGridEmployee;
        private Telerik.WinControls.UI.RadGridView radGridRoster;
        private Telerik.WinControls.UI.RadCheckBox chk_AllEmployee;
        private Telerik.WinControls.UI.RadDropDownList cmbMonth;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadCheckBox chk_AllRouster;
        private Telerik.WinControls.UI.RadButton radButton1;
        private Telerik.WinControls.UI.RadButton btnUpdate;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadDropDownList cmbShift;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadTimePicker cmbTimeIn;
        private Telerik.WinControls.UI.RadTimePicker cmbTimeOut;
        private Telerik.WinControls.UI.RadDropDownList cmbLocationList;
        private Telerik.WinControls.UI.RadLabel lblloc;
    }
}