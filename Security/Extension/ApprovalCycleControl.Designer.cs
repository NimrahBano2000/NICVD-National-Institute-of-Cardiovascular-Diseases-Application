
namespace Security
{
    partial class ApprovalCycleControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.radStepProgressBar1 = new Telerik.WinControls.UI.RadStepProgressBar();
            this.ReferStep = new Telerik.WinControls.UI.StepProgressItem();
            this.PHODStep = new Telerik.WinControls.UI.StepProgressItem();
            this.AuditStep = new Telerik.WinControls.UI.StepProgressItem();
            this.CommitteeStep = new Telerik.WinControls.UI.StepProgressItem();
            this.CFOStep = new Telerik.WinControls.UI.StepProgressItem();
            this.EDStep = new Telerik.WinControls.UI.StepProgressItem();
            this.ITNStep = new Telerik.WinControls.UI.StepProgressItem();
            this.visualStudio2022LightTheme1 = new Telerik.WinControls.Themes.VisualStudio2022LightTheme();
            ((System.ComponentModel.ISupportInitialize)(this.radStepProgressBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // radStepProgressBar1
            // 
            this.radStepProgressBar1.ConnectionThickness = 5;
            this.radStepProgressBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radStepProgressBar1.HideConnections = true;
            this.radStepProgressBar1.LayoutMode = Telerik.WinControls.UI.StepLayoutMode.Absolute;
            this.radStepProgressBar1.Location = new System.Drawing.Point(0, 0);
            this.radStepProgressBar1.Name = "radStepProgressBar1";
            this.radStepProgressBar1.Size = new System.Drawing.Size(918, 158);
            this.radStepProgressBar1.Steps.AddRange(new Telerik.WinControls.UI.StepProgressItem[] {
            this.ReferStep,
            this.PHODStep,
            this.AuditStep,
            this.CommitteeStep,
            this.CFOStep,
            this.EDStep,
            this.ITNStep});
            this.radStepProgressBar1.StepSpacing = 120;
            this.radStepProgressBar1.TabIndex = 211;
            this.radStepProgressBar1.Text = "radStepProgressBar1";
            this.radStepProgressBar1.ThemeName = "VisualStudio2022Light";
            // 
            // ReferStep
            // 
            this.ReferStep.FirstDescription = "for Issuance or PR";
            this.ReferStep.FirstHeader = "Store refers demand";
            this.ReferStep.Name = "ReferStep";
            this.ReferStep.Text = "ReferStep";
            // 
            // PHODStep
            // 
            this.PHODStep.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.PHODStep.BorderDashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            this.PHODStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.PHODStep.EnableBorderHighlight = false;
            this.PHODStep.EnableImageTransparency = false;
            this.PHODStep.FirstDescription = "Head of Purchase";
            this.PHODStep.FirstHeader = "Step 1";
            this.PHODStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PHODStep.Name = "PHODStep";
            this.PHODStep.ShadowDepth = 1;
            this.PHODStep.Text = "PHOD";
            this.PHODStep.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.PHODStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.PHODStep.UseCompatibleTextRendering = false;
            // 
            // AuditStep
            // 
            this.AuditStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.AuditStep.FirstDescription = "Audit Department";
            this.AuditStep.FirstHeader = "Step 2";
            this.AuditStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.AuditStep.Name = "AuditStep";
            this.AuditStep.Text = "AuditStep";
            this.AuditStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.AuditStep.UseCompatibleTextRendering = false;
            // 
            // CommitteeStep
            // 
            this.CommitteeStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.CommitteeStep.FirstDescription = "Chairman Purchse Committee";
            this.CommitteeStep.FirstHeader = "Step 3";
            this.CommitteeStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.CommitteeStep.Name = "CommitteeStep";
            this.CommitteeStep.Text = "CommitteeStep";
            this.CommitteeStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.CommitteeStep.UseCompatibleTextRendering = false;
            // 
            // CFOStep
            // 
            this.CFOStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.CFOStep.FirstDescription = "Chief Finance Officer";
            this.CFOStep.FirstHeader = "Step 4";
            this.CFOStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.CFOStep.Name = "CFOStep";
            this.CFOStep.Text = "CFOStep";
            this.CFOStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.CFOStep.UseCompatibleTextRendering = false;
            // 
            // EDStep
            // 
            this.EDStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.EDStep.FirstDescription = "Executive Director";
            this.EDStep.FirstHeader = "Step 5";
            this.EDStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.EDStep.Name = "EDStep";
            this.EDStep.Text = "stepProgressItem1";
            this.EDStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.EDStep.UseCompatibleTextRendering = false;
            // 
            // ITNStep
            // 
            this.ITNStep.FirstDescription = "Ready for Issuance";
            this.ITNStep.FirstHeader = "Demand In Store";
            this.ITNStep.Name = "ITNStep";
            this.ITNStep.Text = "ITNStep";
            // 
            // ApprovalCycleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.radStepProgressBar1);
            this.Name = "ApprovalCycleControl";
            this.Size = new System.Drawing.Size(918, 158);
            ((System.ComponentModel.ISupportInitialize)(this.radStepProgressBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public Telerik.WinControls.UI.RadStepProgressBar radStepProgressBar1;
        public Telerik.WinControls.UI.StepProgressItem PHODStep;
        public Telerik.WinControls.UI.StepProgressItem AuditStep;
        public Telerik.WinControls.UI.StepProgressItem CommitteeStep;
        public Telerik.WinControls.UI.StepProgressItem CFOStep;
        public Telerik.WinControls.UI.StepProgressItem EDStep;
        public Telerik.WinControls.UI.StepProgressItem ReferStep;
        public Telerik.WinControls.UI.StepProgressItem ITNStep;
        private Telerik.WinControls.Themes.VisualStudio2022LightTheme visualStudio2022LightTheme1;
    }
}
