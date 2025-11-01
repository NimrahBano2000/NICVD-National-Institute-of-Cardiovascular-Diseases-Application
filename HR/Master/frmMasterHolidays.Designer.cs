namespace HRMS.Master
{
    partial class frmMasterHolidays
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
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.txtHolidayName = new Telerik.WinControls.UI.RadTextBox();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.dtFromDate = new Telerik.WinControls.UI.RadDateTimePicker();
            this.dtToDate = new Telerik.WinControls.UI.RadDateTimePicker();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.cmbLocation = new Telerik.WinControls.UI.RadCheckedDropDownList();
            this.cmbReligion = new Telerik.WinControls.UI.RadCheckedDropDownList();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.radLabel8 = new Telerik.WinControls.UI.RadLabel();
            this.txtTotalDays = new Telerik.WinControls.UI.RadMaskedEditBox();
            this.chkIsLunar = new Telerik.WinControls.UI.RadCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHolidayName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFromDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtToDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReligion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsLunar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 41);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(105, 25);
            this.radLabel1.TabIndex = 61;
            this.radLabel1.Text = "Add Holidays";
            this.radLabel1.ThemeName = "ControlDefault";
            // 
            // radLabel2
            // 
            this.radLabel2.Location = new System.Drawing.Point(41, 214);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(54, 18);
            this.radLabel2.TabIndex = 62;
            this.radLabel2.Text = "Location :";
            this.radLabel2.ThemeName = "ControlDefault";
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(12, 94);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(83, 18);
            this.radLabel3.TabIndex = 62;
            this.radLabel3.Text = "Holiday Name :";
            this.radLabel3.ThemeName = "ControlDefault";
            // 
            // txtHolidayName
            // 
            this.txtHolidayName.Location = new System.Drawing.Point(113, 93);
            this.txtHolidayName.Name = "txtHolidayName";
            this.txtHolidayName.Size = new System.Drawing.Size(162, 20);
            this.txtHolidayName.TabIndex = 0;
            this.txtHolidayName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHolidayName.ThemeName = "ControlDefault";
            // 
            // radSeparator1
            // 
            this.radSeparator1.Location = new System.Drawing.Point(-21, 71);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(490, 10);
            this.radSeparator1.TabIndex = 66;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(-3, 1);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(604, 27);
            this.pnlUCToolBar.TabIndex = 226;
            // 
            // dtFromDate
            // 
            this.dtFromDate.Location = new System.Drawing.Point(113, 133);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.Size = new System.Drawing.Size(162, 20);
            this.dtFromDate.TabIndex = 1;
            this.dtFromDate.TabStop = false;
            this.dtFromDate.Text = "Friday, April 26, 2024";
            this.dtFromDate.ThemeName = "ControlDefault";
            this.dtFromDate.Value = new System.DateTime(2024, 4, 26, 12, 53, 22, 742);
            this.dtFromDate.ValueChanged += new System.EventHandler(this.dtFromDate_ValueChanged);
            // 
            // dtToDate
            // 
            this.dtToDate.CalendarSize = new System.Drawing.Size(290, 320);
            this.dtToDate.Location = new System.Drawing.Point(113, 173);
            this.dtToDate.Name = "dtToDate";
            this.dtToDate.Size = new System.Drawing.Size(162, 20);
            this.dtToDate.TabIndex = 2;
            this.dtToDate.TabStop = false;
            this.dtToDate.Text = "Friday, April 26, 2024";
            this.dtToDate.ThemeName = "ControlDefault";
            this.dtToDate.Value = new System.DateTime(2024, 4, 26, 12, 53, 22, 742);
            this.dtToDate.ValueChanged += new System.EventHandler(this.dtToDate_ValueChanged);
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(31, 134);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(64, 18);
            this.radLabel4.TabIndex = 62;
            this.radLabel4.Text = "From Date :";
            this.radLabel4.ThemeName = "ControlDefault";
            // 
            // radLabel5
            // 
            this.radLabel5.Location = new System.Drawing.Point(44, 174);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(51, 18);
            this.radLabel5.TabIndex = 62;
            this.radLabel5.Text = "To Date :";
            this.radLabel5.ThemeName = "ControlDefault";
            // 
            // radLabel6
            // 
            this.radLabel6.Location = new System.Drawing.Point(43, 254);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(52, 18);
            this.radLabel6.TabIndex = 62;
            this.radLabel6.Text = "Religion :";
            this.radLabel6.ThemeName = "ControlDefault";
            // 
            // radLabel7
            // 
            this.radLabel7.Location = new System.Drawing.Point(282, 94);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(64, 18);
            this.radLabel7.TabIndex = 62;
            this.radLabel7.Text = "Total Days :";
            this.radLabel7.ThemeName = "ControlDefault";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownAnimationEnabled = true;
            this.cmbLocation.DropDownHeight = 120;
            this.cmbLocation.EnableAlternatingItemColor = true;
            this.cmbLocation.Location = new System.Drawing.Point(113, 213);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(292, 20);
            this.cmbLocation.TabIndex = 3;
            this.cmbLocation.ThemeName = "ControlDefault";
            // 
            // cmbReligion
            // 
            this.cmbReligion.DropDownAnimationEnabled = true;
            this.cmbReligion.DropDownHeight = 120;
            this.cmbReligion.EnableAlternatingItemColor = true;
            this.cmbReligion.Location = new System.Drawing.Point(113, 253);
            this.cmbReligion.Name = "cmbReligion";
            this.cmbReligion.Size = new System.Drawing.Size(292, 20);
            this.cmbReligion.TabIndex = 4;
            this.cmbReligion.ThemeName = "ControlDefault";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::HRMS.Properties.Resources.animated_search;
            this.pictureBox1.Location = new System.Drawing.Point(380, 41);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 24);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 229;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // radLabel8
            // 
            this.radLabel8.Location = new System.Drawing.Point(302, 44);
            this.radLabel8.Name = "radLabel8";
            this.radLabel8.Size = new System.Drawing.Size(75, 18);
            this.radLabel8.TabIndex = 62;
            this.radLabel8.Text = "Open Holiday";
            this.radLabel8.ThemeName = "ControlDefault";
            // 
            // txtTotalDays
            // 
            this.txtTotalDays.Location = new System.Drawing.Point(351, 93);
            this.txtTotalDays.Mask = "D";
            this.txtTotalDays.MaskType = Telerik.WinControls.UI.MaskType.Numeric;
            this.txtTotalDays.Name = "txtTotalDays";
            this.txtTotalDays.ReadOnly = true;
            this.txtTotalDays.Size = new System.Drawing.Size(57, 20);
            this.txtTotalDays.TabIndex = 230;
            this.txtTotalDays.TabStop = false;
            this.txtTotalDays.Text = "0";
            this.txtTotalDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTotalDays.ThemeName = "ControlDefault";
            // 
            // chkIsLunar
            // 
            this.chkIsLunar.Location = new System.Drawing.Point(285, 174);
            this.chkIsLunar.Name = "chkIsLunar";
            this.chkIsLunar.Size = new System.Drawing.Size(104, 18);
            this.chkIsLunar.TabIndex = 231;
            this.chkIsLunar.Text = "Is Lunar Ordered";
            this.chkIsLunar.ThemeName = "ControlDefault";
            // 
            // frmMasterHolidays
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(417, 322);
            this.Controls.Add(this.chkIsLunar);
            this.Controls.Add(this.txtTotalDays);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cmbReligion);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.dtToDate);
            this.Controls.Add(this.dtFromDate);
            this.Controls.Add(this.pnlUCToolBar);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.txtHolidayName);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radLabel8);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel1);
            this.MaximizeBox = false;
            this.Name = "frmMasterHolidays";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Holidays | Master Setup";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterHolidays_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterHolidays_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHolidayName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFromDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtToDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbReligion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTotalDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsLunar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadTextBox txtHolidayName;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadDateTimePicker dtFromDate;
        private Telerik.WinControls.UI.RadDateTimePicker dtToDate;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadCheckedDropDownList cmbLocation;
        private Telerik.WinControls.UI.RadCheckedDropDownList cmbReligion;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Telerik.WinControls.UI.RadLabel radLabel8;
        private Telerik.WinControls.UI.RadMaskedEditBox txtTotalDays;
        private Telerik.WinControls.UI.RadCheckBox chkIsLunar;
    }
}