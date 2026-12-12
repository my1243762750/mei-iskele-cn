using Microsoft.Win32;

namespace Iskele;

sealed class CategoriesWindow : FeaturePanel
{
    static CategoriesWindow? active;
    readonly ListBox categories = new() { DisplayMemberPath = nameof(AppGroup.Name) };
    readonly ListBox entries = new() { DisplayMemberPath = nameof(EntryRow.Label), SelectionMode = SelectionMode.Extended, AllowDrop = true };
    readonly TextBox name;
    readonly TextBlock status;
    record EntryRow(string Target, string Label);

    public static void ShowPanel()
    {
        if (active != null) { active.Activate(); return; }
        var panel = new CategoriesWindow();
        panel.Closed += (_, _) => active = null;
        active = panel;
        panel.Show();
        panel.Activate();
    }

    internal CategoriesWindow() : base(DockCategories.ManageText, 730, 490)
    {
        var layout = new Grid { Margin = new Thickness(20, 12, 20, 18) };
        layout.RowDefinitions.Add(new() { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new() { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new() { Height = GridLength.Auto });
        layout.ColumnDefinitions.Add(new() { Width = new GridLength(245) });
        layout.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) });

        var nameInput = TodosWidget.Input("Kategori adı");
        name = nameInput.Box;
        name.MaxLength = 64;
        nameInput.Host.Margin = new Thickness(0, 8, 0, 0);
        var left = new DockPanel { Margin = new Thickness(0, 0, 12, 0) };
        AddBottom(left, Actions(Button("Yeni kategori", AddCategory), Button("Yeniden adlandır", RenameCategory)));
        AddBottom(left, nameInput.Host);
        left.Children.Add(categories);
        layout.Children.Add(left);

        var right = new DockPanel();
        Grid.SetColumn(right, 1);
        AddBottom(right, Actions(Button("Dosya ekle…", PickFiles), Button("Klasör ekle…", PickFolder), Button("Öğeyi kaldır", RemoveEntries)));
        right.Children.Add(entries);
        layout.Children.Add(right);

        var footer = Actions(Button(DockCategories.ImportText, Import), Button("Kategoriyi kaldır", RemoveCategory));
        Grid.SetRow(footer, 1);
        Grid.SetColumnSpan(footer, 2);
        layout.Children.Add(footer);
        status = Ui.Text("", 12, "FgDim");
        status.TextWrapping = TextWrapping.Wrap;
        status.Margin = new Thickness(0, 7, 0, 0);
        Grid.SetRow(status, 2);
        Grid.SetColumnSpan(status, 2);
        layout.Children.Add(status);
        Host.Children.Add(layout);

        StyleList(categories, DockCategories.MenuText);
        StyleList(entries, "Kategori öğeleri");
        categories.SelectionChanged += (_, _) => SelectCategory();
        entries.MouseDoubleClick += (_, e) =>
        {
            if (Ui.Ancestor<ListBoxItem>(e.OriginalSource as DependencyObject) != null && entries.SelectedItem is EntryRow row)
                DockCategories.Open(row.Target);
        };
        entries.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && entries.SelectedItem is EntryRow row) { e.Handled = true; DockCategories.Open(row.Target); }
        };
        entries.Drop += (_, e) =>
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths && categories.SelectedItem is AppGroup group)
            {
                foreach (var path in paths) DockCategories.AddReference(group, path);
                Save();
                SelectCategory();
                e.Handled = true;
            }
        };
        Refresh();
    }

    static Button Button(string label, Action action)
    {
        var button = ActionButton(label);
        button.Margin = new Thickness(0, 8, 8, 0);
        button.Padding = new Thickness(10, 3, 10, 3);
        button.Click += (_, _) => action();
        return button;
    }

    static WrapPanel Actions(params Button[] buttons)
    {
        var panel = new WrapPanel();
        foreach (var button in buttons) panel.Children.Add(button);
        return panel;
    }

    static void AddBottom(DockPanel target, UIElement child)
    {
        DockPanel.SetDock(child, Dock.Bottom);
        target.Children.Add(child);
    }

    static void StyleList(ListBox list, string accessibleName)
    {
        list.SetResourceReference(Control.BackgroundProperty, "Track");
        list.SetResourceReference(Control.ForegroundProperty, "Fg");
        list.BorderThickness = new Thickness(0);
        list.FontSize = 13;
        list.Padding = new Thickness(6);
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
        System.Windows.Automation.AutomationProperties.SetName(list, Localization.T(accessibleName));
    }

    void Refresh(AppGroup? selected = null)
    {
        categories.ItemsSource = App.Settings.Categories.ToArray();
        categories.SelectedItem = selected ?? App.Settings.Categories.FirstOrDefault();
        SelectCategory();
    }

    void SelectCategory()
    {
        var selected = categories.SelectedItem as AppGroup;
        name.Text = selected?.Name ?? "";
        entries.ItemsSource = selected?.Items.Select(entry => new EntryRow(entry, DockCategories.ItemLabel(entry))).ToArray();
    }

    static void Save() => App.Settings.Save();

    bool ReadName(out string value, AppGroup? except = null)
    {
        value = name.Text.Trim();
        if (value.Length == 0)
        {
            status.Text = Localization.T("Kategori adını yazın.");
            name.Focus();
            return false;
        }
        foreach (var group in App.Settings.Categories)
        {
            if (group != except && group.Name.Equals(value, StringComparison.OrdinalIgnoreCase))
            {
                status.Text = Localization.T("Bu kategori adı zaten kullanılıyor.");
                return false;
            }
        }
        return true;
    }

    void AddCategory()
    {
        if (!ReadName(out var value)) return;
        var category = new AppGroup { Name = value };
        App.Settings.Categories.Add(category);
        Save();
        Refresh(category);
        status.Text = "";
    }

    void RenameCategory()
    {
        if (categories.SelectedItem is not AppGroup selected || !ReadName(out var value, selected)) return;
        selected.Name = value;
        Save();
        Refresh(selected);
        status.Text = "";
    }

    void PickFiles()
    {
        if (categories.SelectedItem is not AppGroup group) { status.Text = Localization.T("Önce bir kategori seçin veya oluşturun."); return; }
        var picker = new OpenFileDialog { Title = Localization.T("Dosya ekle…"), Multiselect = true };
        if (picker.ShowDialog(this) != true) return;
        foreach (var path in picker.FileNames) DockCategories.AddReference(group, path);
        Save();
        SelectCategory();
    }

    void PickFolder()
    {
        if (categories.SelectedItem is not AppGroup group) { status.Text = Localization.T("Önce bir kategori seçin veya oluşturun."); return; }
        var picker = new OpenFolderDialog { Title = Localization.T("Klasör ekle…") };
        if (picker.ShowDialog(this) != true) return;
        DockCategories.AddReference(group, picker.FolderName);
        Save();
        SelectCategory();
    }

    void RemoveEntries()
    {
        if (categories.SelectedItem is not AppGroup group) return;
        foreach (var selected in entries.SelectedItems.OfType<EntryRow>().ToArray()) group.Items.Remove(selected.Target);
        Save();
        SelectCategory();
    }

    void RemoveCategory()
    {
        if (categories.SelectedItem is not AppGroup selected) return;
        var answer = MessageBox.Show(this, Localization.F("“{0}” kategorisi kaldırılsın mı?", selected.Name),
            Title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;
        App.Settings.Categories.Remove(selected);
        Save();
        Refresh();
        status.Text = "";
    }

    void Import()
    {
        var picker = new OpenFileDialog { Title = Localization.T(DockCategories.ImportText), Filter = "JSON (*.json)|*.json", FileName = "layout.json" };
        string source = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pickets");
        if (Directory.Exists(source)) picker.InitialDirectory = source;
        if (picker.ShowDialog(this) != true) return;
        try
        {
            var result = DockCategories.ImportPickets(App.Settings, picker.FileName);
            Save();
            Refresh();
            status.Text = Localization.F(DockCategories.ImportResult, result.Categories, result.Added, result.Skipped);
        }
        catch (Exception ex)
        {
            App.Log(ex);
            status.Text = Localization.F("Kategoriler içe aktarılamadı: {0}", ex.Message);
        }
    }
}
