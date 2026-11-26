using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using WalletScope.Models;
using WalletScope.Services;

namespace WalletScope.UI
{
    public sealed class MainWindow : Window
    {
        private readonly WalletInventoryScanner _scanner = new WalletInventoryScanner();
        private List<WalletInventoryItem> _allItems = new List<WalletInventoryItem>();
        private ScanSummary _currentSummary = new ScanSummary();
        private string _activeCategoryFilter = "ALL";
        private bool _useDemoMode;
        private readonly string _autoCaptureDir;

        private TextBlock _kpiTotalVal;
        private TextBlock _kpiBrowserVal;
        private TextBlock _kpiDesktopVal;
        private TextBlock _kpiRunningVal;
        private TextBlock _kpiScanMetaVal;
        private TextBlock _statusBannerText;
        private TextBlock _modePillText;
        private Border _modePillBorder;
        private TextBox _searchBox;
        private DataGrid _grid;
        private Button _btnFilterAll;
        private Button _btnFilterExt;
        private Button _btnFilterDesk;

        public MainWindow(bool startInDemoMode, string autoCaptureDir)
        {
            _useDemoMode = startInDemoMode;
            _autoCaptureDir = autoCaptureDir;

            Title = "WalletScope — Local Crypto Wallet Inventory Analyzer (Read-Only Metadata)";
            Width = 1320;
            Height = 820;
            MinWidth = 1080;
            MinHeight = 680;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = BrushFromHex("#0B1120");
            Foreground = BrushFromHex("#F1F5F9");
            FontFamily = new FontFamily("Segoe UI");

            Content = BuildRootLayout();

            Loaded += OnWindowLoaded;
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            ExecuteScan(_useDemoMode);
        }

        private UIElement BuildRootLayout()
        {
            Grid root = new Grid { Margin = new Thickness(24, 20, 24, 18) };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Privacy Banner
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // KPI Cards
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Toolbar
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // DataGrid
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

            // 1. HEADER
            Grid header = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel titleStack = new StackPanel { Orientation = Orientation.Vertical };
            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Border logoBadge = new Border
            {
                Width = 36,
                Height = 36,
                CornerRadius = new CornerRadius(9),
                Background = BrushFromHex("#1E3A8A"),
                BorderBrush = BrushFromHex("#38BDF8"),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 12, 0),
                Child = new TextBlock
                {
                    Text = "WS",
                    FontWeight = FontWeights.Bold,
                    FontSize = 15,
                    Foreground = BrushFromHex("#38BDF8"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            titleRow.Children.Add(logoBadge);

            titleRow.Children.Add(new TextBlock
            {
                Text = "WalletScope",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = BrushFromHex("#F8FAFC"),
                VerticalAlignment = VerticalAlignment.Center
            });

            titleRow.Children.Add(new TextBlock
            {
                Text = "  •  Local PC Crypto Wallet Inventory Analyzer",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushFromHex("#94A3B8"),
                VerticalAlignment = VerticalAlignment.Center
            });

            _modePillBorder = new Border
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(14, 2, 0, 0),
                Background = BrushFromHex("#1E293B"),
                BorderBrush = BrushFromHex("#475569"),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Center
            };
            _modePillText = new TextBlock
            {
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushFromHex("#38BDF8")
            };
            _modePillBorder.Child = _modePillText;
            titleRow.Children.Add(_modePillBorder);

            titleStack.Children.Add(titleRow);
            titleStack.Children.Add(new TextBlock
            {
                Text = "Audits browser wallet extensions (Chrome, Brave, Edge, Firefox, Vivaldi, Opera) and Windows desktop wallet installations.",
                FontSize = 12.5,
                Foreground = BrushFromHex("#64748B"),
                Margin = new Thickness(48, 3, 0, 0)
            });
            Grid.SetColumn(titleStack, 0);
            header.Children.Add(titleStack);

            StackPanel actionButtons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnLiveScan = CreateActionButton("Scan Local PC", "#0EA5E9", "#0284C7", "#FFFFFF");
            btnLiveScan.Click += (s, e) => ExecuteScan(false);

            Button btnDemoScan = CreateActionButton("Load Showcase Dataset", "#1E293B", "#334155", "#E2E8F0");
            btnDemoScan.Margin = new Thickness(8, 0, 0, 0);
            btnDemoScan.Click += (s, e) => ExecuteScan(true);

            Button btnExportJson = CreateActionButton("Export JSON", "#1E293B", "#334155", "#38BDF8");
            btnExportJson.Margin = new Thickness(8, 0, 0, 0);
            btnExportJson.Click += (s, e) => ExportReport("json");

            Button btnExportCsv = CreateActionButton("Export CSV", "#1E293B", "#334155", "#10B981");
            btnExportCsv.Margin = new Thickness(8, 0, 0, 0);
            btnExportCsv.Click += (s, e) => ExportReport("csv");

            actionButtons.Children.Add(btnLiveScan);
            actionButtons.Children.Add(btnDemoScan);
            actionButtons.Children.Add(btnExportJson);
            actionButtons.Children.Add(btnExportCsv);
            Grid.SetColumn(actionButtons, 1);
            header.Children.Add(actionButtons);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // 2. PRIVACY BOUNDARY VERIFICATION BANNER
            Border privacyBanner = new Border
            {
                Background = BrushFromHex("#06281E"),
                BorderBrush = BrushFromHex("#059669"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 9, 14, 9),
                Margin = new Thickness(0, 0, 0, 14)
            };
            Grid bannerGrid = new Grid();
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bannerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock privacyLeft = new TextBlock
            {
                Text = "STRICT NON-SENSITIVE METADATA POLICY ACTIVE  —  Never opens wallet apps; zero access to seed phrases, private keys, vaults, or balances.",
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushFromHex("#34D399"),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock privacyRight = new TextBlock
            {
                Text = "Guard: PrivacyBoundaryGuard (Read-Only Manifest & Registry)",
                FontSize = 11.5,
                Foreground = BrushFromHex("#6EE7B7"),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(privacyLeft, 0);
            Grid.SetColumn(privacyRight, 1);
            bannerGrid.Children.Add(privacyLeft);
            bannerGrid.Children.Add(privacyRight);
            privacyBanner.Child = bannerGrid;

            Grid.SetRow(privacyBanner, 1);
            root.Children.Add(privacyBanner);

            // 3. KPI CARDS ROW
            UniformGrid kpiRow = new UniformGrid { Columns = 5, Margin = new Thickness(0, 0, 0, 16) };
            kpiRow.Children.Add(CreateKpiCard("TOTAL WALLETS FOUND", out _kpiTotalVal, "#38BDF8", "Across browsers & OS", new Thickness(0, 0, 10, 0)));
            kpiRow.Children.Add(CreateKpiCard("BROWSER EXTENSIONS", out _kpiBrowserVal, "#818CF8", "Multi-profile manifest scan", new Thickness(0, 0, 10, 0)));
            kpiRow.Children.Add(CreateKpiCard("DESKTOP APPLICATIONS", out _kpiDesktopVal, "#F59E0B", "Uninstall registry & binaries", new Thickness(0, 0, 10, 0)));
            kpiRow.Children.Add(CreateKpiCard("ACTIVE PROCESSES", out _kpiRunningVal, "#10B981", "Read-only Process API check", new Thickness(0, 0, 10, 0)));
            kpiRow.Children.Add(CreateKpiCard("SCAN TELEMETRY", out _kpiScanMetaVal, "#E2E8F0", "Profiles & Registry latency", new Thickness(0)));

            Grid.SetRow(kpiRow, 2);
            root.Children.Add(kpiRow);

            // 4. FILTER & SEARCH TOOLBAR
            Grid toolbar = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(320) });

            StackPanel filterPills = new StackPanel { Orientation = Orientation.Horizontal };
            _btnFilterAll = CreateFilterButton("All Inventory", true);
            _btnFilterAll.Click += (s, e) => SetCategoryFilter("ALL");

            _btnFilterExt = CreateFilterButton("Browser Extensions", false);
            _btnFilterExt.Margin = new Thickness(8, 0, 0, 0);
            _btnFilterExt.Click += (s, e) => SetCategoryFilter("Browser Extension");

            _btnFilterDesk = CreateFilterButton("Desktop Wallets", false);
            _btnFilterDesk.Margin = new Thickness(8, 0, 0, 0);
            _btnFilterDesk.Click += (s, e) => SetCategoryFilter("Desktop Application");

            filterPills.Children.Add(_btnFilterAll);
            filterPills.Children.Add(_btnFilterExt);
            filterPills.Children.Add(_btnFilterDesk);
            Grid.SetColumn(filterPills, 0);
            toolbar.Children.Add(filterPills);

            Border searchBorder = new Border
            {
                Background = BrushFromHex("#111827"),
                BorderBrush = BrushFromHex("#334155"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(10, 5, 10, 5)
            };
            Grid searchInner = new Grid();
            searchInner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchInner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            searchInner.Children.Add(new TextBlock
            {
                Text = "Filter: ",
                Foreground = BrushFromHex("#64748B"),
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            });
            _searchBox = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = BrushFromHex("#F1F5F9"),
                CaretBrush = BrushFromHex("#38BDF8"),
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center
            };
            _searchBox.TextChanged += (s, e) => ApplyGridFilter();
            Grid.SetColumn(_searchBox, 1);
            searchInner.Children.Add(_searchBox);
            searchBorder.Child = searchInner;
            Grid.SetColumn(searchBorder, 2);
            toolbar.Children.Add(searchBorder);

            Grid.SetRow(toolbar, 3);
            root.Children.Add(toolbar);

            // 5. INVENTORY DATAGRID
            Border gridCard = new Border
            {
                Background = BrushFromHex("#111827"),
                BorderBrush = BrushFromHex("#1E293B"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(2)
            };

            _grid = BuildStyledDataGrid();
            gridCard.Child = _grid;
            Grid.SetRow(gridCard, 4);
            root.Children.Add(gridCard);

            // 6. FOOTER STATUS BAR
            Grid footer = new Grid { Margin = new Thickness(2, 10, 2, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _statusBannerText = new TextBlock
            {
                Text = "Ready.",
                FontSize = 12,
                Foreground = BrushFromHex("#94A3B8"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 0, 24, 0)
            };
            TextBlock archText = new TextBlock
            {
                Text = "C# WPF • .NET Single-File Ready • 25 Extension + 12 Desktop Signatures",
                FontSize = 11.5,
                Foreground = BrushFromHex("#64748B")
            };
            Grid.SetColumn(_statusBannerText, 0);
            Grid.SetColumn(archText, 1);
            footer.Children.Add(_statusBannerText);
            footer.Children.Add(archText);

            Grid.SetRow(footer, 5);
            root.Children.Add(footer);

            return root;
        }

        private DataGrid BuildStyledDataGrid()
        {
            DataGrid dg = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                CanUserDeleteRows = false,
                CanUserResizeRows = false,
                HeadersVisibility = DataGridHeadersVisibility.Column,
                GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                HorizontalGridLinesBrush = BrushFromHex("#1E293B"),
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = BrushFromHex("#111827"),
                RowBackground = BrushFromHex("#111827"),
                AlternatingRowBackground = BrushFromHex("#0F172A"),
                Foreground = BrushFromHex("#E2E8F0"),
                BorderThickness = new Thickness(0),
                RowHeight = 44,
                ColumnHeaderHeight = 40,
                FontSize = 12.5,
                SelectionMode = DataGridSelectionMode.Single,
                SelectionUnit = DataGridSelectionUnit.FullRow
            };

            Style headerStyle = new Style(typeof(DataGridColumnHeader));
            headerStyle.Setters.Add(new Setter(Control.BackgroundProperty, BrushFromHex("#1E293B")));
            headerStyle.Setters.Add(new Setter(Control.ForegroundProperty, BrushFromHex("#94A3B8")));
            headerStyle.Setters.Add(new Setter(Control.FontWeightProperty, FontWeights.SemiBold));
            headerStyle.Setters.Add(new Setter(Control.FontSizeProperty, 11.5));
            headerStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(14, 0, 10, 0)));
            headerStyle.Setters.Add(new Setter(Control.BorderBrushProperty, BrushFromHex("#334155")));
            headerStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0, 0, 0, 1)));
            dg.ColumnHeaderStyle = headerStyle;

            Style cellStyle = new Style(typeof(DataGridCell));
            cellStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(0)));
            cellStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(14, 0, 10, 0)));
            cellStyle.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center));
            Trigger selTrigger = new Trigger { Property = DataGridCell.IsSelectedProperty, Value = true };
            selTrigger.Setters.Add(new Setter(Control.BackgroundProperty, BrushFromHex("#1E3A8A")));
            selTrigger.Setters.Add(new Setter(Control.ForegroundProperty, BrushFromHex("#FFFFFF")));
            cellStyle.Triggers.Add(selTrigger);
            dg.CellStyle = cellStyle;

            dg.Columns.Add(CreateStarCol("WALLET NAME", "WalletName", 1.35, true, "#F8FAFC"));
            dg.Columns.Add(CreateStarCol("CATEGORY", "Category", 1.15, false, "#38BDF8"));
            dg.Columns.Add(CreateStarCol("BROWSER / HOST", "BrowserOrHost", 1.25, false, "#E2E8F0"));
            dg.Columns.Add(CreateStarCol("PROFILE / SCOPE", "ProfileName", 1.55, false, "#CBD5E1"));
            dg.Columns.Add(CreateStarCol("VERSION", "Version", 0.72, false, "#94A3B8"));
            dg.Columns.Add(CreateStarCol("INSTALLATION STATUS", "InstallStatus", 1.65, true, "#34D399"));
            dg.Columns.Add(CreateStarCol("INSTALL DATE", "InstallDate", 0.90, false, "#CBD5E1"));
            dg.Columns.Add(CreateStarCol("DETECTION SOURCE", "DetectionSource", 2.05, false, "#94A3B8"));

            return dg;
        }

        private static DataGridTextColumn CreateStarCol(string header, string bindingPath, double starWeight, bool bold, string hexColor)
        {
            Style elStyle = new Style(typeof(TextBlock));
            elStyle.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center));
            elStyle.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(12, 0, 8, 0)));
            elStyle.Setters.Add(new Setter(TextBlock.ForegroundProperty, BrushFromHex(hexColor)));
            elStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis));
            if (bold)
                elStyle.Setters.Add(new Setter(TextBlock.FontWeightProperty, FontWeights.SemiBold));

            return new DataGridTextColumn
            {
                Header = header,
                Binding = new Binding(bindingPath),
                Width = new DataGridLength(starWeight, DataGridLengthUnitType.Star),
                ElementStyle = elStyle
            };
        }

        private Border CreateKpiCard(string label, out TextBlock valueBlock, string accentHex, string subLabel, Thickness margin)
        {
            Border card = new Border
            {
                Background = BrushFromHex("#111827"),
                BorderBrush = BrushFromHex("#1E293B"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(16, 13, 16, 13),
                Margin = margin
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = BrushFromHex("#64748B")
            });
            valueBlock = new TextBlock
            {
                Text = "0",
                FontSize = 26,
                FontWeight = FontWeights.Bold,
                Foreground = BrushFromHex(accentHex),
                Margin = new Thickness(0, 4, 0, 3)
            };
            sp.Children.Add(valueBlock);
            sp.Children.Add(new TextBlock
            {
                Text = subLabel,
                FontSize = 11.5,
                Foreground = BrushFromHex("#94A3B8")
            });
            card.Child = sp;
            return card;
        }

        private static ControlTemplate CreateFlatRoundedButtonTemplate(double radius)
        {
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory border = new FrameworkElementFactory(typeof(Border));
            border.SetBinding(Border.BackgroundProperty, new Binding("Background") { RelativeSource = RelativeSource.TemplatedParent });
            border.SetBinding(Border.BorderBrushProperty, new Binding("BorderBrush") { RelativeSource = RelativeSource.TemplatedParent });
            border.SetBinding(Border.BorderThicknessProperty, new Binding("BorderThickness") { RelativeSource = RelativeSource.TemplatedParent });
            border.SetBinding(Border.PaddingProperty, new Binding("Padding") { RelativeSource = RelativeSource.TemplatedParent });
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));

            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(cp);

            tpl.VisualTree = border;
            return tpl;
        }

        private static Button CreateActionButton(string text, string bgHex, string borderHex, string fgHex)
        {
            return new Button
            {
                Content = text,
                Template = CreateFlatRoundedButtonTemplate(7),
                Padding = new Thickness(14, 8, 14, 8),
                Background = BrushFromHex(bgHex),
                BorderBrush = BrushFromHex(borderHex),
                Foreground = BrushFromHex(fgHex),
                BorderThickness = new Thickness(1),
                FontWeight = FontWeights.SemiBold,
                FontSize = 12.5,
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private static Button CreateFilterButton(string text, bool active)
        {
            return new Button
            {
                Content = text,
                Template = CreateFlatRoundedButtonTemplate(6),
                Padding = new Thickness(14, 7, 14, 7),
                Background = BrushFromHex(active ? "#1E3A8A" : "#111827"),
                BorderBrush = BrushFromHex(active ? "#38BDF8" : "#334155"),
                Foreground = BrushFromHex(active ? "#F8FAFC" : "#94A3B8"),
                BorderThickness = new Thickness(1),
                FontWeight = FontWeights.SemiBold,
                FontSize = 12,
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private void SetCategoryFilter(string category)
        {
            _activeCategoryFilter = category;
            UpdateFilterButtonVisual(_btnFilterAll, category == "ALL");
            UpdateFilterButtonVisual(_btnFilterExt, category == "Browser Extension");
            UpdateFilterButtonVisual(_btnFilterDesk, category == "Desktop Application");
            ApplyGridFilter();
        }

        private static void UpdateFilterButtonVisual(Button btn, bool active)
        {
            btn.Background = BrushFromHex(active ? "#1E3A8A" : "#111827");
            btn.BorderBrush = BrushFromHex(active ? "#38BDF8" : "#334155");
            btn.Foreground = BrushFromHex(active ? "#F8FAFC" : "#94A3B8");
        }

        private void ExecuteScan(bool demoMode)
        {
            _useDemoMode = demoMode;
            Tuple<List<WalletInventoryItem>, ScanSummary> res = demoMode
                ? _scanner.RunShowcaseDemoScan()
                : _scanner.RunLocalScan();

            _allItems = res.Item1;
            _currentSummary = res.Item2;

            _kpiTotalVal.Text = _currentSummary.TotalDetected.ToString();
            _kpiBrowserVal.Text = _currentSummary.BrowserExtensionsCount.ToString();
            _kpiDesktopVal.Text = _currentSummary.DesktopAppsCount.ToString();
            _kpiRunningVal.Text = _currentSummary.RunningProcessesCount.ToString();
            _kpiScanMetaVal.Text = _currentSummary.BrowserProfilesScanned + " prof • " + _currentSummary.ScanDurationMs + " ms";

            if (demoMode)
            {
                _modePillText.Text = "SHOWCASE AUDIT DATASET";
                _modePillText.Foreground = BrushFromHex("#FBBF24");
                _modePillBorder.BorderBrush = BrushFromHex("#D97706");
            }
            else
            {
                _modePillText.Text = "LIVE LOCAL WORKSTATION SCAN";
                _modePillText.Foreground = BrushFromHex("#38BDF8");
                _modePillBorder.BorderBrush = BrushFromHex("#0284C7");
            }

            _statusBannerText.Text = string.Format(
                "Completed {0} in {1} ms — Scanned {2} browser profiles & {3} Windows Uninstall Registry keys ({4} wallet installations indexed).",
                demoMode ? "Showcase Audit Dataset load" : "Local Workstation Scan",
                _currentSummary.ScanDurationMs,
                _currentSummary.BrowserProfilesScanned,
                _currentSummary.RegistryEntriesChecked,
                _currentSummary.TotalDetected);

            ApplyGridFilter();
        }

        private void ApplyGridFilter()
        {
            string query = (_searchBox != null ? _searchBox.Text : "").Trim();
            List<WalletInventoryItem> filtered = new List<WalletInventoryItem>();

            foreach (WalletInventoryItem item in _allItems)
            {
                if (_activeCategoryFilter != "ALL" &&
                    !string.Equals(item.Category, _activeCategoryFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(query))
                {
                    bool hit =
                        ContainsIgnoreCase(item.WalletName, query) ||
                        ContainsIgnoreCase(item.BrowserOrHost, query) ||
                        ContainsIgnoreCase(item.ProfileName, query) ||
                        ContainsIgnoreCase(item.InstallStatus, query) ||
                        ContainsIgnoreCase(item.DetectionSource, query);
                    if (!hit) continue;
                }

                filtered.Add(item);
            }

            _grid.ItemsSource = filtered;
        }

        private void ExportReport(string format)
        {
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "Export Safe Wallet Inventory Report",
                Filter = format == "json" ? "JSON Report (*.json)|*.json" : "CSV Spreadsheet (*.csv)|*.csv",
                FileName = "walletscope_inventory_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + "." + format
            };

            if (dlg.ShowDialog(this) == true)
            {
                string content = format == "json"
                    ? ReportExporter.ToJson(_allItems, _currentSummary)
                    : ReportExporter.ToCsv(_allItems);
                File.WriteAllText(dlg.FileName, content);
                _statusBannerText.Text = "Exported non-sensitive inventory report to: " + dlg.FileName;
            }
        }

        public void RunHeadlessVerificationAndCapture(string outDir)
        {
            Directory.CreateDirectory(outDir);

            // 1. Smoke-test real local engine (telemetry counts only, privacy-safe)
            Tuple<List<WalletInventoryItem>, ScanSummary> liveRes = _scanner.RunLocalScan();
            File.WriteAllText(
                Path.Combine(outDir, "engine_self_test.txt"),
                string.Format(
                    "RealEngineSmokeTest=PASS\r\nProfilesScanned={0}\r\nRegistryEntriesChecked={1}\r\nScanDurationMs={2}\r\n",
                    liveRes.Item2.BrowserProfilesScanned,
                    liveRes.Item2.RegistryEntriesChecked,
                    liveRes.Item2.ScanDurationMs));

            // 2. Load Showcase dataset and render crisp 144-DPI WPF snapshots
            ExecuteScan(true);
            RenderSnapshotAtSize(Path.Combine(outDir, "walletscope_overview.png"), 1340, 820);

            SetCategoryFilter("Browser Extension");
            RenderSnapshotAtSize(Path.Combine(outDir, "walletscope_extensions_filter.png"), 1340, 820);

            File.WriteAllText(
                Path.Combine(outDir, "sample_inventory_report.json"),
                ReportExporter.ToJson(_allItems, _currentSummary));
            File.WriteAllText(
                Path.Combine(outDir, "sample_inventory_report.csv"),
                ReportExporter.ToCsv(_allItems));
        }

        private void RenderSnapshotAtSize(string outputPath, double width, double height)
        {
            FrameworkElement rootVisual = Content as FrameworkElement;
            if (rootVisual == null) return;

            Border frame = new Border
            {
                Width = width,
                Height = height,
                Background = Background,
                Child = null
            };

            // Temporarily detach from Window so standalone visual layout renders cleanly in any session
            Content = null;
            try
            {
                frame.Child = rootVisual;
                Size sz = new Size(width, height);
                frame.Measure(sz);
                frame.Arrange(new Rect(0, 0, width, height));
                frame.UpdateLayout();
                // Pump Dispatcher once so DataGrid generates its row containers
                Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.Loaded, new Action(() => { }));
                frame.UpdateLayout();

                double dpi = 144.0;
                int pxW = (int)Math.Round(width * dpi / 96.0);
                int pxH = (int)Math.Round(height * dpi / 96.0);

                RenderTargetBitmap rtb = new RenderTargetBitmap(pxW, pxH, dpi, dpi, PixelFormats.Pbgra32);
                rtb.Render(frame);

                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    encoder.Save(fs);
                }
            }
            finally
            {
                frame.Child = null;
                Content = rootVisual;
            }
        }

        private static bool ContainsIgnoreCase(string source, string value)
        {
            return !string.IsNullOrEmpty(source) && source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static SolidColorBrush BrushFromHex(string hex)
        {
            SolidColorBrush b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            b.Freeze();
            return b;
        }
    }
}
