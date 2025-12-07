using System.Drawing.Text;

namespace Bai06
{
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily family in FontFamily.Families)
            {
                lstFonts.Items.Add(family.Name);
            }

            lstFonts.DrawMode = DrawMode.OwnerDrawFixed;
        }
        private void LstFonts_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;
            string fontName = lstFonts.Items[e.Index].ToString();
            e.DrawBackground();
            Font font;
            font = new Font(fontName, 14);
            e.Graphics.DrawString(fontName, font, Brushes.Black, e.Bounds);
            e.DrawFocusRectangle();
        }

    }

}
