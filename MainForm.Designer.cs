namespace TRPatchTools
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Button minButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel progressPanel;
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.Label lblOutput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.titleBar = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.minButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressPanel = new System.Windows.Forms.Panel();
            this.btnBuild = new System.Windows.Forms.Button();
            this.lblOutput = new System.Windows.Forms.Label();
            this.titleBar.SuspendLayout();
            this.SuspendLayout();
            // titleBar
            this.titleBar.BackColor = System.Drawing.Color.FromArgb(22, 22, 24);
            this.titleBar.Controls.Add(this.titleLabel);
            this.titleBar.Controls.Add(this.subtitleLabel);
            this.titleBar.Controls.Add(this.minButton);
            this.titleBar.Controls.Add(this.closeButton);
            this.titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBar.Location = new System.Drawing.Point(0, 0);
            this.titleBar.Name = "titleBar";
            this.titleBar.Size = new System.Drawing.Size(620, 52);
            this.titleBar.TabIndex = 0;
            this.titleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.titleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);
            this.titleBar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseUp);
            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.titleLabel.Location = new System.Drawing.Point(16, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(220, 20);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "TalesRunner FileList Maker";
            this.titleLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.titleLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);
            this.titleLabel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseUp);
            // subtitleLabel
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(150, 150, 158);
            this.subtitleLabel.Location = new System.Drawing.Point(16, 30);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(88, 15);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "FileList Maker";
            this.subtitleLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.subtitleLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);
            this.subtitleLabel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseUp);
            // minButton
            this.minButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minButton.BackColor = System.Drawing.Color.FromArgb(32, 32, 36);
            this.minButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.minButton.FlatAppearance.BorderSize = 0;
            this.minButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 50, 56);
            this.minButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minButton.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.minButton.Location = new System.Drawing.Point(548, 10);
            this.minButton.Name = "minButton";
            this.minButton.Size = new System.Drawing.Size(32, 28);
            this.minButton.TabIndex = 2;
            this.minButton.TabStop = false;
            this.minButton.Text = "─";
            this.minButton.UseVisualStyleBackColor = false;
            this.minButton.Click += new System.EventHandler(this.minButton_Click);
            // closeButton
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.closeButton.BackColor = System.Drawing.Color.FromArgb(32, 32, 36);
            this.closeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.closeButton.Location = new System.Drawing.Point(584, 10);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(32, 28);
            this.closeButton.TabIndex = 3;
            this.closeButton.TabStop = false;
            this.closeButton.Text = "×";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // lblFolder
            this.lblFolder.AutoSize = true;
            this.lblFolder.ForeColor = System.Drawing.Color.FromArgb(150, 150, 158);
            this.lblFolder.Location = new System.Drawing.Point(16, 68);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(71, 15);
            this.lblFolder.TabIndex = 1;
            this.lblFolder.Text = "Client Path:";
            // txtFolder
            this.txtFolder.BackColor = System.Drawing.Color.FromArgb(32, 32, 36);
            this.txtFolder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFolder.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.txtFolder.Location = new System.Drawing.Point(100, 65);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.Size = new System.Drawing.Size(408, 23);
            this.txtFolder.TabIndex = 2;
            this.txtFolder.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // btnBrowse
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(32, 32, 36);
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(58, 58, 64);
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(50, 50, 56);
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.btnBrowse.Location = new System.Drawing.Point(514, 64);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(90, 26);
            this.btnBrowse.TabIndex = 3;
            this.btnBrowse.Text = "Browser";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // lblName
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(150, 150, 158);
            this.lblName.Location = new System.Drawing.Point(16, 102);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(118, 15);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Patch Folder Name:";
            // txtName
            this.txtName.BackColor = System.Drawing.Color.FromArgb(32, 32, 36);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.txtName.Location = new System.Drawing.Point(140, 99);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(464, 23);
            this.txtName.TabIndex = 5;
            this.txtName.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(150, 150, 158);
            this.lblStatus.Location = new System.Drawing.Point(16, 136);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 15);
            this.lblStatus.TabIndex = 6;
            // progressPanel
            this.progressPanel.Location = new System.Drawing.Point(16, 158);
            this.progressPanel.Name = "progressPanel";
            this.progressPanel.Size = new System.Drawing.Size(588, 8);
            this.progressPanel.TabIndex = 7;
            this.progressPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.progressPanel_Paint);
            // btnBuild
            this.btnBuild.BackColor = System.Drawing.Color.FromArgb(88, 166, 255);
            this.btnBuild.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuild.Enabled = false;
            this.btnBuild.FlatAppearance.BorderSize = 0;
            this.btnBuild.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(110, 180, 255);
            this.btnBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuild.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuild.ForeColor = System.Drawing.Color.FromArgb(16, 16, 18);
            this.btnBuild.Location = new System.Drawing.Point(240, 180);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(140, 36);
            this.btnBuild.TabIndex = 8;
            this.btnBuild.Text = "Build";
            this.btnBuild.UseVisualStyleBackColor = false;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            // lblOutput
            this.lblOutput.AutoSize = true;
            this.lblOutput.ForeColor = System.Drawing.Color.FromArgb(150, 150, 158);
            this.lblOutput.Location = new System.Drawing.Point(16, 226);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(45, 15);
            this.lblOutput.TabIndex = 9;
            this.lblOutput.Text = "Output:";
            //
            this.AcceptButton = this.btnBuild;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(22, 22, 24);
            this.ClientSize = new System.Drawing.Size(620, 252);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.btnBuild);
            this.Controls.Add(this.progressPanel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtFolder);
            this.Controls.Add(this.lblFolder);
            this.Controls.Add(this.titleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(232, 232, 236);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TalesRunner FileList Maker";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.titleBar.ResumeLayout(false);
            this.titleBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
