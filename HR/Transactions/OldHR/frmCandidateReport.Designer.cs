namespace HRMS
{
    partial class frmCandidateReport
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
            //this.dsEmployeeAttendance1 = new HRMS.DataSource.dsEmployeeAttendance();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.txtName = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.dtFrom = new Telerik.WinControls.UI.RadDateTimePicker();
            this.dtTo = new Telerik.WinControls.UI.RadDateTimePicker();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.cmbPosition = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.cmbReportType = new Telerik.WinControls.UI.RadDropDownList();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.cmbSubmission = new Telerik.WinControls.UI.RadDropDownList();
            this.lblDesignation = new MetroFramework.Controls.MetroLabel();
            this.txtCNIC = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.cmbAppliedAgainst = new Telerik.WinControls.UI.RadDropDownList();
            this.chkFrom = new Telerik.WinControls.UI.RadCheckBox();
            this.chkTo = new Telerik.WinControls.UI.RadCheckBox();
            this.metroLabel8 = new MetroFramework.Controls.MetroLabel();
            this.cmbDomicile = new Telerik.WinControls.UI.RadDropDownList();
            //((System.ComponentModel.ISupportInitialize)(this.dsEmployeeAttendance1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSubmission)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCNIC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAppliedAgainst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDomicile)).BeginInit();
            this.SuspendLayout();
            // 
            // dsEmployeeAttendance1
            // 
            //this.dsEmployeeAttendance1.DataSetName = "dsEmployeeAttendance";
            //this.dsEmployeeAttendance1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(10, 61);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(45, 19);
            this.metroLabel1.TabIndex = 26;
            this.metroLabel1.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtName.Location = new System.Drawing.Point(135, 64);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            // 
            // 
            // 
            this.txtName.RootElement.ControlBounds = new System.Drawing.Rectangle(135, 64, 100, 20);
            this.txtName.RootElement.StretchVertically = true;
            this.txtName.Size = new System.Drawing.Size(152, 20);
            this.txtName.TabIndex = 28;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(10, 89);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(72, 19);
            this.metroLabel2.TabIndex = 26;
            this.metroLabel2.Text = "From Date";
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.Location = new System.Drawing.Point(9, 113);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(125, 19);
            this.metroLabel3.TabIndex = 26;
            this.metroLabel3.Text = "Applied for Position";
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.Location = new System.Drawing.Point(291, 89);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(53, 19);
            this.metroLabel5.TabIndex = 26;
            this.metroLabel5.Text = "To Date";
            // 
            // dtFrom
            // 
            this.dtFrom.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.dtFrom.Location = new System.Drawing.Point(135, 88);
            this.dtFrom.Name = "dtFrom";
            // 
            // 
            // 
            this.dtFrom.RootElement.ControlBounds = new System.Drawing.Rectangle(135, 88, 164, 20);
            this.dtFrom.RootElement.StretchVertically = true;
            this.dtFrom.Size = new System.Drawing.Size(152, 20);
            this.dtFrom.TabIndex = 30;
            this.dtFrom.TabStop = false;
            this.dtFrom.Text = "Thursday, October 13, 2022";
            this.dtFrom.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            this.dtTo.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.dtTo.Location = new System.Drawing.Point(407, 88);
            this.dtTo.Name = "dtTo";
            // 
            // 
            // 
            this.dtTo.RootElement.ControlBounds = new System.Drawing.Rectangle(407, 88, 164, 20);
            this.dtTo.RootElement.StretchVertically = true;
            this.dtTo.Size = new System.Drawing.Size(158, 20);
            this.dtTo.TabIndex = 30;
            this.dtTo.TabStop = false;
            this.dtTo.Text = "Thursday, October 13, 2022";
            this.dtTo.Value = new System.DateTime(2020, 7, 8, 0, 0, 0, 0);
            // 
            // metroLabel6
            // 
            this.metroLabel6.AutoSize = true;
            this.metroLabel6.Location = new System.Drawing.Point(291, 63);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(40, 19);
            this.metroLabel6.TabIndex = 26;
            this.metroLabel6.Text = "CNIC";
            // 
            // cmbPosition
            // 
            this.cmbPosition.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbPosition.DropDownAnimationEnabled = true;
            this.cmbPosition.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbPosition.Location = new System.Drawing.Point(135, 113);
            this.cmbPosition.Name = "cmbPosition";
            // 
            // 
            // 
            this.cmbPosition.RootElement.ControlBounds = new System.Drawing.Rectangle(135, 113, 125, 20);
            this.cmbPosition.RootElement.StretchVertically = true;
            this.cmbPosition.Size = new System.Drawing.Size(152, 20);
            this.cmbPosition.TabIndex = 29;
            // 
            // metroLabel7
            // 
            this.metroLabel7.AutoSize = true;
            this.metroLabel7.Location = new System.Drawing.Point(10, 139);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(50, 19);
            this.metroLabel7.TabIndex = 26;
            this.metroLabel7.Text = "Report";
            // 
            // cmbReportType
            // 
            this.cmbReportType.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbReportType.DropDownAnimationEnabled = true;
            this.cmbReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbReportType.Location = new System.Drawing.Point(135, 139);
            this.cmbReportType.Name = "cmbReportType";
            // 
            // 
            // 
            this.cmbReportType.RootElement.ControlBounds = new System.Drawing.Rectangle(135, 139, 125, 20);
            this.cmbReportType.RootElement.StretchVertically = true;
            this.cmbReportType.Size = new System.Drawing.Size(152, 20);
            this.cmbReportType.TabIndex = 29;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnShow.Location = new System.Drawing.Point(231, 201);
            this.btnShow.Name = "btnShow";
            // 
            // 
            // 
            this.btnShow.RootElement.ControlBounds = new System.Drawing.Rectangle(231, 201, 110, 24);
            this.btnShow.Size = new System.Drawing.Size(164, 24);
            this.btnShow.TabIndex = 31;
            this.btnShow.Text = "Show Report";
            this.btnShow.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // cmbSubmission
            // 
            this.cmbSubmission.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbSubmission.DropDownAnimationEnabled = true;
            this.cmbSubmission.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbSubmission.Location = new System.Drawing.Point(407, 113);
            this.cmbSubmission.Name = "cmbSubmission";
            // 
            // 
            // 
            this.cmbSubmission.RootElement.ControlBounds = new System.Drawing.Rectangle(407, 113, 125, 20);
            this.cmbSubmission.RootElement.StretchVertically = true;
            this.cmbSubmission.Size = new System.Drawing.Size(158, 20);
            this.cmbSubmission.TabIndex = 29;
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Location = new System.Drawing.Point(291, 113);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(113, 19);
            this.lblDesignation.TabIndex = 26;
            this.lblDesignation.Text = "Submission Mode";
            // 
            // txtCNIC
            // 
            this.txtCNIC.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtCNIC.Location = new System.Drawing.Point(407, 64);
            this.txtCNIC.MaxLength = 20;
            this.txtCNIC.Name = "txtCNIC";
            // 
            // 
            // 
            this.txtCNIC.RootElement.ControlBounds = new System.Drawing.Rectangle(407, 64, 100, 20);
            this.txtCNIC.RootElement.StretchVertically = true;
            this.txtCNIC.Size = new System.Drawing.Size(158, 20);
            this.txtCNIC.TabIndex = 29;
            this.txtCNIC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(10, 169);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(123, 19);
            this.metroLabel4.TabIndex = 32;
            this.metroLabel4.Text = "Applied Against Ad";
            // 
            // cmbAppliedAgainst
            // 
            this.cmbAppliedAgainst.DropDownAnimationEnabled = true;
            this.cmbAppliedAgainst.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbAppliedAgainst.Location = new System.Drawing.Point(135, 167);
            this.cmbAppliedAgainst.Name = "cmbAppliedAgainst";
            this.cmbAppliedAgainst.Size = new System.Drawing.Size(422, 20);
            this.cmbAppliedAgainst.TabIndex = 33;
            // 
            // chkFrom
            // 
            this.chkFrom.Location = new System.Drawing.Point(114, 88);
            this.chkFrom.Name = "chkFrom";
            this.chkFrom.Size = new System.Drawing.Size(15, 15);
            this.chkFrom.TabIndex = 34;
            this.chkFrom.CheckStateChanged += new System.EventHandler(this.chkFrom_CheckStateChanged);
            // 
            // chkTo
            // 
            this.chkTo.Location = new System.Drawing.Point(386, 89);
            this.chkTo.Name = "chkTo";
            this.chkTo.Size = new System.Drawing.Size(15, 15);
            this.chkTo.TabIndex = 35;
            this.chkTo.CheckStateChanged += new System.EventHandler(this.chkTo_CheckStateChanged);
            // 
            // metroLabel8
            // 
            this.metroLabel8.AutoSize = true;
            this.metroLabel8.Location = new System.Drawing.Point(291, 138);
            this.metroLabel8.Name = "metroLabel8";
            this.metroLabel8.Size = new System.Drawing.Size(96, 19);
            this.metroLabel8.TabIndex = 26;
            this.metroLabel8.Text = "Sindh Domicile";
            // 
            // cmbDomicile
            // 
            this.cmbDomicile.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDomicile.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbDomicile.DropDownAnimationEnabled = true;
            this.cmbDomicile.DropDownHeight = 250;
            this.cmbDomicile.EnableAlternatingItemColor = true;
            this.cmbDomicile.Location = new System.Drawing.Point(407, 138);
            this.cmbDomicile.Name = "cmbDomicile";
            // 
            // 
            // 
            this.cmbDomicile.RootElement.ControlBounds = new System.Drawing.Rectangle(407, 138, 125, 20);
            this.cmbDomicile.RootElement.StretchVertically = true;
            this.cmbDomicile.Size = new System.Drawing.Size(158, 20);
            this.cmbDomicile.TabIndex = 29;
            // 
            // frmCandidateReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 248);
            this.Controls.Add(this.chkTo);
            this.Controls.Add(this.chkFrom);
            this.Controls.Add(this.cmbAppliedAgainst);
            this.Controls.Add(this.metroLabel4);
            this.Controls.Add(this.txtCNIC);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.cmbDomicile);
            this.Controls.Add(this.cmbSubmission);
            this.Controls.Add(this.cmbPosition);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.metroLabel3);
            this.Controls.Add(this.metroLabel7);
            this.Controls.Add(this.metroLabel5);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.metroLabel8);
            this.Controls.Add(this.metroLabel6);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.metroLabel1);
            this.MaximizeBox = false;
            this.Name = "frmCandidateReport";
            this.Text = "Candidate Report";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAttandenceReport_FormClosed);
            this.Load += new System.EventHandler(this.FrmAttandenceReport_Load);
            //((System.ComponentModel.ISupportInitialize)(this.dsEmployeeAttendance1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReportType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSubmission)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCNIC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAppliedAgainst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDomicile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //private DataSource.dsEmployeeAttendance dsEmployeeAttendance1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private Telerik.WinControls.UI.RadTextBox txtName;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private Telerik.WinControls.UI.RadDateTimePicker dtFrom;
        private Telerik.WinControls.UI.RadDateTimePicker dtTo;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private Telerik.WinControls.UI.RadDropDownList cmbPosition;
        private Telerik.WinControls.UI.RadDropDownList cmbReportType;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private Telerik.WinControls.UI.RadButton btnShow;
        private Telerik.WinControls.UI.RadDropDownList cmbSubmission;
        private MetroFramework.Controls.MetroLabel lblDesignation;
        private Telerik.WinControls.UI.RadTextBox txtCNIC;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private Telerik.WinControls.UI.RadDropDownList cmbAppliedAgainst;
        private Telerik.WinControls.UI.RadCheckBox chkFrom;
        private Telerik.WinControls.UI.RadCheckBox chkTo;
        private MetroFramework.Controls.MetroLabel metroLabel8;
        private Telerik.WinControls.UI.RadDropDownList cmbDomicile;
    }
}

