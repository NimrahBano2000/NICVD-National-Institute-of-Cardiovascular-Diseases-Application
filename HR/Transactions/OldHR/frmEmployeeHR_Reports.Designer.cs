namespace HRMS
{
    partial class frmEmployeeHR_Reports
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
            Telerik.WinControls.UI.RadListDataItem radListDataItem1 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem2 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem3 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem4 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem5 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem6 = new Telerik.WinControls.UI.RadListDataItem();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.txtEmployeeCode = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.chkPersonal = new Telerik.WinControls.UI.RadCheckBox();
            this.chkQualification = new Telerik.WinControls.UI.RadCheckBox();
            this.chkBeneficiary = new Telerik.WinControls.UI.RadCheckBox();
            this.chkHistory = new Telerik.WinControls.UI.RadCheckBox();
            this.chkDependant = new Telerik.WinControls.UI.RadCheckBox();
            this.radEmpWise = new Telerik.WinControls.UI.RadRadioButton();
            this.radAllEmp = new Telerik.WinControls.UI.RadRadioButton();
            this.cbReportType = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPersonal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkQualification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkBeneficiary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDependant)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radEmpWise)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radAllEmp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbReportType)).BeginInit();
            this.SuspendLayout();
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(272, 135);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(175, 20);
            this.btnShow.TabIndex = 35;
            this.btnShow.Text = "Show Report";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.Enabled = false;
            this.cmbDeparment.Location = new System.Drawing.Point(24, 86);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(224, 20);
            this.cmbDeparment.TabIndex = 34;
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDeparment_SelectedIndexChanged);
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.Enabled = false;
            this.cmbDesignation.Location = new System.Drawing.Point(272, 86);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(175, 20);
            this.cmbDesignation.TabIndex = 33;
            // 
            // txtEmployeeCode
            // 
            this.txtEmployeeCode.Location = new System.Drawing.Point(24, 137);
            this.txtEmployeeCode.MaxLength = 5;
            this.txtEmployeeCode.Name = "txtEmployeeCode";
            this.txtEmployeeCode.Size = new System.Drawing.Size(54, 20);
            this.txtEmployeeCode.TabIndex = 32;
            this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.Location = new System.Drawing.Point(92, 64);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(80, 19);
            this.metroLabel3.TabIndex = 38;
            this.metroLabel3.Text = "Department";
            // 
            // metroLabel7
            // 
            this.metroLabel7.AutoSize = true;
            this.metroLabel7.Location = new System.Drawing.Point(326, 64);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(77, 19);
            this.metroLabel7.TabIndex = 37;
            this.metroLabel7.Text = "Designation";
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(23, 115);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(58, 19);
            this.metroLabel1.TabIndex = 36;
            this.metroLabel1.Text = "Emp No";
            // 
            // chkPersonal
            // 
            this.chkPersonal.Enabled = false;
            this.chkPersonal.Location = new System.Drawing.Point(24, 183);
            this.chkPersonal.Name = "chkPersonal";
            this.chkPersonal.Size = new System.Drawing.Size(125, 18);
            this.chkPersonal.TabIndex = 39;
            this.chkPersonal.Text = "Personal Information";
            // 
            // chkQualification
            // 
            this.chkQualification.Enabled = false;
            this.chkQualification.Location = new System.Drawing.Point(27, 207);
            this.chkQualification.Name = "chkQualification";
            this.chkQualification.Size = new System.Drawing.Size(135, 18);
            this.chkQualification.TabIndex = 39;
            this.chkQualification.Text = "Employee Qualification";
            // 
            // chkBeneficiary
            // 
            this.chkBeneficiary.Enabled = false;
            this.chkBeneficiary.Location = new System.Drawing.Point(191, 183);
            this.chkBeneficiary.Name = "chkBeneficiary";
            this.chkBeneficiary.Size = new System.Drawing.Size(136, 18);
            this.chkBeneficiary.TabIndex = 39;
            this.chkBeneficiary.Text = "Beneficiary Information";
            // 
            // chkHistory
            // 
            this.chkHistory.Enabled = false;
            this.chkHistory.Location = new System.Drawing.Point(194, 207);
            this.chkHistory.Name = "chkHistory";
            this.chkHistory.Size = new System.Drawing.Size(122, 18);
            this.chkHistory.TabIndex = 39;
            this.chkHistory.Text = "Employment History";
            // 
            // chkDependant
            // 
            this.chkDependant.Enabled = false;
            this.chkDependant.Location = new System.Drawing.Point(358, 183);
            this.chkDependant.Name = "chkDependant";
            this.chkDependant.Size = new System.Drawing.Size(138, 18);
            this.chkDependant.TabIndex = 39;
            this.chkDependant.Text = "Dependant Information";
            // 
            // radEmpWise
            // 
            this.radEmpWise.CheckState = System.Windows.Forms.CheckState.Checked;
            this.radEmpWise.Location = new System.Drawing.Point(243, 29);
            this.radEmpWise.Name = "radEmpWise";
            this.radEmpWise.Size = new System.Drawing.Size(96, 18);
            this.radEmpWise.TabIndex = 40;
            this.radEmpWise.Text = "Employee Wise";
            this.radEmpWise.ToggleState = Telerik.WinControls.Enumerations.ToggleState.On;
            // 
            // radAllEmp
            // 
            this.radAllEmp.Location = new System.Drawing.Point(357, 29);
            this.radAllEmp.Name = "radAllEmp";
            this.radAllEmp.Size = new System.Drawing.Size(90, 18);
            this.radAllEmp.TabIndex = 40;
            this.radAllEmp.TabStop = false;
            this.radAllEmp.Text = "All Employees";
            this.radAllEmp.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.radAllEmp_ToggleStateChanged);
            // 
            // cbReportType
            // 
            this.cbReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            radListDataItem1.Text = "Personal Information";
            radListDataItem2.Text = "Blood Relatives Information";
            radListDataItem3.Text = "Dependant Information";
            radListDataItem4.Text = "Employment History";
            radListDataItem5.Text = "Employee Qualification";
            radListDataItem6.Text = "Beneficiary Information";
            this.cbReportType.Items.Add(radListDataItem1);
            this.cbReportType.Items.Add(radListDataItem2);
            this.cbReportType.Items.Add(radListDataItem3);
            this.cbReportType.Items.Add(radListDataItem4);
            this.cbReportType.Items.Add(radListDataItem5);
            this.cbReportType.Items.Add(radListDataItem6);
            this.cbReportType.Location = new System.Drawing.Point(92, 136);
            this.cbReportType.Name = "cbReportType";
            this.cbReportType.Size = new System.Drawing.Size(156, 20);
            this.cbReportType.TabIndex = 34;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(124, 115);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(81, 19);
            this.metroLabel2.TabIndex = 36;
            this.metroLabel2.Text = "Report Type";
            // 
            // frmEmployeeHR_Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(465, 178);
            this.Controls.Add(this.radAllEmp);
            this.Controls.Add(this.radEmpWise);
            this.Controls.Add(this.chkHistory);
            this.Controls.Add(this.chkQualification);
            this.Controls.Add(this.chkDependant);
            this.Controls.Add(this.chkBeneficiary);
            this.Controls.Add(this.chkPersonal);
            this.Controls.Add(this.metroLabel3);
            this.Controls.Add(this.metroLabel7);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.metroLabel1);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cbReportType);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.txtEmployeeCode);
            this.MaximizeBox = false;
            this.Name = "frmEmployeeHR_Reports";
            this.Resizable = false;
            this.Text = "Employee Reports";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EmployeeHR_Reports_FormClosed);
            this.Load += new System.EventHandler(this.EmployeeHR_Reports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPersonal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkQualification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkBeneficiary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkDependant)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radEmpWise)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radAllEmp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbReportType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadButton btnShow;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private Telerik.WinControls.UI.RadTextBox txtEmployeeCode;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private Telerik.WinControls.UI.RadCheckBox chkPersonal;
        private Telerik.WinControls.UI.RadCheckBox chkQualification;
        private Telerik.WinControls.UI.RadCheckBox chkBeneficiary;
        private Telerik.WinControls.UI.RadCheckBox chkHistory;
        private Telerik.WinControls.UI.RadCheckBox chkDependant;
        private Telerik.WinControls.UI.RadRadioButton radEmpWise;
        private Telerik.WinControls.UI.RadRadioButton radAllEmp;
        private Telerik.WinControls.UI.RadDropDownList cbReportType;
        private MetroFramework.Controls.MetroLabel metroLabel2;
    }
}