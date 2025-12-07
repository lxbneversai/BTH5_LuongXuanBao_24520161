using System.Xml.Linq;

namespace Bai04
{
    public partial class Bai04 : Form
    {
        public Bai04()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cbFont.Items.Add(font.Name);
            }
            int index = cbFont.Items.IndexOf("Arial");
            if (index != -1)
            {
                cbFont.SelectedIndex = index;
            }

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20,
                    22, 24, 26, 28, 36, 48, 72 };

            foreach (int s in sizes)
            {
                cbSize.Items.Add(s);
            }
            cbSize.SelectedItem = 28;
        }

        private bool isBold = false;
        private bool isItalic = false;
        private bool isUnderline = false;
        private void ApplyFontStyle()
        {
            FontStyle style = FontStyle.Regular;
            if (isBold) style |= FontStyle.Bold;
            if (isItalic) style |= FontStyle.Italic;
            if (isUnderline) style |= FontStyle.Underline;
            txtText.Font = new System.Drawing.Font(txtText.Font.FontFamily, txtText.Font.Size, style);
        }
        private void ckBold_CheckedChanged(object sender, EventArgs e)
        {
            isBold = !isBold;
            ApplyFontStyle();
        }

        private void ckItalic_CheckedChanged(object sender, EventArgs e)
        {
            isItalic = !isItalic;
            ApplyFontStyle();
        }

        private void ckUnderline_CheckedChanged(object sender, EventArgs e)
        {
            isUnderline = !isUnderline;
            ApplyFontStyle();
        }

        private void cbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFont.SelectedItem != null)
            {
                string fontName = cbFont.SelectedItem.ToString();
                txtText.Font = new System.Drawing.Font(fontName, txtText.Font.Size, txtText.Font.Style);
            }
        }

        private void cbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSize.SelectedItem != null)
            {
                int size = int.Parse(cbSize.SelectedItem.ToString());
                txtText.Font = new System.Drawing.Font(txtText.Font.FontFamily, size, txtText.Font.Style);
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = colorDialog1.Color;
                txtText.ForeColor = colorDialog1.Color;
            }
        }

        private void btnLeft_CheckedChanged(object sender, EventArgs e)
        {
            txtText.TextAlign = HorizontalAlignment.Left;
        }

        private void btnCenter_CheckedChanged(object sender, EventArgs e)
        {
            txtText.TextAlign = HorizontalAlignment.Center;
        }

        private void btnRight_CheckedChanged(object sender, EventArgs e)
        {
            txtText.TextAlign = HorizontalAlignment.Right;
        }
    }
}
