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

using System.Xml.Linq;
using QuoteViewer.Models;

namespace QuoteViewer.Services;

/// <summary>
/// Parses XML files containing quotes.
/// Handles Format A (multiple <c>&lt;Text&gt;</c> children under one
/// <c>&lt;Quote&gt;</c>) and Format B (one <c>&lt;Text&gt;</c> per
/// <c>&lt;Quote&gt;</c>), as well as files that mix both formats.
/// </summary>
public static class XmlQuoteService
{
    /// <summary>
    /// Parses the XML file at <paramref name="filePath"/> and returns a flat
    /// list of <see cref="Quote"/> objects with <see cref="Quote.OriginalIndex"/>
    /// values assigned sequentially from zero.
    /// </summary>
    /// <param name="filePath">Full path to the XML quotes file.</param>
    /// <returns>A list of parsed <see cref="Quote"/> objects.</returns>
    /// <exception cref="FileNotFoundException">
    /// Thrown when <paramref name="filePath"/> does not exist on disk.
    /// </exception>
    /// <exception cref="System.Xml.XmlException">
    /// Thrown when the file does not contain well-formed XML.
    /// </exception>
    public static List<Quote> Parse(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Quotes file not found: {filePath}", filePath);

        var doc    = XDocument.Load(filePath);
        var quotes = new List<Quote>();
        int index  = 0;

        foreach (var quoteEl in doc.Root?.Elements("Quote") ?? [])
        {
            string author = quoteEl.Element("Author")?.Value?.Trim() ?? string.Empty;

            foreach (var textEl in quoteEl.Elements("Text"))
            {
                string text = textEl.Value?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(text))
                    quotes.Add(new Quote(author, text, index++));
            }
        }

        return quotes;
    }
}
