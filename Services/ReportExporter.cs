using System;
using System.Collections.Generic;
using System.Text;
using WalletScope.Models;

namespace WalletScope.Services
{
    public static class ReportExporter
    {
        public static string ToJson(List<WalletInventoryItem> items, ScanSummary summary)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("  \"schema\": \"walletscope.inventory.v1\",");
            sb.AppendLine("  \"privacyPolicy\": \"metadata-only; zero access to seed phrases, private keys, or balances\",");
            sb.AppendLine("  \"generatedAtUtc\": \"" + summary.CompletedAtUtc.ToString("o") + "\",");
            sb.AppendLine("  \"isDemoDataset\": " + (summary.IsDemoDataset ? "true" : "false") + ",");
            sb.AppendLine("  \"summary\": {");
            sb.AppendLine("    \"totalDetected\": " + summary.TotalDetected + ",");
            sb.AppendLine("    \"browserExtensions\": " + summary.BrowserExtensionsCount + ",");
            sb.AppendLine("    \"desktopApplications\": " + summary.DesktopAppsCount + ",");
            sb.AppendLine("    \"runningProcesses\": " + summary.RunningProcessesCount + ",");
            sb.AppendLine("    \"browserProfilesScanned\": " + summary.BrowserProfilesScanned + ",");
            sb.AppendLine("    \"registryEntriesChecked\": " + summary.RegistryEntriesChecked + ",");
            sb.AppendLine("    \"scanDurationMs\": " + summary.ScanDurationMs);
            sb.AppendLine("  },");
            sb.AppendLine("  \"items\": [");
            for (int i = 0; i < items.Count; i++)
            {
                WalletInventoryItem it = items[i];
                sb.AppendLine("    {");
                sb.AppendLine("      \"walletName\": \"" + EscapeJson(it.WalletName) + "\",");
                sb.AppendLine("      \"category\": \"" + EscapeJson(it.Category) + "\",");
                sb.AppendLine("      \"browserOrHost\": \"" + EscapeJson(it.BrowserOrHost) + "\",");
                sb.AppendLine("      \"profile\": \"" + EscapeJson(it.ProfileName) + "\",");
                sb.AppendLine("      \"version\": \"" + EscapeJson(it.Version) + "\",");
                sb.AppendLine("      \"installStatus\": \"" + EscapeJson(it.InstallStatus) + "\",");
                sb.AppendLine("      \"installDate\": \"" + EscapeJson(it.InstallDate) + "\",");
                sb.AppendLine("      \"detectionSource\": \"" + EscapeJson(it.DetectionSource) + "\",");
                sb.AppendLine("      \"identifier\": \"" + EscapeJson(it.Identifier) + "\"");
                sb.Append("    }");
                sb.AppendLine(i + 1 < items.Count ? "," : "");
            }
            sb.AppendLine("  ]");
            sb.AppendLine("}");
            return sb.ToString();
        }

        public static string ToCsv(List<WalletInventoryItem> items)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("WalletName,Category,BrowserOrHost,Profile,Version,InstallStatus,InstallDate,DetectionSource,Identifier");
            foreach (WalletInventoryItem it in items)
            {
                sb.Append(EscapeCsv(it.WalletName)).Append(',');
                sb.Append(EscapeCsv(it.Category)).Append(',');
                sb.Append(EscapeCsv(it.BrowserOrHost)).Append(',');
                sb.Append(EscapeCsv(it.ProfileName)).Append(',');
                sb.Append(EscapeCsv(it.Version)).Append(',');
                sb.Append(EscapeCsv(it.InstallStatus)).Append(',');
                sb.Append(EscapeCsv(it.InstallDate)).Append(',');
                sb.Append(EscapeCsv(it.DetectionSource)).Append(',');
                sb.AppendLine(EscapeCsv(it.Identifier));
            }
            return sb.ToString();
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }

        private static string EscapeCsv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "\"\"";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
