namespace Scottish_Glen_Asset_Tracking
{
    partial class SoftwareAssetsView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSoftwareTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalSoftwareTitle = new System.Windows.Forms.Label();
            this.lblTotalSoftwareCount = new System.Windows.Forms.Label();
            this.pnlTotalSoftware = new System.Windows.Forms.Panel();
            this.pnlTotalLinks = new System.Windows.Forms.Panel();
            this.lblTotalLinksTitle = new System.Windows.Forms.Label();
            this.lblTotalLinksCount = new System.Windows.Forms.Label();
            this.grpSoftwareDetails = new System.Windows.Forms.GroupBox();
            this.lblSoftwareHelp = new System.Windows.Forms.Label();
            this.lblOSName = new System.Windows.Forms.Label();
            this.txtOSName = new System.Windows.Forms.TextBox();
            this.btnRefreshSoftware = new System.Windows.Forms.Button();
            this.lblOSVersion = new System.Windows.Forms.Label();
            this.txtOSVersion = new System.Windows.Forms.TextBox();
            this.lblOSManufacturer = new System.Windows.Forms.Label();
            this.txtOSManufacturer = new System.Windows.Forms.TextBox();
            this.btnAddSoftware = new System.Windows.Forms.Button();
            this.btnUpdateSoftware = new System.Windows.Forms.Button();
            this.btnDeleteSoftware = new System.Windows.Forms.Button();
            this.btnClearSoftware = new System.Windows.Forms.Button();
            this.grpInstalledOn = new System.Windows.Forms.GroupBox();
            this.lblInstalledOnHelp = new System.Windows.Forms.Label();
            this.lblHardwareAsset = new System.Windows.Forms.Label();
            this.cmbHardwareAsset = new System.Windows.Forms.ComboBox();
            this.btnLinkSoftware = new System.Windows.Forms.Button();
            this.dvgInstalledOn = new System.Windows.Forms.DataGridView();
            this.dvgSoftware = new System.Windows.Forms.DataGridView();
            this.pnlTotalSoftware.SuspendLayout();
            this.pnlTotalLinks.SuspendLayout();
            this.grpSoftwareDetails.SuspendLayout();
            this.grpInstalledOn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgInstalledOn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgSoftware)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSoftwareTitle
            // 
            this.lblSoftwareTitle.AutoSize = true;
            this.lblSoftwareTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftwareTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(59)))), ((int)(((byte)(83)))));
            this.lblSoftwareTitle.Location = new System.Drawing.Point(25, 17);
            this.lblSoftwareTitle.Name = "lblSoftwareTitle";
            this.lblSoftwareTitle.Size = new System.Drawing.Size(242, 41);
            this.lblSoftwareTitle.TabIndex = 0;
            this.lblSoftwareTitle.Text = "Software Assets";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(25, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(464, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Track the Operating Systems used on the company network";
            // 
            // lblTotalSoftwareTitle
            // 
            this.lblTotalSoftwareTitle.AutoSize = true;
            this.lblTotalSoftwareTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTotalSoftwareTitle.Location = new System.Drawing.Point(3, 24);
            this.lblTotalSoftwareTitle.Name = "lblTotalSoftwareTitle";
            this.lblTotalSoftwareTitle.Size = new System.Drawing.Size(117, 23);
            this.lblTotalSoftwareTitle.TabIndex = 3;
            this.lblTotalSoftwareTitle.Text = "Total Software";
            // 
            // lblTotalSoftwareCount
            // 
            this.lblTotalSoftwareCount.AutoSize = true;
            this.lblTotalSoftwareCount.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSoftwareCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.lblTotalSoftwareCount.Location = new System.Drawing.Point(3, 47);
            this.lblTotalSoftwareCount.Name = "lblTotalSoftwareCount";
            this.lblTotalSoftwareCount.Size = new System.Drawing.Size(43, 50);
            this.lblTotalSoftwareCount.TabIndex = 4;
            this.lblTotalSoftwareCount.Text = "0";
            // 
            // pnlTotalSoftware
            // 
            this.pnlTotalSoftware.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalSoftware.Controls.Add(this.lblTotalSoftwareTitle);
            this.pnlTotalSoftware.Controls.Add(this.lblTotalSoftwareCount);
            this.pnlTotalSoftware.Location = new System.Drawing.Point(35, 103);
            this.pnlTotalSoftware.Name = "pnlTotalSoftware";
            this.pnlTotalSoftware.Size = new System.Drawing.Size(250, 100);
            this.pnlTotalSoftware.TabIndex = 5;
            // 
            // pnlTotalLinks
            // 
            this.pnlTotalLinks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalLinks.Controls.Add(this.lblTotalLinksCount);
            this.pnlTotalLinks.Controls.Add(this.lblTotalLinksTitle);
            this.pnlTotalLinks.Location = new System.Drawing.Point(336, 103);
            this.pnlTotalLinks.Name = "pnlTotalLinks";
            this.pnlTotalLinks.Size = new System.Drawing.Size(200, 100);
            this.pnlTotalLinks.TabIndex = 6;
            // 
            // lblTotalLinksTitle
            // 
            this.lblTotalLinksTitle.AutoSize = true;
            this.lblTotalLinksTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTotalLinksTitle.Location = new System.Drawing.Point(3, 24);
            this.lblTotalLinksTitle.Name = "lblTotalLinksTitle";
            this.lblTotalLinksTitle.Size = new System.Drawing.Size(125, 23);
            this.lblTotalLinksTitle.TabIndex = 7;
            this.lblTotalLinksTitle.Text = "Hardware Links";
            // 
            // lblTotalLinksCount
            // 
            this.lblTotalLinksCount.AutoSize = true;
            this.lblTotalLinksCount.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalLinksCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.lblTotalLinksCount.Location = new System.Drawing.Point(3, 47);
            this.lblTotalLinksCount.Name = "lblTotalLinksCount";
            this.lblTotalLinksCount.Size = new System.Drawing.Size(43, 50);
            this.lblTotalLinksCount.TabIndex = 8;
            this.lblTotalLinksCount.Text = "0";
            // 
            // grpSoftwareDetails
            // 
            this.grpSoftwareDetails.Controls.Add(this.btnClearSoftware);
            this.grpSoftwareDetails.Controls.Add(this.btnDeleteSoftware);
            this.grpSoftwareDetails.Controls.Add(this.btnUpdateSoftware);
            this.grpSoftwareDetails.Controls.Add(this.btnAddSoftware);
            this.grpSoftwareDetails.Controls.Add(this.txtOSManufacturer);
            this.grpSoftwareDetails.Controls.Add(this.lblOSManufacturer);
            this.grpSoftwareDetails.Controls.Add(this.txtOSVersion);
            this.grpSoftwareDetails.Controls.Add(this.lblOSVersion);
            this.grpSoftwareDetails.Controls.Add(this.btnRefreshSoftware);
            this.grpSoftwareDetails.Controls.Add(this.txtOSName);
            this.grpSoftwareDetails.Controls.Add(this.lblOSName);
            this.grpSoftwareDetails.Controls.Add(this.lblSoftwareHelp);
            this.grpSoftwareDetails.Location = new System.Drawing.Point(35, 228);
            this.grpSoftwareDetails.Name = "grpSoftwareDetails";
            this.grpSoftwareDetails.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpSoftwareDetails.Size = new System.Drawing.Size(551, 309);
            this.grpSoftwareDetails.TabIndex = 7;
            this.grpSoftwareDetails.TabStop = false;
            this.grpSoftwareDetails.Text = "Software Details";
            // 
            // lblSoftwareHelp
            // 
            this.lblSoftwareHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoftwareHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblSoftwareHelp.Location = new System.Drawing.Point(9, 30);
            this.lblSoftwareHelp.Name = "lblSoftwareHelp";
            this.lblSoftwareHelp.Size = new System.Drawing.Size(530, 46);
            this.lblSoftwareHelp.TabIndex = 8;
            this.lblSoftwareHelp.Text = "Details are detected automatically from this computer. Check them, correct them i" +
    "f needed, and click Add Software to save.";
            // 
            // lblOSName
            // 
            this.lblOSName.AutoSize = true;
            this.lblOSName.Location = new System.Drawing.Point(9, 82);
            this.lblOSName.Name = "lblOSName";
            this.lblOSName.Size = new System.Drawing.Size(197, 23);
            this.lblOSName.TabIndex = 9;
            this.lblOSName.Text = "Operating System Name";
            // 
            // txtOSName
            // 
            this.txtOSName.Location = new System.Drawing.Point(13, 108);
            this.txtOSName.MaxLength = 150;
            this.txtOSName.Name = "txtOSName";
            this.txtOSName.Size = new System.Drawing.Size(390, 30);
            this.txtOSName.TabIndex = 10;
            // 
            // btnRefreshSoftware
            // 
            this.btnRefreshSoftware.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnRefreshSoftware.FlatAppearance.BorderSize = 0;
            this.btnRefreshSoftware.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshSoftware.ForeColor = System.Drawing.Color.White;
            this.btnRefreshSoftware.Location = new System.Drawing.Point(422, 103);
            this.btnRefreshSoftware.Name = "btnRefreshSoftware";
            this.btnRefreshSoftware.Size = new System.Drawing.Size(104, 40);
            this.btnRefreshSoftware.TabIndex = 11;
            this.btnRefreshSoftware.Text = "Refresh";
            this.btnRefreshSoftware.UseVisualStyleBackColor = false;
            this.btnRefreshSoftware.Click += new System.EventHandler(this.btnRefreshSoftware_Click);
            // 
            // lblOSVersion
            // 
            this.lblOSVersion.AutoSize = true;
            this.lblOSVersion.Location = new System.Drawing.Point(9, 152);
            this.lblOSVersion.Name = "lblOSVersion";
            this.lblOSVersion.Size = new System.Drawing.Size(66, 23);
            this.lblOSVersion.TabIndex = 12;
            this.lblOSVersion.Text = "Version";
            // 
            // txtOSVersion
            // 
            this.txtOSVersion.Location = new System.Drawing.Point(13, 178);
            this.txtOSVersion.MaxLength = 100;
            this.txtOSVersion.Name = "txtOSVersion";
            this.txtOSVersion.Size = new System.Drawing.Size(180, 30);
            this.txtOSVersion.TabIndex = 13;
            // 
            // lblOSManufacturer
            // 
            this.lblOSManufacturer.AutoSize = true;
            this.lblOSManufacturer.Location = new System.Drawing.Point(209, 152);
            this.lblOSManufacturer.Name = "lblOSManufacturer";
            this.lblOSManufacturer.Size = new System.Drawing.Size(113, 23);
            this.lblOSManufacturer.TabIndex = 14;
            this.lblOSManufacturer.Text = "Manufacturer";
            // 
            // txtOSManufacturer
            // 
            this.txtOSManufacturer.Location = new System.Drawing.Point(213, 178);
            this.txtOSManufacturer.MaxLength = 150;
            this.txtOSManufacturer.Name = "txtOSManufacturer";
            this.txtOSManufacturer.Size = new System.Drawing.Size(313, 30);
            this.txtOSManufacturer.TabIndex = 15;
            // 
            // btnAddSoftware
            // 
            this.btnAddSoftware.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnAddSoftware.FlatAppearance.BorderSize = 0;
            this.btnAddSoftware.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSoftware.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSoftware.ForeColor = System.Drawing.Color.White;
            this.btnAddSoftware.Location = new System.Drawing.Point(13, 240);
            this.btnAddSoftware.Name = "btnAddSoftware";
            this.btnAddSoftware.Size = new System.Drawing.Size(130, 40);
            this.btnAddSoftware.TabIndex = 16;
            this.btnAddSoftware.Text = "Add Software";
            this.btnAddSoftware.UseVisualStyleBackColor = false;
            this.btnAddSoftware.Click += new System.EventHandler(this.btnAddSoftware_Click);
            // 
            // btnUpdateSoftware
            // 
            this.btnUpdateSoftware.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSoftware.Location = new System.Drawing.Point(155, 240);
            this.btnUpdateSoftware.Name = "btnUpdateSoftware";
            this.btnUpdateSoftware.Size = new System.Drawing.Size(115, 40);
            this.btnUpdateSoftware.TabIndex = 17;
            this.btnUpdateSoftware.Text = "Update";
            this.btnUpdateSoftware.UseVisualStyleBackColor = true;
            this.btnUpdateSoftware.Click += new System.EventHandler(this.btnUpdateSoftware_Click);
            // 
            // btnDeleteSoftware
            // 
            this.btnDeleteSoftware.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSoftware.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(58)))), ((int)(((byte)(46)))));
            this.btnDeleteSoftware.Location = new System.Drawing.Point(282, 240);
            this.btnDeleteSoftware.Name = "btnDeleteSoftware";
            this.btnDeleteSoftware.Size = new System.Drawing.Size(115, 40);
            this.btnDeleteSoftware.TabIndex = 18;
            this.btnDeleteSoftware.Text = "Delete";
            this.btnDeleteSoftware.UseVisualStyleBackColor = true;
            this.btnDeleteSoftware.Click += new System.EventHandler(this.btnDeleteSoftware_Click);
            // 
            // btnClearSoftware
            // 
            this.btnClearSoftware.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSoftware.Location = new System.Drawing.Point(409, 240);
            this.btnClearSoftware.Name = "btnClearSoftware";
            this.btnClearSoftware.Size = new System.Drawing.Size(117, 40);
            this.btnClearSoftware.TabIndex = 19;
            this.btnClearSoftware.Text = "Clear";
            this.btnClearSoftware.UseVisualStyleBackColor = true;
            this.btnClearSoftware.Click += new System.EventHandler(this.btnClearSoftware_Click);
            // 
            // grpInstalledOn
            // 
            this.grpInstalledOn.Controls.Add(this.dvgInstalledOn);
            this.grpInstalledOn.Controls.Add(this.btnLinkSoftware);
            this.grpInstalledOn.Controls.Add(this.cmbHardwareAsset);
            this.grpInstalledOn.Controls.Add(this.lblHardwareAsset);
            this.grpInstalledOn.Controls.Add(this.lblInstalledOnHelp);
            this.grpInstalledOn.Location = new System.Drawing.Point(614, 91);
            this.grpInstalledOn.Name = "grpInstalledOn";
            this.grpInstalledOn.Size = new System.Drawing.Size(552, 446);
            this.grpInstalledOn.TabIndex = 8;
            this.grpInstalledOn.TabStop = false;
            this.grpInstalledOn.Text = "Installed On";
            // 
            // lblInstalledOnHelp
            // 
            this.lblInstalledOnHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstalledOnHelp.ForeColor = System.Drawing.Color.DimGray;
            this.lblInstalledOnHelp.Location = new System.Drawing.Point(9, 30);
            this.lblInstalledOnHelp.Name = "lblInstalledOnHelp";
            this.lblInstalledOnHelp.Size = new System.Drawing.Size(458, 46);
            this.lblInstalledOnHelp.TabIndex = 0;
            this.lblInstalledOnHelp.Text = "Hardware assets running the selected software. Choose a hardware asset and click " +
    "Link.";
            // 
            // lblHardwareAsset
            // 
            this.lblHardwareAsset.AutoSize = true;
            this.lblHardwareAsset.Location = new System.Drawing.Point(9, 82);
            this.lblHardwareAsset.Name = "lblHardwareAsset";
            this.lblHardwareAsset.Size = new System.Drawing.Size(128, 23);
            this.lblHardwareAsset.TabIndex = 1;
            this.lblHardwareAsset.Text = "Hardware Asset";
            // 
            // cmbHardwareAsset
            // 
            this.cmbHardwareAsset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHardwareAsset.FormattingEnabled = true;
            this.cmbHardwareAsset.Location = new System.Drawing.Point(13, 108);
            this.cmbHardwareAsset.Name = "cmbHardwareAsset";
            this.cmbHardwareAsset.Size = new System.Drawing.Size(388, 31);
            this.cmbHardwareAsset.TabIndex = 2;
            // 
            // btnLinkSoftware
            // 
            this.btnLinkSoftware.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(184)))));
            this.btnLinkSoftware.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnLinkSoftware.FlatAppearance.BorderSize = 0;
            this.btnLinkSoftware.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLinkSoftware.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLinkSoftware.ForeColor = System.Drawing.Color.White;
            this.btnLinkSoftware.Location = new System.Drawing.Point(436, 103);
            this.btnLinkSoftware.Name = "btnLinkSoftware";
            this.btnLinkSoftware.Size = new System.Drawing.Size(104, 40);
            this.btnLinkSoftware.TabIndex = 3;
            this.btnLinkSoftware.Text = "Link";
            this.btnLinkSoftware.UseVisualStyleBackColor = false;
            this.btnLinkSoftware.Click += new System.EventHandler(this.btnLinkSoftware_Click);
            // 
            // dvgInstalledOn
            // 
            this.dvgInstalledOn.AllowUserToAddRows = false;
            this.dvgInstalledOn.AllowUserToDeleteRows = false;
            this.dvgInstalledOn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgInstalledOn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgInstalledOn.BackgroundColor = System.Drawing.Color.White;
            this.dvgInstalledOn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgInstalledOn.Location = new System.Drawing.Point(13, 158);
            this.dvgInstalledOn.MultiSelect = false;
            this.dvgInstalledOn.Name = "dvgInstalledOn";
            this.dvgInstalledOn.ReadOnly = true;
            this.dvgInstalledOn.RowHeadersVisible = false;
            this.dvgInstalledOn.RowHeadersWidth = 51;
            this.dvgInstalledOn.RowTemplate.Height = 24;
            this.dvgInstalledOn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgInstalledOn.Size = new System.Drawing.Size(527, 274);
            this.dvgInstalledOn.TabIndex = 4;
            // 
            // dvgSoftware
            // 
            this.dvgSoftware.AllowUserToAddRows = false;
            this.dvgSoftware.AllowUserToDeleteRows = false;
            this.dvgSoftware.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgSoftware.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgSoftware.BackgroundColor = System.Drawing.Color.White;
            this.dvgSoftware.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgSoftware.Location = new System.Drawing.Point(35, 552);
            this.dvgSoftware.MultiSelect = false;
            this.dvgSoftware.Name = "dvgSoftware";
            this.dvgSoftware.ReadOnly = true;
            this.dvgSoftware.RowHeadersVisible = false;
            this.dvgSoftware.RowHeadersWidth = 51;
            this.dvgSoftware.RowTemplate.Height = 24;
            this.dvgSoftware.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgSoftware.Size = new System.Drawing.Size(1131, 150);
            this.dvgSoftware.TabIndex = 9;
            this.dvgSoftware.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgSoftware_CellClick);
            // 
            // SoftwareAssetsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.dvgSoftware);
            this.Controls.Add(this.grpInstalledOn);
            this.Controls.Add(this.grpSoftwareDetails);
            this.Controls.Add(this.pnlTotalLinks);
            this.Controls.Add(this.pnlTotalSoftware);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblSoftwareTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SoftwareAssetsView";
            this.Size = new System.Drawing.Size(1181, 720);
            this.pnlTotalSoftware.ResumeLayout(false);
            this.pnlTotalSoftware.PerformLayout();
            this.pnlTotalLinks.ResumeLayout(false);
            this.pnlTotalLinks.PerformLayout();
            this.grpSoftwareDetails.ResumeLayout(false);
            this.grpSoftwareDetails.PerformLayout();
            this.grpInstalledOn.ResumeLayout(false);
            this.grpInstalledOn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgInstalledOn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dvgSoftware)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSoftwareTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalSoftwareTitle;
        private System.Windows.Forms.Label lblTotalSoftwareCount;
        private System.Windows.Forms.Panel pnlTotalSoftware;
        private System.Windows.Forms.Panel pnlTotalLinks;
        private System.Windows.Forms.Label lblTotalLinksCount;
        private System.Windows.Forms.Label lblTotalLinksTitle;
        private System.Windows.Forms.GroupBox grpSoftwareDetails;
        private System.Windows.Forms.Label lblOSName;
        private System.Windows.Forms.Label lblSoftwareHelp;
        private System.Windows.Forms.Button btnRefreshSoftware;
        private System.Windows.Forms.TextBox txtOSName;
        private System.Windows.Forms.Button btnClearSoftware;
        private System.Windows.Forms.Button btnDeleteSoftware;
        private System.Windows.Forms.Button btnUpdateSoftware;
        private System.Windows.Forms.Button btnAddSoftware;
        private System.Windows.Forms.TextBox txtOSManufacturer;
        private System.Windows.Forms.Label lblOSManufacturer;
        private System.Windows.Forms.TextBox txtOSVersion;
        private System.Windows.Forms.Label lblOSVersion;
        private System.Windows.Forms.GroupBox grpInstalledOn;
        private System.Windows.Forms.DataGridView dvgInstalledOn;
        private System.Windows.Forms.Button btnLinkSoftware;
        private System.Windows.Forms.ComboBox cmbHardwareAsset;
        private System.Windows.Forms.Label lblHardwareAsset;
        private System.Windows.Forms.Label lblInstalledOnHelp;
        private System.Windows.Forms.DataGridView dvgSoftware;
    }
}
