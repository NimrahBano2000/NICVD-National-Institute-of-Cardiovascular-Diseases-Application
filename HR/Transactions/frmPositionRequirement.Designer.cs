
namespace HRMS
{
    partial class frmPositionRequirement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPositionRequirement));
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.cmbDepartment = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.cmbDesignation = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.txtPositions = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.cmbEmploymentType = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbCertification = new Telerik.WinControls.UI.RadCheckedDropDownList();
            this.cmbDiploma = new Telerik.WinControls.UI.RadCheckedDropDownList();
            this.cmbQualification = new Telerik.WinControls.UI.RadCheckedDropDownList();
            this.radLabel8 = new Telerik.WinControls.UI.RadLabel();
            this.cmbGrade = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel9 = new Telerik.WinControls.UI.RadLabel();
            this.txtCriteria = new Telerik.WinControls.UI.RadTextBox();
            this.chkIsPGPosition = new System.Windows.Forms.CheckBox();
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.picSearchPosition = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPositions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCertification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDiploma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbQualification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGrade)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCriteria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearchPosition)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radSeparator1
            // 
            this.radSeparator1.Location = new System.Drawing.Point(413, 50);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.radSeparator1.Size = new System.Drawing.Size(18, 105);
            this.radSeparator1.TabIndex = 217;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // radLabel3
            // 
            this.radLabel3.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel3.Location = new System.Drawing.Point(12, 50);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(130, 22);
            this.radLabel3.TabIndex = 205;
            this.radLabel3.Text = "Department Name :";
            this.radLabel3.ThemeName = "ControlDefault";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.DropDownAnimationEnabled = true;
            this.cmbDepartment.EnableAlternatingItemColor = true;
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbDepartment.Location = new System.Drawing.Point(148, 50);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(257, 24);
            this.cmbDepartment.TabIndex = 0;
            this.cmbDepartment.ThemeName = "ControlDefault";
            this.cmbDepartment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cmbDepartment_SelectedIndexChanged);
            // 
            // radLabel2
            // 
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel2.Location = new System.Drawing.Point(522, 45);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(191, 22);
            this.radLabel2.TabIndex = 205;
            this.radLabel2.Text = "Lookup Position Requirement";
            this.radLabel2.ThemeName = "ControlDefault";
            // 
            // cmbDesignation
            // 
            this.cmbDesignation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDesignation.DropDownAnimationEnabled = true;
            this.cmbDesignation.EnableAlternatingItemColor = true;
            this.cmbDesignation.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbDesignation.Location = new System.Drawing.Point(148, 86);
            this.cmbDesignation.Name = "cmbDesignation";
            this.cmbDesignation.Size = new System.Drawing.Size(257, 24);
            this.cmbDesignation.TabIndex = 1;
            this.cmbDesignation.ThemeName = "ControlDefault";
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel1.Location = new System.Drawing.Point(42, 263);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(92, 22);
            this.radLabel1.TabIndex = 205;
            this.radLabel1.Text = "Qualification :";
            this.radLabel1.ThemeName = "ControlDefault";
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel4.Location = new System.Drawing.Point(45, 341);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(89, 22);
            this.radLabel4.TabIndex = 205;
            this.radLabel4.Text = "Certification :";
            this.radLabel4.ThemeName = "ControlDefault";
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel5.Location = new System.Drawing.Point(63, 303);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(66, 22);
            this.radLabel5.TabIndex = 205;
            this.radLabel5.Text = "Diploma :";
            this.radLabel5.ThemeName = "ControlDefault";
            // 
            // txtPositions
            // 
            this.txtPositions.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.txtPositions.Location = new System.Drawing.Point(522, 86);
            this.txtPositions.MaxLength = 3;
            this.txtPositions.Name = "txtPositions";
            this.txtPositions.Size = new System.Drawing.Size(73, 24);
            this.txtPositions.TabIndex = 3;
            this.txtPositions.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPositions.ThemeName = "ControlDefault";
            this.txtPositions.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtQuantity_KeyPress);
            // 
            // radLabel6
            // 
            this.radLabel6.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel6.Location = new System.Drawing.Point(447, 78);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(69, 40);
            this.radLabel6.TabIndex = 205;
            this.radLabel6.Text = "No of \r\nPositions :";
            this.radLabel6.ThemeName = "ControlDefault";
            // 
            // radLabel7
            // 
            this.radLabel7.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel7.Location = new System.Drawing.Point(15, 122);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(126, 22);
            this.radLabel7.TabIndex = 205;
            this.radLabel7.Text = "Employment Type :";
            this.radLabel7.ThemeName = "ControlDefault";
            // 
            // cmbEmploymentType
            // 
            this.cmbEmploymentType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmploymentType.DropDownAnimationEnabled = true;
            this.cmbEmploymentType.EnableAlternatingItemColor = true;
            this.cmbEmploymentType.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbEmploymentType.Location = new System.Drawing.Point(148, 122);
            this.cmbEmploymentType.Name = "cmbEmploymentType";
            this.cmbEmploymentType.Size = new System.Drawing.Size(257, 24);
            this.cmbEmploymentType.TabIndex = 2;
            this.cmbEmploymentType.ThemeName = "ControlDefault";
            // 
            // cmbCertification
            // 
            this.cmbCertification.DropDownAnimationEnabled = true;
            this.cmbCertification.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbCertification.Location = new System.Drawing.Point(148, 339);
            this.cmbCertification.Name = "cmbCertification";
            this.cmbCertification.Size = new System.Drawing.Size(607, 20);
            this.cmbCertification.TabIndex = 8;
            this.cmbCertification.ThemeName = "ControlDefault";
            // 
            // cmbDiploma
            // 
            this.cmbDiploma.DropDownAnimationEnabled = true;
            this.cmbDiploma.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbDiploma.Location = new System.Drawing.Point(148, 301);
            this.cmbDiploma.Name = "cmbDiploma";
            this.cmbDiploma.Size = new System.Drawing.Size(607, 20);
            this.cmbDiploma.TabIndex = 7;
            this.cmbDiploma.ThemeName = "ControlDefault";
            // 
            // cmbQualification
            // 
            this.cmbQualification.DropDownAnimationEnabled = true;
            this.cmbQualification.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbQualification.Location = new System.Drawing.Point(148, 263);
            this.cmbQualification.Name = "cmbQualification";
            this.cmbQualification.Size = new System.Drawing.Size(607, 20);
            this.cmbQualification.TabIndex = 6;
            this.cmbQualification.ThemeName = "ControlDefault";
            // 
            // radLabel8
            // 
            this.radLabel8.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel8.Location = new System.Drawing.Point(607, 86);
            this.radLabel8.Name = "radLabel8";
            this.radLabel8.Size = new System.Drawing.Size(51, 22);
            this.radLabel8.TabIndex = 205;
            this.radLabel8.Text = "Grade :";
            this.radLabel8.ThemeName = "ControlDefault";
            // 
            // cmbGrade
            // 
            this.cmbGrade.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGrade.DropDownAnimationEnabled = true;
            this.cmbGrade.EnableAlternatingItemColor = true;
            this.cmbGrade.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.cmbGrade.Location = new System.Drawing.Point(664, 86);
            this.cmbGrade.Name = "cmbGrade";
            this.cmbGrade.Size = new System.Drawing.Size(91, 24);
            this.cmbGrade.TabIndex = 4;
            this.cmbGrade.ThemeName = "ControlDefault";
            // 
            // radLabel9
            // 
            this.radLabel9.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.radLabel9.Location = new System.Drawing.Point(69, 162);
            this.radLabel9.Name = "radLabel9";
            this.radLabel9.Size = new System.Drawing.Size(59, 22);
            this.radLabel9.TabIndex = 205;
            this.radLabel9.Text = "Criteria :";
            this.radLabel9.ThemeName = "ControlDefault";
            // 
            // txtCriteria
            // 
            this.txtCriteria.AcceptsReturn = true;
            this.txtCriteria.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.txtCriteria.Location = new System.Drawing.Point(148, 161);
            this.txtCriteria.MaxLength = 1500;
            this.txtCriteria.Multiline = true;
            this.txtCriteria.Name = "txtCriteria";
            // 
            // 
            // 
            this.txtCriteria.RootElement.StretchVertically = true;
            this.txtCriteria.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCriteria.Size = new System.Drawing.Size(607, 84);
            this.txtCriteria.TabIndex = 5;
            this.txtCriteria.ThemeName = "ControlDefault";
            // 
            // chkIsPGPosition
            // 
            this.chkIsPGPosition.AutoSize = true;
            this.chkIsPGPosition.Enabled = false;
            this.chkIsPGPosition.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.chkIsPGPosition.Location = new System.Drawing.Point(622, 125);
            this.chkIsPGPosition.Name = "chkIsPGPosition";
            this.chkIsPGPosition.Size = new System.Drawing.Size(133, 23);
            this.chkIsPGPosition.TabIndex = 6;
            this.chkIsPGPosition.TabStop = false;
            this.chkIsPGPosition.Text = "Is Position for PG";
            this.chkIsPGPosition.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkIsPGPosition.UseVisualStyleBackColor = true;
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(0, 3);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(874, 27);
            this.pnlUCToolBar.TabIndex = 224;
            // 
            // picSearchPosition
            // 
            this.picSearchPosition.Image = global::HRMS.Properties.Resources.animated_search;
            this.picSearchPosition.Location = new System.Drawing.Point(719, 37);
            this.picSearchPosition.Name = "picSearchPosition";
            this.picSearchPosition.Size = new System.Drawing.Size(36, 33);
            this.picSearchPosition.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearchPosition.TabIndex = 223;
            this.picSearchPosition.TabStop = false;
            this.picSearchPosition.Click += new System.EventHandler(this.picSearchPosition_Click);
            // 
            // frmPositionRequirement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(767, 382);
            this.Controls.Add(this.pnlUCToolBar);
            this.Controls.Add(this.picSearchPosition);
            this.Controls.Add(this.chkIsPGPosition);
            this.Controls.Add(this.cmbQualification);
            this.Controls.Add(this.cmbDiploma);
            this.Controls.Add(this.cmbCertification);
            this.Controls.Add(this.txtCriteria);
            this.Controls.Add(this.txtPositions);
            this.Controls.Add(this.radLabel9);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.cmbGrade);
            this.Controls.Add(this.radLabel8);
            this.Controls.Add(this.cmbEmploymentType);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.cmbDesignation);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.cmbDepartment);
            this.Controls.Add(this.radLabel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPositionRequirement";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Position Requirements";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBinCard_FormClosed);
            this.Load += new System.EventHandler(this.frmBinCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPositions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEmploymentType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbCertification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbDiploma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbQualification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbGrade)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCriteria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearchPosition)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadDropDownList cmbDepartment;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadDropDownList cmbDesignation;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadTextBox txtPositions;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadDropDownList cmbEmploymentType;
        private Telerik.WinControls.UI.RadCheckedDropDownList cmbCertification;
        private Telerik.WinControls.UI.RadCheckedDropDownList cmbDiploma;
        private Telerik.WinControls.UI.RadCheckedDropDownList cmbQualification;
        private Telerik.WinControls.UI.RadLabel radLabel8;
        private Telerik.WinControls.UI.RadDropDownList cmbGrade;
        private Telerik.WinControls.UI.RadLabel radLabel9;
        private Telerik.WinControls.UI.RadTextBox txtCriteria;
        private System.Windows.Forms.CheckBox chkIsPGPosition;
        private System.Windows.Forms.PictureBox picSearchPosition;
        private System.Windows.Forms.Panel pnlUCToolBar;
    }
}