using System;
using System.IO;
using System.Windows.Forms;

namespace MyWampSSL
{
    public partial class DomainDialog : Form
    {
        public string DomainName => textBoxDomain.Text.Trim();
        public string DocumentRoot => textBoxRoot.Text.Trim();

        public DomainDialog()
        {
            InitializeComponent();
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            this.Text = Loc.T("dlg.addDomain.title");
            this.labelDomain.Text = Loc.T("dlg.domainName");
            this.labelRoot.Text = Loc.T("dlg.docRoot");
            this.buttonOK.Text = Loc.T("btn.ok");
            this.buttonCancel.Text = Loc.T("btn.cancel");
        }

        private void InitializeComponent()
        {
            this.textBoxDomain = new TextBox();
            this.textBoxRoot = new TextBox();
            this.labelDomain = new Label();
            this.labelRoot = new Label();
            this.buttonOK = new Button();
            this.buttonCancel = new Button();
            this.buttonBrowseRoot = new Button();

            this.SuspendLayout();

            // labelDomain
            this.labelDomain.Text = "Domain Name:";
            this.labelDomain.Location = new System.Drawing.Point(12, 15);
            this.labelDomain.Size = new System.Drawing.Size(100, 23);

            // textBoxDomain
            this.textBoxDomain.Location = new System.Drawing.Point(120, 15);
            this.textBoxDomain.Size = new System.Drawing.Size(200, 23);

            // labelRoot
            this.labelRoot.Text = "Document Root:";
            this.labelRoot.Location = new System.Drawing.Point(12, 50);
            this.labelRoot.Size = new System.Drawing.Size(100, 23);

            // textBoxRoot
            this.textBoxRoot.Location = new System.Drawing.Point(120, 50);
            this.textBoxRoot.Size = new System.Drawing.Size(170, 23);

            // buttonBrowseRoot
            this.buttonBrowseRoot.Text = "...";
            this.buttonBrowseRoot.Location = new System.Drawing.Point(295, 50);
            this.buttonBrowseRoot.Size = new System.Drawing.Size(25, 23);
            this.buttonBrowseRoot.Click += (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog())
                {
                    if (fbd.ShowDialog() == DialogResult.OK)
                        textBoxRoot.Text = fbd.SelectedPath;
                }
            };

            // buttonOK
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(120, 90);
            this.buttonOK.DialogResult = DialogResult.OK;
            this.buttonOK.Click += buttonOK_Click;

            // buttonCancel
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.Location = new System.Drawing.Point(220, 90);
            this.buttonCancel.DialogResult = DialogResult.Cancel;

            // DomainDialog
            this.ClientSize = new System.Drawing.Size(340, 130);
            this.Controls.Add(this.labelDomain);
            this.Controls.Add(this.textBoxDomain);
            this.Controls.Add(this.labelRoot);
            this.Controls.Add(this.textBoxRoot);
            this.Controls.Add(this.buttonBrowseRoot);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonCancel);
            this.AcceptButton = this.buttonOK;
            this.CancelButton = this.buttonCancel;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Add Domain";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            // Validate domain name (simple: only letters, numbers, dots, hyphens)
            if (string.IsNullOrWhiteSpace(textBoxDomain.Text) ||
                !System.Text.RegularExpressions.Regex.IsMatch(textBoxDomain.Text, @"^[a-zA-Z0-9.-]+$"))
            {
                MessageBox.Show(Loc.T("msg.invalidDomain"), Loc.T("msg.validationTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
                return;
            }
            // Validate document root
            if (string.IsNullOrWhiteSpace(textBoxRoot.Text) || !Directory.Exists(textBoxRoot.Text))
            {
                MessageBox.Show(Loc.T("msg.invalidDocRoot"), Loc.T("msg.validationTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
                return;
            }
        }

        private TextBox textBoxDomain;
        private TextBox textBoxRoot;
        private Label labelDomain;
        private Label labelRoot;
        private Button buttonOK;
        private Button buttonCancel;
        private Button buttonBrowseRoot;
    }
}