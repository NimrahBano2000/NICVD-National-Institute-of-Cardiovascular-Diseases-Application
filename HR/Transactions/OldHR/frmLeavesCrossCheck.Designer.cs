namespace HRMS
{
    partial class frmLeavesCrossCheck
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dgvLeavesGrid = new Telerik.WinControls.UI.RadGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.radCalendar = new Telerik.WinControls.UI.RadCalendar();
            this.lblUser = new MetroFramework.Controls.MetroLabel();
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            this.radSaveFileDialog1 = new Telerik.WinControls.UI.RadSaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radCalendar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLeavesGrid
            // 
            this.dgvLeavesGrid.Location = new System.Drawing.Point(23, 104);
            // 
            // 
            // 
            this.dgvLeavesGrid.MasterTemplate.AllowAddNewRow = false;
            this.dgvLeavesGrid.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "EmpID";
            gridViewTextBoxColumn1.HeaderText = "Emp ID";
            gridViewTextBoxColumn1.Name = "EmpID";
            gridViewTextBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn1.Width = 62;
            gridViewTextBoxColumn2.FieldName = "leavetype";
            gridViewTextBoxColumn2.HeaderText = "Leave Type";
            gridViewTextBoxColumn2.Name = "leavetype";
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 99;
            gridViewTextBoxColumn3.AllowFiltering = false;
            gridViewTextBoxColumn3.AllowGroup = false;
            gridViewTextBoxColumn3.AllowHide = false;
            gridViewTextBoxColumn3.AllowNaturalSort = false;
            gridViewTextBoxColumn3.AllowResize = false;
            gridViewTextBoxColumn3.AllowSearching = false;
            gridViewTextBoxColumn3.FieldName = "startdate";
            gridViewTextBoxColumn3.FormatString = "{0:dd - MM - yyyy}";
            gridViewTextBoxColumn3.HeaderText = "Starts";
            gridViewTextBoxColumn3.Name = "startdate";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 100;
            gridViewTextBoxColumn4.AllowFiltering = false;
            gridViewTextBoxColumn4.AllowGroup = false;
            gridViewTextBoxColumn4.AllowHide = false;
            gridViewTextBoxColumn4.AllowNaturalSort = false;
            gridViewTextBoxColumn4.AllowReorder = false;
            gridViewTextBoxColumn4.AllowResize = false;
            gridViewTextBoxColumn4.AllowSearching = false;
            gridViewTextBoxColumn4.AllowSort = false;
            gridViewTextBoxColumn4.FieldName = "enddate";
            gridViewTextBoxColumn4.FormatString = "{0:dd - MM - yyyy}";
            gridViewTextBoxColumn4.HeaderText = "Ends";
            gridViewTextBoxColumn4.Name = "enddate";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 100;
            gridViewTextBoxColumn5.FieldName = "totaldays";
            gridViewTextBoxColumn5.HeaderText = "Days";
            gridViewTextBoxColumn5.Name = "totaldays";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 52;
            this.dgvLeavesGrid.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5});
            this.dgvLeavesGrid.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvLeavesGrid.MasterTemplate.EnableFiltering = true;
            this.dgvLeavesGrid.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvLeavesGrid.Name = "dgvLeavesGrid";
            this.dgvLeavesGrid.ReadOnly = true;
            this.dgvLeavesGrid.ShowGroupPanel = false;
            this.dgvLeavesGrid.Size = new System.Drawing.Size(430, 458);
            this.dgvLeavesGrid.TabIndex = 0;
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = global::HRMS.Properties.Resources.nicvd_logo;
            this.pictureBox1.Location = new System.Drawing.Point(23, 14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(229, 79);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Fax", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(278, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(430, 40);
            this.label1.TabIndex = 7;
            this.label1.Text = "CHECK LEAVES ENTRY";
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.BackColor = System.Drawing.Color.DodgerBlue;
            this.metroLabel1.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.metroLabel1.Location = new System.Drawing.Point(477, 344);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(231, 19);
            this.metroLabel1.Style = MetroFramework.MetroColorStyle.White;
            this.metroLabel1.TabIndex = 10;
            this.metroLabel1.Text = "Select date to check the leaves Entry";
            this.metroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.metroLabel1.Theme = MetroFramework.MetroThemeStyle.Light;
            //this.metroLabel1.UseCustomBackColor = true;
            this.metroLabel1.UseStyleColors = true;
            // 
            // radCalendar
            // 
            this.radCalendar.Location = new System.Drawing.Point(465, 104);
            this.radCalendar.Name = "radCalendar";
            this.radCalendar.Size = new System.Drawing.Size(257, 227);
            this.radCalendar.TabIndex = 11;
            this.radCalendar.SelectionChanged += new System.EventHandler(this.radCalendar_SelectionChanged);
            // 
            // lblUser
            // 
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.DodgerBlue;
            this.lblUser.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblUser.Location = new System.Drawing.Point(24, 572);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(93, 19);
            this.lblUser.Style = MetroFramework.MetroColorStyle.White;
            this.lblUser.TabIndex = 10;
            this.lblUser.Text = "iosjdjfiosdjfs";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //this.lblUser.UseCustomBackColor = true;
            this.lblUser.UseStyleColors = true;
            // 
            // radButton1
            // 
            this.radButton1.Enabled = false;
            this.radButton1.Location = new System.Drawing.Point(477, 375);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new System.Drawing.Size(237, 40);
            this.radButton1.TabIndex = 12;
            this.radButton1.Text = "Export to Excel";
            this.radButton1.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // radSaveFileDialog1
            // 
            this.radSaveFileDialog1.DefaultExt = "xml";
            this.radSaveFileDialog1.RestoreDirectory = true;
            // 
            // frmLeavesCrossCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            //this.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(737, 606);
            this.Controls.Add(this.radButton1);
            this.Controls.Add(this.radCalendar);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.metroLabel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dgvLeavesGrid);
            this.MaximizeBox = false;
            this.Name = "frmLeavesCrossCheck";
            this.Resizable = false;
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            //this.ShadowType = MetroFramework.Forms.MetroFormShadowType.AeroShadow;
            this.ShowIcon = false;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmLeavesCrossCheck_FormClosed);
            this.Load += new System.EventHandler(this.frmLeavesCrossCheck_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radCalendar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dgvLeavesGrid;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private Telerik.WinControls.UI.RadCalendar radCalendar;
        private MetroFramework.Controls.MetroLabel lblUser;
        private Telerik.WinControls.UI.RadButton radButton1;
        private Telerik.WinControls.UI.RadSaveFileDialog radSaveFileDialog1;
    }
}