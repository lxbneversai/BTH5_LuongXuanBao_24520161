namespace Bai08
{
    public partial class Bai08 : Form
    {
        public Bai08()
        {
            InitializeComponent();
        }

        void DrawClockFace(Graphics g, Point c, int r)
        {
            for (int i = 0; i < 60; i++)
            {
                double angle = i * 6 * Math.PI / 180;
                int dotRadius = (i % 5 == 0) ? 6 : 3;

                int x = c.X + (int)(Math.Cos(angle) * r);
                int y = c.Y + (int)(Math.Sin(angle) * r);

                g.FillEllipse(Brushes.White, x - dotRadius, y - dotRadius,
                              dotRadius * 2, dotRadius * 2);
            }
        }

        void DrawHands(Graphics g, Point c, int r)
        {
            DateTime now = DateTime.Now;

            // Kim giờ (ngắn nhất)
            double hourAngle = (now.Hour % 12 + now.Minute / 60.0) * 30;
            DrawHand(g, c, r * 0.45, hourAngle, 6);

            // Kim phút
            double minuteAngle = (now.Minute + now.Second / 60.0) * 6;
            DrawHand(g, c, r * 0.65, minuteAngle, 4);

            // Kim giây (dài nhất, mỏng)
            double secondAngle = now.Second * 6;
            DrawHand1(g, c, r * 0.85, secondAngle, 1);
        }
        void DrawHand1(Graphics g, Point c, double length, double angleDeg, int thickness) 
        { 
            double angleRad = (angleDeg - 90) * Math.PI / 180.0; 
            int x = c.X + (int)(Math.Cos(angleRad) * length); 
            int y = c.Y + (int)(Math.Sin(angleRad) * length); 
            using (Pen p = new Pen(Color.White, thickness)) 
            { 
                g.DrawLine(p, c, new Point(x, y)); 
            } 
        }

        void DrawHand(Graphics g, Point c, double length, double angleDeg, int thickness)
        {
            double angle = (angleDeg - 90) * Math.PI / 180.0;

            // Đầu kim
            PointF tip = new PointF(
                (float)(c.X + Math.Cos(angle) * length),
                (float)(c.Y + Math.Sin(angle) * length));

            // Hai cạnh bên tạo phần "phình"
            double sideAngle1 = angle + Math.PI / 2;
            double sideAngle2 = angle - Math.PI / 2;

            float sideLength = thickness * 3;

            PointF side1 = new PointF(
                (float)(c.X + Math.Cos(sideAngle1) * sideLength),
                (float)(c.Y + Math.Sin(sideAngle1) * sideLength));

            PointF side2 = new PointF(
                (float)(c.X + Math.Cos(sideAngle2) * sideLength),
                (float)(c.Y + Math.Sin(sideAngle2) * sideLength));

            // Điểm đuôi kim
            PointF tail = new PointF(
                (float)(c.X - Math.Cos(angle) * (length * 0.2)),
                (float)(c.Y - Math.Sin(angle) * (length * 0.2)));

            PointF[] pts = { tail, side1, tip, side2 };

            using (Pen p = new Pen(Color.White, 1))
                g.DrawPolygon(p, pts);
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Bai08_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            int radius = Math.Min(w, h) / 2 - 20;

            Point center = new Point(w / 2, h / 2);

            DrawClockFace(g, center, radius);
            DrawHands(g, center, radius);
        }
    }
}
