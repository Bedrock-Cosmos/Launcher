using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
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
    public enum NewMarkerMode { Off, UntilViewed, UntilClicked }

    public class ImageTreeView : Control
    {
        #region Events

        // A readable line for each completed edit, for the host app to log.
        public event Action<string> OperationPerformed;

        public event EventHandler SelectionChanged;
        public event EventHandler DataChanged;

        [Category("Action"), Description("Raised before selected nodes are copied.")]
        public event EventHandler<NodesCancelEventArgs> BeforeCopy;

        [Category("Action"), Description("Raised after selected nodes have been copied.")]
        public event EventHandler<NodesEventArgs> AfterCopy;

        [Category("Action"), Description("Raised before selected nodes are cut.")]
        public event EventHandler<NodesCancelEventArgs> BeforeCut;

        [Category("Action"), Description("Raised after selected nodes have been cut.")]
        public event EventHandler<NodesEventArgs> AfterCut;

        [Category("Action"), Description("Raised before selected nodes are pasted.")]
        public event EventHandler<PasteCancelEventArgs> BeforePaste;

        [Category("Action"), Description("Raised after selected nodes have been pasted.")]
        public event EventHandler<PasteEventArgs> AfterPaste;

        [Category("Action"), Description("Raised before a node is renamed.")]
        public event EventHandler<RenameCancelEventArgs> BeforeRename;

        [Category("Action"), Description("Raised after a node has been renamed.")]
        public event EventHandler<RenameEventArgs> AfterRename;

        [Category("Action"), Description("Raised before selected nodes are deleted. Set Cancel to true to stop the deletion.")]
        public event EventHandler<NodesCancelEventArgs> BeforeDelete;

        [Category("Action"), Description("Raised after selected nodes have been deleted.")]
        public event EventHandler<NodesEventArgs> AfterDelete;

        [Category("Behavior"), DefaultValue(false)]
        public bool HideNoRarityOption { get; set; } = false;

        protected virtual void OnBeforeCopy(NodesCancelEventArgs e) => BeforeCopy?.Invoke(this, e);
        protected virtual void OnAfterCopy(NodesEventArgs e) => AfterCopy?.Invoke(this, e);
        protected virtual void OnBeforeCut(NodesCancelEventArgs e) => BeforeCut?.Invoke(this, e);
        protected virtual void OnAfterCut(NodesEventArgs e) => AfterCut?.Invoke(this, e);
        protected virtual void OnBeforePaste(PasteCancelEventArgs e) => BeforePaste?.Invoke(this, e);
        protected virtual void OnAfterPaste(PasteEventArgs e) => AfterPaste?.Invoke(this, e);
        protected virtual void OnBeforeRename(RenameCancelEventArgs e) => BeforeRename?.Invoke(this, e);
        protected virtual void OnAfterRename(RenameEventArgs e) => AfterRename?.Invoke(this, e);
        protected virtual void OnBeforeDelete(NodesCancelEventArgs e) => BeforeDelete?.Invoke(this, e);
        protected virtual void OnAfterDelete(NodesEventArgs e) => AfterDelete?.Invoke(this, e);

        #endregion

        #region Appearance

        public Color IdleBackColor { get; set; } = Color.FromArgb(20, 20, 20);
        public Color SelectedBackColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color EnabledHighlightColor { get; set; } = Color.FromArgb(0, 188, 71);
        public Color HeaderTextColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color SelectedHeaderTextColor { get; set; } = Color.FromArgb(20, 20, 20);
        public Color ItemTitleColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color IdleBorderColor { get; set; } = Color.FromArgb(60, 60, 60);
        public Color TrackColor { get; set; } = Color.FromArgb(30, 30, 30);
        public Color ThumbColor { get; set; } = Color.FromArgb(75, 75, 75);
        public Color ThumbHoverColor { get; set; } = Color.FromArgb(110, 110, 110);
        public Color DropIndicatorColor { get; set; } = Color.FromArgb(0, 188, 71);
        public Color CommonRarityColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color UncommonRarityColor { get; set; } = Color.FromArgb(76, 175, 80);
        public Color RareRarityColor { get; set; } = Color.FromArgb(52, 120, 246);
        public Color EpicRarityColor { get; set; } = Color.FromArgb(163, 73, 214);
        public Color LegendaryRarityColor { get; set; } = Color.FromArgb(240, 180, 30);

        public enum RarityDisplayMode
        {
            None,
            Background,
            BackgroundAndNames
        }

        private RarityDisplayMode _showRarityColors = RarityDisplayMode.Background;

        [Category("Appearance")]
        [DefaultValue(RarityDisplayMode.Background)]
        public RarityDisplayMode ShowRarityColors
        {
            get => _showRarityColors;
            set
            {
                if (_showRarityColors == value)
                    return;

                _showRarityColors = value;
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(64)]
        public int ItemWidth { get; set; } = 64;

        [Category("Appearance"), DefaultValue(64)]
        public int ItemHeight { get; set; } = 64;

        // Other way to call to set node width/height at once.
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ItemSize
        {
            get => ItemWidth;
            set { ItemWidth = value; ItemHeight = value; }
        }

        // Gap between a node's edge and its thumbnail.
        public const int ThumbnailInset = 6;

        // How much bigger than the standard cache size thumbnails are decoded.
        [Category("Appearance"), DefaultValue(1f)]
        public float ThumbnailDecodeScale { get; set; } = 1f;

        public void SetItemAspect(int logicalWidth, int aspectWidth, int aspectHeight)
        {
            float scale = _metricsDpi / 96f;
            int width = (int)Math.Round(logicalWidth * scale);
            int imageWidth = Math.Max(1, width - ThumbnailInset * 2);
            int imageHeight = Math.Max(1, (int)Math.Round(imageWidth * (double)aspectHeight / aspectWidth));

            ItemWidth = width;
            ItemHeight = imageHeight + ThumbnailInset * 2;

            RebuildLayout();
            Invalidate();
        }

        // False for datasets without rarity (skin packs): no rarity colors, no rarity item in the context menu, SetRarity does nothing.
        [Category("Behavior"), DefaultValue(true)]
        public bool AllowRarity { get; set; } = true;
        public int ItemPadding { get; set; } = 10;
        public int HeaderHeight { get; set; } = 30;
        public int ItemLabelHeight { get; set; } = 16;
        public int CornerRadius { get; set; } = 8;
        public int DragThreshold { get; set; } = 4;

        private const int ScrollBarWidth = 12;

        private int _metricsDpi = 96; // DPI the pixel metrics are currently expressed in.

        private void ScaleMetrics()
        {
            if (_isDesignMode || DeviceDpi == _metricsDpi)
                return;

            float factor = (float)DeviceDpi / _metricsDpi;
            _metricsDpi = DeviceDpi;
            Func<int, int> scale = v => (int)Math.Round(v * factor);

            ItemWidth = scale(ItemWidth);
            ItemHeight = scale(ItemHeight);
            ItemPadding = scale(ItemPadding);
            HeaderHeight = scale(HeaderHeight);
            ItemLabelHeight = scale(ItemLabelHeight);
            _searchBarHeight = scale(_searchBarHeight);

            // Safety net so text always fits.
            HeaderHeight = Math.Max(HeaderHeight, HeaderFont.Height + 4);
            ItemLabelHeight = Math.Max(ItemLabelHeight, ItemFont.Height);

            LayoutSearchBar();
            RebuildLayout();
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ScaleMetrics();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ScaleMetrics();
        }
        private const int MinThumbHeight = 24;

        #endregion

        #region Data

        private List<EditorCategory> _categories = new List<EditorCategory>();
        private readonly Dictionary<EditorNode, EditorCategory> _parentMap = new Dictionary<EditorNode, EditorCategory>();

        public IReadOnlyList<EditorCategory> Categories => _categories;

        #endregion

        #region Layout (virtualized row list)

        private abstract class VisualRow
        {
            public int Top;
            public int Height;
        }

        private sealed class HeaderVisualRow : VisualRow
        {
            public EditorCategory Category;
        }

        private sealed class ItemsVisualRow : VisualRow
        {
            public EditorCategory Category;
            public List<EditorNode> Items;
            public int StartIndex; // Index in the laid-out item list of the row's first item (same as Category.Items when not filtering).
        }

        private readonly List<VisualRow> _rows = new List<VisualRow>();
        private int _contentHeight;
        private int _itemsPerRow = 6;

        #endregion

        #region Selection

        private readonly List<object> _selectionOrder = new List<object>();
        private readonly HashSet<object> _selectionSet = new HashSet<object>();
        private object _shiftAnchor;

        public IReadOnlyList<object> SelectedNodes => _selectionOrder; // Selected items in the order they were selected.

        public IEnumerable<EditorNode> SelectedItems => _selectionOrder.OfType<EditorNode>();

        public IEnumerable<EditorCategory> SelectedCategories => _selectionOrder.OfType<EditorCategory>();

        public int GetSelectedNodeCount()
        {
            var covered = new HashSet<EditorNode>();

            foreach (var category in SelectedCategories)
                foreach (var item in category.Items)
                    covered.Add(item);

            foreach (var item in SelectedItems)
                covered.Add(item);

            return covered.Count;
        }

        public bool GenerateNewIdOnCopy { get; set; } = true;

        // When true, adding, pasting, or dropping a node into a collapsed category automatically expands it.
        public bool AutoExpandCategoryOnInsert { get; set; } = false;

        private bool _showItemCountInHeader = true;

        public bool ShowItemCountInHeader
        {
            get => _showItemCountInHeader;
            set
            {
                if (_showItemCountInHeader == value)
                    return;

                _showItemCountInHeader = value;
                Invalidate();
            }
        }

        [Category("Behavior"), DefaultValue(false)]
        [Description("When true, clicking nodes multiselects them without holding Ctrl.")]
        public bool MultiSelectOnClick { get; set; } = false;

        #endregion

        #region Clipboard

        // References to the actual nodes (not copies) - resolved into new
        // instances (Copy) or moved in place (Cut) once Paste runs.
        private readonly List<object> _clipboard = new List<object>();
        private bool _clipboardIsCut;

        [Category("Behavior"), DefaultValue(true)] public bool AllowCopying { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool AllowCutting { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool AllowPasting { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool AllowDeleting { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool AllowDragging { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool AllowRenaming { get; set; } = true;
        [Category("Behavior"), DefaultValue(true)] public bool ShowContextMenu { get; set; } = true;

        public bool CanCopy => AllowCopying && _selectionOrder.Count > 0;
        public bool CanCut => AllowCutting && _selectionOrder.Count > 0;
        public bool CanPaste => AllowPasting && _clipboard.Count > 0 && (_clipboardIsCut || AllowCopying);
        public bool CanDelete => AllowDeleting && _selectionOrder.Count > 0;
        public bool CanRename => AllowRenaming && _selectionOrder.Count == 1;

        // Where pasted nodes land relative to the currently selected node(s).
        public enum PastePosition
        {
            Right, // Insert pasted nodes after the current selection (default, existing behavior).
            Left   // Insert pasted nodes before the current selection.
        }

        public PastePosition PastePlacement { get; set; } = PastePosition.Right;

        #endregion

        #region Scrolling

        private int _scrollOffset;
        private bool _isDraggingThumb;
        private int _dragStartMouseY;
        private int _dragStartScrollOffset;
        private bool _thumbHot;

        #endregion

        #region Click vs. drag resolution

        private bool _pendingSelectClick;
        private object _dragCandidateNode;
        private Point _dragCandidateLocation;

        private bool _isDragging;
        private List<EditorNode> _draggedItems;
        private EditorCategory _dropTargetCategory;
        private EditorNode _dropTargetBeforeItem;

        private int _dropTargetGlobalIndex = -1; // Insertion index used by moving/copying. -1 = no target.

        private ItemsVisualRow _dropTargetVisualRow; // Caret rendered with this + dropTargetLocalSlot.

        private int _dropTargetLocalSlot; // Slot where caret renders.

        private List<EditorCategory> _draggedCategories; // Non-null while dragging one or more categories.

        private bool _categoryDropHasTarget; // True once a valid category reorder target has been resolved.

        private EditorCategory _categoryDropBeforeCategory; // The category the dragged group should land before. null appends at the end of top-level list.

        #endregion

        #region Auto-scroll while dragging

        private const int AutoScrollEdgeSize = 28;
        private const int AutoScrollMinSpeed = 4;
        private const int AutoScrollMaxSpeed = 24;

        private readonly Timer _autoScrollTimer;
        private int _autoScrollDirection;
        private Point _lastDragMouseLocation;

        #endregion

        #region Construction

        private readonly bool _isDesignMode; // Used to skip network/background-thread activity in VS designer.

        public ImageTreeView()
        {
            _isDesignMode = LicenseManager.UsageMode == LicenseUsageMode.Designtime;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);

            BackColor = IdleBackColor;
            TabStop = true;

            CreateSearchBox();

            if (!_isDesignMode)
                ImageCache.ImageLoaded += OnImageLoaded;

            _autoScrollTimer = new Timer { Interval = 40 };
            _autoScrollTimer.Tick += OnAutoScrollTick;

            // "Until viewed" mode, new items that stayed on screen for the interval are marked as seen.
            _seenTimer.Tick += OnSeenTimerTick;

            BuildContextMenu();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ImageCache.ImageLoaded -= OnImageLoaded; // Unsub from the static/shared cache event.

                _autoScrollTimer.Stop();
                _autoScrollTimer.Dispose();

                _contextMenu?.Dispose();

                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Tick -= SearchDebounceTimer_Tick;
                _searchDebounceTimer.Dispose();

                if (_searchBox != null)
                {
                    _searchBox.TextChanged -= SearchBox_TextChanged;
                    _searchBox.KeyDown -= SearchBox_KeyDown;
                    _searchBox.Font?.Dispose();
                    _searchBox.Dispose();
                    _searchBox = null;
                }

                if (_renameCommitFilter != null)
                {
                    Application.RemoveMessageFilter(_renameCommitFilter);
                    _renameCommitFilter = null;
                }

                RestoreCursorAfterRenameResize(); // Never leave the cursor suppressed past the rename itself.

                _renameTextBox?.Dispose();
                _renameFont?.Dispose();

                // Cached paint objects.
                _headerFont?.Dispose();
                _itemFont?.Dispose();
                _noResultsFont?.Dispose();
                _headerFormat?.Dispose();
                _itemLabelFormat?.Dispose();
                _noResultsFormat?.Dispose();

                _seenTimer.Stop();
                _seenTimer.Tick -= OnSeenTimerTick;
                _seenTimer.Dispose();
            }

            base.Dispose(disposing);
        }

        private void OnImageLoaded(string id)
        {
            // Can run on a background thread at any time (after control has been disposed, form closing, etc.).
            try
            {
                if (IsDisposed || Disposing)
                    return;

                if (InvokeRequired)
                {
                    if (!IsHandleCreated)
                        return;

                    BeginInvoke((Action)(() =>
                    {
                        if (!IsDisposed)
                            Invalidate();
                    }));
                }
                else
                {
                    Invalidate();
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        #endregion

        #region Loading data

        public void LoadData(IEnumerable<EditorCategory> categories)
        {
            // Replaces all data, clears selection, and rebuilds layout.
            _categories = categories as List<EditorCategory> ?? categories?.ToList() ?? new List<EditorCategory>();
            RebuildParentMap();
            ClearSelectionInternal();
            _pinnedVisible.Clear();
            _filterCollapsed.Clear();
            _scrollOffset = 0;
            RebuildLayout();
            Invalidate();
        }

        private void RebuildParentMap()
        {
            _parentMap.Clear();
            foreach (var category in _categories)
                foreach (var item in category.Items)
                    _parentMap[item] = category;
        }

        #endregion

        #region Search bar

        public enum SearchBarMode
        {
            None,
            Passive,
            Active
        }

        private const int SearchFieldMargin = 6;
        private const int SearchFieldPadding = 8;
        private const int SearchArrowWidth = 26;

        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private static readonly Regex TrailingCountRegex = new Regex(@"\s*\(\d+\)\s*$", RegexOptions.Compiled);

        private SearchBarMode _searchMode = SearchBarMode.None;
        private TextBox _searchBox;
        private bool _searchArrowHot;
        private string _searchPlaceholder = "Search...";
        private int _searchBarHeight = 34;

        private string _appliedSearch = string.Empty; // Empty = no search filter.

        // Debounce for searching for fast typing
        private readonly Timer _searchDebounceTimer = new Timer();
        private int _searchDebounceMs = 175;

        private sealed class FilterResult
        {
            public bool Visible;
            public List<EditorNode> Items;
            private HashSet<EditorNode> _set;

            public bool Contains(EditorNode item)
            {
                if (_set == null)
                    _set = new HashSet<EditorNode>(Items);

                return _set.Contains(item);
            }
        }

        private readonly Dictionary<EditorCategory, FilterResult> _filterCache = new Dictionary<EditorCategory, FilterResult>();

        // Nodes added/changed during a search stay visible until search changes.
        private readonly HashSet<object> _pinnedVisible = new HashSet<object>();

        // While filtering, expand/collapse is tracked here instead of in Category.IsExpanded, so searching never changes the saved data.
        private readonly HashSet<EditorCategory> _filterCollapsed = new HashSet<EditorCategory>();

        private Color _searchBarBackColor = Color.FromArgb(30, 30, 30);
        private Color _searchBarTextColor = Color.FromArgb(153, 153, 153);

        public Color SearchBarBackColor
        {
            get => _searchBarBackColor;
            set { _searchBarBackColor = value; UpdateSearchBoxColors(); Invalidate(); }
        }

        public Color SearchBarTextColor
        {
            get => _searchBarTextColor;
            set { _searchBarTextColor = value; UpdateSearchBoxColors(); Invalidate(); }
        }

        public Color SearchBarBorderColor { get; set; } = Color.FromArgb(60, 60, 60);
        public Color SearchBarIconColor { get; set; } = Color.FromArgb(153, 153, 153);

        [Category("Behavior"), DefaultValue(SearchBarMode.None)]
        [Description("None = no search bar. Passive = search on Enter or arrow click. Active = search as the user types.")]
        public SearchBarMode SearchMode
        {
            get => _searchMode;
            set
            {
                if (_searchMode == value)
                    return;

                _searchMode = value;
                _searchBox.Visible = value != SearchBarMode.None;
                _searchArrowHot = false;

                if (value == SearchBarMode.None)
                {
                    _searchBox.Text = string.Empty;
                    ApplySearchFilter(string.Empty);
                }
                else if (value == SearchBarMode.Active)
                {
                    ApplySearchFilter(_searchBox.Text); // Text typed while Passive becomes live.
                }

                LayoutSearchBar();
                RebuildLayout();
                Invalidate();
            }
        }

        [Category("Behavior"), DefaultValue(120)]
        [Description("Active search only: how long typing must pause (milliseconds) before the search runs. 0 searches on every keystroke.")]
        public int SearchDebounceMilliseconds
        {
            get => _searchDebounceMs;
            set
            {
                _searchDebounceMs = Math.Max(0, value);
                if (_searchDebounceMs > 0)
                    _searchDebounceTimer.Interval = _searchDebounceMs;
            }
        }

        [Category("Appearance"), DefaultValue(34)]
        public int SearchBarHeight
        {
            get => _searchBarHeight;
            set
            {
                value = Math.Max(20, value);
                if (_searchBarHeight == value)
                    return;

                _searchBarHeight = value;
                LayoutSearchBar();
                RebuildLayout();
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue("Search...")]
        public string SearchPlaceholderText
        {
            get => _searchPlaceholder;
            set
            {
                _searchPlaceholder = value ?? string.Empty;
                ApplySearchPlaceholder();
            }
        }

        // Text currently in the search box, setting it applies search immediately.
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText
        {
            get => _searchBox.Text;
            set
            {
                _searchBox.Text = value ?? string.Empty;

                if (_searchMode != SearchBarMode.None)
                    ApplySearchFilter(_searchBox.Text);
            }
        }

        [Browsable(false)]
        public bool IsFiltering => _appliedSearch.Length > 0;

        // Runs search with whatever is currently typed (through Enter key in Passive mode).
        public void ApplySearch()
        {
            if (_searchMode != SearchBarMode.None)
                ApplySearchFilter(_searchBox.Text);
        }

        public void ClearSearch()
        {
            _searchBox.Text = string.Empty;
            ApplySearchFilter(string.Empty);
        }

        private bool SearchBarVisible => _searchMode != SearchBarMode.None;

        private int ViewTop => SearchBarVisible ? _searchBarHeight : 0; // Top of the scrolling area, below search bar.

        private int ViewHeight => Math.Max(0, ClientSize.Height - ViewTop);

        private Point ToViewport(Point controlPoint) => new Point(controlPoint.X, controlPoint.Y - ViewTop);

        private Rectangle GetSearchFieldRect() =>
            new Rectangle(SearchFieldMargin, SearchFieldMargin, Math.Max(0, ClientSize.Width - SearchFieldMargin * 2), Math.Max(0, _searchBarHeight - SearchFieldMargin * 2));

        private Rectangle GetSearchArrowRect()
        {
            if (_searchMode != SearchBarMode.Passive)
                return Rectangle.Empty;

            var field = GetSearchFieldRect();
            return new Rectangle(field.Right - SearchArrowWidth, field.Top, SearchArrowWidth, field.Height);
        }

        private void CreateSearchBox()
        {
            _searchBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9f),
                Visible = false,
                TabStop = true
            };

            _searchDebounceTimer.Interval = Math.Max(1, _searchDebounceMs);
            _searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            _searchBox.TextChanged += SearchBox_TextChanged;
            _searchBox.KeyDown += SearchBox_KeyDown;
            _searchBox.HandleCreated += (s, e) => ApplySearchPlaceholder();
            _searchBox.GotFocus += (s, e) => InvalidateSearchBar();
            _searchBox.LostFocus += (s, e) => InvalidateSearchBar();

            Controls.Add(_searchBox);
            UpdateSearchBoxColors();
            LayoutSearchBar();
        }

        private void UpdateSearchBoxColors()
        {
            if (_searchBox == null)
                return;

            _searchBox.BackColor = SearchBarBackColor;
            _searchBox.ForeColor = SearchBarTextColor;
        }

        private void ApplySearchPlaceholder()
        {
            if (_searchBox == null || !_searchBox.IsHandleCreated)
                return;

            try
            {
                SendMessage(_searchBox.Handle, EM_SETCUEBANNER, new IntPtr(1), _searchPlaceholder); // 1 = keep showing while focused.
            }
            catch (EntryPointNotFoundException) { } // Not on Windows, placeholder is cosmetic only.
            catch (DllNotFoundException) { }
        }

        private void InvalidateSearchBar()
        {
            if (SearchBarVisible)
                Invalidate(new Rectangle(0, 0, ClientSize.Width, _searchBarHeight));
        }

        private void LayoutSearchBar()
        {
            if (_searchBox == null)
                return;

            var field = GetSearchFieldRect();
            int right = field.Right - SearchFieldPadding - (_searchMode == SearchBarMode.Passive ? SearchArrowWidth : 0);
            int left = field.Left + SearchFieldPadding;
            int width = Math.Max(10, right - left);

            _searchBox.Width = width;
            _searchBox.Location = new Point(left, field.Top + Math.Max(0, (field.Height - _searchBox.Height) / 2));
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            if (_searchMode != SearchBarMode.Active)
                return;

            if (_searchDebounceMs <= 0)
            {
                ApplySearchFilter(_searchBox.Text);
                return;
            }

            _searchDebounceTimer.Stop(); // Restart, search only runs once typing pauses.
            _searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();

            if (_searchMode == SearchBarMode.Active && _searchBox != null)
                ApplySearchFilter(_searchBox.Text);
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Otherwise it dings.
                ApplySearch();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                ClearSearch();
            }
        }

        private void HandleSearchBarMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (GetSearchArrowRect().Contains(e.Location))
            {
                ApplySearch();
                return;
            }

            if (GetSearchFieldRect().Contains(e.Location))
                _searchBox.Focus();
        }

        private void DrawSearchBar(Graphics g)
        {
            using (var barBrush = new SolidBrush(IdleBackColor))
                g.FillRectangle(barBrush, 0, 0, ClientSize.Width, _searchBarHeight);

            var field = GetSearchFieldRect();
            if (field.Width <= 0 || field.Height <= 0)
                return;

            using (var path = RoundedRect(field, Math.Min(CornerRadius, field.Height / 2)))
            {
                using (var fieldBrush = new SolidBrush(SearchBarBackColor))
                    g.FillPath(fieldBrush, path);

                Color border = _searchBox.Focused ? EnabledHighlightColor : SearchBarBorderColor;
                using (var pen = new Pen(border, 1f))
                    g.DrawPath(pen, path);
            }

            var arrow = GetSearchArrowRect();
            if (!arrow.IsEmpty)
            {
                Color iconColor = _searchArrowHot ? EnabledHighlightColor : SearchBarIconColor;
                int cx = arrow.X + arrow.Width / 2;
                int cy = arrow.Y + arrow.Height / 2;

                using (var pen = new Pen(iconColor, 1.75f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    g.DrawLine(pen, cx - 6, cy, cx + 6, cy);
                    g.DrawLines(pen, new[] { new Point(cx + 1, cy - 5), new Point(cx + 6, cy), new Point(cx + 1, cy + 5) });
                }
            }
        }

        // Fonts and StringFormats used by OnPaint. Created once on first use and reused.
        private Font _headerFont;
        private Font _itemFont;
        private Font _noResultsFont;
        private StringFormat _headerFormat;
        private StringFormat _itemLabelFormat;
        private StringFormat _noResultsFormat;

        private Font HeaderFont =>
            _headerFont ?? (_headerFont = new Font("Segoe UI", 10f, FontStyle.Bold));

        private Font ItemFont =>
            _itemFont ?? (_itemFont = new Font("Segoe UI", 7.5f));

        private Font NoResultsFont =>
            _noResultsFont ?? (_noResultsFont = new Font("Segoe UI", 9f));

        private StringFormat HeaderFormat =>
            _headerFormat ?? (_headerFormat = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            });

        private StringFormat ItemLabelFormat =>
            _itemLabelFormat ?? (_itemLabelFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            });

        private StringFormat NoResultsFormat =>
            _noResultsFormat ?? (_noResultsFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near
            });

        private void DrawNoResults(Graphics g)
        {
            using (var brush = new SolidBrush(SearchBarTextColor))
            {
                var rect = new RectangleF(0, 16, ClientSize.Width - ScrollBarWidth, 24);
                g.DrawString("No results", NoResultsFont, brush, rect, NoResultsFormat);
            }
        }

        private void ApplySearchFilter(string text)
        {
            _searchDebounceTimer.Stop(); // Any applied search supersedes a pending one.

            string term = (text ?? string.Empty).Trim();

            if (string.Equals(term, _appliedSearch, StringComparison.Ordinal))
                return;

            CommitRename(); // Node being renamed may disappear.

            _appliedSearch = term;
            _pinnedVisible.Clear();
            _filterCollapsed.Clear();
            _scrollOffset = 0;

            RebuildLayout(); // Also computes the match results that the checks below reuse.

            bool selectionChanged = false; // Deselect nodes hidden from search.
            var hidden = _selectionOrder.Where(n => !IsNodeVisibleUnderFilter(n)).ToList();
            if (hidden.Count > 0 && !MultiSelectOnClick)
            {
                foreach (var node in hidden)
                    _selectionSet.Remove(node);

                _selectionOrder.RemoveAll(n => !_selectionSet.Contains(n));
                selectionChanged = true;
            }

            if (_shiftAnchor != null && !IsNodeVisibleUnderFilter(_shiftAnchor))
                _shiftAnchor = null;

            Invalidate();

            if (selectionChanged)
                SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private bool CategoryNameMatches(EditorCategory category)
        {
            string name = category.Name?.Trim() ?? string.Empty;

            if (string.Equals(name, _appliedSearch, StringComparison.OrdinalIgnoreCase))
                return true;

            string withoutCount = TrailingCountRegex.Replace(name, string.Empty).Trim();
            return string.Equals(withoutCount, _appliedSearch, StringComparison.OrdinalIgnoreCase);
        }

        private bool ItemMatches(EditorNode item)
        {
            return item.Title != null && item.Title.IndexOf(_appliedSearch, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Returns the items of a category to lay out, shows category if full name is typed.
        private List<EditorNode> GetVisibleItems(EditorCategory category, out bool categoryVisible)
        {
            if (!IsFiltering)
            {
                categoryVisible = true;
                return category.Items;
            }

            var result = GetFilterResult(category);
            categoryVisible = result.Visible;
            return result.Items;
        }

        private FilterResult GetFilterResult(EditorCategory category)
        {
            if (!_filterCache.TryGetValue(category, out var result))
            {
                result = ComputeFilterResult(category);
                _filterCache[category] = result;
            }

            return result;
        }

        private FilterResult ComputeFilterResult(EditorCategory category)
        {
            if (CategoryNameMatches(category) || _pinnedVisible.Contains(category))
                return new FilterResult { Visible = true, Items = category.Items };

            var matches = category.Items.Where(i => ItemMatches(i) || _pinnedVisible.Contains(i)).ToList();
            return new FilterResult { Visible = matches.Count > 0, Items = matches };
        }

        private bool IsNodeVisibleUnderFilter(object node)
        {
            if (!IsFiltering)
                return true;

            if (node is EditorCategory category)
                return GetFilterResult(category).Visible;

            if (node is EditorNode item && _parentMap.TryGetValue(item, out var owner))
                return GetFilterResult(owner).Contains(item);

            return false;
        }

        private bool IsCategoryExpanded(EditorCategory category)
        {
            return IsFiltering ? !_filterCollapsed.Contains(category) : category.IsExpanded;
        }

        private void PinVisible(IEnumerable<object> nodes)
        {
            if (!IsFiltering)
                return;

            foreach (var node in nodes)
                if (node != null)
                    _pinnedVisible.Add(node);
        }

        private void PinVisible(object node)
        {
            if (IsFiltering && node != null)
                _pinnedVisible.Add(node);
        }

        #endregion

        #region Layout building

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutSearchBar();
            RebuildLayout();
            RepositionRenameBoxIfActive();
            Invalidate();
        }

        private void RebuildLayout()
        {
            _rows.Clear();
            _filterCache.Clear(); // Data or the search text may have changed, results are recomputed lazily.

            int usableWidth = Math.Max(ClientSize.Width - ScrollBarWidth, ItemWidth + ItemPadding * 2);
            int cellStride = ItemWidth + ItemPadding;
            _itemsPerRow = Math.Max(1, usableWidth / cellStride);

            int y = 0;

            foreach (var category in _categories)
            {
                var items = GetVisibleItems(category, out bool categoryVisible);
                if (!categoryVisible)
                    continue;

                _rows.Add(new HeaderVisualRow { Category = category, Top = y, Height = HeaderHeight });
                y += HeaderHeight;

                if (IsCategoryExpanded(category))
                {
                    for (int i = 0; i < items.Count; i += _itemsPerRow)
                    {
                        int count = Math.Min(_itemsPerRow, items.Count - i);
                        int rowHeight = ItemHeight + ItemLabelHeight + ItemPadding;

                        _rows.Add(new ItemsVisualRow
                        {
                            Category = category,
                            Items = items.GetRange(i, count),
                            StartIndex = i,
                            Top = y,
                            Height = rowHeight
                        });

                        y += rowHeight;
                    }
                }
            }

            _contentHeight = y;
            ClampScrollOffset();
        }

        private void ClampScrollOffset()
        {
            int maxScroll = Math.Max(0, _contentHeight - ViewHeight);
            if (_scrollOffset > maxScroll) _scrollOffset = maxScroll;
            if (_scrollOffset < 0) _scrollOffset = 0;
        }

        // Scroll into view when a node operation takes place.
        private void ScrollNodeIntoView(object node)
        {
            if (TryGetNodeVerticalBounds(node, out int top, out int bottom))
                ScrollRangeIntoView(top, bottom);
        }

        // Same as above but for multiple nodes.
        private void ScrollNodesIntoView(IEnumerable<object> nodes)
        {
            int? minTop = null;
            int? maxBottom = null;

            foreach (var node in nodes)
            {
                if (!TryGetNodeVerticalBounds(node, out int top, out int bottom))
                    continue;

                minTop = minTop.HasValue ? Math.Min(minTop.Value, top) : top;
                maxBottom = maxBottom.HasValue ? Math.Max(maxBottom.Value, bottom) : bottom;
            }

            if (minTop.HasValue)
                ScrollRangeIntoView(minTop.Value, maxBottom.Value);
        }

        private void ScrollRangeIntoView(int top, int bottom)
        {
            int viewportHeight = ViewHeight;

            if (bottom - top > viewportHeight)
                _scrollOffset = top; // Anchors to top if range is taller than viewport.
            else if (bottom > _scrollOffset + viewportHeight)
                _scrollOffset = bottom - viewportHeight; // Off the bottom - scroll down.
            else if (top < _scrollOffset)
                _scrollOffset = top; // Off the top - scroll up.
            else
                return; // Already fully visible.

            ClampScrollOffset();
        }

        private bool TryGetNodeVerticalBounds(object node, out int top, out int bottom)
        {
            foreach (var row in _rows)
            {
                if (row is HeaderVisualRow headerRow && headerRow.Category == node)
                {
                    top = row.Top;
                    bottom = row.Top + row.Height;
                    return true;
                }

                if (row is ItemsVisualRow itemsRow && node is EditorNode item && itemsRow.Items.Contains(item))
                {
                    top = row.Top;
                    bottom = row.Top + row.Height;
                    return true;
                }
            }

            top = 0;
            bottom = 0;
            return false;
        }

        // Binary search for the row (if any) whose vertical span contains content-space y.
        private int FindRowIndexAtY(int y)
        {
            int lo = 0, hi = _rows.Count - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                var row = _rows[mid];
                if (y < row.Top) hi = mid - 1;
                else if (y >= row.Top + row.Height) lo = mid + 1;
                else return mid;
            }
            return -1;
        }

        // Binary search for the first row that is partially at current scroll offset.
        private int FindFirstVisibleRowIndex()
        {
            int lo = 0, hi = _rows.Count - 1, answer = _rows.Count;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                if (_rows[mid].Top + _rows[mid].Height > _scrollOffset) { answer = mid; hi = mid - 1; }
                else lo = mid + 1;
            }
            return answer;
        }

        #endregion

        #region Hit testing

        private struct HitResult
        {
            public object Node;
            public bool OnHeaderArrow;
            public bool OnHeaderIndicator;
        }

        private const int HeaderIndicatorRightMargin = 10; // Right margin (pixels) between the enabled/disabled indicator dot and scrollbar.

        private const int HeaderIndicatorSize = 10; // Diameter (pixels) of enabled/disabled indicator dot.

        private const int HeaderTextStartX = 28; // Left edge (pixels) where header's text label starts (just after the arrow).

        private int GetHeaderIndicatorX() // Left edge, in pixels, of the header's enabled/disabled indicator dot.
        {
            int rowWidth = ClientSize.Width - ScrollBarWidth;
            return rowWidth - HeaderIndicatorSize - HeaderIndicatorRightMargin;
        }

        private HitResult HitTest(Point location)
        {
            var result = new HitResult();
            if (location.X >= ClientSize.Width - ScrollBarWidth)
                return result;

            int rowIndex = FindRowIndexAtY(location.Y + _scrollOffset);
            if (rowIndex < 0)
                return result;

            var row = _rows[rowIndex];

            if (row is HeaderVisualRow header)
            {
                int indicatorX = GetHeaderIndicatorX();
                result.Node = header.Category;
                result.OnHeaderArrow = location.X >= 4 && location.X <= 24;
                result.OnHeaderIndicator = location.X >= indicatorX - 4 && location.X <= indicatorX + HeaderIndicatorSize + 4;
                return result;
            }

            if (row is ItemsVisualRow itemsRow)
            {
                int cellStride = ItemWidth + ItemPadding;
                int localX = location.X - ItemPadding;
                if (localX < 0) return result;

                int column = localX / cellStride;
                if (column < 0 || column >= itemsRow.Items.Count) return result;

                int cellLeft = ItemPadding + column * cellStride;
                if (location.X < cellLeft || location.X > cellLeft + ItemWidth) return result; // Gap between cells.

                result.Node = itemsRow.Items[column];
            }

            return result;
        }

        #endregion

        #region Painting

        protected override void OnPaint(PaintEventArgs e)
        {
            _visibleNew.Clear();
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(IdleBackColor);

            // Rows shifted below the search bar if enabled.
            var state = g.Save();
            g.SetClip(new Rectangle(0, ViewTop, ClientSize.Width, ViewHeight));
            g.TranslateTransform(0, ViewTop);

            if (_rows.Count > 0)
            {
                int firstIndex = FindFirstVisibleRowIndex();
                int viewBottom = _scrollOffset + ViewHeight;

                for (int i = firstIndex; i < _rows.Count; i++)
                {
                    var row = _rows[i];
                    if (row.Top >= viewBottom)
                        break;

                    int drawTop = row.Top - _scrollOffset;

                    if (row is HeaderVisualRow header)
                        DrawHeaderRow(g, header, drawTop);
                    else if (row is ItemsVisualRow itemsRow)
                        DrawItemsRow(g, itemsRow, drawTop);

                    bool isLastRow = i == _rows.Count - 1;
                    if (isLastRow && _isDragging && _draggedCategories != null && _categoryDropHasTarget && _categoryDropBeforeCategory == null)
                        DrawCategoryDropLine(g, drawTop + row.Height);
                }
            }
            else if (IsFiltering)
            {
                DrawNoResults(g);
            }

            g.Restore(state);

            DrawScrollBar(g);

            if (SearchBarVisible)
                DrawSearchBar(g);

            if (_visibleNew.Count > 0 && !_seenTimer.Enabled) _seenTimer.Start();
        }

        private void DrawHeaderRow(Graphics g, HeaderVisualRow row, int drawTop)
        {
            var category = row.Category;
            bool selected = _selectionSet.Contains(category);
            bool beingDragged = _isDragging && _draggedCategories != null && _draggedCategories.Contains(category);
            int rowWidth = ClientSize.Width - ScrollBarWidth;

            using (var bgBrush = new SolidBrush(selected ? SelectedBackColor : IdleBackColor))
                g.FillRectangle(bgBrush, 0, drawTop, rowWidth, row.Height);

            if (beingDragged || (_clipboardIsCut && _clipboard.Contains(category)))
            {
                using (var fadeBrush = new SolidBrush(Color.FromArgb(140, IdleBackColor)))
                    g.FillRectangle(fadeBrush, 0, drawTop, rowWidth, row.Height);
            }

            const int arrowSize = 8;
            const int arrowX = 10;
            int arrowY = drawTop + row.Height / 2;

            using (var arrowBrush = new SolidBrush(selected ? SelectedHeaderTextColor : HeaderTextColor))
            {
                Point[] points = IsCategoryExpanded(category)
                    ? new[]
                    {
                        new Point(arrowX, arrowY - arrowSize / 2),
                        new Point(arrowX + arrowSize, arrowY - arrowSize / 2),
                        new Point(arrowX + arrowSize / 2, arrowY + arrowSize / 2)
                    }
                    : new[]
                    {
                        new Point(arrowX, arrowY - arrowSize / 2),
                        new Point(arrowX, arrowY + arrowSize / 2),
                        new Point(arrowX + arrowSize, arrowY)
                    };

                g.FillPolygon(arrowBrush, points);
            }

            int enabledCount = category.Items.Count(i => i.IsEnabled);
            int totalCount = category.Items.Count;
            int indicatorX = GetHeaderIndicatorX();
            int indicatorY = arrowY - HeaderIndicatorSize / 2;
            var indicatorRect = new Rectangle(indicatorX, indicatorY, HeaderIndicatorSize, HeaderIndicatorSize);

            if (totalCount > 0 && enabledCount == totalCount)
            {
                // All children enabled = solid dot.
                using (var brush = new SolidBrush(EnabledHighlightColor))
                    g.FillEllipse(brush, indicatorRect);
            }
            else if (enabledCount > 0)
            {
                // Some children enabled = hollow ring.
                using (var pen = new Pen(EnabledHighlightColor, 2f))
                    g.DrawEllipse(pen, indicatorRect);
            }
            // No children enabled = no indicator drawn.

            string label = _showItemCountInHeader
                ? $"{category.Name} ({category.Items.Count})"
                : category.Name;
            using (var textBrush = new SolidBrush(selected ? SelectedHeaderTextColor : HeaderTextColor))
            {
                int textWidth = Math.Max(0, indicatorX - HeaderTextStartX - 8);
                var textRect = new RectangleF(HeaderTextStartX, drawTop, textWidth, row.Height);
                g.DrawString(label, HeaderFont, textBrush, textRect, HeaderFormat);
            }

            if (_isDragging && _draggedItems != null && _dropTargetCategory == category && _dropTargetBeforeItem == null)
            {
                using (var pen = new Pen(DropIndicatorColor, 2f))
                    g.DrawRectangle(pen, 1, drawTop + 1, rowWidth - 2, row.Height - 2);
            }

            if (_isDragging && _draggedCategories != null && _categoryDropHasTarget && _categoryDropBeforeCategory == category)
                DrawCategoryDropLine(g, drawTop);
        }

        private void DrawItemsRow(Graphics g, ItemsVisualRow row, int drawTop)
        {
            int x = ItemPadding;
            int cellStride = ItemWidth + ItemPadding;

            // Reference equality (visually) on the exact row that was hovered
            // Used mainly for end/start of rows.
            bool showCaretInThisRow = _isDragging && _dropTargetVisualRow == row;

            for (int i = 0; i < row.Items.Count; i++)
            {
                if (showCaretInThisRow && _dropTargetLocalSlot == i)
                    DrawInsertionCaret(g, x, drawTop);

                DrawItemCell(g, row.Items[i], x, drawTop);
                x += cellStride;
            }

            if (showCaretInThisRow && _dropTargetLocalSlot == row.Items.Count)
                DrawInsertionCaret(g, x, drawTop);

            if (_isDragging && _draggedCategories != null && _draggedCategories.Contains(row.Category))
            {
                int rowWidth = ClientSize.Width - ScrollBarWidth;
                using (var fadeBrush = new SolidBrush(Color.FromArgb(140, IdleBackColor)))
                    g.FillRectangle(fadeBrush, 0, drawTop, rowWidth, row.Height);
            }
        }

        private void DrawInsertionCaret(Graphics g, int x, int y)
        {
            using (var pen = new Pen(DropIndicatorColor, 3f))
                g.DrawLine(pen, x - ItemPadding / 2, y, x - ItemPadding / 2, y + ItemHeight);
        }

        // Horizontal line marking where a dragged category will land.
        private void DrawCategoryDropLine(Graphics g, int y)
        {
            int width = ClientSize.Width - ScrollBarWidth;
            using (var pen = new Pen(DropIndicatorColor, 3f))
                g.DrawLine(pen, 0, y, width, y);
        }

        private void DrawItemCell(Graphics g, EditorNode item, int x, int y)
        {
            bool selected = _selectionSet.Contains(item);
            bool beingDragged = _isDragging && _draggedItems != null && _draggedItems.Contains(item);
            var cellRect = new Rectangle(x, y, ItemWidth, ItemHeight);
            bool hasRarity = TryGetRarityColor(item.Rarity, out Color rarityColor);

            using (var path = RoundedRect(cellRect, CornerRadius))
            {
                // Background of node color, determined based on enabled, selected, or idle.
                Color backgroundColor;

                if (selected)
                    backgroundColor = item.IsEnabled ? EnabledHighlightColor : (hasRarity ? rarityColor : SelectedBackColor);
                else
                    backgroundColor = hasRarity ? Blend(IdleBackColor, rarityColor, 0.30f) : IdleBackColor;

                using (var bgBrush = new SolidBrush(backgroundColor))
                    g.FillPath(bgBrush, path);

                if (!selected)
                {
                    Color borderColor = item.IsEnabled ? EnabledHighlightColor : (hasRarity ? rarityColor : IdleBorderColor);
                    float borderWidth = item.IsEnabled ? 2f : 1f; // Border grows to 2px if node is enabled.

                    if (!item.IsEnabled && !hasRarity)
                    {
                        var crispBounds = new RectangleF(cellRect.X + 0.5f, cellRect.Y + 0.5f, cellRect.Width - 1, cellRect.Height - 1);
                        using (var crispPath = RoundedRect(crispBounds, CornerRadius))
                        using (var pen = new Pen(borderColor, borderWidth))
                            g.DrawPath(pen, crispPath);
                    }
                    else
                    {
                        using (var pen = new Pen(borderColor, borderWidth))
                            g.DrawPath(pen, path);
                    }
                }

                if (beingDragged || (_clipboardIsCut && _clipboard.Contains(item)))
                {
                    // "Ghost" look for items currently being dragged or Cut. Reuses the cell's path.
                    using (var fadeBrush = new SolidBrush(Color.FromArgb(140, IdleBackColor)))
                        g.FillPath(fadeBrush, path);
                }
            }

            const int inset = ThumbnailInset;
            var imageRect = new Rectangle(x + inset, y + inset, ItemWidth - inset * 2, ItemHeight - inset * 2);

            if (_isDesignMode)
            {
                // Ignores thumbnail cache in VS design mode using a placeholder.
                DrawPlaceholderThumbnail(g, imageRect);
            }
            else
            {
                if (!ImageCache.TryDraw(g, item.Id, imageRect))
                    ImageCache.RequestLoad(item.Id, item.ThumbnailUrl, ThumbnailDecodeScale);
            }

            using (var brush = new SolidBrush(
                hasRarity && _showRarityColors == RarityDisplayMode.BackgroundAndNames ? rarityColor : ItemTitleColor))
            {
                var labelRect = new RectangleF(x - 4, y + ItemHeight + 2, ItemWidth + 8, ItemLabelHeight);
                g.DrawString(item.Title, ItemFont, brush, labelRect, ItemLabelFormat);
            }

            if (item.IsNew && NewMarker != NewMarkerMode.Off)
            {
                DrawNewMarker(g, x, y);
                if (NewMarker == NewMarkerMode.UntilViewed)
                    _visibleNew.Add(item);
            }
        }

        // Gets the display color for a rarity, false if none or rarity is turned off.
        private bool TryGetRarityColor(ItemRarity rarity, out Color color)
        {
            color = Color.Empty;

            if (!AllowRarity || _showRarityColors == RarityDisplayMode.None)
                return false;

            switch (rarity)
            {
                case ItemRarity.Common: color = CommonRarityColor; return true;
                case ItemRarity.Uncommon: color = UncommonRarityColor; return true;
                case ItemRarity.Rare: color = RareRarityColor; return true;
                case ItemRarity.Epic: color = EpicRarityColor; return true;
                case ItemRarity.Legendary: color = LegendaryRarityColor; return true;
                default: return false;
            }
        }

        // Mixes "amount" (0-1) of "top" over "baseColor".
        private static Color Blend(Color baseColor, Color top, float amount)
        {
            return Color.FromArgb(
                (int)(baseColor.R + (top.R - baseColor.R) * amount),
                (int)(baseColor.G + (top.G - baseColor.G) * amount),
                (int)(baseColor.B + (top.B - baseColor.B) * amount));
        }

        private static GraphicsPath RoundedRect(RectangleF bounds, int radius)
        {
            float diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Placeholder thumbnails for VS designer.
        private static void DrawPlaceholderThumbnail(Graphics g, Rectangle rect)
        {
            var glyphColor = Color.FromArgb(90, 90, 90);

            using (var pen = new Pen(glyphColor, 1.5f))
            {
                g.DrawRectangle(pen, rect);

                var points = new[]
                {
                    new Point(rect.Left + 3, rect.Bottom - 3),
                    new Point(rect.Left + rect.Width / 3, rect.Top + rect.Height / 3),
                    new Point(rect.Left + rect.Width * 2 / 3, rect.Bottom - rect.Height / 3),
                    new Point(rect.Right - 3, rect.Bottom - 3)
                };
                g.DrawLines(pen, points);
            }

            using (var brush = new SolidBrush(glyphColor))
            {
                int sunSize = Math.Max(4, rect.Width / 6);
                g.FillEllipse(brush, rect.Right - sunSize - 4, rect.Top + 4, sunSize, sunSize);
            }
        }
        private void DrawNewMarker(Graphics g, int x, int y)
        {
            const int half = 5;
            int cx = x + ItemWidth - 9, cy = y + 9;
            var points = new[]
            {
                new Point(cx, cy - half), new Point(cx + half, cy),
                new Point(cx, cy + half), new Point(cx - half, cy)
            };
            using (var fill = new SolidBrush(EnabledHighlightColor))
            using (var outline = new Pen(IdleBackColor, 1.5f))
            {
                g.FillPolygon(fill, points);
                g.DrawPolygon(outline, points);
            }
        }

        #endregion

        #region Custom scrollbar

        private Rectangle GetTrackRect() => new Rectangle(ClientSize.Width - ScrollBarWidth, ViewTop, ScrollBarWidth, ViewHeight);

        private Rectangle GetThumbRect()
        {
            var track = GetTrackRect();
            if (_contentHeight <= ViewHeight)
                return Rectangle.Empty;

            double visibleRatio = (double)ViewHeight / _contentHeight;
            int thumbHeight = Math.Max(MinThumbHeight, (int)(track.Height * visibleRatio));

            int scrollRange = Math.Max(1, _contentHeight - ViewHeight);
            double scrollRatio = (double)_scrollOffset / scrollRange;
            int thumbTop = track.Y + (int)(scrollRatio * (track.Height - thumbHeight));

            return new Rectangle(track.X + 2, thumbTop, track.Width - 4, thumbHeight);
        }

        private void DrawScrollBar(Graphics g)
        {
            var track = GetTrackRect();
            using (var trackBrush = new SolidBrush(TrackColor))
                g.FillRectangle(trackBrush, track);

            var thumb = GetThumbRect();
            if (thumb.IsEmpty)
                return;

            using (var thumbBrush = new SolidBrush(_thumbHot || _isDraggingThumb ? ThumbHoverColor : ThumbColor))
            using (var path = RoundedRect(thumb, 4))
                g.FillPath(thumbBrush, path);
        }

        #endregion

        #region Mouse / keyboard input

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            // User clicked off app, finishes rename.
            if (_renameTextBox != null)
                CommitRename();

            if (SearchBarVisible && e.Y < ViewTop)
            {
                HandleSearchBarMouseDown(e);
                return;
            }

            Focus();

            if (e.Button == MouseButtons.Right)
            {
                HandleRightClick(e.Location);
                return;
            }

            if (e.Button != MouseButtons.Left)
                return;

            var thumb = GetThumbRect();
            if (!thumb.IsEmpty && thumb.Contains(e.Location))
            {
                _isDraggingThumb = true;
                _dragStartMouseY = e.Y;
                _dragStartScrollOffset = _scrollOffset;
                return;
            }

            if (e.X >= ClientSize.Width - ScrollBarWidth)
            {
                if (e.Y < GetThumbRect().Top) ScrollByPixels(-ViewHeight);
                else ScrollByPixels(ViewHeight);
                return;
            }

            var hit = HitTest(ToViewport(e.Location));

            if (NewMarker == NewMarkerMode.UntilClicked && hit.Node is EditorNode clickedItem)
                MarkSeen(new[] { clickedItem });

            if (hit.Node is EditorCategory hitCategory)
            {

                if (hit.OnHeaderArrow)
                {
                    ToggleCategoryExpansion(hitCategory);
                    return;
                }

                // Can uncomment to allow for the enabled indicator to also be used as a means of enabling all nodes in a category.
                /*if (hit.OnHeaderIndicator)
                {
                    ToggleCategoryEnabledState(hitCategory);
                    return;
                }*/
            }

            if (hit.Node == null)
            {
                if (!MultiSelectOnClick) // Doesn't deselect everything when clicking empty space if multiselect is default.
                    ClearSelection();

                return;
            }

            bool shift = (ModifierKeys & Keys.Shift) == Keys.Shift;

            // Both items and category headers can be dragged, dragging disabled whens searching.
            bool isDraggableCandidate = AllowDragging && !IsFiltering && (hit.Node is EditorNode || hit.Node is EditorCategory);

            if (isDraggableCandidate && _selectionSet.Contains(hit.Node) && !shift)
            {
                // Defers click's effect on selection until MouseUp rather than applying immediately.
                _pendingSelectClick = true;
            }
            else
            {
                SelectNode(hit.Node);
            }

            if (isDraggableCandidate)
            {
                _dragCandidateNode = hit.Node;
                _dragCandidateLocation = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_isDraggingThumb)
            {
                var track = GetTrackRect();
                var thumb = GetThumbRect();
                int trackRange = Math.Max(1, track.Height - thumb.Height);
                int scrollRange = Math.Max(1, _contentHeight - ViewHeight);

                int deltaPixels = e.Y - _dragStartMouseY;
                _scrollOffset = _dragStartScrollOffset + (int)(deltaPixels * ((double)scrollRange / trackRange));
                ClampScrollOffset();
                CommitRename(); // Scrolling ends renames.
                Invalidate();
                return;
            }

            if (_isDragging)
            {
                _lastDragMouseLocation = ToViewport(e.Location);
                UpdateActiveDropTarget(_lastDragMouseLocation);
                UpdateAutoScroll(_lastDragMouseLocation);
                Invalidate();
                return;
            }

            if (_dragCandidateNode != null)
            {
                int dx = e.X - _dragCandidateLocation.X;
                int dy = e.Y - _dragCandidateLocation.Y;
                if (Math.Abs(dx) > DragThreshold || Math.Abs(dy) > DragThreshold)
                {
                    BeginDrag();
                    _lastDragMouseLocation = ToViewport(e.Location);
                    UpdateActiveDropTarget(_lastDragMouseLocation);
                    Invalidate();
                }
                return;
            }

            if (SearchBarVisible)
            {
                bool arrowHot = GetSearchArrowRect().Contains(e.Location);
                if (arrowHot != _searchArrowHot)
                {
                    _searchArrowHot = arrowHot;
                    Cursor = arrowHot ? Cursors.Hand : Cursors.Default;
                    InvalidateSearchBar();
                }
            }

            bool wasHot = _thumbHot;
            var thumbRect = GetThumbRect();
            _thumbHot = !thumbRect.IsEmpty && thumbRect.Contains(e.Location);
            if (_thumbHot != wasHot)
                Invalidate(GetTrackRect());
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            _isDraggingThumb = false;

            if (_isDragging)
            {
                bool copy = (ModifierKeys & Keys.Control) == Keys.Control;
                CompleteDrag(copy);
            }
            else if (_pendingSelectClick && _dragCandidateNode != null)
            {
                SelectNode(_dragCandidateNode);
            }

            EndDragState();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (_searchArrowHot)
            {
                _searchArrowHot = false;
                Cursor = Cursors.Default;
                InvalidateSearchBar();
            }

            if (_thumbHot)
            {
                _thumbHot = false;
                Invalidate(GetTrackRect());
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollByPixels(-e.Delta);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.X >= ClientSize.Width - ScrollBarWidth || e.Y < ViewTop)
                return;

            var hit = HitTest(ToViewport(e.Location));

            // Prevents caret from being affected by double-clicking to expand a tree.
            if (hit.Node is EditorCategory category && !hit.OnHeaderArrow /*&& !hit.OnHeaderIndicator*/) // Can uncomment if OnHeaderIndicator functionality is re-enabled.
                ToggleCategoryExpansion(category);
        }

        private void ScrollByPixels(int delta)
        {
            _scrollOffset += delta;
            ClampScrollOffset();
            CommitRename(); // Scrolling ends renames.
            Invalidate();
        }

        protected override bool IsInputKey(Keys keyData) => true;

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Delete)
            {
                RemoveSelectedNodes();
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                SelectAll();
            }
            else if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelection();
            }
            else if (e.Control && e.KeyCode == Keys.X)
            {
                CutSelection();
            }
            else if (e.Control && e.KeyCode == Keys.V)
            {
                Paste();
            }
            else if (e.KeyCode == Keys.F2 && _selectionOrder.Count == 1)
            {
                BeginRename();
            }
            else if (e.KeyCode == Keys.Escape && _isDragging)
            {
                EndDragState();
                Invalidate();
            }
            else if (e.KeyCode == Keys.Escape && _selectionOrder.Count > 0)
            {
                ClearSelection();
            }
        }

        #endregion

        #region Right-click context menu

        public bool HideDisabledContextMenuItems { get; set; } = false;

        private ContextMenuStrip _contextMenu;
        private ToolStripMenuItem _copyMenuItem;
        private ToolStripMenuItem _cutMenuItem;
        private ToolStripMenuItem _pasteMenuItem;
        private ToolStripSeparator _contextMenuSeparator;
        private ToolStripMenuItem _renameMenuItem;
        private ToolStripMenuItem _rarityMenuItem;
        private readonly Dictionary<ItemRarity, ToolStripMenuItem> _rarityOptionItems = new Dictionary<ItemRarity, ToolStripMenuItem>();
        private ToolStripMenuItem _deleteMenuItem;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CopyText
        {
            get => _copyMenuItem?.Text;
            set { if (_copyMenuItem != null) _copyMenuItem.Text = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CutText
        {
            get => _cutMenuItem?.Text;
            set { if (_cutMenuItem != null) _cutMenuItem.Text = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PasteText
        {
            get => _pasteMenuItem?.Text;
            set { if (_pasteMenuItem != null) _pasteMenuItem.Text = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RenameText
        {
            get => _renameMenuItem?.Text;
            set { if (_renameMenuItem != null) _renameMenuItem.Text = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RarityMenuText
        {
            get => _rarityMenuItem?.Text;
            set { if (_rarityMenuItem != null) _rarityMenuItem.Text = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DeleteText
        {
            get => _deleteMenuItem?.Text;
            set { if (_deleteMenuItem != null) _deleteMenuItem.Text = value; }
        }

        public Color MenuBackColor { get; set; } = Color.FromArgb(30, 30, 30);
        public Color MenuTextColor { get; set; } = Color.FromArgb(153, 153, 153);
        public Color MenuDisabledTextColor { get; set; } = Color.FromArgb(90, 90, 90);
        public Color MenuBorderColor { get; set; } = Color.FromArgb(60, 60, 60);
        public Color MenuHoverColor { get; set; } = Color.FromArgb(75, 75, 75);
        public Color MenuAccentColor { get; set; } = Color.FromArgb(0, 188, 71);
        public Color RenameBackColor { get; set; } = Color.FromArgb(45, 45, 45);
        public Color RenameTextColor { get; set; } = Color.White;

        private void BuildContextMenu()
        {
            _contextMenu = new ContextMenuStrip
            {
                Renderer = new DarkContextMenuRenderer(this),
                ShowImageMargin = false,
                BackColor = Color.FromArgb(30, 30, 30),
                Font = new Font("Segoe UI", 9F)
            };

            _copyMenuItem = new ToolStripMenuItem("Copy", null, (s, e) => CopySelection());
            _cutMenuItem = new ToolStripMenuItem("Cut", null, (s, e) => CutSelection());
            _pasteMenuItem = new ToolStripMenuItem("Paste", null, (s, e) => Paste());
            _contextMenuSeparator = new ToolStripSeparator();
            _renameMenuItem = new ToolStripMenuItem("Rename", null, (s, e) => BeginRename());
            _rarityMenuItem = new ToolStripMenuItem("Rarity");
            foreach (ItemRarity rarity in Enum.GetValues(typeof(ItemRarity)))
            {
                var captured = rarity;
                var option = new ToolStripMenuItem(rarity.ToString(), null, (s, e) => SetSelectedRarity(captured));
                _rarityOptionItems[rarity] = option;
                _rarityMenuItem.DropDownItems.Add(option);
            }

            _deleteMenuItem = new ToolStripMenuItem("Delete", null, (s, e) => RemoveSelectedNodes());

            _contextMenu.Items.Add(_copyMenuItem);
            _contextMenu.Items.Add(_cutMenuItem);
            _contextMenu.Items.Add(_pasteMenuItem);
            _contextMenu.Items.Add(_contextMenuSeparator);
            _contextMenu.Items.Add(_renameMenuItem);
            _contextMenu.Items.Add(_rarityMenuItem);
            _contextMenu.Items.Add(_deleteMenuItem);

            // Enable/disable (and, if requested, visible/hidden) state is recomputed every time the menu
            // opens rather than after every selection change (cheaper).
            _contextMenu.Opening += (s, e) =>
            {
                _contextMenu.BackColor = MenuBackColor;

                bool canCopy = CanCopy;
                bool canCut = CanCut;
                bool canPaste = CanPaste;
                bool canRename = CanRename;
                bool canDelete = CanDelete;
                var rarityTargets = GetSelectedItemsIncludingCategories();
                bool canSetRarity = AllowRarity && rarityTargets.Count > 0;

                _rarityMenuItem.Enabled = canSetRarity;

                // Checks the current rarity if every selected node shares it.
                ItemRarity? sharedRarity = canSetRarity && rarityTargets.All(i => i.Rarity == rarityTargets[0].Rarity)
                    ? rarityTargets[0].Rarity
                    : (ItemRarity?)null;
                foreach (var pair in _rarityOptionItems)
                    pair.Value.Checked = sharedRarity.HasValue && sharedRarity.Value == pair.Key;
                _rarityOptionItems[ItemRarity.None].Visible = !HideNoRarityOption;

                _copyMenuItem.Enabled = canCopy;
                _cutMenuItem.Enabled = canCut;
                _pasteMenuItem.Enabled = canPaste;
                _renameMenuItem.Enabled = canRename;
                _deleteMenuItem.Enabled = canDelete;

                if (!HideDisabledContextMenuItems)
                {
                    _copyMenuItem.Visible = true;
                    _cutMenuItem.Visible = true;
                    _pasteMenuItem.Visible = true;
                    _renameMenuItem.Visible = true;
                    _rarityMenuItem.Visible = AllowRarity;
                    _deleteMenuItem.Visible = true;
                    _contextMenuSeparator.Visible = true;
                    return;
                }

                _copyMenuItem.Visible = canCopy;
                _cutMenuItem.Visible = canCut;
                _pasteMenuItem.Visible = canPaste;
                _renameMenuItem.Visible = canRename;
                _rarityMenuItem.Visible = canSetRarity;
                _deleteMenuItem.Visible = canDelete;

                // Only keep the separator if there's something visible on both sides of it to separate.
                bool clipboardGroupVisible = canCopy || canCut || canPaste;
                bool nodeGroupVisible = canRename || canSetRarity || canDelete;
                _contextMenuSeparator.Visible = clipboardGroupVisible && nodeGroupVisible;

                // Nothing left to show at all - don't pop up an empty menu.
                if (!clipboardGroupVisible && !nodeGroupVisible)
                    e.Cancel = true;
            };
        }

        public void SetRarityText(ItemRarity rarity, string text)
        {
            if (_rarityOptionItems.TryGetValue(rarity, out var option))
                option.Text = text;
        }

        public void SetContextMenuText(
            string copy, string cut, string paste, string rename, string rarity, string delete,
            IDictionary<ItemRarity, string> rarityNames = null)
        {
            CopyText = copy;
            CutText = cut;
            PasteText = paste;
            RenameText = rename;
            RarityMenuText = rarity;
            DeleteText = delete;

            if (rarityNames != null)
                foreach (var pair in rarityNames)
                    SetRarityText(pair.Key, pair.Value);
        }

        // Right-clicking a node that's part of the current multi-selection leaves the selection intact.
        // Right-clicking an unselected node empty space replaces the selection first like a plain left click.
        private void HandleRightClick(Point location)
        {
            if (location.X >= ClientSize.Width - ScrollBarWidth)
                return;

            var hit = HitTest(ToViewport(location)); // Location stays in control coordinates for the menu.

            if (hit.Node == null)
            {
                if (!MultiSelectOnClick)
                    ClearSelection();
            }
            else if (!_selectionSet.Contains(hit.Node))
                SelectNode(hit.Node);

            if (ShowContextMenu)
                _contextMenu.Show(this, location);
        }

        private sealed class DarkContextMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly ImageTreeView _owner;

            public DarkContextMenuRenderer(ImageTreeView owner) : base(new DarkContextMenuColorTable(owner)) => _owner = owner;

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.Enabled ? _owner.MenuTextColor : _owner.MenuDisabledTextColor;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = e.Item.Enabled ? _owner.MenuTextColor : _owner.MenuDisabledTextColor;
                base.OnRenderArrow(e);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (var pen = new Pen(_owner.MenuBorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                var bounds = new Rectangle(Point.Empty, e.Item.Size);
                using (var pen = new Pen(_owner.MenuBorderColor))
                    e.Graphics.DrawLine(pen, 4, bounds.Height / 2, bounds.Width - 4, bounds.Height / 2);
            }
        }

        private sealed class DarkContextMenuColorTable : ProfessionalColorTable
        {
            private readonly ImageTreeView _owner;

            public DarkContextMenuColorTable(ImageTreeView owner) => _owner = owner;

            public override Color MenuItemSelected => _owner.MenuHoverColor;
            public override Color MenuItemSelectedGradientBegin => _owner.MenuHoverColor;
            public override Color MenuItemSelectedGradientEnd => _owner.MenuHoverColor;
            public override Color MenuItemBorder => _owner.MenuAccentColor;
            public override Color MenuBorder => _owner.MenuBorderColor;
            public override Color ToolStripDropDownBackground => _owner.MenuBackColor;
            public override Color ImageMarginGradientBegin => _owner.MenuBackColor;
            public override Color ImageMarginGradientMiddle => _owner.MenuBackColor;
            public override Color ImageMarginGradientEnd => _owner.MenuBackColor;
        }

        #endregion

        #region Inline rename

        private TextBox _renameTextBox;
        private Font _renameFont;
        private object _renameTarget;
        private RenameCommitMessageFilter _renameCommitFilter;
        private Control _renameHost; // Control the rename box is actually parented to (see BeginRename).

        // Commits rename if clicking elsewhere in the app; also restores the cursor (see
        // SuppressCursorReappearFromResize) on the first real mouse movement or click anywhere.
        private sealed class RenameCommitMessageFilter : IMessageFilter
        {
            private const int WM_MOUSEMOVE = 0x0200;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_RBUTTONDOWN = 0x0204;
            private const int WM_MBUTTONDOWN = 0x0207;
            private const int WM_NCLBUTTONDOWN = 0x00A1;
            private const int WM_NCRBUTTONDOWN = 0x00A4;
            private const int WM_NCMBUTTONDOWN = 0x00A7;
            private const int WM_NCMOUSEMOVE = 0x00A0;

            private readonly ImageTreeView _owner;

            public RenameCommitMessageFilter(ImageTreeView owner) => _owner = owner;

            public bool PreFilterMessage(ref Message m)
            {
                switch (m.Msg)
                {
                    case WM_MOUSEMOVE:
                    case WM_NCMOUSEMOVE:
                        _owner.RestoreCursorAfterRenameResize();
                        return false;

                    case WM_LBUTTONDOWN:
                    case WM_RBUTTONDOWN:
                    case WM_MBUTTONDOWN:
                    case WM_NCLBUTTONDOWN:
                    case WM_NCRBUTTONDOWN:
                    case WM_NCMBUTTONDOWN:
                        _owner.RestoreCursorAfterRenameResize();
                        break;

                    default:
                        return false;
                }

                var box = _owner._renameTextBox;
                if (box == null || box.IsDisposed)
                    return false;

                // A click landing on the rename box itself is normal editing, only a click elsewhere commits.
                if (m.HWnd == box.Handle)
                    return false;

                _owner.CommitRename();
                return false;
            }
        }

        // Starts inline-editing the display name of a node, Esc discards the rename.
        public void BeginRename(object node = null)
        {
            if (!AllowRenaming)
                return;

            node = node ?? _selectionOrder.FirstOrDefault();
            if (node == null)
                return;

            CommitRename(); // Finish any rename already in progress first.

            string currentText;
            bool centered;

            if (node is EditorCategory category)
            {
                currentText = category.Name;
                centered = false;
            }
            else if (node is EditorNode item)
            {
                currentText = item.Title;
                centered = true;
            }
            else
            {
                return;
            }

            if (!TryGetNodeLabelBounds(node, out var bounds))
                return;

            _renameTarget = node;
            _renameFont = node is EditorCategory
                ? new Font("Segoe UI", 10f, FontStyle.Bold)
                : new Font("Segoe UI", 7.5f);

            _renameTextBox = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = RenameBackColor,
                ForeColor = RenameTextColor,
                Font = _renameFont,
                Text = currentText,
                TextAlign = centered ? HorizontalAlignment.Center : HorizontalAlignment.Left,
                Multiline = true,
                WordWrap = true,
                ScrollBars = ScrollBars.None,
                AcceptsReturn = false
            };

            _renameTextBox.KeyDown += RenameTextBox_KeyDown;
            _renameTextBox.LostFocus += RenameTextBox_LostFocus;
            _renameTextBox.TextChanged += RenameTextBox_TextChanged;

            _renameHost = (Control)TopLevelControl ?? this;
            _renameHost.Controls.Add(_renameTextBox);
            PositionRenameBox(bounds);
            _renameTextBox.BringToFront();
            _renameTextBox.Focus();
            _renameTextBox.SelectAll();

            _renameCommitFilter = new RenameCommitMessageFilter(this);
            Application.AddMessageFilter(_renameCommitFilter);
        }

        private void RenameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Otherwise it also dings/adds a newline.
                CommitRename();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CancelRename();
            }
        }

        private void RenameTextBox_LostFocus(object sender, EventArgs e) => CommitRename();

        // Rescales the box's height (never its fixed width) as the user types, wrapping more or less as needed.
        private void RenameTextBox_TextChanged(object sender, EventArgs e) => RepositionRenameBoxIfActive();

        private void CommitRename()
        {
            var box = _renameTextBox;
            var target = _renameTarget;
            if (box == null || target == null)
                return;

            string newText = box.Text.Trim();
            RemoveRenameBox();

            // Discard an empty name.
            if (string.IsNullOrEmpty(newText))
                return;

            string oldName;
            if (target is EditorCategory oldCategory)
                oldName = oldCategory.Name;
            else if (target is EditorNode oldItem)
                oldName = oldItem.Title;
            else
                return;

            if (newText == oldName)
                return; // Nothing changed, so no events and no DataChanged.

            var before = new RenameCancelEventArgs(target, oldName, newText);
            OnBeforeRename(before);
            if (before.Cancel || string.IsNullOrWhiteSpace(before.NewName))
                return;

            newText = before.NewName.Trim();

            if (target is EditorCategory category)
            {
                category.Name = newText;
            }
            else if (target is EditorNode item)
            {
                item.Title = newText;

                // Keeps the same name for nodes with the same UUID if not generating a new UUID.
                if (!GenerateNewIdOnCopy && !string.IsNullOrEmpty(item.Id))
                {
                    foreach (var other in _parentMap.Keys)
                    {
                        if (other != item && other.Id == item.Id)
                            other.Title = newText;
                    }
                }
            }
            else
            {
                return;
            }

            PinVisible(target); // Doesn't hide nodes renamed while searching.
            RebuildLayout();
            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);

            OnAfterRename(new RenameEventArgs(target, oldName, newText));
            Report($"Renamed {(target is EditorCategory ? "category" : "node")} '{oldName}' to '{newText}'.");
        }

        private void CancelRename() => RemoveRenameBox();

        private void RemoveRenameBox()
        {
            var box = _renameTextBox;
            if (box == null)
                return;

            // Null fields before touching Controls collectionto prevent re-firing LostFocus.
            _renameTextBox = null;
            _renameTarget = null;

            box.KeyDown -= RenameTextBox_KeyDown;
            box.LostFocus -= RenameTextBox_LostFocus;
            box.TextChanged -= RenameTextBox_TextChanged;
            (_renameHost ?? this).Controls.Remove(box);
            _renameHost = null;
            box.Dispose();

            if (_renameCommitFilter != null)
            {
                Application.RemoveMessageFilter(_renameCommitFilter);
                _renameCommitFilter = null;
            }

            RestoreCursorAfterRenameResize();

            _renameFont?.Dispose();
            _renameFont = null;
        }

        private void PositionRenameBox(RectangleF bounds)
        {
            var box = _renameTextBox;
            if (box == null)
                return;

            Size previousSize = box.Size;

            RectangleF expanded = ComputeExpandedRenameBounds(bounds, box.Text);
            Rectangle hostBounds = TranslateToHostBounds(expanded);
            box.SetBounds(hostBounds.X, hostBounds.Y, hostBounds.Width, hostBounds.Height);

            if (box.Size != previousSize)
                SuppressCursorReappearFromResize();
        }

        private bool _cursorHiddenForRenameResize;

        private void SuppressCursorReappearFromResize()
        {
            if (_cursorHiddenForRenameResize)
                return;

            System.Windows.Forms.Cursor.Hide();
            _cursorHiddenForRenameResize = true;
        }

        private void RestoreCursorAfterRenameResize()
        {
            if (!_cursorHiddenForRenameResize)
                return;

            System.Windows.Forms.Cursor.Show();
            _cursorHiddenForRenameResize = false;
        }

        private Rectangle TranslateToHostBounds(RectangleF localBounds)
        {
            var host = _renameHost ?? this;
            if (host == this)
                return Rectangle.Round(localBounds);

            Point topLeftScreen = PointToScreen(new Point((int)Math.Round(localBounds.X), (int)Math.Round(localBounds.Y)));
            Point topLeftHost = host.PointToClient(topLeftScreen);
            return new Rectangle(topLeftHost.X, topLeftHost.Y, (int)Math.Round(localBounds.Width), (int)Math.Round(localBounds.Height));
        }

        private RectangleF ComputeExpandedRenameBounds(RectangleF baseBounds, string text)
        {
            float width = baseBounds.Width + ItemPadding * 2f;
            float x = baseBounds.X + baseBounds.Width / 2f - width / 2f;

            if (string.IsNullOrEmpty(text) || _renameFont == null)
                return new RectangleF(x, baseBounds.Y, width, baseBounds.Height);

            float height;
            using (var g = CreateGraphics())
            {
                float singleLineWidth = g.MeasureString(text, _renameFont, int.MaxValue, StringFormat.GenericTypographic).Width + 6f; // Small padding for the box border.

                if (singleLineWidth <= width)
                {
                    height = baseBounds.Height;
                }
                else
                {
                    // Measure how tall the text becomes once it actually wraps at this fixed width.
                    SizeF wrapped = g.MeasureString(text, _renameFont, Math.Max(1, (int)width));
                    height = Math.Max(baseBounds.Height, wrapped.Height + 6f); // Small padding for the box border.
                }
            }

            return new RectangleF(x, baseBounds.Y, width, height);
        }

        // Keeps the rename textbox glued to its node's label whenever the scroll position or the control's size changes underneath it.
        private void RepositionRenameBoxIfActive()
        {
            if (_renameTarget == null)
                return;

            if (TryGetNodeLabelBounds(_renameTarget, out var bounds))
                PositionRenameBox(bounds);
            else
                CommitRename();
        }

        // Finds on-screen rect of a category header's name label or an item's title label.
        private bool TryGetNodeLabelBounds(object node, out RectangleF bounds)
        {
            foreach (var row in _rows)
            {
                if (row is HeaderVisualRow headerRow && headerRow.Category == node)
                {
                    int indicatorX = GetHeaderIndicatorX();
                    int textWidth = Math.Max(0, indicatorX - HeaderTextStartX - 8);
                    int drawTop = row.Top - _scrollOffset + ViewTop;

                    bounds = new RectangleF(HeaderTextStartX, drawTop, textWidth, row.Height);
                    return true;
                }

                if (row is ItemsVisualRow itemsRow && node is EditorNode item)
                {
                    int index = itemsRow.Items.IndexOf(item);
                    if (index < 0)
                        continue;

                    int cellStride = ItemWidth + ItemPadding;
                    int x = ItemPadding + index * cellStride;
                    int drawTop = row.Top - _scrollOffset + ViewTop;

                    bounds = new RectangleF(x - 4, drawTop + ItemHeight + 2, ItemWidth + 8, ItemLabelHeight);
                    return true;
                }
            }

            bounds = RectangleF.Empty;
            return false;
        }

        #endregion

        #region Drag and drop between categories

        // Called on every mouse-move while dragging items to update auto-scroll timer based on movement.
        private void UpdateAutoScroll(Point location)
        {
            int direction = 0;

            if (_contentHeight > ViewHeight)
            {
                if (location.Y < AutoScrollEdgeSize && _scrollOffset > 0)
                    direction = -1;
                else if (location.Y > ViewHeight - AutoScrollEdgeSize && _scrollOffset < _contentHeight - ViewHeight)
                    direction = 1;
            }

            _autoScrollDirection = direction;

            if (direction != 0)
            {
                if (!_autoScrollTimer.Enabled)
                    _autoScrollTimer.Start();
            }
            else
            {
                _autoScrollTimer.Stop();
            }
        }

        private void OnAutoScrollTick(object sender, EventArgs e)
        {
            if (!_isDragging || _autoScrollDirection == 0)
            {
                _autoScrollTimer.Stop();
                return;
            }

            ScrollByPixels(_autoScrollDirection * ComputeAutoScrollSpeed(_lastDragMouseLocation.Y));

            // Content just moved under a possibly stationary cursor, recomputes what is under it and redraws caret there to not be behind.
            UpdateDropTarget(_lastDragMouseLocation);
            Invalidate();
        }

        // Faster the closer the cursor is to the exact top/bottom edge, slower near the inner boundary of the trigger zone.
        private int ComputeAutoScrollSpeed(int y)
        {
            int distanceFromEdge = y < AutoScrollEdgeSize ? y : ViewHeight - y;
            distanceFromEdge = Math.Max(0, Math.Min(AutoScrollEdgeSize, distanceFromEdge));

            double t = 1.0 - (double)distanceFromEdge / AutoScrollEdgeSize;
            return AutoScrollMinSpeed + (int)((AutoScrollMaxSpeed - AutoScrollMinSpeed) * t);
        }

        private void BeginDrag()
        {
            _isDragging = true;
            _pendingSelectClick = false;

            if (_dragCandidateNode is EditorCategory candidateCategory)
            {
                _draggedCategories = _selectionSet.Contains(candidateCategory)
                    ? SelectedCategories.ToList()
                    : new List<EditorCategory> { candidateCategory };
                _draggedItems = null;
            }
            else
            {
                _draggedItems = _selectionSet.Contains(_dragCandidateNode)
                    ? SelectedItems.ToList()
                    : new List<EditorNode> { (EditorNode)_dragCandidateNode };
                _draggedCategories = null;
            }

            Cursor = Cursors.Hand;

            // Without capture, mouse events stop arriving the instant the cursor leaves the control's bounds.
            Capture = true;
        }

        private void UpdateActiveDropTarget(Point location)
        {
            if (_draggedCategories != null)
                UpdateCategoryDropTarget(location);
            else
                UpdateDropTarget(location);
        }

        // Resolves where a dragged group of categories would land.
        private void UpdateCategoryDropTarget(Point location)
        {
            if (location.X >= ClientSize.Width - ScrollBarWidth)
            {
                _categoryDropHasTarget = false;
                _categoryDropBeforeCategory = null;
                return;
            }

            int contentY = location.Y + _scrollOffset;
            int rowIndex = FindRowIndexAtY(contentY);

            if (rowIndex < 0)
            {
                // Below everything (or above it, if the content doesn't fill the control).
                bool pastEnd = _rows.Count > 0 && contentY >= _rows[_rows.Count - 1].Top + _rows[_rows.Count - 1].Height;
                _categoryDropHasTarget = pastEnd;
                _categoryDropBeforeCategory = null;
                return;
            }

            var row = _rows[rowIndex];
            EditorCategory hoveredCategory = (row as HeaderVisualRow)?.Category ?? (row as ItemsVisualRow)?.Category;

            if (hoveredCategory == null || !TryGetCategoryBlockBounds(hoveredCategory, out int blockTop, out int blockBottom))
            {
                _categoryDropHasTarget = false;
                _categoryDropBeforeCategory = null;
                return;
            }

            _categoryDropHasTarget = true;
            bool topHalf = contentY < (blockTop + blockBottom) / 2;

            if (topHalf)
            {
                _categoryDropBeforeCategory = hoveredCategory;
            }
            else
            {
                int index = _categories.IndexOf(hoveredCategory);
                _categoryDropBeforeCategory = (index >= 0 && index + 1 < _categories.Count) ? _categories[index + 1] : null;
            }
        }

        // Finds the top/bottom content-space bounds spanning every visual row (header and item rows alike) that belongs to the given category.
        private bool TryGetCategoryBlockBounds(EditorCategory category, out int top, out int bottom)
        {
            top = 0;
            bottom = 0;
            bool found = false;

            foreach (var row in _rows)
            {
                bool belongsToCategory = (row as HeaderVisualRow)?.Category == category || (row as ItemsVisualRow)?.Category == category;
                if (!belongsToCategory)
                    continue;

                if (!found)
                {
                    top = row.Top;
                    found = true;
                }

                bottom = row.Top + row.Height;
            }

            return found;
        }

        private void UpdateDropTarget(Point location)
        {
            if (location.X >= ClientSize.Width - ScrollBarWidth)
            {
                ClearDropTarget();
                return;
            }

            int rowIndex = FindRowIndexAtY(location.Y + _scrollOffset);
            if (rowIndex < 0)
            {
                ClearDropTarget();
                return;
            }

            var row = _rows[rowIndex];

            if (row is HeaderVisualRow header)
            {
                _dropTargetCategory = header.Category;
                _dropTargetBeforeItem = null; // Drop = append to this category.
                _dropTargetGlobalIndex = header.Category.Items.Count;
                _dropTargetVisualRow = null; // No items row involved, the header's own highlight is the visual cue.
                _dropTargetLocalSlot = 0;
                return;
            }

            if (row is ItemsVisualRow itemsRow)
            {
                _dropTargetCategory = itemsRow.Category;
                _dropTargetBeforeItem = ResolveDropAnchor(itemsRow, location.X, out _dropTargetGlobalIndex, out _dropTargetLocalSlot);
                _dropTargetVisualRow = itemsRow;
                return;
            }

            ClearDropTarget();
        }

        private void ClearDropTarget()
        {
            _dropTargetCategory = null;
            _dropTargetBeforeItem = null;
            _dropTargetGlobalIndex = -1;
            _dropTargetVisualRow = null;
            _dropTargetLocalSlot = 0;
        }

        // Resolves an x coordinate within an items row to an insertion anchor:
        // Hovering the left half of a cell (& gap before it) targets "insert before the item".
        // Hovering the right half of a cell (& gap after it) targets "insert after that item".
        private EditorNode ResolveDropAnchor(ItemsVisualRow row, int x, out int globalIndex, out int localSlot)
        {
            int cellStride = ItemWidth + ItemPadding;
            int localX = x - ItemPadding;

            int rawSlot;
            if (localX < 0)
            {
                rawSlot = 0;
            }
            else
            {
                int column = localX / cellStride;
                int withinCell = localX - column * cellStride;
                bool rightHalf = withinCell >= ItemWidth / 2; // Trailing padding gap counts as the right half of its column.
                rawSlot = column + (rightHalf ? 1 : 0);
            }

            localSlot = Math.Min(rawSlot, row.Items.Count);

            var category = row.Category;
            globalIndex = row.StartIndex + localSlot;

            // Returns the raw item at this position to render the caret in the right spot.
            return globalIndex < category.Items.Count ? category.Items[globalIndex] : null;
        }

        private void CompleteDrag(bool copy)
        {
            copy = copy && AllowCopying; // Ctrl+Drag falls back to a plain move when copying is disabled.

            if (_draggedCategories != null)
            {
                CompleteCategoryDrag(copy);
            }
            else if (_dropTargetCategory != null && _draggedItems != null && _draggedItems.Count > 0)
            {
                List<EditorNode> affectedItems;
                string source = Describe(_draggedItems);
                string before = Signature(_draggedItems);

                if (copy)
                {
                    // Copies are brand-new ImageItem instances.
                    var copies = _draggedItems
                        .Select(item => CopyItemToCategory(item, _dropTargetCategory, _dropTargetBeforeItem))
                        .ToList();

                    ClearSelectionInternal();
                    foreach (var newItem in copies)
                        AddToSelection(newItem);

                    affectedItems = copies;
                }
                else
                {
                    // Hover anchor might itself be one of the items being moved, resolves to the nearest not-moved item.
                    var stableAnchor = ResolveStableAnchor(_dropTargetCategory, _dropTargetBeforeItem, _draggedItems);

                    foreach (var item in _draggedItems)
                        MoveItemToCategory(item, _dropTargetCategory, stableAnchor);

                    affectedItems = _draggedItems;
                }

                RebuildLayout();
                ScrollNodesIntoView(affectedItems);
                SelectionChanged?.Invoke(this, EventArgs.Empty);
                DataChanged?.Invoke(this, EventArgs.Empty);

                if (copy || Signature(affectedItems) != before)
                    Report($"{(copy ? "Drag-copied" : "Dragged")} {source} to {NewNodeLocation(affectedItems)}.");
            }

            EndDragState();
        }

        // Reorders (or, with Ctrl held, duplicates) the dragged categories to just before the resolved drop target.
        private void CompleteCategoryDrag(bool copy)
        {
            if (!_categoryDropHasTarget || _draggedCategories == null || _draggedCategories.Count == 0)
                return;

            List<EditorCategory> affectedCategories;
            string source = Describe(_draggedCategories);
            string before = Signature(_draggedCategories);

            if (copy)
            {
                // Copies are brand-new ImageCategory instances.
                var copies = _draggedCategories
                    .Select(category => CopyCategory(category, _categoryDropBeforeCategory))
                    .ToList();

                ClearSelectionInternal();
                foreach (var newCategory in copies)
                    AddToSelection(newCategory);

                affectedCategories = copies;
            }
            else
            {
                var stableAnchor = ResolveStableCategoryAnchor(_categoryDropBeforeCategory, _draggedCategories);

                foreach (var category in _draggedCategories)
                    _categories.Remove(category);

                if (stableAnchor == null)
                {
                    _categories.AddRange(_draggedCategories);
                }
                else
                {
                    int insertIndex = _categories.IndexOf(stableAnchor);
                    _categories.InsertRange(insertIndex, _draggedCategories);
                }

                affectedCategories = _draggedCategories;
            }

            RebuildLayout();
            ScrollNodesIntoView(affectedCategories);
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            DataChanged?.Invoke(this, EventArgs.Empty);

            if (copy || Signature(affectedCategories) != before)
                Report($"{(copy ? "Drag-copied" : "Dragged")} {source} to {NewNodeLocation(affectedCategories)}.");
        }

        // Walks forward from rawAnchor to nearest item that isn't itself one that's being removed.
        private static EditorNode ResolveStableAnchor(EditorCategory category, EditorNode rawAnchor, ICollection<EditorNode> movingItems)
        {
            if (rawAnchor == null || !movingItems.Contains(rawAnchor))
                return rawAnchor;

            int index = category.Items.IndexOf(rawAnchor);
            if (index < 0)
                return null;

            index++;
            while (index < category.Items.Count && movingItems.Contains(category.Items[index]))
                index++;

            return index < category.Items.Count ? category.Items[index] : null;
        }

        // Same idea as ResolveStableAnchor but for top-level categories.
        private EditorCategory ResolveStableCategoryAnchor(EditorCategory rawAnchor, ICollection<EditorCategory> movingCategories)
        {
            if (rawAnchor == null || !movingCategories.Contains(rawAnchor))
                return rawAnchor;

            int index = _categories.IndexOf(rawAnchor);
            if (index < 0)
                return null;

            index++;
            while (index < _categories.Count && movingCategories.Contains(_categories[index]))
                index++;

            return index < _categories.Count ? _categories[index] : null;
        }

        private void EndDragState()
        {
            _pendingSelectClick = false;
            _dragCandidateNode = null;
            _isDragging = false;
            _draggedItems = null;
            _draggedCategories = null;
            _categoryDropHasTarget = false;
            _categoryDropBeforeCategory = null;
            ClearDropTarget();

            _autoScrollTimer.Stop();
            _autoScrollDirection = 0;

            Cursor = Cursors.Default;
            Capture = false;
            Invalidate();
        }

        // Expands a category automatically if AutoExpandCategoryOnInsert is turned on and it's currently collapsed.
        private void MaybeAutoExpand(EditorCategory category)
        {
            if (AutoExpandCategoryOnInsert && category != null && !category.IsExpanded)
                category.IsExpanded = true;

            if (AutoExpandCategoryOnInsert && category != null)
                _filterCollapsed.Remove(category);
        }

        public void MoveItemToCategory(EditorNode item, EditorCategory targetCategory, EditorNode insertBefore = null)
        {
            if (item == null || targetCategory == null)
                return;

            if (_parentMap.TryGetValue(item, out var currentOwner))
                currentOwner.Items.Remove(item);

            InsertItem(targetCategory, item, insertBefore);
            _parentMap[item] = targetCategory;
            MaybeAutoExpand(targetCategory);
        }

        public EditorNode CopyItemToCategory(EditorNode item, EditorCategory targetCategory, EditorNode insertBefore = null, string newId = null)
        {
            if (!AllowCopying || item == null || targetCategory == null)
                return null;

            var copy = new EditorNode
            {
                Id = newId ?? (GenerateNewIdOnCopy ? Guid.NewGuid().ToString() : item.Id),
                Title = item.Title,
                ThumbnailUrl = item.ThumbnailUrl,
                IsEnabled = item.IsEnabled,
                Rarity = item.Rarity,
                Tag = item.Tag
            };

            InsertItem(targetCategory, copy, insertBefore);
            _parentMap[copy] = targetCategory;
            MaybeAutoExpand(targetCategory);
            return copy;
        }

        private static void InsertItem(EditorCategory category, EditorNode item, EditorNode insertBefore)
        {
            int index = insertBefore != null ? category.Items.IndexOf(insertBefore) : -1;
            if (index < 0) category.Items.Add(item);
            else category.Items.Insert(index, item);
        }

        public EditorCategory CopyCategory(EditorCategory category, EditorCategory insertBefore = null)
        {
            if (!AllowCopying || category == null)
                return null;

            var copy = new EditorCategory
            {
                Name = category.Name,
                IsExpanded = category.IsExpanded,
                Tag = category.Tag,
                Items = new List<EditorNode>()
            };

            foreach (var item in category.Items)
            {
                var itemCopy = new EditorNode
                {
                    Id = GenerateNewIdOnCopy ? Guid.NewGuid().ToString() : item.Id,
                    Title = item.Title,
                    ThumbnailUrl = item.ThumbnailUrl,
                    IsEnabled = item.IsEnabled,
                    Rarity = item.Rarity,
                    Tag = item.Tag
                };

                copy.Items.Add(itemCopy);
                _parentMap[itemCopy] = copy;
            }

            int index = insertBefore != null ? _categories.IndexOf(insertBefore) : -1;
            if (index < 0) _categories.Add(copy);
            else _categories.Insert(index, copy);

            return copy;
        }

        // Copy, cut, and paste use a clipboard in the app for their operations.
        public void CopySelection()
        {
            if (!AllowCopying || _selectionOrder.Count == 0)
                return;

            var targets = _selectionOrder.ToList();
            var before = new NodesCancelEventArgs(targets);
            OnBeforeCopy(before);
            if (before.Cancel)
                return;

            _clipboard.Clear();
            _clipboard.AddRange(targets);
            _clipboardIsCut = false;
            Invalidate();

            OnAfterCopy(new NodesEventArgs(targets));
            Report($"Copied {Describe(targets)}.");
        }

        public void CutSelection()
        {
            if (!CanCut)
                return;

            var targets = _selectionOrder.ToList();
            var before = new NodesCancelEventArgs(targets);
            OnBeforeCut(before);
            if (before.Cancel)
                return;

            _clipboard.Clear();
            _clipboard.AddRange(targets);
            _clipboardIsCut = true;
            Invalidate();

            OnAfterCut(new NodesEventArgs(targets));
            Report($"Cut {Describe(targets)}.");
        }

        public void Paste()
        {
            if (!AllowPasting || _clipboard.Count == 0)
                return;

            // Pasting still allowed from Cuts if Copying is disabled.
            if (!_clipboardIsCut && !AllowCopying)
                return;

            bool wasCut = _clipboardIsCut;
            var before = new PasteCancelEventArgs(_clipboard, wasCut);
            OnBeforePaste(before);
            if (before.Cancel)
                return;

            EditorCategory targetCategory = null;
            EditorNode insertBeforeItem = null;
            EditorCategory insertBeforeCategory = null;

            object firstSelected = _selectionOrder.FirstOrDefault();
            if (firstSelected is EditorCategory selectedCategory)
            {
                targetCategory = selectedCategory;

                if (PastePlacement == PastePosition.Left)
                {
                    insertBeforeCategory = selectedCategory;
                }
                else
                {
                    int categoryIndex = _categories.IndexOf(selectedCategory) + 1;
                    insertBeforeCategory = categoryIndex < _categories.Count ? _categories[categoryIndex] : null;
                }
            }
            else if (firstSelected is EditorNode selectedItem && _parentMap.TryGetValue(selectedItem, out var owner))
            {
                targetCategory = owner;

                if (PastePlacement == PastePosition.Left)
                {
                    insertBeforeItem = selectedItem;
                }
                else
                {
                    int itemIndex = owner.Items.IndexOf(selectedItem) + 1;
                    insertBeforeItem = itemIndex < owner.Items.Count ? owner.Items[itemIndex] : null;
                }
            }
            else if (_categories.Count > 0)
            {
                targetCategory = _categories[0];
            }

            var clipboardCategories = _clipboard.OfType<EditorCategory>().ToList();
            var clipboardItems = _clipboard.OfType<EditorNode>().ToList();
            var pastedNodes = new List<object>();
            string source = Describe(_clipboard);

            if (_clipboardIsCut)
            {
                // Resolves anchor to a stable reference first before pasting.
                var stableAnchorCategory = ResolveStableCategoryAnchor(insertBeforeCategory, clipboardCategories);

                foreach (var category in clipboardCategories)
                {
                    _categories.Remove(category);
                    int index = stableAnchorCategory != null ? _categories.IndexOf(stableAnchorCategory) : -1;
                    if (index < 0) _categories.Add(category);
                    else _categories.Insert(index, category);
                    pastedNodes.Add(category);
                }

                if (targetCategory != null)
                {
                    var stableAnchorItem = ResolveStableAnchor(targetCategory, insertBeforeItem, clipboardItems);

                    foreach (var item in clipboardItems)
                    {
                        MoveItemToCategory(item, targetCategory, stableAnchorItem);
                        pastedNodes.Add(item);
                    }
                }

                // Cut is single-use.
                _clipboard.Clear();
                _clipboardIsCut = false;
            }
            else
            {
                foreach (var category in clipboardCategories)
                    pastedNodes.Add(CopyCategory(category, insertBeforeCategory));

                if (targetCategory != null)
                {
                    foreach (var item in clipboardItems)
                        pastedNodes.Add(CopyItemToCategory(item, targetCategory, insertBeforeItem));
                }
            }

            if (pastedNodes.Count == 0)
                return;

            PinVisible(pastedNodes);

            ClearSelectionInternal();
            foreach (var node in pastedNodes)
                AddToSelection(node);

            RebuildLayout();
            ScrollNodesIntoView(pastedNodes);
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            DataChanged?.Invoke(this, EventArgs.Empty);

            OnAfterPaste(new PasteEventArgs(pastedNodes, wasCut));
            Report($"Pasted {(wasCut ? "cut" : "copied")} {source} into {NewNodeLocation(pastedNodes)}.");
        }

        #endregion

        #region Selection

        private void SelectNode(object node)
        {
            bool ctrl = MultiSelectOnClick || (ModifierKeys & Keys.Control) == Keys.Control;
            bool shift = (ModifierKeys & Keys.Shift) == Keys.Shift;

            if (shift && _shiftAnchor != null)
            {
                SelectRange(_shiftAnchor, node, additive: ctrl);
            }
            else if (ctrl)
            {
                ToggleSelection(node);
                _shiftAnchor = node;
            }
            else
            {
                ClearSelectionInternal();
                AddToSelection(node);
                _shiftAnchor = node;
            }

            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SelectNodes(IEnumerable<object> nodes)
        {
            var list = nodes.ToList();
            ClearSelectionInternal();
            foreach (var node in list)
                AddToSelection(node);

            _shiftAnchor = list.LastOrDefault();
            ScrollNodesIntoView(list);
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private IEnumerable<object> FlattenSelectableNodes()
        {
            // Only what is actually on screen: honors the search filter and collapsed categories.
            foreach (var category in _categories)
            {
                var items = GetVisibleItems(category, out bool categoryVisible);
                if (!categoryVisible)
                    continue;

                yield return category;

                if (IsCategoryExpanded(category))
                    foreach (var item in items)
                        yield return item;
            }
        }

        private void SelectRange(object from, object to, bool additive)
        {
            var flat = FlattenSelectableNodes().ToList();
            int i1 = flat.IndexOf(from);
            int i2 = flat.IndexOf(to);

            if (i1 < 0 || i2 < 0)
            {
                AddToSelection(to);
                return;
            }

            if (i1 > i2) { var tmp = i1; i1 = i2; i2 = tmp; }

            if (!additive)
                ClearSelectionInternal();

            for (int i = i1; i <= i2; i++)
                AddToSelection(flat[i]);
        }

        private void ToggleSelection(object node)
        {
            if (_selectionSet.Contains(node))
            {
                _selectionSet.Remove(node);
                _selectionOrder.Remove(node);
            }
            else
            {
                AddToSelection(node);
            }
        }

        private void AddToSelection(object node)
        {
            if (_selectionSet.Add(node))
                _selectionOrder.Add(node);
        }

        private void ClearSelectionInternal()
        {
            _selectionSet.Clear();
            _selectionOrder.Clear();
        }

        public void ClearSelection()
        {
            ClearSelectionInternal();
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        // Selects every category and (if expanded) every item.
        public void SelectAll()
        {
            ClearSelectionInternal();
            foreach (var node in FlattenSelectableNodes())
                AddToSelection(node);

            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        public NewMarkerMode NewMarker { get; set; } = NewMarkerMode.UntilClicked;
        public event Action<IReadOnlyList<EditorNode>> NewItemsSeen;
        private readonly List<EditorNode> _visibleNew = new List<EditorNode>();
        private readonly Timer _seenTimer = new Timer { Interval = 1500 };

        private void OnSeenTimerTick(object sender, EventArgs e)
        {
            _seenTimer.Stop();

            // Not actually on screen (like switching tabs during interval).
            if (!Visible)
            {
                _visibleNew.Clear();
                return;
            }

            MarkSeen(_visibleNew.ToList());
        }

        private void MarkSeen(IReadOnlyList<EditorNode> items)
        {
            var changed = items.Where(i => i.IsNew).ToList();
            if (changed.Count == 0) return;

            foreach (var item in changed) item.IsNew = false;
            NewItemsSeen?.Invoke(changed);
            Invalidate();
        }

        public void ClearNewMarkers()
        {
            foreach (var category in _categories)
                foreach (var item in category.Items)
                    item.IsNew = false;

            _visibleNew.Clear();
            Invalidate();
        }

        #endregion

        #region Expand / collapse

        public void ToggleCategoryExpansion(EditorCategory category)
        {
            if (IsFiltering)
            {
                // Search results are always shown expanded first.
                if (!_filterCollapsed.Add(category))
                    _filterCollapsed.Remove(category);

                RebuildLayout();
                Invalidate();
                return;
            }

            category.IsExpanded = !category.IsExpanded;
            RebuildLayout();
            Invalidate();
        }

        public void ExpandAll()
        {
            foreach (var category in _categories) category.IsExpanded = true;
            _filterCollapsed.Clear();
            RebuildLayout();
            Invalidate();
        }

        public void CollapseAll()
        {
            foreach (var category in _categories) category.IsExpanded = false;
            if (IsFiltering)
                foreach (var category in _categories) _filterCollapsed.Add(category);
            RebuildLayout();
            Invalidate();
        }

        #endregion

        #region Rarity

        // Sets the rarity of every selected node.
        public void SetSelectedRarity(ItemRarity rarity)
        {
            var targets = GetSelectedItemsIncludingCategories();
            if (targets.Count == 0)
                return;

            bool changed = false;
            foreach (var item in targets)
                changed |= SetItemRarityCore(item, rarity);

            if (!changed)
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"Set rarity of {Describe(_selectionOrder)} to {rarity}.");
        }

        // Sets the rarity of a specific node.
        public void SetItemRarity(EditorNode item, ItemRarity rarity)
        {
            if (item == null || !SetItemRarityCore(item, rarity))
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"Set rarity of {Describe(new[] { item })} to {rarity}.");
        }

        private bool SetItemRarityCore(EditorNode item, ItemRarity rarity)
        {
            if (!AllowRarity)
                return false;

            if (rarity == ItemRarity.None && HideNoRarityOption)
                return false;

            bool changed = false;

            if (item.Rarity != rarity)
            {
                item.Rarity = rarity;
                changed = true;
            }

            if (!GenerateNewIdOnCopy && !string.IsNullOrEmpty(item.Id))
            {
                foreach (var other in _parentMap.Keys)
                {
                    if (other != item && other.Id == item.Id && other.Rarity != rarity)
                    {
                        other.Rarity = rarity;
                        changed = true;
                    }
                }
            }

            return changed;
        }

        private List<EditorNode> GetSelectedItemsIncludingCategories()
        {
            var result = new List<EditorNode>();
            var seen = new HashSet<EditorNode>();

            foreach (var node in _selectionOrder)
            {
                if (node is EditorNode item)
                {
                    if (seen.Add(item)) result.Add(item);
                }
                else if (node is EditorCategory category)
                {
                    foreach (var child in category.Items)
                        if (seen.Add(child)) result.Add(child);
                }
            }

            return result;
        }

        #endregion

        #region Enabled state

        // Sets selected nodes to be "enabled" (highlighted a different color).
        public void SetSelectedEnabled(bool enabled)
        {
            bool changed = false;

            foreach (var node in _selectionOrder)
            {
                if (node is EditorNode item)
                {
                    changed |= SetItemEnabledCore(item, enabled);
                }
                else if (node is EditorCategory category)
                {
                    foreach (var childItem in category.Items)
                        changed |= SetItemEnabledCore(childItem, enabled);
                }
            }

            if (!changed)
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"{(enabled ? "Enabled" : "Disabled")} {Describe(_selectionOrder)}.");
        }

        // Flips enabled state on current selection.
        public void ToggleSelectedEnabled()
        {
            bool changed = false;

            foreach (var node in _selectionOrder)
            {
                if (node is EditorNode item)
                {
                    item.IsEnabled = !item.IsEnabled;
                    changed = true;
                }
                else if (node is EditorCategory category && category.Items.Count > 0)
                {
                    changed |= ToggleCategoryEnabledCore(category);
                }
            }

            if (!changed)
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"Toggled the enabled state of {Describe(_selectionOrder)}.");
        }

        public void SetCategoryEnabled(EditorCategory category, bool enabled)
        {
            if (category == null)
                return;

            bool changed = false;
            foreach (var item in category.Items)
                changed |= SetItemEnabledCore(item, enabled);

            if (!changed)
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"{(enabled ? "Enabled" : "Disabled")} {Describe(new[] { category })}.");
        }

        public void ToggleCategoryEnabledState(EditorCategory category)
        {
            if (category == null || category.Items.Count == 0)
                return;

            if (!ToggleCategoryEnabledCore(category))
                return;

            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"{(category.Items.All(i => i.IsEnabled) ? "Enabled" : "Disabled")} {Describe(new[] { category })}.");
        }

        private static bool SetItemEnabledCore(EditorNode item, bool enabled)
        {
            if (item.IsEnabled == enabled)
                return false;

            item.IsEnabled = enabled;
            return true;
        }

        // Returns true if anything actually changed.
        private static bool ToggleCategoryEnabledCore(EditorCategory category)
        {
            bool allEnabled = category.Items.All(i => i.IsEnabled);
            bool newValue = !allEnabled;

            bool changed = false;
            foreach (var item in category.Items)
                changed |= SetItemEnabledCore(item, newValue);

            return changed;
        }

        #endregion

        #region Reordering (within the same parent)

        public void MoveSelectedUp() => MoveSelected(-1);

        public void MoveSelectedDown() => MoveSelected(1);

        private void MoveSelected(int direction)
        {
            string before = Signature(_selectionOrder);

            var selectedCategories = new HashSet<EditorCategory>(SelectedCategories);
            if (selectedCategories.Count > 0)
                MoveWithinList(_categories, selectedCategories, direction);

            var itemGroups = SelectedItems
                .GroupBy(item => _parentMap.TryGetValue(item, out var owner) ? owner : null)
                .Where(group => group.Key != null);

            foreach (var group in itemGroups)
                MoveWithinList(group.Key.Items, new HashSet<EditorNode>(group), direction);

            RebuildLayout();
            ScrollNodesIntoView(_selectionOrder);
            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);

            if (Signature(_selectionOrder) != before)
            {
                bool onlyCategories = _selectionOrder.All(n => n is EditorCategory);
                string way = direction < 0 ? (onlyCategories ? "up" : "left") : (onlyCategories ? "down" : "right");
                Report($"Moved {Describe(_selectionOrder)} {way} with button to {NewNodeLocation(_selectionOrder)}.");
            }
        }

        private static void MoveWithinList<T>(List<T> list, HashSet<T> selected, int direction)
        {
            if (direction < 0)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (selected.Contains(list[i]) && !selected.Contains(list[i - 1]))
                    {
                        var tmp = list[i - 1];
                        list[i - 1] = list[i];
                        list[i] = tmp;
                    }
                }
            }
            else
            {
                for (int i = list.Count - 2; i >= 0; i--)
                {
                    if (selected.Contains(list[i]) && !selected.Contains(list[i + 1]))
                    {
                        var tmp = list[i + 1];
                        list[i + 1] = list[i];
                        list[i] = tmp;
                    }
                }
            }
        }

        public void MoveSelectedToTop() => MoveSelectedToEdge(toTop: true); // Moves to top of parent list.

        public void MoveSelectedToBottom() => MoveSelectedToEdge(toTop: false); // Moves to bottom of parent list.

        private void MoveSelectedToEdge(bool toTop)
        {
            string before = Signature(_selectionOrder);

            var selectedCategoriesInOrder = _selectionOrder.OfType<EditorCategory>().ToList();
            if (selectedCategoriesInOrder.Count > 0)
                MoveToEdge(_categories, selectedCategoriesInOrder, toTop);

            var itemGroups = _selectionOrder.OfType<EditorNode>()
                .GroupBy(item => _parentMap.TryGetValue(item, out var owner) ? owner : null)
                .Where(group => group.Key != null);

            foreach (var group in itemGroups)
                MoveToEdge(group.Key.Items, group.ToList(), toTop);

            RebuildLayout();
            ScrollNodesIntoView(_selectionOrder);
            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);

            if (Signature(_selectionOrder) != before)
                Report($"Moved {Describe(_selectionOrder)} to the {(toTop ? "start" : "back")} with button, now at {NewNodeLocation(_selectionOrder)}.");
        }

        private static void MoveToEdge<T>(List<T> list, List<T> selectedInOrder, bool toTop)
        {
            foreach (var node in selectedInOrder)
                list.Remove(node);

            if (toTop) list.InsertRange(0, selectedInOrder);
            else list.AddRange(selectedInOrder);
        }

        #endregion

        #region Operation descriptions

        private void Report(string message) => OperationPerformed?.Invoke(message);

        // For logging, names 1 node and uses count if multiple.
        private static string Describe(IEnumerable<object> nodes)
        {
            var list = nodes.ToList();

            if (list.Count == 1)
            {
                if (list[0] is EditorCategory only)
                    return $"category '{only.Name}' ({Count(only.Items.Count, "node", "nodes")})";

                return $"node '{((EditorNode)list[0]).Title}'";
            }

            int categories = list.OfType<EditorCategory>().Count();
            int items = list.Count - categories;

            if (categories == 0) return Count(items, "node", "nodes");
            if (items == 0) return Count(categories, "category", "categories");
            return $"{Count(categories, "category", "categories")} and {Count(items, "node", "nodes")}";
        }

        private static string Count(int count, string one, string many) => $"{count} {(count == 1 ? one : many)}";

        // Where nodes are now, using positions starting at 1.
        private string NewNodeLocation(IEnumerable<object> nodes)
        {
            var list = nodes.ToList();
            var parts = new List<string>();

            var categories = list.OfType<EditorCategory>().ToList();
            if (categories.Count > 0)
                parts.Add($"category list {Positions(categories.Select(c => _categories.IndexOf(c) + 1), _categories.Count)}");

            var groups = list.OfType<EditorNode>()
                .Where(item => _parentMap.ContainsKey(item))
                .GroupBy(item => _parentMap[item]);

            foreach (var group in groups)
                parts.Add($"category '{group.Key.Name}' {Positions(group.Select(i => group.Key.Items.IndexOf(i) + 1), group.Key.Items.Count)}");

            return string.Join("; ", parts);
        }

        private static string Positions(IEnumerable<int> positions, int total)
        {
            var sorted = positions.OrderBy(p => p).ToList();

            if (sorted.Count == 1)
                return $"position {sorted[0]} of {total}";

            if (sorted[sorted.Count - 1] - sorted[0] == sorted.Count - 1)
                return $"positions {sorted[0]}-{sorted[sorted.Count - 1]} of {total}";

            return $"{sorted.Count} positions starting at {sorted[0]} of {total}";
        }

        // Can be used to not log moves without changes.
        private string Signature(IEnumerable<object> nodes) => string.Join("|", nodes.Select(node =>
        {
            if (node is EditorCategory category)
                return _categories.IndexOf(category).ToString();

            var item = (EditorNode)node;
            return _parentMap.TryGetValue(item, out var owner)
                ? $"{_categories.IndexOf(owner)}:{owner.Items.IndexOf(item)}"
                : "";
        }));

        #endregion

        #region Add / remove

        public EditorCategory AddCategory(string name)
        {
            var category = new EditorCategory { Name = name, Items = new List<EditorNode>() };
            EditorCategory anchor = null;
            object firstSelected = _selectionOrder.FirstOrDefault();

            if (firstSelected is EditorCategory selectedCategory)
                anchor = selectedCategory;
            else if (firstSelected is EditorNode selectedItem && _parentMap.TryGetValue(selectedItem, out var owner))
                anchor = owner;

            int anchorIndex = anchor != null ? _categories.IndexOf(anchor) : -1;

            if (anchorIndex >= 0)
                _categories.Insert(anchorIndex + 1, category);
            else
                _categories.Add(category);

            PinVisible(category);
            RebuildLayout();
            ScrollNodeIntoView(category);
            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            Report($"Added category '{category.Name}' at {NewNodeLocation(new[] { category })}.");
            return category;
        }

        public EditorNode AddItem(string title, string thumbnailUrl, string id = null, ItemRarity rarity = ItemRarity.None) // Adds child node.
        {
            EditorCategory targetCategory = null;
            int insertIndex = -1;

            object firstSelected = _selectionOrder.FirstOrDefault();
            if (firstSelected is EditorCategory category)
            {
                targetCategory = category;
            }
            else if (firstSelected is EditorNode existingItem && _parentMap.TryGetValue(existingItem, out var owner))
            {
                targetCategory = owner;
                insertIndex = owner.Items.IndexOf(existingItem) + 1;
            }
            else if (_categories.Count > 0)
            {
                targetCategory = _categories[0];
            }

            if (targetCategory == null)
                return null;

            var newItem = new EditorNode
            {
                Id = id ?? Guid.NewGuid().ToString(),
                Title = string.IsNullOrEmpty(title) ? "New Item" : title,
                ThumbnailUrl = thumbnailUrl,
                Rarity = rarity
            };

            if (insertIndex < 0 || insertIndex > targetCategory.Items.Count)
                targetCategory.Items.Add(newItem);
            else
                targetCategory.Items.Insert(insertIndex, newItem);

            _parentMap[newItem] = targetCategory;
            MaybeAutoExpand(targetCategory);

            PinVisible(newItem);
            RebuildLayout();
            ScrollNodeIntoView(newItem);
            Invalidate();
            DataChanged?.Invoke(this, EventArgs.Empty);
            return newItem;
        }

        // Returns true if nodes were deleted, false if nothing selected or a handler cancelled.
        public bool RemoveSelectedNodes()
        {
            if (!CanDelete)
                return false;

            // Snapshot, since a handler (dialog) could change the selection.
            var targets = _selectionOrder.ToList();

            var before = new NodesCancelEventArgs(targets);
            OnBeforeDelete(before);
            if (before.Cancel)
                return false;

            string deleted = Describe(targets); // Before nodes are removed.

            foreach (var category in targets.OfType<EditorCategory>())
            {
                foreach (var item in category.Items)
                    _parentMap.Remove(item);

                _categories.Remove(category);
            }

            foreach (var item in targets.OfType<EditorNode>())
            {
                if (_parentMap.TryGetValue(item, out var owner))
                    owner.Items.Remove(item);

                _parentMap.Remove(item);
            }

            ClearSelectionInternal();
            RebuildLayout();
            Invalidate();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            DataChanged?.Invoke(this, EventArgs.Empty);

            OnAfterDelete(new NodesEventArgs(targets));
            Report($"Deleted {deleted}.");
            return true;
        }

        #endregion
    }

    public class NodesEventArgs : EventArgs
    {
        public NodesEventArgs(IEnumerable<object> nodes) { Nodes = nodes.ToList().AsReadOnly(); }

        public IReadOnlyList<object> Nodes { get; }
        public IEnumerable<EditorCategory> Categories => Nodes.OfType<EditorCategory>();
        public IEnumerable<EditorNode> Items => Nodes.OfType<EditorNode>();
    }

    public class NodesCancelEventArgs : CancelEventArgs
    {
        public NodesCancelEventArgs(IEnumerable<object> nodes) { Nodes = nodes.ToList().AsReadOnly(); }

        public IReadOnlyList<object> Nodes { get; }
        public IEnumerable<EditorCategory> Categories => Nodes.OfType<EditorCategory>();
        public IEnumerable<EditorNode> Items => Nodes.OfType<EditorNode>();
    }

    public class PasteCancelEventArgs : NodesCancelEventArgs
    {
        public PasteCancelEventArgs(IEnumerable<object> nodes, bool isCut) : base(nodes) { IsCut = isCut; }
        public bool IsCut { get; } // True = Cutting, False = Copying
    }

    public class PasteEventArgs : NodesEventArgs // Pasted Nodes
    {
        public PasteEventArgs(IEnumerable<object> nodes, bool isCut) : base(nodes) { IsCut = isCut; }
        public bool IsCut { get; }
    }

    public class RenameCancelEventArgs : CancelEventArgs
    {
        public RenameCancelEventArgs(object node, string oldName, string newName)
        {
            Node = node; OldName = oldName; NewName = newName;
        }

        public object Node { get; }
        public string OldName { get; }
        public string NewName { get; set; } // Handlers can adjust this (trim, truncate, sanitize) instead of cancelling.
    }

    public class RenameEventArgs : EventArgs
    {
        public RenameEventArgs(object node, string oldName, string newName)
        {
            Node = node; OldName = oldName; NewName = newName;
        }

        public object Node { get; }
        public string OldName { get; }
        public string NewName { get; }
    }
}