namespace Demo_Mid_Term
{
    partial class frmMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuSetPass = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtTotalUSD = new System.Windows.Forms.TextBox();
            this.txtTotalKHR = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnUpdata = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.dgvShow = new System.Windows.Forms.DataGridView();
            this.RowNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupSearch = new System.Windows.Forms.GroupBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.radioName = new System.Windows.Forms.RadioButton();
            this.radioID = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtOther = new System.Windows.Forms.TextBox();
            this.NumDollar = new System.Windows.Forms.NumericUpDown();
            this.NumRiels = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboName = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.bsProjectDetail = new System.Windows.Forms.BindingSource(this.components);
            this.docEntryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iDNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.khDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.otherDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.projectTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.projectCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clsProjectDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShow)).BeginInit();
            this.groupSearch.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumDollar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumRiels)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsProjectDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clsProjectDetailsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.settingToolStripMenuItem,
            this.MenuLogout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1195, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuNew,
            this.MenuOpen,
            this.MenuExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // MenuNew
            // 
            this.MenuNew.Name = "MenuNew";
            this.MenuNew.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.N)));
            this.MenuNew.Size = new System.Drawing.Size(213, 24);
            this.MenuNew.Text = "New";
            this.MenuNew.Click += new System.EventHandler(this.MenuNew_Click);
            // 
            // MenuOpen
            // 
            this.MenuOpen.Name = "MenuOpen";
            this.MenuOpen.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.O)));
            this.MenuOpen.Size = new System.Drawing.Size(213, 24);
            this.MenuOpen.Text = "Open";
            this.MenuOpen.Click += new System.EventHandler(this.MenuOpen_Click);
            // 
            // MenuExit
            // 
            this.MenuExit.Name = "MenuExit";
            this.MenuExit.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.E)));
            this.MenuExit.Size = new System.Drawing.Size(213, 24);
            this.MenuExit.Text = "Exit";
            this.MenuExit.Click += new System.EventHandler(this.MenuExit_Click);
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuSetPass,
            this.MenuSetup});
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.settingToolStripMenuItem.Text = "Setting";
            this.settingToolStripMenuItem.Click += new System.EventHandler(this.settingToolStripMenuItem_Click);
            // 
            // MenuSetPass
            // 
            this.MenuSetPass.Name = "MenuSetPass";
            this.MenuSetPass.Size = new System.Drawing.Size(176, 24);
            this.MenuSetPass.Text = "Set Password";
            this.MenuSetPass.Click += new System.EventHandler(this.MenuSetPass_Click);
            // 
            // MenuSetup
            // 
            this.MenuSetup.Name = "MenuSetup";
            this.MenuSetup.Size = new System.Drawing.Size(176, 24);
            this.MenuSetup.Text = "Set Up";
            this.MenuSetup.Click += new System.EventHandler(this.MenuSetup_Click);
            // 
            // MenuLogout
            // 
            this.MenuLogout.Name = "MenuLogout";
            this.MenuLogout.Size = new System.Drawing.Size(78, 24);
            this.MenuLogout.Text = "Log Out";
            this.MenuLogout.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtTotalUSD);
            this.panel1.Controls.Add(this.txtTotalKHR);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.btnNew);
            this.panel1.Controls.Add(this.btnReport);
            this.panel1.Controls.Add(this.btnUpdata);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.dgvShow);
            this.panel1.Controls.Add(this.groupSearch);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1195, 593);
            this.panel1.TabIndex = 1;
            // 
            // txtTotalUSD
            // 
            this.txtTotalUSD.BackColor = System.Drawing.SystemColors.Info;
            this.txtTotalUSD.Enabled = false;
            this.txtTotalUSD.Location = new System.Drawing.Point(965, 501);
            this.txtTotalUSD.Name = "txtTotalUSD";
            this.txtTotalUSD.Size = new System.Drawing.Size(218, 26);
            this.txtTotalUSD.TabIndex = 10;
            this.txtTotalUSD.Visible = false;
            // 
            // txtTotalKHR
            // 
            this.txtTotalKHR.BackColor = System.Drawing.SystemColors.Info;
            this.txtTotalKHR.Enabled = false;
            this.txtTotalKHR.Location = new System.Drawing.Point(582, 500);
            this.txtTotalKHR.Name = "txtTotalKHR";
            this.txtTotalKHR.Size = new System.Drawing.Size(360, 26);
            this.txtTotalKHR.TabIndex = 9;
            this.txtTotalKHR.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(421, 504);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 20);
            this.label7.TabIndex = 8;
            this.label7.Text = "សរុបសាច់ប្រាក់";
            this.label7.Visible = false;
            // 
            // btnNew
            // 
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.Location = new System.Drawing.Point(185, 499);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(76, 45);
            this.btnNew.TabIndex = 7;
            this.btnNew.Text = "បន្ថែម";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnReport
            // 
            this.btnReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReport.Location = new System.Drawing.Point(267, 500);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(132, 44);
            this.btnReport.TabIndex = 6;
            this.btnReport.Text = "របាយការណ៍";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Visible = false;
            // 
            // btnUpdata
            // 
            this.btnUpdata.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdata.Location = new System.Drawing.Point(99, 499);
            this.btnUpdata.Name = "btnUpdata";
            this.btnUpdata.Size = new System.Drawing.Size(80, 44);
            this.btnUpdata.TabIndex = 5;
            this.btnUpdata.Text = "កែប្រែ";
            this.btnUpdata.UseVisualStyleBackColor = true;
            this.btnUpdata.Click += new System.EventHandler(this.btnUpdata_Click);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Location = new System.Drawing.Point(3, 499);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 44);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "រក្សាទុក";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dgvShow
            // 
            this.dgvShow.AllowUserToAddRows = false;
            this.dgvShow.AllowUserToDeleteRows = false;
            this.dgvShow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvShow.AutoGenerateColumns = false;
            this.dgvShow.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShow.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvShow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShow.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.docEntryDataGridViewTextBoxColumn,
            this.RowNo,
            this.iDNoDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.addressDataGridViewTextBoxColumn,
            this.khDataGridViewTextBoxColumn,
            this.usdDataGridViewTextBoxColumn,
            this.otherDataGridViewTextBoxColumn,
            this.projectTypeDataGridViewTextBoxColumn,
            this.projectCodeDataGridViewTextBoxColumn});
            this.dgvShow.DataSource = this.clsProjectDetailsBindingSource;
            this.dgvShow.Location = new System.Drawing.Point(427, 164);
            this.dgvShow.MultiSelect = false;
            this.dgvShow.Name = "dgvShow";
            this.dgvShow.ReadOnly = true;
            this.dgvShow.RowHeadersWidth = 51;
            this.dgvShow.RowTemplate.Height = 24;
            this.dgvShow.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShow.Size = new System.Drawing.Size(756, 315);
            this.dgvShow.TabIndex = 3;
            this.dgvShow.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShow_CellClick);
            // 
            // RowNo
            // 
            this.RowNo.DataPropertyName = "RowNo";
            this.RowNo.FillWeight = 71.06599F;
            this.RowNo.HeaderText = "ល.រ";
            this.RowNo.MinimumWidth = 6;
            this.RowNo.Name = "RowNo";
            this.RowNo.ReadOnly = true;
            // 
            // groupSearch
            // 
            this.groupSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupSearch.Controls.Add(this.txtSearch);
            this.groupSearch.Controls.Add(this.radioName);
            this.groupSearch.Controls.Add(this.radioID);
            this.groupSearch.Location = new System.Drawing.Point(427, 3);
            this.groupSearch.Name = "groupSearch";
            this.groupSearch.Size = new System.Drawing.Size(756, 155);
            this.groupSearch.TabIndex = 2;
            this.groupSearch.TabStop = false;
            this.groupSearch.Text = "ស្វែងរក";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(35, 91);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(715, 26);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // radioName
            // 
            this.radioName.AutoSize = true;
            this.radioName.Location = new System.Drawing.Point(202, 44);
            this.radioName.Name = "radioName";
            this.radioName.Size = new System.Drawing.Size(84, 24);
            this.radioName.TabIndex = 1;
            this.radioName.TabStop = true;
            this.radioName.Text = "គោត្ត-នាម";
            this.radioName.UseVisualStyleBackColor = true;
            this.radioName.Visible = false;
            // 
            // radioID
            // 
            this.radioID.AutoSize = true;
            this.radioID.Location = new System.Drawing.Point(35, 44);
            this.radioID.Name = "radioID";
            this.radioID.Size = new System.Drawing.Size(88, 24);
            this.radioID.TabIndex = 0;
            this.radioID.TabStop = true;
            this.radioID.Text = "លេខសម្គាល់";
            this.radioID.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtOther);
            this.groupBox2.Controls.Add(this.NumDollar);
            this.groupBox2.Controls.Add(this.NumRiels);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(3, 249);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(418, 230);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ចំណងដៃ";
            // 
            // txtOther
            // 
            this.txtOther.BackColor = System.Drawing.SystemColors.Info;
            this.txtOther.Location = new System.Drawing.Point(147, 138);
            this.txtOther.Multiline = true;
            this.txtOther.Name = "txtOther";
            this.txtOther.Size = new System.Drawing.Size(249, 78);
            this.txtOther.TabIndex = 10;
            // 
            // NumDollar
            // 
            this.NumDollar.BackColor = System.Drawing.SystemColors.Info;
            this.NumDollar.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.NumDollar.Location = new System.Drawing.Point(147, 85);
            this.NumDollar.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NumDollar.Name = "NumDollar";
            this.NumDollar.Size = new System.Drawing.Size(249, 26);
            this.NumDollar.TabIndex = 9;
            this.NumDollar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NumDollar_KeyDown);
            // 
            // NumRiels
            // 
            this.NumRiels.BackColor = System.Drawing.SystemColors.Info;
            this.NumRiels.Increment = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.NumRiels.Location = new System.Drawing.Point(147, 29);
            this.NumRiels.Maximum = new decimal(new int[] {
            1661992959,
            1808227885,
            5,
            0});
            this.NumRiels.Name = "NumRiels";
            this.NumRiels.Size = new System.Drawing.Size(249, 26);
            this.NumRiels.TabIndex = 8;
            this.NumRiels.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NumRiels_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(0, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 20);
            this.label6.TabIndex = 7;
            this.label6.Text = "ផ្សេងៗ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(0, 87);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 6;
            this.label5.Text = "ប្រាក់ដុល្លា";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(0, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "ប្រាក់រៀល";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cboName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtID);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(418, 240);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ព័ត៏មានភ្ញៀវ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddress.Location = new System.Drawing.Point(147, 133);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(249, 89);
            this.txtAddress.TabIndex = 5;
            this.txtAddress.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddress_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "អាស័យដ្ឋាន";
            // 
            // cboName
            // 
            this.cboName.BackColor = System.Drawing.SystemColors.Info;
            this.cboName.FormattingEnabled = true;
            this.cboName.Location = new System.Drawing.Point(147, 83);
            this.cboName.Name = "cboName";
            this.cboName.Size = new System.Drawing.Size(249, 28);
            this.cboName.TabIndex = 3;
            this.cboName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboName_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "គោត្ត-នាម";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.SystemColors.Info;
            this.txtID.Location = new System.Drawing.Point(147, 32);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(249, 26);
            this.txtID.TabIndex = 1;
            this.txtID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtID_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "លេខសម្គាល់";
            // 
            // docEntryDataGridViewTextBoxColumn
            // 
            this.docEntryDataGridViewTextBoxColumn.DataPropertyName = "DocEntry";
            this.docEntryDataGridViewTextBoxColumn.HeaderText = "DocEntry";
            this.docEntryDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.docEntryDataGridViewTextBoxColumn.Name = "docEntryDataGridViewTextBoxColumn";
            this.docEntryDataGridViewTextBoxColumn.ReadOnly = true;
            this.docEntryDataGridViewTextBoxColumn.Visible = false;
            // 
            // iDNoDataGridViewTextBoxColumn
            // 
            this.iDNoDataGridViewTextBoxColumn.DataPropertyName = "IDNo";
            this.iDNoDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.iDNoDataGridViewTextBoxColumn.HeaderText = "លេខសម្គាល់";
            this.iDNoDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iDNoDataGridViewTextBoxColumn.Name = "iDNoDataGridViewTextBoxColumn";
            this.iDNoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.nameDataGridViewTextBoxColumn.HeaderText = "គោត្ត-នាម";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // addressDataGridViewTextBoxColumn
            // 
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.addressDataGridViewTextBoxColumn.HeaderText = "អាស័យដ្ឋាន";
            this.addressDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // khDataGridViewTextBoxColumn
            // 
            this.khDataGridViewTextBoxColumn.DataPropertyName = "Kh";
            this.khDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.khDataGridViewTextBoxColumn.HeaderText = "ប្រាក់រៀល";
            this.khDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.khDataGridViewTextBoxColumn.Name = "khDataGridViewTextBoxColumn";
            this.khDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // usdDataGridViewTextBoxColumn
            // 
            this.usdDataGridViewTextBoxColumn.DataPropertyName = "Usd";
            this.usdDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.usdDataGridViewTextBoxColumn.HeaderText = "ប្រាក់ដុល្លា";
            this.usdDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.usdDataGridViewTextBoxColumn.Name = "usdDataGridViewTextBoxColumn";
            this.usdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // otherDataGridViewTextBoxColumn
            // 
            this.otherDataGridViewTextBoxColumn.DataPropertyName = "Other";
            this.otherDataGridViewTextBoxColumn.FillWeight = 104.8224F;
            this.otherDataGridViewTextBoxColumn.HeaderText = "ផ្សេងៗ";
            this.otherDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.otherDataGridViewTextBoxColumn.Name = "otherDataGridViewTextBoxColumn";
            this.otherDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // projectTypeDataGridViewTextBoxColumn
            // 
            this.projectTypeDataGridViewTextBoxColumn.DataPropertyName = "ProjectType";
            this.projectTypeDataGridViewTextBoxColumn.HeaderText = "ProjectType";
            this.projectTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.projectTypeDataGridViewTextBoxColumn.Name = "projectTypeDataGridViewTextBoxColumn";
            this.projectTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.projectTypeDataGridViewTextBoxColumn.Visible = false;
            // 
            // projectCodeDataGridViewTextBoxColumn
            // 
            this.projectCodeDataGridViewTextBoxColumn.DataPropertyName = "ProjectCode";
            this.projectCodeDataGridViewTextBoxColumn.HeaderText = "ProjectCode";
            this.projectCodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.projectCodeDataGridViewTextBoxColumn.Name = "projectCodeDataGridViewTextBoxColumn";
            this.projectCodeDataGridViewTextBoxColumn.ReadOnly = true;
            this.projectCodeDataGridViewTextBoxColumn.Visible = false;
            // 
            // clsProjectDetailsBindingSource
            // 
            this.clsProjectDetailsBindingSource.DataSource = typeof(Demo_Mid_Term.Classes.ClsProjectDetails);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1195, 621);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 7, 4, 7);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShow)).EndInit();
            this.groupSearch.ResumeLayout(false);
            this.groupSearch.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumDollar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumRiels)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsProjectDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clsProjectDetailsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuLogout;
        private System.Windows.Forms.ToolStripMenuItem MenuSetPass;
        private System.Windows.Forms.ToolStripMenuItem MenuSetup;
        private System.Windows.Forms.ToolStripMenuItem MenuNew;
        private System.Windows.Forms.ToolStripMenuItem MenuOpen;
        private System.Windows.Forms.ToolStripMenuItem MenuExit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtOther;
        private System.Windows.Forms.NumericUpDown NumDollar;
        private System.Windows.Forms.NumericUpDown NumRiels;
        private System.Windows.Forms.GroupBox groupSearch;
        private System.Windows.Forms.RadioButton radioName;
        private System.Windows.Forms.RadioButton radioID;
        private System.Windows.Forms.DataGridView dgvShow;
        private System.Windows.Forms.Button btnUpdata;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtTotalUSD;
        private System.Windows.Forms.TextBox txtTotalKHR;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Button btnNew;
        public System.Windows.Forms.TextBox txtSearch;
        public System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.BindingSource bsProjectDetail;
        private System.Windows.Forms.BindingSource clsProjectDetailsBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn docEntryDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn RowNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn khDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn usdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn otherDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn projectTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn projectCodeDataGridViewTextBoxColumn;
    }
}