using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Bai11 : Form
    {
        public Bai11()
        {
            InitializeComponent();
        }
        private bool isDrawing = false;
        private Point startPoint, endPoint;

        private Bitmap bmp;
        private Graphics g;
        private Color penColor = Color.Black;

        private void Form1_Load(object sender, EventArgs e)
        {
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            pictureBox1.Image = bmp;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                penColor = colorDialog1.Color;
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;

            endPoint = e.Location;

            DrawShape();      // VẼ HÌNH
            pictureBox1.Invalidate();
        }
        private Brush CreateBrush(Rectangle rect)
        {
            // SolidBrush
            if (btnSolid.Checked)
            {
                return new SolidBrush(Color.Green);
            }

            // HatchBrush
            if (btnHatch.Checked)
            {
                return new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green);
            }

            // TextureBrush
            if (btnTexture.Checked)
            {
                // ảnh có sẵn (ví dụ texture.jpg trong thư mục Debug)
                Bitmap texture = new Bitmap(Properties.Resources.Screenshot_2025_12_04_200855);
                return new TextureBrush(texture);
            }

            // LinearGradientBrush
            if (btnLinearGradient.Checked)
            {
                return new LinearGradientBrush(
                    rect,
                    Color.Red,
                    Color.Green,
                    LinearGradientMode.Vertical
                );
            }

            // Mặc định
            return new SolidBrush(Color.Black);
        }


        

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = e.Location;
        }
        private void DrawShape()
        {
            int w = endPoint.X - startPoint.X;
            int h = endPoint.Y - startPoint.Y;

            Rectangle rect = new Rectangle(
                Math.Min(startPoint.X, endPoint.X),
                Math.Min(startPoint.Y, endPoint.Y),
                Math.Abs(w),
                Math.Abs(h)
            );

            if (btnLine.Checked)
            {
                int width = 1;
                int.TryParse(txtWidth.Text, out width);

                Pen pen = new Pen(penColor, width);
                g.DrawLine(pen, startPoint, endPoint);
            }
            else if (btnRectangle.Checked || btnEllipse.Checked)
            {
                Brush brush = CreateBrush(rect);

                if (btnRectangle.Checked)
                    g.FillRectangle(brush, rect);
                else
                    g.FillEllipse(brush, rect);
            }
        }


        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // chặn ký tự
            }
        }
    }
}
