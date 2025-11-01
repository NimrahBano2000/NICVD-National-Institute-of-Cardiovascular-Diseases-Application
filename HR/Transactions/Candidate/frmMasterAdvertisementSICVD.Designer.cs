namespace HRMS
{
    partial class frmMasterAdvertisementSICVD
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
            this.components = new System.ComponentModel.Container();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMasterAdvertisementSICVD));
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.txtID = new Telerik.WinControls.UI.RadTextBox();
            this.txtName = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel5 = new System.Windows.Forms.Label();
            this.metroLabel4 = new System.Windows.Forms.Label();
            this.metroLabel2 = new System.Windows.Forms.Label();
            this.txtRemarks = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel9 = new System.Windows.Forms.Label();
            this.btnUpdate = new Telerik.WinControls.UI.RadButton();
            this.chkIsTransactional = new System.Windows.Forms.Panel();
            this.metroLabel8 = new System.Windows.Forms.Label();
            this.dtEndDate = new Telerik.WinControls.UI.RadDateTimePicker();
            this.dtStartDate = new Telerik.WinControls.UI.RadDateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvAdvertisement = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            this.chkIsTransactional.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtEndDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtStartDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvertisement)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvertisement.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(360, 149);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(109, 23);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(130, 149);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 23);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Create Ad";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.AliceBlue;
            this.txtID.Location = new System.Drawing.Point(114, 12);
            this.txtID.MaxLength = 5;
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(32, 24);
            this.txtID.TabIndex = 0;
            this.txtID.TabStop = false;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtID.Validated += new System.EventHandler(this.txtD_Validated);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(114, 38);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(392, 24);
            this.txtName.TabIndex = 0;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.Location = new System.Drawing.Point(21, 17);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(34, 13);
            this.metroLabel5.TabIndex = 11;
            this.metroLabel5.Text = "Ad  #";
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(20, 65);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(58, 13);
            this.metroLabel4.TabIndex = 14;
            this.metroLabel4.Text = "Start Date";
            this.metroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(20, 41);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(66, 13);
            this.metroLabel2.TabIndex = 13;
            this.metroLabel2.Text = "Description";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(111, 88);
            this.txtRemarks.MaxLength = 100;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            // 
            // 
            // 
            this.txtRemarks.RootElement.StretchVertically = true;
            this.txtRemarks.Size = new System.Drawing.Size(395, 55);
            this.txtRemarks.TabIndex = 8;
            // 
            // metroLabel9
            // 
            this.metroLabel9.AutoSize = true;
            this.metroLabel9.Location = new System.Drawing.Point(20, 90);
            this.metroLabel9.Name = "metroLabel9";
            this.metroLabel9.Size = new System.Drawing.Size(50, 13);
            this.metroLabel9.TabIndex = 20;
            this.metroLabel9.Text = "Remarks";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Location = new System.Drawing.Point(245, 149);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(109, 23);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update Ad";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // chkIsTransactional
            // 
            this.chkIsTransactional.Controls.Add(this.metroLabel8);
            this.chkIsTransactional.Controls.Add(this.dtEndDate);
            this.chkIsTransactional.Controls.Add(this.dtStartDate);
            this.chkIsTransactional.Controls.Add(this.pictureBox1);
            this.chkIsTransactional.Controls.Add(this.txtRemarks);
            this.chkIsTransactional.Controls.Add(this.btnUpdate);
            this.chkIsTransactional.Controls.Add(this.txtID);
            this.chkIsTransactional.Controls.Add(this.metroLabel9);
            this.chkIsTransactional.Controls.Add(this.metroLabel2);
            this.chkIsTransactional.Controls.Add(this.metroLabel4);
            this.chkIsTransactional.Controls.Add(this.metroLabel5);
            this.chkIsTransactional.Controls.Add(this.txtName);
            this.chkIsTransactional.Controls.Add(this.btnSave);
            this.chkIsTransactional.Controls.Add(this.btnClear);
            this.chkIsTransactional.Location = new System.Drawing.Point(15, 56);
            this.chkIsTransactional.Name = "chkIsTransactional";
            this.chkIsTransactional.Size = new System.Drawing.Size(531, 183);
            this.chkIsTransactional.TabIndex = 26;
            // 
            // metroLabel8
            // 
            this.metroLabel8.AutoSize = true;
            this.metroLabel8.Location = new System.Drawing.Point(285, 64);
            this.metroLabel8.Name = "metroLabel8";
            this.metroLabel8.Size = new System.Drawing.Size(51, 13);
            this.metroLabel8.TabIndex = 26;
            this.metroLabel8.Text = "EndDate";
            this.metroLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtEndDate
            // 
            this.dtEndDate.CalendarSize = new System.Drawing.Size(290, 320);
            this.dtEndDate.Location = new System.Drawing.Point(347, 62);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(159, 24);
            this.dtEndDate.TabIndex = 5;
            this.dtEndDate.TabStop = false;
            this.dtEndDate.Text = "Thursday, January 27, 2022";
            this.dtEndDate.Value = new System.DateTime(2022, 1, 27, 15, 41, 20, 0);
            // 
            // dtStartDate
            // 
            this.dtStartDate.CalendarSize = new System.Drawing.Size(290, 320);
            this.dtStartDate.Location = new System.Drawing.Point(111, 62);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(157, 24);
            this.dtStartDate.TabIndex = 4;
            this.dtStartDate.TabStop = false;
            this.dtStartDate.Text = "Thursday, January 27, 2022";
            this.dtStartDate.Value = new System.DateTime(2022, 1, 27, 0, 0, 0, 0);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HRMS.Properties.Resources.animated_search;
            this.pictureBox1.Location = new System.Drawing.Point(85, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dgvAdvertisement
            // 
            this.dgvAdvertisement.Location = new System.Drawing.Point(15, 245);
            // 
            // 
            // 
            this.dgvAdvertisement.MasterTemplate.AllowAddNewRow = false;
            this.dgvAdvertisement.MasterTemplate.AutoGenerateColumns = false;
            this.dgvAdvertisement.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewCheckBoxColumn1.FieldName = "chk";
            gridViewCheckBoxColumn1.HeaderText = "Select";
            gridViewCheckBoxColumn1.Name = "dgvSelect";
            gridViewCheckBoxColumn1.Width = 64;
            gridViewTextBoxColumn1.DataType = typeof(int);
            gridViewTextBoxColumn1.FieldName = "ID";
            gridViewTextBoxColumn1.HeaderText = "ID";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "dgvID";
            gridViewTextBoxColumn2.FieldName = "Position";
            gridViewTextBoxColumn2.HeaderText = "Position";
            gridViewTextBoxColumn2.Name = "dgvPosition";
            gridViewTextBoxColumn2.ReadOnly = true;
            gridViewTextBoxColumn2.Width = 345;
            gridViewCheckBoxColumn2.AllowFiltering = false;
            gridViewCheckBoxColumn2.AllowReorder = false;
            gridViewCheckBoxColumn2.AllowSearching = false;
            gridViewCheckBoxColumn2.AllowSort = false;
            gridViewCheckBoxColumn2.CheckFilteredRows = false;
            gridViewCheckBoxColumn2.EditMode = Telerik.WinControls.UI.EditMode.OnValueChange;
            gridViewCheckBoxColumn2.EnableExpressionEditor = false;
            gridViewCheckBoxColumn2.FieldName = "IsActive";
            gridViewCheckBoxColumn2.HeaderCheckBoxPosition = System.Windows.Forms.HorizontalAlignment.Left;
            gridViewCheckBoxColumn2.HeaderText = "Is Active";
            gridViewCheckBoxColumn2.Name = "IsActive";
            gridViewCheckBoxColumn2.Width = 103;
            this.dgvAdvertisement.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewCheckBoxColumn1,
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewCheckBoxColumn2});
            this.dgvAdvertisement.MasterTemplate.EnableFiltering = true;
            this.dgvAdvertisement.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvAdvertisement.Name = "dgvAdvertisement";
            this.dgvAdvertisement.ShowGroupPanel = false;
            this.dgvAdvertisement.Size = new System.Drawing.Size(531, 301);
            this.dgvAdvertisement.TabIndex = 57;
            this.dgvAdvertisement.ThemeName = "ControlDefault";
            // 
            // frmMasterAdvertisementSICVD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 569);
            this.Controls.Add(this.dgvAdvertisement);
            this.Controls.Add(this.chkIsTransactional);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmMasterAdvertisementSICVD";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Advertisement Entry";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterUserCreation_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterAdvertisement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            this.chkIsTransactional.ResumeLayout(false);
            this.chkIsTransactional.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtEndDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtStartDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvertisement.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdvertisement)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadTextBox txtID;
        private Telerik.WinControls.UI.RadTextBox txtName;
        private System.Windows.Forms.Label metroLabel5;
        private System.Windows.Forms.Label metroLabel4;
        private System.Windows.Forms.Label metroLabel2;
        private Telerik.WinControls.UI.RadTextBox txtRemarks;
        private System.Windows.Forms.Label metroLabel9;
        private Telerik.WinControls.UI.RadButton btnUpdate;
        //private System.Windows.Forms.Panel chkIsTransactional;
        private System.Windows.Forms.Panel chkIsTransactional;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Telerik.WinControls.UI.RadDateTimePicker dtStartDate;
        private System.Windows.Forms.Label metroLabel8;
        private Telerik.WinControls.UI.RadDateTimePicker dtEndDate;
        private Telerik.WinControls.UI.RadGridView dgvAdvertisement;
    }
}