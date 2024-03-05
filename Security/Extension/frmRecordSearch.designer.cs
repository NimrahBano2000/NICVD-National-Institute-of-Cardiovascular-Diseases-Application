namespace Security
{
    partial class frmRecordSearch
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecordSearch));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblRecords = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbSearch = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtPercent = new System.Windows.Forms.NumericUpDown();
            this.dgvRecordSearch = new System.Windows.Forms.DataGridView();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.lblRecords);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.cmbSearch);
            this.panel1.Controls.Add(this.lblSearch);
            this.panel1.Controls.Add(this.txtPercent);
            this.panel1.Location = new System.Drawing.Point(2, 452);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(929, 36);
            this.panel1.TabIndex = 1;
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.ForeColor = System.Drawing.Color.Red;
            this.lblRecords.Location = new System.Drawing.Point(590, 9);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(80, 15);
            this.lblRecords.TabIndex = 6;
            this.lblRecords.Text = "LabelRecords";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(240, 6);
            this.txtSearch.MaxLength = 30;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(331, 20);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(747, 6);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(86, 27);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(840, 6);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 27);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmbSearch
            // 
            this.cmbSearch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSearch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSearch.BackColor = System.Drawing.Color.LavenderBlush;
            this.cmbSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearch.FormattingEnabled = true;
            this.cmbSearch.Location = new System.Drawing.Point(76, 6);
            this.cmbSearch.Name = "cmbSearch";
            this.cmbSearch.Size = new System.Drawing.Size(159, 23);
            this.cmbSearch.TabIndex = 1;
            this.cmbSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbSearch_KeyDown);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(3, 8);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(72, 19);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search in:";
            // 
            // txtPercent
            // 
            this.txtPercent.Location = new System.Drawing.Point(694, 10);
            this.txtPercent.Name = "txtPercent";
            this.txtPercent.Size = new System.Drawing.Size(47, 20);
            this.txtPercent.TabIndex = 2;
            this.txtPercent.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.txtPercent.Visible = false;
            this.txtPercent.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPercent_KeyDown);
            // 
            // dgvRecordSearch
            // 
            this.dgvRecordSearch.AllowUserToAddRows = false;
            this.dgvRecordSearch.AllowUserToDeleteRows = false;
            this.dgvRecordSearch.AllowUserToResizeColumns = false;
            this.dgvRecordSearch.AllowUserToResizeRows = false;
            this.dgvRecordSearch.BackgroundColor = System.Drawing.Color.GhostWhite;
            this.dgvRecordSearch.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenHorizontal;
            this.dgvRecordSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.GhostWhite;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.LavenderBlush;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecordSearch.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecordSearch.GridColor = System.Drawing.SystemColors.InactiveBorder;
            this.dgvRecordSearch.Location = new System.Drawing.Point(2, 2);
            this.dgvRecordSearch.MultiSelect = false;
            this.dgvRecordSearch.Name = "dgvRecordSearch";
            this.dgvRecordSearch.ReadOnly = true;
            this.dgvRecordSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.LavenderBlush;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.LavenderBlush;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecordSearch.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.LavenderBlush;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Crimson;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.LavenderBlush;
            this.dgvRecordSearch.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRecordSearch.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.LavenderBlush;
            this.dgvRecordSearch.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.dgvRecordSearch.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Crimson;
            this.dgvRecordSearch.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.LavenderBlush;
            this.dgvRecordSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecordSearch.Size = new System.Drawing.Size(929, 434);
            this.dgvRecordSearch.TabIndex = 0;
            this.dgvRecordSearch.VirtualMode = true;
            this.dgvRecordSearch.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecordSearch_CellDoubleClick);
            this.dgvRecordSearch.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRecordSearch_CellMouseDoubleClick);
            this.dgvRecordSearch.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dataGridView1_CellValueNeeded_1);
            this.dgvRecordSearch.CellValuePushed += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvRecordSearch_CellValuePushed);
            this.dgvRecordSearch.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dgvRecordSearch_ColumnAdded);
            this.dgvRecordSearch.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRecordSearch_ColumnHeaderMouseClick);
            this.dgvRecordSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvRecordSearch_KeyDown);
            // 
            // radSeparator1
            // 
            this.radSeparator1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.radSeparator1.Location = new System.Drawing.Point(-4, 438);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(946, 10);
            this.radSeparator1.TabIndex = 2;
            this.radSeparator1.ThemeName = "ControlDefault";
            // 
            // frmRecordSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(931, 490);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.dgvRecordSearch);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRecordSearch";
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
            ((System.ComponentModel.ISupportInitialize)(this.txtPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecordSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.NumericUpDown txtPercent;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbSearch;
        public System.Windows.Forms.DataGridView dgvRecordSearch;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
    }
}