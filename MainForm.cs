using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace TRPatchTools
{
    public partial class MainForm : Form
    {
        bool _dragging;
        Point _dragOffset;
        int _barValue;
        int _barMax = 1;

        public MainForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Color.FromArgb(58, 58, 64)))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            CheckForIllegalCrossThreadCalls = false;
            string current = Environment.CurrentDirectory;
            if (string.IsNullOrEmpty(current) || !Directory.Exists(current))
                current = Application.StartupPath;
            txtFolder.Text = Path.GetFullPath(current);
            txtName.Text = "filelist_" + DateTime.Today.ToString("yyyyMMdd") + "_1";
            lblOutput.Text = "Output: " + Path.Combine(Application.StartupPath, "filelist.txt");
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            Control c = sender as Control;
            Point client = e.Location;
            if (c != null && c != titleBar)
                client = titleBar.PointToClient(c.PointToScreen(e.Location));
            _dragOffset = client;
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            Point screen = Cursor.Position;
            Location = new Point(screen.X - _dragOffset.X, screen.Y - _dragOffset.Y);
        }

        private void TitleBar_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void minButton_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txt_TextChanged(object sender, EventArgs e)
        {
            btnBuild.Enabled = Directory.Exists(txtFolder.Text) && txtName.Text.Trim().Length > 0;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            string start = txtFolder.Text.Trim();
            if (!Directory.Exists(start))
                start = Environment.CurrentDirectory;
            string picked = FolderPicker.Show(this, start);
            if (!string.IsNullOrEmpty(picked))
                txtFolder.Text = picked;
        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            string folder = txtFolder.Text.Trim();
            string listName = txtName.Text.Trim();
            if (!Directory.Exists(folder) || listName.Length == 0)
                return;

            btnBuild.Enabled = false;
            btnBrowse.Enabled = false;
            txtFolder.Enabled = false;
            txtName.Enabled = false;
            var thread = new Thread(() => RunBuild(folder, listName));
            thread.IsBackground = true;
            thread.Start();
        }

        private void RunBuild(string folder, string listName)
        {
            try
            {
                SetStatus("", Theme.TextMute);
                string listPath = Path.Combine(Application.StartupPath, "filelist.txt");
                FileListBuilder.Write(folder, listName, listPath, (cur, total, name) =>
                {
                    SetProgress(cur, total);
                    if (!string.IsNullOrEmpty(name))
                        SetStatus(name, Theme.TextMute);
                });
                SetProgress(1, 1);
                SetStatus("Done!", Theme.Ok);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "TalesRunner FileList Maker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Failed.", Theme.Err);
            }
            finally
            {
                txtFolder.Enabled = true;
                txtName.Enabled = true;
                btnBrowse.Enabled = true;
                btnBuild.Enabled = Directory.Exists(txtFolder.Text) && txtName.Text.Trim().Length > 0;
            }
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.ForeColor = color;
            lblStatus.Text = text;
        }

        private void SetProgress(int value, int max)
        {
            _barMax = max <= 0 ? 1 : max;
            _barValue = value;
            progressPanel.Invalidate();
        }

        private void progressPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(32, 32, 36));
            int max = _barMax <= 0 ? 1 : _barMax;
            int w = (int)(progressPanel.Width * ((double)_barValue / max));
            if (w > 0)
            {
                using (var b = new SolidBrush(Color.FromArgb(88, 166, 255)))
                    e.Graphics.FillRectangle(b, 0, 0, Math.Min(w, progressPanel.Width), progressPanel.Height);
            }
        }
    }
}
