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

namespace QuoteViewer.Models;

/// <summary>
/// Represents a single quote consisting of an author name and quote text.
/// One XML <c>&lt;Quote&gt;</c> element that contains multiple
/// <c>&lt;Text&gt;</c> children produces one <see cref="Quote"/> per text.
/// </summary>
public sealed class Quote
{
    /// <summary>
    /// Gets the author of the quote.
    /// Defaults to <c>"Unknown"</c> when the XML <c>Author</c> element is
    /// absent or contains only whitespace.
    /// </summary>
    public string Author { get; }

    /// <summary>Gets the body text of the quote.</summary>
    public string Text { get; }

    /// <summary>
    /// Gets the zero-based position assigned to this quote when the file was
    /// first loaded.  Used to maintain a stable alternating row-colour pattern
    /// after the grid is sorted or filtered.
    /// </summary>
    public int OriginalIndex { get; }

    /// <summary>
    /// Initialises a new <see cref="Quote"/> instance.
    /// </summary>
    /// <param name="author">
    /// Author name.  Null, empty, or whitespace is replaced with
    /// <c>"Unknown"</c>.
    /// </param>
    /// <param name="text">Quote text (trimmed).</param>
    /// <param name="originalIndex">Load-order index (0-based).</param>
    public Quote(string author, string text, int originalIndex)
    {
        Author        = string.IsNullOrWhiteSpace(author) ? "Unknown" : author.Trim();
        Text          = text.Trim();
        OriginalIndex = originalIndex;
    }

    /// <summary>
    /// Returns a clipboard-ready string in the form <c>"Author: Text"</c>.
    /// </summary>
    public override string ToString() => $@"""{Text}"" - {Author}";
}
