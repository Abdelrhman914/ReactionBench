using System;
using System.IO;
using System.Security.Cryptography;

namespace ReactionBenchLauncher
{
    /// <summary>Pure checks (no Windows APIs), so they can be unit tested anywhere.</summary>
    public static class Integrity
    {
        public const long MaxIndexBytes = 8 * 1024 * 1024;

        public static string Sha256Hex(byte[] data)
        {
            using (var h = SHA256.Create()) return Hex(h.ComputeHash(data));
        }
        public static string Hex(byte[] b)
        {
            var c = new char[b.Length * 2];
            for (int i = 0; i < b.Length; i++) { c[i * 2] = "0123456789abcdef"[b[i] >> 4]; c[i * 2 + 1] = "0123456789abcdef"[b[i] & 15]; }
            return new string(c);
        }
        /// <summary>Returns null when the page file is exactly the released one, otherwise a short reason.</summary>
        public static string CheckPage(string path, string expectedSha256)
        {
            try
            {
                var fi = new FileInfo(path);
                if (!fi.Exists) return "app page is missing";
                if (fi.Length <= 0 || fi.Length > MaxIndexBytes) return "app page has an unexpected size";
                string got = Sha256Hex(File.ReadAllBytes(path));
                return string.Equals(got, expectedSha256, StringComparison.OrdinalIgnoreCase) ? null : "app page was changed (SHA-256 mismatch)";
            }
            catch (Exception) { return "app page could not be read"; }
        }
        public static bool SameHash(string a, string b) { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
    }
}
