using Microsoft.UI.Xaml.Controls;

namespace Wino.Mail.WinUI.Interfaces;

/// <summary>
/// A search host that shows the shell's search box and synchronization button inside its own
/// layout instead of the title bar. The shell moves both elements into these slots while the
/// page is the active search host and returns them to the title bar afterwards.
/// </summary>
public interface IEmbeddedSearchBoxHost : ITitleBarSearchHost
{
    Border SearchBoxSlotHost { get; }
    Border SynchronizationButtonSlotHost { get; }
}
