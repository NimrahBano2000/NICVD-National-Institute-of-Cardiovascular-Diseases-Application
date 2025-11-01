namespace HRMS
{
    partial class FrmAttendanceReport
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
            this.lblUserName = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbMananger = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.llUpdateScreen = new System.Windows.Forms.LinkLabel();
            this.txtEmployeeCode = new Telerik.WinControls.UI.RadTextBox();
            this.cmbLeave = new Telerik.WinControls.UI.RadDropDownList();
            this.dtFrom = new Telerik.WinControls.UI.RadDateTimePicker();
            this.dtTo = new Telerik.WinControls.UI.RadDateTimePicker();
            this.cmbLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbReportType = new Telerik.WinControls.UI.RadDropDownList();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.label1 = new System.Windows.Forms.Label();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.lblDesignation = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.lblLeave = new Telerik.WinControls.UI.RadLabel();
            this.cmbOrganization = new System.Windows.Forms.ComboBox();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(222, 57);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(135, 23);
            this.lblUserName.TabIndex = 10;
            this.lblUserName.Text = "Employee Name";
            this.lblUserName.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(154, 57);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 23);
            this.label6.TabIndex = 17;
            this.label6.Text = "User Login";
            this.label6.Visible = false;
            // 
            // cmbMananger
            // 
            this.cmbMananger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMananger.FormattingEnabled = true;
            this.cmbMananger.Location = new System.Drawing.Point(492, 46);
            this.cmbMananger.Name = "cmbMananger";
            this.cmbMananger.Size = new System.Drawing.Size(143, 28);
            this.cmbMananger.TabIndex = 18;
            this.cmbMananger.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(404, 54);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 23);
            this.label7.TabIndex = 19;
            this.label7.Text = "Manager";
            this.label7.Visible = false;
            // 
            // llUpdateScreen
            // 
            this.llUpdateScreen.AutoSize = true;
            this.llUpdateScreen.Location = new System.Drawing.Point(23, 52);
            this.llUpdateScreen.Name = "llUpdateScreen";
            this.llUpdateScreen.Size = new System.Drawing.Size(185, 23);
            this.llUpdateScreen.TabIndex = 23;
            this.llUpdateScreen.TabStop = true;
            this.llUpdateScreen.Text = "Rouster Update Screen";
            this.llUpdateScreen.Visible = false;
            // 
            // txtEmployeeCode
            // 
            this.txtEmployeeCode.Location = new System.Drawing.Point(182, 129);
            this.txtEmployeeCode.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.txtEmployeeCode.MaxLength = 5;
            this.txtEmployeeCode.Name = "txtEmployeeCode";
            this.txtEmployeeCode.Size = new System.Drawing.Size(320, 31);
            this.txtEmployeeCode.TabIndex = 28;
            this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmployeeCode.ThemeName = "ControlDefault";
            // 
            // cmbLeave
            // 
            this.cmbLeave.DropDownAnimationEnabled = true;
            this.cmbLeave.DropDownHeight = 359;
            this.cmbLeave.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLeave.ItemHeight = 62;
            this.cmbLeave.Location = new System.Drawing.Point(738, 328);
            this.cmbLeave.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.cmbLeave.Name = "cmbLeave";
            this.cmbLeave.Size = new System.Drawing.Size(320, 30);
            this.cmbLeave.TabIndex = 29;
            this.cmbLeave.ThemeName = "ControlDefault";
            // 
            // dtFrom
            // 
            this.dtFrom.Location = new System.Drawing.Point(182, 196);
            this.dtFrom.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(320, 31);
            this.dtFrom.TabIndex = 30;
            this.dtFrom.TabStop = false;
            this.dtFrom.Text = "Wednesday, July 8, 2020";
            this.dtFrom.ThemeName = "ControlDefault";
            this.dtFrom.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            this.dtTo.Location = new System.Drawing.Point(738, 196);
            this.dtTo.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(320, 31);
            this.dtTo.TabIndex = 30;
            this.dtTo.TabStop = false;
            this.dtTo.Text = "Wednesday, July 8, 2020";
            this.dtTo.ThemeName = "ControlDefault";
            this.dtTo.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownAnimationEnabled = true;
            this.cmbLocation.DropDownHeight = 359;
            this.cmbLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocation.ItemHeight = 62;
            this.cmbLocation.Location = new System.Drawing.Point(738, 129);
            this.cmbLocation.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(320, 30);
            this.cmbLocation.TabIndex = 29;
            this.cmbLocation.ThemeName = "ControlDefault";
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownAnimationEnabled = true;
            this.cmbDeparment.DropDownHeight = 359;
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.ItemHeight = 62;
            this.cmbDeparment.Location = new System.Drawing.Point(182, 262);
            this.cmbDeparment.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(320, 30);
            this.cmbDeparment.TabIndex = 29;
            this.cmbDeparment.ThemeName = "ControlDefault";
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDeparment_SelectedIndexChanged);
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownAnimationEnabled = true;
            this.cmbReportType.DropDownHeight = 359;
            this.cmbReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbReportType.ItemHeight = 62;
            this.cmbReportType.Location = new System.Drawing.Point(738, 262);
            this.cmbReportType.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(320, 30);
            this.cmbReportType.TabIndex = 29;
            this.cmbReportType.ThemeName = "ControlDefault";
            this.cmbReportType.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.radDropDownList1_SelectedIndexChanged_1);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(610, 396);
            this.btnShow.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(447, 57);
            this.btnShow.TabIndex = 31;
            this.btnShow.Text = "Show Report";
            this.btnShow.ThemeName = "ControlDefault";
            this.btnShow.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownAnimationEnabled = true;
            this.cmbDesignation.DropDownHeight = 359;
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.ItemHeight = 62;
            this.cmbDesignation.Location = new System.Drawing.Point(182, 328);
            this.cmbDesignation.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(320, 30);
            this.cmbDesignation.TabIndex = 29;
            this.cmbDesignation.ThemeName = "ControlDefault";
            this.cmbDesignation.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDesignation_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(351, 36);
            this.label1.TabIndex = 32;
            this.label1.Text = "Employee Attendance Report";
            // 
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(39, 130);
            this.radLabel1.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(98, 28);
            this.radLabel1.TabIndex = 33;
            this.radLabel1.Text = "Employee #";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(39, 198);
            this.radLabel2.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(89, 28);
            this.radLabel2.TabIndex = 33;
            this.radLabel2.Text = "From Date";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(39, 264);
            this.radLabel3.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(100, 28);
            this.radLabel3.TabIndex = 33;
            this.radLabel3.Text = "Department";
            // 
            // lblDesignation
            // 
            this.lblDesignation.Location = new System.Drawing.Point(39, 330);
            this.lblDesignation.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(100, 28);
            this.lblDesignation.TabIndex = 33;
            this.lblDesignation.Text = "Designation";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(610, 130);
            this.radLabel5.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(74, 28);
            this.radLabel5.TabIndex = 33;
            this.radLabel5.Text = "Location";
            // 
            // radLabel6
            // 
            this.radLabel6.Location = new System.Drawing.Point(610, 198);
            this.radLabel6.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(69, 28);
            this.radLabel6.TabIndex = 33;
            this.radLabel6.Text = "To Date";
            // 
            // radLabel7
            // 
            this.radLabel7.Location = new System.Drawing.Point(610, 264);
            this.radLabel7.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(61, 28);
            this.radLabel7.TabIndex = 33;
            this.radLabel7.Text = "Report";
            // 
            // lblLeave
            // 
            this.lblLeave.Location = new System.Drawing.Point(610, 330);
            this.lblLeave.Margin = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.lblLeave.Name = "lblLeave";
            this.lblLeave.Size = new System.Drawing.Size(93, 28);
            this.lblLeave.TabIndex = 33;
            this.lblLeave.Text = "Leave Type";
            // 
            // cmbOrganization
            // 
            this.cmbOrganization.Enabled = false;
            this.cmbOrganization.FormattingEnabled = true;
            this.cmbOrganization.Location = new System.Drawing.Point(121, 263);
            this.cmbOrganization.Margin = new System.Windows.Forms.Padding(6);
            this.cmbOrganization.Name = "cmbOrganization";
            this.cmbOrganization.Size = new System.Drawing.Size(213, 28);
            this.cmbOrganization.TabIndex = 34;
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(39, 396);
            this.radLabel4.Margin = new System.Windows.Forms.Padding(21, 21, 21, 21);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(107, 28);
            this.radLabel4.TabIndex = 36;
            this.radLabel4.Text = "Organization";
            // 
            // FrmAttendanceReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(724, 330);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.cmbOrganization);
            this.Controls.Add(this.lblLeave);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.cmbLeave);
            this.Controls.Add(this.txtEmployeeCode);
            this.Controls.Add(this.llUpdateScreen);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbMananger);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblUserName);
            this.MaximizeBox = false;
            this.Name = "FrmAttendanceReport";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Employee Attendance Report";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAttandenceReport_FormClosed);
            this.Load += new System.EventHandler(this.FrmAttandenceReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbMananger;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel llUpdateScreen;
        private Telerik.WinControls.UI.RadTextBox txtEmployeeCode;
        private Telerik.WinControls.UI.RadDropDownList cmbLeave;
        private Telerik.WinControls.UI.RadDateTimePicker dtFrom;
        private Telerik.WinControls.UI.RadDateTimePicker dtTo;
        private Telerik.WinControls.UI.RadDropDownList cmbLocation;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadDropDownList cmbReportType;
        private Telerik.WinControls.UI.RadButton btnShow;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private System.Windows.Forms.Label label1;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel lblDesignation;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadLabel lblLeave;
        private System.Windows.Forms.ComboBox cmbOrganization;
        private Telerik.WinControls.UI.RadLabel radLabel4;
    }
}

