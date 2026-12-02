namespace ArtGalleryAuction
{
    partial class ExhibitionForm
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
            this.dgvExhibitions = new System.Windows.Forms.DataGridView();
            this.grpExhibition = new System.Windows.Forms.GroupBox();
            this.lblExTitle = new System.Windows.Forms.Label();
            this.txtExTitle = new System.Windows.Forms.TextBox();
            this.lblExStart = new System.Windows.Forms.Label();
            this.dtpExStart = new System.Windows.Forms.DateTimePicker();
            this.lblExEnd = new System.Windows.Forms.Label();
            this.dtpExEnd = new System.Windows.Forms.DateTimePicker();
            this.lblExDescription = new System.Windows.Forms.Label();
            this.rtbExDescription = new System.Windows.Forms.RichTextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpExhibitionArtworks = new System.Windows.Forms.GroupBox();
            this.dgvExhibitionArtworks = new System.Windows.Forms.DataGridView();
            this.cmbExArtwork = new System.Windows.Forms.ComboBox();
            this.btnAddToExhibition = new System.Windows.Forms.Button();
            this.btnRemoveFromExhibition = new System.Windows.Forms.Button();
            this.grpExhibition.SuspendLayout();
            this.grpExhibitionArtworks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExhibitions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExhibitionArtworks)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvExhibitions
            // 
            this.dgvExhibitions.AllowUserToAddRows = false;
            this.dgvExhibitions.AllowUserToDeleteRows = false;
            this.dgvExhibitions.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvExhibitions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExhibitions.BackgroundColor = System.Drawing.Color.White;
            this.dgvExhibitions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExhibitions.Location = new System.Drawing.Point(15, 15);
            this.dgvExhibitions.MultiSelect = false;
            this.dgvExhibitions.Name = "dgvExhibitions";
            this.dgvExhibitions.ReadOnly = true;
            this.dgvExhibitions.RowHeadersVisible = false;
            this.dgvExhibitions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExhibitions.Size = new System.Drawing.Size(650, 300);
            this.dgvExhibitions.TabIndex = 0;
            this.dgvExhibitions.SelectionChanged += new System.EventHandler(this.dgvExhibitions_SelectionChanged);
            // 
            // grpExhibition
            // 
            this.grpExhibition.Controls.Add(this.lblExTitle);
            this.grpExhibition.Controls.Add(this.txtExTitle);
            this.grpExhibition.Controls.Add(this.lblExStart);
            this.grpExhibition.Controls.Add(this.dtpExStart);
            this.grpExhibition.Controls.Add(this.lblExEnd);
            this.grpExhibition.Controls.Add(this.dtpExEnd);
            this.grpExhibition.Controls.Add(this.lblExDescription);
            this.grpExhibition.Controls.Add(this.rtbExDescription);
            this.grpExhibition.Controls.Add(this.btnAdd);
            this.grpExhibition.Controls.Add(this.btnUpdate);
            this.grpExhibition.Controls.Add(this.btnDelete);
            this.grpExhibition.Controls.Add(this.btnClear);
            this.grpExhibition.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.grpExhibition.BackColor = System.Drawing.Color.White;
            this.grpExhibition.Location = new System.Drawing.Point(680, 15);
            this.grpExhibition.Name = "grpExhibition";
            this.grpExhibition.Size = new System.Drawing.Size(405, 380);
            this.grpExhibition.TabIndex = 1;
            this.grpExhibition.Text = "Дані виставки";
            // 
            // lblExTitle
            // 
            this.lblExTitle.AutoSize = true;
            this.lblExTitle.Location = new System.Drawing.Point(15, 28);
            this.lblExTitle.Name = "lblExTitle";
            this.lblExTitle.TabIndex = 2;
            this.lblExTitle.Text = "Назва виставки";
            // 
            // txtExTitle
            // 
            this.txtExTitle.Location = new System.Drawing.Point(15, 50);
            this.txtExTitle.Name = "txtExTitle";
            this.txtExTitle.Size = new System.Drawing.Size(375, 25);
            this.txtExTitle.TabIndex = 3;
            // 
            // lblExStart
            // 
            this.lblExStart.AutoSize = true;
            this.lblExStart.Location = new System.Drawing.Point(15, 82);
            this.lblExStart.Name = "lblExStart";
            this.lblExStart.TabIndex = 4;
            this.lblExStart.Text = "Дата початку";
            // 
            // dtpExStart
            // 
            this.dtpExStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExStart.Location = new System.Drawing.Point(15, 104);
            this.dtpExStart.Name = "dtpExStart";
            this.dtpExStart.Size = new System.Drawing.Size(180, 25);
            this.dtpExStart.TabIndex = 5;
            // 
            // lblExEnd
            // 
            this.lblExEnd.AutoSize = true;
            this.lblExEnd.Location = new System.Drawing.Point(210, 82);
            this.lblExEnd.Name = "lblExEnd";
            this.lblExEnd.TabIndex = 6;
            this.lblExEnd.Text = "Дата завершення";
            // 
            // dtpExEnd
            // 
            this.dtpExEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExEnd.Location = new System.Drawing.Point(210, 104);
            this.dtpExEnd.Name = "dtpExEnd";
            this.dtpExEnd.Size = new System.Drawing.Size(180, 25);
            this.dtpExEnd.TabIndex = 7;
            // 
            // lblExDescription
            // 
            this.lblExDescription.AutoSize = true;
            this.lblExDescription.Location = new System.Drawing.Point(15, 136);
            this.lblExDescription.Name = "lblExDescription";
            this.lblExDescription.TabIndex = 8;
            this.lblExDescription.Text = "Опис";
            // 
            // rtbExDescription
            // 
            this.rtbExDescription.Location = new System.Drawing.Point(15, 158);
            this.rtbExDescription.Name = "rtbExDescription";
            this.rtbExDescription.Size = new System.Drawing.Size(375, 150);
            this.rtbExDescription.TabIndex = 9;
            this.rtbExDescription.Text = "";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 325);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(87, 35);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(110, 325);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(87, 35);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Зберегти";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(205, 325);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(87, 35);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(300, 325);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 35);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpExhibitionArtworks
            // 
            this.grpExhibitionArtworks.Controls.Add(this.dgvExhibitionArtworks);
            this.grpExhibitionArtworks.Controls.Add(this.cmbExArtwork);
            this.grpExhibitionArtworks.Controls.Add(this.btnAddToExhibition);
            this.grpExhibitionArtworks.Controls.Add(this.btnRemoveFromExhibition);
            this.grpExhibitionArtworks.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.grpExhibitionArtworks.BackColor = System.Drawing.Color.White;
            this.grpExhibitionArtworks.Location = new System.Drawing.Point(15, 325);
            this.grpExhibitionArtworks.Name = "grpExhibitionArtworks";
            this.grpExhibitionArtworks.Size = new System.Drawing.Size(650, 340);
            this.grpExhibitionArtworks.TabIndex = 14;
            this.grpExhibitionArtworks.Text = "Твори на вибраній виставці";
            // 
            // dgvExhibitionArtworks
            // 
            this.dgvExhibitionArtworks.AllowUserToAddRows = false;
            this.dgvExhibitionArtworks.AllowUserToDeleteRows = false;
            this.dgvExhibitionArtworks.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvExhibitionArtworks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExhibitionArtworks.BackgroundColor = System.Drawing.Color.White;
            this.dgvExhibitionArtworks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExhibitionArtworks.Location = new System.Drawing.Point(15, 28);
            this.dgvExhibitionArtworks.MultiSelect = false;
            this.dgvExhibitionArtworks.Name = "dgvExhibitionArtworks";
            this.dgvExhibitionArtworks.ReadOnly = true;
            this.dgvExhibitionArtworks.RowHeadersVisible = false;
            this.dgvExhibitionArtworks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExhibitionArtworks.Size = new System.Drawing.Size(620, 250);
            this.dgvExhibitionArtworks.TabIndex = 15;
            // 
            // cmbExArtwork
            // 
            this.cmbExArtwork.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.cmbExArtwork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExArtwork.FormattingEnabled = true;
            this.cmbExArtwork.Location = new System.Drawing.Point(15, 295);
            this.cmbExArtwork.Name = "cmbExArtwork";
            this.cmbExArtwork.Size = new System.Drawing.Size(380, 25);
            this.cmbExArtwork.TabIndex = 16;
            // 
            // btnAddToExhibition
            // 
            this.btnAddToExhibition.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnAddToExhibition.Location = new System.Drawing.Point(405, 292);
            this.btnAddToExhibition.Name = "btnAddToExhibition";
            this.btnAddToExhibition.Size = new System.Drawing.Size(110, 32);
            this.btnAddToExhibition.TabIndex = 17;
            this.btnAddToExhibition.Text = "Додати твір";
            this.btnAddToExhibition.UseVisualStyleBackColor = true;
            this.btnAddToExhibition.Click += new System.EventHandler(this.btnAddToExhibition_Click);
            // 
            // btnRemoveFromExhibition
            // 
            this.btnRemoveFromExhibition.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnRemoveFromExhibition.Location = new System.Drawing.Point(525, 292);
            this.btnRemoveFromExhibition.Name = "btnRemoveFromExhibition";
            this.btnRemoveFromExhibition.Size = new System.Drawing.Size(110, 32);
            this.btnRemoveFromExhibition.TabIndex = 18;
            this.btnRemoveFromExhibition.Text = "Прибрати";
            this.btnRemoveFromExhibition.UseVisualStyleBackColor = true;
            this.btnRemoveFromExhibition.Click += new System.EventHandler(this.btnRemoveFromExhibition_Click);
            // 
            // ExhibitionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.dgvExhibitions);
            this.Controls.Add(this.grpExhibition);
            this.Controls.Add(this.grpExhibitionArtworks);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ExhibitionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Виставки";
            this.Load += new System.EventHandler(this.ExhibitionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExhibitions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExhibitionArtworks)).EndInit();
            this.grpExhibitionArtworks.ResumeLayout(false);
            this.grpExhibitionArtworks.PerformLayout();
            this.grpExhibition.ResumeLayout(false);
            this.grpExhibition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvExhibitions;
        private System.Windows.Forms.GroupBox grpExhibition;
        private System.Windows.Forms.Label lblExTitle;
        private System.Windows.Forms.TextBox txtExTitle;
        private System.Windows.Forms.Label lblExStart;
        private System.Windows.Forms.DateTimePicker dtpExStart;
        private System.Windows.Forms.Label lblExEnd;
        private System.Windows.Forms.DateTimePicker dtpExEnd;
        private System.Windows.Forms.Label lblExDescription;
        private System.Windows.Forms.RichTextBox rtbExDescription;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpExhibitionArtworks;
        private System.Windows.Forms.DataGridView dgvExhibitionArtworks;
        private System.Windows.Forms.ComboBox cmbExArtwork;
        private System.Windows.Forms.Button btnAddToExhibition;
        private System.Windows.Forms.Button btnRemoveFromExhibition;
    }
}
