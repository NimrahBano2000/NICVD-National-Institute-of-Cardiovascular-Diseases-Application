namespace Payroll.Reports
{
    partial class GenerateSalarySlip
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
            this.btnGenerateSalarySlip = new System.Windows.Forms.Button();
            this.txtEmployeeId = new System.Windows.Forms.TextBox();
            this.labelEmployeeId = new System.Windows.Forms.Label();
            this.Load += new System.EventHandler(this.GenerateSalarySlip_Load);

            this.SuspendLayout();
            // 
            // btnGenerateSalarySlip
            // 
            this.btnGenerateSalarySlip.Location = new System.Drawing.Point(280, 304);
            this.btnGenerateSalarySlip.Name = "btnGenerateSalarySlip";
            this.btnGenerateSalarySlip.Size = new System.Drawing.Size(224, 71);
            this.btnGenerateSalarySlip.TabIndex = 0;
            this.btnGenerateSalarySlip.Text = "Generate Slip";
            this.btnGenerateSalarySlip.UseVisualStyleBackColor = true;
            this.btnGenerateSalarySlip.Click += new System.EventHandler(this.btnGenerateSalarySlip_Click);
            // 
            // txtEmployeeId
            // 
            this.txtEmployeeId.Location = new System.Drawing.Point(272, 88);
            this.txtEmployeeId.Name = "txtEmployeeId";
            this.txtEmployeeId.Size = new System.Drawing.Size(184, 26);
            this.txtEmployeeId.TabIndex = 1;
            // 
            // labelEmployeeId
            // 
            this.labelEmployeeId.AutoSize = true;
            this.labelEmployeeId.Location = new System.Drawing.Point(88, 88);
            this.labelEmployeeId.Name = "labelEmployeeId";
            this.labelEmployeeId.Size = new System.Drawing.Size(147, 20);
            this.labelEmployeeId.TabIndex = 2;
            this.labelEmployeeId.Text = "Enter Employee  ID";
            // 
            // GenerateSalarySlip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelEmployeeId);
            this.Controls.Add(this.txtEmployeeId);
            this.Controls.Add(this.btnGenerateSalarySlip);
            this.Name = "GenerateSalarySlip";
            this.Text = "GenerateSalarySlip";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerateSalarySlip;
        private System.Windows.Forms.TextBox txtEmployeeId;
        private System.Windows.Forms.Label labelEmployeeId;
    }
}