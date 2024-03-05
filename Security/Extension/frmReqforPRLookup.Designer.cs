
namespace Security
{
    partial class frmReqforPRLookup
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
            Telerik.WinControls.UI.RadListDataItem radListDataItem1 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem2 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn8 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn9 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn10 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn11 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReqforPRLookup));
            this.cmbSearchBy = new Telerik.WinControls.UI.RadDropDownList();
            this.txtValue = new Telerik.WinControls.UI.RadTextBox();
            this.dgvResults = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownAnimationEnabled = true;
            radListDataItem1.Selected = true;
            radListDataItem1.Text = "Search by Name";
            radListDataItem2.Text = "Search by Code";
            this.cmbSearchBy.Items.Add(radListDataItem1);
            this.cmbSearchBy.Items.Add(radListDataItem2);
            this.cmbSearchBy.Location = new System.Drawing.Point(12, 15);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(122, 20);
            this.cmbSearchBy.TabIndex = 0;
            this.cmbSearchBy.Text = "Search by Name";
            this.cmbSearchBy.ThemeName = "ControlDefault";
            this.cmbSearchBy.Visible = false;
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(140, 15);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(451, 20);
            this.txtValue.TabIndex = 0;
            this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtValue.ThemeName = "ControlDefault";
            this.txtValue.Visible = false;
            this.txtValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtValue_KeyDown);
            this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // dgvResults
            // 
            this.dgvResults.AutoSizeRows = true;
            this.dgvResults.GroupExpandAnimationType = Telerik.WinControls.UI.GridExpandAnimationType.Slide;
            this.dgvResults.Location = new System.Drawing.Point(0, 0);
            // 
            // 
            // 
            this.dgvResults.MasterTemplate.AllowAddNewRow = false;
            this.dgvResults.MasterTemplate.AllowColumnReorder = false;
            this.dgvResults.MasterTemplate.AllowDeleteRow = false;
            this.dgvResults.MasterTemplate.AllowEditRow = false;
            this.dgvResults.MasterTemplate.AllowSearchRow = true;
            this.dgvResults.MasterTemplate.AutoGenerateColumns = false;
            this.dgvResults.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "ReqNo";
            gridViewTextBoxColumn1.HeaderText = "Requisition No.";
            gridViewTextBoxColumn1.Name = "ReqNo";
            gridViewTextBoxColumn1.Width = 110;
            gridViewTextBoxColumn2.FieldName = "GenericID";
            gridViewTextBoxColumn2.HeaderText = "GenericID";
            gridViewTextBoxColumn2.IsVisible = false;
            gridViewTextBoxColumn2.Name = "GenericID";
            gridViewTextBoxColumn2.Width = 47;
            gridViewTextBoxColumn3.FieldName = "GenericName";
            gridViewTextBoxColumn3.HeaderText = "Generic Name";
            gridViewTextBoxColumn3.Name = "GenericName";
            gridViewTextBoxColumn3.Width = 183;
            gridViewTextBoxColumn4.FieldName = "RequiredQty";
            gridViewTextBoxColumn4.HeaderText = "Required Qty";
            gridViewTextBoxColumn4.Name = "RequiredQty";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 72;
            gridViewTextBoxColumn5.FieldName = "IssuedQty";
            gridViewTextBoxColumn5.HeaderText = "Issued Qty";
            gridViewTextBoxColumn5.Name = "IssuedQty";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 72;
            gridViewTextBoxColumn6.FieldName = "Quantity";
            gridViewTextBoxColumn6.HeaderText = "Pending Qty";
            gridViewTextBoxColumn6.Name = "Quantity";
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 72;
            gridViewTextBoxColumn7.FieldName = "StoreQty";
            gridViewTextBoxColumn7.HeaderText = "Store Qty";
            gridViewTextBoxColumn7.Name = "StoreQty";
            gridViewTextBoxColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn7.Width = 79;
            gridViewTextBoxColumn8.FieldName = "UserName";
            gridViewTextBoxColumn8.HeaderText = "User Name";
            gridViewTextBoxColumn8.Name = "UserName";
            gridViewTextBoxColumn8.Width = 108;
            gridViewTextBoxColumn9.FieldName = "CategoryName";
            gridViewTextBoxColumn9.HeaderText = "Category Name";
            gridViewTextBoxColumn9.Name = "CategoryName";
            gridViewTextBoxColumn9.Width = 117;
            gridViewTextBoxColumn10.FieldName = "CostCenterName";
            gridViewTextBoxColumn10.HeaderText = "Department";
            gridViewTextBoxColumn10.Name = "CostCenterName";
            gridViewTextBoxColumn10.Width = 148;
            gridViewTextBoxColumn11.FieldName = "Remarks";
            gridViewTextBoxColumn11.HeaderText = "Remarks";
            gridViewTextBoxColumn11.Multiline = true;
            gridViewTextBoxColumn11.Name = "Remarks";
            gridViewTextBoxColumn11.Width = 182;
            gridViewCheckBoxColumn1.FieldName = "isPartialPurchased";
            gridViewCheckBoxColumn1.HeaderText = "Partial PR";
            gridViewCheckBoxColumn1.Name = "isPartialPurchased";
            gridViewCheckBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCheckBoxColumn1.Width = 79;
            this.dgvResults.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewTextBoxColumn7,
            gridViewTextBoxColumn8,
            gridViewTextBoxColumn9,
            gridViewTextBoxColumn10,
            gridViewTextBoxColumn11,
            gridViewCheckBoxColumn1});
            this.dgvResults.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvResults.MasterTemplate.EnableFiltering = true;
            this.dgvResults.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            // 
            // 
            // 
            this.dgvResults.RootElement.EnableElementShadow = true;
            this.dgvResults.RootElement.EnableFocusBorder = true;
            this.dgvResults.RootElement.EnableHighlight = true;
            this.dgvResults.Size = new System.Drawing.Size(1233, 662);
            this.dgvResults.TabIndex = 1;
            this.dgvResults.ThemeName = "ControlDefault";
            this.dgvResults.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvResult_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.radLabel1.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.radLabel1.Location = new System.Drawing.Point(1043, 664);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(190, 26);
            this.radLabel1.TabIndex = 208;
            this.radLabel1.Text = "10000 RECORDS FOUND";
            // 
            // frmReqforPRLookup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1232, 690);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.cmbSearchBy);
            this.Controls.Add(this.dgvResults);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReqforPRLookup";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Look-up";
            this.ThemeName = "ControlDefault";
            this.Load += new System.EventHandler(this.frmReqforPRLookup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadDropDownList cmbSearchBy;
        private Telerik.WinControls.UI.RadTextBox txtValue;
        private Telerik.WinControls.UI.RadGridView dgvResults;
        private Telerik.WinControls.UI.RadLabel radLabel1;
    }
}