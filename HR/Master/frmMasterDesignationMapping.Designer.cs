namespace HRMS.Master
{
    partial class frmMasterDesignationMapping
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.btnSave = new Telerik.WinControls.UI.RadButton();
            this.btnClose = new Telerik.WinControls.UI.RadButton();
            this.cbDepartment = new Telerik.WinControls.UI.RadDropDownList();
            this.txtDesignation = new Telerik.WinControls.UI.RadTextBox();
            this.txtApproved = new Telerik.WinControls.UI.RadTextBox();
            this.txtVacantPos = new Telerik.WinControls.UI.RadTextBox();
            this.txtFilledPositions = new Telerik.WinControls.UI.RadTextBox();
            this.metroToolTip1 = new MetroFramework.Components.MetroToolTip();
            this.btnAdd = new Telerik.WinControls.UI.RadButton();
            this.picSearch = new System.Windows.Forms.PictureBox();
            this.btnClear = new Telerik.WinControls.UI.RadButton();
            this.DesignationAlert = new Telerik.WinControls.UI.RadDesktopAlert(this.components);
            this.dgvDesignations = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.chkActive = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApproved)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVacantPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilledPositions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignations.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(236, 423);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(55, 20);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save";
            this.btnSave.ThemeName = "ControlDefault";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(353, 423);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(55, 20);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Exit";
            this.btnClose.ThemeName = "ControlDefault";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // cbDepartment
            // 
            this.cbDepartment.DropDownAnimationEnabled = true;
            this.cbDepartment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbDepartment.Location = new System.Drawing.Point(161, 77);
            this.cbDepartment.Name = "cbDepartment";
            this.cbDepartment.Size = new System.Drawing.Size(198, 20);
            this.cbDepartment.TabIndex = 0;
            this.cbDepartment.ThemeName = "ControlDefault";
            this.cbDepartment.SelectedValueChanged += new System.EventHandler(this.cbDepartment_SelectedValueChanged);
            // 
            // txtDesignation
            // 
            this.txtDesignation.BackColor = System.Drawing.Color.Transparent;
            this.txtDesignation.Location = new System.Drawing.Point(194, 25);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(165, 20);
            this.txtDesignation.TabIndex = 0;
            this.txtDesignation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDesignation.ThemeName = "ControlDefault";
            // 
            // txtApproved
            // 
            this.txtApproved.Location = new System.Drawing.Point(184, 384);
            this.txtApproved.Name = "txtApproved";
            this.txtApproved.Size = new System.Drawing.Size(46, 20);
            this.txtApproved.TabIndex = 52;
            this.txtApproved.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtApproved.ThemeName = "ControlDefault";
            // 
            // txtVacantPos
            // 
            this.txtVacantPos.BackColor = System.Drawing.Color.SkyBlue;
            this.txtVacantPos.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVacantPos.ForeColor = System.Drawing.Color.Black;
            this.txtVacantPos.Location = new System.Drawing.Point(184, 423);
            this.txtVacantPos.Name = "txtVacantPos";
            this.txtVacantPos.ReadOnly = true;
            this.txtVacantPos.Size = new System.Drawing.Size(46, 20);
            this.txtVacantPos.TabIndex = 55;
            this.txtVacantPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtVacantPos.ThemeName = "ControlDefault";
            // 
            // txtFilledPositions
            // 
            this.txtFilledPositions.BackColor = System.Drawing.Color.Gold;
            this.txtFilledPositions.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilledPositions.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtFilledPositions.Location = new System.Drawing.Point(362, 384);
            this.txtFilledPositions.Name = "txtFilledPositions";
            this.txtFilledPositions.ReadOnly = true;
            this.txtFilledPositions.Size = new System.Drawing.Size(46, 20);
            this.txtFilledPositions.TabIndex = 57;
            this.txtFilledPositions.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFilledPositions.ThemeName = "ControlDefault";
            // 
            // metroToolTip1
            // 
            this.metroToolTip1.Style = MetroFramework.MetroColorStyle.Blue;
            this.metroToolTip1.StyleManager = null;
            this.metroToolTip1.Theme = MetroFramework.MetroThemeStyle.Light;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(270, 50);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(89, 20);
            this.btnAdd.TabIndex = 58;
            this.btnAdd.Text = "Add";
            this.btnAdd.ThemeName = "ControlDefault";
            this.metroToolTip1.SetToolTip(this.btnAdd, "Add a new Designation");
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // picSearch
            // 
            this.picSearch.BackColor = System.Drawing.Color.Transparent;
            this.picSearch.Image = global::HRMS.Properties.Resources.animated_search;
            this.picSearch.Location = new System.Drawing.Point(163, 23);
            this.picSearch.Name = "picSearch";
            this.picSearch.Size = new System.Drawing.Size(27, 25);
            this.picSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearch.TabIndex = 51;
            this.picSearch.TabStop = false;
            this.metroToolTip1.SetToolTip(this.picSearch, "Search Designation");
            this.picSearch.Click += new System.EventHandler(this.picSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(295, 423);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(55, 20);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.ThemeName = "ControlDefault";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvDesignations
            // 
            this.dgvDesignations.Location = new System.Drawing.Point(23, 103);
            // 
            // 
            // 
            this.dgvDesignations.MasterTemplate.AllowAddNewRow = false;
            this.dgvDesignations.MasterTemplate.AutoGenerateColumns = false;
            this.dgvDesignations.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "id";
            gridViewTextBoxColumn1.HeaderText = "id";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "id";
            gridViewTextBoxColumn1.Width = 44;
            gridViewTextBoxColumn2.FieldName = "DesignationID";
            gridViewTextBoxColumn2.HeaderText = "DesignationID";
            gridViewTextBoxColumn2.IsVisible = false;
            gridViewTextBoxColumn2.Name = "DesignationID";
            gridViewTextBoxColumn3.FieldName = "departmentid";
            gridViewTextBoxColumn3.HeaderText = "departmentid";
            gridViewTextBoxColumn3.IsVisible = false;
            gridViewTextBoxColumn3.Name = "departmentid";
            gridViewTextBoxColumn3.ReadOnly = true;
            gridViewTextBoxColumn3.Width = 279;
            gridViewTextBoxColumn4.FieldName = "Designation";
            gridViewTextBoxColumn4.HeaderText = "Designation";
            gridViewTextBoxColumn4.Name = "Designation";
            gridViewTextBoxColumn4.ReadOnly = true;
            gridViewTextBoxColumn4.Width = 262;
            gridViewTextBoxColumn5.FieldName = "DivisionName";
            gridViewTextBoxColumn5.HeaderText = "Division";
            gridViewTextBoxColumn5.IsVisible = false;
            gridViewTextBoxColumn5.Name = "DivisionName";
            gridViewTextBoxColumn5.Width = 118;
            gridViewCheckBoxColumn1.AllowFiltering = false;
            gridViewCheckBoxColumn1.AllowReorder = false;
            gridViewCheckBoxColumn1.AllowSearching = false;
            gridViewCheckBoxColumn1.FieldName = "IsActive";
            gridViewCheckBoxColumn1.HeaderText = "Is Active";
            gridViewCheckBoxColumn1.Name = "IsActive";
            gridViewCheckBoxColumn1.Width = 103;
            this.dgvDesignations.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewCheckBoxColumn1});
            this.dgvDesignations.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvDesignations.Name = "dgvDesignations";
            this.dgvDesignations.ShowGroupPanel = false;
            this.dgvDesignations.Size = new System.Drawing.Size(385, 263);
            this.dgvDesignations.TabIndex = 59;
            this.dgvDesignations.ThemeName = "ControlDefault";
            this.dgvDesignations.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvDesignations_CellClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel1.Location = new System.Drawing.Point(14, 23);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(143, 25);
            this.radLabel1.TabIndex = 60;
            this.radLabel1.Text = "Designation Name";
            // 
            // radLabel2
            // 
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel2.Location = new System.Drawing.Point(62, 72);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(95, 25);
            this.radLabel2.TabIndex = 60;
            this.radLabel2.Text = "Department";
            // 
            // radLabel3
            // 
            this.radLabel3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel3.Location = new System.Drawing.Point(31, 382);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(149, 25);
            this.radLabel3.TabIndex = 60;
            this.radLabel3.Text = "Approved Positions";
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel4.Location = new System.Drawing.Point(243, 382);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(116, 25);
            this.radLabel4.TabIndex = 60;
            this.radLabel4.Text = "Filled Positions";
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel5.Location = new System.Drawing.Point(53, 418);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(127, 25);
            this.radLabel5.TabIndex = 60;
            this.radLabel5.Text = "Vacant Positions";
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Location = new System.Drawing.Point(362, 19);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(41, 31);
            this.chkActive.TabIndex = 61;
            this.chkActive.Text = "Active";
            this.chkActive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkActive.UseVisualStyleBackColor = true;
            // 
            // frmMasterDesignationMapping
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(435, 468);
            this.ControlBox = false;
            this.Controls.Add(this.chkActive);
            this.Controls.Add(this.radLabel5);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radLabel3);
            this.Controls.Add(this.radLabel2);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.dgvDesignations);
            this.Controls.Add(this.txtFilledPositions);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.picSearch);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtApproved);
            this.Controls.Add(this.cbDepartment);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtVacantPos);
            this.Name = "frmMasterDesignationMapping";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Designation Mapping | Master Setup";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMasterDesignation_FormClosed);
            this.Load += new System.EventHandler(this.frmMasterDesignation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtApproved)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtVacantPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFilledPositions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAdd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignations.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDesignations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadButton btnSave;
        private Telerik.WinControls.UI.RadButton btnClose;
        private Telerik.WinControls.UI.RadDropDownList cbDepartment;
        private Telerik.WinControls.UI.RadTextBox txtDesignation;
        private System.Windows.Forms.PictureBox picSearch;
        private Telerik.WinControls.UI.RadTextBox txtApproved;
        private Telerik.WinControls.UI.RadTextBox txtVacantPos;
        private Telerik.WinControls.UI.RadTextBox txtFilledPositions;
        private MetroFramework.Components.MetroToolTip metroToolTip1;
        private Telerik.WinControls.UI.RadButton btnAdd;
        private Telerik.WinControls.UI.RadButton btnClear;
        private Telerik.WinControls.UI.RadDesktopAlert DesignationAlert;
        private Telerik.WinControls.UI.RadGridView dgvDesignations;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private System.Windows.Forms.CheckBox chkActive;
    }
}