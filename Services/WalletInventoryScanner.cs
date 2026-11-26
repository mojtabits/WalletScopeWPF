using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using WalletScope.Models;
using WalletScope.Security;

namespace WalletScope.Services
{
    public sealed class WalletInventoryScanner
    {
        public Tuple<List<WalletInventoryItem>, ScanSummary> RunLocalScan()
        {
            Stopwatch sw = Stopwatch.StartNew();
            List<WalletInventoryItem> results = new List<WalletInventoryItem>();
            int profilesScanned = 0;
            int registryChecked = 0;

            Dictionary<string, int> runningPids = SnapshotRunningProcessMap();

            // 1. Scan Chromium-family browsers across all profiles
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roamingApp = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            var chromiumBrowsers = new List<Tuple<string, string>>
            {
                Tuple.Create("Google Chrome", Path.Combine(localApp, @"Google\Chrome\User Data")),
                Tuple.Create("Brave Browser", Path.Combine(localApp, @"BraveSoftware\Brave-Browser\User Data")),
                Tuple.Create("Microsoft Edge", Path.Combine(localApp, @"Microsoft\Edge\User Data")),
                Tuple.Create("Vivaldi", Path.Combine(localApp, @"Vivaldi\User Data")),
                Tuple.Create("Opera", Path.Combine(roamingApp, @"Opera Software\Opera Stable"))
            };

            foreach (var browser in chromiumBrowsers)
            {
                profilesScanned += ScanChromiumUserData(browser.Item1, browser.Item2, results);
            }

            // 2. Scan Mozilla Firefox profiles (extensions.json metadata only)
            string firefoxProfilesRoot = Path.Combine(roamingApp, @"Mozilla\Firefox\Profiles");
            profilesScanned += ScanFirefoxProfiles(firefoxProfilesRoot, results);

            // 3. Scan Windows Uninstall Registry & standard install directories for Desktop Wallets
            registryChecked += ScanDesktopWallets(runningPids, results);

            sw.Stop();
            ScanSummary summary = BuildSummary(results, profilesScanned, registryChecked, sw.ElapsedMilliseconds, false);
            return Tuple.Create(results, summary);
        }

        public Tuple<List<WalletInventoryItem>, ScanSummary> RunShowcaseDemoScan()
        {
            List<WalletInventoryItem> demo = new List<WalletInventoryItem>
            {
                new WalletInventoryItem
                {
                    WalletName = "MetaMask",
                    Category = "Browser Extension",
                    BrowserOrHost = "Google Chrome",
                    ProfileName = "Default (Workstation Primary)",
                    Version = "12.8.1",
                    InstallStatus = "Installed",
                    InstallDate = "2026-03-14",
                    DetectionSource = "Chromium Extension Manifest",
                    Identifier = "nkbihfbeogaeaoehlefnkodbefgpgknn",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Rabby Wallet",
                    Category = "Browser Extension",
                    BrowserOrHost = "Brave Browser",
                    ProfileName = "Profile 1 (DeFi Audit)",
                    Version = "0.93.14",
                    InstallStatus = "Installed",
                    InstallDate = "2026-06-22",
                    DetectionSource = "Chromium Extension Manifest",
                    Identifier = "acmacodkjbdgmoleebolmdjonilkdbch",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Phantom",
                    Category = "Browser Extension",
                    BrowserOrHost = "Brave Browser",
                    ProfileName = "Profile 1 (DeFi Audit)",
                    Version = "25.4.0",
                    InstallStatus = "Installed",
                    InstallDate = "2026-05-09",
                    DetectionSource = "Chromium Extension Manifest",
                    Identifier = "bfnaelmomeimhlpmgjnjophhpkkoljpa",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Ledger Live",
                    Category = "Desktop Application",
                    BrowserOrHost = "Windows Desktop (x64)",
                    ProfileName = "Current User (HKCU)",
                    Version = "2.94.2",
                    InstallStatus = "Installed • Running (PID 9420)",
                    InstallDate = "2026-01-19",
                    DetectionSource = "Windows Uninstall Registry + Process API",
                    Identifier = "Ledger SAS",
                    IsRunning = true
                },
                new WalletInventoryItem
                {
                    WalletName = "Coinbase Wallet",
                    Category = "Browser Extension",
                    BrowserOrHost = "Microsoft Edge",
                    ProfileName = "Default (Enterprise)",
                    Version = "3.88.0",
                    InstallStatus = "Installed",
                    InstallDate = "2026-08-03",
                    DetectionSource = "Chromium Extension Manifest",
                    Identifier = "hnfanknocfeofbddgcijnmhnfnkdnaad",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Exodus",
                    Category = "Desktop Application",
                    BrowserOrHost = "Windows Desktop (x64)",
                    ProfileName = "Current User (HKCU)",
                    Version = "24.47.3",
                    InstallStatus = "Installed (Idle)",
                    InstallDate = "2026-04-11",
                    DetectionSource = "Windows Uninstall Registry",
                    Identifier = "Exodus Movement Inc.",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Keplr",
                    Category = "Browser Extension",
                    BrowserOrHost = "Google Chrome",
                    ProfileName = "Profile 2 (Research)",
                    Version = "0.12.165",
                    InstallStatus = "Installed",
                    InstallDate = "2026-07-28",
                    DetectionSource = "Chromium Extension Manifest",
                    Identifier = "dmkamcknogkgcdfhhbddcghachkejeap",
                    IsRunning = false
                },
                new WalletInventoryItem
                {
                    WalletName = "Electrum Bitcoin Wallet",
                    Category = "Desktop Application",
                    BrowserOrHost = "Windows Desktop (x64)",
                    ProfileName = "Machine-Wide (HKLM)",
                    Version = "4.5.8",
                    InstallStatus = "Installed • Running (PID 4188)",
                    InstallDate = "2026-02-07",
                    DetectionSource = "Windows Uninstall Registry + Process API",
                    Identifier = "Electrum Technologies GmbH",
                    IsRunning = true
                },
                new WalletInventoryItem
                {
                    WalletName = "MetaMask",
                    Category = "Browser Extension",
                    BrowserOrHost = "Mozilla Firefox",
                    ProfileName = "a8f3k91d.default-release",
                    Version = "12.6.0",
                    InstallStatus = "Installed",
                    InstallDate = "2026-09-15",
                    DetectionSource = "Firefox Add-ons Metadata (extensions.json)",
                    Identifier = "webextension@metamask.io",
                    IsRunning = false
                }
            };

            ScanSummary summary = BuildSummary(demo, 8, 312, 38, true);
            return Tuple.Create(demo, summary);
        }

        private static ScanSummary BuildSummary(
            List<WalletInventoryItem> items,
            int profilesScanned,
            int registryChecked,
            long elapsedMs,
            bool isDemo)
        {
            int extCount = 0;
            int deskCount = 0;
            int runningCount = 0;

            foreach (WalletInventoryItem item in items)
            {
                if (item.Category == "Browser Extension") extCount++;
                else deskCount++;
                if (item.IsRunning) runningCount++;
            }

            return new ScanSummary
            {
                TotalDetected = items.Count,
                BrowserExtensionsCount = extCount,
                DesktopAppsCount = deskCount,
                RunningProcessesCount = runningCount,
                BrowserProfilesScanned = profilesScanned,
                RegistryEntriesChecked = registryChecked,
                ScanDurationMs = Math.Max(elapsedMs, 1),
                CompletedAtUtc = DateTime.UtcNow,
                IsDemoDataset = isDemo
            };
        }

        private static Dictionary<string, int> SnapshotRunningProcessMap()
        {
            Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            try
            {
                Process[] procs = Process.GetProcesses();
                foreach (Process p in procs)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(p.ProcessName) && !map.ContainsKey(p.ProcessName))
                        {
                            map[p.ProcessName] = p.Id;
                        }
                    }
                    catch { }
                    finally
                    {
                        p.Dispose();
                    }
                }
            }
            catch { }
            return map;
        }

        private static int ScanChromiumUserData(string browserName, string userDataDir, List<WalletInventoryItem> output)
        {
            if (!Directory.Exists(userDataDir))
                return 0;

            int profilesCount = 0;
            Dictionary<string, string> profileLabels = ReadChromiumProfileLabels(userDataDir);

            List<string> candidateProfileDirs = new List<string>();
            if (Directory.Exists(Path.Combine(userDataDir, "Extensions")))
            {
                candidateProfileDirs.Add(userDataDir);
            }

            try
            {
                foreach (string subDir in Directory.GetDirectories(userDataDir))
                {
                    string folderName = Path.GetFileName(subDir);
                    if (string.Equals(folderName, "Default", StringComparison.OrdinalIgnoreCase) ||
                        folderName.StartsWith("Profile ", StringComparison.OrdinalIgnoreCase))
                    {
                        candidateProfileDirs.Add(subDir);
                    }
                }
            }
            catch { }

            foreach (string profileDir in candidateProfileDirs)
            {
                string extRoot = Path.Combine(profileDir, "Extensions");
                if (!Directory.Exists(extRoot))
                    continue;

                profilesCount++;
                string folderKey = Path.GetFileName(profileDir);
                string friendlyLabel;
                if (profileLabels.TryGetValue(folderKey, out friendlyLabel) && !string.IsNullOrWhiteSpace(friendlyLabel))
                    friendlyLabel = folderKey + " (" + friendlyLabel + ")";
                else
                    friendlyLabel = folderKey;

                try
                {
                    foreach (string extDir in Directory.GetDirectories(extRoot))
                    {
                        string extId = Path.GetFileName(extDir);
                        string canonicalWalletName;
                        if (!WalletSignatureCatalog.ChromiumExtensionWallets.TryGetValue(extId, out canonicalWalletName))
                            continue;

                        string latestVersion = "Unknown";
                        DateTime installTime = Directory.GetCreationTime(extDir);

                        string[] versionDirs = Directory.GetDirectories(extDir);
                        if (versionDirs.Length > 0)
                        {
                            Array.Sort(versionDirs, StringComparer.OrdinalIgnoreCase);
                            string newestVerDir = versionDirs[versionDirs.Length - 1];
                            latestVersion = Path.GetFileName(newestVerDir).TrimStart('_');
                            string manifestPath = Path.Combine(newestVerDir, "manifest.json");

                            if (PrivacyBoundaryGuard.IsSafeMetadataFile(manifestPath) && File.Exists(manifestPath))
                            {
                                string parsedVer = ExtractJsonField(SafeReadSmallText(manifestPath), "version");
                                if (!string.IsNullOrWhiteSpace(parsedVer))
                                    latestVersion = parsedVer;
                            }
                        }

                        output.Add(new WalletInventoryItem
                        {
                            WalletName = canonicalWalletName,
                            Category = "Browser Extension",
                            BrowserOrHost = browserName,
                            ProfileName = friendlyLabel,
                            Version = latestVersion,
                            InstallStatus = "Installed",
                            InstallDate = FormatSafeDate(installTime),
                            DetectionSource = "Chromium Extension Manifest",
                            Identifier = extId,
                            IsRunning = false
                        });
                    }
                }
                catch { }
            }

            return profilesCount;
        }

        private static Dictionary<string, string> ReadChromiumProfileLabels(string userDataDir)
        {
            Dictionary<string, string> labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                string localStatePath = Path.Combine(userDataDir, "Local State");
                if (!PrivacyBoundaryGuard.IsSafeMetadataFile(localStatePath) || !File.Exists(localStatePath))
                    return labels;

                FileInfo fi = new FileInfo(localStatePath);
                if (fi.Length > 4 * 1024 * 1024)
                    return labels;

                string raw = SafeReadSmallText(localStatePath);
                // Lightweight safe extraction of profile info_cache names without touching user data
                MatchCollection matches = Regex.Matches(
                    raw,
                    "\"(Default|Profile \\d+)\"\\s*:\\s*\\{[^{}]{0,600}?\"name\"\\s*:\\s*\"([^\"]{1,40})\"",
                    RegexOptions.IgnoreCase);

                foreach (Match m in matches)
                {
                    labels[m.Groups[1].Value] = m.Groups[2].Value;
                }
            }
            catch { }
            return labels;
        }

        private static int ScanFirefoxProfiles(string profilesRoot, List<WalletInventoryItem> output)
        {
            if (!Directory.Exists(profilesRoot))
                return 0;

            int count = 0;
            try
            {
                foreach (string profileDir in Directory.GetDirectories(profilesRoot))
                {
                    count++;
                    string extJsonPath = Path.Combine(profileDir, "extensions.json");
                    if (!PrivacyBoundaryGuard.IsSafeMetadataFile(extJsonPath) || !File.Exists(extJsonPath))
                        continue;

                    string raw = SafeReadSmallText(extJsonPath);
                    if (string.IsNullOrEmpty(raw))
                        continue;

                    foreach (var kv in WalletSignatureCatalog.FirefoxAddonKeywords)
                    {
                        if (raw.IndexOf(kv.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            DateTime dt = File.GetLastWriteTime(extJsonPath);
                            output.Add(new WalletInventoryItem
                            {
                                WalletName = kv.Value,
                                Category = "Browser Extension",
                                BrowserOrHost = "Mozilla Firefox",
                                ProfileName = Path.GetFileName(profileDir),
                                Version = "Detected",
                                InstallStatus = "Installed",
                                InstallDate = FormatSafeDate(dt),
                                DetectionSource = "Firefox Add-ons Metadata (extensions.json)",
                                Identifier = kv.Key,
                                IsRunning = false
                            });
                        }
                    }
                }
            }
            catch { }
            return count;
        }

        private static int ScanDesktopWallets(Dictionary<string, int> runningPids, List<WalletInventoryItem> output)
        {
            int checkedEntries = 0;
            HashSet<string> addedWallets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var regRoots = new List<Tuple<RegistryKey, string, string>>
            {
                Tuple.Create(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Uninstall", "Current User (HKCU)"),
                Tuple.Create(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", "Machine-Wide (HKLM)"),
                Tuple.Create(Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall", "Machine-Wide x86 (HKLM)")
            };

            foreach (var root in regRoots)
            {
                try
                {
                    using (RegistryKey uninstallKey = root.Item1.OpenSubKey(root.Item2, false))
                    {
                        if (uninstallKey == null)
                            continue;

                        string[] subKeyNames = uninstallKey.GetSubKeyNames();
                        foreach (string subName in subKeyNames)
                        {
                            checkedEntries++;
                            try
                            {
                                using (RegistryKey appKey = uninstallKey.OpenSubKey(subName, false))
                                {
                                    if (appKey == null) continue;
                                    string displayName = Convert.ToString(appKey.GetValue("DisplayName") ?? "");
                                    if (string.IsNullOrWhiteSpace(displayName)) continue;

                                    foreach (DesktopWalletSignature sig in WalletSignatureCatalog.DesktopWallets)
                                    {
                                        if (addedWallets.Contains(sig.WalletName))
                                            continue;

                                        bool matched = false;
                                        foreach (string kw in sig.RegistryKeywords)
                                        {
                                            if (displayName.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                                            {
                                                matched = true;
                                                break;
                                            }
                                        }
                                        if (!matched) continue;

                                        string version = Convert.ToString(appKey.GetValue("DisplayVersion") ?? "Installed");
                                        string publisher = Convert.ToString(appKey.GetValue("Publisher") ?? sig.PublisherHint);
                                        string rawInstallDate = Convert.ToString(appKey.GetValue("InstallDate") ?? "");
                                        string installLoc = Convert.ToString(appKey.GetValue("InstallLocation") ?? "");

                                        string formattedDate = NormalizeRegistryDate(rawInstallDate, installLoc);
                                        int pid;
                                        bool isRunning = CheckSignatureRunning(sig, runningPids, out pid);

                                        addedWallets.Add(sig.WalletName);
                                        output.Add(new WalletInventoryItem
                                        {
                                            WalletName = sig.WalletName,
                                            Category = "Desktop Application",
                                            BrowserOrHost = "Windows Desktop",
                                            ProfileName = root.Item3,
                                            Version = string.IsNullOrWhiteSpace(version) ? "Installed" : version,
                                            InstallStatus = isRunning
                                                ? "Installed • Running (PID " + pid + ")"
                                                : "Installed (Idle)",
                                            InstallDate = formattedDate,
                                            DetectionSource = isRunning
                                                ? "Windows Uninstall Registry + Process API"
                                                : "Windows Uninstall Registry",
                                            Identifier = string.IsNullOrWhiteSpace(publisher) ? sig.PublisherHint : publisher,
                                            IsRunning = isRunning
                                        });
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }

            // Secondary safe executable path existence check (portable/AppData installs without registry key)
            string[] baseProgramFolders = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            };

            foreach (DesktopWalletSignature sig in WalletSignatureCatalog.DesktopWallets)
            {
                if (addedWallets.Contains(sig.WalletName))
                    continue;

                foreach (string baseDir in baseProgramFolders)
                {
                    if (string.IsNullOrWhiteSpace(baseDir)) continue;
                    foreach (string relExe in sig.RelativeExecutableHints)
                    {
                        string candidateExe = Path.Combine(baseDir, relExe);
                        if (File.Exists(candidateExe))
                        {
                            string fileVer = "Installed";
                            try
                            {
                                FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(candidateExe);
                                if (!string.IsNullOrWhiteSpace(fvi.ProductVersion))
                                    fileVer = fvi.ProductVersion;
                            }
                            catch { }

                            int pid;
                            bool isRunning = CheckSignatureRunning(sig, runningPids, out pid);
                            addedWallets.Add(sig.WalletName);
                            output.Add(new WalletInventoryItem
                            {
                                WalletName = sig.WalletName,
                                Category = "Desktop Application",
                                BrowserOrHost = "Windows Desktop",
                                ProfileName = "AppData / ProgramFiles",
                                Version = fileVer,
                                InstallStatus = isRunning
                                    ? "Installed • Running (PID " + pid + ")"
                                    : "Installed (Idle)",
                                InstallDate = FormatSafeDate(File.GetCreationTime(candidateExe)),
                                DetectionSource = "Application Binary Metadata",
                                Identifier = sig.PublisherHint,
                                IsRunning = isRunning
                            });
                            break;
                        }
                    }
                    if (addedWallets.Contains(sig.WalletName))
                        break;
                }
            }

            return checkedEntries;
        }

        private static bool CheckSignatureRunning(DesktopWalletSignature sig, Dictionary<string, int> runningPids, out int pid)
        {
            pid = 0;
            foreach (string procName in sig.ProcessNames)
            {
                if (runningPids.TryGetValue(procName, out pid))
                    return true;
            }
            return false;
        }

        private static string NormalizeRegistryDate(string rawDate, string installLocation)
        {
            if (!string.IsNullOrWhiteSpace(rawDate) && rawDate.Length == 8)
            {
                DateTime dt;
                if (DateTime.TryParseExact(rawDate, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    return dt.ToString("yyyy-MM-dd");
            }
            if (!string.IsNullOrWhiteSpace(installLocation) && Directory.Exists(installLocation))
            {
                return FormatSafeDate(Directory.GetCreationTime(installLocation));
            }
            return "Unknown";
        }

        private static string FormatSafeDate(DateTime dt)
        {
            if (dt.Year < 2005 || dt.Year > 2100)
                return "Unknown";
            return dt.ToString("yyyy-MM-dd");
        }

        private static string SafeReadSmallText(string path)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (StreamReader sr = new StreamReader(fs))
                {
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string ExtractJsonField(string json, string fieldName)
        {
            if (string.IsNullOrEmpty(json))
                return string.Empty;
            Match m = Regex.Match(json, "\"" + Regex.Escape(fieldName) + "\"\\s*:\\s*\"([^\"]+)\"");
            return m.Success ? m.Groups[1].Value : string.Empty;
        }
    }
}
