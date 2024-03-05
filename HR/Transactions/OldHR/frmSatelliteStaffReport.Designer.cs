namespace HRMS
{
    partial class frmSatelliteStaffReport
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
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.txtEmployeeCode = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel3 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel6 = new MetroFramework.Controls.MetroLabel();
            this.cmbLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.cmbGrade = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel7 = new MetroFramework.Controls.MetroLabel();
            this.cmbJobType = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.cmbStatus = new Telerik.WinControls.UI.RadDropDownList();
            this.chkAllEmp = new Telerik.WinControls.UI.RadCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGrade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbJobType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllEmp)).BeginInit();
            this.SuspendLayout();
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(32, 71);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(79, 19);
            this.metroLabel1.TabIndex = 26;
            this.metroLabel1.Text = "Employee #";
            // 
            // txtEmployeeCode
            // 
            this.txtEmployeeCode.Location = new System.Drawing.Point(117, 72);
            this.txtEmployeeCode.MaxLength = 5;
            this.txtEmployeeCode.Name = "txtEmployeeCode";
            this.txtEmployeeCode.Size = new System.Drawing.Size(98, 20);
            this.txtEmployeeCode.TabIndex = 0;
            this.txtEmployeeCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // metroLabel3
            // 
            this.metroLabel3.AutoSize = true;
            this.metroLabel3.Location = new System.Drawing.Point(34, 104);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(80, 19);
            this.metroLabel3.TabIndex = 26;
            this.metroLabel3.Text = "Department";
            // 
            // metroLabel6
            // 
            this.metroLabel6.AutoSize = true;
            this.metroLabel6.Location = new System.Drawing.Point(53, 170);
            this.metroLabel6.Name = "metroLabel6";
            this.metroLabel6.Size = new System.Drawing.Size(58, 19);
            this.metroLabel6.TabIndex = 26;
            this.metroLabel6.Text = "Location";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocation.Location = new System.Drawing.Point(117, 170);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(119, 20);
            this.cmbLocation.TabIndex = 3;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(267, 165);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(110, 24);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "Show Report";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click_1);
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(34, 139);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(77, 19);
            this.metroLabel2.TabIndex = 26;
            this.metroLabel2.Text = "Designation";
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.Location = new System.Drawing.Point(117, 138);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(119, 20);
            this.cmbDesignation.TabIndex = 2;
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(339, 132);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(45, 19);
            this.metroLabel4.TabIndex = 26;
            this.metroLabel4.Text = "Grade";
            // 
            // cmbGrade
            // 
            this.cmbGrade.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbGrade.Location = new System.Drawing.Point(390, 132);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(103, 20);
            this.cmbGrade.TabIndex = 5;
            // 
            // metroLabel7
            // 
            this.metroLabel7.AutoSize = true;
            this.metroLabel7.Location = new System.Drawing.Point(323, 72);
            this.metroLabel7.Name = "metroLabel7";
            this.metroLabel7.Size = new System.Drawing.Size(61, 19);
            this.metroLabel7.TabIndex = 26;
            this.metroLabel7.Text = "Job Type";
            this.metroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbJobType
            // 
            this.cmbJobType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbJobType.Location = new System.Drawing.Point(390, 72);
            this.cmbJobType.Name = "cmbJobType";
            this.cmbJobType.Size = new System.Drawing.Size(103, 20);
            this.cmbJobType.TabIndex = 4;
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDeparment.Location = new System.Drawing.Point(117, 104);
            this.cmbDeparment.Name = "cmbDeparment";
            this.cmbDeparment.Size = new System.Drawing.Size(119, 20);
            this.cmbDeparment.TabIndex = 1;
            this.cmbDeparment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDeparment_SelectedIndexChanged);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(383, 166);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 24);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.Location = new System.Drawing.Point(323, 102);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(68, 19);
            this.metroLabel5.TabIndex = 26;
            this.metroLabel5.Text = "Job Status";
            this.metroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(390, 102);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(103, 20);
            this.cmbStatus.TabIndex = 4;
            // 
            // chkAllEmp
            // 
            this.chkAllEmp.Location = new System.Drawing.Point(403, 37);
            this.chkAllEmp.Name = "chkAllEmp";
            this.chkAllEmp.Size = new System.Drawing.Size(90, 18);
            this.chkAllEmp.TabIndex = 27;
            this.chkAllEmp.Text = "All Employees";
            this.chkAllEmp.ToggleStateChanged += new Telerik.WinControls.UI.StateChangedEventHandler(this.chkAllEmp_ToggleStateChanged);
            // 
            // frmSatelliteStaffReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 213);
            this.Controls.Add(this.chkAllEmp);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbJobType);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.metroLabel5);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.metroLabel7);
            this.Controls.Add(this.txtEmployeeCode);
            this.Controls.Add(this.metroLabel4);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.metroLabel3);
            this.Controls.Add(this.metroLabel6);
            this.Controls.Add(this.metroLabel1);
            this.MaximizeBox = false;
            this.Name = "frmSatelliteStaffReport";
            this.Resizable = false;
            this.Text = "Satellite Staff Report";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmAttandenceReport_FormClosed);
            this.Load += new System.EventHandler(this.FrmAttandenceReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtEmployeeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGrade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbJobType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDeparment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkAllEmp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private Telerik.WinControls.UI.RadTextBox txtEmployeeCode;
        private MetroFramework.Controls.MetroLabel metroLabel3;
        private MetroFramework.Controls.MetroLabel metroLabel6;
        private Telerik.WinControls.UI.RadDropDownList cmbLocation;
        private Telerik.WinControls.UI.RadButton btnShow;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private Telerik.WinControls.UI.RadDropDownList cmbGrade;
        private MetroFramework.Controls.MetroLabel metroLabel7;
        private Telerik.WinControls.UI.RadDropDownList cmbJobType;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadButton btnClear;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private Telerik.WinControls.UI.RadDropDownList cmbStatus;
        private Telerik.WinControls.UI.RadCheckBox chkAllEmp;
    }
}

