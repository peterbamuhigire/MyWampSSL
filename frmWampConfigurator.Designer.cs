namespace MyWampSSL
{
    partial class frmWampConfigurator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Add missing field declarations for controls
        private System.Windows.Forms.GroupBox groupBoxConfig;
        private System.Windows.Forms.TextBox textBoxWampPath;
        private System.Windows.Forms.TextBox textBoxApacheVersion;
        private System.Windows.Forms.Label labelWampPath;
        private System.Windows.Forms.Label labelApacheVersion;
        private System.Windows.Forms.GroupBox groupBoxDomains;
        private System.Windows.Forms.DataGridView dataGridViewDomains;
        private System.Windows.Forms.Button buttonAddDomain;
        private System.Windows.Forms.Button buttonRemoveDomain;
        private System.Windows.Forms.Button buttonGenerateSSL;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.Button buttonBrowseWampPath;
        private LanguageSwitcher languageSwitcher;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWampConfigurator));
            groupBoxConfig = new GroupBox();
            textBoxWampPath = new TextBox();
            buttonBrowseWampPath = new Button();
            textBoxApacheVersion = new TextBox();
            labelWampPath = new Label();
            labelApacheVersion = new Label();
            groupBoxDomains = new GroupBox();
            dataGridViewDomains = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            buttonAddDomain = new Button();
            buttonRemoveDomain = new Button();
            buttonGenerateSSL = new Button();
            progressBar = new ProgressBar();
            richTextBoxLog = new RichTextBox();
            languageSwitcher = new LanguageSwitcher();
            groupBoxConfig.SuspendLayout();
            groupBoxDomains.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDomains).BeginInit();
            SuspendLayout();
            // 
            // groupBoxConfig
            // 
            groupBoxConfig.Controls.Add(textBoxWampPath);
            groupBoxConfig.Controls.Add(buttonBrowseWampPath);
            groupBoxConfig.Controls.Add(textBoxApacheVersion);
            groupBoxConfig.Controls.Add(labelWampPath);
            groupBoxConfig.Controls.Add(labelApacheVersion);
            groupBoxConfig.Location = new Point(12, 12);
            groupBoxConfig.Name = "groupBoxConfig";
            groupBoxConfig.Size = new Size(380, 100);
            groupBoxConfig.TabIndex = 0;
            groupBoxConfig.TabStop = false;
            groupBoxConfig.Text = "Configuration";
            // 
            // textBoxWampPath
            // 
            textBoxWampPath.Location = new Point(140, 25);
            textBoxWampPath.Name = "textBoxWampPath";
            textBoxWampPath.Size = new Size(190, 23);
            textBoxWampPath.TabIndex = 0;
            // 
            // buttonBrowseWampPath
            // 
            buttonBrowseWampPath.Location = new Point(335, 25);
            buttonBrowseWampPath.Name = "buttonBrowseWampPath";
            buttonBrowseWampPath.Size = new Size(25, 23);
            buttonBrowseWampPath.TabIndex = 1;
            buttonBrowseWampPath.Text = "...";
            // 
            // textBoxApacheVersion
            // 
            textBoxApacheVersion.Location = new Point(140, 60);
            textBoxApacheVersion.Name = "textBoxApacheVersion";
            textBoxApacheVersion.Size = new Size(220, 23);
            textBoxApacheVersion.TabIndex = 2;
            // 
            // labelWampPath
            // 
            labelWampPath.Location = new Point(10, 25);
            labelWampPath.Name = "labelWampPath";
            labelWampPath.Size = new Size(120, 23);
            labelWampPath.TabIndex = 3;
            labelWampPath.Text = "WAMP Path:";
            // 
            // labelApacheVersion
            // 
            labelApacheVersion.Location = new Point(10, 60);
            labelApacheVersion.Name = "labelApacheVersion";
            labelApacheVersion.Size = new Size(120, 23);
            labelApacheVersion.TabIndex = 4;
            labelApacheVersion.Text = "Apache Version:";
            // 
            // groupBoxDomains
            // 
            groupBoxDomains.Controls.Add(dataGridViewDomains);
            groupBoxDomains.Controls.Add(buttonAddDomain);
            groupBoxDomains.Controls.Add(buttonRemoveDomain);
            groupBoxDomains.Location = new Point(12, 120);
            groupBoxDomains.Name = "groupBoxDomains";
            groupBoxDomains.Size = new Size(380, 206);
            groupBoxDomains.TabIndex = 1;
            groupBoxDomains.TabStop = false;
            groupBoxDomains.Text = "Domains";
            // 
            // dataGridViewDomains
            // 
            dataGridViewDomains.AllowUserToAddRows = false;
            dataGridViewDomains.AllowUserToDeleteRows = false;
            dataGridViewDomains.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2 });
            dataGridViewDomains.Location = new Point(10, 25);
            dataGridViewDomains.MultiSelect = false;
            dataGridViewDomains.Name = "dataGridViewDomains";
            dataGridViewDomains.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDomains.Size = new Size(360, 130);
            dataGridViewDomains.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Domain Name";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Document Root";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // buttonAddDomain
            // 
            buttonAddDomain.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonAddDomain.Image = Properties.Resources._3499796_domain_free_gift_included_present_privacy_whois_107638;
            buttonAddDomain.Location = new Point(10, 161);
            buttonAddDomain.Name = "buttonAddDomain";
            buttonAddDomain.Size = new Size(120, 39);
            buttonAddDomain.TabIndex = 1;
            buttonAddDomain.Text = "Add Domain";
            buttonAddDomain.TextImageRelation = TextImageRelation.ImageBeforeText;
            // 
            // buttonRemoveDomain
            // 
            buttonRemoveDomain.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonRemoveDomain.Image = Properties.Resources.remove_delete_exit_close_1545;
            buttonRemoveDomain.Location = new Point(250, 161);
            buttonRemoveDomain.Name = "buttonRemoveDomain";
            buttonRemoveDomain.Size = new Size(120, 39);
            buttonRemoveDomain.TabIndex = 2;
            buttonRemoveDomain.Text = "Remove Selected";
            buttonRemoveDomain.TextImageRelation = TextImageRelation.ImageBeforeText;
            // 
            // buttonGenerateSSL
            // 
            buttonGenerateSSL.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGenerateSSL.Image = Properties.Resources._3499791_certificate_https_ssl_107639;
            buttonGenerateSSL.Location = new Point(12, 332);
            buttonGenerateSSL.Name = "buttonGenerateSSL";
            buttonGenerateSSL.Size = new Size(380, 65);
            buttonGenerateSSL.TabIndex = 2;
            buttonGenerateSSL.Text = "Generate SSL Configuration";
            buttonGenerateSSL.TextImageRelation = TextImageRelation.ImageBeforeText;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 401);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(380, 44);
            progressBar.TabIndex = 3;
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.BackColor = Color.White;
            richTextBoxLog.Font = new Font("Consolas", 10F);
            richTextBoxLog.ForeColor = Color.Black;
            richTextBoxLog.Location = new Point(410, 47);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.ReadOnly = true;
            richTextBoxLog.Size = new Size(378, 398);
            richTextBoxLog.TabIndex = 4;
            richTextBoxLog.Text = "";
            //
            // languageSwitcher
            //
            languageSwitcher.Location = new Point(680, 13);
            languageSwitcher.Name = "languageSwitcher";
            languageSwitcher.Size = new Size(108, 28);
            languageSwitcher.TabIndex = 5;
            //
            // frmWampConfigurator
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 457);
            Controls.Add(groupBoxConfig);
            Controls.Add(groupBoxDomains);
            Controls.Add(buttonGenerateSSL);
            Controls.Add(progressBar);
            Controls.Add(richTextBoxLog);
            Controls.Add(languageSwitcher);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmWampConfigurator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WAMP SSL Automator";
            groupBoxConfig.ResumeLayout(false);
            groupBoxConfig.PerformLayout();
            groupBoxDomains.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDomains).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    }
}
