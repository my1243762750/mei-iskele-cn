namespace Iskele;

partial class AppsWidget
{
    internal static void CheckStableHover(DockWindow dock, Action<bool, string> check, string scene)
    {
        var apps = instances.FirstOrDefault(widget => widget.IsDescendantOf(dock.RootGrid));
        var tiles = apps?.row.Children.OfType<FrameworkElement>().Skip(2).Take(2).ToArray();
        if (apps == null || tiles is not { Length: 2 } || apps.categoriesButton == null)
        {
            check(false, $"Hover stability fixture has the two application tiles / {scene}");
            return;
        }

        double firstX = tiles[0].TranslatePoint(new Point(), apps.row).X;
        double firstCenter = firstX + tiles[0].ActualWidth / 2;
        double secondX = tiles[1].TranslatePoint(new Point(), apps.row).X;
        double gap = (firstX + tiles[0].ActualWidth + secondX) / 2;
        double beyondRow = DockWindow.IsTop ? apps.row.ActualHeight + 8 : -8;
        const double frame = 1d / 60;

        void Advance(int frames) { for (var i = 0; i < frames; i++) apps.StepMagnify(frame); }

        apps.ClearMagnify();
        apps.Magnify(new Point(firstCenter, apps.row.ActualHeight / 2), dock);
        Advance(26);
        dock.RootGrid.UpdateLayout();
        double navigationEdge = apps.categoriesButton.TranslatePoint(new Point(apps.categoriesButton.ActualWidth, 0), dock.RootGrid).X;
        double overlayLeft = apps.magnified.Values.Min(state =>
            state.Copy.TransformToAncestor(dock.RootGrid).TransformBounds(new Rect(new Point(), state.Copy.RenderSize)).Left);
        check(overlayLeft + 1 >= navigationEdge && !apps.magnified.ContainsKey(apps.categoriesButton),
            $"The first enlarged icon stays clear of the navigation buttons / {scene}");

        apps.row.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, Environment.TickCount) { RoutedEvent = Mouse.MouseLeaveEvent });
        Advance(14);
        check(apps.magnifyHover && apps.magnified.Values.Any(state => state.Amount > 1.4),
            $"A row mouse-leave alone does not collapse an enlarged icon / {scene}");

        var now = System.Diagnostics.Stopwatch.GetTimestamp();
        var acrossGap = new Point(gap, beyondRow);
        apps.UpdateMagnifyPointer(acrossGap, now);
        Advance(20);
        check(apps.magnifyHover && apps.magnified.Values.Any(state => state.Amount > 1.1),
            $"The enlarged hover area covers the gap between icons outside the base row / {scene}");

        var outside = new Point(-apps.row.ActualWidth - 100, beyondRow);
        apps.UpdateMagnifyPointer(outside, now);
        apps.UpdateMagnifyPointer(outside, now + System.Diagnostics.Stopwatch.Frequency / 25);
        bool briefExitHeld = apps.magnifyHover;
        apps.UpdateMagnifyPointer(outside, now + System.Diagnostics.Stopwatch.Frequency / 10);
        Advance(60);
        check(briefExitHeld && !apps.magnifyHover && apps.magnified.Count == 0 && tiles.All(tile => tile.Opacity == 1),
            $"A brief boundary crossing holds hover, and a real exit restores the icons / {scene}");
        apps.ClearMagnify();
    }
}
