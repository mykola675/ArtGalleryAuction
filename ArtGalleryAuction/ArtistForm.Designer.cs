namespace ArtGalleryAuction
{
    partial class ArtistForm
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
            this.dgvArtists = new System.Windows.Forms.DataGridView();
            this.grpArtist = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.lblBirthYear = new System.Windows.Forms.Label();
            this.nudBirthYear = new System.Windows.Forms.NumericUpDown();
            this.lblDeathYear = new System.Windows.Forms.Label();
            this.nudDeathYear = new System.Windows.Forms.NumericUpDown();
            this.lblBiography = new System.Windows.Forms.Label();
            this.rtbBiography = new System.Windows.Forms.RichTextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpArtist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArtists)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirthYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeathYear)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvArtists
            // 
            this.dgvArtists.AllowUserToAddRows = false;
            this.dgvArtists.AllowUserToDeleteRows = false;
            this.dgvArtists.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvArtists.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArtists.BackgroundColor = System.Drawing.Color.White;
            this.dgvArtists.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArtists.Location = new System.Drawing.Point(15, 15);
            this.dgvArtists.MultiSelect = false;
            this.dgvArtists.Name = "dgvArtists";
            this.dgvArtists.ReadOnly = true;
            this.dgvArtists.RowHeadersVisible = false;
            this.dgvArtists.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArtists.Size = new System.Drawing.Size(500, 530);
            this.dgvArtists.TabIndex = 0;
            this.dgvArtists.SelectionChanged += new System.EventHandler(this.dgvArtists_SelectionChanged);
            // 
            // grpArtist
            // 
            this.grpArtist.Controls.Add(this.lblName);
            this.grpArtist.Controls.Add(this.txtName);
            this.grpArtist.Controls.Add(this.lblCountry);
            this.grpArtist.Controls.Add(this.txtCountry);
            this.grpArtist.Controls.Add(this.lblBirthYear);
            this.grpArtist.Controls.Add(this.nudBirthYear);
            this.grpArtist.Controls.Add(this.lblDeathYear);
            this.grpArtist.Controls.Add(this.nudDeathYear);
            this.grpArtist.Controls.Add(this.lblBiography);
            this.grpArtist.Controls.Add(this.rtbBiography);
            this.grpArtist.Controls.Add(this.btnAdd);
            this.grpArtist.Controls.Add(this.btnUpdate);
            this.grpArtist.Controls.Add(this.btnDelete);
            this.grpArtist.Controls.Add(this.btnClear);
            this.grpArtist.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.grpArtist.BackColor = System.Drawing.Color.White;
            this.grpArtist.Location = new System.Drawing.Point(530, 15);
            this.grpArtist.Name = "grpArtist";
            this.grpArtist.Size = new System.Drawing.Size(355, 530);
            this.grpArtist.TabIndex = 1;
            this.grpArtist.Text = "Дані художника";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 28);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Ім'я та прізвище";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 50);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(325, 25);
            this.txtName.TabIndex = 3;
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Location = new System.Drawing.Point(15, 82);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.TabIndex = 4;
            this.lblCountry.Text = "Країна";
            // 
            // txtCountry
            // 
            this.txtCountry.Location = new System.Drawing.Point(15, 104);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(325, 25);
            this.txtCountry.TabIndex = 5;
            // 
            // lblBirthYear
            // 
            this.lblBirthYear.AutoSize = true;
            this.lblBirthYear.Location = new System.Drawing.Point(15, 136);
            this.lblBirthYear.Name = "lblBirthYear";
            this.lblBirthYear.TabIndex = 6;
            this.lblBirthYear.Text = "Рік народження";
            // 
            // nudBirthYear
            // 
            this.nudBirthYear.Location = new System.Drawing.Point(15, 158);
            this.nudBirthYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudBirthYear.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBirthYear.Name = "nudBirthYear";
            this.nudBirthYear.Size = new System.Drawing.Size(150, 25);
            this.nudBirthYear.TabIndex = 7;
            this.nudBirthYear.Value = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            // 
            // lblDeathYear
            // 
            this.lblDeathYear.AutoSize = true;
            this.lblDeathYear.Location = new System.Drawing.Point(180, 136);
            this.lblDeathYear.Name = "lblDeathYear";
            this.lblDeathYear.TabIndex = 8;
            this.lblDeathYear.Text = "Рік смерті (0 - живий)";
            // 
            // nudDeathYear
            // 
            this.nudDeathYear.Location = new System.Drawing.Point(180, 158);
            this.nudDeathYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudDeathYear.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudDeathYear.Name = "nudDeathYear";
            this.nudDeathYear.Size = new System.Drawing.Size(160, 25);
            this.nudDeathYear.TabIndex = 9;
            this.nudDeathYear.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBiography
            // 
            this.lblBiography.AutoSize = true;
            this.lblBiography.Location = new System.Drawing.Point(15, 190);
            this.lblBiography.Name = "lblBiography";
            this.lblBiography.TabIndex = 10;
            this.lblBiography.Text = "Коротка біографія";
            // 
            // rtbBiography
            // 
            this.rtbBiography.Location = new System.Drawing.Point(15, 212);
            this.rtbBiography.Name = "rtbBiography";
            this.rtbBiography.Size = new System.Drawing.Size(325, 240);
            this.rtbBiography.TabIndex = 11;
            this.rtbBiography.Text = "";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 470);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(78, 35);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(97, 470);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(78, 35);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Зберегти";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(179, 470);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(78, 35);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(261, 470);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(79, 35);
            this.btnClear.TabIndex = 15;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // ArtistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.dgvArtists);
            this.Controls.Add(this.grpArtist);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ArtistForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Художники";
            this.Load += new System.EventHandler(this.ArtistForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArtists)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirthYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDeathYear)).EndInit();
            this.grpArtist.ResumeLayout(false);
            this.grpArtist.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvArtists;
        private System.Windows.Forms.GroupBox grpArtist;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.Label lblBirthYear;
        private System.Windows.Forms.NumericUpDown nudBirthYear;
        private System.Windows.Forms.Label lblDeathYear;
        private System.Windows.Forms.NumericUpDown nudDeathYear;
        private System.Windows.Forms.Label lblBiography;
        private System.Windows.Forms.RichTextBox rtbBiography;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
    }
}
