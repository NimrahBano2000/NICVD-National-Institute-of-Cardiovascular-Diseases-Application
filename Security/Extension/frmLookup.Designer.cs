
namespace Security
{
    partial class frmLookup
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
            Telerik.WinControls.UI.RadListDataItem radListDataItem1 = new Telerik.WinControls.UI.RadListDataItem();
            Telerik.WinControls.UI.RadListDataItem radListDataItem2 = new Telerik.WinControls.UI.RadListDataItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLookup));
            this.dgvResult = new Telerik.WinControls.UI.RadGridView();
            this.cmbSearchBy = new Telerik.WinControls.UI.RadDropDownList();
            this.txtValue = new Telerik.WinControls.UI.RadTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvResult
            // 
            this.dgvResult.AutoSizeRows = true;
            this.dgvResult.GroupExpandAnimationType = Telerik.WinControls.UI.GridExpandAnimationType.Slide;
            this.dgvResult.Location = new System.Drawing.Point(12, 47);
            // 
            // 
            // 
            this.dgvResult.MasterTemplate.AllowAddNewRow = false;
            this.dgvResult.MasterTemplate.AllowColumnReorder = false;
            this.dgvResult.MasterTemplate.AllowRowResize = false;
            this.dgvResult.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            this.dgvResult.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvResult.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.ReadOnly = true;
            // 
            // 
            // 
            this.dgvResult.RootElement.EnableElementShadow = true;
            this.dgvResult.RootElement.EnableFocusBorder = true;
            this.dgvResult.RootElement.EnableHighlight = true;
            this.dgvResult.Size = new System.Drawing.Size(985, 515);
            this.dgvResult.TabIndex = 1;
            this.dgvResult.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvResult_CellDoubleClick);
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
            // 
            // txtValue
            // 
            this.txtValue.Location = new System.Drawing.Point(140, 15);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(857, 20);
            this.txtValue.TabIndex = 0;
            this.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtValue_KeyDown);
            this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtValue_KeyPress);
            // 
            // frmLookup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 574);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.cmbSearchBy);
            this.Controls.Add(this.dgvResult);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLookup";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Look-up";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbSearchBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dgvResult;
        private Telerik.WinControls.UI.RadDropDownList cmbSearchBy;
        private Telerik.WinControls.UI.RadTextBox txtValue;
    }
}