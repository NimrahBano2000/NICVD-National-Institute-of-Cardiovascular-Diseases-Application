namespace HRMS
{
    partial class frmDepartmentwiseAttendanceReports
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
            this.lblDesignation = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.lblLeave = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(210, 169);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(88, 13);
            this.lblUserName.TabIndex = 10;
            this.lblUserName.Text = "Employee Name";
            this.lblUserName.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(155, 169);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "User Login";
            this.label6.Visible = false;
            // 
            // cmbMananger
            // 
            this.cmbMananger.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMananger.FormattingEnabled = true;
            this.cmbMananger.Location = new System.Drawing.Point(326, 42);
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
            this.label7.Location = new System.Drawing.Point(261, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Manager";
            this.label7.Visible = false;
            // 
            // llUpdateScreen
            // 
            this.llUpdateScreen.AutoSize = true;
            this.llUpdateScreen.Location = new System.Drawing.Point(3, 179);
            this.llUpdateScreen.Name = "llUpdateScreen";
            this.llUpdateScreen.Size = new System.Drawing.Size(125, 13);
            this.llUpdateScreen.TabIndex = 23;
            this.llUpdateScreen.TabStop = true;
            this.llUpdateScreen.Text = "Rouster Update Screen";
            this.llUpdateScreen.Visible = false;
            this.llUpdateScreen.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llUpdateScreen_LinkClicked);
            // 
            // txtEmployeeCode
            // 
            this.txtEmployeeCode.Location = new System.Drawing.Point(103, 56);
            this.txtEmployeeCode.MaxLength = 5;
            this.txtEmployeeCode.Name = "txtEmployeeCode";
            this.txtEmployeeCode.Size = new System.Drawing.Size(152, 20);
            this.txtEmployeeCode.TabIndex = 28;
            this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cmbLeave
            // 
            this.cmbLeave.DropDownAnimationEnabled = true;
            this.cmbLeave.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLeave.Location = new System.Drawing.Point(348, 161);
            this.cmbLeave.Name = "cmbLeave";
            this.cmbLeave.Size = new System.Drawing.Size(182, 20);
            this.cmbLeave.TabIndex = 29;
            // 
            // dtFrom
            // 
            this.dtFrom.Location = new System.Drawing.Point(103, 91);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(152, 20);
            this.dtFrom.TabIndex = 30;
            this.dtFrom.TabStop = false;
            this.dtFrom.Text = "Wednesday, July 8, 2020";
            this.dtFrom.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            this.dtTo.Location = new System.Drawing.Point(348, 91);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(182, 20);
            this.dtTo.TabIndex = 30;
            this.dtTo.TabStop = false;
            this.dtTo.Text = "Wednesday, July 8, 2020";
            this.dtTo.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownAnimationEnabled = true;
            this.cmbLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocation.Location = new System.Drawing.Point(348, 56);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(182, 20);
            this.cmbLocation.TabIndex = 29;
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownAnimationEnabled = true;
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.Location = new System.Drawing.Point(103, 125);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(152, 20);
            this.cmbDeparment.TabIndex = 29;
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDeparment_SelectedIndexChanged);
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownAnimationEnabled = true;
            this.cmbReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbReportType.Location = new System.Drawing.Point(348, 125);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(182, 20);
            this.cmbReportType.TabIndex = 29;
            this.cmbReportType.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.radDropDownList1_SelectedIndexChanged_1);
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(366, 190);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(164, 24);
            this.btnShow.TabIndex = 31;
            this.btnShow.Text = "Show Report";
            this.btnShow.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownAnimationEnabled = true;
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.Location = new System.Drawing.Point(103, 162);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(152, 20);
            this.cmbDesignation.TabIndex = 29;
            this.cmbDesignation.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDesignation_SelectedIndexChanged);
            // 
            // lblDesignation
            // 
            this.lblDesignation.Location = new System.Drawing.Point(32, 162);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(66, 18);
            this.lblDesignation.TabIndex = 34;
            this.lblDesignation.Text = "Designation";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(32, 126);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(66, 18);
            this.radLabel3.TabIndex = 35;
            this.radLabel3.Text = "Department";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(38, 90);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(59, 18);
            this.radLabel2.TabIndex = 36;
            this.radLabel2.Text = "From Date";
            // 
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(32, 55);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(65, 18);
            this.radLabel1.TabIndex = 37;
            this.radLabel1.Text = "Employee #";
            // 
            // lblLeave
            // 
            this.lblLeave.Location = new System.Drawing.Point(282, 163);
            this.lblLeave.Name = "lblLeave";
            this.lblLeave.Size = new System.Drawing.Size(62, 18);
            this.lblLeave.TabIndex = 38;
            this.lblLeave.Text = "Leave Type";
            // 
            // radLabel7
            // 
            this.radLabel7.Location = new System.Drawing.Point(302, 127);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(40, 18);
            this.radLabel7.TabIndex = 39;
            this.radLabel7.Text = "Report";
            // 
            // radLabel6
            // 
            this.radLabel6.Location = new System.Drawing.Point(297, 91);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(45, 18);
            this.radLabel6.TabIndex = 40;
            this.radLabel6.Text = "To Date";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(295, 57);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(49, 18);
            this.radLabel5.TabIndex = 41;
            this.radLabel5.Text = "Location";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 25);
            this.label1.TabIndex = 42;
            this.label1.Text = "Employee Attendance Report";
            // 
            // frmDepartmentwiseAttendanceReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(542, 226);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLeave);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.radLabel1);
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
            this.Name = "frmDepartmentwiseAttendanceReports";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Employee Attendance Report";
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
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblLeave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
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
        private Telerik.WinControls.UI.RadLabel lblDesignation;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel lblLeave;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private System.Windows.Forms.Label label1;
    }
}

