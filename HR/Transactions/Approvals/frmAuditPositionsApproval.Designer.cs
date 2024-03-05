
namespace HRMS
{
    partial class frmAuditPositionsApproval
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn8 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn9 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn10 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuditPositionsApproval));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            this.dgvPR = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPR.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(0, 1);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(1148, 27);
            this.pnlUCToolBar.TabIndex = 198;
            // 
            // radSeparator1
            // 
            this.radSeparator1.BackColor = System.Drawing.Color.LightCyan;
            this.radSeparator1.Location = new System.Drawing.Point(7, 429);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Size = new System.Drawing.Size(1128, 10);
            this.radSeparator1.TabIndex = 205;
            // 
            // dgvPR
            // 
            this.dgvPR.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPR.GroupExpandAnimationType = Telerik.WinControls.UI.GridExpandAnimationType.GradientWipe;
            this.dgvPR.Location = new System.Drawing.Point(7, 34);
            // 
            // 
            // 
            this.dgvPR.MasterTemplate.AllowAddNewRow = false;
            this.dgvPR.MasterTemplate.AllowColumnReorder = false;
            gridViewTextBoxColumn1.FieldName = "PosReqID";
            gridViewTextBoxColumn1.HeaderText = "PosReqID";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "PosReqID";
            gridViewTextBoxColumn1.ReadOnly = true;
            gridViewTextBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn1.Width = 63;
            gridViewTextBoxColumn2.FieldName = "DepartmentName";
            gridViewTextBoxColumn2.HeaderText = "Department";
            gridViewTextBoxColumn2.Name = "DepartmentName";
            gridViewTextBoxColumn2.ReadOnly = true;
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 132;
            gridViewTextBoxColumn3.FieldName = "Designation";
            gridViewTextBoxColumn3.HeaderText = "Designation";
            gridViewTextBoxColumn3.Name = "Designation";
            gridViewTextBoxColumn3.ReadOnly = true;
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 132;
            gridViewTextBoxColumn4.FieldName = "EmployeementType";
            gridViewTextBoxColumn4.HeaderText = "Emp Type";
            gridViewTextBoxColumn4.Name = "EmployeementType";
            gridViewTextBoxColumn4.ReadOnly = true;
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 101;
            gridViewTextBoxColumn5.FieldName = "grade";
            gridViewTextBoxColumn5.HeaderText = "Grade";
            gridViewTextBoxColumn5.Name = "grade";
            gridViewTextBoxColumn5.ReadOnly = true;
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 71;
            gridViewTextBoxColumn6.FieldName = "NoOfPositions";
            gridViewTextBoxColumn6.HeaderText = "Req .Positions";
            gridViewTextBoxColumn6.Name = "NoOfPositions";
            gridViewTextBoxColumn6.ReadOnly = true;
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 81;
            gridViewTextBoxColumn7.FieldName = "HRQty";
            gridViewTextBoxColumn7.HeaderText = "HR Assents";
            gridViewTextBoxColumn7.Name = "HRQty";
            gridViewTextBoxColumn7.ReadOnly = true;
            gridViewTextBoxColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn7.Width = 80;
            gridViewTextBoxColumn8.HeaderText = "Approved";
            gridViewTextBoxColumn8.Name = "ApprovedPositions";
            gridViewTextBoxColumn8.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn8.Width = 72;
            gridViewTextBoxColumn9.FieldName = "HRHODComment";
            gridViewTextBoxColumn9.HeaderText = "HR Comments";
            gridViewTextBoxColumn9.Name = "HRHODComment";
            gridViewTextBoxColumn9.ReadOnly = true;
            gridViewTextBoxColumn9.Width = 150;
            gridViewTextBoxColumn10.FieldName = "Remarks";
            gridViewTextBoxColumn10.HeaderText = "Remarks";
            gridViewTextBoxColumn10.Name = "Remarks";
            gridViewTextBoxColumn10.Width = 150;
            gridViewCheckBoxColumn1.EnableHeaderCheckBox = true;
            gridViewCheckBoxColumn1.FieldName = "IsAuditApproved";
            gridViewCheckBoxColumn1.HeaderText = "Approve";
            gridViewCheckBoxColumn1.Name = "IsAuditApproved";
            gridViewCheckBoxColumn1.Width = 71;
            gridViewCheckBoxColumn2.EnableHeaderCheckBox = true;
            gridViewCheckBoxColumn2.FieldName = "IsAuditRejected";
            gridViewCheckBoxColumn2.HeaderText = "Reject";
            gridViewCheckBoxColumn2.Name = "IsAuditRejected";
            gridViewCheckBoxColumn2.Width = 72;
            this.dgvPR.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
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
            gridViewCheckBoxColumn1,
            gridViewCheckBoxColumn2});
            this.dgvPR.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvPR.MasterTemplate.EnableSorting = false;
            this.dgvPR.MasterTemplate.ShowGroupedColumns = true;
            this.dgvPR.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvPR.Name = "dgvPR";
            this.dgvPR.Size = new System.Drawing.Size(1128, 385);
            this.dgvPR.TabIndex = 205;
            this.dgvPR.ThemeName = "ControlDefault";
            // 
            // frmAuditPositionsApproval
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1146, 448);
            this.Controls.Add(this.dgvPR);
            this.Controls.Add(this.radSeparator1);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmAuditPositionsApproval";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Audit Department Approval for new Positions";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPurchaseCommitteeApproval_FormClosed);
            this.Load += new System.EventHandler(this.frmPurchaseCommitteeApproval_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPR.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
        private Telerik.WinControls.UI.RadGridView dgvPR;
    }
}