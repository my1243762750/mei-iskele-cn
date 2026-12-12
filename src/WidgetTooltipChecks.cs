namespace Iskele;

static class WidgetTooltipChecks
{
    static IEnumerable<string> Tips(DependencyObject element)
    {
        if (element is FrameworkElement { ToolTip: string text } && !string.IsNullOrWhiteSpace(text))
            yield return text;
        foreach (var node in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
            foreach (var tip in Tips(node))
                yield return tip;
    }

    static bool HasTurkishUiText(string tip) =>
        tip.IndexOfAny(['ç', 'Ç', 'ğ', 'Ğ', 'ı', 'İ', 'ö', 'Ö', 'ş', 'Ş', 'ü', 'Ü']) >= 0 ||
        new[] { "Pil yok", "Pil %", "Pil ", "internet yok", "Sistem tepsisi", "Listele", "10 sn ", "Bildirim merkezi" }
            .Any(text => tip.Contains(text, StringComparison.OrdinalIgnoreCase));

    static bool Renders(string text)
    {
        var tooltip = new ToolTip { Content = text, Style = (Style)Application.Current.FindResource(typeof(ToolTip)) };
        tooltip.Measure(new Size(1200, 180));
        return tooltip.DesiredSize.Width > 0 && tooltip.DesiredSize.Height > 0;
    }

    public static void Run(Action<bool, string> check)
    {
        var s = App.Settings;
        var saved = (s.Language, s.Pins, s.QuickToggles, Settings.SuspendLiveWidgetSources);
        try
        {
            s.Language = "zh-CN";
            s.Pins = [];
            s.QuickToggles = ExtraToggles.All.Select(toggle => toggle.Id).ToList();
            Settings.SuspendLiveWidgetSources = true;
            var now = DateTime.Now;
            var time = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            var nativePower = Power.Read();
            foreach (var info in WidgetRegistry.All)
            {
                var widget = WidgetRegistry.Create(info.Id);
                if (widget == null) { check(false, $"Widget tooltip / {info.Id}: factory"); continue; }
                try
                {
                    widget.Tick(time);
                    var tips = Tips(widget).ToArray();
                    bool valid = tips.Length > 0 && tips.All(Renders);
                    if (info.Id == "apps")
                        valid &= tips.Contains("开始 · 右键打开快捷菜单") && tips.Contains("分类");
                    else if (info.Id == "network")
                        valid &= widget.ToolTip is string network && (network.Contains("互联网") || network == "网络未连接");
                    else if (info.Id == "temperature")
                        valid &= widget.ToolTip is string temperature && (temperature.StartsWith("传感器：") || temperature == "未检测到温度传感器");
                    else if (info.Id == "weather")
                    {
                        var expected = WeatherService.Temp is double temperatureValue
                            ? WeatherWidget.FormatTooltip(WeatherService.Place, temperatureValue, WeatherService.Code)
                            : "天气";
                        valid &= widget.ToolTip as string == expected && WeatherWidget.FormatTooltip("Çorum", 12, 0) == "Çorum：12°，晴";
                    }
                    else
                        valid &= tips.All(tip => !HasTurkishUiText(tip));
                    if (info.Id.StartsWith("battery", StringComparison.Ordinal))
                        valid &= widget.ToolTip as string == nativePower.Tooltip;
                    if (info.Id == "toggles")
                        valid &= new[] { "显示列表", "飞行模式", "移动热点", "以太网，点击打开设置",
                            "节能模式，点击打开设置", "勿扰模式", "麦克风，开启时高亮", "摄像头访问权限", "保持唤醒" }
                            .All(tips.Contains);
                    check(valid, $"Widget tooltip / {info.Id}");
                }
                catch (Exception ex) { check(false, $"Widget tooltip / {info.Id}: {ex.GetType().Name}"); }
                finally { widget.Detach(); }
            }

            var ac = Power.FromSystemPowerStatus(new() { ACLineStatus = 1, BatteryFlag = 128, BatteryLifePercent = 255 });
            var charging = Power.FromSystemPowerStatus(new() { ACLineStatus = 1, BatteryFlag = 8, BatteryLifePercent = 62 });
            var plugged = Power.FromSystemPowerStatus(new() { ACLineStatus = 1, BatteryFlag = 1, BatteryLifePercent = 100 });
            var draining = Power.FromSystemPowerStatus(new() { BatteryFlag = 1, BatteryLifePercent = 43, BatteryLifeTime = 3900 });
            check(ac.Tooltip == "未检测到电池，正在使用外接电源" && charging.Tooltip == "电池 62% · 正在充电" &&
                plugged.Tooltip == "电池 100% · 已接通电源" && draining.Tooltip == "电池 43% · 剩余 1 小时 5 分钟",
                "Battery tooltip distinguishes AC-only, charging, plugged-in and discharging");
            const string ssid = "Çalışma Wi-Fi";
            check(NetState.Tooltip(false, false, "") == "网络未连接" &&
                QuickTogglesWidget.WifiTooltip(true, (true, true, ssid)) == $"Wi‑Fi：{ssid} · 已连接互联网" &&
                QuickTogglesWidget.WifiTooltip(true, (true, false, ssid)) == $"Wi‑Fi：{ssid} · 已连接，无法访问互联网" &&
                QuickTogglesWidget.WifiTooltip(true, (false, false, "")) == "Wi‑Fi：已开启，未连接" &&
                QuickTogglesWidget.WifiTooltip(false, default) == "Wi‑Fi：关" &&
                QuickTogglesWidget.BluetoothTooltip(true) == "蓝牙：开" &&
                QuickTogglesWidget.BluetoothTooltip(false) == "蓝牙：关",
                "Network tooltip translates status and preserves the original network name");

            s.Language = "en";
            check(ac.Tooltip == "No battery detected · plugged in" && charging.Tooltip == "Battery 62% · charging" &&
                NetState.Tooltip(true, false, ssid) == $"{ssid} · connected without internet",
                "Power and network tooltips remain localized in English");
            s.Language = "tr";
            check(ac.Tooltip == "Pil yok — prize bağlı" && charging.Tooltip == "Pil %62 · şarj oluyor" &&
                NetState.Tooltip(true, true, ssid) == $"{ssid} · internet var",
                "Power and network tooltips remain localized in Turkish");
        }
        finally
        {
            (s.Language, s.Pins, s.QuickToggles, Settings.SuspendLiveWidgetSources) = saved;
        }
    }
}
