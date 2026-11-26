using System;
using System.IO;

namespace WalletScope.Security
{
    /// <summary>
    /// Enforces a strict architectural boundary ensuring the analyzer ONLY reads non-sensitive
    /// installation metadata (manifest.json, Preferences profile labels, Uninstall registry keys)
    /// and NEVER opens wallet vaults, LevelDB/IndexedDB storage, keystores, or seed files.
    /// </summary>
    public static class PrivacyBoundaryGuard
    {
        private static readonly string[] ForbiddenPathSegments = new string[]
        {
            "Local Extension Settings",
            "Sync Extension Settings",
            "Managed Extension Settings",
            "IndexedDB",
            "Local Storage",
            "Session Storage",
            "leveldb",
            "keystore",
            "Keystore",
            "wallets",
            "seed.seco",
            "wallet.dat",
            "Login Data",
            "Web Data",
            "Cookies",
            "Network"
        };

        private static readonly string[] ForbiddenExtensions = new string[]
        {
            ".ldb", ".log", ".dat", ".seco", ".kdbx", ".key", ".pem", ".sqlite"
        };

        public static bool IsSafeMetadataFile(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
                return false;

            string normalized = fullPath.Replace('/', '\\');
            string fileName = Path.GetFileName(normalized);

            // Whitelist: only browser extension manifest.json, Chromium Local State, or Firefox extensions.json
            bool isAllowedMetadataJson =
                string.Equals(fileName, "manifest.json", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(fileName, "Local State", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(fileName, "Preferences", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(fileName, "extensions.json", StringComparison.OrdinalIgnoreCase);

            if (!isAllowedMetadataJson)
                return false;

            foreach (string forbidden in ForbiddenPathSegments)
            {
                if (normalized.IndexOf("\\" + forbidden + "\\", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    normalized.EndsWith("\\" + forbidden, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            string ext = Path.GetExtension(normalized);
            foreach (string badExt in ForbiddenExtensions)
            {
                if (string.Equals(ext, badExt, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }
    }
}
