using System.Drawing;
using Telerik.WinControls.UI;

namespace Payroll.Transactions
{
    partial class PayrollDetailsForm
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
            this.Close = new System.Windows.Forms.Button();
            this.payrollDetails = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.payrollDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.payrollDetails.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // Close
            // 
            this.Close.Location = new System.Drawing.Point(320, 400);
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(160, 39);
            this.Close.TabIndex = 1;
            this.Close.Text = "Close";
            this.Close.UseVisualStyleBackColor = true;
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // payrollDetails
            // 
            this.payrollDetails.Location = new System.Drawing.Point(16, 16);
            this.payrollDetails.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            // 
            // 
            // 
            this.payrollDetails.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.payrollDetails.Name = "payrollDetails";
            this.payrollDetails.Size = new System.Drawing.Size(760, 344);
            this.payrollDetails.TabIndex = 2;
            // 
            // PayrollDetailsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.payrollDetails);
            this.Controls.Add(this.Close);
            this.Name = "PayrollDetailsForm";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "PayrollDetailsForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PayrollDetailsForm_FormClosed);
            this.Load += new System.EventHandler(this.PayrollDetailsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.payrollDetails.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.payrollDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Close;
        private RadGridView payrollDetails;
    }
}