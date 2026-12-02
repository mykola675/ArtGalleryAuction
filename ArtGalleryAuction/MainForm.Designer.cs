namespace ArtGalleryAuction
{
    partial class MainForm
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
            this.grpSections = new System.Windows.Forms.GroupBox();
            this.btnArtworks = new System.Windows.Forms.Button();
            this.btnArtists = new System.Windows.Forms.Button();
            this.btnAuctions = new System.Windows.Forms.Button();
            this.btnParticipants = new System.Windows.Forms.Button();
            this.btnExhibitions = new System.Windows.Forms.Button();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblAppSubtitle = new System.Windows.Forms.Label();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuSections = new System.Windows.Forms.ToolStripMenuItem();
            this.miArtworks = new System.Windows.Forms.ToolStripMenuItem();
            this.miArtists = new System.Windows.Forms.ToolStripMenuItem();
            this.miAuctions = new System.Windows.Forms.ToolStripMenuItem();
            this.miParticipants = new System.Windows.Forms.ToolStripMenuItem();
            this.miExhibitions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.grpSections.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpSections
            // 
            this.grpSections.Controls.Add(this.btnArtworks);
            this.grpSections.Controls.Add(this.btnArtists);
            this.grpSections.Controls.Add(this.btnAuctions);
            this.grpSections.Controls.Add(this.btnParticipants);
            this.grpSections.Controls.Add(this.btnExhibitions);
            this.grpSections.BackColor = System.Drawing.Color.White;
            this.grpSections.Location = new System.Drawing.Point(20, 130);
            this.grpSections.Name = "grpSections";
            this.grpSections.Size = new System.Drawing.Size(420, 450);
            this.grpSections.TabIndex = 0;
            this.grpSections.Text = "Розділи програми";
            // 
            // btnArtworks
            // 
            this.btnArtworks.Location = new System.Drawing.Point(20, 35);
            this.btnArtworks.Name = "btnArtworks";
            this.btnArtworks.Size = new System.Drawing.Size(380, 55);
            this.btnArtworks.TabIndex = 1;
            this.btnArtworks.Text = "Каталог мистецьких творів";
            this.btnArtworks.UseVisualStyleBackColor = true;
            this.btnArtworks.Click += new System.EventHandler(this.btnArtworks_Click);
            // 
            // btnArtists
            // 
            this.btnArtists.Location = new System.Drawing.Point(20, 105);
            this.btnArtists.Name = "btnArtists";
            this.btnArtists.Size = new System.Drawing.Size(380, 55);
            this.btnArtists.TabIndex = 2;
            this.btnArtists.Text = "Художники";
            this.btnArtists.UseVisualStyleBackColor = true;
            this.btnArtists.Click += new System.EventHandler(this.btnArtists_Click);
            // 
            // btnAuctions
            // 
            this.btnAuctions.Location = new System.Drawing.Point(20, 175);
            this.btnAuctions.Name = "btnAuctions";
            this.btnAuctions.Size = new System.Drawing.Size(380, 55);
            this.btnAuctions.TabIndex = 3;
            this.btnAuctions.Text = "Аукціони та лоти";
            this.btnAuctions.UseVisualStyleBackColor = true;
            this.btnAuctions.Click += new System.EventHandler(this.btnAuctions_Click);
            // 
            // btnParticipants
            // 
            this.btnParticipants.Location = new System.Drawing.Point(20, 245);
            this.btnParticipants.Name = "btnParticipants";
            this.btnParticipants.Size = new System.Drawing.Size(380, 55);
            this.btnParticipants.TabIndex = 4;
            this.btnParticipants.Text = "Учасники та ставки";
            this.btnParticipants.UseVisualStyleBackColor = true;
            this.btnParticipants.Click += new System.EventHandler(this.btnParticipants_Click);
            // 
            // btnExhibitions
            // 
            this.btnExhibitions.Location = new System.Drawing.Point(20, 315);
            this.btnExhibitions.Name = "btnExhibitions";
            this.btnExhibitions.Size = new System.Drawing.Size(380, 55);
            this.btnExhibitions.TabIndex = 5;
            this.btnExhibitions.Text = "Виставки";
            this.btnExhibitions.UseVisualStyleBackColor = true;
            this.btnExhibitions.Click += new System.EventHandler(this.btnExhibitions_Click);
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblInfo);
            this.grpInfo.Controls.Add(this.lblStatsTitle);
            this.grpInfo.Controls.Add(this.lblStats);
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Location = new System.Drawing.Point(460, 130);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(420, 450);
            this.grpInfo.TabIndex = 6;
            this.grpInfo.Text = "Про систему";
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(20, 35);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(380, 170);
            this.lblInfo.TabIndex = 7;
            this.lblInfo.Text = "ArtGallery && Auction - інформаційна система для невеликої художньої галереї.\r\n\r\nПрограма дозволяє вести каталог мистецьких творів і художників, зберігати історію походження творів, проводити аукціони, приймати ставки учасників, визначати переможців, організовувати виставки та експортувати дані до Excel.";
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatsTitle.Location = new System.Drawing.Point(20, 220);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.TabIndex = 8;
            this.lblStatsTitle.Text = "Зараз у базі даних:";
            // 
            // lblStats
            // 
            this.lblStats.Location = new System.Drawing.Point(20, 250);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(380, 170);
            this.lblStats.TabIndex = 9;
            this.lblStats.Text = "-";
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblAppName);
            this.pnlHeader.Controls.Add(this.lblAppSubtitle);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(64)))), ((int)(((byte)(97)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 28);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(900, 80);
            this.pnlHeader.TabIndex = 10;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(20, 10);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.TabIndex = 11;
            this.lblAppName.Text = "ArtGallery && Auction";
            // 
            // lblAppSubtitle
            // 
            this.lblAppSubtitle.AutoSize = true;
            this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(238)))));
            this.lblAppSubtitle.Location = new System.Drawing.Point(24, 50);
            this.lblAppSubtitle.Name = "lblAppSubtitle";
            this.lblAppSubtitle.TabIndex = 12;
            this.lblAppSubtitle.Text = "Інформаційна система художньої галереї та аукціонів";
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSections,
            this.menuHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(900, 28);
            this.menuStrip.TabIndex = 13;
            // 
            // menuSections
            // 
            this.menuSections.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miArtworks,
            this.miArtists,
            this.miAuctions,
            this.miParticipants,
            this.miExhibitions,
            this.menuSeparator,
            this.miExit});
            this.menuSections.Name = "menuSections";
            this.menuSections.Size = new System.Drawing.Size(90, 24);
            this.menuSections.Text = "Розділи";
            // 
            // miArtworks
            // 
            this.miArtworks.Name = "miArtworks";
            this.miArtworks.Size = new System.Drawing.Size(260, 26);
            this.miArtworks.Text = "Каталог мистецьких творів";
            this.miArtworks.Click += new System.EventHandler(this.miArtworks_Click);
            // 
            // miArtists
            // 
            this.miArtists.Name = "miArtists";
            this.miArtists.Size = new System.Drawing.Size(260, 26);
            this.miArtists.Text = "Художники";
            this.miArtists.Click += new System.EventHandler(this.miArtists_Click);
            // 
            // miAuctions
            // 
            this.miAuctions.Name = "miAuctions";
            this.miAuctions.Size = new System.Drawing.Size(260, 26);
            this.miAuctions.Text = "Аукціони та лоти";
            this.miAuctions.Click += new System.EventHandler(this.miAuctions_Click);
            // 
            // miParticipants
            // 
            this.miParticipants.Name = "miParticipants";
            this.miParticipants.Size = new System.Drawing.Size(260, 26);
            this.miParticipants.Text = "Учасники та ставки";
            this.miParticipants.Click += new System.EventHandler(this.miParticipants_Click);
            // 
            // miExhibitions
            // 
            this.miExhibitions.Name = "miExhibitions";
            this.miExhibitions.Size = new System.Drawing.Size(260, 26);
            this.miExhibitions.Text = "Виставки";
            this.miExhibitions.Click += new System.EventHandler(this.miExhibitions_Click);
            // 
            // menuSeparator
            // 
            this.menuSeparator.Name = "menuSeparator";
            this.menuSeparator.Size = new System.Drawing.Size(260, 6);
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(260, 26);
            this.miExit.Text = "Вихід";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(90, 24);
            this.menuHelp.Text = "Довідка";
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            this.miAbout.Size = new System.Drawing.Size(260, 26);
            this.miAbout.Text = "Про програму";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.grpSections);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ArtGallery & Auction";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpSections.ResumeLayout(false);
            this.grpSections.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSections;
        private System.Windows.Forms.Button btnArtworks;
        private System.Windows.Forms.Button btnArtists;
        private System.Windows.Forms.Button btnAuctions;
        private System.Windows.Forms.Button btnParticipants;
        private System.Windows.Forms.Button btnExhibitions;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuSections;
        private System.Windows.Forms.ToolStripMenuItem miArtworks;
        private System.Windows.Forms.ToolStripMenuItem miArtists;
        private System.Windows.Forms.ToolStripMenuItem miAuctions;
        private System.Windows.Forms.ToolStripMenuItem miParticipants;
        private System.Windows.Forms.ToolStripMenuItem miExhibitions;
        private System.Windows.Forms.ToolStripSeparator menuSeparator;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
    }
}
