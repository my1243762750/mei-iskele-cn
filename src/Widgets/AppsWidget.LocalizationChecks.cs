namespace Iskele;

partial class AppsWidget
{
    internal static void CheckStarterMatching(string output, Action<bool, string> check)
    {
        var program = Path.Combine(output, "starter-matching");
        Directory.CreateDirectory(program);
        var launcher = Path.Combine(program, "ThunderStart.exe");
        var app = Path.Combine(program, "Thunder.exe");
        File.WriteAllText(launcher, "");
        var previousPins = App.Settings.Pins;
        var previousGroups = App.Settings.Groups;
        App.Settings.Pins = [launcher];
        App.Settings.Groups = [];
        var widget = new AppsWidget();
        try
        {
            var window = new WinInfo((IntPtr)1, "Thunder", app, 0);
            var matching = widget.BuildEntries([window]);
            check(matching.Count == 1 && matching[0].Pinned && matching[0].Launch == launcher &&
                matching[0].Windows.SequenceEqual([window]), "Launcher and running sibling share one pin and preserve the launch path");

            var unrelated = window with { Exe = Path.Combine(output, "other", "Thunder.exe") };
            check(widget.BuildEntries([unrelated]).Count == 2, "A same-named executable in another folder keeps its own icon");
            var helper = window with { Exe = Path.Combine(program, "Helper.exe") };
            check(widget.BuildEntries([helper]).Count == 2, "A different executable beside the launcher keeps its own icon");

            var group = new AppGroup { Id = "starter-check", Name = "Group", Items = [launcher] };
            App.Settings.Pins = ["group:" + group.Id];
            App.Settings.Groups = [group];
            var grouped = widget.BuildEntries([window]);
            check(grouped.Count == 1 && grouped[0].Group == group && grouped[0].Windows.SequenceEqual([window]),
                "The sibling executable also joins its fixed group");
        }
        finally
        {
            widget.Detach();
            App.Settings.Pins = previousPins;
            App.Settings.Groups = previousGroups;
        }
    }

    internal static void CheckLocalizedMenus(Action<bool, string> check)
    {
        var widget = new AppsWidget();
        try
        {
            foreach (var (language, open, launch, pin, unpin, close, closeAll, end) in new[] {
                ("zh-CN", "打开", "新建窗口", "固定到 Dock", "从 Dock 取消固定", "关闭窗口", "关闭所有窗口", "结束任务"),
                ("en", "Open", "New window", "Pin to Dock", "Unpin from Dock", "Close window", "Close all windows", "End task"),
                ("tr", "Aç", "Yeni pencere aç", "Dock'a sabitle", "Dock'tan kaldır", "Pencereyi kapat", "Tüm pencereleri kapat", "Görevi sonlandır"),
            })
            {
                App.Settings.Language = language;
                for (var count = 0; count <= 2; count++)
                {
                    foreach (var pinned in new[] { true, false })
                    {
                        var entry = new Entry { Name = "Aç", Launch = "iskele-test-fixture.exe", Pinned = pinned };
                        for (var i = 1; i <= count; i++) entry.Windows.Add(new WinInfo((IntPtr)i, $"窗口 {i}", entry.Launch, 0));
                        var headers = widget.Menu(entry).Items.OfType<MenuItem>().Select(item => (string)item.Header).ToArray();
                        var expected = new List<string> { entry.Name, count == 0 ? open : launch };
                        if (count > 1) expected.AddRange(entry.Windows.Select(window => "↗ " + window.Title));
                        expected.Add(pinned ? unpin : pin);
                        if (count > 0) expected.AddRange([count == 1 ? close : closeAll, end]);
                        check(headers.SequenceEqual(expected), $"Application menu / {language} / {count} windows / pinned {pinned}");
                    }
                }
            }
            var manyWindows = Enumerable.Range(1, 12).Select(i => new WinInfo((IntPtr)i, $"窗口 {i}", "fixture.exe", 0)).ToArray();
            var choices = WindowChooser(manyWindows).Items.OfType<MenuItem>().ToArray();
            check(choices.Length == manyWindows.Length && choices.All(x => x.ToolTip is string), "Left-click chooser includes every window with its original title");
        }
        finally { widget.Detach(); }
    }
}
