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

using System.Text.Json;

namespace QuoteViewer.Services;

/// <summary>
/// Persisted user preferences for QuoteViewer.
/// Stored as JSON in <c>%AppData%\QuoteViewer\settings.json</c>.
/// Call <see cref="Load"/> to read from disk and <see cref="Save"/> to persist.
/// All failures are silently swallowed — preferences are non-critical.
/// </summary>
public sealed class AppPreferences
{
    // ── Paths ────────────────────────────────────────────────────────────────

    /// <summary>Gets or sets the full path of the last successfully loaded quotes file.</summary>
    public string LastFilePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the last directory opened by the file-picker dialog.</summary>
    public string LastDirectory { get; set; } = string.Empty;

    // ── Window geometry ──────────────────────────────────────────────────────

    /// <summary>Gets or sets the saved main-window width in pixels.</summary>
    public int WindowWidth { get; set; } = 900;

    /// <summary>Gets or sets the saved main-window height in pixels.</summary>
    public int WindowHeight { get; set; } = 600;

    /// <summary>Gets or sets the saved main-window left edge position (-1 = centre on screen).</summary>
    public int WindowLeft { get; set; } = -1;

    /// <summary>Gets or sets the saved main-window top edge position (-1 = centre on screen).</summary>
    public int WindowTop { get; set; } = -1;

    // ── Grid ─────────────────────────────────────────────────────────────────

    /// <summary>Gets or sets the saved pixel width of the Author column.</summary>
    public int AuthorColumnWidth { get; set; } = 180;

    /// <summary>Gets or sets the saved pixel width of the Quote column.</summary>
    public int QuoteColumnWidth { get; set; } = 400;

    // ── Main window state ─────────────────────────────────────────────────────

    /// <summary>Gets or sets the saved main-window state (FormWindowState as int).</summary>
    public int WindowState { get; set; } = 0; // 0 = Normal, 1 = Minimized, 2 = Maximized

    // ── Help window geometry & state ──────────────────────────────────────────

    public int HelpWindowWidth { get; set; } = 780;
    public int HelpWindowHeight { get; set; } = 600;
    public int HelpWindowLeft { get; set; } = -1;
    public int HelpWindowTop { get; set; } = -1;
    public int HelpWindowState { get; set; } = 0;

    // ── Persistence ──────────────────────────────────────────────────────────

    private static readonly string SettingsDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                     "QuoteViewer");

    private static readonly string SettingsPath =
        Path.Combine(SettingsDir, "settings.json");

    private static readonly JsonSerializerOptions JsonOpts =
        new() { WriteIndented = true };

    /// <summary>
    /// Loads preferences from <c>%AppData%\QuoteViewer\settings.json</c>.
    /// Returns a default instance when the file does not exist or cannot be read.
    /// </summary>
    /// <returns>Loaded or default <see cref="AppPreferences"/>.</returns>
    public static AppPreferences Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                string json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppPreferences>(json) ?? new AppPreferences();
            }
        }
        catch { /* return defaults on any error */ }
        return new AppPreferences();
    }

    /// <summary>
    /// Saves the current preferences to
    /// <c>%AppData%\QuoteViewer\settings.json</c>.
    /// Silently ignores I/O errors.
    /// </summary>
    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDir);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, JsonOpts));
        }
        catch { /* preferences are non-critical */ }
    }
}
