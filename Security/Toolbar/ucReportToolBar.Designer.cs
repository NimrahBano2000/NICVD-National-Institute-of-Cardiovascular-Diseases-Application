namespace Security
{
    partial class ucReportToolBar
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStripBTS = new System.Windows.Forms.ToolStrip();
            this.toolbtnPreview = new System.Windows.Forms.ToolStripButton();
            this.toolbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.toolbtnExport = new System.Windows.Forms.ToolStripButton();
            this.toolbtnClear = new System.Windows.Forms.ToolStripButton();
            this.toolbtnExit = new System.Windows.Forms.ToolStripButton();
            this.cmbUserType = new System.Windows.Forms.ToolStripComboBox();
            this.cmbOpeningYear = new System.Windows.Forms.ToolStripComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.toolStripBTS.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripBTS
            // 
            this.toolStripBTS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolbtnPreview,
            this.toolbtnPrint,
            this.toolbtnExport,
            this.toolbtnClear,
            this.toolbtnExit,
            this.cmbUserType,
            this.cmbOpeningYear});
            this.toolStripBTS.Location = new System.Drawing.Point(0, 0);
            this.toolStripBTS.Name = "toolStripBTS";
            this.toolStripBTS.Size = new System.Drawing.Size(392, 27);
            this.toolStripBTS.TabIndex = 39;
            this.toolStripBTS.Text = "toolStrip1";
            // 
            // toolbtnPreview
            // 
            this.toolbtnPreview.Image = global::Security.Properties.Resources.page_preview_icon;
            this.toolbtnPreview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnPreview.Name = "toolbtnPreview";
            this.toolbtnPreview.Size = new System.Drawing.Size(68, 24);
            this.toolbtnPreview.Text = "Preview";
            this.toolbtnPreview.ToolTipText = "Preview (Alt+V)";
            // 
            // toolbtnPrint
            // 
            this.toolbtnPrint.Image = global::Security.Properties.Resources.print_icon3;
            this.toolbtnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnPrint.Name = "toolbtnPrint";
            this.toolbtnPrint.Size = new System.Drawing.Size(52, 24);
            this.toolbtnPrint.Text = "Print";
            this.toolbtnPrint.ToolTipText = "Print (Alt+P)";
            // 
            // toolbtnExport
            // 
            this.toolbtnExport.Image = global::Security.Properties.Resources.export_icon;
            this.toolbtnExport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnExport.Name = "toolbtnExport";
            this.toolbtnExport.Size = new System.Drawing.Size(60, 24);
            this.toolbtnExport.Text = "Export";
            // 
            // toolbtnClear
            // 
            this.toolbtnClear.Image = global::Security.Properties.Resources.Refresh_icon;
            this.toolbtnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnClear.Name = "toolbtnClear";
            this.toolbtnClear.Size = new System.Drawing.Size(54, 24);
            this.toolbtnClear.Text = "Clear";
            this.toolbtnClear.ToolTipText = "Clear (Esc)";
            // 
            // toolbtnExit
            // 
            this.toolbtnExit.Image = global::Security.Properties.Resources.Delete_icon1;
            this.toolbtnExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolbtnExit.Name = "toolbtnExit";
            this.toolbtnExit.Size = new System.Drawing.Size(56, 24);
            this.toolbtnExit.Text = "Close";
            this.toolbtnExit.ToolTipText = "Close (Alt+X)";
            // 
            // cmbUserType
            // 
            this.cmbUserType.AutoSize = false;
            this.cmbUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserType.DropDownWidth = 55;
            this.cmbUserType.Name = "cmbUserType";
            this.cmbUserType.Size = new System.Drawing.Size(60, 23);
            this.cmbUserType.Visible = false;
            // 
            // cmbOpeningYear
            // 
            this.cmbOpeningYear.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cmbOpeningYear.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbOpeningYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOpeningYear.Enabled = false;
            this.cmbOpeningYear.Name = "cmbOpeningYear";
            this.cmbOpeningYear.Size = new System.Drawing.Size(121, 23);
            this.cmbOpeningYear.Visible = false;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(304, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(85, 20);
            this.dateTimePicker1.TabIndex = 40;
            this.dateTimePicker1.Visible = false;
            // 
            // ucReportToolBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.toolStripBTS);
            this.Name = "ucReportToolBar";
            this.Size = new System.Drawing.Size(392, 25);
            this.toolStripBTS.ResumeLayout(false);
            this.toolStripBTS.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ToolStrip toolStripBTS;
        public System.Windows.Forms.ToolStripButton toolbtnPreview;
        public System.Windows.Forms.ToolStripButton toolbtnPrint;
        public System.Windows.Forms.ToolStripButton toolbtnClear;
        public System.Windows.Forms.ToolStripButton toolbtnExit;
        public System.Windows.Forms.ToolStripButton toolbtnExport;
        public System.Windows.Forms.ToolStripComboBox cmbUserType;
        public System.Windows.Forms.DateTimePicker dateTimePicker1;
        public System.Windows.Forms.ToolStripComboBox cmbOpeningYear;
    }
}
