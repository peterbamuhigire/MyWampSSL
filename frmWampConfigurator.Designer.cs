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
            groupBoxConfig = new GroupBox();
            textBoxWampPath = new TextBox();
            buttonBrowseWampPath = new Button();
            textBoxApacheVersion = new TextBox();
            labelWampPath = new Label();
            labelApacheVersion = new Label();
            groupBoxDomains = new GroupBox();
            dataGridViewDomains = new DataGridView();
            buttonAddDomain = new Button();
            buttonRemoveDomain = new Button();
            buttonGenerateSSL = new Button();
            progressBar = new ProgressBar();
            richTextBoxLog = new RichTextBox();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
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
            groupBoxDomains.Size = new Size(380, 200);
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
            // buttonAddDomain
            // 
            buttonAddDomain.Location = new Point(10, 165);
            buttonAddDomain.Name = "buttonAddDomain";
            buttonAddDomain.Size = new Size(120, 25);
            buttonAddDomain.TabIndex = 1;
            buttonAddDomain.Text = "Add Domain";
            // 
            // buttonRemoveDomain
            // 
            buttonRemoveDomain.Location = new Point(250, 165);
            buttonRemoveDomain.Name = "buttonRemoveDomain";
            buttonRemoveDomain.Size = new Size(120, 25);
            buttonRemoveDomain.TabIndex = 2;
            buttonRemoveDomain.Text = "Remove Selected";
            // 
            // buttonGenerateSSL
            // 
            buttonGenerateSSL.Location = new Point(12, 330);
            buttonGenerateSSL.Name = "buttonGenerateSSL";
            buttonGenerateSSL.Size = new Size(380, 35);
            buttonGenerateSSL.TabIndex = 2;
            buttonGenerateSSL.Text = "Generate SSL Configuration";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(12, 375);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(380, 23);
            progressBar.TabIndex = 3;
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.BackColor = Color.White;
            richTextBoxLog.Font = new Font("Consolas", 10F);
            richTextBoxLog.ForeColor = Color.Black;
            richTextBoxLog.Location = new Point(410, 12);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.ReadOnly = true;
            richTextBoxLog.Size = new Size(378, 386);
            richTextBoxLog.TabIndex = 4;
            richTextBoxLog.Text = "";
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
            // frmWampConfigurator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 410);
            Controls.Add(groupBoxConfig);
            Controls.Add(groupBoxDomains);
            Controls.Add(buttonGenerateSSL);
            Controls.Add(progressBar);
            Controls.Add(richTextBoxLog);
            MaximizeBox = false;
            Name = "frmWampConfigurator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WAMP SSL Configuration Automator";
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
