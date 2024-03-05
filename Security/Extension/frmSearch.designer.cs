namespace Security
{
    partial class frmSearch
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSearch));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCancel = new Telerik.WinControls.UI.RadButton();
            this.lblRecords = new Telerik.WinControls.UI.RadLabel();
            this.btnOK = new Telerik.WinControls.UI.RadButton();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.dgvRecordSearch = new Telerik.WinControls.UI.RadGridView();
            this.cmbSearch = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel19 = new Telerik.WinControls.UI.RadLabel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnOK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.lblRecords);
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Location = new System.Drawing.Point(2, 452);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 36);
            this.panel1.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(1113, 8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(73, 20);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblRecords
            // 
            this.lblRecords.ForeColor = System.Drawing.Color.Blue;
            this.lblRecords.Location = new System.Drawing.Point(930, 7);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(69, 18);
            this.lblRecords.TabIndex = 295;
            this.lblRecords.Text = "Total Record";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(1036, 8);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(73, 20);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(588, 7);
            this.txtSearch.MaxLength = 30;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(331, 20);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // radSeparator1
            // 
            this.radSeparator1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.radSeparator1.Location = new System.Drawing.Point(-4, 438);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(1208, 10);
            this.radSeparator1.TabIndex = 2;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // dgvRecordSearch
            // 
            this.dgvRecordSearch.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 9.75F);
            this.dgvRecordSearch.Location = new System.Drawing.Point(2, 32);
            // 
            // 
            // 
            this.dgvRecordSearch.MasterTemplate.AllowAddNewRow = false;
            this.dgvRecordSearch.MasterTemplate.AllowSearchRow = true;
            this.dgvRecordSearch.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            this.dgvRecordSearch.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvRecordSearch.MasterTemplate.EnableFiltering = true;
            this.dgvRecordSearch.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvRecordSearch.Name = "dgvRecordSearch";
            this.dgvRecordSearch.ReadOnly = true;
            this.dgvRecordSearch.Size = new System.Drawing.Size(1200, 400);
            this.dgvRecordSearch.TabIndex = 285;
            this.dgvRecordSearch.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvRecordSearch_CellDoubleClick);
            // 
            // cmbSearch
            // 
            this.cmbSearch.BackColor = System.Drawing.Color.AliceBlue;
            this.cmbSearch.DropDownAnimationEnabled = true;
            this.cmbSearch.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbSearch.Location = new System.Drawing.Point(435, 7);
            this.cmbSearch.Name = "cmbSearch";
            this.cmbSearch.Size = new System.Drawing.Size(147, 20);
            this.cmbSearch.TabIndex = 1;
            // 
            // radLabel19
            // 
            this.radLabel19.Location = new System.Drawing.Point(379, 8);
            this.radLabel19.Name = "radLabel19";
            this.radLabel19.Size = new System.Drawing.Size(52, 18);
            this.radLabel19.TabIndex = 294;
            this.radLabel19.Text = "Search In";
            // 
            // frmSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1201, 490);
            this.Controls.Add(this.radLabel19);
            this.Controls.Add(this.cmbSearch);
            this.Controls.Add(this.dgvRecordSearch);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSearch";
            this.Padding = new System.Windows.Forms.Padding(23, 47, 23, 23);
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ThemeName = "VisualStudio2022Light";
            this.Load += new System.EventHandler(this.frmRecordSearch_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmRecordSearch_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnOK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtSearch;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private Telerik.WinControls.UI.RadGridView dgvRecordSearch;
        private Telerik.WinControls.UI.RadDropDownList cmbSearch;
        private Telerik.WinControls.UI.RadLabel radLabel19;
        private Telerik.WinControls.UI.RadButton btnOK;
        private Telerik.WinControls.UI.RadButton btnCancel;
        private Telerik.WinControls.UI.RadLabel lblRecords;
    }
}