namespace HRMS.MasterSetup
{
    partial class frmMasterQualification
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            this.txtQualification = new MetroFramework.Controls.MetroTextBox();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.btnClose = new Telerik.WinControls.UI.RadButton();
            this.dtMasterQualification = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtMasterQualification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtMasterQualification.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // txtQualification
            // 
            // 
            // 
            // 
            this.txtQualification.CustomButton.Image = null;
            this.txtQualification.CustomButton.Location = new System.Drawing.Point(246, 1);
            this.txtQualification.CustomButton.Name = "";
            this.txtQualification.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtQualification.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtQualification.CustomButton.TabIndex = 1;
            this.txtQualification.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtQualification.CustomButton.UseSelectable = true;
            this.txtQualification.CustomButton.Visible = false;
            this.txtQualification.Lines = new string[0];
            this.txtQualification.Location = new System.Drawing.Point(152, 26);
            this.txtQualification.MaxLength = 32767;
            this.txtQualification.Name = "txtQualification";
            this.txtQualification.PasswordChar = '\0';
            this.txtQualification.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtQualification.SelectedText = "";
            this.txtQualification.SelectionLength = 0;
            this.txtQualification.SelectionStart = 0;
            this.txtQualification.ShortcutsEnabled = true;
            this.txtQualification.Size = new System.Drawing.Size(268, 23);
            this.txtQualification.TabIndex = 45;
            this.txtQualification.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtQualification.UseSelectable = true;
            this.txtQualification.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtQualification.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(234, 55);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 24);
            this.btnSave.TabIndex = 51;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 55);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 24);
            this.btnClear.TabIndex = 52;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(345, 520);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 53;
            this.btnClose.Text = "Exit";
            this.btnClose.ThemeName = "ControlDefault";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dtMasterQualification
            // 
            this.dtMasterQualification.Location = new System.Drawing.Point(12, 87);
            // 
            // 
            // 
            this.dtMasterQualification.MasterTemplate.AllowAddNewRow = false;
            this.dtMasterQualification.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn3.FieldName = "EducationID";
            gridViewTextBoxColumn3.HeaderText = "EducationID";
            gridViewTextBoxColumn3.IsVisible = false;
            gridViewTextBoxColumn3.Name = "EducationID";
            gridViewTextBoxColumn4.FieldName = "EducationLevel";
            gridViewTextBoxColumn4.HeaderText = "Qualification Name";
            gridViewTextBoxColumn4.Name = "EducationLevel";
            gridViewTextBoxColumn4.ReadOnly = true;
            gridViewTextBoxColumn4.Width = 298;
            gridViewCheckBoxColumn2.AllowFiltering = false;
            gridViewCheckBoxColumn2.AllowReorder = false;
            gridViewCheckBoxColumn2.AllowSearching = false;
            gridViewCheckBoxColumn2.AllowSort = false;
            gridViewCheckBoxColumn2.CheckFilteredRows = false;
            gridViewCheckBoxColumn2.EditMode = Telerik.WinControls.UI.EditMode.OnValueChange;
            gridViewCheckBoxColumn2.EnableExpressionEditor = false;
            gridViewCheckBoxColumn2.FieldName = "IsActive";
            gridViewCheckBoxColumn2.HeaderCheckBoxPosition = System.Windows.Forms.HorizontalAlignment.Left;
            gridViewCheckBoxColumn2.HeaderText = "Is Active";
            gridViewCheckBoxColumn2.Name = "IsActive";
            gridViewCheckBoxColumn2.Width = 90;
            this.dtMasterQualification.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewCheckBoxColumn2});
            this.dtMasterQualification.MasterTemplate.EnableFiltering = true;
            this.dtMasterQualification.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.dtMasterQualification.Name = "dtMasterQualification";
            this.dtMasterQualification.ShowGroupPanel = false;
            this.dtMasterQualification.Size = new System.Drawing.Size(408, 424);
            this.dtMasterQualification.TabIndex = 56;
            this.dtMasterQualification.ThemeName = "ControlDefault";
            this.dtMasterQualification.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvMasterDepartment_CellClick);
            this.dtMasterQualification.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvMasterDepartment_CellDoubleClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(12, 26);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(134, 25);
            this.radLabel1.TabIndex = 62;
            this.radLabel1.Text = "Add Qualification";
            this.radLabel1.ThemeName = "ControlDefault";
            // 
            // frmMasterQualification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(432, 550);
            this.ControlBox = false;
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dtMasterQualification);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtQualification);
            this.Name = "frmMasterQualification";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Qualification | Master Setup";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterQualification_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterQualification_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtMasterQualification.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtMasterQualification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MetroFramework.Controls.MetroTextBox txtQualification;
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadButton btnClose;
        private Telerik.WinControls.UI.RadGridView dtMasterQualification;
        private Telerik.WinControls.UI.RadLabel radLabel1;
    }
}