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

using System.Runtime.InteropServices;
using QuoteViewer.Forms;

namespace QuoteViewer;

/// <summary>
/// Application entry point.
/// </summary>
internal static class Program
{
    // Unique mutex name — incorporates the project GUID to avoid collisions.
    private const string MutexName =
        "QuoteViewer-b3e3ca57-c745-4f11-89a4-db4ab218982a";

    // Win32 helpers used to surface the already-running instance.
    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    private const int SW_RESTORE = 9;

    /// <summary>
    /// Main entry point.  Enforces a single-instance constraint, then
    /// configures visual styles and DPI awareness, displays the splash screen,
    /// and opens the main window.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Attempt to create the named mutex.
        // createdNew == false  →  another instance already owns it.
        using var mutex = new Mutex(initiallyOwned: true, MutexName, out bool createdNew);

        if (!createdNew)
        {
            // Find the running instance's main window by its title and bring
            // it to the foreground (restore it if it was minimised).
            IntPtr hWnd = FindWindow(null, "QuoteViewer");
            if (hWnd != IntPtr.Zero)
            {
                ShowWindow(hWnd, SW_RESTORE);
                SetForegroundWindow(hWnd);
            }
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // DPI unaware — also declared in app.manifest; this call ensures the
        // WinForms runtime respects the setting even on .NET 9.
        Application.SetHighDpiMode(HighDpiMode.DpiUnaware);

        // Show splash screen; blocks for 10 seconds or until the user clicks it.
        using var splash = new SplashForm();
        splash.ShowDialog();

        Application.Run(new MainForm());
    }
}
