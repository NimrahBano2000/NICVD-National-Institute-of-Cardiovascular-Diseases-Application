
namespace HRMS
{
    partial class frmMasterLeavePolicy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMasterLeavePolicy));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.label30 = new System.Windows.Forms.Label();
            this.cmbEmpType = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbLeave = new Telerik.WinControls.UI.RadDropDownList();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaxDays = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMinDays = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNoAttendance = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.txtTotalDays = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.radLabel8 = new Telerik.WinControls.UI.RadLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtPolicyID = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.cmbLeaveReset = new Telerik.WinControls.UI.RadDropDownList();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPolicyName = new Telerik.WinControls.UI.RadTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBackYear = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.chkFemaleOnly = new Telerik.WinControls.UI.RadCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmpType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMinDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPolicyID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeaveReset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPolicyName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBackYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFemaleOnly)).BeginInit();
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
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label30.Location = new System.Drawing.Point(23, 110);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(82, 13);
            this.label30.TabIndex = 226;
            this.label30.Text = "Employee Type\r\n";
            // 
            // cmbEmpType
            // 
            this.cmbEmpType.DropDownAnimationEnabled = true;
            this.cmbEmpType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbEmpType.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbEmpType.Location = new System.Drawing.Point(111, 106);
            this.cmbEmpType.Name = "cmbEmpType";
            this.cmbEmpType.Size = new System.Drawing.Size(177, 20);
            this.cmbEmpType.TabIndex = 1;
            this.cmbEmpType.ThemeName = "ControlDefault";
            // 
            // cmbLeave
            // 
            this.cmbLeave.DropDownAnimationEnabled = true;
            this.cmbLeave.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLeave.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbLeave.Location = new System.Drawing.Point(111, 149);
            this.cmbLeave.Name = "cmbLeave";
            this.cmbLeave.Size = new System.Drawing.Size(177, 20);
            this.cmbLeave.TabIndex = 2;
            this.cmbLeave.ThemeName = "ControlDefault";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(44, 153);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 226;
            this.label1.Text = "Leave Type\r\n";
            // 
            // txtMaxDays
            // 
            this.txtMaxDays.Location = new System.Drawing.Point(397, 149);
            this.txtMaxDays.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtMaxDays.Name = "txtMaxDays";
            this.txtMaxDays.Size = new System.Drawing.Size(75, 20);
            this.txtMaxDays.TabIndex = 6;
            this.txtMaxDays.TabStop = false;
            this.txtMaxDays.Text = "0";
            this.txtMaxDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxDays.ThemeName = "ControlDefault";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.Location = new System.Drawing.Point(308, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 226;
            this.label2.Text = "Maximum Days";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label3.Location = new System.Drawing.Point(309, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 13);
            this.label3.TabIndex = 226;
            this.label3.Text = "Minimum Days";
            // 
            // txtMinDays
            // 
            this.txtMinDays.Location = new System.Drawing.Point(397, 106);
            this.txtMinDays.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtMinDays.Name = "txtMinDays";
            this.txtMinDays.Size = new System.Drawing.Size(75, 20);
            this.txtMinDays.TabIndex = 5;
            this.txtMinDays.TabStop = false;
            this.txtMinDays.Text = "0";
            this.txtMinDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMinDays.ThemeName = "ControlDefault";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label4.Location = new System.Drawing.Point(293, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 13);
            this.label4.TabIndex = 226;
            this.label4.Text = "No of Attendance";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label5.Location = new System.Drawing.Point(332, 196);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 226;
            this.label5.Text = "Total Days";
            // 
            // txtNoAttendance
            // 
            this.txtNoAttendance.Location = new System.Drawing.Point(397, 232);
            this.txtNoAttendance.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtNoAttendance.Name = "txtNoAttendance";
            this.txtNoAttendance.Size = new System.Drawing.Size(75, 20);
            this.txtNoAttendance.TabIndex = 8;
            this.txtNoAttendance.TabStop = false;
            this.txtNoAttendance.Text = "0";
            this.txtNoAttendance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNoAttendance.ThemeName = "ControlDefault";
            // 
            // txtTotalDays
            // 
            this.txtTotalDays.Location = new System.Drawing.Point(397, 192);
            this.txtTotalDays.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtTotalDays.Name = "txtTotalDays";
            this.txtTotalDays.Size = new System.Drawing.Size(75, 20);
            this.txtTotalDays.TabIndex = 7;
            this.txtTotalDays.TabStop = false;
            this.txtTotalDays.Text = "0";
            this.txtTotalDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTotalDays.ThemeName = "ControlDefault";
            // 
            // radLabel8
            // 
            this.radLabel8.Location = new System.Drawing.Point(311, 46);
            this.radLabel8.Name = "radLabel8";
            this.radLabel8.Size = new System.Drawing.Size(91, 18);
            this.radLabel8.TabIndex = 233;
            this.radLabel8.Text = "Leave Policy No :";
            this.radLabel8.ThemeName = "ControlDefault";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HRMS.Properties.Resources.animated_search;
            this.pictureBox1.Location = new System.Drawing.Point(445, 41);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 232;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // txtPolicyID
            // 
            this.txtPolicyID.Enabled = false;
            this.txtPolicyID.Location = new System.Drawing.Point(402, 45);
            this.txtPolicyID.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtPolicyID.Name = "txtPolicyID";
            this.txtPolicyID.Size = new System.Drawing.Size(42, 20);
            this.txtPolicyID.TabIndex = 0;
            this.txtPolicyID.TabStop = false;
            this.txtPolicyID.Text = "0";
            this.txtPolicyID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPolicyID.ThemeName = "ControlDefault";
            // 
            // cmbLeaveReset
            // 
            this.cmbLeaveReset.DropDownAnimationEnabled = true;
            this.cmbLeaveReset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLeaveReset.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmbLeaveReset.Location = new System.Drawing.Point(111, 188);
            this.cmbLeaveReset.Name = "cmbLeaveReset";
            this.cmbLeaveReset.Size = new System.Drawing.Size(177, 20);
            this.cmbLeaveReset.TabIndex = 3;
            this.cmbLeaveReset.ThemeName = "ControlDefault";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label6.Location = new System.Drawing.Point(15, 192);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 226;
            this.label6.Text = "Leave Resets On";
            // 
            // txtPolicyName
            // 
            this.txtPolicyName.Location = new System.Drawing.Point(88, 45);
            this.txtPolicyName.Name = "txtPolicyName";
            this.txtPolicyName.Size = new System.Drawing.Size(177, 20);
            this.txtPolicyName.TabIndex = 0;
            this.txtPolicyName.ThemeName = "ControlDefault";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label7.Location = new System.Drawing.Point(14, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 13);
            this.label7.TabIndex = 226;
            this.label7.Text = "Policy Name";
            // 
            // radSeparator1
            // 
            this.radSeparator1.Location = new System.Drawing.Point(7, 76);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(478, 10);
            this.radSeparator1.TabIndex = 234;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label8.Location = new System.Drawing.Point(7, 232);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 13);
            this.label8.TabIndex = 226;
            this.label8.Text = "Back Year Allowed";
            // 
            // txtBackYear
            // 
            this.txtBackYear.Location = new System.Drawing.Point(111, 228);
            this.txtBackYear.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtBackYear.Name = "txtBackYear";
            this.txtBackYear.Size = new System.Drawing.Size(75, 20);
            this.txtBackYear.TabIndex = 4;
            this.txtBackYear.TabStop = false;
            this.txtBackYear.Text = "0";
            this.txtBackYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBackYear.ThemeName = "ControlDefault";
            // 
            // chkFemaleOnly
            // 
            this.chkFemaleOnly.Location = new System.Drawing.Point(112, 265);
            this.chkFemaleOnly.Name = "chkFemaleOnly";
            this.chkFemaleOnly.Size = new System.Drawing.Size(136, 18);
            this.chkFemaleOnly.TabIndex = 235;
            this.chkFemaleOnly.Text = "Female Only Allowance";
            this.chkFemaleOnly.ThemeName = "ControlDefault";
            // 
            // frmMasterLeavePolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(494, 300);
            this.Controls.Add(this.chkFemaleOnly);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.txtPolicyName);
            this.Controls.Add(this.radLabel8);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtTotalDays);
            this.Controls.Add(this.txtMinDays);
            this.Controls.Add(this.txtPolicyID);
            this.Controls.Add(this.txtNoAttendance);
            this.Controls.Add(this.txtBackYear);
            this.Controls.Add(this.txtMaxDays);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.cmbLeaveReset);
            this.Controls.Add(this.cmbLeave);
            this.Controls.Add(this.cmbEmpType);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMasterLeavePolicy";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Master Leave Policy";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBinCard_FormClosed);
            this.Load += new System.EventHandler(this.frmBinCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmpType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaxDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMinDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPolicyID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLeaveReset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPolicyName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBackYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkFemaleOnly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private System.Windows.Forms.Label label30;
        private Telerik.WinControls.UI.RadDropDownList cmbEmpType;
        private Telerik.WinControls.UI.RadDropDownList cmbLeave;
        private System.Windows.Forms.Label label1;
        private Telerik.WinControls.UI.RadMaskedEditBox txtMaxDays;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Telerik.WinControls.UI.RadMaskedEditBox txtMinDays;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private Telerik.WinControls.UI.RadMaskedEditBox txtNoAttendance;
        private Telerik.WinControls.UI.RadMaskedEditBox txtTotalDays;
        private Telerik.WinControls.UI.RadLabel radLabel8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Telerik.WinControls.UI.RadMaskedEditBox txtPolicyID;
        private Telerik.WinControls.UI.RadDropDownList cmbLeaveReset;
        private System.Windows.Forms.Label label6;
        private Telerik.WinControls.UI.RadTextBox txtPolicyName;
        private System.Windows.Forms.Label label7;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private System.Windows.Forms.Label label8;
        private Telerik.WinControls.UI.RadMaskedEditBox txtBackYear;
        private Telerik.WinControls.UI.RadCheckBox chkFemaleOnly;
    }
}