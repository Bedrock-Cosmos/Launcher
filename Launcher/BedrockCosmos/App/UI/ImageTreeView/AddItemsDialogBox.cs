using BedrockCosmos.App.MenuEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.App.UI
{
    public sealed class AddItemsDialogBox : Form
    {
        private enum DestinationKind { Original, Existing, New }

        private sealed class DestinationOption
        {
            public DestinationKind Kind;
            public string Text;
            public override string ToString() => Text;
        }

        // Optional hook for a host app to restyle the dialog. The defaults below apply without it.
        public static Action<Control> Styler { get; set; }

        private static readonly Color BackgroundColor = Color.FromArgb(20, 20, 20);
        private static readonly Color FieldColor = Color.FromArgb(30, 30, 30);
        private static readonly Color TextColor = Color.FromArgb(153, 153, 153);

        private readonly ImageTreeView _picker;
        private readonly Panel _footer;
        private readonly Label _destinationLabel;
        private readonly bool _pickDestination;
        private readonly DarkComboBox _destination;
        private readonly TextBox _newCategoryBox;
        private readonly Label _summary;
        private readonly DarkButton _addButton;
        private readonly DarkButton _cancelButton;
        private string editorContext = "Cape";

        // Item to name of its category.
        private readonly Dictionary<EditorNode, string> _originalCategory = new Dictionary<EditorNode, string>();

        // Keeps items in their original positions if possible, used in Original Category.
        public bool KeepDefaultOrder { get; private set; } = true;

        public List<(EditorNode Item, string CategoryName)> Placements { get; private set; } =
            new List<(EditorNode Item, string CategoryName)>();

        // missingCategories: categories from the default JSON containing ONLY items the user doesn't have.
        // userCategories: the user's current categories (including custom ones) for the destination dropdown.
        // dataset decides the node dimensions, rarity, and if user can pick a destination category.
        internal AddItemsDialogBox(IEnumerable<EditorCategory> missingCategories, IEnumerable<EditorCategory> userCategories, MenuDataset dataset)
        {
            editorContext = dataset.Context;
            bool pickDestination = dataset.AllowsMultipleCategories;
            _pickDestination = pickDestination;
            int footerTrim = pickDestination ? 0 : 64; // No destination rows when there's only one category.
            var missing = missingCategories.ToList();
            foreach (var category in missing)
                foreach (var item in category.Items)
                    _originalCategory[item] = category.Name;

            SuspendLayout();
            Text = LanguageHandler.Format("Editor.AddMenu.PopUpTitle", LanguageHandler.Get($"Editor.{editorContext}.Text", 0));
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            MaximizeBox = false;
            MinimumSize = new Size(560, 480 - footerTrim);
            Size = new Size(640, 600 - footerTrim);
            BackColor = BackgroundColor;
            ForeColor = TextColor;
            Font = new Font("Segoe UI", 9f);

            _picker = new ImageTreeView
            {
                Dock = DockStyle.Fill,
                MultiSelectOnClick = true,
                SearchMode = ImageTreeView.SearchBarMode.Active,
                ShowItemCountInHeader = dataset.Settings.NodeCount,
                AllowDragging = false,
                AllowCopying = false,
                AllowCutting = false,
                AllowPasting = false,
                AllowDeleting = false,
                AllowRenaming = false,
                ShowContextMenu = false,
                SearchPlaceholderText = LanguageHandler.Get("Editor.Operation.Search")
            };
            dataset.ApplyTo(_picker);
            _picker.LoadData(missing);
            _picker.SelectionChanged += (s, e) => UpdateState();

            _footer = new Panel { Dock = DockStyle.Bottom, Height = 112 - footerTrim };

            _destinationLabel = new Label
            {
                Text = LanguageHandler.Get("Editor.AddMenu.AddTo"),
                AutoSize = true,
                Visible = pickDestination
            };

            _destination = new DarkComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = FieldColor,
                ForeColor = Color.White,
                Visible = pickDestination
            };

            _destination.Items.Add(new DestinationOption { Kind = DestinationKind.Original, Text = $"({LanguageHandler.Get("Editor.AddMenu.OriginalCategory")})" });
            _destination.Items.Add(new DestinationOption { Kind = DestinationKind.New, Text = $"({LanguageHandler.Get("Editor.AddMenu.NewCategory")})" });
            foreach (var category in userCategories)
                _destination.Items.Add(new DestinationOption { Kind = DestinationKind.Existing, Text = category.Name });
            _destination.SelectedIndex = 0;
            _destination.SelectedIndexChanged += (s, e) =>
            {
                UpdateState();
                if (SelectedOption.Kind == DestinationKind.New)
                    _newCategoryBox.Focus();
            };

            _newCategoryBox = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = FieldColor,
                ForeColor = TextColor,
                Visible = false
            };
            _newCategoryBox.TextChanged += (s, e) => UpdateState();

            _summary = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _cancelButton = new DarkButton
            {
                Text = LanguageHandler.Get("Editor.AddMenu.Cancel"),
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };

            _addButton = new DarkButton
            {
                Text = LanguageHandler.Get("Editor.AddMenu.AddSelected"),
                FlatStyle = FlatStyle.Flat
            };
            _addButton.Click += AddButton_Click;

            _footer.Controls.AddRange(new Control[] { _destinationLabel, _destination, _newCategoryBox, _summary, _addButton, _cancelButton });

            Controls.Add(_picker);
            Controls.Add(_footer);

            _footer.Layout += (s, e) => LayoutFooter();
            _destination.SizeChanged += (s, e) => LayoutFooter();

            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ResumeLayout(false);
            PerformLayout();

            AcceptButton = _addButton;
            CancelButton = _cancelButton;

            Styler?.Invoke(this);
            UpdateState();
        }

        protected override void OnLoad(EventArgs e)
        {
            if (Owner != null)
                Icon = Owner.Icon;

            base.OnLoad(e);

            // Fonts, DPI scaling and control handles are all final at this point.
            LayoutFooter();
            GrowMinimumWidth();
        }

        private void LayoutFooter()
        {
            int pad = LogicalToDeviceUnits(12);
            int gap = LogicalToDeviceUnits(8);
            int width = _footer.ClientSize.Width;

            int fieldX = FieldLeft();
            int fieldWidth = Math.Max(0, width - fieldX - pad);
            _destination.SetBounds(fieldX, LogicalToDeviceUnits(13), fieldWidth, _destination.Height);
            _destinationLabel.Location = new Point(pad,
                _destination.Top + (_destination.Height - _destinationLabel.Height) / 2);

            int nameTop = Math.Max(LogicalToDeviceUnits(43), _destination.Bottom + LogicalToDeviceUnits(4));
            _newCategoryBox.SetBounds(fieldX, nameTop, fieldWidth, _newCategoryBox.PreferredHeight);

            int buttonTop = _pickDestination
                ? Math.Max(LogicalToDeviceUnits(76), _newCategoryBox.Bottom + gap)
                : pad;
            int buttonHeight = Math.Max(LogicalToDeviceUnits(28), Font.Height + LogicalToDeviceUnits(10));
            int cancelWidth = ButtonWidth(_cancelButton, 95);
            int addWidth = ButtonWidth(_addButton, 95);

            _cancelButton.SetBounds(width - pad - cancelWidth, buttonTop, cancelWidth, buttonHeight);
            _addButton.SetBounds(_cancelButton.Left - gap - addWidth, buttonTop, addWidth, buttonHeight);

            // The summary gets the space left of the buttons, with room to wrap to two lines.
            int summaryHeight = Math.Max(buttonHeight, Font.Height * 2);
            _summary.SetBounds(pad, buttonTop + (buttonHeight - summaryHeight) / 2,
                Math.Max(0, _addButton.Left - gap - pad), summaryHeight);

            _footer.Height = buttonTop + buttonHeight + gap;
        }

        private int FieldLeft()
        {
            int minimum = LogicalToDeviceUnits(70);
            if (!_pickDestination)
                return minimum;

            return Math.Max(minimum,
                LogicalToDeviceUnits(12) + _destinationLabel.PreferredWidth + LogicalToDeviceUnits(8));
        }

        private int ButtonWidth(Button button, int minimum)
        {
            int textWidth = TextRenderer.MeasureText(button.Text, button.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            return Math.Max(LogicalToDeviceUnits(minimum), textWidth + LogicalToDeviceUnits(24));
        }

        // Stops long translations from squeezing summary or fields when window is narrowed.
        private void GrowMinimumWidth()
        {
            int buttonRow = ButtonWidth(_addButton, 95) + ButtonWidth(_cancelButton, 95)
                + LogicalToDeviceUnits(180 + 12 * 2 + 8 * 2); // 180 is kept for summary.
            int fieldRow = FieldLeft() + LogicalToDeviceUnits(200 + 12);
            int needed = Math.Max(buttonRow, fieldRow) + Width - ClientSize.Width;

            if (needed > MinimumSize.Width)
                MinimumSize = new Size(needed, MinimumSize.Height);
        }

        private DestinationOption SelectedOption => (DestinationOption)_destination.SelectedItem;

        public NewMarkerMode NewMarker { set { _picker.NewMarker = value; } }

        public event Action<IReadOnlyList<EditorNode>> NewItemsSeen
        {
            add { _picker.NewItemsSeen += value; }
            remove { _picker.NewItemsSeen -= value; }
        }

        private List<EditorNode> GetPickedItems()
        {
            return _picker.SelectedItems
                .Concat(_picker.SelectedCategories.SelectMany(c => c.Items))
                .Distinct()
                .ToList();
        }

        private void UpdateState()
        {
            int count = GetPickedItems().Count;

            _newCategoryBox.Visible = SelectedOption.Kind == DestinationKind.New;
            _summary.ForeColor = ForeColor;
            _summary.Text = count == 0
                ? LanguageHandler.Format("Editor.AddMenu.SelectNodes", LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower())
                : LanguageHandler.Format("Editor.Status.Multiselect", count, count == 1 ? LanguageHandler.Get($"Editor.{editorContext}.Text", 1).ToLower() : LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower());
            _addButton.Enabled = count > 0;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            var picked = GetPickedItems();
            if (picked.Count == 0)
                return;

            var option = SelectedOption;
            string newName = _newCategoryBox.Text.Trim();

            if (option.Kind == DestinationKind.New && newName.Length == 0)
            {
                _summary.ForeColor = Color.IndianRed;
                _summary.Text = LanguageHandler.Get("Editor.AddMenu.NameCategory");
                _newCategoryBox.Focus();
                return;
            }

            Placements = picked
                .Select(item => (item, ResolveCategoryName(item, option, newName)))
                .ToList();

            KeepDefaultOrder = option.Kind == DestinationKind.Original;

            DialogResult = DialogResult.OK;
        }

        private string ResolveCategoryName(EditorNode item, DestinationOption option, string newName)
        {
            switch (option.Kind)
            {
                case DestinationKind.Existing: return option.Text;
                case DestinationKind.New: return newName;
                default: return _originalCategory[item];
            }
        }
    }

    internal sealed class DarkComboBox : ComboBox
    {
        public Color FieldColor { get; set; } = Color.FromArgb(30, 30, 30);
        public Color HoverItemColor { get; set; } = Color.FromArgb(45, 45, 45);
        public Color TextColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color BorderColor { get; set; } = Color.FromArgb(105, 105, 105);
        public Color HoverBorderColor { get; set; } = Color.FromArgb(125, 125, 125);
        public Color FocusBorderColor { get; set; } = Color.FromArgb(105, 105, 105);

        private bool _hot;
        private const int TextInset = 3;
        private const TextFormatFlags TextFlags =
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

        public DarkComboBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            IntegralHeight = false; // Set now: changing it later recreates the window handle.
            ItemHeight = 20; // Replaced with a font-based height once the handle exists.
            BackColor = FieldColor;
            ForeColor = TextColor;
        }

        private void UpdateItemHeight()
        {
            ItemHeight = Font.Height + LogicalToDeviceUnits(3);
            DropDownHeight = ItemHeight * 8 + 2;
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); UpdateItemHeight(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdateItemHeight(); }
        protected override void OnDpiChangedAfterParent(EventArgs e) { base.OnDpiChangedAfterParent(e); UpdateItemHeight(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            int buttonWidth = SystemInformation.HorizontalScrollBarArrowWidth + 2;
            Color border = Focused ? FocusBorderColor : (_hot ? HoverBorderColor : BorderColor);

            using (var fill = new SolidBrush(FieldColor))
                g.FillRectangle(fill, 0, 0, Width, Height);

            // Selected text.
            if (SelectedIndex >= 0)
            {
                var textBounds = new Rectangle(TextInset, 0, Math.Max(0, Width - buttonWidth - TextInset - 4), Height);
                TextRenderer.DrawText(g, GetItemText(SelectedItem), Font, textBounds, TextColor, TextFlags);
            }

            // Arrow.
            int cx = Width - buttonWidth / 2 - 1;
            int cy = Height / 2;
            using (var arrow = new SolidBrush(TextColor))
                g.FillPolygon(arrow, new[]
                {
                    new Point(cx - LogicalToDeviceUnits(4), cy - LogicalToDeviceUnits(2)),
                    new Point(cx + LogicalToDeviceUnits(4), cy - LogicalToDeviceUnits(2)),
                    new Point(cx, cy + LogicalToDeviceUnits(2))
                });

            using (var borderPen = new Pen(border))
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
        }

        // Paints the rows of the open list.
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool hot = (e.State & DrawItemState.Selected) != 0;

            using (var back = new SolidBrush(hot ? HoverItemColor : FieldColor))
                e.Graphics.FillRectangle(back, e.Bounds);

            var textBounds = new Rectangle(e.Bounds.X + TextInset, e.Bounds.Y, e.Bounds.Width - TextInset, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, textBounds, TextColor, TextFlags);
        }

        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }
        protected override void OnDropDownClosed(EventArgs e) { base.OnDropDownClosed(e); Invalidate(); }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hot = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hot = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    }

    internal sealed class DarkButton : Button
    {
        public Color FillColor { get; set; } = Color.FromArgb(30, 30, 30);
        public Color HoverFillColor { get; set; } = Color.FromArgb(45, 45, 45);
        public Color PressedFillColor { get; set; } = Color.FromArgb(55, 55, 55);
        public Color TextColor { get; set; } = Color.FromArgb(200, 200, 200);
        public Color BorderColor { get; set; } = Color.FromArgb(75, 75, 75);
        public Color FocusBorderColor { get; set; } = Color.FromArgb(75, 75, 75);
        public int FocusBorderSize { get; set; } = 0;

        public Color DisabledFillColor { get; set; } = Color.FromArgb(25, 25, 25);
        public Color DisabledTextColor { get; set; } = Color.FromArgb(90, 90, 90);
        public Color DisabledBorderColor { get; set; } = Color.FromArgb(45, 45, 45);

        private bool _hot, _down, _isDefault;

        public DarkButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
        }

        public override void NotifyDefault(bool value)
        {
            base.NotifyDefault(value);
            _isDefault = value;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color fill, border, text;

            if (!Enabled)
            {
                fill = DisabledFillColor; border = DisabledBorderColor; text = DisabledTextColor;
            }
            else
            {
                fill = _down ? PressedFillColor : (_hot ? HoverFillColor : FillColor);
                text = TextColor;
                border = (Focused || _isDefault) ? FocusBorderColor : BorderColor;
            }

            int size = (Enabled && (Focused || _isDefault)) ? Math.Max(1, FocusBorderSize) : 1;

            using (var b = new SolidBrush(fill))
                g.FillRectangle(b, ClientRectangle);

            using (var pen = new Pen(border, size) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset })
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hot = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hot = false; _down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _down = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _down = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    }
}