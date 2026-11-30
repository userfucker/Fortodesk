using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Fortodesk
{
    // ★ 内置图片预览（C24）：原先每张截图/图片都用 Process.Start 拉起
    // 外部看图器，连截几张就开一排窗口。这里用一个可复用的内置窗口：
    // 新图直接替换旧图，用户关窗只隐藏不销毁，下次预览复用
    public class ImagePreviewForm : Form
    {
        private readonly PictureBox _pic;
        private Image _current;

        public ImagePreviewForm()
        {
            Text = "图片预览";
            Width = 960;
            Height = 640;
            StartPosition = FormStartPosition.CenterScreen;

            _pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };
            Controls.Add(_pic);

            FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    Hide();
                }
            };
        }

        public void ShowImage(string path, string title)
        {
            try
            {
                // 从字节加载：不锁定文件，后续同名文件覆盖/改名不受影响
                byte[] bytes = File.ReadAllBytes(path);
                Image img;
                using (var ms = new MemoryStream(bytes))
                    img = Image.FromStream(ms);

                Image old = _current;
                _current = img;
                _pic.Image = img;
                if (old != null) old.Dispose();

                Text = string.IsNullOrEmpty(title) ? "图片预览" : title;
                if (!Visible) Show();
                if (WindowState == FormWindowState.Minimized)
                    WindowState = FormWindowState.Normal;
                Activate();
            }
            catch
            {
                // 预览失败不影响主流程（文件可能正被写入）
            }
        }
    }
}
