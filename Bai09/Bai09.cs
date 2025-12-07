namespace Bai09
{
    public partial class Bai09 : Form
    {
        public Bai09()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if(comboBox1.SelectedItem == null)
            {
                return;
            }
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Vùng vẽ hình
            Rectangle rect = new Rectangle(50, 80, w - 100, h - 130);

            string shape = comboBox1.SelectedItem.ToString();

            Pen pen = new Pen(Color.Blue, 3);
            Brush brush = new SolidBrush(Color.Maroon);

            switch (shape)
            {
                case "Circle":
                    int d = Math.Min(rect.Width, rect.Height);
                    Rectangle circleRect = new Rectangle(rect.X, rect.Y, d, d);
                    g.DrawEllipse(pen, circleRect);
                    break;

                case "Filled Circle":
                    int b = Math.Min(rect.Width, rect.Height);
                    Rectangle circleRect2 = new Rectangle(rect.X, rect.Y, b, b);
                    g.FillEllipse(brush, circleRect2);
                    break;

                case "Square":
                    g.DrawRectangle(pen, rect);
                    break;

                case "Filled Square":
                    g.FillRectangle(brush, rect);
                    break;

                case "Ellipse":
                    g.DrawEllipse(pen, rect);
                    break;

                case "Filled Ellipse":
                    g.FillEllipse(brush, rect);
                    break;

                case "Pie":
                    g.DrawPie(pen, rect, 0, 270);
                    break;

                case "Filled Pie":
                    g.FillPie(brush, rect, 0, 270);
                    break;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }
    }
}
