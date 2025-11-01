
namespace HRMS
{
    partial class frmLeaveRequest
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeaveRequest));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtRemark = new Telerik.WinControls.UI.RadTextBox();
            this.cbLeaveType = new Telerik.WinControls.UI.RadDropDownList();
            this.dtLeaveTo = new Telerik.WinControls.UI.RadDateTimePicker();
            this.lblLeaveDays = new System.Windows.Forms.Label();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.cbYear = new Telerik.WinControls.UI.RadDropDownList();
            this.dtLeaveFrom = new Telerik.WinControls.UI.RadDateTimePicker();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvLeaves = new Telerik.WinControls.UI.RadGridView();
            this.radSeparator2 = new Telerik.WinControls.UI.RadSeparator();
            this.lblLeaveAllowed = new Telerik.WinControls.UI.RadTextBox();
            this.lblPLEarned = new Telerik.WinControls.UI.RadTextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblPLTaken = new Telerik.WinControls.UI.RadTextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.lblPLBalance = new Telerik.WinControls.UI.RadTextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.lbCLTaken = new Telerik.WinControls.UI.RadTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbBalance = new Telerik.WinControls.UI.RadTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLeaveType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLeaveTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLeaveFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeaveAllowed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLEarned)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLTaken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbCLTaken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbBalance)).BeginInit();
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AliceBlue;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.txtRemark);
            this.panel2.Controls.Add(this.cbLeaveType);
            this.panel2.Controls.Add(this.dtLeaveTo);
            this.panel2.Controls.Add(this.lblLeaveDays);
            this.panel2.Controls.Add(this.lblEmpName);
            this.panel2.Controls.Add(this.cbYear);
            this.panel2.Controls.Add(this.dtLeaveFrom);
            this.panel2.Controls.Add(this.txtEmpID);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Location = new System.Drawing.Point(3, 34);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(281, 403);
            this.panel2.TabIndex = 225;
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(15, 320);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.NullText = "Remarks";
            // 
            // 
            // 
            this.txtRemark.RootElement.StretchVertically = true;
            this.txtRemark.Size = new System.Drawing.Size(246, 67);
            this.txtRemark.TabIndex = 21;
            this.txtRemark.ThemeName = "ControlDefault";
            // 
            // cbLeaveType
            // 
            this.cbLeaveType.DropDownAnimationEnabled = true;
            this.cbLeaveType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbLeaveType.Location = new System.Drawing.Point(115, 168);
            this.cbLeaveType.Name = "cbLeaveType";
            this.cbLeaveType.Size = new System.Drawing.Size(146, 20);
            this.cbLeaveType.TabIndex = 20;
            this.cbLeaveType.ThemeName = "ControlDefault";
            this.cbLeaveType.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbLeaveType_SelectedIndexChanged);
            // 
            // dtLeaveTo
            // 
            this.dtLeaveTo.CalendarSize = new System.Drawing.Size(290, 320);
            this.dtLeaveTo.Location = new System.Drawing.Point(115, 254);
            this.dtLeaveTo.Name = "dtLeaveTo";
            this.dtLeaveTo.Size = new System.Drawing.Size(146, 20);
            this.dtLeaveTo.TabIndex = 16;
            this.dtLeaveTo.TabStop = false;
            this.dtLeaveTo.Text = "Friday, March 31, 2023";
            this.dtLeaveTo.ThemeName = "ControlDefault";
            this.dtLeaveTo.Value = new System.DateTime(2023, 3, 31, 9, 23, 4, 876);
            this.dtLeaveTo.ValueChanged += new System.EventHandler(this.dtLeaveTo_ValueChanged);
            // 
            // lblLeaveDays
            // 
            this.lblLeaveDays.AccessibleDescription = "Dr";
            this.lblLeaveDays.AutoSize = true;
            this.lblLeaveDays.BackColor = System.Drawing.Color.ForestGreen;
            this.lblLeaveDays.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblLeaveDays.ForeColor = System.Drawing.Color.Honeydew;
            this.lblLeaveDays.Location = new System.Drawing.Point(22, 289);
            this.lblLeaveDays.Name = "lblLeaveDays";
            this.lblLeaveDays.Size = new System.Drawing.Size(79, 18);
            this.lblLeaveDays.TabIndex = 0;
            this.lblLeaveDays.Text = "Leave Days";
            this.lblLeaveDays.Visible = false;
            // 
            // lblEmpName
            // 
            this.lblEmpName.AccessibleDescription = "Dr";
            this.lblEmpName.AutoSize = true;
            this.lblEmpName.BackColor = System.Drawing.Color.Teal;
            this.lblEmpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEmpName.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmpName.ForeColor = System.Drawing.Color.Honeydew;
            this.lblEmpName.Location = new System.Drawing.Point(15, 88);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(2, 20);
            this.lblEmpName.TabIndex = 0;
            // 
            // cbYear
            // 
            this.cbYear.DropDownAnimationEnabled = true;
            this.cbYear.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbYear.Location = new System.Drawing.Point(115, 125);
            this.cbYear.Name = "cbYear";
            this.cbYear.Size = new System.Drawing.Size(89, 20);
            this.cbYear.TabIndex = 20;
            this.cbYear.ThemeName = "ControlDefault";
            // 
            // dtLeaveFrom
            // 
            this.dtLeaveFrom.Location = new System.Drawing.Point(115, 211);
            this.dtLeaveFrom.Name = "dtLeaveFrom";
            this.dtLeaveFrom.Size = new System.Drawing.Size(146, 20);
            this.dtLeaveFrom.TabIndex = 16;
            this.dtLeaveFrom.TabStop = false;
            this.dtLeaveFrom.Text = "Friday, March 31, 2023";
            this.dtLeaveFrom.ThemeName = "ControlDefault";
            this.dtLeaveFrom.Value = new System.DateTime(2023, 3, 31, 9, 23, 4, 876);
            this.dtLeaveFrom.ValueChanged += new System.EventHandler(this.dtLeaveFrom_ValueChanged);
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.Azure;
            this.txtEmpID.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.ForeColor = System.Drawing.Color.DodgerBlue;
            this.txtEmpID.Location = new System.Drawing.Point(115, 49);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(89, 26);
            this.txtEmpID.TabIndex = 0;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Trebuchet MS", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(11, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 23);
            this.label5.TabIndex = 3;
            this.label5.Text = "Leave Details :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DarkCyan;
            this.label3.Location = new System.Drawing.Point(21, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 19);
            this.label3.TabIndex = 0;
            this.label3.Text = "Select Year :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DarkCyan;
            this.label2.Location = new System.Drawing.Point(11, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "Employee ID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DarkCyan;
            this.label4.Location = new System.Drawing.Point(21, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Leave Type :";
            // 
            // label11
            // 
            this.label11.AccessibleDescription = "Dr";
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DarkCyan;
            this.label11.Location = new System.Drawing.Point(41, 253);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(64, 19);
            this.label11.TabIndex = 0;
            this.label11.Text = "To Date :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DarkCyan;
            this.label10.Location = new System.Drawing.Point(24, 210);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(81, 19);
            this.label10.TabIndex = 0;
            this.label10.Text = "From Date :";
            // 
            // dgvLeaves
            // 
            this.dgvLeaves.Location = new System.Drawing.Point(290, 36);
            // 
            // 
            // 
            this.dgvLeaves.MasterTemplate.AllowAddNewRow = false;
            this.dgvLeaves.MasterTemplate.AllowColumnReorder = false;
            this.dgvLeaves.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "LeaveType";
            gridViewTextBoxColumn1.HeaderText = "Leave Type";
            gridViewTextBoxColumn1.Name = "LeaveType";
            gridViewTextBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn1.Width = 95;
            gridViewTextBoxColumn2.FieldName = "Startdate";
            gridViewTextBoxColumn2.HeaderText = "Start Date";
            gridViewTextBoxColumn2.Name = "Startdate";
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 95;
            gridViewTextBoxColumn3.FieldName = "Enddate";
            gridViewTextBoxColumn3.HeaderText = "End Date";
            gridViewTextBoxColumn3.Name = "Enddate";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 95;
            gridViewTextBoxColumn4.FieldName = "TotalDays";
            gridViewTextBoxColumn4.HeaderText = "Total Days";
            gridViewTextBoxColumn4.Name = "TotalDays";
            gridViewTextBoxColumn4.Width = 76;
            gridViewTextBoxColumn5.FieldName = "Remarks";
            gridViewTextBoxColumn5.HeaderText = "Remarks";
            gridViewTextBoxColumn5.Name = "Remarks";
            gridViewTextBoxColumn5.Width = 144;
            this.dgvLeaves.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5});
            this.dgvLeaves.MasterTemplate.EnableGrouping = false;
            this.dgvLeaves.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvLeaves.Name = "dgvLeaves";
            this.dgvLeaves.ReadOnly = true;
            this.dgvLeaves.Size = new System.Drawing.Size(522, 306);
            this.dgvLeaves.TabIndex = 226;
            this.dgvLeaves.ThemeName = "ControlDefault";
            // 
            // radSeparator2
            // 
            this.radSeparator2.Location = new System.Drawing.Point(290, 378);
            this.radSeparator2.Name = "radSeparator2";
            this.radSeparator2.Size = new System.Drawing.Size(522, 15);
            this.radSeparator2.TabIndex = 229;
            this.radSeparator2.ThemeName = "ControlDefault";
            // 
            // lblLeaveAllowed
            // 
            this.lblLeaveAllowed.BackColor = System.Drawing.Color.White;
            this.lblLeaveAllowed.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLeaveAllowed.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblLeaveAllowed.Location = new System.Drawing.Point(422, 355);
            this.lblLeaveAllowed.Name = "lblLeaveAllowed";
            this.lblLeaveAllowed.Size = new System.Drawing.Size(37, 23);
            this.lblLeaveAllowed.TabIndex = 230;
            this.lblLeaveAllowed.TabStop = false;
            this.lblLeaveAllowed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lblLeaveAllowed.ThemeName = "ControlDefault";
            // 
            // lblPLEarned
            // 
            this.lblPLEarned.BackColor = System.Drawing.Color.White;
            this.lblPLEarned.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPLEarned.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblPLEarned.Location = new System.Drawing.Point(422, 400);
            this.lblPLEarned.Name = "lblPLEarned";
            this.lblPLEarned.Size = new System.Drawing.Size(37, 23);
            this.lblPLEarned.TabIndex = 231;
            this.lblPLEarned.TabStop = false;
            this.lblPLEarned.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lblPLEarned.ThemeName = "ControlDefault";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.DimGray;
            this.label25.Location = new System.Drawing.Point(297, 402);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(119, 19);
            this.label25.TabIndex = 227;
            this.label25.Text = "Total PL Earned =";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(326, 357);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 19);
            this.label9.TabIndex = 228;
            this.label9.Text = "CL Allowed =";
            // 
            // lblPLTaken
            // 
            this.lblPLTaken.BackColor = System.Drawing.Color.Crimson;
            this.lblPLTaken.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPLTaken.ForeColor = System.Drawing.Color.White;
            this.lblPLTaken.Location = new System.Drawing.Point(598, 400);
            this.lblPLTaken.Name = "lblPLTaken";
            this.lblPLTaken.Size = new System.Drawing.Size(37, 23);
            this.lblPLTaken.TabIndex = 233;
            this.lblPLTaken.TabStop = false;
            this.lblPLTaken.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lblPLTaken.ThemeName = "ControlDefault";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.DimGray;
            this.label19.Location = new System.Drawing.Point(479, 402);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(113, 19);
            this.label19.TabIndex = 232;
            this.label19.Text = "Total PL Taken =";
            // 
            // lblPLBalance
            // 
            this.lblPLBalance.BackColor = System.Drawing.Color.DarkGreen;
            this.lblPLBalance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPLBalance.ForeColor = System.Drawing.Color.White;
            this.lblPLBalance.Location = new System.Drawing.Point(765, 400);
            this.lblPLBalance.Name = "lblPLBalance";
            this.lblPLBalance.Size = new System.Drawing.Size(37, 23);
            this.lblPLBalance.TabIndex = 235;
            this.lblPLBalance.TabStop = false;
            this.lblPLBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lblPLBalance.ThemeName = "ControlDefault";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.DimGray;
            this.label23.Location = new System.Drawing.Point(669, 402);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(90, 19);
            this.label23.TabIndex = 234;
            this.label23.Text = "PL Balance =";
            // 
            // lbCLTaken
            // 
            this.lbCLTaken.BackColor = System.Drawing.Color.Crimson;
            this.lbCLTaken.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbCLTaken.ForeColor = System.Drawing.Color.White;
            this.lbCLTaken.Location = new System.Drawing.Point(598, 355);
            this.lbCLTaken.Name = "lbCLTaken";
            this.lbCLTaken.Size = new System.Drawing.Size(37, 23);
            this.lbCLTaken.TabIndex = 32;
            this.lbCLTaken.TabStop = false;
            this.lbCLTaken.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lbCLTaken.ThemeName = "ControlDefault";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(517, 357);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 19);
            this.label8.TabIndex = 31;
            this.label8.Text = "CL Taken =";
            // 
            // lbBalance
            // 
            this.lbBalance.BackColor = System.Drawing.Color.DarkGreen;
            this.lbBalance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbBalance.ForeColor = System.Drawing.Color.White;
            this.lbBalance.Location = new System.Drawing.Point(765, 355);
            this.lbBalance.Name = "lbBalance";
            this.lbBalance.Size = new System.Drawing.Size(37, 23);
            this.lbBalance.TabIndex = 237;
            this.lbBalance.TabStop = false;
            this.lbBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lbBalance.ThemeName = "ControlDefault";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(672, 357);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(91, 19);
            this.label14.TabIndex = 236;
            this.label14.Text = "CL Balance =";
            // 
            // frmLeaveRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(817, 444);
            this.Controls.Add(this.lbBalance);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.lbCLTaken);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblPLBalance);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.lblPLTaken);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.radSeparator2);
            this.Controls.Add(this.lblLeaveAllowed);
            this.Controls.Add(this.lblPLEarned);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgvLeaves);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLeaveRequest";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Leave Request";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBinCard_FormClosed);
            this.Load += new System.EventHandler(this.frmBinCard_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLeaveType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLeaveTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLeaveFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeaveAllowed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLEarned)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLTaken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblPLBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbCLTaken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lbBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private System.Windows.Forms.Panel panel2;
        private Telerik.WinControls.UI.RadDropDownList cbLeaveType;
        private Telerik.WinControls.UI.RadDateTimePicker dtLeaveTo;
        private Telerik.WinControls.UI.RadDropDownList cbYear;
        private Telerik.WinControls.UI.RadDateTimePicker dtLeaveFrom;
        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLeaveDays;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblEmpName;
        private Telerik.WinControls.UI.RadGridView dgvLeaves;
        private Telerik.WinControls.UI.RadTextBox txtRemark;
        private Telerik.WinControls.UI.RadSeparator radSeparator2;
        private Telerik.WinControls.UI.RadTextBox lblLeaveAllowed;
        private Telerik.WinControls.UI.RadTextBox lblPLEarned;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label9;
        private Telerik.WinControls.UI.RadTextBox lblPLTaken;
        private System.Windows.Forms.Label label19;
        private Telerik.WinControls.UI.RadTextBox lblPLBalance;
        private System.Windows.Forms.Label label23;
        private Telerik.WinControls.UI.RadTextBox lbCLTaken;
        private System.Windows.Forms.Label label8;
        private Telerik.WinControls.UI.RadTextBox lbBalance;
        private System.Windows.Forms.Label label14;
    }
}