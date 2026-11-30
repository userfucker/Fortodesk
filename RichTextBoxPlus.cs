using System;
using System.Drawing;
using System.Windows.Forms;

namespace Fortodesk
{
    public partial class RichTextBoxPlus : UserControl
    {
        public RichTextBoxPlus()
        {
            InitializeComponent();
            // ★ 创建右键菜单并绑定到内部richTextBox
            var menu = new System.Windows.Forms.ContextMenuStrip();

            var copyItem = new System.Windows.Forms.ToolStripMenuItem("复制");
            var selectAllItem = new System.Windows.Forms.ToolStripMenuItem("全选");
            var clearItem = new System.Windows.Forms.ToolStripMenuItem("清空");

            copyItem.Click += (s, e) => richTextBox.Copy();
            selectAllItem.Click += (s, e) => richTextBox.SelectAll();
            clearItem.Click += (s, e) => richTextBox.Clear();

            menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
        copyItem,
        selectAllItem,
        new System.Windows.Forms.ToolStripSeparator(),
        clearItem
            });

            richTextBox.ContextMenuStrip = menu;
        }

        public bool ReadOnly
        {
            get => richTextBox.ReadOnly;
            set => richTextBox.ReadOnly = value;
        }

        public new Font Font
        {
            get => richTextBox.Font;
            set => richTextBox.Font = value;
        }

        public new Color BackColor
        {
            get => richTextBox.BackColor;
            set => richTextBox.BackColor = value;
        }

        public new Color ForeColor
        {
            get => richTextBox.ForeColor;
            set => richTextBox.ForeColor = value;
        }

        public Color BorderColor
        {
            get => panelBorder.BackColor;
            set => panelBorder.BackColor = value;
        }

        public void AppendText(string text)
        {
            richTextBox.AppendText(text);
            richTextBox.ScrollToCaret();
        }

        // ★ 加粗字体缓存：原先每条彩色日志都 new 一个 Font 从不释放，
        // GDI 句柄随日志条数一直漏，长跑几小时能耗尽导致界面异常。
        // 基础字体（字族/字号）不变就复用同一个加粗字体
        private Font _boldFont;
        private Font GetBoldFont()
        {
            Font baseFont = richTextBox.Font;
            if (_boldFont == null ||
                _boldFont.FontFamily.Name != baseFont.FontFamily.Name ||
                Math.Abs(_boldFont.Size - baseFont.Size) > 0.01f)
            {
                _boldFont?.Dispose();
                _boldFont = new Font(baseFont, FontStyle.Bold);
            }
            return _boldFont;
        }

        public void AppendText(string text, Color color)
        {
            richTextBox.SelectionStart = richTextBox.TextLength;
            richTextBox.SelectionLength = 0;
            richTextBox.SelectionColor = color;
            richTextBox.SelectionFont = GetBoldFont(); // ★ 加粗（缓存复用）
            richTextBox.AppendText(text);
            richTextBox.SelectionFont = richTextBox.Font; // 恢复正常
            richTextBox.SelectionColor = richTextBox.ForeColor;
            richTextBox.ScrollToCaret();
        }

        // ★ 把日志裁到最多 maxLines 行，删最旧的（供主窗体定期调用，
        // 原先日志无限增长，内存和句柄一起涨）
        public void TrimToMaxLines(int maxLines)
        {
            try
            {
                int lines = richTextBox.Lines.Length;
                if (lines <= maxLines) return;
                int cut = richTextBox.GetFirstCharIndexFromLine(lines - maxLines);
                if (cut <= 0) return;
                richTextBox.Select(0, cut);
                richTextBox.SelectedText = "";
            }
            catch { }
        }

        public void Clear()
        {
            richTextBox.Clear();
        }

        public new string Text
        {
            get => richTextBox.Text;
            set => richTextBox.Text = value;
        }

        public int TextLength => richTextBox.TextLength;
    }
}