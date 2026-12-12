using System.Windows.Media.Imaging;
namespace Iskele;
static class FeatureTests
{
    public static int Run(string output)
    {
        output = Path.GetFullPath(output); // Relative CLI paths must produce valid Steam fixtures too.
        Directory.CreateDirectory(output);
        Settings.DirectoryOverride = Path.Combine(output, "isolated-appdata");
        var results = new List<string>();
        void Check(bool pass, string name) { results.Add((pass ? "PASS " : "FAIL ") + name); }
        try
        {
            Settings.NoSave = true;
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            Theme.LoadStyles(); Theme.Apply("midnight");
            var defaults = new Settings();
            Check(defaults.Language == "zh-CN" && defaults.HideTaskbar && defaults.HideDesktopIcons, "Clean install starts in Simplified Chinese and hides Windows shell surfaces");
            // Offline scenes must not change the interactive user's desktop.
            App.Settings.HideTaskbar = false;
            App.Settings.HideDesktopIcons = false;
            App.Settings.Language = Localization.DefaultLanguage;
            Check(Localization.T("Ayarlar") == "设置" && Tr.C.Name == "zh-CN", "Chinese lookup and culture");
            Check(Localization.F("'{0}' bulunamadı", "天津") == "找不到城市「天津」。", "Chinese formatted text retains the city name");
            Check(Localization.T("arbitrary user text") == "arbitrary user text", "User text is not translated");
            Check(WeatherService.Describe(0).Text == "晴", "Chinese weather does not interpret clear as on");
            CheckLocalizedMenus(Check);
            AppsWidget.CheckStarterMatching(output, Check);
            CheckCategories(output, Check);
            SettingsWindow.Open();
            Snapshot(app.Windows.Cast<Window>().Last(), Path.Combine(output, "settings-zh-CN.png"));
            ReviewRegressionTests.Run(output, Check);
            Check(WidgetSearch.Matches("clock", "Saat", "", "", "time"), "English search synonym");
            Check(WidgetSearch.Matches("x", "İşlemci ölçümü", "", "", "islemci olcumu"), "Turkish accent and multiword search");
            Check(!WidgetSearch.Matches("clock", "Saat", "", "", "volume"), "Unmatched query");
            var now = new DateTime(2026, 11, 17, 12, 0, 0);
            Check(Alerts.IsQuiet(now.AddHours(11), true, 22, 8), "Quiet overnight start");
            Check(Alerts.IsQuiet(now.AddHours(-5), true, 22, 8), "Quiet overnight morning");
            Check(!Alerts.IsQuiet(now, true, 22, 8), "Quiet daytime exclusion");
            Check(!Alerts.IsQuiet(now, false, 0, 0), "Quiet disabled");
            Check(Alerts.IsQuiet(now, true, 8, 18), "Quiet same-day range");
            Check(!Alerts.IsQuiet(now.Date.AddHours(8), true, 22, 8), "Quiet end exclusive");
            var renewal = new Renewal { Date = new DateTime(2026, 1, 31), Months = 1 };
            Check(renewal.Next(new DateTime(2026, 2, 1)) == new DateTime(2026, 2, 28), "Month-end renewal");
            Check(renewal.Next(new DateTime(2026, 3, 1)) == new DateTime(2026, 3, 31), "Month-end anchor preserved");
            Check(new Renewal { Date = now.Date.AddDays(-1), Months = 0 }.Next(now) < now.Date, "One-time past payment not repeated");
            Check(Automations.MeetingDue(new(now.AddMinutes(1), now.AddHours(1), "Test", false), now), "Meeting due within lead window");
            Check(!Automations.MeetingDue(new(now.AddMinutes(3), now.AddHours(1), "Test", false), now), "Meeting too early");
            Check(!Automations.MeetingDue(new(now.AddMinutes(1), now.AddHours(1), "Test", true), now), "All-day meeting excluded");
            var order = new List<int>(); DockRecovery.RecoverCore(() => order.Add(1), () => order.Add(2), () => order.Add(3));
            Check(order.SequenceEqual(new[] { 1, 2, 3 }), "Recovery refreshes displays windows then layout");
            var icon = Path.Combine(output, "game.ico"); File.WriteAllText(icon, "fixture");
            var shortcut = Path.Combine(output, "game.url");
            File.WriteAllText(shortcut, "[InternetShortcut]\nURL=steam://rungameid/123\nIconFile=" + icon);
            Check(SteamIcons.Resolve(shortcut) == icon, "Steam shortcut explicit game icon");
            File.WriteAllText(shortcut, "URL=https://example.com\nIconFile=" + icon);
            Check(SteamIcons.Resolve(shortcut) == null, "Non-Steam URL unchanged");
            var redacted = Diagnostics.Redact("token=private https://example.com/private");
            Check(!redacted.Contains("private"), "Diagnostic URL and token redaction");
            var json = System.Text.Json.JsonSerializer.Serialize(new Settings { Renewals = [renewal], QuietHours = true });
            Check(System.Text.Json.JsonSerializer.Deserialize<Settings>(json)?.Renewals.Count == 1, "Settings renewal persistence roundtrip");
            Check(AppNavigator.Wrap(-1, 3) == 2 && AppNavigator.Wrap(3, 3) == 0, "Application keyboard wrap");
            Check(!Performance.ShouldTick(false, false, false, true, false), "Hidden widgets suspended");
            Check(!Performance.ShouldTick(false, true, true, true, false), "Collapsed balloon widgets suspended");
            Check(!Performance.ShouldTick(false, true, false, false, false), "Offscreen widgets suspended");
            Check(Performance.ShouldTick(false, false, true, false, true), "Countdown timers remain active");
            Check(Performance.ShouldTick(true, false, true, false, false), "Forced initial refresh preserved");
            Check(WhatsAppNotifications.IsWhatsApp("5319275A.WhatsAppDesktop_abc", "Chat"), "WhatsApp identity filter");
            Check(!WhatsAppNotifications.IsWhatsApp("Other", "Mail"), "Other notifications excluded");
            foreach (var dpi in new[] { 96, 144, 192 })
            {
                var bounds = new RECT { Left = -1920, Top = -200, Right = 0, Bottom = 880 };
                var top = DockLayout.Edge(bounds, 60 * dpi / 96, true);
                var bottom = DockLayout.Edge(bounds, 60 * dpi / 96, false);
                Check(top.Left == -1920 && top.Top == -200 && top.Bottom - top.Top == 60 * dpi / 96, $"Second monitor negative origin / top / {dpi} DPI");
                Check(bottom.Bottom == 880 && bottom.Right == 0 && bottom.Bottom - bottom.Top == 60 * dpi / 96, $"Second monitor bottom / {dpi} DPI");
            }
            Check(DockLayout.Edge(new RECT { Bottom = 10 }, 100, false).Top == 0, "Small display thickness clamped");
            Check(!Performance.ShouldTick(false, false, false, false, false), "Fullscreen-hidden content suspended");
            App.Settings.Language = "en";
            Check(Localization.T("Ayarlar") == "Settings" && Localization.T("unknown-user-text") == "unknown-user-text", "English lookup and user text fallback");
            Check(Tr.C.Name == "en-US", "English date culture");
            SettingsWindow.Open(); Snapshot(app.Windows.Cast<Window>().Last(), Path.Combine(output, "settings-en.png"));
            App.Settings.Language = "tr";
            Check(Localization.T("Ayarlar") == "Ayarlar" && Tr.C.Name == "tr-TR", "Turkish lookup restored");
            RenderDockScenes(output, Check);
            Check(AppsWidget.MagnifyWeight(0, 100) == 1 && AppsWidget.MagnifyWeight(100, 100) == 0, "Hover wave bounded peak and support");
            Check(Math.Abs(AppsWidget.MagnifyWeight(-40, 100) - AppsWidget.MagnifyWeight(40, 100)) < 0.00001, "Hover neighbors symmetric");
            var sixty = 1d; var oneTwenty = 1d;
            for (int i = 0; i < 12; i++) sixty = AppsWidget.MagnifyApproach(sixty, 1.6, 1d / 60, .065);
            for (int i = 0; i < 24; i++) oneTwenty = AppsWidget.MagnifyApproach(oneTwenty, 1.6, 1d / 120, .065);
            Check(Math.Abs(sixty - oneTwenty) < .00001 && sixty < 1.6, "Hover frame-rate independence without overshoot");
            RenderHoverScene(output, Check);
            RenewalEditor.Open(); Snapshot(app.Windows.Cast<Window>().Last(), Path.Combine(output, "renewals.png"));
            Diagnostics.Open(); Snapshot(app.Windows.Cast<Window>().Last(), Path.Combine(output, "diagnostics.png"));
            SettingsWindow.Open();
            var settings = app.Windows.Cast<Window>().Last();
            settings.UpdateLayout();
            var scroll = FindScroll(settings); scroll?.ScrollToBottom(); settings.UpdateLayout();
            Snapshot(settings, Path.Combine(output, "settings.png"));
            foreach (Window w in app.Windows.Cast<Window>().ToArray()) w.Close();
            Check(true, "New feature windows render without exception");
            UiIntegrationChecks.Run(output,Check); // User-requested material, inline configuration, menus and spacing.
            CheckHoverStabilityScenes(Check);
            CheckScreenTimeLocalization(output, Check);
            CheckCategoryManagerLayout(output, Check);
            WidgetTooltipChecks.Run(Check);
        }
        catch (Exception ex) { results.Add("FAIL " + ex); }
        File.WriteAllLines(Path.Combine(output, "results.txt"), results);
        return results.Any(r => r.StartsWith("FAIL")) ? 1 : 0;
    }
    static void CheckScreenTimeLocalization(string output, Action<bool, string> check)
    {
        static IEnumerable<TextBlock> TextBlocks(DependencyObject element)
        {
            if (element is TextBlock text) yield return text;
            foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
                foreach (var nested in TextBlocks(child))
                    yield return nested;
        }

        var settings = App.Settings;
        var language = settings.Language;
        var trackSites = settings.TrackSites;
        var day = ScreenTime.Today;
        var original = (day.Total, day.Hours, day.Apps, day.Sites);
        try
        {
            settings.TrackSites = false;
            day.Total = 47 * 60;
            day.Hours = new int[24];
            day.Hours[15] = 17 * 60;
            day.Hours[16] = 30 * 60;
            day.Apps = new() { ["Example Editor"] = 30 * 60, ["Example Browser"] = 16 * 60, [ScreenTime.UnknownApp] = 60 };
            day.Sites = [];
            foreach (var (lang, name, minutes, hours, weekly, hourly, track, yesterday) in new[]
            {
                ("zh-CN", "屏幕使用时间", "47 分钟", "1 小时 5 分钟", "近 7 天 · 日均 6 分钟", "按小时统计", "同时统计网站使用时间", "昨天"),
                ("en", "Screen time", "47m", "1h 5m", "Last 7 days · daily average 6m", "Hourly breakdown", "Track website usage too", "Yesterday"),
                ("tr", "Ekran süresi", "47dk", "1sa 5dk", "Son 7 gün · ortalama 6dk", "Saat saat", "Web sitelerini de say", "Dün"),
            })
            {
                settings.Language = lang;
                var widget = WidgetRegistry.Create("screentime");
                check(widget != null && widget.ToolTip as string == name && TextBlocks(widget).Any(t => t.Text == minutes) && ScreenTime.Format(3900) == hours,
                    $"Screen-time widget tooltip and duration for {lang}");
                var panel = ScreenTimePanel.Build();
                var blocks = TextBlocks(panel).ToArray();
                var labels = blocks.Select(t => t.Text).ToArray();
                check(labels.Contains(minutes) && labels.Contains(weekly) && labels.Contains(hourly) && labels.Contains(track) &&
                    labels.Contains("Example Editor") && blocks.Any(t => t.ToolTip as string == minutes) && Localization.T("Dün") == yesterday,
                    $"Screen-time detail and chart tooltips for {lang}");
                if (lang == "zh-CN")
                {
                    var window = new Window
                    {
                        Width = 416, SizeToContent = SizeToContent.Height, WindowStyle = WindowStyle.None,
                        ShowInTaskbar = false, ShowActivated = false, Background = Ui.B("DockBg"),
                        FontFamily = Ui.Font, Content = new PopupSurface(panel, 16, new Thickness(14)),
                    };
                    window.Show();
                    Snapshot(window, Path.Combine(output, "screen-time-zh-CN.png"));
                }
            }
            settings.Language = "zh-CN";
            day.Apps["Saat saat"] = 90;
            day.Sites = new() { ["example.org"] = 61, [ScreenTime.OtherSites] = 60 };
            var websiteLabels = TextBlocks(ScreenTimePanel.Build()).Select(t => t.Text).ToArray();
            check(new[] { "其他", "网站", "其他网站", "example.org", "Saat saat" }.All(websiteLabels.Contains),
                "Screen-time categories translate only the stored fallback names");
            day.Apps = [];
            day.Sites = [];
            day.Total = 0;
            check(TextBlocks(ScreenTimePanel.Build()).Any(t => t.Text == "当天暂无使用记录。"),
                "Screen-time empty state is translated");
        }
        finally
        {
            settings.Language = language;
            settings.TrackSites = trackSites;
            (day.Total, day.Hours, day.Apps, day.Sites) = original;
        }
    }

    static void CheckCategories(string output, Action<bool, string> check)
    {
        var folder = Path.Combine(output, "category-fixture");
        Directory.CreateDirectory(folder);
        var reference = Path.Combine(folder, "Example.txt");
        File.WriteAllText(reference, "test");
        var systemAlias = Path.Combine(folder, "Pickets", "SystemLinks", "此电脑.lnk");
        var source = Path.Combine(folder, "pickets.json");
        var example = new
        {
            Profiles = new Dictionary<string, object>
            {
                ["screen"] = new[]
                {
                    new { Title = "资料", Items = new[] {new {Path = reference}, new {Path = reference}, new {Path = folder} } },
                    new { Title = "系统", Items = new[] {new {Path = systemAlias}, new {Path = Path.Combine(folder, "missing.lnk")} } },
                },
            },
        };
        File.WriteAllText(source, System.Text.Json.JsonSerializer.Serialize(example));
        var settings = App.Settings;
        var categories = settings.Categories;
        var pins = settings.Pins;
        settings.Categories = [];
        try
        {
            var imported = DockCategories.ImportPickets(settings, source);
            check(imported.Categories == 2 && imported.Added == 3 && imported.Skipped == 1, "Pickets import keeps categories, files and folders, and skips a missing item");
            check(DockCategories.ImportPickets(settings, source).Added == 0 && settings.Categories.Count == 2, "Importing the same Pickets layout twice does not duplicate categories or references");
            check(settings.Categories[0].Items.SequenceEqual([reference, folder]) && File.Exists(reference) &&
                settings.Pins == pins, "Category import preserves order, original files and pinned icons");
            check(settings.Categories[1].Items.SequenceEqual(["system:computer"]) && DockCategories.ItemLabel("system:computer") == "此电脑", "Windows system shortcuts do not depend on Pickets files");
            var menu = DockCategories.BuildMenu().Items.OfType<MenuItem>().ToArray();
            check(menu.Length == 3 && (string)menu[0].Header == "资料" &&
                (string)((MenuItem)menu[0].Items[0]).Header == "Example.txt" &&
                (string)menu[^1].Header == "管理分类…", "Dock shows the imported categories and their original item names");
            var fileItem = (MenuItem)menu[0].Items[0];
            var systemItem = (MenuItem)menu[1].Items[0];
            check(menu.All(item => item.Icon != null) && fileItem.Icon != null && systemItem.Icon != null,
                "Category menu, files and system entries have an immediate visual icon");
            menu[0].RaiseEvent(new RoutedEventArgs(MenuItem.SubmenuOpenedEvent, menu[0]));
            menu[1].RaiseEvent(new RoutedEventArgs(MenuItem.SubmenuOpenedEvent, menu[1]));
            var iconWait = System.Diagnostics.Stopwatch.StartNew();
            while ((fileItem.Icon is not Image || systemItem.Icon is not Image) && iconWait.Elapsed < TimeSpan.FromSeconds(6))
                UiIntegrationChecks.Pump(30);
            check(fileItem.Icon is Image { Source.IsFrozen: true } && systemItem.Icon is Image { Source.IsFrozen: true },
                "Expanding a category loads real file and Windows system icons from the Shell worker");
            var panel = new CategoriesWindow();
            panel.Show();
            panel.UpdateLayout();
            panel.Close();
            check(true, "Category manager renders with an imported layout");
        }
        finally { settings.Categories = categories; }
    }

    static void CheckCategoryManagerLayout(string output, Action<bool, string> check)
    {
        static IEnumerable<T> Descendants<T>(DependencyObject element) where T : DependencyObject
        {
            if (element is T value) yield return value;
            foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
                foreach (var nested in Descendants<T>(child))
                    yield return nested;
        }

        static bool HasLoadedIcon(DependencyObject element)
        {
            if (element is Image { Source.IsFrozen: true }) return true;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
                if (HasLoadedIcon(VisualTreeHelper.GetChild(element, i))) return true;
            return false;
        }

        var settings = App.Settings;
        var originalCategories = settings.Categories;
        var originalLanguage = settings.Language;
        var originalTheme = settings.Theme;
        var pins = settings.Pins;
        var fixture = Path.Combine(output, "category-preview");
        Directory.CreateDirectory(fixture);
        var officeFolder = Directory.CreateDirectory(Path.Combine(fixture, "项目资料")).FullName;
        var notes = Path.Combine(fixture, "会议记录.txt");
        var schedule = Path.Combine(fixture, "进度计划.csv");
        var brief = Path.Combine(fixture, "项目简报.pdf");
        foreach (var path in new[] { notes, schedule, brief }) File.WriteAllText(path, "Category manager fixture");
        var office = new AppGroup { Name = "办公资料", Items = [officeFolder, brief, notes, schedule, "system:computer", "system:control-panel"] };
        settings.Categories =
        [
            new() { Name = "创作工具" }, office, new() { Name = "上网与通讯" }, new() { Name = "影音娱乐" },
            new() { Name = "游戏与模拟器" }, new() { Name = "系统工具" }, new() { Name = "待整理" },
        ];
        settings.Language = "zh-CN";
        ListBox List(CategoriesWindow panel, SelectionMode mode) => Descendants<ListBox>(panel).Single(list => list.SelectionMode == mode);
        Button ActionButton(CategoriesWindow panel, string text) => Descendants<Button>(panel)
            .Single(button => System.Windows.Automation.AutomationProperties.GetName(button) == text);
        static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        try
        {
            foreach (var (theme, suffix) in new[] { ("midnight", ""), ("white", "-light") })
            {
                settings.Theme = theme;
                Theme.Apply(theme);
                var panel = new CategoriesWindow { ShowActivated = false };
                var nav = List(panel, SelectionMode.Single);
                var items = List(panel, SelectionMode.Extended);
                nav.SelectedItem = office;
                panel.Show();
                panel.UpdateLayout();
                var timer = System.Diagnostics.Stopwatch.StartNew();
                while (!HasLoadedIcon(items) && timer.Elapsed < TimeSpan.FromSeconds(5)) UiIntegrationChecks.Pump(25);
                check(items.Items.Count == 6 && HasLoadedIcon(items), $"Category manager shows native icons and all selected category entries in {theme}");
                Snapshot(panel, Path.Combine(output, $"categories-zh-CN{suffix}.png"));
            }
            var controls = new CategoriesWindow();
            var navList = List(controls, SelectionMode.Single);
            var itemList = List(controls, SelectionMode.Extended);
            var name = Descendants<TextBox>(controls).Single();
            navList.SelectedItem = office;
            var remove = ActionButton(controls, "移除所选项目");
            check(!remove.IsEnabled, "Category manager disables removal until an item is selected");
            itemList.SelectedItem = itemList.Items[2];
            Click(remove);
            check(itemList.Items.Count == 5 && File.Exists(notes) && !office.Items.Contains(notes) && settings.Pins == pins,
                "Removing a category reference preserves the file and Dock pins");
            Click(ActionButton(controls, "新建分类"));
            name.Text = "预览分类";
            Click(ActionButton(controls, "保存"));
            var created = navList.SelectedItem as AppGroup;
            check(created?.Name == "预览分类" && itemList.Items.Count == 0 && !remove.IsEnabled,
                "Category creation selects the new empty category");
            Click(ActionButton(controls, "重命名"));
            name.Text = "预览已重命名";
            Click(ActionButton(controls, "保存"));
            check(created?.Name == "预览已重命名" && ReferenceEquals(navList.SelectedItem, created),
                "Inline category rename preserves the selected category");
            Click(ActionButton(controls, "重命名"));
            name.Text = "不保存";
            Click(ActionButton(controls, "取消"));
            check(created?.Name == "预览已重命名", "Cancelling inline rename leaves the category intact");
            controls.Close();
        }
        finally
        {
            settings.Categories = originalCategories;
            settings.Language = originalLanguage;
            settings.Theme = originalTheme;
            Theme.Apply(originalTheme);
        }
    }

    static void CheckLocalizedMenus(Action<bool, string> check)
    {
        var dock = new DockWindow(Monitors.Primary.Handle);
        try
        {
            foreach (var (language, settings, quit) in new[] {
                ("zh-CN", "设置…", "退出 Iskele-CN"),
                ("en", "Settings…", "Quit Iskele-CN"),
                ("tr", "Ayarlar…", "İskele’yi kapat"),
            })
            {
                App.Settings.Language = language;
                var headers = dock.BuildMenu().Items.OfType<MenuItem>().Select(x => x.Header?.ToString()).ToArray();
                check(headers.Contains(settings) && headers.Contains(quit), $"Dock menu is localized / {language}");
            }
            AppsWidget.CheckLocalizedMenus(check);
        }
        finally
        {
            App.Settings.Language = Localization.DefaultLanguage;
            dock.Close();
        }
    }

    static void RenderDockScenes(string output, Action<bool, string> check)
    {
        var s = App.Settings;
        s.HideTaskbar = false; s.Widgets = ["clock", "system", "timer"];
        foreach (var mode in new[] { "bar", "balloon" })
        foreach (int dpi in new[] { 96, 144, 192 })
        {
            s.Mode = mode; s.BalloonAlwaysOpen = true;
            var dock = new DockWindow(Monitors.Primary.Handle);
            var content = (FrameworkElement)dock.Content;
            var size = new Size(1100, 160);
            content.Measure(size); content.Arrange(new Rect(size)); content.UpdateLayout();
            var bitmap = new RenderTargetBitmap(1100 * dpi / 96, 160 * dpi / 96, dpi, dpi, PixelFormats.Pbgra32);
            bitmap.Render(content);
            var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var stream = File.Create(Path.Combine(output, $"dock-{mode}-{dpi}.png"))) encoder.Save(stream);
            check(content.ActualWidth > 0 && content.ActualHeight > 0, $"Offline dock render {mode} {dpi} DPI");
            dock.Close();
        }
        s.Mode = "bar";
    }
    // Isolated visual coverage: source opacity, return-to-rest and both edge anchors.
    static void RenderHoverScene(string output, Action<bool, string> check)
    {
        var s = App.Settings; s.Size = "S"; s.Mode = "balloon"; s.Magnify = 1.6;
        s.Widgets = ["apps"]; s.Pins = [Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "notepad.exe"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "calc.exe"), Environment.ProcessPath!];
        foreach (string edge in new[] { "top", "bottom" })
        {
            s.BalloonEdge = edge; s.BalloonAlwaysOpen = true;
            var dock = new DockWindow(Monitors.Primary.Handle);
            var content = (FrameworkElement)dock.Content;
            var size = new Size(900, 180); content.Measure(size); content.Arrange(new Rect(size)); content.UpdateLayout();
            // Compare the real dock before/after swapping icons to hover copies at scale 1.
            byte[] Pixels(){content.UpdateLayout();var image=new RenderTargetBitmap(900,180,96,96,PixelFormats.Pbgra32);image.Render(content);var bytes=new byte[900*180*4];image.CopyPixels(bytes,900*4,0);return bytes;}
            void SavePixels(byte[] data,string name){var bitmap=BitmapSource.Create(900,180,96,96,PixelFormats.Pbgra32,null,data,900*4);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var stream=File.Create(Path.Combine(output,name));encoder.Save(stream);}
            var rest=Pixels();SavePixels(rest,$"rest-{edge}.png");
            var state=AppsWidget.PreviewMagnify(dock,.48,0);
            var swapped=Pixels();SavePixels(swapped,$"swapped-{edge}.png");
            // Allow minor antialiasing from drawing on another visual; a shifted icon changes far more pixels.
            int changed=Enumerable.Range(0,900*180).Count(i=>Enumerable.Range(0,4).Any(c=>Math.Abs(rest[i*4+c]-swapped[i*4+c])>16));
            check(changed<150,$"Actual dock hover copy keeps pixel position at unit scale / {edge}");
            File.WriteAllText(Path.Combine(output,$"hover-swap-{edge}.json"),System.Text.Json.JsonSerializer.Serialize(new{significantlyChangedPixels=changed,allowed=149}));
            state = AppsWidget.PreviewMagnify(dock, .48, 20);

            check(state.Copies > 0 && state.Copies == state.Hidden && state.Peak > 1.1, $"One visible icon per source / {edge}");
            content.UpdateLayout();
            var bitmap = new RenderTargetBitmap(900, 180, 96, 96, PixelFormats.Pbgra32); bitmap.Render(content);
            var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (var stream = File.Create(Path.Combine(output, $"hover-{edge}.png"))) encoder.Save(stream);
            state = AppsWidget.PreviewMagnify(dock, .48, 60, leave: true);
            check(state.Copies == 0 && state.Hidden == 0, $"Hover exit removes copies and restores source / {edge}");
            dock.Close();
        }
    }

    static void CheckHoverStabilityScenes(Action<bool, string> check)
    {
        var s = App.Settings;
        s.Size = "S";
        s.Magnify = 1.6;
        s.Widgets = ["apps"];
        s.Pins =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "notepad.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "calc.exe"),
            Environment.ProcessPath!
        ];
        s.BalloonAlwaysOpen = true;
        foreach (string mode in new[] { "bar", "balloon" })
        foreach (string edge in new[] { "top", "bottom" })
        {
            s.Mode = mode;
            s.Edge = edge;
            s.BalloonEdge = edge;
            var dock = new DockWindow(Monitors.Primary.Handle);
            try
            {
                var content = (FrameworkElement)dock.Content;
                var size = new Size(900, 180);
                content.Measure(size);
                content.Arrange(new Rect(size));
                content.UpdateLayout();
                AppsWidget.CheckStableHover(dock, check, $"{mode} {edge}");
            }
            finally
            {
                dock.Close();
            }
        }
    }
    static ScrollViewer? FindScroll(DependencyObject node)
    {
        if (node is ScrollViewer sv) return sv;
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
            if (FindScroll(VisualTreeHelper.GetChild(node, i)) is { } child) return child;
        return null;
    }
    static void Snapshot(Window w, string path)
    {
        w.UpdateLayout();
        var bitmap = new RenderTargetBitmap((int)w.ActualWidth, (int)w.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(w);
        var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path); encoder.Save(stream);
        w.Close();
    }
}
