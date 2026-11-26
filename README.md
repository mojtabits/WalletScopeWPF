# WalletScope — Local PC Crypto Wallet Inventory Analyzer (C# WPF)

[![Build Single-File Windows Release](https://github.com/mojtabits/WalletScopeWPF/actions/workflows/release-single-file.yml/badge.svg)](https://github.com/mojtabits/WalletScopeWPF/actions/workflows/release-single-file.yml)

A lightweight, read-only Windows desktop inventory utility built with **C#**, **WPF**, and **modern .NET (`net8.0-windows`)** with single-file self-contained publishing support.

![WalletScope WPF Dashboard Overview](docs/walletscope_overview.png)

## Strict Non-Sensitive Privacy Boundary

WalletScope is engineered strictly for **IT asset inventory and endpoint compliance auditing**:
- **Never** opens or interacts with wallet applications or browser runtime sessions.
- **Never** reads seed phrases, private keys, wallet vaults (`Local Extension Settings`, `IndexedDB`, `leveldb`, `.ldb`, `wallet.dat`, `seed.seco`), passwords, cookies, or token balances.
- Enforced centrally via [`PrivacyBoundaryGuard.cs`](Security/PrivacyBoundaryGuard.cs), which restricts file-system inspection exclusively to public browser extension `manifest.json` / profile label files and read-only Windows `Uninstall` Registry metadata.

## Core Capabilities

1. **Multi-Browser & Multi-Profile Extension Discovery**
   - Scans `Google Chrome`, `Brave`, `Microsoft Edge`, `Vivaldi`, `Opera` (`Default` + `Profile 1..N`), and `Mozilla Firefox` (`extensions.json`).
   - Detects 25+ Web3 wallet extensions (`MetaMask`, `Phantom`, `Rabby`, `Coinbase Wallet`, `Trust Wallet`, `OKX`, `Backpack`, `Keplr`, `Uniswap`, `Solflare`, `Zerion`, `Rainbow`, `Ledger/Ronin/Sui/Aptos/Starknet`, etc.).
   - Reports Wallet Name, Browser, Profile Name, Version, Installation Status, and Installation Date.

2. **Desktop Wallet Discovery (Windows Registry + Process API)**
   - Enumerates `HKCU` & `HKLM` (`WOW6432Node` included) `Uninstall` Registry hives plus standard `Program Files` / `LocalAppData` binary version metadata.
   - Cross-references read-only `System.Diagnostics.Process` snapshots to indicate whether an installed desktop wallet (`Ledger Live`, `Trezor Suite`, `Exodus`, `Electrum`, `Sparrow`, `Bitcoin Core`, `Atomic`, `Wasabi`, `Rabby Desktop`, etc.) is currently `Running (PID)` or `Idle`.

3. **Structured Audit Export & Single-File Publishing**
   - One-click export to **JSON** (`walletscope.inventory.v1` schema) and **CSV**.
   - Ready for single-file self-contained Windows `x64` binary distribution:
     ```powershell
     dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
     ```

## Project Structure

```text
CryptoWalletAnalyzerWPF/
├── Models/WalletInventoryItem.cs        # Strongly-typed inventory item & scan telemetry models
├── Security/PrivacyBoundaryGuard.cs     # Hard whitelist/blocklist preventing vault/key access
├── Services/WalletSignatureCatalog.cs   # 25+ extension IDs & 12+ desktop wallet signatures
├── Services/WalletInventoryScanner.cs   # Registry, multi-profile browser & Process API engine
├── Services/ReportExporter.cs           # Zero-dependency JSON & CSV report serializer
├── UI/MainWindow.cs                     # Dark-mode modern WPF dashboard
├── Program.cs                           # STAThread entry point (--demo & --capture CLI support)
├── app.manifest                         # PerMonitorV2 High-DPI + asInvoker least-privilege
└── WalletScopeWPF.csproj                # .NET 8 WPF + PublishSingleFile configuration
```
