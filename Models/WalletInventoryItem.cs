using System;

namespace WalletScope.Models
{
    public sealed class WalletInventoryItem
    {
        public string WalletName { get; set; }
        public string Category { get; set; }          // "Browser Extension" or "Desktop Application"
        public string BrowserOrHost { get; set; }     // e.g., "Google Chrome", "Brave", "Windows Desktop"
        public string ProfileName { get; set; }       // e.g., "Default", "Profile 2 (Trading)", "System / User"
        public string Version { get; set; }           // e.g., "12.6.1"
        public string InstallStatus { get; set; }     // e.g., "Installed • Running (PID 8412)" or "Installed (Idle)"
        public string InstallDate { get; set; }       // YYYY-MM-DD
        public string DetectionSource { get; set; }   // e.g., "Extension Manifest", "HKCU Uninstall Registry"
        public string Identifier { get; set; }        // Public Extension ID or Publisher
        public bool IsRunning { get; set; }
    }

    public sealed class ScanSummary
    {
        public int TotalDetected { get; set; }
        public int BrowserExtensionsCount { get; set; }
        public int DesktopAppsCount { get; set; }
        public int RunningProcessesCount { get; set; }
        public int BrowserProfilesScanned { get; set; }
        public int RegistryEntriesChecked { get; set; }
        public long ScanDurationMs { get; set; }
        public DateTime CompletedAtUtc { get; set; }
        public bool IsDemoDataset { get; set; }
    }
}
