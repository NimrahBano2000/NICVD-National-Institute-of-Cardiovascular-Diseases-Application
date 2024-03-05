namespace HRMS
{
    partial class frmPLeavesEdit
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn8 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dgvLeavesGrid = new Telerik.WinControls.UI.RadGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtChangePL = new System.Windows.Forms.TextBox();
            this.btnUpdate = new Telerik.WinControls.UI.RadButton();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPlBal = new System.Windows.Forms.TextBox();
            this.lblEmpName = new System.Windows.Forms.Label();
            this.lblEmpDesig = new System.Windows.Forms.Label();
            this.lblEmpDept = new System.Windows.Forms.Label();
            this.lblModifyLeave = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvLeavesGrid
            // 
            this.dgvLeavesGrid.Location = new System.Drawing.Point(23, 151);
            // 
            // 
            // 
            this.dgvLeavesGrid.MasterTemplate.AllowAddNewRow = false;
            gridViewTextBoxColumn5.FieldName = "id";
            gridViewTextBoxColumn5.HeaderText = "LeaveID";
            gridViewTextBoxColumn5.IsVisible = false;
            gridViewTextBoxColumn5.Name = "id";
            gridViewTextBoxColumn6.FieldName = "month";
            gridViewTextBoxColumn6.HeaderText = "Leave Month";
            gridViewTextBoxColumn6.Name = "month";
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 140;
            gridViewTextBoxColumn7.FieldName = "year";
            gridViewTextBoxColumn7.HeaderText = "Year";
            gridViewTextBoxColumn7.Name = "year";
            gridViewTextBoxColumn7.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn7.Width = 150;
            gridViewTextBoxColumn8.FieldName = "PL_Earned";
            gridViewTextBoxColumn8.HeaderText = "PL Earned";
            gridViewTextBoxColumn8.Name = "PL_Earned";
            gridViewTextBoxColumn8.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn8.Width = 110;
            this.dgvLeavesGrid.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewTextBoxColumn7,
            gridViewTextBoxColumn8});
            this.dgvLeavesGrid.MasterTemplate.EnableAlternatingRowColor = true;
            this.dgvLeavesGrid.MasterTemplate.EnableFiltering = true;
            this.dgvLeavesGrid.MasterTemplate.EnablePaging = true;
            this.dgvLeavesGrid.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.dgvLeavesGrid.Name = "dgvLeavesGrid";
            this.dgvLeavesGrid.ReadOnly = true;
            this.dgvLeavesGrid.ShowGroupPanel = false;
            this.dgvLeavesGrid.Size = new System.Drawing.Size(446, 342);
            this.dgvLeavesGrid.TabIndex = 0;
            this.dgvLeavesGrid.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvLeavesGrid_CellDoubleClick);
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = global::HRMS.Properties.Resources.nicvd_logo;
            this.pictureBox1.Location = new System.Drawing.Point(23, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(177, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.LightSkyBlue;
            this.txtEmpID.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.Location = new System.Drawing.Point(135, 111);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(80, 27);
            this.txtEmpID.TabIndex = 0;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Location = new System.Drawing.Point(24, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "EMPLOYEE ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Fax", 18.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(215, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 30);
            this.label1.TabIndex = 7;
            this.label1.Text = "PL MODIFICATION";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label3.Location = new System.Drawing.Point(23, 506);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Modify Earned PL";
            // 
            // txtChangePL
            // 
            this.txtChangePL.BackColor = System.Drawing.Color.LightCyan;
            this.txtChangePL.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChangePL.Location = new System.Drawing.Point(26, 529);
            this.txtChangePL.MaxLength = 1;
            this.txtChangePL.Name = "txtChangePL";
            this.txtChangePL.ReadOnly = true;
            this.txtChangePL.Size = new System.Drawing.Size(77, 27);
            this.txtChangePL.TabIndex = 1;
            this.txtChangePL.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtChangePL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Location = new System.Drawing.Point(109, 528);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(59, 28);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label4.Location = new System.Drawing.Point(344, 506);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "Total PL Balance";
            // 
            // txtPlBal
            // 
            this.txtPlBal.BackColor = System.Drawing.Color.LightCyan;
            this.txtPlBal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlBal.Location = new System.Drawing.Point(389, 529);
            this.txtPlBal.MaxLength = 1;
            this.txtPlBal.Name = "txtPlBal";
            this.txtPlBal.ReadOnly = true;
            this.txtPlBal.Size = new System.Drawing.Size(77, 27);
            this.txtPlBal.TabIndex = 1;
            this.txtPlBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPlBal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // lblEmpName
            // 
            this.lblEmpName.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmpName.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblEmpName.Location = new System.Drawing.Point(212, 95);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(257, 18);
            this.lblEmpName.TabIndex = 7;
            this.lblEmpName.Text = "Modify Earned PL";
            this.lblEmpName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmpDesig
            // 
            this.lblEmpDesig.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpDesig.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblEmpDesig.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEmpDesig.Location = new System.Drawing.Point(211, 110);
            this.lblEmpDesig.Name = "lblEmpDesig";
            this.lblEmpDesig.Size = new System.Drawing.Size(258, 18);
            this.lblEmpDesig.TabIndex = 7;
            this.lblEmpDesig.Text = "Modify Earned PL";
            this.lblEmpDesig.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblEmpDept
            // 
            this.lblEmpDept.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpDept.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblEmpDept.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEmpDept.Location = new System.Drawing.Point(211, 125);
            this.lblEmpDept.Name = "lblEmpDept";
            this.lblEmpDept.Size = new System.Drawing.Size(258, 18);
            this.lblEmpDept.TabIndex = 7;
            this.lblEmpDept.Text = "Modify Earned PL";
            this.lblEmpDept.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblModifyLeave
            // 
            this.lblModifyLeave.AutoSize = true;
            this.lblModifyLeave.Font = new System.Drawing.Font("Lucida Fax", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifyLeave.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblModifyLeave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblModifyLeave.Location = new System.Drawing.Point(149, 506);
            this.lblModifyLeave.Name = "lblModifyLeave";
            this.lblModifyLeave.Size = new System.Drawing.Size(128, 15);
            this.lblModifyLeave.TabIndex = 7;
            this.lblModifyLeave.Text = "Modify Earned PL";
            this.lblModifyLeave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmPLeavesEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            //this.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(489, 572);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.lblEmpName);
            this.Controls.Add(this.lblEmpDesig);
            this.Controls.Add(this.txtPlBal);
            this.Controls.Add(this.lblEmpDept);
            this.Controls.Add(this.txtChangePL);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblModifyLeave);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.dgvLeavesGrid);
            this.MaximizeBox = false;
            this.Name = "frmPLeavesEdit";
            this.Resizable = false;
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            //this.ShadowType = MetroFramework.Forms.MetroFormShadowType.AeroShadow;
            this.ShowIcon = false;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmDeleteLeaveRemapped_FormClosed);
            this.Load += new System.EventHandler(this.frmDeleteLeaveRemapped_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeavesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dgvLeavesGrid;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtChangePL;
        private Telerik.WinControls.UI.RadButton btnUpdate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPlBal;
        private System.Windows.Forms.Label lblEmpName;
        private System.Windows.Forms.Label lblEmpDesig;
        private System.Windows.Forms.Label lblEmpDept;
        private System.Windows.Forms.Label lblModifyLeave;
    }
}