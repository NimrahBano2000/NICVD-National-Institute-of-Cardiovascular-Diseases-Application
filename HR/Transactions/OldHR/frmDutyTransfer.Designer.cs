namespace HRMS
{
    partial class frmDutyTransfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDutyTransfer));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.txtTransferDocID = new System.Windows.Forms.TextBox();
            this.lblDutyDoctor = new System.Windows.Forms.Label();
            this.lblTransferDoctor = new System.Windows.Forms.Label();
            this.dtLeaveTo = new System.Windows.Forms.DateTimePicker();
            this.dtLeaveFrom = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Fax", 20F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(39, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(347, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Doctors\' Duty Transfer";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(18, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "ASSIGNED DOCTOR EMP NO:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(69, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 22);
            this.label3.TabIndex = 1;
            this.label3.Text = "DUTY TRANSFER TO:";
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtEmpID.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.Location = new System.Drawing.Point(252, 66);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(146, 27);
            this.txtEmpID.TabIndex = 1;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.TextChanged += new System.EventHandler(this.txtEmpID_TextChanged);
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // txtTransferDocID
            // 
            this.txtTransferDocID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTransferDocID.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransferDocID.Location = new System.Drawing.Point(252, 131);
            this.txtTransferDocID.MaxLength = 4;
            this.txtTransferDocID.Name = "txtTransferDocID";
            this.txtTransferDocID.Size = new System.Drawing.Size(146, 27);
            this.txtTransferDocID.TabIndex = 2;
            this.txtTransferDocID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTransferDocID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTransferDocID_KeyDown);
            this.txtTransferDocID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // lblDutyDoctor
            // 
            this.lblDutyDoctor.AutoSize = true;
            this.lblDutyDoctor.BackColor = System.Drawing.Color.Gold;
            this.lblDutyDoctor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDutyDoctor.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDutyDoctor.Location = new System.Drawing.Point(19, 102);
            this.lblDutyDoctor.Name = "lblDutyDoctor";
            this.lblDutyDoctor.Size = new System.Drawing.Size(2, 16);
            this.lblDutyDoctor.TabIndex = 3;
            this.lblDutyDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDutyDoctor.Visible = false;
            // 
            // lblTransferDoctor
            // 
            this.lblTransferDoctor.AutoSize = true;
            this.lblTransferDoctor.BackColor = System.Drawing.Color.YellowGreen;
            this.lblTransferDoctor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTransferDoctor.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransferDoctor.Location = new System.Drawing.Point(19, 167);
            this.lblTransferDoctor.Name = "lblTransferDoctor";
            this.lblTransferDoctor.Size = new System.Drawing.Size(2, 16);
            this.lblTransferDoctor.TabIndex = 4;
            this.lblTransferDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTransferDoctor.Visible = false;
            // 
            // dtLeaveTo
            // 
            this.dtLeaveTo.CustomFormat = "yyyy-MM-dd";
            this.dtLeaveTo.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtLeaveTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtLeaveTo.Location = new System.Drawing.Point(138, 307);
            this.dtLeaveTo.Name = "dtLeaveTo";
            this.dtLeaveTo.Size = new System.Drawing.Size(119, 23);
            this.dtLeaveTo.TabIndex = 14;
            // 
            // dtLeaveFrom
            // 
            this.dtLeaveFrom.CustomFormat = "yyyy-MM-dd";
            this.dtLeaveFrom.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtLeaveFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtLeaveFrom.Location = new System.Drawing.Point(138, 269);
            this.dtLeaveFrom.MinDate = new System.DateTime(2019, 1, 25, 0, 0, 0, 0);
            this.dtLeaveFrom.Name = "dtLeaveFrom";
            this.dtLeaveFrom.Size = new System.Drawing.Size(119, 23);
            this.dtLeaveFrom.TabIndex = 13;
            // 
            // label11
            // 
            this.label11.AccessibleDescription = "Dr";
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(53, 307);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 22);
            this.label11.TabIndex = 11;
            this.label11.Text = "TO DATE:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(31, 269);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 22);
            this.label10.TabIndex = 12;
            this.label10.Text = "FROM DATE:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button1.Location = new System.Drawing.Point(275, 268);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 61);
            this.button1.TabIndex = 15;
            this.button1.Text = "TRANSFER DUTY";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNotes.Location = new System.Drawing.Point(138, 201);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(260, 53);
            this.txtNotes.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AccessibleDescription = "Dr";
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(13, 204);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "EXTRA NOTES:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(45, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "(IF ANY)";
            // 
            // frmDutyTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(416, 351);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dtLeaveTo);
            this.Controls.Add(this.dtLeaveFrom);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblTransferDoctor);
            this.Controls.Add(this.lblDutyDoctor);
            this.Controls.Add(this.txtTransferDocID);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDutyTransfer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doctors\' Duty Transfer";
            this.Load += new System.EventHandler(this.frmDutyTransfer_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.TextBox txtTransferDocID;
        private System.Windows.Forms.Label lblDutyDoctor;
        private System.Windows.Forms.Label lblTransferDoctor;
        private System.Windows.Forms.DateTimePicker dtLeaveTo;
        private System.Windows.Forms.DateTimePicker dtLeaveFrom;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}