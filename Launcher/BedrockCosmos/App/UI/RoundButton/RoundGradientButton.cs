using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Built off of Night Button from ReaLTaiizor to work with .NET 4.7.2
// https://github.com/Taiizor/ReaLTaiizor

namespace BedrockCosmos.App.UI
{
    public class RoundGradientButton : Control, IButtonControl
    {
        private int _Radius = 20;

        private Timer animationTimer;
        private int buttonGlow;
        private int stringGlow;
        private bool hoverButton;

        private int mouseState;

        private Color _FilledBackColorTop = Color.FromArgb(255, 255, 255);
        private Color _FilledBackColorBottom = Color.FromArgb(220, 220, 220);
        private Color _NormalBackColor = ColorTranslator.FromHtml("#F25D59");
        private Color _PressedBackColor = Color.FromArgb(100, ColorTranslator.FromHtml("#F25D59"));
        private Color _HoverBackColor = Color.FromArgb(50, ColorTranslator.FromHtml("#F25D59"));
        private Color _PressedForeColor = Color.White;
        private Color _HoverForeColor = Color.White;
        private Color _HoverFillColor = Color.White;

        private float margin, width, height;
        private Rectangle stringRect;
        private RectangleF buttonRect;
        private GraphicsPath roundRectPath;

        private InterpolationMode _InterpolationType = InterpolationMode.HighQualityBicubic;
        private PixelOffsetMode _PixelOffsetType = PixelOffsetMode.HighQuality;
        private SmoothingMode _SmoothingType = SmoothingMode.AntiAlias;

        [Browsable(true)]
        [Description("Sets the radius of curvature for the control.")]
        public int Radius
        {
            get { return _Radius; }
            set
            {
                if (value < 1 || value > 20)
                    throw new Exception("The entered value cannot be less than 1 or greater than 20.");

                _Radius = value;
                Invalidate();
            }
        }

        private bool _ScaleImageWithDpi;

        [Browsable(true)]
        [DefaultValue(false)]
        [Description("If true, ButtonImageSize is treated as a 100% size and scaled to the display DPI.")]
        public bool ScaleImageWithDpi
        {
            get { return _ScaleImageWithDpi; }
            set { _ScaleImageWithDpi = value; Invalidate(); }
        }

        public SmoothingMode SmoothingType
        {
            get { return _SmoothingType; }
            set { _SmoothingType = value; Invalidate(); }
        }

        public InterpolationMode InterpolationType
        {
            get { return _InterpolationType; }
            set { _InterpolationType = value; Invalidate(); }
        }

        public PixelOffsetMode PixelOffsetType
        {
            get { return _PixelOffsetType; }
            set { _PixelOffsetType = value; Invalidate(); }
        }

        public Color PressedForeColor
        {
            get { return _PressedForeColor; }
            set { _PressedForeColor = value; Invalidate(); }
        }

        public Color HoverForeColor
        {
            get { return _HoverForeColor; }
            set { _HoverForeColor = value; Invalidate(); }
        }

        public Color HoverFillColor
        {
            get { return _HoverFillColor; }
            set { _HoverFillColor = value; Invalidate(); }
        }

        public Color NormalBackColor
        {
            get { return _NormalBackColor; }
            set { _NormalBackColor = value; Invalidate(); }
        }

        public Color FilledBackColorTop
        {
            get => _FilledBackColorTop;
            set { _FilledBackColorTop = value; Invalidate(); }
        }

        public Color FilledBackColorBottom
        {
            get => _FilledBackColorBottom;
            set { _FilledBackColorBottom = value; Invalidate(); }
        }

        public Color PressedBackColor
        {
            get { return _PressedBackColor; }
            set { _PressedBackColor = value; Invalidate(); }
        }

        public Color HoverBackColor
        {
            get { return _HoverBackColor; }
            set { _HoverBackColor = value; Invalidate(); }
        }

        private Image _ButtonImage;

        [Browsable(true)]
        [Description("Image drawn on top of the button surface.")]
        public Image ButtonImage
        {
            get { return _ButtonImage; }
            set { _ButtonImage = value; Invalidate(); }
        }

        private ContentAlignment _ButtonImageAlign = ContentAlignment.MiddleCenter;

        [Browsable(true)]
        [Description("Alignment of ButtonImage within the button.")]
        public ContentAlignment ButtonImageAlign
        {
            get { return _ButtonImageAlign; }
            set { _ButtonImageAlign = value; Invalidate(); }
        }

        private Size _ButtonImageSize = Size.Empty;

        [Browsable(true)]
        [Description("Explicit draw size for ButtonImage. Leave at 0,0 to auto-fit inside the button while preserving aspect ratio.")]
        public Size ButtonImageSize
        {
            get { return _ButtonImageSize; }
            set { _ButtonImageSize = value; Invalidate(); }
        }

        private ButtonToolTip _toolTip;
        private bool _ShowTooltip = true;
        private string _TooltipText = string.Empty;
        private double _TooltipDelay = 0.5;

        [Browsable(true)]
        [Category("Tooltip")]
        [DefaultValue(true)]
        [Description("If false, no tooltip is shown when the mouse hovers over the button.")]
        public bool ShowTooltip
        {
            get { return _ShowTooltip; }
            set { _ShowTooltip = value; UpdateToolTip(); }
        }

        [Browsable(true)]
        [Category("Tooltip")]
        [DefaultValue("")]
        [Description("The text shown in the tooltip when the mouse hovers over the button.")]
        [Editor("System.ComponentModel.Design.MultilineStringEditor, System.Design", typeof(UITypeEditor))]
        public string TooltipText
        {
            get { return _TooltipText; }
            set { _TooltipText = value ?? string.Empty; UpdateToolTip(); }
        }

        [Browsable(true)]
        [Category("Tooltip")]
        [DefaultValue(0.5)]
        [Description("Seconds the mouse must hover over the button before the tooltip is shown (decimals allowed, e.g. 0.5). Range 0 to 32.")]
        public double TooltipDelay
        {
            get { return _TooltipDelay; }
            set
            {
                if (value < 0 || value > 32)
                    throw new ArgumentOutOfRangeException("value", "The tooltip delay must be between 0 and 32 seconds.");

                _TooltipDelay = value;
                UpdateToolTip();
            }
        }

        private void UpdateToolTip()
        {
            // Don't pop tooltips up over designer.
            if (DesignMode)
                return;

            if (_toolTip == null)
            {
                if (!_ShowTooltip || string.IsNullOrWhiteSpace(_TooltipText))
                    return;

                _toolTip = new ButtonToolTip();
            }

            _toolTip.Apply(this, _ShowTooltip, _TooltipText, _TooltipDelay);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _toolTip != null)
            {
                _toolTip.Dispose();
                _toolTip = null;
            }

            base.Dispose(disposing);
        }

        private bool _IsDefault;
        private DialogResult dlgResult;

        public DialogResult DialogResult
        {
            get { return dlgResult; }
            set
            {
                if (Enum.IsDefined(typeof(DialogResult), value))
                    dlgResult = value;
            }
        }

        public void NotifyDefault(bool value)
        {
            _IsDefault = value;
        }

        public void PerformClick()
        {
            if (CanSelect)
                OnClick(EventArgs.Empty);
        }

        private GraphicsPath RoundedRect(
            RectangleF rect,
            float x_radius,
            float y_radius,
            bool round_upperLeft,
            bool round_upperRight,
            bool round_lowerRight,
            bool round_lowerLeft)
        {
            GraphicsPath path = new GraphicsPath();
            PointF point1, point2;

            if (round_upperLeft)
            {
                RectangleF corner = new RectangleF(rect.X, rect.Y, 2 * x_radius, 2 * y_radius);
                path.AddArc(corner, 180, 90);
                point1 = new PointF(rect.X + x_radius, rect.Y);
            }
            else
            {
                point1 = new PointF(rect.X, rect.Y);
            }

            if (round_upperRight)
                point2 = new PointF(rect.Right - x_radius, rect.Y);
            else
            {
                point2 = new PointF(rect.Right, rect.Y);
                path.AddLine(point1, point2);
            }

            if (round_upperRight)
            {
                RectangleF corner = new RectangleF(rect.Right - 2 * x_radius, rect.Y, 2 * x_radius, 2 * y_radius);
                path.AddArc(corner, 270, 90);
                point1 = new PointF(rect.Right, rect.Y + y_radius);
            }
            else
            {
                point1 = new PointF(rect.Right, rect.Y);
            }

            if (round_lowerRight)
                point2 = new PointF(rect.Right, rect.Bottom - y_radius);
            else
            {
                point2 = new PointF(rect.Right, rect.Bottom);
                path.AddLine(point1, point2);
            }

            if (round_lowerRight)
            {
                RectangleF corner = new RectangleF(rect.Right - 2 * x_radius, rect.Bottom - 2 * y_radius, 2 * x_radius, 2 * y_radius);
                path.AddArc(corner, 0, 90);
                point1 = new PointF(rect.Right - x_radius, rect.Bottom);
            }
            else
            {
                point1 = new PointF(rect.Right, rect.Bottom);
            }

            if (round_lowerLeft)
                point2 = new PointF(rect.X + x_radius, rect.Bottom);
            else
            {
                point2 = new PointF(rect.X, rect.Bottom);
                path.AddLine(point1, point2);
            }

            if (round_lowerLeft)
            {
                RectangleF corner = new RectangleF(rect.X, rect.Bottom - 2 * y_radius, 2 * x_radius, 2 * y_radius);
                path.AddArc(corner, 90, 90);
                point1 = new PointF(rect.X, rect.Bottom - y_radius);
            }
            else
            {
                point1 = new PointF(rect.X, rect.Bottom);
            }

            if (round_upperLeft)
                point2 = new PointF(rect.X, rect.Y + y_radius);
            else
            {
                point2 = new PointF(rect.X, rect.Y);
                path.AddLine(point1, point2);
            }

            path.CloseFigure();
            return path;
        }

        public RoundGradientButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.UserPaint, true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 10f);
            ForeColor = ColorTranslator.FromHtml("#F25D59");
            Size = new Size(144, 47);
            //MinimumSize = new Size(144, 47); Suggested minimum if keeping rounding at 20
            Cursor = Cursors.Hand;

            animationTimer = new Timer();
            animationTimer.Interval = 15;
            animationTimer.Tick += OnAnimation;
        }

        private void FillButton(Graphics g)
        {
            // Always paint the base gradient first
            using (LinearGradientBrush gradientBrush =
                   new LinearGradientBrush(
                       buttonRect,
                       FilledBackColorTop,
                       FilledBackColorBottom,
                       LinearGradientMode.Vertical))
            {
                g.FillPath(gradientBrush, roundRectPath);
            }

            // For pressed state, immediately paint pressed color at full opacity
            if (mouseState == 1)
            {
                using (SolidBrush pressedBrush = new SolidBrush(PressedBackColor))
                {
                    g.FillPath(pressedBrush, roundRectPath);
                }
            }
            else
            {
                // Animate HoverBackColor in/out over the gradient using buttonGlow as alpha
                using (SolidBrush animBrush =
                       new SolidBrush(Color.FromArgb(buttonGlow, HoverBackColor)))
                {
                    g.FillPath(animBrush, roundRectPath);
                }
            }
        }

        private void DrawButtonImage(Graphics g)
        {
            if (_ButtonImage == null)
                return;

            SizeF targetSize;

            if (_ButtonImageSize != Size.Empty)
            {
                targetSize = _ScaleImageWithDpi
                    ? new Size(LogicalToDeviceUnits(_ButtonImageSize.Width),
                        LogicalToDeviceUnits(_ButtonImageSize.Height))
                    : _ButtonImageSize;
            }
            else
            {
                float scale = Math.Min(
                    buttonRect.Width / _ButtonImage.Width,
                    buttonRect.Height / _ButtonImage.Height);

                targetSize = new SizeF(_ButtonImage.Width * scale, _ButtonImage.Height * scale);
            }

            PointF location = GetAlignedLocation(buttonRect, targetSize, _ButtonImageAlign);

            GraphicsState state = g.Save();
            g.SetClip(roundRectPath);
            g.DrawImage(_ButtonImage, new RectangleF(location, targetSize));
            g.Restore(state);
        }

        private PointF GetAlignedLocation(RectangleF bounds, SizeF size, ContentAlignment align)
        {
            float x, y;

            switch (align)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    x = bounds.X;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    x = bounds.Right - size.Width;
                    break;
                default:
                    x = bounds.X + (bounds.Width - size.Width) / 2f;
                    break;
            }

            switch (align)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    y = bounds.Y;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    y = bounds.Bottom - size.Height;
                    break;
                default:
                    y = bounds.Y + (bounds.Height - size.Height) / 2f;
                    break;
            }

            return new PointF(x, y);
        }

        private void DrawButton(Graphics g)
        {
            Color penColor;
            Color brushColor;

            switch (mouseState)
            {
                default:
                case 0:
                    penColor = NormalBackColor;
                    brushColor = ForeColor;
                    break;
                case 1:
                    penColor = PressedBackColor;
                    brushColor = PressedForeColor;
                    break;
                case 3:
                    penColor = HoverBackColor;
                    brushColor = Color.FromArgb(80 + stringGlow, HoverForeColor);
                    break;
            }

            using (Pen pathPen = new Pen(penColor, 2f))
            using (SolidBrush stringBrush = new SolidBrush(brushColor))
            using (StringFormat sf = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawPath(pathPen, roundRectPath);
                g.DrawString(Text, Font, stringBrush, stringRect, sf);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = _SmoothingType;
            g.InterpolationMode = _InterpolationType;
            g.PixelOffsetMode = _PixelOffsetType;

            stringRect = new Rectangle(0, 0, Width, Height);

            margin = 3;
            width = ClientSize.Width - 2 * margin;
            height = ClientSize.Height - 6;

            buttonRect = new RectangleF(margin, margin, width, height);
            roundRectPath = RoundedRect(buttonRect, _Radius, _Radius, true, true, true, true);

            FillButton(g);
            DrawButtonImage(g);
            DrawButton(g);

            if (_ShowDisabledState && !Enabled)
                DrawDisabledOverlay(g);

            if (_ShowNewMarker)
                DrawNewMarker(g);
        }

        private bool _ShowNewMarker = false;

        [Category("Appearance"), DefaultValue(false)]
        public bool ShowNewMarker
        {
            get { return _ShowNewMarker; }
            set
            {
                if (_ShowNewMarker == value)
                    return;

                _ShowNewMarker = value;
                Invalidate();
            }
        }

        public Color NewMarkerColor { get; set; } = Color.FromArgb(0, 188, 71);

        [Category("Appearance"), DefaultValue(typeof(Color), "20, 20, 20")]
        public Color NewMarkerOutlineColor { get; set; } = Color.FromArgb(20, 20, 20);

        private Point _NewMarkerOffset = Point.Empty;
        private int _NewMarkerSize = 12;

        [Category("Appearance"), DefaultValue(typeof(Point), "0, 0")]
        public Point NewMarkerOffset
        {
            get { return _NewMarkerOffset; }
            set
            {
                if (_NewMarkerOffset == value)
                    return;

                _NewMarkerOffset = value;
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(12)]
        public int NewMarkerSize
        {
            get { return _NewMarkerSize; }
            set
            {
                value = Math.Max(4, value);
                if (_NewMarkerSize == value)
                    return;

                _NewMarkerSize = value;
                Invalidate();
            }
        }

        private void DrawNewMarker(Graphics g)
        {
            int half = _NewMarkerSize / 2;
            int cx = (int)buttonRect.Right - 12 + _NewMarkerOffset.X;
            int cy = (int)buttonRect.Top + 12 + _NewMarkerOffset.Y;

            cx = Math.Max(half + 1, Math.Min(Width - half - 1, cx));
            cy = Math.Max(half + 1, Math.Min(Height - half - 1, cy));

            var points = new[]
            {
                new Point(cx, cy - half), new Point(cx + half, cy),
                new Point(cx, cy + half), new Point(cx - half, cy)
            };

            using (var fill = new SolidBrush(NewMarkerColor))
            using (var outline = new Pen(NewMarkerOutlineColor, 1.5f))
            {
                g.FillPolygon(fill, points);
                g.DrawPolygon(outline, points);
            }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "160, 20, 20, 20")]
        public Color DisabledOverlayColor { get; set; } = Color.FromArgb(160, 20, 20, 20);

        private void DrawDisabledOverlay(Graphics g)
        {
            using (var brush = new SolidBrush(DisabledOverlayColor))
            using (var pen = new Pen(DisabledOverlayColor, 2f))
            {
                g.FillPath(brush, roundRectPath);
                g.DrawPath(pen, roundRectPath);
            }
        }

        private bool _ShowDisabledState = true;

        [Category("Appearance"), DefaultValue(true)]
        public bool ShowDisabledState
        {
            get { return _ShowDisabledState; }
            set
            {
                if (_ShowDisabledState == value)
                    return;

                _ShowDisabledState = value;
                Invalidate();
            }
        }

        private void OnAnimation(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            if (hoverButton)
            {
                if (buttonGlow < 242)
                    buttonGlow += 15;

                if (stringGlow < 160)
                    stringGlow += 15;

                if (buttonGlow >= 242)
                    animationTimer.Stop();
            }
            else
            {
                if (buttonGlow >= 15)
                    buttonGlow -= 15;

                if (stringGlow >= 15)
                    stringGlow -= 15;

                if (buttonGlow <= 0)
                    animationTimer.Stop();
            }

            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hoverButton = true;
            mouseState = 3;
            Invalidate();
            base.OnMouseEnter(e);

            if (_toolTip != null)
                _toolTip.BeginHover(this);

            if (!DesignMode)
                animationTimer.Start();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverButton = false;
            mouseState = 0;
            Invalidate();
            base.OnMouseLeave(e);

            if (_toolTip != null)
                _toolTip.EndHover();

            if (!DesignMode)
                animationTimer.Start();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            mouseState = 1;
            Invalidate();
            base.OnMouseDown(e);

            if (_toolTip != null)
                _toolTip.EndHover();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            mouseState = hoverButton ? 3 : 0;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                hoverButton = false;
                mouseState = 0;

                if (_toolTip != null)
                    _toolTip.EndHover();

                if (!DesignMode)
                    animationTimer.Start();
            }

            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible && _toolTip != null)
                _toolTip.EndHover();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_toolTip != null)
                _toolTip.EndHover();

            base.OnHandleDestroyed(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }
    }
}