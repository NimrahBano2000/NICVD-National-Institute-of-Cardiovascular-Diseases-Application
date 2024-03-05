namespace HMS
{
    partial class frmChangePassword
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
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.metroPanel1 = new System.Windows.Forms.Panel();
            this.metroLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.txtRetypePassword = new Telerik.WinControls.UI.RadTextBox();
            this.txtNewPassword = new Telerik.WinControls.UI.RadTextBox();
            this.txtOldPassword = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.metroLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.lblUserName = new Telerik.WinControls.UI.RadLabel();
            this.metroPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRetypePassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNewPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOldPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblUserName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(0, 1);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(496, 35);
            this.pnlUCToolBar.TabIndex = 0;
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.lblUserName);
            this.metroPanel1.Controls.Add(this.metroLabel3);
            this.metroPanel1.Controls.Add(this.txtRetypePassword);
            this.metroPanel1.Controls.Add(this.txtNewPassword);
            this.metroPanel1.Controls.Add(this.txtOldPassword);
            this.metroPanel1.Controls.Add(this.metroLabel2);
            this.metroPanel1.Controls.Add(this.metroLabel1);
            this.metroPanel1.Location = new System.Drawing.Point(0, 39);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(496, 165);
            this.metroPanel1.TabIndex = 2;
            // 
            // metroLabel3
            // 
            this.metroLabel3.Location = new System.Drawing.Point(114, 121);
            this.metroLabel3.Name = "metroLabel3";
            this.metroLabel3.Size = new System.Drawing.Size(91, 18);
            this.metroLabel3.TabIndex = 14;
            this.metroLabel3.Text = "Retype Password";
            // 
            // txtRetypePassword
            // 
            this.txtRetypePassword.Location = new System.Drawing.Point(226, 121);
            this.txtRetypePassword.Name = "txtRetypePassword";
            this.txtRetypePassword.PasswordChar = '*';
            this.txtRetypePassword.Size = new System.Drawing.Size(146, 20);
            this.txtRetypePassword.TabIndex = 13;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(226, 93);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '*';
            this.txtNewPassword.Size = new System.Drawing.Size(146, 20);
            this.txtNewPassword.TabIndex = 11;
            // 
            // txtOldPassword
            // 
            this.txtOldPassword.Location = new System.Drawing.Point(226, 65);
            this.txtOldPassword.Name = "txtOldPassword";
            this.txtOldPassword.PasswordChar = '*';
            this.txtOldPassword.Size = new System.Drawing.Size(146, 20);
            this.txtOldPassword.TabIndex = 10;
            this.txtOldPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.mtxtComputerID_KeyDown);
            // 
            // metroLabel2
            // 
            this.metroLabel2.Location = new System.Drawing.Point(114, 93);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(79, 18);
            this.metroLabel2.TabIndex = 4;
            this.metroLabel2.Text = "New Password";
            // 
            // metroLabel1
            // 
            this.metroLabel1.Location = new System.Drawing.Point(114, 64);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(74, 18);
            this.metroLabel1.TabIndex = 3;
            this.metroLabel1.Text = "Old Password";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = false;
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Calibri", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.Location = new System.Drawing.Point(103, 12);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(316, 35);
            this.lblUserName.TabIndex = 15;
            this.lblUserName.Text = "UserName";
            this.lblUserName.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUserName.ThemeName = "Office2019Dark";
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(498, 209);
            this.Controls.Add(this.metroPanel1);
            this.Controls.Add(this.pnlUCToolBar);
            this.MaximizeBox = false;
            this.Name = "frmChangePassword";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtRetypePassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNewPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOldPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.metroLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblUserName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlUCToolBar;
        private System.Windows.Forms.Panel metroPanel1;
        private Telerik.WinControls.UI.RadLabel metroLabel2;
        private Telerik.WinControls.UI.RadLabel metroLabel1;
        private Telerik.WinControls.UI.RadTextBox txtNewPassword;
        private Telerik.WinControls.UI.RadTextBox txtOldPassword;
        private Telerik.WinControls.UI.RadLabel metroLabel3;
        private Telerik.WinControls.UI.RadTextBox txtRetypePassword;
        private Telerik.WinControls.UI.RadLabel lblUserName;
    }
}