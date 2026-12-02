namespace ArtGalleryAuction
{
    partial class ArtworkForm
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCatalog = new System.Windows.Forms.TabPage();
            this.tabProvenance = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvArtworks = new System.Windows.Forms.DataGridView();
            this.grpArtwork = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblArtist = new System.Windows.Forms.Label();
            this.cmbArtist = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.lblMaterial = new System.Windows.Forms.Label();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.lblHeight = new System.Windows.Forms.Label();
            this.nudHeight = new System.Windows.Forms.NumericUpDown();
            this.lblWidth = new System.Windows.Forms.Label();
            this.nudWidth = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.picArtwork = new System.Windows.Forms.PictureBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnClearImage = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblProvArtwork = new System.Windows.Forms.Label();
            this.cmbProvArtwork = new System.Windows.Forms.ComboBox();
            this.dgvProvenance = new System.Windows.Forms.DataGridView();
            this.grpProvenance = new System.Windows.Forms.GroupBox();
            this.lblOwner = new System.Windows.Forms.Label();
            this.txtOwner = new System.Windows.Forms.TextBox();
            this.lblTransferDate = new System.Windows.Forms.Label();
            this.dtpTransferDate = new System.Windows.Forms.DateTimePicker();
            this.lblProvDescription = new System.Windows.Forms.Label();
            this.txtProvDescription = new System.Windows.Forms.TextBox();
            this.btnAddProvenance = new System.Windows.Forms.Button();
            this.btnDeleteProvenance = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.tabControl.SuspendLayout();
            this.tabCatalog.SuspendLayout();
            this.tabProvenance.SuspendLayout();
            this.grpArtwork.SuspendLayout();
            this.grpProvenance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArtworks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picArtwork)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProvenance)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCatalog);
            this.tabControl.Controls.Add(this.tabProvenance);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1100, 680);
            this.tabControl.TabIndex = 0;
            // 
            // tabCatalog
            // 
            this.tabCatalog.Controls.Add(this.lblSearch);
            this.tabCatalog.Controls.Add(this.txtSearch);
            this.tabCatalog.Controls.Add(this.btnExport);
            this.tabCatalog.Controls.Add(this.dgvArtworks);
            this.tabCatalog.Controls.Add(this.grpArtwork);
            this.tabCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabCatalog.Location = new System.Drawing.Point(4, 29);
            this.tabCatalog.Name = "tabCatalog";
            this.tabCatalog.Padding = new System.Windows.Forms.Padding(3);
            this.tabCatalog.Size = new System.Drawing.Size(1092, 647);
            this.tabCatalog.TabIndex = 1;
            this.tabCatalog.Text = "Каталог";
            // 
            // tabProvenance
            // 
            this.tabProvenance.Controls.Add(this.lblProvArtwork);
            this.tabProvenance.Controls.Add(this.cmbProvArtwork);
            this.tabProvenance.Controls.Add(this.dgvProvenance);
            this.tabProvenance.Controls.Add(this.grpProvenance);
            this.tabProvenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabProvenance.Location = new System.Drawing.Point(4, 29);
            this.tabProvenance.Name = "tabProvenance";
            this.tabProvenance.Padding = new System.Windows.Forms.Padding(3);
            this.tabProvenance.Size = new System.Drawing.Size(1092, 647);
            this.tabProvenance.TabIndex = 2;
            this.tabProvenance.Text = "Історія походження";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(15, 15);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Пошук за назвою:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(150, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(290, 25);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(455, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(210, 30);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Експорт каталогу в Excel";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // dgvArtworks
            // 
            this.dgvArtworks.AllowUserToAddRows = false;
            this.dgvArtworks.AllowUserToDeleteRows = false;
            this.dgvArtworks.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvArtworks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArtworks.BackgroundColor = System.Drawing.Color.White;
            this.dgvArtworks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArtworks.Location = new System.Drawing.Point(15, 50);
            this.dgvArtworks.MultiSelect = false;
            this.dgvArtworks.Name = "dgvArtworks";
            this.dgvArtworks.ReadOnly = true;
            this.dgvArtworks.RowHeadersVisible = false;
            this.dgvArtworks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArtworks.Size = new System.Drawing.Size(650, 565);
            this.dgvArtworks.TabIndex = 6;
            this.dgvArtworks.SelectionChanged += new System.EventHandler(this.dgvArtworks_SelectionChanged);
            // 
            // grpArtwork
            // 
            this.grpArtwork.Controls.Add(this.lblTitle);
            this.grpArtwork.Controls.Add(this.txtTitle);
            this.grpArtwork.Controls.Add(this.lblArtist);
            this.grpArtwork.Controls.Add(this.cmbArtist);
            this.grpArtwork.Controls.Add(this.lblYear);
            this.grpArtwork.Controls.Add(this.nudYear);
            this.grpArtwork.Controls.Add(this.lblMaterial);
            this.grpArtwork.Controls.Add(this.txtMaterial);
            this.grpArtwork.Controls.Add(this.lblHeight);
            this.grpArtwork.Controls.Add(this.nudHeight);
            this.grpArtwork.Controls.Add(this.lblWidth);
            this.grpArtwork.Controls.Add(this.nudWidth);
            this.grpArtwork.Controls.Add(this.lblDescription);
            this.grpArtwork.Controls.Add(this.rtbDescription);
            this.grpArtwork.Controls.Add(this.picArtwork);
            this.grpArtwork.Controls.Add(this.btnLoadImage);
            this.grpArtwork.Controls.Add(this.btnClearImage);
            this.grpArtwork.Controls.Add(this.btnAdd);
            this.grpArtwork.Controls.Add(this.btnUpdate);
            this.grpArtwork.Controls.Add(this.btnDelete);
            this.grpArtwork.Controls.Add(this.btnClear);
            this.grpArtwork.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.grpArtwork.BackColor = System.Drawing.Color.White;
            this.grpArtwork.Location = new System.Drawing.Point(680, 10);
            this.grpArtwork.Name = "grpArtwork";
            this.grpArtwork.Size = new System.Drawing.Size(395, 605);
            this.grpArtwork.TabIndex = 7;
            this.grpArtwork.Text = "Дані твору";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(15, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Назва";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(15, 50);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(365, 25);
            this.txtTitle.TabIndex = 9;
            // 
            // lblArtist
            // 
            this.lblArtist.AutoSize = true;
            this.lblArtist.Location = new System.Drawing.Point(15, 82);
            this.lblArtist.Name = "lblArtist";
            this.lblArtist.TabIndex = 10;
            this.lblArtist.Text = "Автор";
            // 
            // cmbArtist
            // 
            this.cmbArtist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArtist.FormattingEnabled = true;
            this.cmbArtist.Location = new System.Drawing.Point(15, 104);
            this.cmbArtist.Name = "cmbArtist";
            this.cmbArtist.Size = new System.Drawing.Size(365, 25);
            this.cmbArtist.TabIndex = 11;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(15, 136);
            this.lblYear.Name = "lblYear";
            this.lblYear.TabIndex = 12;
            this.lblYear.Text = "Рік створення";
            // 
            // nudYear
            // 
            this.nudYear.Location = new System.Drawing.Point(15, 158);
            this.nudYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudYear.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(110, 25);
            this.nudYear.TabIndex = 13;
            this.nudYear.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // lblMaterial
            // 
            this.lblMaterial.AutoSize = true;
            this.lblMaterial.Location = new System.Drawing.Point(135, 136);
            this.lblMaterial.Name = "lblMaterial";
            this.lblMaterial.TabIndex = 14;
            this.lblMaterial.Text = "Матеріал";
            // 
            // txtMaterial
            // 
            this.txtMaterial.Location = new System.Drawing.Point(135, 158);
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(245, 25);
            this.txtMaterial.TabIndex = 15;
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Location = new System.Drawing.Point(15, 190);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.TabIndex = 16;
            this.lblHeight.Text = "Висота, см";
            // 
            // nudHeight
            // 
            this.nudHeight.DecimalPlaces = 1;
            this.nudHeight.Location = new System.Drawing.Point(15, 212);
            this.nudHeight.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudHeight.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudHeight.Name = "nudHeight";
            this.nudHeight.Size = new System.Drawing.Size(110, 25);
            this.nudHeight.TabIndex = 17;
            this.nudHeight.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Location = new System.Drawing.Point(135, 190);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.TabIndex = 18;
            this.lblWidth.Text = "Ширина, см";
            // 
            // nudWidth
            // 
            this.nudWidth.DecimalPlaces = 1;
            this.nudWidth.Location = new System.Drawing.Point(135, 212);
            this.nudWidth.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudWidth.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudWidth.Name = "nudWidth";
            this.nudWidth.Size = new System.Drawing.Size(110, 25);
            this.nudWidth.TabIndex = 19;
            this.nudWidth.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(15, 244);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 20;
            this.lblDescription.Text = "Опис, експертна думка, додаткові відомості";
            // 
            // rtbDescription
            // 
            this.rtbDescription.Location = new System.Drawing.Point(15, 266);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(365, 110);
            this.rtbDescription.TabIndex = 21;
            this.rtbDescription.Text = "";
            // 
            // picArtwork
            // 
            this.picArtwork.BackColor = System.Drawing.Color.White;
            this.picArtwork.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picArtwork.Location = new System.Drawing.Point(15, 386);
            this.picArtwork.Name = "picArtwork";
            this.picArtwork.Size = new System.Drawing.Size(230, 160);
            this.picArtwork.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picArtwork.TabIndex = 22;
            this.picArtwork.TabStop = false;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(255, 386);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(125, 32);
            this.btnLoadImage.TabIndex = 23;
            this.btnLoadImage.Text = "Завантажити...";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnClearImage
            // 
            this.btnClearImage.Location = new System.Drawing.Point(255, 424);
            this.btnClearImage.Name = "btnClearImage";
            this.btnClearImage.Size = new System.Drawing.Size(125, 32);
            this.btnClearImage.TabIndex = 24;
            this.btnClearImage.Text = "Прибрати";
            this.btnClearImage.UseVisualStyleBackColor = true;
            this.btnClearImage.Click += new System.EventHandler(this.btnClearImage_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 560);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 32);
            this.btnAdd.TabIndex = 25;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(107, 560);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(85, 32);
            this.btnUpdate.TabIndex = 26;
            this.btnUpdate.Text = "Зберегти";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(199, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 32);
            this.btnDelete.TabIndex = 27;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(291, 560);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(89, 32);
            this.btnClear.TabIndex = 28;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblProvArtwork
            // 
            this.lblProvArtwork.AutoSize = true;
            this.lblProvArtwork.Location = new System.Drawing.Point(15, 15);
            this.lblProvArtwork.Name = "lblProvArtwork";
            this.lblProvArtwork.TabIndex = 29;
            this.lblProvArtwork.Text = "Мистецький твір:";
            // 
            // cmbProvArtwork
            // 
            this.cmbProvArtwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvArtwork.FormattingEnabled = true;
            this.cmbProvArtwork.Location = new System.Drawing.Point(150, 12);
            this.cmbProvArtwork.Name = "cmbProvArtwork";
            this.cmbProvArtwork.Size = new System.Drawing.Size(515, 25);
            this.cmbProvArtwork.TabIndex = 30;
            this.cmbProvArtwork.SelectedIndexChanged += new System.EventHandler(this.cmbProvArtwork_SelectedIndexChanged);
            // 
            // dgvProvenance
            // 
            this.dgvProvenance.AllowUserToAddRows = false;
            this.dgvProvenance.AllowUserToDeleteRows = false;
            this.dgvProvenance.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvProvenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProvenance.BackgroundColor = System.Drawing.Color.White;
            this.dgvProvenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProvenance.Location = new System.Drawing.Point(15, 50);
            this.dgvProvenance.MultiSelect = false;
            this.dgvProvenance.Name = "dgvProvenance";
            this.dgvProvenance.ReadOnly = true;
            this.dgvProvenance.RowHeadersVisible = false;
            this.dgvProvenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProvenance.Size = new System.Drawing.Size(650, 565);
            this.dgvProvenance.TabIndex = 31;
            this.dgvProvenance.SelectionChanged += new System.EventHandler(this.dgvProvenance_SelectionChanged);
            // 
            // grpProvenance
            // 
            this.grpProvenance.Controls.Add(this.lblOwner);
            this.grpProvenance.Controls.Add(this.txtOwner);
            this.grpProvenance.Controls.Add(this.lblTransferDate);
            this.grpProvenance.Controls.Add(this.dtpTransferDate);
            this.grpProvenance.Controls.Add(this.lblProvDescription);
            this.grpProvenance.Controls.Add(this.txtProvDescription);
            this.grpProvenance.Controls.Add(this.btnAddProvenance);
            this.grpProvenance.Controls.Add(this.btnDeleteProvenance);
            this.grpProvenance.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpProvenance.BackColor = System.Drawing.Color.White;
            this.grpProvenance.Location = new System.Drawing.Point(680, 10);
            this.grpProvenance.Name = "grpProvenance";
            this.grpProvenance.Size = new System.Drawing.Size(395, 320);
            this.grpProvenance.TabIndex = 32;
            this.grpProvenance.Text = "Новий запис історії";
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.Location = new System.Drawing.Point(15, 28);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.TabIndex = 33;
            this.lblOwner.Text = "Попередній власник";
            // 
            // txtOwner
            // 
            this.txtOwner.Location = new System.Drawing.Point(15, 50);
            this.txtOwner.Name = "txtOwner";
            this.txtOwner.Size = new System.Drawing.Size(365, 25);
            this.txtOwner.TabIndex = 34;
            // 
            // lblTransferDate
            // 
            this.lblTransferDate.AutoSize = true;
            this.lblTransferDate.Location = new System.Drawing.Point(15, 82);
            this.lblTransferDate.Name = "lblTransferDate";
            this.lblTransferDate.TabIndex = 35;
            this.lblTransferDate.Text = "Дата передачі";
            // 
            // dtpTransferDate
            // 
            this.dtpTransferDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTransferDate.Location = new System.Drawing.Point(15, 104);
            this.dtpTransferDate.Name = "dtpTransferDate";
            this.dtpTransferDate.Size = new System.Drawing.Size(200, 25);
            this.dtpTransferDate.TabIndex = 36;
            // 
            // lblProvDescription
            // 
            this.lblProvDescription.AutoSize = true;
            this.lblProvDescription.Location = new System.Drawing.Point(15, 136);
            this.lblProvDescription.Name = "lblProvDescription";
            this.lblProvDescription.TabIndex = 37;
            this.lblProvDescription.Text = "Короткий опис";
            // 
            // txtProvDescription
            // 
            this.txtProvDescription.Location = new System.Drawing.Point(15, 158);
            this.txtProvDescription.Multiline = true;
            this.txtProvDescription.Name = "txtProvDescription";
            this.txtProvDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProvDescription.Size = new System.Drawing.Size(365, 90);
            this.txtProvDescription.TabIndex = 38;
            // 
            // btnAddProvenance
            // 
            this.btnAddProvenance.Location = new System.Drawing.Point(15, 265);
            this.btnAddProvenance.Name = "btnAddProvenance";
            this.btnAddProvenance.Size = new System.Drawing.Size(175, 35);
            this.btnAddProvenance.TabIndex = 39;
            this.btnAddProvenance.Text = "Додати запис";
            this.btnAddProvenance.UseVisualStyleBackColor = true;
            this.btnAddProvenance.Click += new System.EventHandler(this.btnAddProvenance_Click);
            // 
            // btnDeleteProvenance
            // 
            this.btnDeleteProvenance.Location = new System.Drawing.Point(205, 265);
            this.btnDeleteProvenance.Name = "btnDeleteProvenance";
            this.btnDeleteProvenance.Size = new System.Drawing.Size(175, 35);
            this.btnDeleteProvenance.TabIndex = 40;
            this.btnDeleteProvenance.Text = "Видалити запис";
            this.btnDeleteProvenance.UseVisualStyleBackColor = true;
            this.btnDeleteProvenance.Click += new System.EventHandler(this.btnDeleteProvenance_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Зображення|*.jpg;*.jpeg;*.png;*.bmp";
            this.openFileDialog.Title = "Виберіть зображення твору";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Книга Excel|*.xlsx";
            // 
            // ArtworkForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ArtworkForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Каталог мистецьких творів";
            this.Load += new System.EventHandler(this.ArtworkForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArtworks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picArtwork)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProvenance)).EndInit();
            this.grpProvenance.ResumeLayout(false);
            this.grpProvenance.PerformLayout();
            this.grpArtwork.ResumeLayout(false);
            this.grpArtwork.PerformLayout();
            this.tabProvenance.ResumeLayout(false);
            this.tabProvenance.PerformLayout();
            this.tabCatalog.ResumeLayout(false);
            this.tabCatalog.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabCatalog;
        private System.Windows.Forms.TabPage tabProvenance;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dgvArtworks;
        private System.Windows.Forms.GroupBox grpArtwork;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblArtist;
        private System.Windows.Forms.ComboBox cmbArtist;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.Label lblMaterial;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.NumericUpDown nudHeight;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.NumericUpDown nudWidth;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.RichTextBox rtbDescription;
        private System.Windows.Forms.PictureBox picArtwork;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnClearImage;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblProvArtwork;
        private System.Windows.Forms.ComboBox cmbProvArtwork;
        private System.Windows.Forms.DataGridView dgvProvenance;
        private System.Windows.Forms.GroupBox grpProvenance;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox txtOwner;
        private System.Windows.Forms.Label lblTransferDate;
        private System.Windows.Forms.DateTimePicker dtpTransferDate;
        private System.Windows.Forms.Label lblProvDescription;
        private System.Windows.Forms.TextBox txtProvDescription;
        private System.Windows.Forms.Button btnAddProvenance;
        private System.Windows.Forms.Button btnDeleteProvenance;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
