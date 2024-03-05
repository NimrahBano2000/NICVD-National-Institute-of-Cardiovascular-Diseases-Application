namespace HRMS
{
    partial class frmMainBackup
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
            this.components = new System.ComponentModel.Container();
            this.Menu_ShortCut = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnAddShortcut = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.radMenu1 = new System.Windows.Forms.MenuStrip();
            this.pnlMenus = new System.Windows.Forms.Panel();
            this.Menu_ShortCut.SuspendLayout();
            this.SuspendLayout();
            // 
            // Menu_ShortCut
            // 
            this.Menu_ShortCut.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAddShortcut});
            this.Menu_ShortCut.Name = "Menu_ShortCut";
            this.Menu_ShortCut.Size = new System.Drawing.Size(145, 26);
            // 
            // btnAddShortcut
            // 
            this.btnAddShortcut.Name = "btnAddShortcut";
            this.btnAddShortcut.Size = new System.Drawing.Size(144, 22);
            this.btnAddShortcut.Text = "Add Shortcut";
            // 
            // statusStrip1
            // 
            this.statusStrip1.AutoSize = false;
            this.statusStrip1.Location = new System.Drawing.Point(0, 605);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(878, 27);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // radMenu1
            // 
            this.radMenu1.Location = new System.Drawing.Point(0, 0);
            this.radMenu1.Name = "radMenu1";
            this.radMenu1.Size = new System.Drawing.Size(878, 24);
            this.radMenu1.TabIndex = 37;
            this.radMenu1.Text = "menuStrip1";
            // 
            // pnlMenus
            // 
            this.pnlMenus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.pnlMenus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMenus.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMenus.Location = new System.Drawing.Point(668, 61);
            this.pnlMenus.Name = "pnlMenus";
            this.pnlMenus.Size = new System.Drawing.Size(210, 541);
            this.pnlMenus.TabIndex = 38;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 632);
            this.Controls.Add(this.pnlMenus);
            this.Controls.Add(this.radMenu1);
            this.Controls.Add(this.statusStrip1);
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Menu_ShortCut.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip Menu_ShortCut;
        private System.Windows.Forms.ToolStripMenuItem btnAddShortcut;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.MenuStrip radMenu1;
        private System.Windows.Forms.Panel pnlMenus;

    }
}