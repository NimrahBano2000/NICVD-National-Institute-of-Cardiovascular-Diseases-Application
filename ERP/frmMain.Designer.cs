using System.Drawing;
using System.Windows.Forms;

namespace ERP
{
    partial class frmMain
    {
       // Size screenzSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, Screen.PrimaryScreen.WorkingArea.Height);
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.Menu_ShortCut = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnAddShortcut = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timerForBackGroundProcess = new System.Windows.Forms.Timer(this.components);
            this.timerForNotification = new System.Windows.Forms.Timer(this.components);
            this.cbo_Application = new System.Windows.Forms.ComboBox();
            this.lblLoginInStatus = new System.Windows.Forms.Label();
            this.radStatusStrip1 = new Telerik.WinControls.UI.RadStatusStrip();
            this.radMenu1 = new Telerik.WinControls.UI.RadMenu();
            this.lblModuleName = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.radClock1 = new Telerik.WinControls.UI.RadClock();
            this.radPanel1 = new Telerik.WinControls.UI.RadPanel();
            this.lblLogin = new System.Windows.Forms.Label();
            this.Menu_ShortCut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radStatusStrip1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radMenu1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radClock1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).BeginInit();
            this.radPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // Menu_ShortCut
            // 
            this.Menu_ShortCut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::ERP.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(19, 56);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(207, 68);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // timerForBackGroundProcess
            // 
            this.timerForBackGroundProcess.Interval = 600000;
            // 
            // timerForNotification
            // 
            this.timerForNotification.Interval = 3600000;
            // 
            // cbo_Application
            // 
            this.cbo_Application.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.cbo_Application.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbo_Application.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_Application.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbo_Application.FormattingEnabled = true;
            this.cbo_Application.Location = new System.Drawing.Point(1138, 697);
            this.cbo_Application.Name = "cbo_Application";
            this.cbo_Application.Size = new System.Drawing.Size(159, 29);
            this.cbo_Application.TabIndex = 42;
            this.cbo_Application.Visible = false;
            this.cbo_Application.SelectedIndexChanged += new System.EventHandler(this.cbo_Application_SelectedIndexChanged);
            // 
            // lblLoginInStatus
            // 
            this.lblLoginInStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginInStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginInStatus.ForeColor = System.Drawing.Color.Red;
            this.lblLoginInStatus.Location = new System.Drawing.Point(5, 393);
            this.lblLoginInStatus.Name = "lblLoginInStatus";
            this.lblLoginInStatus.Size = new System.Drawing.Size(924, 21);
            this.lblLoginInStatus.TabIndex = 43;
            this.lblLoginInStatus.Text = "Connect On";
            this.lblLoginInStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // radStatusStrip1
            // 
            this.radStatusStrip1.Location = new System.Drawing.Point(0, 858);
            this.radStatusStrip1.Name = "radStatusStrip1";
            this.radStatusStrip1.Size = new System.Drawing.Size(1112, 26);
            this.radStatusStrip1.TabIndex = 44;
            this.radStatusStrip1.ThemeName = "VisualStudio2022Light";
            // 
            // radMenu1
            // 
            this.radMenu1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radMenu1.Location = new System.Drawing.Point(0, 0);
            this.radMenu1.Name = "radMenu1";
            this.radMenu1.Size = new System.Drawing.Size(1112, 21);
            this.radMenu1.TabIndex = 45;
            this.radMenu1.ThemeName = "VisualStudio2022Light";
            // 
            // lblModuleName
            // 
            this.lblModuleName.BackColor = System.Drawing.Color.Transparent;
            this.lblModuleName.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModuleName.ForeColor = System.Drawing.Color.Black;
            this.lblModuleName.Location = new System.Drawing.Point(0, 356);
            this.lblModuleName.Name = "lblModuleName";
            this.lblModuleName.Size = new System.Drawing.Size(929, 34);
            this.lblModuleName.TabIndex = 46;
            this.lblModuleName.Text = "Module";
            this.lblModuleName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeading
            // 
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Trebuchet MS", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.DimGray;
            this.lblHeading.Location = new System.Drawing.Point(19, 127);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(507, 87);
            this.lblHeading.TabIndex = 47;
            this.lblHeading.Text = "Enterprise Resource Planning (ERP)";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radClock1
            // 
            this.radClock1.BackColor = System.Drawing.Color.Transparent;
            this.radClock1.Dock = System.Windows.Forms.DockStyle.Top;
            this.radClock1.Location = new System.Drawing.Point(0, 0);
            this.radClock1.Name = "radClock1";
            this.radClock1.Size = new System.Drawing.Size(137, 135);
            this.radClock1.TabIndex = 48;
            this.radClock1.ThemeName = "VisualStudio2022Light";
            // 
            // radPanel1
            // 
            this.radPanel1.BackColor = System.Drawing.Color.Transparent;
            this.radPanel1.Controls.Add(this.radClock1);
            this.radPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.radPanel1.Location = new System.Drawing.Point(975, 21);
            this.radPanel1.Name = "radPanel1";
            this.radPanel1.Size = new System.Drawing.Size(137, 837);
            this.radPanel1.TabIndex = 49;
            // 
            // lblLogin
            // 
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Font = new System.Drawing.Font("Trebuchet MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.ForeColor = System.Drawing.Color.Red;
            this.lblLogin.Location = new System.Drawing.Point(4, 419);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(924, 31);
            this.lblLogin.TabIndex = 50;
            this.lblLogin.Text = "Login";
            this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::ERP.Properties.Resources.hims_background2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1112, 884);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblModuleName);
            this.Controls.Add(this.lblLoginInStatus);
            this.Controls.Add(this.radPanel1);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.radMenu1);
            this.Controls.Add(this.radStatusStrip1);
            this.Controls.Add(this.cbo_Application);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IconScaling = Telerik.WinControls.Enumerations.ImageScaling.None;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "National Institute of Cardiovascular Diseases - ERP";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Menu_ShortCut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radStatusStrip1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radMenu1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radClock1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).EndInit();
            this.radPanel1.ResumeLayout(false);
            this.radPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip Menu_ShortCut;
        private System.Windows.Forms.ToolStripMenuItem btnAddShortcut;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timerForBackGroundProcess;
        private System.Windows.Forms.Timer timerForNotification;
        private System.Windows.Forms.ComboBox cbo_Application;
        private System.Windows.Forms.Label lblLoginInStatus;
        private Telerik.WinControls.UI.RadStatusStrip radStatusStrip1;
        private Telerik.WinControls.UI.RadMenu radMenu1;
        private System.Windows.Forms.Label lblModuleName;
        private System.Windows.Forms.Label lblHeading;
        //private Telerik.WinControls.Themes.VisualStudio2022LightTheme visualStudio2022LightTheme1;
        private Telerik.WinControls.UI.RadClock radClock1;
        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Label lblLogin;
    }
}