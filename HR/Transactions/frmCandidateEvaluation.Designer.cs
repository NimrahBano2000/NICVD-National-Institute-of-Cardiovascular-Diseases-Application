
namespace HRMS
{
    partial class frmCandidateEvaluation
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn8 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn9 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn1 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.GridViewDateTimeColumn gridViewDateTimeColumn2 = new Telerik.WinControls.UI.GridViewDateTimeColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn10 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn11 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn12 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn13 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn14 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn15 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn16 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn1 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.GridViewCheckBoxColumn gridViewCheckBoxColumn2 = new Telerik.WinControls.UI.GridViewCheckBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition3 = new Telerik.WinControls.UI.TableViewDefinition();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCandidateEvaluation));
            this.pnlUCToolBar = new System.Windows.Forms.Panel();
            this.dgvQualification = new Telerik.WinControls.UI.RadGridView();
            this.dgvEmployement = new Telerik.WinControls.UI.RadGridView();
            this.dgvEvaluation = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQualification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQualification.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployement)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployement.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUCToolBar
            // 
            this.pnlUCToolBar.Location = new System.Drawing.Point(2, 3);
            this.pnlUCToolBar.Name = "pnlUCToolBar";
            this.pnlUCToolBar.Size = new System.Drawing.Size(880, 27);
            this.pnlUCToolBar.TabIndex = 224;
            // 
            // dgvQualification
            // 
            this.dgvQualification.Location = new System.Drawing.Point(3, 36);
            // 
            // 
            // 
            this.dgvQualification.MasterTemplate.AllowAddNewRow = false;
            this.dgvQualification.MasterTemplate.AllowColumnReorder = false;
            this.dgvQualification.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn1.FieldName = "CandidateID";
            gridViewTextBoxColumn1.HeaderText = "CandidateID";
            gridViewTextBoxColumn1.IsVisible = false;
            gridViewTextBoxColumn1.Name = "CandidateID";
            gridViewTextBoxColumn2.FieldName = "UniversityName";
            gridViewTextBoxColumn2.HeaderText = "University Name";
            gridViewTextBoxColumn2.Name = "UniversityName";
            gridViewTextBoxColumn2.Width = 242;
            gridViewTextBoxColumn3.FieldName = "StudyField";
            gridViewTextBoxColumn3.HeaderText = "Subject /Field";
            gridViewTextBoxColumn3.Name = "StudyField";
            gridViewTextBoxColumn3.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn3.Width = 162;
            gridViewTextBoxColumn4.FieldName = "EducationLevel";
            gridViewTextBoxColumn4.HeaderText = "Education Level";
            gridViewTextBoxColumn4.Name = "EducationLevel";
            gridViewTextBoxColumn4.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn4.Width = 204;
            gridViewTextBoxColumn5.FieldName = "GradeCGPA";
            gridViewTextBoxColumn5.HeaderText = "Grade / CGPA";
            gridViewTextBoxColumn5.Name = "GradeCGPA";
            gridViewTextBoxColumn5.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn5.Width = 128;
            gridViewTextBoxColumn6.FieldName = "PassingYear";
            gridViewTextBoxColumn6.HeaderText = "Passing Year";
            gridViewTextBoxColumn6.Name = "PassingYear";
            gridViewTextBoxColumn6.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn6.Width = 127;
            this.dgvQualification.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6});
            this.dgvQualification.MasterTemplate.EnableGrouping = false;
            this.dgvQualification.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvQualification.Name = "dgvQualification";
            this.dgvQualification.ReadOnly = true;
            this.dgvQualification.Size = new System.Drawing.Size(880, 92);
            this.dgvQualification.TabIndex = 225;
            this.dgvQualification.ThemeName = "ControlDefault";
            this.dgvQualification.TitleText = "Selected Candidate Previous Qualification Details";
            // 
            // dgvEmployement
            // 
            this.dgvEmployement.Location = new System.Drawing.Point(3, 134);
            // 
            // 
            // 
            this.dgvEmployement.MasterTemplate.AllowAddNewRow = false;
            this.dgvEmployement.MasterTemplate.AllowColumnReorder = false;
            this.dgvEmployement.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn7.FieldName = "CandidateID";
            gridViewTextBoxColumn7.HeaderText = "CandidateID";
            gridViewTextBoxColumn7.IsVisible = false;
            gridViewTextBoxColumn7.Name = "CandidateID";
            gridViewTextBoxColumn8.FieldName = "CompanyName";
            gridViewTextBoxColumn8.HeaderText = "Previous Company";
            gridViewTextBoxColumn8.Name = "CompanyName";
            gridViewTextBoxColumn8.TextAlignment = System.Drawing.ContentAlignment.BottomLeft;
            gridViewTextBoxColumn8.Width = 359;
            gridViewTextBoxColumn9.FieldName = "Designation";
            gridViewTextBoxColumn9.HeaderText = "Designation";
            gridViewTextBoxColumn9.Name = "Designation";
            gridViewTextBoxColumn9.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn9.Width = 216;
            gridViewDateTimeColumn1.FieldName = "ServiceStart";
            gridViewDateTimeColumn1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            gridViewDateTimeColumn1.HeaderText = "Service From";
            gridViewDateTimeColumn1.Name = "ServiceStart";
            gridViewDateTimeColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn1.Width = 144;
            gridViewDateTimeColumn2.FieldName = "ServiceEnd";
            gridViewDateTimeColumn2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            gridViewDateTimeColumn2.HeaderText = "Service To";
            gridViewDateTimeColumn2.Name = "ServiceEnd";
            gridViewDateTimeColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewDateTimeColumn2.Width = 143;
            this.dgvEmployement.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn7,
            gridViewTextBoxColumn8,
            gridViewTextBoxColumn9,
            gridViewDateTimeColumn1,
            gridViewDateTimeColumn2});
            this.dgvEmployement.MasterTemplate.EnableGrouping = false;
            this.dgvEmployement.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.dgvEmployement.Name = "dgvEmployement";
            this.dgvEmployement.ReadOnly = true;
            this.dgvEmployement.Size = new System.Drawing.Size(880, 92);
            this.dgvEmployement.TabIndex = 225;
            this.dgvEmployement.ThemeName = "ControlDefault";
            this.dgvEmployement.TitleText = "Selected Candidate Previous Employee Details";
            // 
            // dgvEvaluation
            // 
            this.dgvEvaluation.Location = new System.Drawing.Point(3, 232);
            // 
            // 
            // 
            this.dgvEvaluation.MasterTemplate.AllowAddNewRow = false;
            this.dgvEvaluation.MasterTemplate.AllowColumnReorder = false;
            this.dgvEvaluation.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            gridViewTextBoxColumn10.FieldName = "CandidateID";
            gridViewTextBoxColumn10.HeaderText = "CandidateID";
            gridViewTextBoxColumn10.IsVisible = false;
            gridViewTextBoxColumn10.Name = "CandidateID";
            gridViewTextBoxColumn11.FieldName = "Name";
            gridViewTextBoxColumn11.HeaderText = "Name";
            gridViewTextBoxColumn11.Name = "Name";
            gridViewTextBoxColumn11.ReadOnly = true;
            gridViewTextBoxColumn11.Width = 127;
            gridViewTextBoxColumn12.FieldName = "FatherName";
            gridViewTextBoxColumn12.HeaderText = "Father Name";
            gridViewTextBoxColumn12.Name = "FatherName";
            gridViewTextBoxColumn12.ReadOnly = true;
            gridViewTextBoxColumn12.Width = 127;
            gridViewTextBoxColumn13.FieldName = "ContactNo";
            gridViewTextBoxColumn13.HeaderText = "ContactNo";
            gridViewTextBoxColumn13.Name = "ContactNo";
            gridViewTextBoxColumn13.ReadOnly = true;
            gridViewTextBoxColumn13.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn13.Width = 101;
            gridViewTextBoxColumn14.FieldName = "CNIC";
            gridViewTextBoxColumn14.HeaderText = "CNIC";
            gridViewTextBoxColumn14.Name = "CNIC";
            gridViewTextBoxColumn14.ReadOnly = true;
            gridViewTextBoxColumn14.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn14.Width = 101;
            gridViewTextBoxColumn15.FieldName = "Designation";
            gridViewTextBoxColumn15.HeaderText = "Designation";
            gridViewTextBoxColumn15.Name = "Designation";
            gridViewTextBoxColumn15.ReadOnly = true;
            gridViewTextBoxColumn15.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn15.Width = 127;
            gridViewTextBoxColumn16.FieldName = "DomicileCity";
            gridViewTextBoxColumn16.HeaderText = "Domicile City";
            gridViewTextBoxColumn16.Name = "DomicileCity";
            gridViewTextBoxColumn16.ReadOnly = true;
            gridViewTextBoxColumn16.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewTextBoxColumn16.Width = 122;
            gridViewCheckBoxColumn1.HeaderText = "Select";
            gridViewCheckBoxColumn1.Name = "Selected";
            gridViewCheckBoxColumn1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCheckBoxColumn1.Width = 81;
            gridViewCheckBoxColumn2.HeaderText = "Reject";
            gridViewCheckBoxColumn2.Name = "Rejected";
            gridViewCheckBoxColumn2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            gridViewCheckBoxColumn2.Width = 80;
            this.dgvEvaluation.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn10,
            gridViewTextBoxColumn11,
            gridViewTextBoxColumn12,
            gridViewTextBoxColumn13,
            gridViewTextBoxColumn14,
            gridViewTextBoxColumn15,
            gridViewTextBoxColumn16,
            gridViewCheckBoxColumn1,
            gridViewCheckBoxColumn2});
            this.dgvEvaluation.MasterTemplate.EnableGrouping = false;
            this.dgvEvaluation.MasterTemplate.ViewDefinition = tableViewDefinition3;
            this.dgvEvaluation.Name = "dgvEvaluation";
            this.dgvEvaluation.Size = new System.Drawing.Size(880, 498);
            this.dgvEvaluation.TabIndex = 228;
            this.dgvEvaluation.ThemeName = "ControlDefault";
            this.dgvEvaluation.TitleText = "Candidate Basic Information";
            this.dgvEvaluation.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvEvaluation_CellClick);
            // 
            // frmCandidateEvaluation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(885, 742);
            this.Controls.Add(this.dgvEvaluation);
            this.Controls.Add(this.dgvEmployement);
            this.Controls.Add(this.dgvQualification);
            this.Controls.Add(this.pnlUCToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCandidateEvaluation";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Candidate Evaluation";
            this.ThemeName = "ControlDefault";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmBinCard_FormClosed);
            this.Load += new System.EventHandler(this.frmBinCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQualification.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQualification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployement.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployement)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvaluation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlUCToolBar;
        private Telerik.WinControls.UI.RadGridView dgvQualification;
        private Telerik.WinControls.UI.RadGridView dgvEmployement;
        private Telerik.WinControls.UI.RadGridView dgvEvaluation;
    }
}