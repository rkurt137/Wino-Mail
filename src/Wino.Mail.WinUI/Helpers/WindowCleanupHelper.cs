using System;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT;

namespace Wino.Mail.WinUI.Helpers;

internal static class WindowCleanupHelper
{
    // Shell chrome the window lends to a page (the search box and synchronization button shown in the
    // message list header) belongs to the window, not to the page that happens to host it. Cleaning up
    // that page must not dispose it; the window takes it back and disposes it when it closes.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, object> _lentElements = new();

    public static void MarkLent(object element) => _lentElements.AddOrUpdate(element, element);

    public static void UnmarkLent(object element) => _lentElements.Remove(element);

    public static void CleanupFrame(Frame? frame)
    {
        if (frame == null)
            return;

        CleanupObject(frame.Content);
        ClearNavigationStack(frame);

        frame.Content = null;

        EvictCachedPages(frame);
    }

    /// <summary>
    /// The frame's page cache survives clearing the content and the back stack. Collapsing
    /// the cache size and restoring it drops pages cached as <c>NavigationCacheMode.Enabled</c>.
    /// It does not drop <c>Required</c> pages: the frame keeps those until it is destroyed
    /// itself, which is why no page under the shell is cached as Required.
    /// </summary>
    private static void EvictCachedPages(Frame frame)
    {
        var cacheSize = frame.CacheSize;

        frame.CacheSize = 0;
        frame.CacheSize = cacheSize;
    }

    public static void ClearNavigationStack(Frame? frame)
    {
        if (frame?.IsNavigationStackEnabled != true)
            return;

        if (frame.BackStack.Count > 0)
        {
            frame.BackStack.Clear();
        }

        if (frame.ForwardStack.Count > 0)
        {
            frame.ForwardStack.Clear();
        }
    }

    public static void CleanupObject(object? instance)
    {
        if (instance == null)
            return;

        var visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
        CleanupObject(instance, visited);
    }

    [DynamicWindowsRuntimeCast(typeof(Frame))]
    [DynamicWindowsRuntimeCast(typeof(DependencyObject))]
    private static void CleanupObject(object? instance, HashSet<object> visited)
    {
        if (instance == null || _lentElements.TryGetValue(instance, out _) || !visited.Add(instance))
            return;

        switch (instance)
        {
            case Views.WinoAppShell shell:
                shell.PrepareForWindowClose();
                break;
            case Frame frame:
                CleanupFrame(frame);
                break;
            case BasePage page:
                page.PrepareForClose();
                break;
        }

        if (instance is DependencyObject dependencyObject)
        {
            var childCount = VisualTreeHelper.GetChildrenCount(dependencyObject);
            for (int i = 0; i < childCount; i++)
            {
                CleanupObject(VisualTreeHelper.GetChild(dependencyObject, i), visited);
            }
        }

        if (instance is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
    {
        public static ReferenceEqualityComparer Instance { get; } = new();

        public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);

        public int GetHashCode(object obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
    }
}
