using System.ComponentModel;
using Microsoft.UI.Xaml;

namespace Wino.Mail.WinUI.Helpers;

/// <summary>
/// Whether the navigation pane is open, for menu templates that change with it. Windows 10 Mail
/// shows folder and account rows as plain text in the open pane and only icons in the collapsed one.
/// The shell updates it; templates bind to <see cref="Current"/> with x:Bind.
/// </summary>
public sealed partial class Win10PaneState : INotifyPropertyChanged
{
    public static Win10PaneState Current { get; } = new();

    private bool _isPaneOpen = true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsPaneOpen
    {
        get => _isPaneOpen;
        set
        {
            if (_isPaneOpen == value)
                return;

            _isPaneOpen = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPaneOpen)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CompactOnlyVisibility)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OpenOnlyVisibility)));
        }
    }

    public Visibility CompactOnlyVisibility => _isPaneOpen ? Visibility.Collapsed : Visibility.Visible;

    public Visibility OpenOnlyVisibility => _isPaneOpen ? Visibility.Visible : Visibility.Collapsed;
}
