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
            this.txtEmployeeCode = new Telerik.WinControls.UI.RadTextBox();
            this.cmbLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.btnShow = new Telerik.WinControls.UI.RadButton();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbGrade = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbJobType = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbDeparment = new Telerik.WinControls.UI.RadDropDownList();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.cmbStatus = new Telerik.WinControls.UI.RadDropDownList();
            this.chkAllEmp = new Telerik.WinControls.UI.RadCheckBox();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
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
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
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
            // cmbLocation
            // 
            this.cmbLocation.DropDownAnimationEnabled = true;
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
            // cmbDesignation
            // 
            this.cmbDesignation.DropDownAnimationEnabled = true;
            this.cmbDesignation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbDesignation.Location = new System.Drawing.Point(117, 138);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(119, 20);
            this.cmbDesignation.TabIndex = 2;
            // 
            // cmbGrade
            // 
            this.cmbGrade.DropDownAnimationEnabled = true;
            this.cmbGrade.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbGrade.Location = new System.Drawing.Point(390, 132);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(103, 20);
            this.cmbGrade.TabIndex = 5;
            // 
            // cmbJobType
            // 
            this.cmbJobType.DropDownAnimationEnabled = true;
            this.cmbJobType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbJobType.Location = new System.Drawing.Point(390, 72);
            this.cmbJobType.Name = "cmbJobType";
            this.cmbJobType.Size = new System.Drawing.Size(103, 20);
            this.cmbJobType.TabIndex = 4;
            // 
            // cmbDeparment
            // 
            this.cmbDeparment.DropDownAnimationEnabled = true;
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
            // cmbStatus
            // 
            this.cmbStatus.DropDownAnimationEnabled = true;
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
            // radLabel1
            // 
            this.radLabel1.Location = new System.Drawing.Point(49, 72);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(65, 18);
            this.radLabel1.TabIndex = 28;
            this.radLabel1.Text = "Employee #";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(45, 106);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(66, 18);
            this.radLabel2.TabIndex = 28;
            this.radLabel2.Text = "Department";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(45, 140);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(66, 18);
            this.radLabel3.TabIndex = 28;
            this.radLabel3.Text = "Designation";
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(62, 170);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(49, 18);
            this.radLabel4.TabIndex = 28;
            this.radLabel4.Text = "Location";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(327, 104);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(57, 18);
            this.radLabel5.TabIndex = 28;
            this.radLabel5.Text = "Job Status";
            // 
            // radLabel6
            // 
            this.radLabel6.Location = new System.Drawing.Point(327, 74);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(51, 18);
            this.radLabel6.TabIndex = 28;
            this.radLabel6.Text = "Job Type";
            // 
            // radLabel7
            // 
            this.radLabel7.Location = new System.Drawing.Point(348, 134);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(36, 18);
            this.radLabel7.TabIndex = 28;
            this.radLabel7.Text = "Grade";
            // 
            // frmSatelliteStaffReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(516, 213);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.chkAllEmp);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.cmbDeparment);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbJobType);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.txtEmployeeCode);
            this.MaximizeBox = false;
            this.Name = "frmSatelliteStaffReport";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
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
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadTextBox txtEmployeeCode;
        private Telerik.WinControls.UI.RadDropDownList cmbLocation;
        private Telerik.WinControls.UI.RadButton btnShow;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private Telerik.WinControls.UI.RadDropDownList cmbGrade;
        private Telerik.WinControls.UI.RadDropDownList cmbJobType;
        private Telerik.WinControls.UI.RadDropDownList cmbDeparment;
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadDropDownList cmbStatus;
        private Telerik.WinControls.UI.RadCheckBox chkAllEmp;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel7;
    }
}

