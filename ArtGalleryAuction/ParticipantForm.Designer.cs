namespace ArtGalleryAuction
{
    partial class ParticipantForm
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
            this.tabParticipants = new System.Windows.Forms.TabPage();
            this.tabBids = new System.Windows.Forms.TabPage();
            this.dgvParticipants = new System.Windows.Forms.DataGridView();
            this.grpParticipant = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblBidLot = new System.Windows.Forms.Label();
            this.cmbBidLot = new System.Windows.Forms.ComboBox();
            this.dgvBids = new System.Windows.Forms.DataGridView();
            this.grpBid = new System.Windows.Forms.GroupBox();
            this.lblLotInfo = new System.Windows.Forms.Label();
            this.lblBidParticipant = new System.Windows.Forms.Label();
            this.cmbBidParticipant = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.btnPlaceBid = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabParticipants.SuspendLayout();
            this.tabBids.SuspendLayout();
            this.grpParticipant.SuspendLayout();
            this.grpBid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBids)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabParticipants);
            this.tabControl.Controls.Add(this.tabBids);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1100, 680);
            this.tabControl.TabIndex = 0;
            // 
            // tabParticipants
            // 
            this.tabParticipants.Controls.Add(this.dgvParticipants);
            this.tabParticipants.Controls.Add(this.grpParticipant);
            this.tabParticipants.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabParticipants.Location = new System.Drawing.Point(4, 29);
            this.tabParticipants.Name = "tabParticipants";
            this.tabParticipants.Padding = new System.Windows.Forms.Padding(3);
            this.tabParticipants.Size = new System.Drawing.Size(1092, 647);
            this.tabParticipants.TabIndex = 1;
            this.tabParticipants.Text = "Учасники";
            // 
            // tabBids
            // 
            this.tabBids.Controls.Add(this.lblBidLot);
            this.tabBids.Controls.Add(this.cmbBidLot);
            this.tabBids.Controls.Add(this.dgvBids);
            this.tabBids.Controls.Add(this.grpBid);
            this.tabBids.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabBids.Location = new System.Drawing.Point(4, 29);
            this.tabBids.Name = "tabBids";
            this.tabBids.Padding = new System.Windows.Forms.Padding(3);
            this.tabBids.Size = new System.Drawing.Size(1092, 647);
            this.tabBids.TabIndex = 2;
            this.tabBids.Text = "Ставки";
            // 
            // dgvParticipants
            // 
            this.dgvParticipants.AllowUserToAddRows = false;
            this.dgvParticipants.AllowUserToDeleteRows = false;
            this.dgvParticipants.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvParticipants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParticipants.BackgroundColor = System.Drawing.Color.White;
            this.dgvParticipants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParticipants.Location = new System.Drawing.Point(15, 15);
            this.dgvParticipants.MultiSelect = false;
            this.dgvParticipants.Name = "dgvParticipants";
            this.dgvParticipants.ReadOnly = true;
            this.dgvParticipants.RowHeadersVisible = false;
            this.dgvParticipants.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParticipants.Size = new System.Drawing.Size(650, 600);
            this.dgvParticipants.TabIndex = 3;
            this.dgvParticipants.SelectionChanged += new System.EventHandler(this.dgvParticipants_SelectionChanged);
            // 
            // grpParticipant
            // 
            this.grpParticipant.Controls.Add(this.lblFirstName);
            this.grpParticipant.Controls.Add(this.txtFirstName);
            this.grpParticipant.Controls.Add(this.lblLastName);
            this.grpParticipant.Controls.Add(this.txtLastName);
            this.grpParticipant.Controls.Add(this.lblPhone);
            this.grpParticipant.Controls.Add(this.txtPhone);
            this.grpParticipant.Controls.Add(this.lblEmail);
            this.grpParticipant.Controls.Add(this.txtEmail);
            this.grpParticipant.Controls.Add(this.btnAdd);
            this.grpParticipant.Controls.Add(this.btnUpdate);
            this.grpParticipant.Controls.Add(this.btnDelete);
            this.grpParticipant.Controls.Add(this.btnClear);
            this.grpParticipant.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpParticipant.BackColor = System.Drawing.Color.White;
            this.grpParticipant.Location = new System.Drawing.Point(680, 10);
            this.grpParticipant.Name = "grpParticipant";
            this.grpParticipant.Size = new System.Drawing.Size(395, 320);
            this.grpParticipant.TabIndex = 4;
            this.grpParticipant.Text = "Дані учасника";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(15, 28);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 5;
            this.lblFirstName.Text = "Ім'я";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(15, 50);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(365, 25);
            this.txtFirstName.TabIndex = 6;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(15, 82);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 7;
            this.lblLastName.Text = "Прізвище";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(15, 104);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(365, 25);
            this.txtLastName.TabIndex = 8;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 136);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "Телефон";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(15, 158);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(365, 25);
            this.txtPhone.TabIndex = 10;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(15, 190);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Електронна пошта";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(15, 212);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(365, 25);
            this.txtEmail.TabIndex = 12;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 260);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 35);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(108, 260);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(85, 35);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Зберегти";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(201, 260);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 35);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(294, 260);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(86, 35);
            this.btnClear.TabIndex = 16;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblBidLot
            // 
            this.lblBidLot.AutoSize = true;
            this.lblBidLot.Location = new System.Drawing.Point(15, 15);
            this.lblBidLot.Name = "lblBidLot";
            this.lblBidLot.TabIndex = 17;
            this.lblBidLot.Text = "Лот:";
            // 
            // cmbBidLot
            // 
            this.cmbBidLot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBidLot.FormattingEnabled = true;
            this.cmbBidLot.Location = new System.Drawing.Point(60, 12);
            this.cmbBidLot.Name = "cmbBidLot";
            this.cmbBidLot.Size = new System.Drawing.Size(605, 25);
            this.cmbBidLot.TabIndex = 18;
            this.cmbBidLot.SelectedIndexChanged += new System.EventHandler(this.cmbBidLot_SelectedIndexChanged);
            // 
            // dgvBids
            // 
            this.dgvBids.AllowUserToAddRows = false;
            this.dgvBids.AllowUserToDeleteRows = false;
            this.dgvBids.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvBids.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBids.BackgroundColor = System.Drawing.Color.White;
            this.dgvBids.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBids.Location = new System.Drawing.Point(15, 50);
            this.dgvBids.MultiSelect = false;
            this.dgvBids.Name = "dgvBids";
            this.dgvBids.ReadOnly = true;
            this.dgvBids.RowHeadersVisible = false;
            this.dgvBids.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBids.Size = new System.Drawing.Size(650, 565);
            this.dgvBids.TabIndex = 19;
            // 
            // grpBid
            // 
            this.grpBid.Controls.Add(this.lblLotInfo);
            this.grpBid.Controls.Add(this.lblBidParticipant);
            this.grpBid.Controls.Add(this.cmbBidParticipant);
            this.grpBid.Controls.Add(this.lblAmount);
            this.grpBid.Controls.Add(this.nudAmount);
            this.grpBid.Controls.Add(this.btnPlaceBid);
            this.grpBid.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpBid.BackColor = System.Drawing.Color.White;
            this.grpBid.Location = new System.Drawing.Point(680, 10);
            this.grpBid.Name = "grpBid";
            this.grpBid.Size = new System.Drawing.Size(395, 330);
            this.grpBid.TabIndex = 20;
            this.grpBid.Text = "Нова ставка";
            // 
            // lblLotInfo
            // 
            this.lblLotInfo.Location = new System.Drawing.Point(15, 28);
            this.lblLotInfo.Name = "lblLotInfo";
            this.lblLotInfo.Size = new System.Drawing.Size(365, 115);
            this.lblLotInfo.TabIndex = 21;
            this.lblLotInfo.Text = "Виберіть лот";
            // 
            // lblBidParticipant
            // 
            this.lblBidParticipant.AutoSize = true;
            this.lblBidParticipant.Location = new System.Drawing.Point(15, 148);
            this.lblBidParticipant.Name = "lblBidParticipant";
            this.lblBidParticipant.TabIndex = 22;
            this.lblBidParticipant.Text = "Учасник";
            // 
            // cmbBidParticipant
            // 
            this.cmbBidParticipant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBidParticipant.FormattingEnabled = true;
            this.cmbBidParticipant.Location = new System.Drawing.Point(15, 170);
            this.cmbBidParticipant.Name = "cmbBidParticipant";
            this.cmbBidParticipant.Size = new System.Drawing.Size(365, 25);
            this.cmbBidParticipant.TabIndex = 23;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(15, 202);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 24;
            this.lblAmount.Text = "Сума ставки";
            // 
            // nudAmount
            // 
            this.nudAmount.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudAmount.Location = new System.Drawing.Point(15, 224);
            this.nudAmount.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudAmount.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(365, 25);
            this.nudAmount.TabIndex = 25;
            this.nudAmount.ThousandsSeparator = true;
            this.nudAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnPlaceBid
            // 
            this.btnPlaceBid.Location = new System.Drawing.Point(15, 268);
            this.btnPlaceBid.Name = "btnPlaceBid";
            this.btnPlaceBid.Size = new System.Drawing.Size(365, 40);
            this.btnPlaceBid.TabIndex = 26;
            this.btnPlaceBid.Text = "Зробити ставку";
            this.btnPlaceBid.UseVisualStyleBackColor = true;
            this.btnPlaceBid.Click += new System.EventHandler(this.btnPlaceBid_Click);
            // 
            // ParticipantForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ParticipantForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учасники та ставки";
            this.Load += new System.EventHandler(this.ParticipantForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBids)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            this.grpBid.ResumeLayout(false);
            this.grpBid.PerformLayout();
            this.grpParticipant.ResumeLayout(false);
            this.grpParticipant.PerformLayout();
            this.tabBids.ResumeLayout(false);
            this.tabBids.PerformLayout();
            this.tabParticipants.ResumeLayout(false);
            this.tabParticipants.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabParticipants;
        private System.Windows.Forms.TabPage tabBids;
        private System.Windows.Forms.DataGridView dgvParticipants;
        private System.Windows.Forms.GroupBox grpParticipant;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblBidLot;
        private System.Windows.Forms.ComboBox cmbBidLot;
        private System.Windows.Forms.DataGridView dgvBids;
        private System.Windows.Forms.GroupBox grpBid;
        private System.Windows.Forms.Label lblLotInfo;
        private System.Windows.Forms.Label lblBidParticipant;
        private System.Windows.Forms.ComboBox cmbBidParticipant;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Button btnPlaceBid;
    }
}
