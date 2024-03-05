
namespace Security
{
    partial class frmPharmacyRefillInvoiceRequisitionSearch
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
            Telerik.WinControls.UI.RadListDataItem radListDataItem3 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPharmacyRefillInvoiceRequisitionSearch));
            this.cmbSearchBy = new Telerik.WinControls.UI.RadDropDownList();
            this.txtValue = new Telerik.WinControls.UI.RadTextBox();
            this.tgRecord = new Telerik.WinControls.UI.RadToggleSwitch();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.dgvResult = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tgRecord)).BeginInit();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.DropDownAnimationEnabled = true;
            radListDataItem1.Selected = true;
            radListDataItem1.Text = "Search by Name";
            radListDataItem2.Text = "Search by Barcode";
            radListDataItem3.Text = "Search by Code";
            this.cmbSearchBy.Items.Add(radListDataItem1);
            this.cmbSearchBy.Items.Add(radListDataItem2);
            this.cmbSearchBy.Items.Add(radListDataItem3);
            this.cmbSearchBy.Location = new System.Drawing.Point(6, 4);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(111, 24);
            this.cmbSearchBy.TabIndex = 3;
            this.cmbSearchBy.Text = "Search by Name";
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(123, 4);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(428, 24);
            this.txtValue.TabIndex = 0;
            this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // tgRecord
            // 
            this.tgRecord.Location = new System.Drawing.Point(12, 8);
            this.tgRecord.Name = "tgRecord";
            this.tgRecord.OffText = "All Item(s)";
            this.tgRecord.OnText = "Requisition Item(s)";
            this.tgRecord.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tgRecord.Size = new System.Drawing.Size(133, 20);
            this.tgRecord.SwitchElasticity = 0.3D;
            this.tgRecord.TabIndex = 28;
            this.tgRecord.ThemeName = "VisualStudio2022Light";
            this.tgRecord.ThumbTickness = 16;
            this.tgRecord.ToggleStateMode = Telerik.WinControls.UI.ToggleStateMode.Click;
            this.tgRecord.ValueChanged += new System.EventHandler(this.tgRecord_ValueChanged);
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.cmbSearchBy);
            this.pnlFilter.Controls.Add(this.txtValue);
            this.pnlFilter.Location = new System.Drawing.Point(151, 4);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(554, 28);
            this.pnlFilter.TabIndex = 29;
            this.pnlFilter.Visible = false;
            // 
            // dgvResult
            // 
            this.dgvResult.Location = new System.Drawing.Point(-1, 38);
            // 
            // 
            // 
            this.dgvResult.MasterTemplate.AllowAddNewRow = false;
            this.dgvResult.MasterTemplate.EnableFiltering = true;
            this.dgvResult.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.Size = new System.Drawing.Size(706, 412);
            this.dgvResult.TabIndex = 1;
            this.dgvResult.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvResult_CellDoubleClick);
            this.dgvResult.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvResult_KeyDown);
            // 
            // frmPharmacyRefillInvoiceRequisitionSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 450);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.tgRecord);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPharmacyRefillInvoiceRequisitionSearch";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Services";
            this.Load += new System.EventHandler(this.frmPharmacyInvoiceRequisitionSearch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tgRecord)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Telerik.WinControls.UI.RadDropDownList cmbSearchBy;
        private Telerik.WinControls.UI.RadTextBox txtValue;
        private Telerik.WinControls.UI.RadToggleSwitch tgRecord;
        private System.Windows.Forms.Panel pnlFilter;
        private Telerik.WinControls.UI.RadGridView dgvResult;
    }
}