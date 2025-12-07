using System.Drawing.Drawing2D;

namespace Bai10
{
    public partial class Bai10 : Form
    {
        public Bai10()
        {
            InitializeComponent();
        }
        private bool isDrawing = false;
        private Point lastPoint;

        private Bitmap bmp;
        private Graphics g;
        void LoadOptions()
        {
            // DashStyle
            cbDashStyle.DataSource = Enum.GetValues(typeof(DashStyle));

            // Width
            for (int i = 1; i <= 20; i++)
                cbWidth.Items.Add(i);
            cbWidth.SelectedIndex = 4;

            // LineJoin
            cbLineJoin.DataSource = Enum.GetValues(typeof(LineJoin));

            // DashCap
            cbDashCap.DataSource = Enum.GetValues(typeof(DashCap));

            // Start – End Cap
            cbStartCap.DataSource = Enum.GetValues(typeof(LineCap));
            cbEndCap.DataSource = Enum.GetValues(typeof(LineCap));
        }
        private void OptionChanged(object sender, EventArgs e)
        {
            Invalidate();    // Vẽ lại Form
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Lấy giá trị người dùng chọn
            DashStyle dash = (DashStyle)cbDashStyle.SelectedItem;
            int width = int.Parse(cbWidth.SelectedItem.ToString());
            LineJoin join = (LineJoin)cbLineJoin.SelectedItem;
            DashCap dashCap = (DashCap)cbDashCap.SelectedItem;
            LineCap start = (LineCap)cbStartCap.SelectedItem;
            LineCap end = (LineCap)cbEndCap.SelectedItem;

            // Tạo Pen
            Pen pen = new Pen(Color.Red, width);
            pen.DashStyle = dash;
            pen.LineJoin = join;
            pen.DashCap = dashCap;
            pen.StartCap = start;
            pen.EndCap = end;

            // Vẽ đường gấp khúc
            Point[] pts =
            {
                new Point(260, 80),
                new Point(330, 150),
                new Point(260, 220),
                new Point(350, 300)
            };

            g.DrawLines(pen, pts);
        }

        private void Bai10_Load(object sender, EventArgs e)
        {
            bmp = new Bitmap(pnlDraw.Width, pnlDraw.Height);
            g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            LoadOptions();

            pnlDraw.BackgroundImage = bmp;
        }

        private void pnlDraw_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            lastPoint = e.Location;
        }
        private Pen CreatePenFromOptions()
        {
            DashStyle dash = (DashStyle)cbDashStyle.SelectedItem;
            int width = int.Parse(cbWidth.SelectedItem.ToString());
            LineJoin join = (LineJoin)cbLineJoin.SelectedItem;
            DashCap dashCap = (DashCap)cbDashCap.SelectedItem;
            LineCap start = (LineCap)cbStartCap.SelectedItem;
            LineCap end = (LineCap)cbEndCap.SelectedItem;

            Pen pen = new Pen(Color.Red, width);

            pen.DashStyle = dash;
            pen.LineJoin = join;
            pen.DashCap = dashCap;
            pen.StartCap = start;
            pen.EndCap = end;

            return pen;
        }

        private void pnlDraw_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            Pen pen = CreatePenFromOptions();

            g.DrawLine(pen, lastPoint, e.Location);
            lastPoint = e.Location;

            pnlDraw.Invalidate();
        }

        private void pnlDraw_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }
    }
}
