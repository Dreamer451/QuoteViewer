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

using System.Diagnostics;
using System.Linq;
using QuoteViewer.Services;
using Markdig;

namespace QuoteViewer.Forms;

/// <summary>
/// Resizable help window that reads <c>README.md</c>, converts it to HTML
/// using Markdig, and displays the result in an embedded <see cref="WebBrowser"/>.
/// </summary>
internal sealed class HelpForm : Form
{
    /// <summary>
    /// Initialises the help form, locates <c>README.md</c>, converts it to
    /// HTML, and renders it.  An error message is shown when the file is missing.
    /// </summary>
    public HelpForm()
    {
        // ── Form ────────────────────────────────────────────────────────────
        Text          = "QuoteViewer — Help";
        Size          = new Size(780, 600);
        MinimumSize   = new Size(480, 340);
        StartPosition = FormStartPosition.CenterParent;
        Icon          = TryLoadIcon();

        // ── WebBrowser ───────────────────────────────────────────────────────
        var browser = new WebBrowser
        {
            Dock                  = DockStyle.Fill,
            ScrollBarsEnabled     = true,
            IsWebBrowserContextMenuEnabled = false,
            WebBrowserShortcutsEnabled     = false,
            AllowNavigation       = false,
            AllowWebBrowserDrop   = false
        };

        // Open hyperlinks in the system browser rather than navigating inside the control.
        browser.Navigating += (_, e) =>
        {
            string url = e.Url?.ToString() ?? string.Empty;
            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch { /* best-effort */ }
            }
        };

        // ── Close button ────────────────────────────────────────────────────
        var btnClose = new Button
        {
            Text         = "Close",
            DialogResult = DialogResult.OK,
            Width        = 80,
            Height       = 28,
            Anchor       = AnchorStyles.Bottom | AnchorStyles.Right
        };

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
        btnClose.Location = new Point(bottomPanel.Width - 88, 6);
        bottomPanel.Controls.Add(btnClose);
        bottomPanel.Resize += (_, _) =>
            btnClose.Location = new Point(bottomPanel.Width - 88, 6);

        Controls.Add(browser);
        Controls.Add(bottomPanel);
        AcceptButton = btnClose;

        // ── Load content after the form is ready ────────────────────────────
        Load += (_, _) =>
        {
            RestoreWindowBounds();
            browser.DocumentText = BuildHtml();
        };

        FormClosed += (_, _) => SaveWindowBounds();
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Finds <c>README.md</c>, converts it to HTML with Markdig, and wraps
    /// it in a lightweight styled page.
    /// </summary>
    private static string BuildHtml()
    {
        string? path = FindReadme();

        string body;
        if (path is null)
        {
            body = "<p style='color:red'>README.md was not found in the application folder.</p>";
        }
        else
        {
            try
            {
                string markdown = File.ReadAllText(path);
                var pipeline   = new MarkdownPipelineBuilder()
                    .UseAdvancedExtensions()
                    .Build();
                body = Markdown.ToHtml(markdown, pipeline);
            }
            catch (Exception ex)
            {
                body = $"<p style='color:red'>Error reading README.md:<br>{ex.Message}</p>";
            }
        }

        return $$"""
            <!DOCTYPE html>
            <html>
            <head>
            <meta charset="utf-8">
            <style>
              body   { font-family: Segoe UI, Arial, sans-serif; font-size: 13px;
                        margin: 24px 32px; color: #1a1a1a; background: #ffffff; }
              h1     { font-size: 1.6em; border-bottom: 2px solid #1a3050;
                        padding-bottom: 6px; color: #1a3050; }
              h2     { font-size: 1.25em; margin-top: 1.4em; color: #1a3050;
                        border-bottom: 1px solid #c8d8e8; padding-bottom: 4px; }
              h3     { font-size: 1.05em; margin-top: 1.2em; }
              a      { color: #0066cc; }
              code   { background: #f0f4f8; padding: 1px 4px; border-radius: 3px;
                        font-family: Consolas, monospace; font-size: 0.92em; }
              pre    { background: #f0f4f8; padding: 12px 16px; border-radius: 4px;
                        overflow-x: auto; border-left: 3px solid #1a3050; }
              pre code { background: none; padding: 0; }
              table  { border-collapse: collapse; margin: 12px 0; }
              th, td { border: 1px solid #c8d8e8; padding: 5px 12px; text-align: left; }
              th     { background: #f0f4f8; font-weight: 600; }
              hr     { border: none; border-top: 1px solid #c8d8e8; margin: 16px 0; }
              p      { line-height: 1.6; }
              ul, ol { line-height: 1.7; }
            </style>
            </head>
            <body>
            {{body}}
            </body>
            </html>
            """;
    }

    private void RestoreWindowBounds()
    {
        try
        {
            var prefs = AppPreferences.Load();
            if (prefs.HelpWindowWidth > 200 && prefs.HelpWindowHeight > 150)
                Size = new Size(prefs.HelpWindowWidth, prefs.HelpWindowHeight);

            if (prefs.HelpWindowLeft >= 0 && prefs.HelpWindowTop >= 0)
            {
                var savedRect = new Rectangle(prefs.HelpWindowLeft, prefs.HelpWindowTop, Width, Height);
                bool visible = Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(savedRect));
                if (visible)
                {
                    StartPosition = FormStartPosition.Manual;
                    Location = new Point(prefs.HelpWindowLeft, prefs.HelpWindowTop);
                }
            }

            if (prefs.HelpWindowState == 2) WindowState = FormWindowState.Maximized;
            else if (prefs.HelpWindowState == 1) WindowState = FormWindowState.Minimized;
            else WindowState = FormWindowState.Normal;
        }
        catch { }
    }

    private void SaveWindowBounds()
    {
        try
        {
            var prefs = AppPreferences.Load();
            if (WindowState == FormWindowState.Maximized)
            {
                prefs.HelpWindowState = 2;
                prefs.HelpWindowWidth = RestoreBounds.Width;
                prefs.HelpWindowHeight = RestoreBounds.Height;
                prefs.HelpWindowLeft = RestoreBounds.Left;
                prefs.HelpWindowTop = RestoreBounds.Top;
            }
            else if (WindowState == FormWindowState.Minimized)
            {
                prefs.HelpWindowState = 1;
                prefs.HelpWindowWidth = Width;
                prefs.HelpWindowHeight = Height;
                prefs.HelpWindowLeft = Left;
                prefs.HelpWindowTop = Top;
            }
            else
            {
                prefs.HelpWindowState = 0;
                prefs.HelpWindowWidth = Width;
                prefs.HelpWindowHeight = Height;
                prefs.HelpWindowLeft = Left;
                prefs.HelpWindowTop = Top;
            }
            prefs.Save();
        }
        catch { }
    }

    /// <summary>
    /// Searches for <c>README.md</c> beside the executable and in parent
    /// directories (to work in both installed and developer layouts).
    /// </summary>
    private static string? FindReadme()
    {
        string appDir = AppContext.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(appDir, "README.md"),
            Path.Combine(appDir, "..",  "README.md"),
            Path.Combine(appDir, "..", "..", "README.md"),
            Path.Combine(appDir, "..", "..", "..", "README.md"),
        ];
        return Array.Find(candidates, File.Exists);
    }

    /// <summary>
    /// Attempts to load the application icon from the executable folder.
    /// Returns <c>null</c> on failure.
    /// </summary>
    private static Icon? TryLoadIcon()
    {
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "qv.ico");
            if (File.Exists(path)) return new Icon(path);

            // Fallback: appicon.png
            string png = Path.Combine(AppContext.BaseDirectory, "appicon.png");
            if (!File.Exists(png)) return null;
            using var bmp = new Bitmap(png);
            return Icon.FromHandle(bmp.GetHicon());
        }
        catch { return null; }
    }
}
