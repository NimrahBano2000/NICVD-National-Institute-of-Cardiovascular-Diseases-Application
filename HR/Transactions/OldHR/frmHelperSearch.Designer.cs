namespace HRMS
{
    partial class frmHelperSearch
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
            this.radSearch = new Telerik.WinControls.UI.RadGridView();
            ((System.ComponentModel.ISupportInitialize)(this.radSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSearch.MasterTemplate)).BeginInit();
            this.SuspendLayout();
            // 
            // radSearch
            // 
            this.radSearch.BackColor = System.Drawing.Color.White;
            this.radSearch.Cursor = System.Windows.Forms.Cursors.Default;
            this.radSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.radSearch.ForeColor = System.Drawing.SystemColors.ControlText;
            this.radSearch.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radSearch.Location = new System.Drawing.Point(20, 60);
            // 
            // 
            // 
            this.radSearch.MasterTemplate.AllowAddNewRow = false;
            this.radSearch.MasterTemplate.AllowDeleteRow = false;
            this.radSearch.MasterTemplate.AllowEditRow = false;
            this.radSearch.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill;
            this.radSearch.MasterTemplate.EnableFiltering = true;
            this.radSearch.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.radSearch.Name = "radSearch";
            this.radSearch.ReadOnly = true;
            this.radSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.radSearch.ShowGroupPanel = false;
            this.radSearch.Size = new System.Drawing.Size(764, 458);
            this.radSearch.TabIndex = 0;
            this.radSearch.CellDoubleClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.radSearch_CellDoubleClick);
            // 
            // frmHelperSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 538);
            this.Controls.Add(this.radSearch);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHelperSearch";
            this.Resizable = false;
            this.ShowIcon = false;
            this.Style = MetroFramework.MetroColorStyle.Default;
            this.Text = "Search";
            this.Load += new System.EventHandler(this.frmHelperSearch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radSearch.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radSearch)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView radSearch;
    }
}