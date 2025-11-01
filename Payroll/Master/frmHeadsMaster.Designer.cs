
namespace Payroll
{
    partial class frmHeadsMaster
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
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHeadsMaster));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.btnAddtoGrid = new Telerik.WinControls.UI.RadButton();
            this.txtHeadName = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.txtSeqNo = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.txtHeadDescription = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.dgvRecords = new Telerik.WinControls.UI.RadGridView();
            this.chkPSlip = new Telerik.WinControls.UI.RadCheckBox();
            this.chkIsTax = new Telerik.WinControls.UI.RadCheckBox();
            this.cmbHeadSection = new Telerik.WinControls.UI.RadDropDownList();
            this.txtHID = new Telerik.WinControls.UI.RadTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddtoGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHeadName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeqNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHeadDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPSlip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsTax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHeadSection)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(-2, 1);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(603, 27);
            this.pnlUCToolBar.TabIndex = 197;
            // 
            // btnAddtoGrid
            // 
            this.btnAddtoGrid.Location = new System.Drawing.Point(553, 144);
            this.btnAddtoGrid.Name = "btnAddtoGrid";
            this.btnAddtoGrid.Size = new System.Drawing.Size(38, 24);
            this.btnAddtoGrid.TabIndex = 2;
            this.btnAddtoGrid.Text = "Add to Grid";
            this.btnAddtoGrid.Visible = false;
            this.btnAddtoGrid.Click += new System.EventHandler(this.btnAddtoGrid_Click);
            // 
            // txtHeadName
            // 
            this.txtHeadName.Cursor = System.Windows.Forms.Cursors.Help;
            this.txtHeadName.Location = new System.Drawing.Point(116, 42);
            this.txtHeadName.Name = "txtHeadName";
            this.txtHeadName.Size = new System.Drawing.Size(199, 24);
            this.txtHeadName.TabIndex = 1;
            this.txtHeadName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radLabel3
            // 
            this.radLabel3.Location = new System.Drawing.Point(13, 43);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(66, 18);
            this.radLabel3.TabIndex = 207;
            this.radLabel3.Text = "Head Name";
            // 
            // txtSeqNo
            // 
            this.txtSeqNo.Cursor = System.Windows.Forms.Cursors.Help;
            this.txtSeqNo.Location = new System.Drawing.Point(500, 42);
            this.txtSeqNo.Name = "txtSeqNo";
            this.txtSeqNo.Size = new System.Drawing.Size(91, 24);
            this.txtSeqNo.TabIndex = 2;
            this.txtSeqNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radLabel4
            // 
            this.radLabel4.Location = new System.Drawing.Point(410, 43);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(73, 18);
            this.radLabel4.TabIndex = 203;
            this.radLabel4.Text = "Sequence No";
            // 
            // txtHeadDescription
            // 
            this.txtHeadDescription.Cursor = System.Windows.Forms.Cursors.Help;
            this.txtHeadDescription.Location = new System.Drawing.Point(116, 80);
            this.txtHeadDescription.Name = "txtHeadDescription";
            this.txtHeadDescription.Size = new System.Drawing.Size(475, 24);
            this.txtHeadDescription.TabIndex = 3;
            this.txtHeadDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radLabel6
            // 
            this.radLabel6.Location = new System.Drawing.Point(13, 81);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(93, 18);
            this.radLabel6.TabIndex = 211;
            this.radLabel6.Text = "Head Description";
            // 
            // radLabel7
            // 
            this.radLabel7.Location = new System.Drawing.Point(13, 117);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(72, 18);
            this.radLabel7.TabIndex = 213;
            this.radLabel7.Text = "Head Section";
            // 
            // dgvRecords
            // 
            this.dgvRecords.Location = new System.Drawing.Point(13, 184);
            // 
            // 
            // 
            this.dgvRecords.MasterTemplate.AllowAddNewRow = false;
            this.dgvRecords.MasterTemplate.AllowSearchRow = true;
            this.dgvRecords.MasterTemplate.AutoGenerateColumns = false;
            this.dgvRecords.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "HeadName";
            gridViewTextBoxColumn1.HeaderText = "Head Name";
            gridViewTextBoxColumn1.Name = "dgv_HName";
            gridViewTextBoxColumn1.Width = 94;
            gridViewTextBoxColumn2.FieldName = "HeadDescription";
            gridViewTextBoxColumn2.HeaderText = "Head Description";
            gridViewTextBoxColumn2.Name = "dgv_HDesc";
            gridViewTextBoxColumn2.Width = 154;
            gridViewTextBoxColumn3.FieldName = "SeqNo";
            gridViewTextBoxColumn3.HeaderText = "Seq No";
            gridViewTextBoxColumn3.Name = "dgv_SeqNo";
            gridViewTextBoxColumn3.Width = 47;
            gridViewTextBoxColumn4.FieldName = "HeadSection";
            gridViewTextBoxColumn4.HeaderText = "Head Section";
            gridViewTextBoxColumn4.Name = "dgv_HSection";
            gridViewTextBoxColumn4.Width = 98;
            gridViewCheckBoxColumn1.FieldName = "ShowOnPSlip";
            gridViewCheckBoxColumn1.HeaderText = "Show on Payslip";
            gridViewCheckBoxColumn1.Name = "dgv_ShowPay";
            gridViewCheckBoxColumn1.Width = 88;
            gridViewCheckBoxColumn2.FieldName = "IsTaxable";
            gridViewCheckBoxColumn2.HeaderText = "Is Taxable";
            gridViewCheckBoxColumn2.Name = "dgv_IsTax";
            gridViewCheckBoxColumn2.Width = 68;
            gridViewTextBoxColumn5.FieldName = "ID";
            gridViewTextBoxColumn5.HeaderText = "ID";
            gridViewTextBoxColumn5.IsVisible = false;
            gridViewTextBoxColumn5.Name = "dgv_ID";
            gridViewTextBoxColumn5.Width = 20;
            gridViewTextBoxColumn6.FieldName = "HeadSectionID";
            gridViewTextBoxColumn6.HeaderText = "Head SectionID";
            gridViewTextBoxColumn6.IsVisible = false;
            gridViewTextBoxColumn6.Name = "dgv_HSectionID";
            gridViewTextBoxColumn6.Width = 47;
            this.dgvRecords.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewCheckBoxColumn1,
            gridViewCheckBoxColumn2,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6});
            this.dgvRecords.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.Size = new System.Drawing.Size(579, 345);
            this.dgvRecords.TabIndex = 214;
            this.dgvRecords.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvRecords_CellDoubleClick);
            // 
            // chkPSlip
            // 
            this.chkPSlip.Location = new System.Drawing.Point(360, 117);
            this.chkPSlip.Name = "chkPSlip";
            this.chkPSlip.Size = new System.Drawing.Size(104, 18);
            this.chkPSlip.TabIndex = 5;
            this.chkPSlip.Text = "Show on Payslip";
            // 
            // chkIsTax
            // 
            this.chkIsTax.Location = new System.Drawing.Point(525, 117);
            this.chkIsTax.Name = "chkIsTax";
            this.chkIsTax.Size = new System.Drawing.Size(69, 18);
            this.chkIsTax.TabIndex = 6;
            this.chkIsTax.Text = "IsTaxable";
            // 
            // cmbHeadSection
            // 
            this.cmbHeadSection.DropDownAnimationEnabled = true;
            this.cmbHeadSection.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbHeadSection.EnableAlternatingItemColor = true;
            this.cmbHeadSection.Location = new System.Drawing.Point(116, 116);
            this.cmbHeadSection.Name = "cmbHeadSection";
            this.cmbHeadSection.Size = new System.Drawing.Size(199, 20);
            this.cmbHeadSection.TabIndex = 4;
            this.cmbHeadSection.ThemeName = "ControlDefault";
            // 
            // txtHID
            // 
            this.txtHID.Cursor = System.Windows.Forms.Cursors.Help;
            this.txtHID.Location = new System.Drawing.Point(321, 42);
            this.txtHID.Name = "txtHID";
            this.txtHID.Size = new System.Drawing.Size(29, 24);
            this.txtHID.TabIndex = 218;
            this.txtHID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHID.Visible = false;
            // 
            // frmHeadsMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(604, 545);
            this.Controls.Add(this.txtHID);
            this.Controls.Add(this.cmbHeadSection);
            this.Controls.Add(this.chkIsTax);
            this.Controls.Add(this.chkPSlip);
            this.Controls.Add(this.dgvRecords);
            this.Controls.Add(this.radLabel7);
            this.Controls.Add(this.txtHeadDescription);
            this.Controls.Add(this.btnAddtoGrid);
            this.Controls.Add(this.radLabel6);
            this.Controls.Add(this.txtSeqNo);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.txtHeadName);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmHeadsMaster";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Heads Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmItemMaster_FormClosed_1);
            this.Load += new System.EventHandler(this.frmItemMaster_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.btnAddtoGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHeadName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSeqNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHeadDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkPSlip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkIsTax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHeadSection)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadButton btnAddtoGrid;
        private Telerik.WinControls.UI.RadTextBox txtHeadName;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadTextBox txtSeqNo;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadTextBox txtHeadDescription;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadGridView dgvRecords;
        private Telerik.WinControls.UI.RadCheckBox chkPSlip;
        private Telerik.WinControls.UI.RadCheckBox chkIsTax;
        private Telerik.WinControls.UI.RadDropDownList cmbHeadSection;
        private Telerik.WinControls.UI.RadTextBox txtHID;
    }
}