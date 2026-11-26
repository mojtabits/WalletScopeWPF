using System;
using System.Collections.Generic;

namespace WalletScope.Services
{
    public sealed class DesktopWalletSignature
    {
        public string WalletName { get; set; }
        public string[] RegistryKeywords { get; set; }
        public string[] ProcessNames { get; set; }
        public string[] RelativeExecutableHints { get; set; }
        public string PublisherHint { get; set; }
    }

    public static class WalletSignatureCatalog
    {
        // Official public Chrome/Chromium Web Store Extension IDs -> Canonical Wallet Name
        public static readonly Dictionary<string, string> ChromiumExtensionWallets =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "nkbihfbeogaeaoehlefnkodbefgpgknn", "MetaMask" },
                { "ejbalbakoplchlghecdalmeeeajnimhm", "MetaMask (Edge Store)" },
                { "bfnaelmomeimhlpmgjnjophhpkkoljpa", "Phantom" },
                { "acmacodkjbdgmoleebolmdjonilkdbch", "Rabby Wallet" },
                { "hnfanknocfeofbddgcijnmhnfnkdnaad", "Coinbase Wallet" },
                { "egjidjbpglichdcondbcbdnbeeppgdph", "Trust Wallet" },
                { "mcohilncbfahbmgdjkbpemcciiolgcge", "OKX Wallet" },
                { "aflkmfhebedbjioipglgcbcmnbpgliof", "Backpack" },
                { "dmkamcknogkgcdfhhbddcghachkejeap", "Keplr" },
                { "nnpmfplkfogfpmcngplhnbdnnilmcdcg", "Uniswap Extension" },
                { "bhhhlbepdkbapadjdnnojkbgioiodbic", "Solflare" },
                { "klghhnkeealcohjjanjjdaeeggmfmlpl", "Zerion Wallet" },
                { "opfgelmcmbiajamepnmloijbpoleiama", "Rainbow Wallet" },
                { "jiidiaalihmmhddjgbnbgdfflelocpak", "Bitget Wallet" },
                { "fnjhmkhhmkbjkkabndcnnogagogbneec", "Ronin Wallet" },
                { "opcgpfmipidbgpenhmajoajpbobppdil", "Sui Wallet (Slush)" },
                { "ejjladinnckdgjemekebdpeokbikhfci", "Petra Aptos Wallet" },
                { "dlcobpjiigpikoobohmabehhmhfoodbb", "Argent X (Starknet)" },
                { "jnlgamecbpmbajjfhmmmlhejkemejdma", "Braavos Starknet Wallet" },
                { "ibnejdfjmmkpcnlpebklmnkoeoihofec", "TronLink" },
                { "fhbohimaelbohpjbbldcngcnapndodjp", "BNB Chain Wallet" },
                { "pdliaogehgdbhbnmkklieghmmjkpigpa", "Bybit Wallet" },
                { "aiifbnbfobpmeekipheeijimdpnlpgpp", "Terra Station / Station" },
                { "fijngjgcjhjmmpcmkeiomlglpeiijkld", "Talisman Wallet" },
                { "onhogfjeacnfoofkfgppdlbmlmnplgbn", "SubWallet (Polkadot)" }
            };

        // Firefox Add-on IDs / name patterns for known crypto wallets
        public static readonly Dictionary<string, string> FirefoxAddonKeywords =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "webextension@metamask.io", "MetaMask" },
                { "phantom", "Phantom" },
                { "rabby", "Rabby Wallet" },
                { "keplr", "Keplr" },
                { "solflare", "Solflare" },
                { "trust-wallet", "Trust Wallet" }
            };

        public static readonly List<DesktopWalletSignature> DesktopWallets = new List<DesktopWalletSignature>
        {
            new DesktopWalletSignature
            {
                WalletName = "Ledger Live",
                RegistryKeywords = new[] { "Ledger Live" },
                ProcessNames = new[] { "Ledger Live" },
                RelativeExecutableHints = new[] { @"Programs\ledger-live-desktop\Ledger Live.exe", @"Ledger Live\Ledger Live.exe" },
                PublisherHint = "Ledger SAS"
            },
            new DesktopWalletSignature
            {
                WalletName = "Trezor Suite",
                RegistryKeywords = new[] { "Trezor Suite" },
                ProcessNames = new[] { "Trezor Suite" },
                RelativeExecutableHints = new[] { @"Programs\Trezor Suite\Trezor Suite.exe" },
                PublisherHint = "SatoshiLabs"
            },
            new DesktopWalletSignature
            {
                WalletName = "Exodus",
                RegistryKeywords = new[] { "Exodus" },
                ProcessNames = new[] { "Exodus" },
                RelativeExecutableHints = new[] { @"exodus\Exodus.exe" },
                PublisherHint = "Exodus Movement Inc."
            },
            new DesktopWalletSignature
            {
                WalletName = "Electrum Bitcoin Wallet",
                RegistryKeywords = new[] { "Electrum" },
                ProcessNames = new[] { "electrum", "electrum-4" },
                RelativeExecutableHints = new[] { @"Electrum\electrum.exe" },
                PublisherHint = "Electrum Technologies GmbH"
            },
            new DesktopWalletSignature
            {
                WalletName = "Sparrow Wallet",
                RegistryKeywords = new[] { "Sparrow" },
                ProcessNames = new[] { "Sparrow" },
                RelativeExecutableHints = new[] { @"Sparrow\Sparrow.exe" },
                PublisherHint = "Sparrow Wallet"
            },
            new DesktopWalletSignature
            {
                WalletName = "Atomic Wallet",
                RegistryKeywords = new[] { "Atomic Wallet" },
                ProcessNames = new[] { "Atomic Wallet" },
                RelativeExecutableHints = new[] { @"Programs\atomic\Atomic Wallet.exe" },
                PublisherHint = "Atomic Wallet"
            },
            new DesktopWalletSignature
            {
                WalletName = "Rabby Desktop",
                RegistryKeywords = new[] { "Rabby Desktop" },
                ProcessNames = new[] { "Rabby Desktop" },
                RelativeExecutableHints = new[] { @"Programs\rabby-desktop\Rabby Desktop.exe" },
                PublisherHint = "DeBank / Rabby"
            },
            new DesktopWalletSignature
            {
                WalletName = "Bitcoin Core",
                RegistryKeywords = new[] { "Bitcoin Core" },
                ProcessNames = new[] { "bitcoin-qt", "bitcoind" },
                RelativeExecutableHints = new[] { @"Bitcoin\bitcoin-qt.exe" },
                PublisherHint = "Bitcoin Core Project"
            },
            new DesktopWalletSignature
            {
                WalletName = "Wasabi Wallet",
                RegistryKeywords = new[] { "Wasabi Wallet" },
                ProcessNames = new[] { "wassabee", "WasabiWallet" },
                RelativeExecutableHints = new[] { @"WasabiWallet\wassabee.exe" },
                PublisherHint = "zkSNACKs"
            },
            new DesktopWalletSignature
            {
                WalletName = "Guarda Wallet",
                RegistryKeywords = new[] { "Guarda" },
                ProcessNames = new[] { "Guarda" },
                RelativeExecutableHints = new[] { @"Programs\Guarda\Guarda.exe" },
                PublisherHint = "Guarda"
            },
            new DesktopWalletSignature
            {
                WalletName = "Monero GUI Wallet",
                RegistryKeywords = new[] { "Monero GUI" },
                ProcessNames = new[] { "monero-wallet-gui" },
                RelativeExecutableHints = new[] { @"Monero GUI Wallet\monero-wallet-gui.exe" },
                PublisherHint = "The Monero Project"
            },
            new DesktopWalletSignature
            {
                WalletName = "Frame Desktop",
                RegistryKeywords = new[] { "Frame" },
                ProcessNames = new[] { "Frame" },
                RelativeExecutableHints = new[] { @"Programs\frame\Frame.exe" },
                PublisherHint = "Frame Labs"
            }
        };
    }
}
