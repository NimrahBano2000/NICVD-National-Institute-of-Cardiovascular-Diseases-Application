namespace HRMS.MasterSetup
{
    partial class frmEmployeeLetter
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
            Telerik.WinControls.UI.GridViewCommandColumn gridViewCommandColumn1 = new Telerik.WinControls.UI.GridViewCommandColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.cbLetter = new Telerik.WinControls.UI.RadDropDownList();
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroLabel2 = new MetroFramework.Controls.MetroLabel();
            this.txtLetterRef = new Telerik.WinControls.UI.RadTextBox();
            this.metroLabel4 = new MetroFramework.Controls.MetroLabel();
            this.txtEmpID = new Telerik.WinControls.UI.RadTextBox();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.dgvLetters = new Telerik.WinControls.UI.RadGridView();
            this.metroLabel5 = new MetroFramework.Controls.MetroLabel();
            this.btnOpen = new Telerik.WinControls.UI.RadButton();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.lblEmpName = new Telerik.WinControls.UI.RadLabel();
            this.lblDesignation = new Telerik.WinControls.UI.RadLabel();
            this.metroPanel2 = new MetroFramework.Controls.MetroPanel();
            this.lblDept = new Telerik.WinControls.UI.RadLabel();
            this.radSeparator1 = new Telerik.WinControls.UI.RadSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.cbLetter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLetterRef)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmpID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLetters)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLetters.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnOpen)).BeginInit();
            this.metroPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmpName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).BeginInit();
            this.metroPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).BeginInit();
            this.SuspendLayout();
            // 
            // cbLetter
            // 
            this.cbLetter.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbLetter.Location = new System.Drawing.Point(38, 139);
            this.cbLetter.Name = "cbLetter";
            this.cbLetter.Size = new System.Drawing.Size(153, 20);
            this.cbLetter.TabIndex = 1;
            this.cbLetter.ThemeName = "TelerikMetroBlue";
            this.cbLetter.UseCompatibleTextRendering = false;
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(38, 117);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(73, 19);
            this.metroLabel1.TabIndex = 2;
            this.metroLabel1.Text = "Letter Type";
            // 
            // metroLabel2
            // 
            this.metroLabel2.AutoSize = true;
            this.metroLabel2.Location = new System.Drawing.Point(201, 117);
            this.metroLabel2.Name = "metroLabel2";
            this.metroLabel2.Size = new System.Drawing.Size(129, 19);
            this.metroLabel2.TabIndex = 2;
            this.metroLabel2.Text = "Letter Reference No.";
            // 
            // txtLetterRef
            // 
            this.txtLetterRef.Location = new System.Drawing.Point(201, 139);
            this.txtLetterRef.MaxLength = 15;
            this.txtLetterRef.Name = "txtLetterRef";
            this.txtLetterRef.Size = new System.Drawing.Size(153, 20);
            this.txtLetterRef.TabIndex = 2;
            this.txtLetterRef.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLetterRef.ThemeName = "TelerikMetroBlue";
            // 
            // metroLabel4
            // 
            this.metroLabel4.AutoSize = true;
            this.metroLabel4.Location = new System.Drawing.Point(38, 63);
            this.metroLabel4.Name = "metroLabel4";
            this.metroLabel4.Size = new System.Drawing.Size(92, 19);
            this.metroLabel4.TabIndex = 2;
            this.metroLabel4.Text = "Employee No.";
            // 
            // txtEmpID
            // 
            this.txtEmpID.Location = new System.Drawing.Point(38, 85);
            this.txtEmpID.MaxLength = 5;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(92, 20);
            this.txtEmpID.TabIndex = 0;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.ThemeName = "TelerikMetroBlue";
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown_1);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.radTextBox3_KeyPress);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(449, 139);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 20);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "TelerikMetroBlue";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dgvLetters
            // 
            this.dgvLetters.Location = new System.Drawing.Point(23, 199);
            // 
            // 
            // 
            this.dgvLetters.MasterTemplate.AllowAddNewRow = false;
            this.dgvLetters.MasterTemplate.AllowColumnReorder = false;
            this.dgvLetters.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "id";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "id";
            gridViewTextBoxColumn2.FieldName = "LetterType";
            gridViewTextBoxColumn2.HeaderText = "Letter Type";
            gridViewTextBoxColumn2.Name = "LetterType";
            gridViewTextBoxColumn2.Width = 215;
            gridViewTextBoxColumn3.FieldName = "LetterRefNo";
            gridViewTextBoxColumn3.HeaderText = "Letter Reference No.";
            gridViewTextBoxColumn3.Name = "LetterRefNo";
            gridViewTextBoxColumn3.Width = 215;
            gridViewTextBoxColumn4.FieldName = "filename";
            gridViewTextBoxColumn4.HeaderText = "Filename";
            gridViewTextBoxColumn4.IsVisible = false;
            gridViewTextBoxColumn4.Name = "filename";
            gridViewTextBoxColumn4.Width = 42;
            gridViewCommandColumn1.FieldName = "openletter";
            gridViewCommandColumn1.HeaderText = "";
            gridViewCommandColumn1.Name = "openletter";
            gridViewCommandColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCommandColumn1.Width = 84;
            gridViewTextBoxColumn5.FieldName = "extension";
            gridViewTextBoxColumn5.HeaderText = "extension";
            gridViewTextBoxColumn5.IsVisible = false;
            gridViewTextBoxColumn5.Name = "extension";
            gridViewTextBoxColumn5.Width = 46;
            this.dgvLetters.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewCommandColumn1,
            gridViewTextBoxColumn5});
            this.dgvLetters.MasterTemplate.EnableGrouping = false;
            this.dgvLetters.MasterTemplate.ShowFilteringRow = false;
            this.dgvLetters.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvLetters.Name = "dgvLetters";
            this.dgvLetters.Padding = new System.Windows.Forms.Padding(1);
            this.dgvLetters.ReadOnly = true;
            this.dgvLetters.Size = new System.Drawing.Size(535, 175);
            this.dgvLetters.TabIndex = 5;
            this.dgvLetters.ThemeName = "Desert";
            this.dgvLetters.CommandCellClick += new Telerik.WinControls.UI.CommandCellClickEventHandler(this.dgvLetters_CommandCellClick);
            // 
            // metroLabel5
            // 
            this.metroLabel5.AutoSize = true;
            this.metroLabel5.Location = new System.Drawing.Point(23, 177);
            this.metroLabel5.Name = "metroLabel5";
            this.metroLabel5.Size = new System.Drawing.Size(139, 19);
            this.metroLabel5.TabIndex = 2;
            this.metroLabel5.Text = "Previous Issued Letters";
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(352, 139);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(91, 20);
            this.btnOpen.TabIndex = 4;
            this.btnOpen.Text = "Browse Letter";
            this.btnOpen.ThemeName = "TelerikMetroBlue";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // metroPanel1
            // 
            this.metroPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.metroPanel1.Controls.Add(this.lblEmpName);
            this.metroPanel1.Controls.Add(this.lblDesignation);
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(201, 85);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(357, 20);
            this.metroPanel1.TabIndex = 55;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // lblEmpName
            // 
            this.lblEmpName.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblEmpName.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpName.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblEmpName.Location = new System.Drawing.Point(0, 0);
            this.lblEmpName.Name = "lblEmpName";
            this.lblEmpName.Size = new System.Drawing.Size(88, 20);
            this.lblEmpName.TabIndex = 52;
            this.lblEmpName.Text = "EmployeeName";
            this.lblEmpName.ThemeName = "VisualStudio2012Dark";
            this.lblEmpName.Visible = false;
            // 
            // lblDesignation
            // 
            this.lblDesignation.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDesignation.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblDesignation.Location = new System.Drawing.Point(238, 0);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(119, 20);
            this.lblDesignation.TabIndex = 52;
            this.lblDesignation.Text = "EmployeeDesignation";
            this.lblDesignation.ThemeName = "VisualStudio2012Dark";
            this.lblDesignation.Visible = false;
            // 
            // metroPanel2
            // 
            this.metroPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.metroPanel2.Controls.Add(this.lblDept);
            this.metroPanel2.HorizontalScrollbarBarColor = true;
            this.metroPanel2.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel2.HorizontalScrollbarSize = 10;
            this.metroPanel2.Location = new System.Drawing.Point(379, 109);
            this.metroPanel2.Name = "metroPanel2";
            this.metroPanel2.Size = new System.Drawing.Size(179, 20);
            this.metroPanel2.TabIndex = 56;
            this.metroPanel2.VerticalScrollbarBarColor = true;
            this.metroPanel2.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel2.VerticalScrollbarSize = 10;
            // 
            // lblDept
            // 
            this.lblDept.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDept.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDept.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblDept.Location = new System.Drawing.Point(96, 0);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(83, 20);
            this.lblDept.TabIndex = 52;
            this.lblDept.Text = "EmployeeDept";
            this.lblDept.ThemeName = "VisualStudio2012Dark";
            this.lblDept.Visible = false;
            // 
            // radSeparator1
            // 
            this.radSeparator1.BackColor = System.Drawing.Color.Transparent;
            this.radSeparator1.Location = new System.Drawing.Point(175, 77);
            this.radSeparator1.Name = "radSeparator1";
            this.radSeparator1.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.radSeparator1.Size = new System.Drawing.Size(20, 56);
            this.radSeparator1.TabIndex = 57;
            // 
            // frmEmployeeLetter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 407);
            this.Controls.Add(this.metroPanel2);
            this.Controls.Add(this.metroPanel1);
            this.Controls.Add(this.dgvLetters);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.txtLetterRef);
            this.Controls.Add(this.metroLabel4);
            this.Controls.Add(this.metroLabel5);
            this.Controls.Add(this.metroLabel2);
            this.Controls.Add(this.metroLabel1);
            this.Controls.Add(this.cbLetter);
            this.Controls.Add(this.radSeparator1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEmployeeLetter";
            this.Resizable = false;
            this.ShowIcon = false;
            this.Style = MetroFramework.MetroColorStyle.Default;
            this.Text = "Employee Letter Screen";
            this.Load += new System.EventHandler(this.frmEmployeeLetter_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.cbLetter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLetterRef)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmpID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLetters.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLetters)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnOpen)).EndInit();
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblEmpName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDesignation)).EndInit();
            this.metroPanel2.ResumeLayout(false);
            this.metroPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSeparator1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadDropDownList cbLetter;
        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroLabel metroLabel2;
        private Telerik.WinControls.UI.RadTextBox txtLetterRef;
        private MetroFramework.Controls.MetroLabel metroLabel4;
        private Telerik.WinControls.UI.RadTextBox txtEmpID;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadGridView dgvLetters;
        private MetroFramework.Controls.MetroLabel metroLabel5;
        private Telerik.WinControls.UI.RadButton btnOpen;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private Telerik.WinControls.UI.RadLabel lblEmpName;
        private Telerik.WinControls.UI.RadLabel lblDesignation;
        private MetroFramework.Controls.MetroPanel metroPanel2;
        private Telerik.WinControls.UI.RadLabel lblDept;
        private Telerik.WinControls.UI.RadSeparator radSeparator1;
    }
}