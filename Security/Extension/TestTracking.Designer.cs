
namespace Security
{
    partial class TestTracking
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
            this.BGStep = new Telerik.WinControls.UI.StepProgressItem();
            this.SRStep = new Telerik.WinControls.UI.StepProgressItem();
            this.REStep = new Telerik.WinControls.UI.StepProgressItem();
            this.ACStep = new Telerik.WinControls.UI.StepProgressItem();
            this.visualStudio2022LightTheme1 = new Telerik.WinControls.Themes.VisualStudio2022LightTheme();
            this.SAStep = new Telerik.WinControls.UI.StepProgressItem();
            ((System.ComponentModel.ISupportInitialize)(this.radStepProgressBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // radStepProgressBar1
            // 
            this.radStepProgressBar1.ConnectionThickness = 5;
            this.radStepProgressBar1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radStepProgressBar1.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radStepProgressBar1.HideConnections = true;
            this.radStepProgressBar1.LayoutMode = Telerik.WinControls.UI.StepLayoutMode.Absolute;
            this.radStepProgressBar1.Location = new System.Drawing.Point(0, 0);
            this.radStepProgressBar1.Name = "radStepProgressBar1";
            this.radStepProgressBar1.ProgressMode = Telerik.WinControls.UI.StepProgressMode.Independent;
            this.radStepProgressBar1.Size = new System.Drawing.Size(918, 158);
            this.radStepProgressBar1.Steps.AddRange(new Telerik.WinControls.UI.StepProgressItem[] {
            this.BGStep,
            this.SRStep,
            this.REStep,
            this.SAStep,
            this.ACStep});
            this.radStepProgressBar1.StepSpacing = 120;
            this.radStepProgressBar1.TabIndex = 211;
            this.radStepProgressBar1.Text = "radStepProgressBar1";
            this.radStepProgressBar1.ThemeName = "VisualStudio2022Light";
            // 
            // BGStep
            // 
            this.BGStep.Alignment = System.Drawing.ContentAlignment.TopLeft;
            this.BGStep.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.Auto;
            this.BGStep.BorderDashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            this.BGStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.BGStep.EnableBorderHighlight = false;
            this.BGStep.EnableImageTransparency = false;
            this.BGStep.FirstDescription = "Barcode Generated";
            this.BGStep.FirstHeader = "Step 1";
            this.BGStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BGStep.Name = "BGStep";
            this.BGStep.ShadowDepth = 1;
            this.BGStep.Text = "Barcode";
            this.BGStep.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.BGStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.BGStep.UseCompatibleTextRendering = false;
            // 
            // SRStep
            // 
            this.SRStep.AccessibleDescription = "Sample";
            this.SRStep.AccessibleName = "Sample";
            this.SRStep.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.Auto;
            this.SRStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.SRStep.FirstDescription = "Sample Received";
            this.SRStep.FirstHeader = "Step 2";
            this.SRStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.SRStep.Name = "SRStep";
            this.SRStep.Text = "Sample Received";
            this.SRStep.TextOrientation = System.Windows.Forms.Orientation.Horizontal;
            this.SRStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.SRStep.UseCompatibleTextRendering = false;
            // 
            // REStep
            // 
            this.REStep.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.Auto;
            this.REStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.REStep.FirstDescription = "Result Enter by Technologist";
            this.REStep.FirstHeader = "Step 3";
            this.REStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.REStep.Name = "REStep";
            this.REStep.Text = "Result";
            this.REStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.REStep.UseCompatibleTextRendering = false;
            // 
            // ACStep
            // 
            this.ACStep.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.Auto;
            this.ACStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ACStep.FirstDescription = "Approved By Consultant";
            this.ACStep.FirstHeader = "Step 5";
            this.ACStep.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.ACStep.Name = "ACStep";
            this.ACStep.Text = "ConsultantApp";
            this.ACStep.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.ACStep.UseCompatibleTextRendering = false;
            // 
            // SAStep
            // 
            this.SAStep.AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.Auto;
            this.SAStep.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.SAStep.FirstDescription = "Send for Consultant Approval";
            this.SAStep.FirstHeader = "Step 4";
            this.SAStep.FocusBorderColor = System.Drawing.Color.Gray;
            this.SAStep.Name = "SAStep";
            this.SAStep.Text = "stepProgressItem1";
            this.SAStep.UseCompatibleTextRendering = false;
            // 
            // TestTracking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.radStepProgressBar1);
            this.Name = "TestTracking";
            this.Size = new System.Drawing.Size(918, 158);
            ((System.ComponentModel.ISupportInitialize)(this.radStepProgressBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public Telerik.WinControls.UI.RadStepProgressBar radStepProgressBar1;
        public Telerik.WinControls.UI.StepProgressItem BGStep;
        public Telerik.WinControls.UI.StepProgressItem SRStep;
        public Telerik.WinControls.UI.StepProgressItem REStep;
        public Telerik.WinControls.UI.StepProgressItem ACStep;
       
        private Telerik.WinControls.Themes.VisualStudio2022LightTheme visualStudio2022LightTheme1;
        public Telerik.WinControls.UI.StepProgressItem SAStep;
    }
}
