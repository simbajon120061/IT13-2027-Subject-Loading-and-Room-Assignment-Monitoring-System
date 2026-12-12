using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A light card surface with a designer-editable corner radius and border.</summary>
    public class RoundedPanel : Panel
    {
        private int cornerRadius = 10;
        private Color borderColor = Color.FromArgb(193, 207, 204);

        public RoundedPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
            Padding = new Padding(16);
        }

        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value < 0 ? 0 : value; UpdateShape(); Invalidate(); }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override void OnSizeChanged(System.EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateShape();
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 2 || Height < 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreatePath(new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F), cornerRadius))
            using (Pen pen = new Pen(borderColor, 1F))
                e.Graphics.DrawPath(pen, path);
        }

        private void UpdateShape()
        {
            if (Width < 2 || Height < 2) return;
            using (GraphicsPath path = CreatePath(new RectangleF(0, 0, Width, Height), cornerRadius))
                Region = new Region(path);
        }

        private static GraphicsPath CreatePath(RectangleF bounds, float radius)
        {
            float diameter = radius * 2F;
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
