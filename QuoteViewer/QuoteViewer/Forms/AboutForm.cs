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
using QuoteViewer.Services;

namespace QuoteViewer.Forms;

/// <summary>
/// Standard About dialog displaying the application name, version, author,
/// contributor, licence information, and a clickable repository URL.
/// Text is rendered using OpenSans (or Segoe UI as a fallback) via
/// <see cref="FontService"/>.
/// </summary>
internal sealed class AboutForm : Form
{
    /// <summary>Initialises and lays out all About-dialog controls.</summary>
    public AboutForm()
    {
        // ── Form ────────────────────────────────────────────────────────────
        Text            = "About QuoteViewer";
        Size            = new Size(440, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        MinimizeBox     = false;
        StartPosition   = FormStartPosition.CenterParent;
        Icon            = TryLoadIcon();

        // ── Icon ────────────────────────────────────────────────────────────
        var pic = new PictureBox
        {
            Bounds   = new Rectangle(20, 20, 56, 56),
            SizeMode = PictureBoxSizeMode.Zoom
        };
        TryLoadPicture(pic);
        Controls.Add(pic);

        int tx = 90;  // text column X

        // ── App name ────────────────────────────────────────────────────────
        Controls.Add(MakeLabel("QuoteViewer",
            FontService.Semibold(16),
            Color.FromArgb(22, 48, 82),
            new Rectangle(tx, 18, 330, 34)));

        // ── Version ─────────────────────────────────────────────────────────
        Controls.Add(MakeLabel("Version 2.0.3",
            FontService.Regular(10),
            Color.DimGray,
            new Rectangle(tx, 52, 330, 20)));

        // ── Description ─────────────────────────────────────────────────────
        Controls.Add(MakeLabel(
            "A Windows XML quote viewer for displaying and exporting quotes.",
            FontService.Regular(9),
            Color.Black,
            new Rectangle(20, 88, 395, 36)));

        // ── Author ──────────────────────────────────────────────────────────
        Controls.Add(MakeLabel("Author:  Kevin Sandal  (kdsandal@gmail.com)",
            FontService.Regular(9),
            Color.Black,
            new Rectangle(20, 128, 395, 20)));

        // ── Contributor ─────────────────────────────────────────────────────
        Controls.Add(MakeLabel("Contributor:  Replit  (https://replit.com/)",
            FontService.Regular(9),
            Color.Black,
            new Rectangle(20, 150, 395, 20)));

        // ── Repository ──────────────────────────────────────────────────────
        Controls.Add(MakeLabel("Source:",
            FontService.Regular(9),
            Color.Black,
            new Rectangle(20, 174, 60, 20)));

        var lnk = new LinkLabel
        {
            Text      = "https://codeberg.org/Paladyn451/QuoteViewer",
            Font      = FontService.Regular(9),
            Bounds    = new Rectangle(82, 174, 340, 20),
            LinkColor = Color.MediumBlue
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
        Controls.Add(lnk);

        // ── Separator ───────────────────────────────────────────────────────
        Controls.Add(new Label
        {
            Bounds      = new Rectangle(20, 202, 395, 1),
            BorderStyle = BorderStyle.Fixed3D
        });

        // ── Licence ─────────────────────────────────────────────────────────
        Controls.Add(MakeLabel(
            "Copyright © 2026 Kevin Sandal\r\n" +
            "GNU General Public License v3 — no warranty or guarantee.\r\n" +
            "See https://www.gnu.org/licenses/ for details.",
            FontService.Regular(8),
            Color.DimGray,
            new Rectangle(20, 210, 395, 52)));

        // ── GUID ────────────────────────────────────────────────────────────
        Controls.Add(MakeLabel("GUID: b3e3ca57-c745-4f11-89a4-db4ab218982a",
            FontService.Regular(7),
            Color.Gray,
            new Rectangle(20, 264, 395, 16)));

        // ── OK button ───────────────────────────────────────────────────────
        var btnOk = new Button
        {
            Text         = "OK",
            DialogResult = DialogResult.OK,
            Width        = 80,
            Height       = 28,
            Location     = new Point((Width - 80) / 2, 294)
        };
        Controls.Add(btnOk);
        AcceptButton = btnOk;
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a <see cref="Label"/> with the given properties.
    /// </summary>
    /// <param name="text">Display text.</param>
    /// <param name="font">Font (ownership transferred to the label).</param>
    /// <param name="fore">Foreground colour.</param>
    /// <param name="bounds">Pixel bounds within the form.</param>
    /// <returns>Configured <see cref="Label"/>.</returns>
    private static Label MakeLabel(string text, Font font, Color fore, Rectangle bounds) =>
        new()
        {
            Text      = text,
            Font      = font,
            ForeColor = fore,
            Bounds    = bounds
        };

    /// <summary>
    /// Attempts to load <c>appicon.png</c> from beside the executable or a
    /// <c>Resources\AppIcon</c> sub-folder into <paramref name="pic"/>.
    /// Silently ignores errors so a missing icon never breaks the dialog.
    /// </summary>
    /// <param name="pic">Target <see cref="PictureBox"/>.</param>
    private static void TryLoadPicture(PictureBox pic)
    {
        try
        {
            string? path = FindIconPath();
            if (path is not null)
                pic.Image = Image.FromFile(path);
        }
        catch { /* icon is optional */ }
    }

    /// <summary>
    /// Attempts to load a <see cref="Icon"/> from <c>appicon.png</c>.
    /// </summary>
    /// <returns>Loaded icon, or <c>null</c>.</returns>
    private static Icon? TryLoadIcon()
    {
        try
        {
            string? path = FindIconPath();
            if (path is null) return null;
            using var bmp = new Bitmap(path);
            return Icon.FromHandle(bmp.GetHicon());
        }
        catch { return null; }
    }

    /// <summary>
    /// Returns the first existing path for <c>appicon.png</c>, checking beside
    /// the executable first, then the <c>Resources\AppIcon</c> sub-folder.
    /// Returns <c>null</c> when the file is not found in any location.
    /// </summary>
    private static string? FindIconPath()
    {
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "appicon.png"),
            Path.Combine(AppContext.BaseDirectory, "Resources", "AppIcon", "appicon.png")
        ];
        foreach (string p in candidates)
            if (File.Exists(p)) return p;
        return null;
    }
}
