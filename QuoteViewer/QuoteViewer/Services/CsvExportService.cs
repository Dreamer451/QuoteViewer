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

using System.Text;
using QuoteViewer.Models;

namespace QuoteViewer.Services;

/// <summary>
/// Exports a collection of <see cref="Quote"/> objects to a UTF-8 CSV file
/// (with BOM for Excel compatibility) using RFC 4180 field quoting.
/// </summary>
public static class CsvExportService
{
    /// <summary>
    /// Writes <paramref name="quotes"/> to the file at
    /// <paramref name="destinationPath"/>, overwriting any existing content.
    /// The output file starts with a header row (<c>Author,Quote</c>) followed
    /// by one data row per quote.
    /// </summary>
    /// <param name="destinationPath">Full file-system path of the output CSV.</param>
    /// <param name="quotes">Quotes to export.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="quotes"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="IOException">
    /// Propagated when the destination file cannot be written.
    /// </exception>
    public static void Export(string destinationPath, IEnumerable<Quote> quotes)
    {
        ArgumentNullException.ThrowIfNull(quotes);

        using var writer = new StreamWriter(destinationPath, append: false,
                                            encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine("Author,Quote");
        foreach (var q in quotes)
            writer.WriteLine($"{Escape(q.Author)},{Escape(q.Text)}");
    }

    /// <summary>
    /// Wraps a CSV field in double quotes and escapes any embedded double-quote
    /// characters when the value contains commas, quotes, or line breaks.
    /// </summary>
    /// <param name="value">Raw field value.</param>
    /// <returns>RFC 4180-compliant CSV field representation.</returns>
    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') ||
            value.Contains('\n') || value.Contains('\r'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }
}
