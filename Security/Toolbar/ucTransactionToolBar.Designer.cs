namespace Security
{
    partial class ucTransactionToolBar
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnSavenClose = new System.Windows.Forms.ToolStripButton();
            this.btnSavenContinue = new System.Windows.Forms.ToolStripButton();
            this.btnPrint = new System.Windows.Forms.ToolStripButton();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClear = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.btnContinue = new System.Windows.Forms.ToolStripButton();
            this.btnHelp = new System.Windows.Forms.ToolStripButton();
            this.btnUploadFile = new System.Windows.Forms.ToolStripButton();
            this.btnRePrint = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSavenClose,
            this.btnSavenContinue,
            this.btnRePrint,
            this.btnPrint,
            this.btnSave,
            this.btnDelete,
            this.btnClear,
            this.btnClose,
            this.btnContinue,
            this.btnHelp,
            this.btnUploadFile});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(729, 25);
            this.toolStrip1.TabIndex = 22;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnSavenClose
            // 
            this.btnSavenClose.Image = global::Security.Properties.Resources.Apps_evolution_tasks_icon1;
            this.btnSavenClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSavenClose.Name = "btnSavenClose";
            this.btnSavenClose.Size = new System.Drawing.Size(54, 22);
            this.btnSavenClose.Text = "Save ";
            this.btnSavenClose.ToolTipText = "Save  (Alt+W)";
            // 
            // btnSavenContinue
            // 
            this.btnSavenContinue.Image = global::Security.Properties.Resources.export_icon;
            this.btnSavenContinue.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSavenContinue.Name = "btnSavenContinue";
            this.btnSavenContinue.Size = new System.Drawing.Size(126, 22);
            this.btnSavenContinue.Text = "Save and Continue";
            this.btnSavenContinue.ToolTipText = "Save and Continue (Alt+N)";
            this.btnSavenContinue.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Image = global::Security.Properties.Resources.Apps_printer_icon1;
            this.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(102, 22);
            this.btnPrint.Text = "Save and Print";
            this.btnPrint.ToolTipText = "Save and Print (Alt+P)";
            this.btnPrint.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Image = global::Security.Properties.Resources.User_Files_icon;
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(65, 22);
            this.btnSave.Text = "Update";
            this.btnSave.ToolTipText = "Save (Alt+S)";
            // 
            // btnDelete
            // 
            this.btnDelete.Image = global::Security.Properties.Resources.Delete_icon;
            this.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(60, 22);
            this.btnDelete.Text = "Delete";
            this.btnDelete.ToolTipText = "Delete (Alt+D)";
            // 
            // btnClear
            // 
            this.btnClear.Image = global::Security.Properties.Resources.Refresh_icon;
            this.btnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(54, 22);
            this.btnClear.Text = "Clear";
            this.btnClear.ToolTipText = "Clear (Esc)";
            // 
            // btnClose
            // 
            this.btnClose.Image = global::Security.Properties.Resources.Delete_icon1;
            this.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(56, 22);
            this.btnClose.Text = "Close";
            this.btnClose.ToolTipText = "Close (Alt+X)";
            this.btnClose.Visible = false;
            // 
            // btnContinue
            // 
            this.btnContinue.Image = global::Security.Properties.Resources.export_icon;
            this.btnContinue.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(76, 22);
            this.btnContinue.Text = "Continue";
            this.btnContinue.ToolTipText = "Continue (Alt+Z)";
            this.btnContinue.Visible = false;
            // 
            // btnHelp
            // 
            this.btnHelp.Image = global::Security.Properties.Resources.Button_help_icon;
            this.btnHelp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(52, 20);
            this.btnHelp.Text = "Help";
            this.btnHelp.Visible = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // btnUploadFile
            // 
            this.btnUploadFile.Image = global::Security.Properties.Resources.OpenToolStripButton_Image;
            this.btnUploadFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnUploadFile.Name = "btnUploadFile";
            this.btnUploadFile.Size = new System.Drawing.Size(114, 20);
            this.btnUploadFile.Text = "Upload Help File";
            this.btnUploadFile.Visible = false;
            this.btnUploadFile.Click += new System.EventHandler(this.btnUploadFile_Click);
            // 
            // btnRePrint
            // 
            this.btnRePrint.Image = global::Security.Properties.Resources.Apps_printer_icon1;
            this.btnRePrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRePrint.Name = "btnRePrint";
            this.btnRePrint.Size = new System.Drawing.Size(134, 22);
            this.btnRePrint.Text = "Re-Print Documents";
            this.btnRePrint.ToolTipText = "Save and Print (Alt+P)";
            this.btnRePrint.Visible = false;
            // 
            // ucTransactionToolBar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.toolStrip1);
            this.Name = "ucTransactionToolBar";
            this.Size = new System.Drawing.Size(729, 25);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ucTransactionToolBar_KeyDown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ToolStrip toolStrip1;
        public System.Windows.Forms.ToolStripButton btnSavenClose;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnClear;
        public System.Windows.Forms.ToolStripButton btnClose;
        public System.Windows.Forms.ToolStripButton btnPrint;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnSavenContinue;
        public System.Windows.Forms.ToolStripButton btnContinue;
        public System.Windows.Forms.ToolStripButton btnHelp;
        public System.Windows.Forms.ToolStripButton btnUploadFile;
        public System.Windows.Forms.ToolStripButton btnRePrint;
    }
}
