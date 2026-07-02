// QuoteViewer - A Windows XML quote viewer application
// Copyright (C) 2026 Kevin Sandal (kdsandal@gmail.com)  Version: 2.0.0
// GUID: b3e3ca57-c745-4f11-89a4-db4ab218982a
//
// QuoteViewer is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using QuoteViewer.Models;
using QuoteViewer.Services;

namespace QuoteViewer.Forms;

/// <summary>
/// Main application window.  Displays quotes loaded from an XML file in a
/// sortable, filterable two-column grid.  Supports clipboard copy, random
/// quote selection, and CSV export.
/// </summary>
internal sealed class MainForm : Form
{
    // ── State ────────────────────────────────────────────────────────────────

    /// <summary>Persisted user preferences (loaded on startup, saved on close).</summary>
    private AppPreferences _prefs = new();

    /// <summary>All quotes loaded from the current XML file (unfiltered, unsorted).</summary>
    private List<Quote> _allQuotes = [];

    /// <summary>The subset of <see cref="_allQuotes"/> currently shown in the grid
    /// after applying the active filter and sort.</summary>
    private List<Quote> _displayedQuotes = [];

    /// <summary>Full path of the currently loaded XML file, or empty when none.</summary>
    private string _currentFile = string.Empty;

    /// <summary>Name of the column currently used for sorting ("Author" or "Quote"),
    /// or empty when the grid is in natural order.</summary>
    private string _sortColumn = string.Empty;

    /// <summary>Direction of the current sort.</summary>
    private SortOrder _sortOrder = SortOrder.None;

    /// <summary>Random-number generator used by the Random Quote feature.</summary>
    private readonly Random _rng = new();

    // ── Controls ─────────────────────────────────────────────────────────────

    private MenuStrip                  _menuStrip       = null!;
    private ToolStripMenuItem          _menuSaveCsv     = null!;
    private Panel                      _toolbar         = null!;
    private Button                     _btnRandom       = null!;
    private TextBox                    _txtFilter       = null!;
    private Button                     _btnClear        = null!;
    private DataGridView               _grid            = null!;
    private DataGridViewTextBoxColumn  _colAuthor       = null!;
    private DataGridViewTextBoxColumn  _colQuote        = null!;
    private StatusStrip                _statusStrip     = null!;
    private ToolStripStatusLabel       _lblCount        = null!;
    private ToolStripStatusLabel       _lblFile         = null!;
    private ToolTip                    _tip             = null!;

    // ── Constructor ──────────────────────────────────────────────────────────

    /// <summary>Initialises all controls and wires up event handlers.</summary>
    public MainForm()
    {
        SuspendLayout();

        Text            = "QuoteViewer";
        Size            = new Size(900, 600);
        MinimumSize     = new Size(600, 400);
        StartPosition   = FormStartPosition.CenterScreen;
        Icon            = TryLoadIcon();

        _tip = new ToolTip { AutoPopDelay = 6000, InitialDelay = 400, ReshowDelay = 200, ShowAlways = true };

        BuildToolbar();
        BuildMenu();
        BuildStatusBar();   // Bottom dock must be added before Fill
        BuildGrid();        // Fill is added last so it gets the remaining space

        Load   += OnLoad;
        FormClosed += OnClosed;

        ResumeLayout(performLayout: true); // force immediate layout pass
    }

    // ── Control builders ─────────────────────────────────────────────────────

    /// <summary>Builds the menu strip with File and ? menus.</summary>
    private void BuildMenu()
    {
        _menuStrip = new MenuStrip { Font = FontService.Regular(9) };

        // File menu ────────────────────────────────────────────────────────
        var fileMenu = new ToolStripMenuItem("File");

        var menuOpen = new ToolStripMenuItem("Open Quote File…", null, (_, _) => OpenFile())
        {
            ShortcutKeys     = Keys.Control | Keys.O,
            ShowShortcutKeys = true,
            ToolTipText      = "Open an XML file containing quotes (Ctrl+O)."
        };

        _menuSaveCsv = new ToolStripMenuItem("Save As CSV…", null, (_, _) => SaveCsv())
        {
            ShortcutKeys     = Keys.Control | Keys.S,
            ShowShortcutKeys = true,
            Enabled          = false,
            ToolTipText      = "Save the currently displayed quotes to a CSV file (Ctrl+S)."
        };

        var menuExit = new ToolStripMenuItem("Exit", null, (_, _) => Close())
        {
            ShortcutKeys     = Keys.Control | Keys.X,
            ShowShortcutKeys = true,
            ToolTipText      = "Exit QuoteViewer (Ctrl+X)."
        };

        fileMenu.DropDownItems.AddRange(
        [
            menuOpen,
            new ToolStripSeparator(),
            _menuSaveCsv,
            new ToolStripSeparator(),
            menuExit
        ]);

        // ? (Help) menu ────────────────────────────────────────────────────
        var helpMenu = new ToolStripMenuItem("?");

        var menuHelp = new ToolStripMenuItem("Help", null, (_, _) => ShowHelp())
        {
            ShortcutKeys     = Keys.F1,
            ShowShortcutKeys = true,
            ToolTipText      = "Open the help documentation (F1)."
        };

        var menuAbout = new ToolStripMenuItem("About", null, (_, _) => ShowAbout())
        {
            ShortcutKeys     = Keys.Control | Keys.F1,
            ShowShortcutKeys = true,
            ToolTipText      = "Show information about QuoteViewer (Ctrl+F1)."
        };

        helpMenu.DropDownItems.AddRange([menuHelp, menuAbout]);

        _menuStrip.Items.AddRange([fileMenu, helpMenu]);
        Controls.Add(_menuStrip);
        MainMenuStrip = _menuStrip;
    }

    /// <summary>
    /// Builds the toolbar panel containing the Random Quote button, the
    /// filter text box (with black border), and the Clear filter button.
    /// </summary>
    private void BuildToolbar()
    {
        _toolbar = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 36,
            BackColor = SystemColors.Control
        };

        // Random Quote button ──────────────────────────────────────────────
        _btnRandom = new Button
        {
            Text      = "Random Quote",
            Width     = 114,
            Height    = 26,
            Location  = new Point(6, 5),
            FlatStyle = FlatStyle.Flat,
            Font      = FontService.Regular(9),
            ForeColor = Color.Black,
            BackColor = SystemColors.Control
        };
        _btnRandom.FlatAppearance.BorderColor = Color.Black;
        _btnRandom.FlatAppearance.BorderSize  = 1;
        _btnRandom.Click += (_, _) => PickRandomQuote();
        _tip.SetToolTip(_btnRandom,
            "Pick a random quote, copy it to the clipboard, and scroll to it in the grid (Ctrl+Q).");

        // Filter label ─────────────────────────────────────────────────────
        var lblFilter = new Label
        {
            Text      = "Filter:",
            Width     = 42,
            Height    = 26,
            Location  = new Point(128, 8),
            Font      = FontService.Regular(9),
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _tip.SetToolTip(lblFilter, "Type to filter quotes by their text (Ctrl+R to focus).");

        // Filter text box ──────────────────────────────────────────────────
        _txtFilter = new TextBox
        {
            Height      = 24,
            Location    = new Point(172, 6),
            Font        = FontService.Regular(9),
            ForeColor   = Color.Black,
            BorderStyle = BorderStyle.FixedSingle
        };
        _txtFilter.TextChanged += (_, _) => ApplyFilterAndSort();
        _tip.SetToolTip(_txtFilter,
            "Type here to filter quotes by text (Ctrl+R). Clear the field to show all quotes.");

        // Clear filter button ──────────────────────────────────────────────
        _btnClear = new Button
        {
            Text      = "✕",
            Width     = 26,
            Height    = 26,
            FlatStyle = FlatStyle.Flat,
            Font      = FontService.Regular(9),
            ForeColor = Color.Black,
            BackColor = SystemColors.Control
        };
        _btnClear.FlatAppearance.BorderColor = Color.Black;
        _btnClear.FlatAppearance.BorderSize  = 1;
        _btnClear.Click += (_, _) => { _txtFilter.Clear(); _txtFilter.Focus(); };
        _tip.SetToolTip(_btnClear, "Clear the filter field and show all quotes.");

        _toolbar.Controls.AddRange([_btnRandom, lblFilter, _txtFilter, _btnClear]);
        _toolbar.Resize += PositionToolbarControls;

        Controls.Add(_toolbar);
    }

    /// <summary>
    /// Repositions the filter box and clear button when the toolbar is resized
    /// so they stay flush with the right edge.
    /// </summary>
    /// <param name="sender">The toolbar panel.</param>
    /// <param name="e">Event arguments (unused).</param>
    private void PositionToolbarControls(object? sender, EventArgs e)
    {
        int cy    = (_toolbar.Height - 26) / 2;
        int right = _toolbar.ClientSize.Width - 6;

        _btnClear.Location    = new Point(right - _btnClear.Width, cy);
        int filterRight       = _btnClear.Left - 4;
        _txtFilter.Width      = Math.Max(60, filterRight - _txtFilter.Left);
        _txtFilter.Location   = new Point(_txtFilter.Left, cy + 1);
    }

    /// <summary>
    /// Builds the <see cref="DataGridView"/> with two text columns (Author and Quote),
    /// alternating row colours, and full-row selection.
    /// </summary>
    private void BuildGrid()
    {
        _colAuthor = new DataGridViewTextBoxColumn
        {
            Name        = "Author",
            HeaderText  = "Author",
            Width       = 180,
            MinimumWidth = 60,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                WrapMode  = DataGridViewTriState.True,
                Font      = FontService.Regular(9),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                Padding = new Padding(3, 2, 3, 2)
            },
            SortMode = DataGridViewColumnSortMode.Programmatic
        };

        _colQuote = new DataGridViewTextBoxColumn
        {
            Name         = "Quote",
            HeaderText   = "Quote",
            Width        = 400,
            MinimumWidth = 100,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                WrapMode  = DataGridViewTriState.True,
                Font      = FontService.Regular(9),
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                Padding   = new Padding(3, 2, 3, 2)
            },
            SortMode = DataGridViewColumnSortMode.Programmatic
        };

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = true,
            AllowUserToResizeColumns = true,
            MultiSelect = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            GridColor = Color.Silver,
            BorderStyle = BorderStyle.Fixed3D,
            ScrollBars = ScrollBars.Both,
            Font = FontService.Regular(9),
           ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = FontService.Semibold(9),
                SelectionBackColor = Color.Wheat,
                SelectionForeColor = Color.Wheat,
                BackColor = Color.Wheat,
                ForeColor = Color.Black,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            },

            RowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                SelectionBackColor = Color.SteelBlue,
                SelectionForeColor = Color.White
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.LightBlue,
                SelectionBackColor = Color.SteelBlue,
                SelectionForeColor = Color.White
            }
        };


        

        _grid.Columns.AddRange([_colAuthor, _colQuote]);
        _grid.ColumnHeaderMouseClick += OnColumnHeaderClick;
        _grid.CellClick              += OnCellClick;

        _tip.SetToolTip(_grid,
            "Click a row to copy the quote to the clipboard. " +
            "Click a column header to sort ascending or descending.");

        Controls.Add(_grid);

        // Must be set after construction — setting this inside the object
        // initialiser is silently ignored by WinForms on many Windows themes.
        _grid.EnableHeadersVisualStyles = false;
        _grid.BringToFront();
        _grid.ColumnHeadersVisible = true;
        _grid.ColumnHeadersHeight = 24;
        _grid.Refresh();
    }

    /// <summary>Builds the status strip showing the quote count and current file path.</summary>
    private void BuildStatusBar()
    {
        _lblCount = new ToolStripStatusLabel
        {
            Text        = "No file loaded",
            BorderSides = ToolStripStatusLabelBorderSides.Right,
            BorderStyle = Border3DStyle.Etched,
            AutoSize    = false,
            Width       = 130,
            TextAlign   = ContentAlignment.MiddleLeft
        };

        _lblFile = new ToolStripStatusLabel
        {
            Text      = string.Empty,
            Spring    = true,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _statusStrip = new StatusStrip();
        _statusStrip.Items.AddRange([_lblCount, _lblFile]);
        Controls.Add(_statusStrip);
    }

    // ── Startup / shutdown ────────────────────────────────────────────────────

    /// <summary>
    /// Handles the form Load event: restores window geometry, restores column
    /// width, then loads the last-used file, the sample file, or opens the
    /// file picker.
    /// </summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">Event arguments.</param>
    private void OnLoad(object? sender, EventArgs e)
    {
        _prefs = AppPreferences.Load();
        RestoreWindowBounds();
        // Restore window state (Maximized)
        try
        {
            if (_prefs.WindowState == 2) WindowState = FormWindowState.Maximized;
            else if (_prefs.WindowState == 1) WindowState = FormWindowState.Minimized;
            else WindowState = FormWindowState.Normal;
        }
        catch { }

        if (_prefs.AuthorColumnWidth > 0)
            _colAuthor.Width = _prefs.AuthorColumnWidth;
        if (_prefs.QuoteColumnWidth > 0)
            _colQuote.Width = _prefs.QuoteColumnWidth;

        // Trigger initial toolbar layout
        PositionToolbarControls(null, EventArgs.Empty);

        // Determine which file to open
        if (!string.IsNullOrEmpty(_prefs.LastFilePath) && File.Exists(_prefs.LastFilePath))
        {
            LoadFile(_prefs.LastFilePath);
            return;
        }

        // First run — try the sample file (also extract it from the embedded resource)
        EnsureSampleFile();
        string sample = Path.Combine(AppContext.BaseDirectory, "SampleQuotes.xml");
        if (File.Exists(sample))
        {
            LoadFile(sample);
            return;
        }

        // No file available — prompt immediately
        OpenFile();
    }

    /// <summary>
    /// Handles the FormClosed event: saves window geometry, column width,
    /// and the last-loaded file path to preferences.
    /// </summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">Event arguments.</param>
    private void OnClosed(object? sender, FormClosedEventArgs e)
    {
        // Save window bounds and state. If maximized, save the restore bounds so
        // reopening restores the normal window size and position.
        try
        {
            if (WindowState == FormWindowState.Maximized)
            {
                _prefs.WindowState = 2;
                _prefs.WindowWidth = RestoreBounds.Width;
                _prefs.WindowHeight = RestoreBounds.Height;
                _prefs.WindowLeft = RestoreBounds.Left;
                _prefs.WindowTop = RestoreBounds.Top;
            }
            else if (WindowState == FormWindowState.Minimized)
            {
                _prefs.WindowState = 1;
                _prefs.WindowWidth = Width;
                _prefs.WindowHeight = Height;
                _prefs.WindowLeft = Left;
                _prefs.WindowTop = Top;
            }
            else
            {
                _prefs.WindowState = 0;
                _prefs.WindowWidth = Width;
                _prefs.WindowHeight = Height;
                _prefs.WindowLeft = Left;
                _prefs.WindowTop = Top;
            }

            _prefs.AuthorColumnWidth = _colAuthor.Width;
            _prefs.QuoteColumnWidth  = _colQuote.Width;
            _prefs.Save();
        }
        catch { /* best-effort */ }
    }

    /// <summary>
    /// Restores the main window to its previously saved size and position.
    /// Falls back to centred-on-screen when no valid position is recorded.
    /// </summary>
    private void RestoreWindowBounds()
    {
        if (_prefs.WindowWidth > 200 && _prefs.WindowHeight > 150)
            Size = new Size(_prefs.WindowWidth, _prefs.WindowHeight);

        if (_prefs.WindowLeft >= 0 && _prefs.WindowTop >= 0)
        {
            // Verify the saved position is still on a visible screen
            var savedRect = new Rectangle(_prefs.WindowLeft, _prefs.WindowTop, Width, Height);
            bool visible  = Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(savedRect));
            if (visible)
            {
                StartPosition = FormStartPosition.Manual;
                Location      = new Point(_prefs.WindowLeft, _prefs.WindowTop);
            }
        }
    }

    // ── File loading ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parses <paramref name="filePath"/> as an XML quotes file, stores the
    /// results, updates the preferences, and refreshes the grid.
    /// Shows an error dialog on failure.
    /// </summary>
    /// <param name="filePath">Full path to the XML quotes file.</param>
    private void LoadFile(string filePath)
    {
        try
        {
            _allQuotes   = XmlQuoteService.Parse(filePath);
            _currentFile = filePath;

            _prefs.LastFilePath  = filePath;
            _prefs.LastDirectory = Path.GetDirectoryName(filePath) ?? string.Empty;

            _sortColumn = string.Empty;
            _sortOrder  = SortOrder.None;
            _txtFilter.Clear();

            ApplyFilterAndSort();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"Could not load the quotes file.\n\n{ex.Message}",
                "QuoteViewer — Load Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Extracts the embedded <c>SampleQuotes.xml</c> resource to the
    /// application directory on first run so it is available as a default
    /// file without requiring the NSIS installer.
    /// </summary>
    private static void EnsureSampleFile()
    {
        string target = Path.Combine(AppContext.BaseDirectory, "SampleQuotes.xml");
        if (File.Exists(target)) return;

        var asm     = System.Reflection.Assembly.GetExecutingAssembly();
        string? res = Array.Find(asm.GetManifestResourceNames(),
                                 n => n.EndsWith("SampleQuotes.xml", StringComparison.Ordinal));
        if (res == null) return;

        try
        {
            using var stream = asm.GetManifestResourceStream(res)!;
            using var file   = File.Create(target);
            stream.CopyTo(file);
        }
        catch { /* best-effort */ }
    }

    // ── Grid data ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Filters <see cref="_allQuotes"/> by the current filter text, applies
    /// the active sort, stores the result in <see cref="_displayedQuotes"/>,
    /// and refreshes the grid.
    /// </summary>
    private void ApplyFilterAndSort()
    {
        string filter = _txtFilter.Text.Trim();

        _displayedQuotes = string.IsNullOrEmpty(filter)
            ? [.. _allQuotes]
            : [.. _allQuotes.Where(q =>
                q.Text.Contains(filter, StringComparison.OrdinalIgnoreCase))];

        if (!string.IsNullOrEmpty(_sortColumn))
        {
            bool ascending = _sortOrder == SortOrder.Ascending;
            _displayedQuotes = _sortColumn == "Author"
                ? (ascending
                    ? [.. _displayedQuotes.OrderBy(q => q.Author,  StringComparer.OrdinalIgnoreCase)]
                    : [.. _displayedQuotes.OrderByDescending(q => q.Author,  StringComparer.OrdinalIgnoreCase)])
                : (ascending
                    ? [.. _displayedQuotes.OrderBy(q => q.Text,   StringComparer.OrdinalIgnoreCase)]
                    : [.. _displayedQuotes.OrderByDescending(q => q.Text,   StringComparer.OrdinalIgnoreCase)]);
        }

        PopulateGrid();
        UpdateColumnHeaders();
        UpdateStatus();

        _menuSaveCsv.Enabled = _displayedQuotes.Count > 0;
    }

    /// <summary>
    /// Clears and repopulates the <see cref="DataGridView"/> from
    /// <see cref="_displayedQuotes"/>.
    /// </summary>
    private void PopulateGrid()
    {
        _grid.SuspendLayout();
        _grid.Rows.Clear();

        foreach (var q in _displayedQuotes)
        {
            int i = _grid.Rows.Add(q.Author, q.Text);
            _grid.Rows[i].Tag = q;
        }

        _grid.ResumeLayout();
    }

    /// <summary>
    /// Updates the column header text to show the active sort indicator.
    /// Per specification: ▼ = ascending order, ▲ = descending order.
    /// </summary>
    private void UpdateColumnHeaders()
    {
        _colAuthor.HeaderText = "Author";
        _colQuote.HeaderText  = "Quote";

        if (string.IsNullOrEmpty(_sortColumn)) return;

        string arrow = _sortOrder == SortOrder.Ascending ? " ▼" : " ▲";
        if (_sortColumn == "Author") _colAuthor.HeaderText = "Author" + arrow;
        else                          _colQuote.HeaderText  = "Quote"  + arrow;
    }

    /// <summary>Updates the status bar with the displayed-quote count and file path.</summary>
    private void UpdateStatus()
    {
        int shown = _displayedQuotes.Count;
        int total = _allQuotes.Count;

        _lblCount.Text = shown == total
            ? $"{shown} quote{(shown == 1 ? "" : "s")}"
            : $"{shown} of {total} quotes";

        _lblFile.Text = _currentFile;
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    /// <summary>
    /// Handles column-header clicks to cycle the sort between ascending,
    /// descending, and (on the same column a third time) natural order.
    /// </summary>
    /// <param name="sender">The DataGridView.</param>
    /// <param name="e">Column index and mouse information.</param>
    private void OnColumnHeaderClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        string clicked = _grid.Columns[e.ColumnIndex].Name; // "Author" or "Quote"

        if (_sortColumn == clicked)
        {
            if (_sortOrder == SortOrder.Ascending)
                _sortOrder = SortOrder.Descending;
            else
            {
                // Third click: clear sort
                _sortColumn = string.Empty;
                _sortOrder  = SortOrder.None;
            }
        }
        else
        {
            _sortColumn = clicked;
            _sortOrder  = SortOrder.Ascending;
        }

        ApplyFilterAndSort();
    }

    /// <summary>
    /// Handles row clicks: copies the clicked quote (Author + Text) to the
    /// system clipboard and briefly notes the action in the status bar.
    /// </summary>
    /// <param name="sender">The DataGridView.</param>
    /// <param name="e">Row and column indices.</param>
    private void OnCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _displayedQuotes.Count) return;

        var q = _displayedQuotes[e.RowIndex];
        try
        {
            Clipboard.SetText(q.ToString());
            _lblFile.Text = $"Copied to clipboard — {_currentFile}";
        }
        catch { /* clipboard unavailable */ }
    }

    // ── Commands ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Opens an XML file-picker dialog.  Loads the chosen file on confirmation.
    /// The dialog opens in the last-used directory, or the application folder.
    /// </summary>
    private void OpenFile()
    {
        string startDir = !string.IsNullOrEmpty(_prefs.LastDirectory) &&
                          Directory.Exists(_prefs.LastDirectory)
            ? _prefs.LastDirectory
            : AppContext.BaseDirectory;

        using var dlg = new OpenFileDialog
        {
            Title            = "Open Quote File",
            Filter           = "XML files (*.xml)|*.xml|All files (*.*)|*.*",
            FilterIndex      = 1,
            InitialDirectory = startDir
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
            LoadFile(dlg.FileName);
    }

    /// <summary>
    /// Opens a CSV save dialog and exports the currently displayed quotes.
    /// Does nothing when no quotes are displayed.
    /// </summary>
    private void SaveCsv()
    {
        if (_displayedQuotes.Count == 0) return;

        string suggested = string.IsNullOrEmpty(_currentFile)
            ? "quotes.csv"
            : Path.GetFileNameWithoutExtension(_currentFile) + ".csv";

        using var dlg = new SaveFileDialog
        {
            Title            = "Save Quotes As CSV",
            Filter           = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FilterIndex      = 1,
            DefaultExt       = "csv",
            FileName         = suggested,
            InitialDirectory = _prefs.LastDirectory
        };

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            CsvExportService.Export(dlg.FileName, _displayedQuotes);
            _lblFile.Text = $"Saved: {dlg.FileName}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"Could not save the CSV file.\n\n{ex.Message}",
                "QuoteViewer — Save Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Picks a random quote from the currently displayed list, highlights it
    /// in the grid, scrolls to it, and copies it to the clipboard.
    /// Does nothing when no quotes are displayed.
    /// </summary>
    private void PickRandomQuote()
    {
        if (_displayedQuotes.Count == 0) return;

        int rowIndex = _rng.Next(_displayedQuotes.Count);
        var q        = _displayedQuotes[rowIndex];

        _grid.ClearSelection();
        _grid.Rows[rowIndex].Selected           = true;
        _grid.FirstDisplayedScrollingRowIndex   = rowIndex;
        _grid.CurrentCell                       = _grid.Rows[rowIndex].Cells[0];

        try
        {
            Clipboard.SetText(q.ToString());
            _lblFile.Text = $"Random quote copied — {_currentFile}";
        }
        catch { /* clipboard unavailable */ }
    }

    /// <summary>Opens the help dialog showing the contents of README.md.</summary>
    private void ShowHelp()
    {
        using var dlg = new HelpForm();
        dlg.ShowDialog(this);
    }

    /// <summary>Opens the About dialog.</summary>
    private void ShowAbout()
    {
        using var dlg = new AboutForm();
        dlg.ShowDialog(this);
    }

    // ── Keyboard shortcuts ────────────────────────────────────────────────────

    /// <summary>
    /// Intercepts form-level keyboard shortcuts not tied to a menu item:
    /// <list type="bullet">
    ///   <item><description><b>Ctrl+Q</b> — triggers Random Quote.</description></item>
    ///   <item><description><b>Ctrl+R</b> — focuses the filter text box.</description></item>
    /// </list>
    /// </summary>
    /// <param name="msg">Windows message (passed through to base when not consumed).</param>
    /// <param name="keyData">Key combination pressed.</param>
    /// <returns><c>true</c> when the key was consumed; otherwise the base result.</returns>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Q)) { PickRandomQuote(); return true; }
        if (keyData == (Keys.Control | Keys.R)) { _txtFilter.Focus(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ── Icon helper ───────────────────────────────────────────────────────────

    /// <summary>
    /// Attempts to load the application icon from
    /// <c>Resources\AppIcon\appicon.png</c> in the application directory.
    /// Returns <c>null</c> on any failure.
    /// </summary>
    /// <returns>An <see cref="Icon"/>, or <c>null</c>.</returns>
    private static Icon? TryLoadIcon()
    {
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory, "Resources", "AppIcon", "appicon.png");
            if (!File.Exists(path)) return null;
            using var bmp = new Bitmap(path);
            return Icon.FromHandle(bmp.GetHicon());
        }
        catch { return null; }
    }
}
