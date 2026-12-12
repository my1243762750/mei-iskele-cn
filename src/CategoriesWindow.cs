using System.ComponentModel;
using System.Windows.Automation;
using Microsoft.Win32;

namespace Iskele;

sealed class CategoriesWindow : PanelWindow
{
    static CategoriesWindow? active;
    readonly ListBox categories = new();
    readonly ListBox entries = new() { SelectionMode = SelectionMode.Extended, AllowDrop = true };
    readonly TextBox name;
    readonly DockPanel editor = new() { Visibility = Visibility.Collapsed, Margin = new Thickness(0, 8, 0, 10) };
    readonly TextBlock editorTitle = Ui.RawText("", 12, "Fg", FontWeights.SemiBold);
    readonly TextBlock title = Ui.RawText("", 20, "Fg", FontWeights.SemiBold);
    readonly TextBlock count = Ui.RawText("", 12, "FgDim");
    readonly TextBlock empty = Ui.RawText("", 13, "FgDim");
    readonly TextBlock status = Ui.RawText("", 12, "FgDim");
    readonly StackPanel emptyState;
    readonly Button[] categoryActions;
    readonly Button removeEntries;
    AppGroup? editingGroup;

    AppGroup? Selected => categories.SelectedItem as AppGroup;

    sealed class EntryRow : INotifyPropertyChanged
    {
        readonly string iconLocation;
        bool requested;
        public string Target { get; }
        public string Label { get; }
        public string Glyph { get; }
        public string? LocationHint => Target.StartsWith("system:", StringComparison.Ordinal) ? null : Target;
        public ImageSource? Icon { get; private set; }
        public event PropertyChangedEventHandler? PropertyChanged;

        public EntryRow(string target)
        {
            Target = target;
            Label = DockCategories.ItemLabel(target);
            (Glyph, iconLocation) = DockCategories.ItemIcon(target);
        }

        public async Task LoadIcon()
        {
            if (requested) return;
            requested = true;
            Icon = await MenuIcons.GetAsync(iconLocation);
            if (Icon != null) PropertyChanged?.Invoke(this, new(nameof(Icon)));
        }
    }

    public static void ShowPanel()
    {
        if (active != null) { active.Activate(); return; }
        var panel = new CategoriesWindow();
        panel.Closed += (_, _) => active = null;
        active = panel;
        panel.Show();
        panel.Activate();
    }

    internal CategoriesWindow() : base("Kategori yönetimi",
        Math.Min(802, SystemParameters.WorkArea.Width - 24),
        Math.Min(514, SystemParameters.WorkArea.Height - 24))
    {
        Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/IskeleCN;component/CategoryManagerStyles.xaml"),
        });

        var page = new DockPanel { Margin = new Thickness(20, 16, 20, 18) };
        Body.Children.Add(page);
        var header = new DockPanel { Margin = new Thickness(2, 0, 0, 15) };
        var close = new IconButton("\uE711", 11, 30) { ToolTip = Localization.T("Kapat") };
        AutomationProperties.SetName(close, Localization.T("Kapat"));
        close.Click += Close;
        Place(header, close, Dock.Right);
        var mark = new Border
        {
            Width = 34, Height = 34, CornerRadius = new CornerRadius(9), Margin = new Thickness(0, 0, 10, 0),
            Child = CenteredGlyph("\uE8B7", 17),
        };
        mark.SetResourceReference(Border.BackgroundProperty, "AccentSoft");
        header.Children.Add(Ui.Row(mark, Ui.Text("Kategori yönetimi", 21, "Fg", FontWeights.SemiBold)));
        Place(page, header, Dock.Top);

        status.TextWrapping = TextWrapping.Wrap;
        status.Margin = new Thickness(2, 10, 2, 0);
        status.Visibility = Visibility.Collapsed;
        Place(page, status, Dock.Bottom);

        var columns = new Grid();
        columns.ColumnDefinitions.Add(new() { Width = new GridLength(0.31, GridUnitType.Star), MaxWidth = 212 });
        columns.ColumnDefinitions.Add(new() { Width = new GridLength(12) });
        columns.ColumnDefinitions.Add(new() { Width = new GridLength(1, GridUnitType.Star) });
        page.Children.Add(columns);

        var left = new DockPanel();
        var sideLabel = Ui.Text(DockCategories.MenuText, 12, "FgDim", FontWeights.SemiBold);
        sideLabel.Margin = new Thickness(8, 3, 8, 8);
        Place(left, sideLabel, Dock.Top);

        var sidebarActions = new StackPanel { Margin = new Thickness(2, 8, 2, 0) };
        sidebarActions.Children.Add(Button("Yeni kategori", () => BeginEdit(null), "ManagerPrimary", "\uE710"));
        var import = Button(DockCategories.ImportText, Import, "ManagerQuiet");
        import.Margin = new Thickness(0, 4, 0, 0);
        sidebarActions.Children.Add(import);
        Place(left, sidebarActions, Dock.Bottom);

        var nameInput = TodosWidget.Input("Kategori adı");
        name = nameInput.Box;
        name.MaxLength = 64;
        AutomationProperties.SetName(name, Localization.T("Kategori adı"));
        editorTitle.Margin = new Thickness(2, 0, 0, 6);
        Place(editor, editorTitle, Dock.Top);
        Place(editor, nameInput.Host, Dock.Top);
        var editorActions = Ui.Row(Button("Kaydet", CommitEdit, "ManagerPrimary"), Button("İptal", EndEdit, "ManagerQuiet"));
        editorActions.Margin = new Thickness(0, 5, 0, 0);
        editor.Children.Add(editorActions);
        Place(left, editor, Dock.Bottom);
        left.Children.Add(categories);
        columns.Children.Add(Card(left, 10));

        var right = new DockPanel();
        var rightHeader = new DockPanel { Margin = new Thickness(2, 0, 0, 10) };
        var rename = Button("Yeniden adlandır", () => BeginEdit(Selected), "ManagerQuiet");
        var removeCategory = Button("Kategoriyi kaldır", RemoveCategory, "ManagerQuiet");
        Place(rightHeader, Ui.Row(rename, removeCategory), Dock.Right);
        count.Margin = new Thickness(0, 2, 0, 0);
        rightHeader.Children.Add(Ui.Col(title, count));
        Place(right, rightHeader, Dock.Top);

        var footer = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        var files = Button("Dosya ekle…", PickFiles, "ManagerPrimary", "\uE710");
        var folder = Button("Klasör ekle…", PickFolder);
        folder.Margin = new Thickness(6, 0, 0, 0);
        removeEntries = Button("Öğeyi kaldır", RemoveEntries, "ManagerQuiet");
        Place(footer, removeEntries, Dock.Right);
        footer.Children.Add(Ui.Row(files, folder));
        Place(right, footer, Dock.Bottom);
        categoryActions = [rename, removeCategory, files, folder];

        var itemSurface = new Grid();
        itemSurface.Children.Add(entries);
        emptyState = Ui.Col(CenteredGlyph("\uE8B7", 26), empty);
        emptyState.HorizontalAlignment = HorizontalAlignment.Center;
        emptyState.IsHitTestVisible = false;
        empty.Margin = new Thickness(0, 8, 0, 0);
        itemSurface.Children.Add(emptyState);
        right.Children.Add(itemSurface);
        var contentCard = Card(right, 14);
        Grid.SetColumn(contentCard, 2);
        columns.Children.Add(contentCard);

        StyleList(categories, DockCategories.MenuText, "ManagerCategory");
        StyleList(entries, "Kategori öğeleri", "ManagerEntry");
        var entryStyle = new Style(typeof(ListBoxItem), entries.ItemContainerStyle);
        entryStyle.Setters.Add(new EventSetter(LoadedEvent, new RoutedEventHandler(EntryLoaded)));
        entries.ItemContainerStyle = entryStyle;
        categories.SelectionChanged += (_, _) =>
        {
            EndEdit();
            LoadEntries();
        };
        entries.SelectionChanged += (_, _) => removeEntries.IsEnabled = entries.SelectedItems.Count > 0;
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
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] paths || Selected is not { } group) return;
            AddReferences(group, paths);
            e.Handled = true;
        };
        editor.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && name.IsKeyboardFocused) { e.Handled = true; CommitEdit(); }
            if (e.Key == Key.Escape) { e.Handled = true; EndEdit(); }
        };
        Refresh();
    }

    static TextBlock CenteredGlyph(string glyph, double size)
    {
        var text = Ui.Glyph(glyph, size, "Accent");
        text.HorizontalAlignment = HorizontalAlignment.Center;
        return text;
    }

    static void Place(DockPanel parent, UIElement child, Dock side)
    {
        DockPanel.SetDock(child, side);
        parent.Children.Add(child);
    }

    static Border Card(UIElement child, double padding)
    {
        var border = new Border { Child = child, Padding = new Thickness(padding), CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1) };
        border.SetResourceReference(Border.BackgroundProperty, "Subtle");
        border.SetResourceReference(Border.BorderBrushProperty, "Hairline");
        return border;
    }

    Button Button(string label, Action action, string style = "ManagerButton", string? glyph = null)
    {
        var text = Localization.T(label);
        var button = new Button { Style = (Style)FindResource(style), Content = text };
        if (glyph != null)
        {
            var icon = Ui.Glyph(glyph, 12);
            icon.Margin = new Thickness(0, 0, 6, 0);
            button.Content = Ui.Row(icon, Ui.RawText(text, 12, "Fg", FontWeights.Medium));
        }
        AutomationProperties.SetName(button, text);
        button.Click += (_, _) => action();
        return button;
    }

    void StyleList(ListBox list, string accessibleName, string template)
    {
        list.Style = (Style)FindResource("ManagerList");
        list.ItemContainerStyle = (Style)FindResource("ManagerRow");
        list.ItemTemplate = (DataTemplate)FindResource(template);
        AutomationProperties.SetName(list, Localization.T(accessibleName));
    }

    static async void EntryLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is ListBoxItem { DataContext: EntryRow row }) await row.LoadIcon();
    }

    void SetStatus(string message)
    {
        status.Text = message;
        status.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    void Refresh(AppGroup? selected = null)
    {
        categories.ItemsSource = App.Settings.Categories.ToArray();
        categories.SelectedItem = selected ?? App.Settings.Categories.FirstOrDefault();
        if (Selected == null) LoadEntries();
    }

    void LoadEntries()
    {
        var group = Selected;
        entries.ItemsSource = group?.Items.Select(path => new EntryRow(path)).ToArray();
        title.Text = group?.Name ?? Localization.T("Kategori öğeleri");
        count.Text = group switch
        {
            null => "",
            { Items.Count: 1 } => Localization.T("1 öğe"),
            _ => Localization.F("{0} öğe", group.Items.Count),
        };
        empty.Text = Localization.T(group == null ? "Önce bir kategori seçin veya oluşturun." : "Bu kategori boş.");
        emptyState.Visibility = group?.Items.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
        foreach (var button in categoryActions) button.IsEnabled = group != null;
        removeEntries.IsEnabled = false;
    }

    void BeginEdit(AppGroup? group)
    {
        editingGroup = group;
        editorTitle.Text = Localization.T(group == null ? "Yeni kategori" : "Yeniden adlandır");
        name.Text = group?.Name ?? "";
        editor.Visibility = Visibility.Visible;
        SetStatus("");
        name.Focus();
        name.SelectAll();
    }

    void EndEdit()
    {
        if (editor.Visibility != Visibility.Visible) return;
        editor.Visibility = Visibility.Collapsed;
        editingGroup = null;
        SetStatus("");
    }

    void CommitEdit()
    {
        var value = name.Text.Trim();
        if (value.Length == 0)
        {
            SetStatus(Localization.T("Kategori adını yazın."));
            name.Focus();
            return;
        }
        if (App.Settings.Categories.Any(group => group != editingGroup && group.Name.Equals(value, StringComparison.OrdinalIgnoreCase)))
        {
            SetStatus(Localization.T("Bu kategori adı zaten kullanılıyor."));
            name.Focus();
            return;
        }
        var category = editingGroup ?? new AppGroup();
        category.Name = value;
        if (editingGroup == null) App.Settings.Categories.Add(category);
        EndEdit();
        App.Settings.Save();
        Refresh(category);
    }

    void AddReferences(AppGroup group, IEnumerable<string> paths)
    {
        foreach (var path in paths) DockCategories.AddReference(group, path);
        App.Settings.Save();
        LoadEntries();
    }

    void PickFiles()
    {
        if (Selected is not { } group) return;
        var picker = new OpenFileDialog { Title = Localization.T("Dosya ekle…"), Multiselect = true };
        if (picker.ShowDialog(this) == true) AddReferences(group, picker.FileNames);
    }

    void PickFolder()
    {
        if (Selected is not { } group) return;
        var picker = new OpenFolderDialog { Title = Localization.T("Klasör ekle…") };
        if (picker.ShowDialog(this) == true) AddReferences(group, [picker.FolderName]);
    }

    void RemoveEntries()
    {
        if (Selected is not { } group) return;
        foreach (var selected in entries.SelectedItems.OfType<EntryRow>().ToArray()) group.Items.Remove(selected.Target);
        App.Settings.Save();
        LoadEntries();
    }

    void RemoveCategory()
    {
        if (Selected is not { } group) return;
        var answer = MessageBox.Show(this, Localization.F("“{0}” kategorisi kaldırılsın mı?", group.Name),
            Title, MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;
        App.Settings.Categories.Remove(group);
        App.Settings.Save();
        Refresh();
        SetStatus("");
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
            App.Settings.Save();
            Refresh();
            SetStatus(Localization.F(DockCategories.ImportResult, result.Categories, result.Added, result.Skipped));
        }
        catch (Exception ex)
        {
            App.Log(ex);
            SetStatus(Localization.F("Kategoriler içe aktarılamadı: {0}", ex.Message));
        }
    }
}
