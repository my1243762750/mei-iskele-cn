using System.Diagnostics;
using System.Text.Json;

namespace Iskele;

// Categories are a catalog of references. They do not change the Dock's pinned slots.
static class DockCategories
{
    public const string MenuText = "Kategoriler";
    public const string ManageText = "Kategorileri yönet…";
    public const string ImportText = "Pickets kategorilerini içe aktar…";
    public const string ImportResult = "{0} kategori · {1} öğe eklendi · {2} kullanılamayan öğe atlandı";

    static readonly (string Id, string Label, string Chinese, string ClassId, string Glyph)[] SystemItems =
    [
        ("user-files", "Kullanıcı dosyaları", "用户文件", "{59031A47-3F72-44A7-89C5-5595FE6B30EE}", "\uE77B"),
        ("computer", "Bu bilgisayar", "此电脑", "{20D04FE0-3AEA-1069-A2D8-08002B30309D}", "\uE770"),
        ("network", "Ağ", "网络", "{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}", "\uE701"),
        ("recycle-bin", "Geri dönüşüm kutusu", "回收站", "{645FF040-5081-101B-9F08-00AA002F954E}", "\uE74D"),
        ("control-panel", "Denetim masası", "控制面板", "{26EE0668-A00A-44D7-9371-BEB064C98683}", "\uE713"),
    ];

    public static string ItemLabel(string entry)
    {
        foreach (var item in SystemItems)
            if (entry == "system:" + item.Id) return Localization.T(item.Label);

        var name = Path.GetFileName(Path.TrimEndingDirectorySeparator(entry));
        if (name.Length == 0) return entry;
        return name.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".url", StringComparison.OrdinalIgnoreCase)
            ? Path.GetFileNameWithoutExtension(name) : name;
    }

    public static void Open(string entry)
    {
        foreach (var item in SystemItems)
        {
            if (entry != "system:" + item.Id) continue;
            try
            {
                Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"))
                {
                    ArgumentList = { "shell:::" + item.ClassId },
                    UseShellExecute = true,
                });
            }
            catch (Exception ex) { App.Log(ex); }
            return;
        }
        App.Open(entry);
    }

    public static (string Glyph, string Location) ItemIcon(string entry)
    {
        var system = SystemItems.FirstOrDefault(item => entry == "system:" + item.Id);
        return system.ClassId != null
            ? (system.Glyph, "::" + system.ClassId)
            : (Path.HasExtension(entry) ? "\uE8A5" : "\uE8B7", entry);
    }

    public static ContextMenu BuildMenu()
    {
        var menu = new ContextMenu();
        foreach (var category in App.Settings.Categories)
        {
            var section = new MenuItem { Header = category.Name, Icon = Ui.Glyph("\uE8B7", 15, "Accent") };
            var icons = new List<(MenuItem Item, string Location)>();
            foreach (var entry in category.Items)
            {
                var item = DockWindow.Item(ItemLabel(entry), () => Open(entry), translate: false);
                if (!entry.StartsWith("system:", StringComparison.Ordinal)) item.ToolTip = entry;
                var (glyph, location) = ItemIcon(entry);
                item.Icon = Ui.Glyph(glyph, 15, "FgDim");
                icons.Add((item, location));
                section.Items.Add(item);
            }
            if (section.Items.Count == 0) section.Items.Add(DockWindow.Item("Bu kategori boş.", () => { }, enabled: false));
            bool requested = false;
            section.SubmenuOpened += async (_, _) =>
            {
                if (requested) return;
                requested = true;
                await Task.WhenAll(icons.Select(icon => MenuIcons.FillAsync(icon.Item, icon.Location)));
            };
            menu.Items.Add(section);
        }
        if (menu.Items.Count > 0) menu.Items.Add(new Separator());
        var manage = DockWindow.Item(ManageText, CategoriesWindow.ShowPanel);
        manage.Icon = Ui.Glyph("\uE713", 15, "FgDim");
        menu.Items.Add(manage);
        return menu;
    }

    public static bool AddReference(AppGroup category, string entry)
    {
        if (category.Items.Contains(entry, StringComparer.OrdinalIgnoreCase)) return false;
        category.Items.Add(entry);
        return true;
    }

    internal record ImportSummary(int Categories, int Added, int Skipped);

    internal static ImportSummary ImportPickets(Settings settings, string file)
    {
        using var reader = File.OpenRead(file);
        using var document = JsonDocument.Parse(reader);
        if (!document.RootElement.TryGetProperty("Profiles", out var profiles) || profiles.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException(Localization.T("Pickets yerleşim dosyası geçersiz."));

        // Read and validate the complete file before merging anything into Settings.
        var imported = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        int skipped = 0;
        foreach (var profile in profiles.EnumerateObject())
        {
            if (profile.Value.ValueKind != JsonValueKind.Array) continue;
            foreach (var category in profile.Value.EnumerateArray())
            {
                if (category.ValueKind != JsonValueKind.Object || !category.TryGetProperty("Title", out var title)
                    || title.ValueKind != JsonValueKind.String || !category.TryGetProperty("Items", out var items)
                    || items.ValueKind != JsonValueKind.Array) continue;
                string name = title.GetString()!.Trim();
                if (name.Length == 0) continue;
                if (!imported.TryGetValue(name, out var paths)) imported[name] = paths = [];
                foreach (var item in items.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("Path", out var path)
                        || path.ValueKind != JsonValueKind.String || ImportPath(path.GetString()!) is not { } entry)
                    {
                        skipped++;
                        continue;
                    }
                    if (!paths.Contains(entry, StringComparer.OrdinalIgnoreCase)) paths.Add(entry);
                }
            }
        }
        if (imported.Count == 0) throw new InvalidDataException(Localization.T("Pickets yerleşim dosyası geçersiz."));

        int added = 0;
        foreach (var (name, entries) in imported)
        {
            var category = settings.Categories.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (category == null) settings.Categories.Add(category = new AppGroup { Name = name });
            foreach (var entry in entries)
                if (AddReference(category, entry)) added++;
        }
        return new(imported.Count, added, skipped);
    }

    static string? ImportPath(string path)
    {
        if (!Path.IsPathFullyQualified(path)) return null;
        var directory = Path.GetDirectoryName(path);
        if (directory != null && Path.GetFileName(directory).Equals("SystemLinks", StringComparison.OrdinalIgnoreCase)
            && string.Equals(Path.GetFileName(Path.GetDirectoryName(directory)), "Pickets", StringComparison.OrdinalIgnoreCase))
        {
            string name = Path.GetFileNameWithoutExtension(path);
            foreach (var item in SystemItems)
                if (name == item.Chinese || name == item.Label) return "system:" + item.Id;
        }
        return File.Exists(path) || Directory.Exists(path) ? path : null;
    }

    internal static int ImportFromCommandLine(string layout, string report)
    {
        using var mutex = new System.Threading.Mutex(true, Program.DockMutex, out bool first);
        if (!first) return 2;
        try
        {
            var settings = Settings.Load();
            var summary = ImportPickets(settings, layout);
            settings.Save();
            var saved = Settings.Load();
            if (saved.Categories.Count != settings.Categories.Count ||
                !saved.Categories.Zip(settings.Categories).All(pair => pair.First.Name == pair.Second.Name &&
                    pair.First.Items.SequenceEqual(pair.Second.Items))) return 1;
            File.WriteAllText(report, JsonSerializer.Serialize(summary));
            return 0;
        }
        catch (Exception ex)
        {
            App.Log(ex);
            return 1;
        }
    }
}
