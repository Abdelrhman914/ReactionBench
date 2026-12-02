using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Threading;
using System.Windows.Forms;

namespace ReactionBenchLauncher
{
    static class Program
    {
        // Filled in by the build script. The hash belongs to app\index.html as released; the certificate hash is the SHA-256 of the signing certificate.
        const string ExpectedIndexSha256 = "@@INDEX_SHA256@@";
        const string PinnedCertSha256 = "@@CERT_SHA256@@";
        const int CheckEverySeconds = 3;

        static string dir, exe, index, profile, startHash;

        [STAThread]
        static int Main(string[] args)
        {
            // command-line arguments are never used: nothing a caller passes can change what is opened
            dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            exe = Path.Combine(dir, "Reaction Bench.exe");
            index = Path.Combine(dir, "index.html");
            profile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ReactionBench", "profile");
            bool first;
            var mtx = new Mutex(true, "Local\\ReactionBenchLauncher.v2", out first);
            string bad = Verify(true);
            if (bad != null) { Alarm(bad); return 2; }
            Launch();
            if (!first) return 0; // a watcher is already running
            var t0 = DateTime.UtcNow; bool seen = false; int gone = 0;
            while (true)
            {
                Thread.Sleep(CheckEverySeconds * 1000);
                bad = Verify(false);
                if (bad != null) { KillBrowser(); Alarm(bad); return 2; }
                bool? up = BrowserUp();
                if (up == true) { seen = true; gone = 0; }
                else if (up == false && seen) { if (++gone >= 2) return 0; }
                else if (!seen && (DateTime.UtcNow - t0).TotalSeconds > 40) return 0; // cannot follow the window (default-browser fallback)
            }
        }

        static string Verify(bool initial)
        {
            if (!Integrity.SameHash(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(exe)) && !string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(exe), StringComparison.OrdinalIgnoreCase))
                return "the program is not running from its install folder";
            string r = Integrity.CheckPage(index, ExpectedIndexSha256);
            if (r != null) return r;
            r = Native.CheckSignature(exe, PinnedCertSha256);
            if (r != null) return r;
            try
            {
                string h = Integrity.Sha256Hex(File.ReadAllBytes(exe));
                if (initial) startHash = h; else if (!Integrity.SameHash(h, startHash)) return "the program file was replaced while running";
            }
            catch (Exception) { /* file briefly locked: next round decides */ }
            return null;
        }

        static void Alarm(string reason)
        {
            MessageBox.Show("Reaction Bench was closed because its files failed the integrity check:\n\n" + reason + ".\n\nPlease reinstall Reaction Bench from your original Setup file.", "Reaction Bench - integrity check", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
        }

        static string FindBrowser()
        {
            string pf86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)") ?? "", pf = Environment.GetEnvironmentVariable("ProgramFiles") ?? "", la = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string[] c = { Path.Combine(pf86, @"Microsoft\Edge\Application\msedge.exe"), Path.Combine(pf, @"Microsoft\Edge\Application\msedge.exe"), Path.Combine(pf, @"Google\Chrome\Application\chrome.exe"), Path.Combine(pf86, @"Google\Chrome\Application\chrome.exe"), Path.Combine(la, @"Google\Chrome\Application\chrome.exe") };
            foreach (var p in c) if (File.Exists(p)) return p;
            return null;
        }

        static void Launch()
        {
            string url = new Uri(index).AbsoluteUri + "?app=1";
            string b = FindBrowser();
            try
            {
                Directory.CreateDirectory(profile);
                if (b == null) { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); return; }
                Process.Start(new ProcessStartInfo(b, "--app=\"" + url + "\" --user-data-dir=\"" + profile + "\" --start-maximized --no-first-run --no-default-browser-check") { UseShellExecute = false });
            }
            catch (Exception) { }
        }

        static List<int> BrowserPids()
        {
            var l = new List<int>();
            using (var s = new ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name='msedge.exe' OR Name='chrome.exe'"))
            using (var r = s.Get())
                foreach (ManagementObject o in r)
                {
                    string cl = o["CommandLine"] as string;
                    if (cl != null && cl.IndexOf(profile, StringComparison.OrdinalIgnoreCase) >= 0) l.Add(Convert.ToInt32(o["ProcessId"]));
                }
            return l;
        }
        static bool? BrowserUp() { try { return BrowserPids().Count > 0; } catch (Exception) { return null; } }
        static void KillBrowser()
        {
            try { foreach (int pid in BrowserPids()) { try { Process.GetProcessById(pid).Kill(); } catch (Exception) { } } } catch (Exception) { }
        }
    }
}
