namespace HRMS
{
    partial class frmEmployeeUpdateOld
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployeeUpdateOld));
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmpID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmpName = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbdesig = new System.Windows.Forms.ComboBox();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cbDepartment = new System.Windows.Forms.ComboBox();
            this.dtEmpJoinDate = new System.Windows.Forms.DateTimePicker();
            this.picNoJoining = new System.Windows.Forms.PictureBox();
            this.PGCheck = new System.Windows.Forms.CheckBox();
            this.cbEmpStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridEmpty = new System.Windows.Forms.DataGridView();
            this.TrainingDataGrid = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrainingTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Location = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSaveTraining = new System.Windows.Forms.Button();
            this.cbTrainLocation = new System.Windows.Forms.ComboBox();
            this.cbTrainStatus = new System.Windows.Forms.ComboBox();
            this.dtTrainStart = new System.Windows.Forms.DateTimePicker();
            this.dtTrainEnd = new System.Windows.Forms.DateTimePicker();
            this.btnUpdateTraining = new System.Windows.Forms.Button();
            this.cbTrainTitle = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnUpdateEmployee = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picSearch = new System.Windows.Forms.PictureBox();
            this.cbLocation = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picNoJoining)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridEmpty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrainingDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(22, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 18);
            this.label1.TabIndex = 9;
            this.label1.Text = "EMPLOYEE NO.";
            // 
            // txtEmpID
            // 
            this.txtEmpID.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.txtEmpID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpID.Font = new System.Drawing.Font("Lucida Bright", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmpID.ForeColor = System.Drawing.Color.White;
            this.txtEmpID.Location = new System.Drawing.Point(16, 109);
            this.txtEmpID.MaxLength = 4;
            this.txtEmpID.Name = "txtEmpID";
            this.txtEmpID.Size = new System.Drawing.Size(115, 30);
            this.txtEmpID.TabIndex = 1;
            this.txtEmpID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmpID.TextChanged += new System.EventHandler(this.txtEmpID_TextChanged);
            this.txtEmpID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEmpID_KeyDown);
            this.txtEmpID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmpID_KeyPress);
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
            // txtEmpName
            // 
            this.txtEmpName.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtEmpName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmpName.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.txtEmpName.ForeColor = System.Drawing.Color.Black;
            this.txtEmpName.Location = new System.Drawing.Point(180, 13);
            this.txtEmpName.MaxLength = 100;
            this.txtEmpName.Name = "txtEmpName";
            this.txtEmpName.ReadOnly = true;
            this.txtEmpName.Size = new System.Drawing.Size(257, 23);
            this.txtEmpName.TabIndex = 2;
            this.txtEmpName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Lavender;
            this.panel1.Controls.Add(this.cmbdesig);
            this.panel1.Controls.Add(this.cmbLocation);
            this.panel1.Controls.Add(this.lblLocation);
            this.panel1.Controls.Add(this.cbDepartment);
            this.panel1.Controls.Add(this.dtEmpJoinDate);
            this.panel1.Controls.Add(this.picNoJoining);
            this.panel1.Controls.Add(this.PGCheck);
            this.panel1.Controls.Add(this.cbEmpStatus);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtDesignation);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtEmpName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(146, 75);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(444, 201);
            this.panel1.TabIndex = 2;
            // 
            // cmbdesig
            // 
            this.cmbdesig.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.cmbdesig.FormattingEnabled = true;
            this.cmbdesig.IntegralHeight = false;
            this.cmbdesig.ItemHeight = 15;
            this.cmbdesig.Location = new System.Drawing.Point(180, 102);
            this.cmbdesig.MaxDropDownItems = 10;
            this.cmbdesig.Name = "cmbdesig";
            this.cmbdesig.Size = new System.Drawing.Size(257, 23);
            this.cmbdesig.TabIndex = 17;
            // 
            // cmbLocation
            // 
            this.cmbLocation.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.cmbLocation.FormattingEnabled = true;
            this.cmbLocation.IntegralHeight = false;
            this.cmbLocation.ItemHeight = 15;
            this.cmbLocation.Items.AddRange(new object[] {
            "DR. SULTANA OFFICE",
            "EAST WARD",
            "PAEDS ICU",
            "STEP DOWN",
            "PRIVATE WARD-II",
            "CCU-I",
            "CCU-II",
            "CCU-III",
            "DAILY WAGES",
            "PROCUREMENT DEPTT.",
            "AUDIT DEARTMENT",
            "ALI COOL TEC.",
            "ORIENT ENERGY SYSTEMS",
            "SHAHNAWAZ ENGINEERING (PVT) LTD.",
            "PSDC",
            "DR. TARIQ MASOOD OFFICE",
            "DR. ABDUL SAMAD OFFICE",
            "JUNAID REFRIGERATION CO.",
            "DAY CARE UNIT",
            "DIRECTOR BANGLOW",
            "PAEDS SURGICAL WARD",
            "INJECTION ROOM",
            "LAB COLLECTION",
            "ER COUNTER",
            "CORPORATE OFFICE",
            "DR. FAWARD FAROOQ OFFICE",
            "DR. JAWAID AKBAR SIAL",
            "Perfusion Department",
            "PHARMAEVO COMPANY",
            "RESEARCH DEPTT",
            "INFECTION CONTROL",
            "NORTH WARD PG",
            "SOUTH WARD PG",
            "ACUTE BAY",
            "LARKANA",
            "CHEST PAIN UNIT   ",
            "QUALITY ASSURANCE",
            "ENGINEERING",
            "CHEST PAIN UNIT",
            "ADULT CARDIOLOGY PG",
            "PEADS CARDIOLOGY PG",
            "NEPHROLOGY",
            "SKILL DEVLOPMENT",
            "MAINTENANCE DEPTT II",
            "CARDIAC SURGERY PG",
            "PEADS CARDIAC SURGERY PG",
            "INTERVENTIONAL CARDIOLOGY PG",
            "CLINICAL CARDIAC EP   PG",
            "CARDIAC IMAGING PG",
            "AMBULANCE SERVICE",
            "AMBULANCE SERVICE",
            "CRITICAL CARE",
            " VENDOR IN SUKKUR",
            "EAST WARD PG",
            "WEST WARD PG",
            "EMERGENCY PG",
            "PAEDS WARD PG",
            "SURGICAL WARD PG",
            "CATH LAB PG",
            "CCU III PG",
            "PRIVATE WARD PG",
            "OPD PG",
            "STEP DOWN UNIT PG",
            "ECHO PG",
            "ETT PG",
            "THALLIUM PG",
            "CT ANGIO PG",
            "Dr.  ANEES MEMON OFFICE",
            "ALL",
            "ACCOUNTS DEPTT",
            "ADMINISTRATION",
            "ADMISSION OFFICE",
            "ANAESTHESIA DEPTT",
            "ADHOC FOR 6 MONTHS",
            "RESIGNATION",
            "C.T.ANGIO",
            "CATH LAB",
            "CNS",
            "CNS OFFICE",
            "CSSD",
            "PATIENT TRANSPORT SYSTEM",
            "DR. AZAM SIDDIQUE OFFICE",
            "SURGICAL WARD",
            "DR. ISHTIAQ RASOOL OFFICE",
            "DR. NADEEM RIZVI OFFICE",
            "DR. NAJMA PATEL OFFICE",
            "DR. ZAHID JAMAL OFFICE.",
            "DR. ZIA YAQOOB OFFICE",
            "E.D. OFFICE",
            "ECG DEPTT.",
            "ECHO DEPTT.",
            "ELECTRO MEDICAL DEPTT.",
            "EMERGENCY ",
            "ETT DEPTT.",
            "I.T. DEPTT.",
            "ICU",
            "LABORATORY",
            "LIBRARY",
            "LOUNDRY",
            "MAINTENANCE DEPTT. ",
            "MESS ",
            "NORTH WARD",
            "NUCLEAR CARDIOLOGY",
            "ON LPR",
            "OPD",
            "OPERATION THEATHER   ",
            "P.G. SECTION",
            "PACING LAB. ",
            "PEADS WARD",
            "PHARMACY",
            "PHYSIOTHERAPY",
            "PRIVATE WARD-I",
            "PROF. ARIF UR REHMAN OFFICE",
            "PROF. KUNDI OFFICE",
            "PROF. NADEEM QAMAR OFFICE",
            "PROF. NAJMA AMJAD OFFICE",
            "PROFESSOR WEST WARD",
            "RECEPTION ",
            "RMO ADMINISTRATION",
            "SANITATION DEPTT.",
            "SECURITY DEPTT.",
            "SOCIAL WELFARE DEPTT.",
            "SOUTH WARD",
            "STORE DEPARTMENT",
            "SURGICAL OFFICE",
            "TELEPHONE EXCHANGE",
            "HR DEARTMENT",
            "TRANSPORT",
            "GARDENING",
            "WEST WARD",
            "X-RAY DEPTT",
            "MARKETING DEPTT"});
            this.cmbLocation.Location = new System.Drawing.Point(180, 131);
            this.cmbLocation.MaxDropDownItems = 10;
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(257, 23);
            this.cmbLocation.TabIndex = 16;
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
            // cbDepartment
            // 
            this.cbDepartment.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.cbDepartment.FormattingEnabled = true;
            this.cbDepartment.IntegralHeight = false;
            this.cbDepartment.ItemHeight = 15;
            this.cbDepartment.Location = new System.Drawing.Point(180, 73);
            this.cbDepartment.MaxDropDownItems = 5;
            this.cbDepartment.Name = "cbDepartment";
            this.cbDepartment.Size = new System.Drawing.Size(257, 23);
            this.cbDepartment.TabIndex = 11;
            this.cbDepartment.SelectedIndexChanged += new System.EventHandler(this.cbDepartment_SelectedIndexChanged);
            this.cbDepartment.SelectionChangeCommitted += new System.EventHandler(this.cbDepartment_SelectionChangeCommitted);
            this.cbDepartment.SelectedValueChanged += new System.EventHandler(this.cbDepartment_SelectedValueChanged);
            this.cbDepartment.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cbDepartment_KeyPress);
            this.cbDepartment.Leave += new System.EventHandler(this.cbDepartment_Leave);
            // 
            // dtEmpJoinDate
            // 
            this.dtEmpJoinDate.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.dtEmpJoinDate.Location = new System.Drawing.Point(180, 41);
            this.dtEmpJoinDate.Name = "dtEmpJoinDate";
            this.dtEmpJoinDate.Size = new System.Drawing.Size(257, 25);
            this.dtEmpJoinDate.TabIndex = 3;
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
            // PGCheck
            // 
            this.PGCheck.AutoSize = true;
            this.PGCheck.Checked = true;
            this.PGCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PGCheck.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.PGCheck.Location = new System.Drawing.Point(338, 164);
            this.PGCheck.Name = "PGCheck";
            this.PGCheck.Size = new System.Drawing.Size(91, 24);
            this.PGCheck.TabIndex = 13;
            this.PGCheck.Text = "PG Active";
            this.PGCheck.UseVisualStyleBackColor = true;
            this.PGCheck.CheckedChanged += new System.EventHandler(this.PGCheck_CheckedChanged);
            this.PGCheck.CheckStateChanged += new System.EventHandler(this.PGCheck_CheckStateChanged);
            // 
            // cbEmpStatus
            // 
            this.cbEmpStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmpStatus.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.cbEmpStatus.FormattingEnabled = true;
            this.cbEmpStatus.Location = new System.Drawing.Point(180, 164);
            this.cbEmpStatus.Name = "cbEmpStatus";
            this.cbEmpStatus.Size = new System.Drawing.Size(136, 23);
            this.cbEmpStatus.TabIndex = 6;
            this.cbEmpStatus.SelectedIndexChanged += new System.EventHandler(this.cbEmpStatus_SelectedIndexChanged);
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
            // txtDesignation
            // 
            this.txtDesignation.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.txtDesignation.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDesignation.Font = new System.Drawing.Font("Lucida Bright", 10F, System.Drawing.FontStyle.Bold);
            this.txtDesignation.ForeColor = System.Drawing.Color.Black;
            this.txtDesignation.Location = new System.Drawing.Point(180, 102);
            this.txtDesignation.MaxLength = 100;
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(257, 23);
            this.txtDesignation.TabIndex = 4;
            this.txtDesignation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDesignation.Visible = false;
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Lavender;
            this.panel2.Controls.Add(this.dataGridEmpty);
            this.panel2.Controls.Add(this.TrainingDataGrid);
            this.panel2.Controls.Add(this.btnSaveTraining);
            this.panel2.Controls.Add(this.cbTrainLocation);
            this.panel2.Controls.Add(this.cbTrainStatus);
            this.panel2.Controls.Add(this.dtTrainStart);
            this.panel2.Controls.Add(this.dtTrainEnd);
            this.panel2.Controls.Add(this.btnUpdateTraining);
            this.panel2.Controls.Add(this.cbTrainTitle);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Location = new System.Drawing.Point(12, 333);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(578, 248);
            this.panel2.TabIndex = 7;
            // 
            // dataGridEmpty
            // 
            this.dataGridEmpty.AllowUserToAddRows = false;
            this.dataGridEmpty.AllowUserToDeleteRows = false;
            this.dataGridEmpty.BackgroundColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Trebuchet MS", 10.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridEmpty.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridEmpty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridEmpty.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridEmpty.Location = new System.Drawing.Point(6, 94);
            this.dataGridEmpty.Name = "dataGridEmpty";
            this.dataGridEmpty.ReadOnly = true;
            this.dataGridEmpty.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridEmpty.Size = new System.Drawing.Size(565, 150);
            this.dataGridEmpty.TabIndex = 13;
            this.dataGridEmpty.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.TrainingDataGrid_CellMouseClick);
            this.dataGridEmpty.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.TrainingDataGrid_DataBindingComplete);
            this.dataGridEmpty.SelectionChanged += new System.EventHandler(this.dataGridEmpty_SelectionChanged);
            // 
            // TrainingDataGrid
            // 
            this.TrainingDataGrid.AllowUserToAddRows = false;
            this.TrainingDataGrid.AllowUserToDeleteRows = false;
            this.TrainingDataGrid.BackgroundColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Trebuchet MS", 10.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.TrainingDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.TrainingDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TrainingDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.cid,
            this.TrainingTitle,
            this.Location,
            this.Status,
            this.StartDate,
            this.EndDate});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.TrainingDataGrid.DefaultCellStyle = dataGridViewCellStyle4;
            this.TrainingDataGrid.Location = new System.Drawing.Point(6, 94);
            this.TrainingDataGrid.Name = "TrainingDataGrid";
            this.TrainingDataGrid.ReadOnly = true;
            this.TrainingDataGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TrainingDataGrid.Size = new System.Drawing.Size(565, 150);
            this.TrainingDataGrid.TabIndex = 13;
            this.TrainingDataGrid.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.TrainingDataGrid_CellMouseClick);
            this.TrainingDataGrid.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.TrainingDataGrid_DataBindingComplete);
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "id";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
            this.id.Width = 50;
            // 
            // cid
            // 
            this.cid.DataPropertyName = "courseid";
            this.cid.HeaderText = "CourseId";
            this.cid.Name = "cid";
            this.cid.ReadOnly = true;
            this.cid.Visible = false;
            // 
            // TrainingTitle
            // 
            this.TrainingTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TrainingTitle.DataPropertyName = "course_name";
            this.TrainingTitle.HeaderText = "Training Title";
            this.TrainingTitle.Name = "TrainingTitle";
            this.TrainingTitle.ReadOnly = true;
            this.TrainingTitle.Width = 130;
            // 
            // Location
            // 
            this.Location.DataPropertyName = "Location_new";
            this.Location.HeaderText = "Location";
            this.Location.Name = "Location";
            this.Location.ReadOnly = true;
            this.Location.Width = 90;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "trainingStatus";
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Status.Width = 105;
            // 
            // StartDate
            // 
            this.StartDate.DataPropertyName = "startdate";
            this.StartDate.HeaderText = "Start Date";
            this.StartDate.Name = "StartDate";
            this.StartDate.ReadOnly = true;
            this.StartDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StartDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // EndDate
            // 
            this.EndDate.DataPropertyName = "enddate";
            this.EndDate.HeaderText = "End Date";
            this.EndDate.Name = "EndDate";
            this.EndDate.ReadOnly = true;
            this.EndDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.EndDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnSaveTraining
            // 
            this.btnSaveTraining.BackColor = System.Drawing.Color.MediumPurple;
            this.btnSaveTraining.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveTraining.Font = new System.Drawing.Font("Nirmala UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveTraining.Location = new System.Drawing.Point(486, 50);
            this.btnSaveTraining.Name = "btnSaveTraining";
            this.btnSaveTraining.Size = new System.Drawing.Size(85, 38);
            this.btnSaveTraining.TabIndex = 10;
            this.btnSaveTraining.Text = "SAVE";
            this.btnSaveTraining.UseVisualStyleBackColor = false;
            this.btnSaveTraining.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cbTrainLocation
            // 
            this.cbTrainLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrainLocation.Font = new System.Drawing.Font("Trebuchet MS", 10F);
            this.cbTrainLocation.FormattingEnabled = true;
            this.cbTrainLocation.Location = new System.Drawing.Point(7, 17);
            this.cbTrainLocation.Name = "cbTrainLocation";
            this.cbTrainLocation.Size = new System.Drawing.Size(141, 26);
            this.cbTrainLocation.TabIndex = 12;
            // 
            // cbTrainStatus
            // 
            this.cbTrainStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrainStatus.Font = new System.Drawing.Font("Trebuchet MS", 10F);
            this.cbTrainStatus.FormattingEnabled = true;
            this.cbTrainStatus.Location = new System.Drawing.Point(320, 18);
            this.cbTrainStatus.Name = "cbTrainStatus";
            this.cbTrainStatus.Size = new System.Drawing.Size(154, 26);
            this.cbTrainStatus.TabIndex = 11;
            this.cbTrainStatus.SelectedIndexChanged += new System.EventHandler(this.cbTrainStatus_SelectedIndexChanged);
            // 
            // dtTrainStart
            // 
            this.dtTrainStart.Font = new System.Drawing.Font("Trebuchet MS", 10.25F);
            this.dtTrainStart.Location = new System.Drawing.Point(6, 62);
            this.dtTrainStart.Name = "dtTrainStart";
            this.dtTrainStart.Size = new System.Drawing.Size(228, 23);
            this.dtTrainStart.TabIndex = 3;
            // 
            // dtTrainEnd
            // 
            this.dtTrainEnd.Font = new System.Drawing.Font("Trebuchet MS", 10.25F);
            this.dtTrainEnd.Location = new System.Drawing.Point(243, 62);
            this.dtTrainEnd.Name = "dtTrainEnd";
            this.dtTrainEnd.Size = new System.Drawing.Size(228, 23);
            this.dtTrainEnd.TabIndex = 3;
            // 
            // btnUpdateTraining
            // 
            this.btnUpdateTraining.BackColor = System.Drawing.Color.MediumPurple;
            this.btnUpdateTraining.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateTraining.Enabled = false;
            this.btnUpdateTraining.Font = new System.Drawing.Font("Nirmala UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateTraining.Location = new System.Drawing.Point(486, 10);
            this.btnUpdateTraining.Name = "btnUpdateTraining";
            this.btnUpdateTraining.Size = new System.Drawing.Size(85, 38);
            this.btnUpdateTraining.TabIndex = 10;
            this.btnUpdateTraining.Text = "UPDATE";
            this.btnUpdateTraining.UseVisualStyleBackColor = false;
            this.btnUpdateTraining.Click += new System.EventHandler(this.btnUpdateTraining_Click);
            // 
            // cbTrainTitle
            // 
            this.cbTrainTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTrainTitle.Font = new System.Drawing.Font("Trebuchet MS", 10F);
            this.cbTrainTitle.FormattingEnabled = true;
            this.cbTrainTitle.Location = new System.Drawing.Point(159, 17);
            this.cbTrainTitle.Name = "cbTrainTitle";
            this.cbTrainTitle.Size = new System.Drawing.Size(151, 26);
            this.cbTrainTitle.TabIndex = 8;
            this.cbTrainTitle.SelectedIndexChanged += new System.EventHandler(this.cbTrainTitle_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(4, 1);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(116, 16);
            this.label12.TabIndex = 9;
            this.label12.Text = "TRAINING LOCATION :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(323, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "TRAINING STATUS :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(157, 2);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(93, 16);
            this.label11.TabIndex = 9;
            this.label11.Text = "TRAINING TITLE :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(4, 46);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 16);
            this.label10.TabIndex = 9;
            this.label10.Text = "START DATE :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(243, 46);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 16);
            this.label9.TabIndex = 9;
            this.label9.Text = "END DATE :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Trebuchet MS", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(12, 308);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 22);
            this.label7.TabIndex = 9;
            this.label7.Text = "TRAINING DETAILS :";
            // 
            // btnUpdateEmployee
            // 
            this.btnUpdateEmployee.BackColor = System.Drawing.Color.Snow;
            this.btnUpdateEmployee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateEmployee.Enabled = false;
            this.btnUpdateEmployee.Font = new System.Drawing.Font("Nirmala UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateEmployee.Location = new System.Drawing.Point(436, 272);
            this.btnUpdateEmployee.Name = "btnUpdateEmployee";
            this.btnUpdateEmployee.Size = new System.Drawing.Size(154, 33);
            this.btnUpdateEmployee.TabIndex = 10;
            this.btnUpdateEmployee.Text = "UPDATE EMPLOYEE";
            this.btnUpdateEmployee.UseVisualStyleBackColor = false;
            this.btnUpdateEmployee.Click += new System.EventHandler(this.btnUpdateEmployee_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(13, 173);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(123, 18);
            this.label13.TabIndex = 9;
            this.label13.Text = "SEARCH EMPLOYEE";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::HRMS.Properties.Resources.hr_emp_update;
            this.pictureBox2.Location = new System.Drawing.Point(3, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(598, 62);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::HRMS.Properties.Resources.PG_emp_update;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(598, 62);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // picSearch
            // 
            this.picSearch.BackColor = System.Drawing.Color.Transparent;
            this.picSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picSearch.Image = global::HRMS.Properties.Resources.animated_search;
            this.picSearch.Location = new System.Drawing.Point(39, 194);
            this.picSearch.Name = "picSearch";
            this.picSearch.Size = new System.Drawing.Size(62, 64);
            this.picSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSearch.TabIndex = 8;
            this.picSearch.TabStop = false;
            this.picSearch.Click += new System.EventHandler(this.picSearch_Click);
            // 
            // cbLocation
            // 
            this.cbLocation.FormattingEnabled = true;
            this.cbLocation.Location = new System.Drawing.Point(15, 71);
            this.cbLocation.Name = "cbLocation";
            this.cbLocation.Size = new System.Drawing.Size(121, 21);
            this.cbLocation.TabIndex = 11;
            this.cbLocation.Visible = false;
            // 
            // frmEmployeeUpdate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(602, 589);
            this.Controls.Add(this.cbLocation);
            this.Controls.Add(this.btnUpdateEmployee);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtEmpID);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.picSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmEmployeeUpdate";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update Employee - HRMS";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmEmployeeUpdate_FormClosed);
            this.Load += new System.EventHandler(this.frmEmployeeUpdate_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picNoJoining)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridEmpty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrainingDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox picSearch;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmpID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmpName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnUpdateTraining;
        private System.Windows.Forms.ComboBox cbEmpStatus;
        private System.Windows.Forms.ComboBox cbTrainLocation;
        private System.Windows.Forms.ComboBox cbTrainStatus;
        private System.Windows.Forms.ComboBox cbTrainTitle;
        private System.Windows.Forms.Button btnSaveTraining;
        private System.Windows.Forms.CheckBox PGCheck;
        private System.Windows.Forms.PictureBox picNoJoining;
        private System.Windows.Forms.DateTimePicker dtEmpJoinDate;
        private System.Windows.Forms.Button btnUpdateEmployee;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox cbDepartment;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label lblLocation;
        internal System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridView TrainingDataGrid;
        private System.Windows.Forms.ComboBox cmbdesig;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtTrainStart;
        private System.Windows.Forms.DateTimePicker dtTrainEnd;
        private System.Windows.Forms.DataGridView dataGridEmpty;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cid;
        private System.Windows.Forms.DataGridViewTextBoxColumn TrainingTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn Location;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn EndDate;
        private System.Windows.Forms.ComboBox cbLocation;
    }
}