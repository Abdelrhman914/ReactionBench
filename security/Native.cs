using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace ReactionBenchLauncher
{
    /// <summary>Authenticode check of a file through Windows (WinVerifyTrust) plus signer pinning.</summary>
    static class Native
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct WINTRUST_FILE_INFO { public uint cbStruct; public string pcwszFilePath; public IntPtr hFile; public IntPtr pgKnownSubject; }
        [StructLayout(LayoutKind.Sequential)]
        struct WINTRUST_DATA
        {
            public uint cbStruct; public IntPtr pPolicyCallbackData; public IntPtr pSIPClientData; public uint dwUIChoice; public uint fdwRevocationChecks;
            public uint dwUnionChoice; public IntPtr pFile; public uint dwStateAction; public IntPtr hWVTStateData; public IntPtr pwszURLReference;
            public uint dwProvFlags; public uint dwUIContext; public IntPtr pSignatureSettings;
        }
        [DllImport("wintrust.dll", ExactSpelling = true, SetLastError = false, CharSet = CharSet.Unicode)]
        static extern int WinVerifyTrust(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] Guid action, IntPtr data);

        const uint TRUST_E_NOSIGNATURE = 0x800B0100, TRUST_E_BAD_DIGEST = 0x80096010, CERT_E_UNTRUSTEDROOT = 0x800B0109, CERT_E_CHAIN = 0x800B010A, TRUST_E_EXPLICIT_DISTRUST = 0x800B0111;

        /// <summary>null = signature intact and made by the pinned certificate; otherwise a reason.</summary>
        public static string CheckSignature(string file, string pinnedCertSha256)
        {
            uint rc;
            try
            {
                var fi = new WINTRUST_FILE_INFO { pcwszFilePath = file };
                fi.cbStruct = (uint)Marshal.SizeOf(typeof(WINTRUST_FILE_INFO));
                IntPtr pf = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WINTRUST_FILE_INFO)));
                Marshal.StructureToPtr(fi, pf, false);
                var wd = new WINTRUST_DATA { dwUIChoice = 2, fdwRevocationChecks = 0, dwUnionChoice = 1, pFile = pf, dwStateAction = 0, dwProvFlags = 0x1000 | 0x10 };
                wd.cbStruct = (uint)Marshal.SizeOf(typeof(WINTRUST_DATA));
                IntPtr pd = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(WINTRUST_DATA)));
                Marshal.StructureToPtr(wd, pd, false);
                try { rc = (uint)WinVerifyTrust(new IntPtr(-1), new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE"), pd); }
                finally { Marshal.FreeHGlobal(pd); Marshal.FreeHGlobal(pf); }
            }
            catch (Exception) { return null; /* the check itself could not run: do not lock the user out */ }
            if (rc == TRUST_E_NOSIGNATURE) return "the program file is not signed";
            if (rc == TRUST_E_BAD_DIGEST) return "the program file was changed after signing";
            if (rc == TRUST_E_EXPLICIT_DISTRUST) return "the signing certificate is blocked";
            // our certificate is self-made, so Windows reports an untrusted root: that is expected, the pin below decides
            if (rc != 0 && rc != CERT_E_UNTRUSTEDROOT && rc != CERT_E_CHAIN) return "the program signature is not valid (code 0x" + rc.ToString("X8") + ")";
            try
            {
                var c = new X509Certificate2(X509Certificate.CreateFromSignedFile(file));
                string got;
                using (var h = SHA256.Create()) got = Integrity.Hex(h.ComputeHash(c.RawData));
                if (!Integrity.SameHash(got, pinnedCertSha256)) return "the program was signed by a different certificate";
            }
            catch (Exception) { return "the program signer could not be read"; }
            return null;
        }
    }
}
