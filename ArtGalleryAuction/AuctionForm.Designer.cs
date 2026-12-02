namespace ArtGalleryAuction
{
    partial class AuctionForm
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
            this.tabAuctions = new System.Windows.Forms.TabPage();
            this.tabLots = new System.Windows.Forms.TabPage();
            this.dgvAuctions = new System.Windows.Forms.DataGridView();
            this.grpAuction = new System.Windows.Forms.GroupBox();
            this.lblAuctionTitle = new System.Windows.Forms.Label();
            this.txtAuctionTitle = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblAuctionStatus = new System.Windows.Forms.Label();
            this.btnAddAuction = new System.Windows.Forms.Button();
            this.btnUpdateAuction = new System.Windows.Forms.Button();
            this.btnDeleteAuction = new System.Windows.Forms.Button();
            this.btnFinishAuction = new System.Windows.Forms.Button();
            this.btnExportResults = new System.Windows.Forms.Button();
            this.lblLotAuction = new System.Windows.Forms.Label();
            this.cmbLotAuction = new System.Windows.Forms.ComboBox();
            this.dgvLots = new System.Windows.Forms.DataGridView();
            this.grpLot = new System.Windows.Forms.GroupBox();
            this.lblLotArtwork = new System.Windows.Forms.Label();
            this.cmbLotArtwork = new System.Windows.Forms.ComboBox();
            this.lblStartPrice = new System.Windows.Forms.Label();
            this.nudStartPrice = new System.Windows.Forms.NumericUpDown();
            this.lblReservePrice = new System.Windows.Forms.Label();
            this.nudReservePrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddLot = new System.Windows.Forms.Button();
            this.btnUpdateLot = new System.Windows.Forms.Button();
            this.btnDeleteLot = new System.Windows.Forms.Button();
            this.lblLotHint = new System.Windows.Forms.Label();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.tabControl.SuspendLayout();
            this.tabAuctions.SuspendLayout();
            this.tabLots.SuspendLayout();
            this.grpAuction.SuspendLayout();
            this.grpLot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLots)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReservePrice)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabAuctions);
            this.tabControl.Controls.Add(this.tabLots);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1100, 680);
            this.tabControl.TabIndex = 0;
            // 
            // tabAuctions
            // 
            this.tabAuctions.Controls.Add(this.dgvAuctions);
            this.tabAuctions.Controls.Add(this.grpAuction);
            this.tabAuctions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabAuctions.Location = new System.Drawing.Point(4, 29);
            this.tabAuctions.Name = "tabAuctions";
            this.tabAuctions.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuctions.Size = new System.Drawing.Size(1092, 647);
            this.tabAuctions.TabIndex = 1;
            this.tabAuctions.Text = "Аукціони";
            // 
            // tabLots
            // 
            this.tabLots.Controls.Add(this.lblLotAuction);
            this.tabLots.Controls.Add(this.cmbLotAuction);
            this.tabLots.Controls.Add(this.dgvLots);
            this.tabLots.Controls.Add(this.grpLot);
            this.tabLots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabLots.Location = new System.Drawing.Point(4, 29);
            this.tabLots.Name = "tabLots";
            this.tabLots.Padding = new System.Windows.Forms.Padding(3);
            this.tabLots.Size = new System.Drawing.Size(1092, 647);
            this.tabLots.TabIndex = 2;
            this.tabLots.Text = "Лоти";
            // 
            // dgvAuctions
            // 
            this.dgvAuctions.AllowUserToAddRows = false;
            this.dgvAuctions.AllowUserToDeleteRows = false;
            this.dgvAuctions.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvAuctions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuctions.BackgroundColor = System.Drawing.Color.White;
            this.dgvAuctions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuctions.Location = new System.Drawing.Point(15, 15);
            this.dgvAuctions.MultiSelect = false;
            this.dgvAuctions.Name = "dgvAuctions";
            this.dgvAuctions.ReadOnly = true;
            this.dgvAuctions.RowHeadersVisible = false;
            this.dgvAuctions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuctions.Size = new System.Drawing.Size(650, 600);
            this.dgvAuctions.TabIndex = 3;
            this.dgvAuctions.SelectionChanged += new System.EventHandler(this.dgvAuctions_SelectionChanged);
            // 
            // grpAuction
            // 
            this.grpAuction.Controls.Add(this.lblAuctionTitle);
            this.grpAuction.Controls.Add(this.txtAuctionTitle);
            this.grpAuction.Controls.Add(this.lblStartDate);
            this.grpAuction.Controls.Add(this.dtpStartDate);
            this.grpAuction.Controls.Add(this.lblEndDate);
            this.grpAuction.Controls.Add(this.dtpEndDate);
            this.grpAuction.Controls.Add(this.lblStatusCaption);
            this.grpAuction.Controls.Add(this.lblAuctionStatus);
            this.grpAuction.Controls.Add(this.btnAddAuction);
            this.grpAuction.Controls.Add(this.btnUpdateAuction);
            this.grpAuction.Controls.Add(this.btnDeleteAuction);
            this.grpAuction.Controls.Add(this.btnFinishAuction);
            this.grpAuction.Controls.Add(this.btnExportResults);
            this.grpAuction.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpAuction.BackColor = System.Drawing.Color.White;
            this.grpAuction.Location = new System.Drawing.Point(680, 10);
            this.grpAuction.Name = "grpAuction";
            this.grpAuction.Size = new System.Drawing.Size(395, 330);
            this.grpAuction.TabIndex = 4;
            this.grpAuction.Text = "Дані аукціону";
            // 
            // lblAuctionTitle
            // 
            this.lblAuctionTitle.AutoSize = true;
            this.lblAuctionTitle.Location = new System.Drawing.Point(15, 28);
            this.lblAuctionTitle.Name = "lblAuctionTitle";
            this.lblAuctionTitle.TabIndex = 5;
            this.lblAuctionTitle.Text = "Назва аукціону";
            // 
            // txtAuctionTitle
            // 
            this.txtAuctionTitle.Location = new System.Drawing.Point(15, 50);
            this.txtAuctionTitle.Name = "txtAuctionTitle";
            this.txtAuctionTitle.Size = new System.Drawing.Size(365, 25);
            this.txtAuctionTitle.TabIndex = 6;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(15, 82);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.TabIndex = 7;
            this.lblStartDate.Text = "Дата початку";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(15, 104);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(175, 25);
            this.dtpStartDate.TabIndex = 8;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(205, 82);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.TabIndex = 9;
            this.lblEndDate.Text = "Дата завершення";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(205, 104);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(175, 25);
            this.dtpEndDate.TabIndex = 10;
            // 
            // lblStatusCaption
            // 
            this.lblStatusCaption.AutoSize = true;
            this.lblStatusCaption.Location = new System.Drawing.Point(15, 140);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.TabIndex = 11;
            this.lblStatusCaption.Text = "Статус:";
            // 
            // lblAuctionStatus
            // 
            this.lblAuctionStatus.AutoSize = true;
            this.lblAuctionStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAuctionStatus.Location = new System.Drawing.Point(80, 140);
            this.lblAuctionStatus.Name = "lblAuctionStatus";
            this.lblAuctionStatus.TabIndex = 12;
            this.lblAuctionStatus.Text = "-";
            // 
            // btnAddAuction
            // 
            this.btnAddAuction.Location = new System.Drawing.Point(15, 175);
            this.btnAddAuction.Name = "btnAddAuction";
            this.btnAddAuction.Size = new System.Drawing.Size(115, 35);
            this.btnAddAuction.TabIndex = 13;
            this.btnAddAuction.Text = "Додати";
            this.btnAddAuction.UseVisualStyleBackColor = true;
            this.btnAddAuction.Click += new System.EventHandler(this.btnAddAuction_Click);
            // 
            // btnUpdateAuction
            // 
            this.btnUpdateAuction.Location = new System.Drawing.Point(140, 175);
            this.btnUpdateAuction.Name = "btnUpdateAuction";
            this.btnUpdateAuction.Size = new System.Drawing.Size(115, 35);
            this.btnUpdateAuction.TabIndex = 14;
            this.btnUpdateAuction.Text = "Зберегти";
            this.btnUpdateAuction.UseVisualStyleBackColor = true;
            this.btnUpdateAuction.Click += new System.EventHandler(this.btnUpdateAuction_Click);
            // 
            // btnDeleteAuction
            // 
            this.btnDeleteAuction.Location = new System.Drawing.Point(265, 175);
            this.btnDeleteAuction.Name = "btnDeleteAuction";
            this.btnDeleteAuction.Size = new System.Drawing.Size(115, 35);
            this.btnDeleteAuction.TabIndex = 15;
            this.btnDeleteAuction.Text = "Видалити";
            this.btnDeleteAuction.UseVisualStyleBackColor = true;
            this.btnDeleteAuction.Click += new System.EventHandler(this.btnDeleteAuction_Click);
            // 
            // btnFinishAuction
            // 
            this.btnFinishAuction.Location = new System.Drawing.Point(15, 222);
            this.btnFinishAuction.Name = "btnFinishAuction";
            this.btnFinishAuction.Size = new System.Drawing.Size(365, 40);
            this.btnFinishAuction.TabIndex = 16;
            this.btnFinishAuction.Text = "Завершити аукціон і визначити переможців";
            this.btnFinishAuction.UseVisualStyleBackColor = true;
            this.btnFinishAuction.Click += new System.EventHandler(this.btnFinishAuction_Click);
            // 
            // btnExportResults
            // 
            this.btnExportResults.Location = new System.Drawing.Point(15, 272);
            this.btnExportResults.Name = "btnExportResults";
            this.btnExportResults.Size = new System.Drawing.Size(365, 35);
            this.btnExportResults.TabIndex = 17;
            this.btnExportResults.Text = "Експорт результатів в Excel";
            this.btnExportResults.UseVisualStyleBackColor = true;
            this.btnExportResults.Click += new System.EventHandler(this.btnExportResults_Click);
            // 
            // lblLotAuction
            // 
            this.lblLotAuction.AutoSize = true;
            this.lblLotAuction.Location = new System.Drawing.Point(15, 15);
            this.lblLotAuction.Name = "lblLotAuction";
            this.lblLotAuction.TabIndex = 18;
            this.lblLotAuction.Text = "Аукціон:";
            // 
            // cmbLotAuction
            // 
            this.cmbLotAuction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLotAuction.FormattingEnabled = true;
            this.cmbLotAuction.Location = new System.Drawing.Point(90, 12);
            this.cmbLotAuction.Name = "cmbLotAuction";
            this.cmbLotAuction.Size = new System.Drawing.Size(575, 25);
            this.cmbLotAuction.TabIndex = 19;
            this.cmbLotAuction.SelectedIndexChanged += new System.EventHandler(this.cmbLotAuction_SelectedIndexChanged);
            // 
            // dgvLots
            // 
            this.dgvLots.AllowUserToAddRows = false;
            this.dgvLots.AllowUserToDeleteRows = false;
            this.dgvLots.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvLots.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLots.BackgroundColor = System.Drawing.Color.White;
            this.dgvLots.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLots.Location = new System.Drawing.Point(15, 50);
            this.dgvLots.MultiSelect = false;
            this.dgvLots.Name = "dgvLots";
            this.dgvLots.ReadOnly = true;
            this.dgvLots.RowHeadersVisible = false;
            this.dgvLots.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLots.Size = new System.Drawing.Size(650, 565);
            this.dgvLots.TabIndex = 20;
            this.dgvLots.SelectionChanged += new System.EventHandler(this.dgvLots_SelectionChanged);
            // 
            // grpLot
            // 
            this.grpLot.Controls.Add(this.lblLotArtwork);
            this.grpLot.Controls.Add(this.cmbLotArtwork);
            this.grpLot.Controls.Add(this.lblStartPrice);
            this.grpLot.Controls.Add(this.nudStartPrice);
            this.grpLot.Controls.Add(this.lblReservePrice);
            this.grpLot.Controls.Add(this.nudReservePrice);
            this.grpLot.Controls.Add(this.btnAddLot);
            this.grpLot.Controls.Add(this.btnUpdateLot);
            this.grpLot.Controls.Add(this.btnDeleteLot);
            this.grpLot.Controls.Add(this.lblLotHint);
            this.grpLot.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpLot.BackColor = System.Drawing.Color.White;
            this.grpLot.Location = new System.Drawing.Point(680, 10);
            this.grpLot.Name = "grpLot";
            this.grpLot.Size = new System.Drawing.Size(395, 300);
            this.grpLot.TabIndex = 21;
            this.grpLot.Text = "Лот";
            // 
            // lblLotArtwork
            // 
            this.lblLotArtwork.AutoSize = true;
            this.lblLotArtwork.Location = new System.Drawing.Point(15, 28);
            this.lblLotArtwork.Name = "lblLotArtwork";
            this.lblLotArtwork.TabIndex = 22;
            this.lblLotArtwork.Text = "Мистецький твір";
            // 
            // cmbLotArtwork
            // 
            this.cmbLotArtwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLotArtwork.FormattingEnabled = true;
            this.cmbLotArtwork.Location = new System.Drawing.Point(15, 50);
            this.cmbLotArtwork.Name = "cmbLotArtwork";
            this.cmbLotArtwork.Size = new System.Drawing.Size(365, 25);
            this.cmbLotArtwork.TabIndex = 23;
            // 
            // lblStartPrice
            // 
            this.lblStartPrice.AutoSize = true;
            this.lblStartPrice.Location = new System.Drawing.Point(15, 82);
            this.lblStartPrice.Name = "lblStartPrice";
            this.lblStartPrice.TabIndex = 24;
            this.lblStartPrice.Text = "Початкова ціна";
            // 
            // nudStartPrice
            // 
            this.nudStartPrice.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudStartPrice.Location = new System.Drawing.Point(15, 104);
            this.nudStartPrice.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudStartPrice.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudStartPrice.Name = "nudStartPrice";
            this.nudStartPrice.Size = new System.Drawing.Size(175, 25);
            this.nudStartPrice.TabIndex = 25;
            this.nudStartPrice.ThousandsSeparator = true;
            this.nudStartPrice.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblReservePrice
            // 
            this.lblReservePrice.AutoSize = true;
            this.lblReservePrice.Location = new System.Drawing.Point(205, 82);
            this.lblReservePrice.Name = "lblReservePrice";
            this.lblReservePrice.TabIndex = 26;
            this.lblReservePrice.Text = "Резервна ціна";
            // 
            // nudReservePrice
            // 
            this.nudReservePrice.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudReservePrice.Location = new System.Drawing.Point(205, 104);
            this.nudReservePrice.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudReservePrice.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudReservePrice.Name = "nudReservePrice";
            this.nudReservePrice.Size = new System.Drawing.Size(175, 25);
            this.nudReservePrice.TabIndex = 27;
            this.nudReservePrice.ThousandsSeparator = true;
            this.nudReservePrice.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnAddLot
            // 
            this.btnAddLot.Location = new System.Drawing.Point(15, 145);
            this.btnAddLot.Name = "btnAddLot";
            this.btnAddLot.Size = new System.Drawing.Size(115, 35);
            this.btnAddLot.TabIndex = 28;
            this.btnAddLot.Text = "Додати лот";
            this.btnAddLot.UseVisualStyleBackColor = true;
            this.btnAddLot.Click += new System.EventHandler(this.btnAddLot_Click);
            // 
            // btnUpdateLot
            // 
            this.btnUpdateLot.Location = new System.Drawing.Point(140, 145);
            this.btnUpdateLot.Name = "btnUpdateLot";
            this.btnUpdateLot.Size = new System.Drawing.Size(115, 35);
            this.btnUpdateLot.TabIndex = 29;
            this.btnUpdateLot.Text = "Змінити ціни";
            this.btnUpdateLot.UseVisualStyleBackColor = true;
            this.btnUpdateLot.Click += new System.EventHandler(this.btnUpdateLot_Click);
            // 
            // btnDeleteLot
            // 
            this.btnDeleteLot.Location = new System.Drawing.Point(265, 145);
            this.btnDeleteLot.Name = "btnDeleteLot";
            this.btnDeleteLot.Size = new System.Drawing.Size(115, 35);
            this.btnDeleteLot.TabIndex = 30;
            this.btnDeleteLot.Text = "Видалити";
            this.btnDeleteLot.UseVisualStyleBackColor = true;
            this.btnDeleteLot.Click += new System.EventHandler(this.btnDeleteLot_Click);
            // 
            // lblLotHint
            // 
            this.lblLotHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(98)))), ((int)(((byte)(110)))));
            this.lblLotHint.Location = new System.Drawing.Point(15, 195);
            this.lblLotHint.Name = "lblLotHint";
            this.lblLotHint.Size = new System.Drawing.Size(365, 90);
            this.lblLotHint.TabIndex = 31;
            this.lblLotHint.Text = "Новий лот отримує статус «Активний». Ціни та сам лот можна змінити або видалити, поки за ним немає ставок.";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Книга Excel|*.xlsx";
            // 
            // AuctionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "AuctionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Аукціони та лоти";
            this.Load += new System.EventHandler(this.AuctionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReservePrice)).EndInit();
            this.grpLot.ResumeLayout(false);
            this.grpLot.PerformLayout();
            this.grpAuction.ResumeLayout(false);
            this.grpAuction.PerformLayout();
            this.tabLots.ResumeLayout(false);
            this.tabLots.PerformLayout();
            this.tabAuctions.ResumeLayout(false);
            this.tabAuctions.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabAuctions;
        private System.Windows.Forms.TabPage tabLots;
        private System.Windows.Forms.DataGridView dgvAuctions;
        private System.Windows.Forms.GroupBox grpAuction;
        private System.Windows.Forms.Label lblAuctionTitle;
        private System.Windows.Forms.TextBox txtAuctionTitle;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblAuctionStatus;
        private System.Windows.Forms.Button btnAddAuction;
        private System.Windows.Forms.Button btnUpdateAuction;
        private System.Windows.Forms.Button btnDeleteAuction;
        private System.Windows.Forms.Button btnFinishAuction;
        private System.Windows.Forms.Button btnExportResults;
        private System.Windows.Forms.Label lblLotAuction;
        private System.Windows.Forms.ComboBox cmbLotAuction;
        private System.Windows.Forms.DataGridView dgvLots;
        private System.Windows.Forms.GroupBox grpLot;
        private System.Windows.Forms.Label lblLotArtwork;
        private System.Windows.Forms.ComboBox cmbLotArtwork;
        private System.Windows.Forms.Label lblStartPrice;
        private System.Windows.Forms.NumericUpDown nudStartPrice;
        private System.Windows.Forms.Label lblReservePrice;
        private System.Windows.Forms.NumericUpDown nudReservePrice;
        private System.Windows.Forms.Button btnAddLot;
        private System.Windows.Forms.Button btnUpdateLot;
        private System.Windows.Forms.Button btnDeleteLot;
        private System.Windows.Forms.Label lblLotHint;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
