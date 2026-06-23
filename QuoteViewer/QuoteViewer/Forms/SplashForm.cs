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
using System.Reflection;
using QuoteViewer.Services;
using System.Windows.Forms;

namespace QuoteViewer.Forms;

/// <summary>
/// Borderless splash screen displayed on application startup.
/// Shows the splash picture (loaded at compile time from an embedded resource),
/// the application name, version, author, copyright, and a clickable repository
/// URL.  Automatically dismisses after 10 seconds or immediately when the user
/// clicks anywhere on the form.
/// </summary>
internal sealed class SplashForm : Form
{
    private readonly System.Windows.Forms.Timer _timer;

    /// <summary>
    /// Initialises all splash-screen controls and starts the 10-second
    /// dismiss timer.
    /// </summary>
    public SplashForm()
    {
        // ── Form ────────────────────────────────────────────────────────────
        FormBorderStyle = FormBorderStyle.None;
        StartPosition   = FormStartPosition.CenterScreen;
        Size            = new Size(500, 310);
        BackColor       = Color.Black;      // becomes the 1-px border
        TopMost         = true;
        ShowInTaskbar   = false;

        // ── Inner panel (navy background / splash image) ─────────────────
        var inner = new Panel
        {
            BackColor = Color.FromArgb(22, 48, 82),
            Bounds    = new Rectangle(2, 2, Width - 4, Height - 4),
            Anchor    = AnchorStyles.Top | AnchorStyles.Left |
                        AnchorStyles.Bottom | AnchorStyles.Right
        };
        LoadSplashBackground(inner);    // embedded resource → panel background
        Controls.Add(inner);

        // ── App icon (appicon.png, 64×64, top-left) ──────────────────────
        var pic = new PictureBox
        {
            Bounds    = new Rectangle(24, 24, 64, 64),
            SizeMode  = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };
        TryLoadAppIcon(pic);
        inner.Controls.Add(pic);

        // ── App name ─────────────────────────────────────────────────────
        var lblName = MakeLabel(
            "QuoteViewer",
            FontService.Semibold(26),
            Color.White,
            new Rectangle(100, 20, 380, 50));
        inner.Controls.Add(lblName);

        // ── Version ──────────────────────────────────────────────────────
        var lblVer = MakeLabel(
            "Version 2.0.0",
            FontService.Regular(11),
            Color.LightSkyBlue,
            new Rectangle(100, 72, 380, 24));
        inner.Controls.Add(lblVer);

        // ── Author ───────────────────────────────────────────────────────
        var lblAuthor = MakeLabel(
            "Kevin Sandal  ·  kdsandal@gmail.com",
            FontService.Regular(10),
            Color.White,
            new Rectangle(24, 108, 450, 22));
        inner.Controls.Add(lblAuthor);

        // ── Contributor ──────────────────────────────────────────────────
        var lblContrib = MakeLabel(
            "Contributor: Replit  (https://replit.com/)",
            FontService.Regular(9),
            Color.LightGray,
            new Rectangle(24, 132, 450, 20));
        inner.Controls.Add(lblContrib);

        // ── Repository URL (clickable) ───────────────────────────────────
        var lnk = new LinkLabel
        {
            Text      = "https://codeberg.org/Paladyn451/QuoteViewer",
            Font      = FontService.Regular(9),
            LinkColor = Color.Cyan,
            Bounds    = new Rectangle(24, 156, 450, 20),
            BackColor = Color.Transparent
        };
        lnk.LinkClicked += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(
                    "https://codeberg.org/Paladyn451/QuoteViewer")
                { UseShellExecute = true });
            }
            catch { /* best-effort */ }
        };
        inner.Controls.Add(lnk);

        // ── Copyright ────────────────────────────────────────────────────
        var lblCopy = MakeLabel(
            "Copyright © 2026 Kevin Sandal   GNU General Public License v3",
            FontService.Regular(8),
            Color.Gray,
            new Rectangle(24, 220, 450, 18));
        inner.Controls.Add(lblCopy);

        // ── Dismiss hint ─────────────────────────────────────────────────
        var lblHint = MakeLabel(
            "Click anywhere to continue…",
            FontService.Italic(8),
            Color.DimGray,
            new Rectangle(24, 244, 450, 18));
        inner.Controls.Add(lblHint);

        // ── Click-to-dismiss on every surface ────────────────────────────
        foreach (Control c in new Control[] { this, inner, pic,
                     lblName, lblVer, lblAuthor, lblContrib, lblCopy, lblHint })
            c.Click += (_, _) => Dismiss();

        // ── 10-second auto-dismiss timer ─────────────────────────────────
        _timer = new System.Windows.Forms.Timer { Interval = 10000 };
        _timer.Tick += (_, _) => Dismiss();
        _timer.Start();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a transparent-background <see cref="Label"/> at the specified
    /// bounds.
    /// </summary>
    /// <param name="text">Label text.</param>
    /// <param name="font">Font to use (ownership transferred to the label).</param>
    /// <param name="fore">Foreground colour.</param>
    /// <param name="bounds">Position and size within the parent panel.</param>
    /// <returns>Configured <see cref="Label"/>.</returns>
    private static Label MakeLabel(string text, Font font, Color fore, Rectangle bounds) =>
        new()
        {
            Text      = text,
            Font      = font,
            ForeColor = fore,
            BackColor = Color.Transparent,
            Bounds    = bounds
        };

    /// <summary>
    /// Loads the splash image from the embedded resource
    /// <c>QuoteViewer.Resources.Raw.splash.png</c> and sets it as the
    /// background of <paramref name="panel"/>.  Falls back to a disk search
    /// beside the executable when the resource stream is unavailable.
    /// Silently ignores all errors — the navy <see cref="Panel.BackColor"/>
    /// is always shown when no image is found.
    /// </summary>
    /// <param name="panel">Target <see cref="Panel"/>.</param>
    private static void LoadSplashBackground(Panel panel)
    {
        try
        {
            // 1 — Try the compile-time embedded resource first.
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("QuoteViewer.Resources.Splash.splash.png");
            if (stream is not null)
            {
                panel.BackgroundImage       = new Bitmap(stream);
                panel.BackgroundImageLayout = ImageLayout.Stretch;
                return;
            }

            // 2 — Fallback: look for splash.png beside the executable.
            string[] candidates =
            [
                Path.Combine(AppContext.BaseDirectory, "splash.png"),
                Path.Combine(AppContext.BaseDirectory, "Resources", "splash.png")
            ];
            foreach (string path in candidates)
            {
                if (!File.Exists(path)) continue;
                panel.BackgroundImage       = Image.FromFile(path);
                panel.BackgroundImageLayout = ImageLayout.Stretch;
                return;
            }
        }
        catch { /* splash image is optional; navy background remains */ }
    }

    /// <summary>
    /// Attempts to load <c>appicon.png</c> from beside the executable or a
    /// <c>Resources\AppIcon</c> sub-folder into <paramref name="pic"/>.
    /// Silently ignores errors so a missing icon never prevents startup.
    /// </summary>
    /// <param name="pic">Target <see cref="PictureBox"/>.</param>
    private static void TryLoadAppIcon(PictureBox pic)
    {
        try
        {
            string[] candidates =
            [
                Path.Combine(AppContext.BaseDirectory, "appicon.png"),
                Path.Combine(AppContext.BaseDirectory, "Resources", "AppIcon", "appicon.png")
            ];
            foreach (string path in candidates)
            {
                if (!File.Exists(path)) continue;
                pic.Image = Image.FromFile(path);
                return;
            }
        }
        catch { /* icon is optional */ }
    }

    /// <summary>
    /// Stops the timer and closes the splash form.
    /// </summary>
    private void Dismiss()
    {
        _timer.Stop();
        DialogResult = DialogResult.OK;
        Close();
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }
}
