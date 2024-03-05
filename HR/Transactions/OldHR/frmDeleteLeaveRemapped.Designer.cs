namespace HRMS
{
    partial class frmDeleteLeaveRemapped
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dgvLeavesGrid = new Telerik.WinControls.UI.RadGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbLocation = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new MetroFramework.Controls.MetroLabel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLeavesGrid
            // 
            this.dgvLeavesGrid.Location = new System.Drawing.Point(23, 151);
            // 
            // 
            // 
            this.dgvLeavesGrid.MasterTemplate.AllowAddNewRow = false;
            gridViewTextBoxColumn1.FieldName = "id";
            gridViewTextBoxColumn1.HeaderText = "LeaveID";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "id";
            gridViewTextBoxColumn2.FieldName = "leavetype";
            gridViewTextBoxColumn2.HeaderText = "Leave Type";
            gridViewTextBoxColumn2.Name = "leavetype";
            gridViewTextBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn2.Width = 95;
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
            gridViewTextBoxColumn5.FieldName = "month";
            gridViewTextBoxColumn5.HeaderText = "Leave Month";
            gridViewTextBoxColumn5.Name = "month";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 80;
            gridViewTextBoxColumn6.FieldName = "year";
            gridViewTextBoxColumn6.HeaderText = "Year";
            gridViewTextBoxColumn6.Name = "year";
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 80;
            gridViewTextBoxColumn7.FieldName = "totaldays";
            gridViewTextBoxColumn7.HeaderText = "Days";
            gridViewTextBoxColumn7.Name = "totaldays";
            gridViewTextBoxColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn7.Width = 60;
            gridViewTextBoxColumn8.FieldName = "username";
            gridViewTextBoxColumn8.HeaderText = "Entered By";
            gridViewTextBoxColumn8.Name = "username";
            gridViewTextBoxColumn8.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn8.Width = 145;
            this.dgvLeavesGrid.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewTextBoxColumn7,
            gridViewTextBoxColumn8});
            this.dgvLeavesGrid.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvLeavesGrid.MasterTemplate.EnableFiltering = true;
            this.dgvLeavesGrid.MasterTemplate.EnablePaging = true;
            this.dgvLeavesGrid.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvLeavesGrid.Name = "dgvLeavesGrid";
            this.dgvLeavesGrid.ReadOnly = true;
            this.dgvLeavesGrid.ShowGroupPanel = false;
            this.dgvLeavesGrid.Size = new System.Drawing.Size(691, 553);
            this.dgvLeavesGrid.TabIndex = 0;
            this.dgvLeavesGrid.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvLeavesGrid_CellDoubleClick);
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
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.LightSkyBlue;
            this.txtEmpID.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.Location = new System.Drawing.Point(611, 99);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(103, 27);
            this.txtEmpID.TabIndex = 5;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(498, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "EMPLOYEE ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Fax", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(409, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 40);
            this.label1.TabIndex = 7;
            this.label1.Text = "CANCEL LEAVES";
            // 
            // cbLocation
            // 
            this.cbLocation.AutoCompleteCustomSource.AddRange(new string[] {
            "1",
            "2",
            "3"});
            this.cbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbLocation.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLocation.FormattingEnabled = true;
            this.cbLocation.Location = new System.Drawing.Point(350, 69);
            this.cbLocation.Name = "cbLocation";
            this.cbLocation.Size = new System.Drawing.Size(129, 24);
            this.cbLocation.TabIndex = 14;
            this.cbLocation.Visible = false;
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.FontWeight = MetroFramework.MetroLabelWeight.Regular;
            this.lblEmployee.Location = new System.Drawing.Point(65, 104);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(0, 0);
            this.lblEmployee.TabIndex = 15;
            // 
            // pictureBox2
            // 
            //this.pictureBox2.Image = global::HRMS.Properties.Resources.emp_label;
            this.pictureBox2.Location = new System.Drawing.Point(23, 99);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(39, 27);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Visible = false;
            // 
            // frmDeleteLeaveRemapped
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            //this.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(737, 725);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.cbLocation);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dgvLeavesGrid);
            this.MaximizeBox = false;
            this.Name = "frmDeleteLeaveRemapped";
            this.Resizable = false;
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            //this.ShadowType = MetroFramework.Forms.MetroFormShadowType.AeroShadow;
            this.ShowIcon = false;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmDeleteLeaveRemapped_FormClosed);
            this.Load += new System.EventHandler(this.frmDeleteLeaveRemapped_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dgvLeavesGrid;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbLocation;
        private MetroFramework.Controls.MetroLabel lblEmployee;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}