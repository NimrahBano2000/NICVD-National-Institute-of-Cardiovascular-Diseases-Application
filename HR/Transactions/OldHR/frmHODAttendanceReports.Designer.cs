namespace HRMS
{
    partial class frmHODAttendanceReports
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
            this.dsEmployeeAttendance1 = new HRMS.DataSource.dsEmployeeAttendance();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.txtEmployeeCode = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.lblLeave = new MetroFramework.Controls.MetroLabel();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.cmbLeave = new Telerik.WinControls.UI.RadDropDownList();
            this.dtFrom = new Telerik.WinControls.UI.RadDateTimePicker();
            this.dtTo = new Telerik.WinControls.UI.RadDateTimePicker();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.cmbLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.cmbReportType = new Telerik.WinControls.UI.RadDropDownList();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.lblDesignation = new MetroFramework.Controls.MetroLabel();
            this.cmbHOD = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dsEmployeeAttendance1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHOD)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(230, 239);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(84, 13);
            this.lblUserName.TabIndex = 10;
            this.lblUserName.Text = "Employee Name";
            this.lblUserName.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(174, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "User Login";
            this.label6.Visible = false;
            // 
            // cmbMananger
            // 
            this.cmbMananger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMananger.FormattingEnabled = true;
            this.cmbMananger.Location = new System.Drawing.Point(346, 49);
            this.cmbMananger.Name = "cmbMananger";
            this.cmbMananger.Size = new System.Drawing.Size(143, 21);
            this.cmbMananger.TabIndex = 18;
            this.cmbMananger.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(281, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Manager";
            this.label7.Visible = false;
            // 
            // llUpdateScreen
            // 
            this.llUpdateScreen.AutoSize = true;
            this.llUpdateScreen.Location = new System.Drawing.Point(23, 236);
            this.llUpdateScreen.Name = "llUpdateScreen";
            this.llUpdateScreen.Size = new System.Drawing.Size(119, 13);
            this.llUpdateScreen.TabIndex = 23;
            this.llUpdateScreen.TabStop = true;
            this.llUpdateScreen.Text = "Rouster Update Screen";
            this.llUpdateScreen.Visible = false;
            this.llUpdateScreen.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llUpdateScreen_LinkClicked);
            // 
            // dsEmployeeAttendance1
            // 
            this.dsEmployeeAttendance1.DataSetName = "dsEmployeeAttendance";
            this.dsEmployeeAttendance1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(27, 62);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(79, 19);
            this.metroLabel1.TabIndex = 26;
            this.metroLabel1.Text = "Employee #";
            // 
            // txtEmployeeCode
            // 
            this.txtEmployeeCode.Location = new System.Drawing.Point(123, 63);
            this.txtEmployeeCode.MaxLength = 5;
            this.txtEmployeeCode.Name = "txtEmployeeCode";
            this.txtEmployeeCode.Size = new System.Drawing.Size(152, 20);
            this.txtEmployeeCode.TabIndex = 28;
            this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(27, 99);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(72, 19);
            this.metroLabel2.TabIndex = 26;
            this.metroLabel2.Text = "From Date";
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.Location = new System.Drawing.Point(27, 63);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(80, 19);
            this.metroLabel3.TabIndex = 26;
            this.metroLabel3.Text = "Department";
            // 
            // lblLeave
            // 
            this.lblLeave.AutoSize = true;
            this.lblLeave.Location = new System.Drawing.Point(292, 168);
            this.lblLeave.Name = "lblLeave";
            this.lblLeave.Size = new System.Drawing.Size(73, 19);
            this.lblLeave.TabIndex = 26;
            this.lblLeave.Text = "Leave Type";
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.Location = new System.Drawing.Point(292, 98);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(53, 19);
            this.metroLabel5.TabIndex = 26;
            this.metroLabel5.Text = "To Date";
            // 
            // cmbLeave
            // 
            this.cmbLeave.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLeave.Location = new System.Drawing.Point(370, 168);
            this.cmbLeave.Name = "cmbLeave";
            this.cmbLeave.Size = new System.Drawing.Size(188, 20);
            this.cmbLeave.TabIndex = 29;
            // 
            // dtFrom
            // 
            this.dtFrom.Location = new System.Drawing.Point(123, 98);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(152, 20);
            this.dtFrom.TabIndex = 30;
            this.dtFrom.TabStop = false;
            this.dtFrom.Text = "Wednesday, July 8, 2020";
            this.dtFrom.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            this.dtTo.Location = new System.Drawing.Point(368, 98);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(182, 20);
            this.dtTo.TabIndex = 30;
            this.dtTo.TabStop = false;
            this.dtTo.Text = "Wednesday, July 8, 2020";
            this.dtTo.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // metroLabel6
            // 
            this.metroLabel6.AutoSize = true;
            this.metroLabel6.Location = new System.Drawing.Point(292, 62);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(58, 19);
            this.metroLabel6.TabIndex = 26;
            this.metroLabel6.Text = "Location";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocation.Location = new System.Drawing.Point(370, 63);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(182, 20);
            this.cmbLocation.TabIndex = 29;
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.Location = new System.Drawing.Point(123, 63);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(152, 20);
            this.cmbDeparment.TabIndex = 29;
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDeparment_SelectedIndexChanged);
            // 
            // metroLabel7
            // 
            this.metroLabel7.AutoSize = true;
            this.metroLabel7.Location = new System.Drawing.Point(292, 132);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(50, 19);
            this.metroLabel7.TabIndex = 26;
            this.metroLabel7.Text = "Report";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbReportType.Location = new System.Drawing.Point(368, 132);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(190, 20);
            this.cmbReportType.TabIndex = 29;
            this.cmbReportType.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.radDropDownList1_SelectedIndexChanged_1);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(394, 194);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(164, 24);
            this.btnShow.TabIndex = 31;
            this.btnShow.Text = "Show Report";
            this.btnShow.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.Location = new System.Drawing.Point(122, 168);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(152, 20);
            this.cmbDesignation.TabIndex = 29;
            this.cmbDesignation.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDesignation_SelectedIndexChanged);
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Location = new System.Drawing.Point(27, 168);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(77, 19);
            this.lblDesignation.TabIndex = 26;
            this.lblDesignation.Text = "Designation";
            // 
            // cmbHOD
            // 
            this.cmbHOD.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbHOD.Location = new System.Drawing.Point(123, 132);
            this.cmbHOD.Name = "cmbHOD";
            this.cmbHOD.Size = new System.Drawing.Size(152, 20);
            this.cmbHOD.TabIndex = 33;
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(27, 132);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(38, 19);
            this.metroLabel4.TabIndex = 34;
            this.metroLabel4.Text = "HOD";
            // 
            // frmHODAttendanceReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 226);
            this.Controls.Add(this.metroLabel4);
            this.Controls.Add(this.cmbHOD);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.cmbLeave);
            this.Controls.Add(this.txtEmployeeCode);
            this.Controls.Add(this.metroLabel3);
            this.Controls.Add(this.metroLabel7);
            this.Controls.Add(this.metroLabel5);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.lblLeave);
            this.Controls.Add(this.metroLabel6);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.metroLabel1);
            this.Controls.Add(this.llUpdateScreen);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbMananger);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblUserName);
            this.MaximizeBox = false;
            this.Name = "frmHODAttendanceReports";
            this.Text = "Employee Attendance Report";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAttandenceReport_FormClosed);
            this.Load += new System.EventHandler(this.FrmAttandenceReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dsEmployeeAttendance1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHOD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbMananger;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel llUpdateScreen;
        private DataSource.dsEmployeeAttendance dsEmployeeAttendance1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private Telerik.WinControls.UI.RadTextBox txtEmployeeCode;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel lblLeave;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private Telerik.WinControls.UI.RadDropDownList cmbLeave;
        private Telerik.WinControls.UI.RadDateTimePicker dtFrom;
        private Telerik.WinControls.UI.RadDateTimePicker dtTo;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private Telerik.WinControls.UI.RadDropDownList cmbLocation;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadDropDownList cmbReportType;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private Telerik.WinControls.UI.RadButton btnShow;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private MetroFramework.Controls.MetroLabel lblDesignation;
        private Telerik.WinControls.UI.RadDropDownList cmbHOD;
        private MetroFramework.Controls.MetroLabel metroLabel4;
    }
}

