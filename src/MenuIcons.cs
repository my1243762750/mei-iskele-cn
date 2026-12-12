using System.Collections.Concurrent;

namespace Iskele;

// Shell icon providers may block. Keep them off the Dock's dispatcher and
// transfer only frozen images back to WPF.
static class MenuIcons
{
    static readonly BlockingCollection<(string Location, TaskCompletionSource<ImageSource?> Completion)> queue = new();
    static readonly Lazy<Thread> worker = new(() =>
    {
        var thread = new Thread(ReadIcons) { IsBackground = true, Name = "Dock menu icons" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return thread;
    });

    public static Task<ImageSource?> GetAsync(string location)
    {
        var completion = new TaskCompletionSource<ImageSource?>(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = worker.Value;
        queue.Add((location, completion));
        return completion.Task;
    }

    static void ReadIcons()
    {
        var cache = new Dictionary<string, ImageSource?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (location, completion) in queue.GetConsumingEnumerable())
        {
            if (!cache.TryGetValue(location, out var image))
            {
                try { image = IconCache.ReadShellIcon(location); }
                catch (Exception ex) { App.Log(ex); }
                if (cache.Count >= 256) cache.Clear();
                cache[location] = image;
            }
            completion.SetResult(image);
        }
    }

    public static async Task FillAsync(MenuItem item, string location)
    {
        var icon = await GetAsync(location).ConfigureAwait(false);
        if (icon != null && !item.Dispatcher.HasShutdownStarted)
            await item.Dispatcher.InvokeAsync(() => item.Icon = new Image { Source = icon, Width = 16, Height = 16 });
    }
}
