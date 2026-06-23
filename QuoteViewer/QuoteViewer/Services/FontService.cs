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

using System.Drawing.Text;

namespace QuoteViewer.Services;

/// <summary>
/// Provides application-wide font objects backed by OpenSans-Regular.ttf and
/// OpenSans-Semibold.ttf when those files are present beside the executable
/// (or in a <c>Resources\Fonts</c> sub-folder).  Falls back to the system
/// generic sans-serif font ("Segoe UI" on Windows) when the .ttf files are
/// absent.
/// </summary>
/// <remarks>
/// The static constructor runs once before any form is created.  Fonts
/// returned by <see cref="Regular"/> and <see cref="Semibold"/> are freshly
/// allocated on every call; callers own the returned instance and should
/// dispose it when no longer needed (or pass ownership to a control).
/// </remarks>
internal static class FontService
{
    // ── Private state ────────────────────────────────────────────────────────

    private static readonly PrivateFontCollection _pfc = new();
    private static readonly FontFamily _regularFamily;
    private static readonly FontFamily _semiboldFamily;

    // ── Static constructor (runs once) ───────────────────────────────────────

    /// <summary>
    /// Initialises the font service, attempting to load OpenSans .ttf files
    /// from the executable folder and its <c>Resources\Fonts</c> sub-folder.
    /// </summary>
    static FontService()
    {
        // Always-available fallback
        FontFamily fallback = new(GenericFontFamilies.SansSerif);

        string[] searchDirs =
        [
            AppContext.BaseDirectory,
            Path.Combine(AppContext.BaseDirectory, "Resources", "Fonts")
        ];

        _regularFamily  = TryLoad("OpenSans-Regular.ttf",  searchDirs) ?? fallback;
        _semiboldFamily = TryLoad("OpenSans-Semibold.ttf", searchDirs) ?? _regularFamily;
    }

    // ── Public factory methods ───────────────────────────────────────────────

    /// <summary>
    /// Returns a new <see cref="Font"/> using OpenSans Regular (or the
    /// Segoe UI fallback) at the specified point size.
    /// </summary>
    /// <param name="size">Point size.</param>
    /// <returns>A new <see cref="Font"/> instance owned by the caller.</returns>
    public static Font Regular(float size)
        => new(_regularFamily, size, FontStyle.Regular);

    /// <summary>
    /// Returns a new <see cref="Font"/> using OpenSans Semibold (or the
    /// Segoe UI fallback with <see cref="FontStyle.Bold"/>) at the specified
    /// point size.
    /// </summary>
    /// <param name="size">Point size.</param>
    /// <returns>A new <see cref="Font"/> instance owned by the caller.</returns>
    public static Font Semibold(float size)
        => new(_semiboldFamily, size, FontStyle.Bold);

    /// <summary>
    /// Returns a new <see cref="Font"/> using OpenSans Regular (or the
    /// Segoe UI fallback) with <see cref="FontStyle.Italic"/> applied.
    /// </summary>
    /// <param name="size">Point size.</param>
    /// <returns>A new <see cref="Font"/> instance owned by the caller.</returns>
    public static Font Italic(float size)
        => new(_regularFamily, size, FontStyle.Italic);

    // ── Private helpers ──────────────────────────────────────────────────────

    /// <summary>
    /// Searches <paramref name="dirs"/> for <paramref name="fileName"/> and,
    /// if found, loads it into the shared <see cref="PrivateFontCollection"/>.
    /// </summary>
    /// <param name="fileName">Font file name (e.g. <c>OpenSans-Regular.ttf</c>).</param>
    /// <param name="dirs">Directories to search, in priority order.</param>
    /// <returns>
    /// The <see cref="FontFamily"/> added to the collection, or <c>null</c>
    /// when the file is not found or cannot be loaded.
    /// </returns>
    private static FontFamily? TryLoad(string fileName, string[] dirs)
    {
        foreach (string dir in dirs)
        {
            string path = Path.Combine(dir, fileName);
            if (!File.Exists(path)) continue;
            try
            {
                int countBefore = _pfc.Families.Length;
                _pfc.AddFontFile(path);
                if (_pfc.Families.Length > countBefore)
                    return _pfc.Families[^1];
            }
            catch { /* unreadable font file — skip */ }
        }
        return null;
    }
}
