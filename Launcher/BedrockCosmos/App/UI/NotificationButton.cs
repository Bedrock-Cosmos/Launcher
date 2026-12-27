using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace BedrockCosmos.App.UI
{
    public class NotificationButton : Button
    {
        private bool _showNewMarker;
        private Point _newMarkerOffset = Point.Empty;
        private int _newMarkerSize = 12;

        [Category("Appearance"), DefaultValue(false)]
        public bool ShowNewMarker
        {
            get { return _showNewMarker; }
            set
            {
                if (_showNewMarker == value)
                    return;

                _showNewMarker = value;
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "0, 188, 71")]
        public Color NewMarkerColor { get; set; } = Color.FromArgb(0, 188, 71);

        [Category("Appearance"), DefaultValue(typeof(Color), "20, 20, 20")]
        public Color NewMarkerOutlineColor { get; set; } = Color.FromArgb(20, 20, 20);

        [Category("Appearance"), DefaultValue(typeof(Point), "0, 0")]
        public Point NewMarkerOffset
        {
            get { return _newMarkerOffset; }
            set
            {
                if (_newMarkerOffset == value)
                    return;

                _newMarkerOffset = value;
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(12)]
        public int NewMarkerSize
        {
            get { return _newMarkerSize; }
            set
            {
                value = Math.Max(4, value);
                if (_newMarkerSize == value)
                    return;

                _newMarkerSize = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            if (_showNewMarker)
                DrawNewMarker(pevent.Graphics);
        }

        private void DrawNewMarker(Graphics g)
        {
            int half = _newMarkerSize / 2;
            int cx = Width - half - 3 + _newMarkerOffset.X;
            int cy = half + 3 + _newMarkerOffset.Y;

            cx = Math.Max(half + 1, Math.Min(Width - half - 1, cx));
            cy = Math.Max(half + 1, Math.Min(Height - half - 1, cy));

            var points = new[]
            {
                new Point(cx, cy - half), new Point(cx + half, cy),
                new Point(cx, cy + half), new Point(cx - half, cy)
            };

            var previousSmoothing = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var fill = new SolidBrush(NewMarkerColor))
            using (var outline = new Pen(NewMarkerOutlineColor, 1.5f))
            {
                g.FillPolygon(fill, points);
                g.DrawPolygon(outline, points);
            }

            g.SmoothingMode = previousSmoothing;
        }
    }
}