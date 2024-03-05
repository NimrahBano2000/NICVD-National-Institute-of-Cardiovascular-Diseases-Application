namespace HRMS
{
    partial class frmEmployeeUpdate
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnUpdateEmployee = new Telerik.WinControls.UI.RadButton();
            this.txtEmpName = new Telerik.WinControls.UI.RadTextBox();
            this.PGCheck = new Telerik.WinControls.UI.RadCheckBox();
            this.cbEmpStatus = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbLocation = new Telerik.WinControls.UI.RadDropDownList();
            this.cmbdesig = new Telerik.WinControls.UI.RadDropDownList();
            this.cbDepartment = new Telerik.WinControls.UI.RadDropDownList();
            this.lblLocation = new System.Windows.Forms.Label();
            this.picNoJoining = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.picSearch = new System.Windows.Forms.PictureBox();
            
            this.cbLocation = new System.Windows.Forms.ComboBox();
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            this.dtEmpJoinDate = new MetroFramework.Controls.MetroDateTime();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdateEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmpName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PGCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbEmpStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbdesig)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbDepartment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNoJoining)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::HRMS.Properties.Resources.nicvd_logo;
            this.pictureBox1.Location = new System.Drawing.Point(9, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(163, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.Firebrick;
            this.txtEmpID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpID.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.ForeColor = System.Drawing.Color.White;
            this.txtEmpID.Location = new System.Drawing.Point(346, 81);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(115, 30);
            this.txtEmpID.TabIndex = 0;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.TextChanged += new System.EventHandler(this.txtEmpID_TextChanged);
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(354, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 18);
            this.label1.TabIndex = 10;
            this.label1.Text = "EMPLOYEE NO.";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SeaShell;
            this.panel1.Controls.Add(this.dtEmpJoinDate);
            this.panel1.Controls.Add(this.radButton1);
            this.panel1.Controls.Add(this.btnUpdateEmployee);
            this.panel1.Controls.Add(this.txtEmpName);
            this.panel1.Controls.Add(this.PGCheck);
            this.panel1.Controls.Add(this.cbEmpStatus);
            this.panel1.Controls.Add(this.cmbLocation);
            this.panel1.Controls.Add(this.cmbdesig);
            this.panel1.Controls.Add(this.cbDepartment);
            this.panel1.Controls.Add(this.lblLocation);
            this.panel1.Controls.Add(this.picNoJoining);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(26, 120);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(444, 240);
            this.panel1.TabIndex = 11;
            // 
            // btnUpdateEmployee
            // 
            this.btnUpdateEmployee.Enabled = false;
            this.btnUpdateEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateEmployee.Location = new System.Drawing.Point(180, 196);
            this.btnUpdateEmployee.Name = "btnUpdateEmployee";
            this.btnUpdateEmployee.Size = new System.Drawing.Size(124, 36);
            this.btnUpdateEmployee.TabIndex = 7;
            this.btnUpdateEmployee.Text = "Update Employee";
            this.btnUpdateEmployee.ThemeName = "Desert";
            this.btnUpdateEmployee.Click += new System.EventHandler(this.btnUpdateEmployee_Click);
            // 
            // txtEmpName
            // 
            this.txtEmpName.Location = new System.Drawing.Point(180, 13);
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.Size = new System.Drawing.Size(255, 20);
            this.txtEmpName.TabIndex = 0;
            this.txtEmpName.ThemeName = "Desert";
            // 
            // PGCheck
            // 
            this.PGCheck.Location = new System.Drawing.Point(365, 165);
            this.PGCheck.Name = "PGCheck";
            this.PGCheck.Size = new System.Drawing.Size(70, 16);
            this.PGCheck.TabIndex = 6;
            this.PGCheck.Text = "PG Active";
            this.PGCheck.ThemeName = "Desert";
            // 
            // cbEmpStatus
            // 
            this.cbEmpStatus.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbEmpStatus.Location = new System.Drawing.Point(180, 163);
            this.cbEmpStatus.Name = "cbEmpStatus";
            this.cbEmpStatus.Size = new System.Drawing.Size(168, 20);
            this.cbEmpStatus.TabIndex = 5;
            this.cbEmpStatus.ThemeName = "Desert";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbLocation.Location = new System.Drawing.Point(180, 131);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(257, 20);
            this.cmbLocation.TabIndex = 4;
            this.cmbLocation.ThemeName = "Desert";
            // 
            // cmbdesig
            // 
            this.cmbdesig.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cmbdesig.Location = new System.Drawing.Point(180, 105);
            this.cmbdesig.Name = "cmbdesig";
            this.cmbdesig.Size = new System.Drawing.Size(257, 20);
            this.cmbdesig.TabIndex = 3;
            this.cmbdesig.ThemeName = "Desert";
            // 
            // cbDepartment
            // 
            this.cbDepartment.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.cbDepartment.Location = new System.Drawing.Point(180, 77);
            this.cbDepartment.Name = "cbDepartment";
            this.cbDepartment.Size = new System.Drawing.Size(257, 20);
            this.cbDepartment.TabIndex = 2;
            this.cbDepartment.ThemeName = "Desert";
            this.cbDepartment.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbDepartment_SelectedIndexChanged);
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocation.ForeColor = System.Drawing.Color.Black;
            this.lblLocation.Location = new System.Drawing.Point(72, 131);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(88, 20);
            this.lblLocation.TabIndex = 15;
            this.lblLocation.Text = "LOCATION :";
            // 
            // picNoJoining
            // 
            this.picNoJoining.BackColor = System.Drawing.Color.Transparent;
            this.picNoJoining.Image = global::HRMS.Properties.Resources.Hazmat;
            this.picNoJoining.Location = new System.Drawing.Point(7, 37);
            this.picNoJoining.Name = "picNoJoining";
            this.picNoJoining.Size = new System.Drawing.Size(39, 28);
            this.picNoJoining.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picNoJoining.TabIndex = 14;
            this.picNoJoining.TabStop = false;
            this.picNoJoining.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(62, 163);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 20);
            this.label6.TabIndex = 9;
            this.label6.Text = "JOB STATUS :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(54, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "DEPARTMENT :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(42, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "DESINGNATION :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(47, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "JOINING DATE :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Trebuchet MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(28, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "EMPLOYEE NAME :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(14, 88);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(123, 18);
            this.label13.TabIndex = 13;
            this.label13.Text = "SEARCH EMPLOYEE";
            // 
            // picSearch
            // 
            this.picSearch.BackColor = System.Drawing.Color.Transparent;
            this.picSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picSearch.Image = global::HRMS.Properties.Resources.animated_search;
            this.picSearch.Location = new System.Drawing.Point(136, 81);
            this.picSearch.Name = "picSearch";
            this.picSearch.Size = new System.Drawing.Size(41, 30);
            this.picSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearch.TabIndex = 12;
            this.picSearch.TabStop = false;
            this.picSearch.Click += new System.EventHandler(this.picSearch_Click);
            // 
            // cbLocation
            // 
            this.cbLocation.FormattingEnabled = true;
            this.cbLocation.Location = new System.Drawing.Point(9, 64);
            this.cbLocation.Name = "cbLocation";
            this.cbLocation.Size = new System.Drawing.Size(121, 21);
            this.cbLocation.TabIndex = 14;
            this.cbLocation.Visible = false;
            // 
            // radButton1
            // 
            this.radButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radButton1.Location = new System.Drawing.Point(311, 196);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new System.Drawing.Size(124, 36);
            this.radButton1.TabIndex = 7;
            this.radButton1.Text = "Cancel";
            this.radButton1.ThemeName = "Desert";
            this.radButton1.Click += new System.EventHandler(this.radButton1_Click);
            // 
            // dtEmpJoinDate
            // 
            this.dtEmpJoinDate.Location = new System.Drawing.Point(180, 40);
            this.dtEmpJoinDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtEmpJoinDate.Name = "dtEmpJoinDate";
            this.dtEmpJoinDate.Size = new System.Drawing.Size(255, 29);
            this.dtEmpJoinDate.TabIndex = 16;
            // 
            // frmEmployeeUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 375);
            this.ControlBox = false;
            this.Controls.Add(this.cbLocation);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.picSearch);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.pictureBox1);
            this.Name = "frmEmployeeUpdate";
            this.Resizable = false;
            this.ShadowType = MetroFramework.Forms.MetroFormShadowType.AeroShadow;
            this.ShowIcon = false;
            this.Style = MetroFramework.MetroColorStyle.Red;
            this.Text = "UPDATE EMPLOYEE UTILITY";
            this.TextAlign = MetroFramework.Forms.MetroFormTextAlign.Right;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmEmployeeUpdate_FormClosed);
            this.Load += new System.EventHandler(this.frmEmployeeUpdate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpdateEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEmpName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PGCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbEmpStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbdesig)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbDepartment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNoJoining)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Telerik.WinControls.UI.RadButton btnUpdateEmployee;
        private Telerik.WinControls.UI.RadDropDownList cbDepartment;
        private Telerik.WinControls.UI.RadDropDownList cbEmpStatus;
        private System.Windows.Forms.ComboBox cbLocation;
        private Telerik.WinControls.UI.RadDropDownList cmbdesig;
        private Telerik.WinControls.UI.RadDropDownList cmbLocation;
        
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Panel panel1;
        private Telerik.WinControls.UI.RadCheckBox PGCheck;
        private System.Windows.Forms.PictureBox picNoJoining;
        private System.Windows.Forms.PictureBox picSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtEmpID;
        private Telerik.WinControls.UI.RadTextBox txtEmpName;

        #endregion

        private Telerik.WinControls.UI.RadButton radButton1;
        private MetroFramework.Controls.MetroDateTime dtEmpJoinDate;
    }
}