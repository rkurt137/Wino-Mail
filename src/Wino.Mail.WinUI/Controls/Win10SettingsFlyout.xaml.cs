using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Wino.Core.Domain.Enums;
using Wino.Core.Domain.Interfaces;
using Wino.Core.Domain.Models.Navigation;
using Wino.Core.Domain.Models.Personalization;
using Wino.Mail.ViewModels.Common;
using Wino.Mail.ViewModels.Common.Data;

namespace Wino.Mail.WinUI.Controls;

/// <summary>Asks the shell window to open or close the Windows 10 Settings flyout.</summary>
public sealed record Win10SettingsFlyoutRequested;

/// <summary>
/// Windows 10 Mail's Settings flyout. The section list hands each choice to the shell, which opens
/// the matching Wino settings page; Personalization is edited in place through the same view model
/// and services the full Personalization page uses.
/// </summary>
public sealed partial class Win10SettingsFlyout : UserControl
{
    private const int BackgroundThemeCount = 3;
    private const string DefaultThemeName = "Default";

    private PersonalizationPageViewModel? _personalization;
    private bool _isSynchronizingControls;

    public event EventHandler<WinoPage>? SettingsPageRequested;
    public event EventHandler? WhatsNewRequested;
    public event EventHandler? CloseRequested;

    public ObservableCollection<AppColorViewModel> AccentColors { get; } = [];
    public ObservableCollection<AppThemeBase> BackgroundThemes { get; } = [];

    public Win10SettingsFlyout()
    {
        InitializeComponent();

        AccentGrid.ItemsSource = AccentColors;
        AccentGrid.SelectionChanged += AccentSelectionChanged;
        BackgroundGrid.ItemsSource = BackgroundThemes;
    }

    public bool IsOpen => Visibility == Visibility.Visible;

    /// <summary>The default theme is Windows 10 Mail's "no background picture": a blank tile.</summary>
    public static Microsoft.UI.Xaml.Media.ImageSource? GetBackgroundThumbnail(string themeName, string previewImage)
        => themeName == DefaultThemeName ? null : Views.Settings.ApplicationThemeGalleryPage.GetPreviewImage(previewImage);

    public void Open()
    {
        ShowList();
        Visibility = Visibility.Visible;
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        Visibility = Visibility.Collapsed;
        ReleasePersonalization();
    }

    private void ShowList()
    {
        PersonalizationPanel.Visibility = Visibility.Collapsed;
        ListPanel.Visibility = Visibility.Visible;
    }

    private void CloseClicked(object sender, RoutedEventArgs e) => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void BackClicked(object sender, RoutedEventArgs e)
    {
        ReleasePersonalization();
        ShowList();
    }

    private void SectionClicked(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string pageName } && Enum.TryParse(pageName, out WinoPage page))
            SettingsPageRequested?.Invoke(this, page);
    }

    private void WhatsNewClicked(object sender, RoutedEventArgs e) => WhatsNewRequested?.Invoke(this, EventArgs.Empty);

    private void BrowseClicked(object sender, RoutedEventArgs e)
        => SettingsPageRequested?.Invoke(this, WinoPage.ApplicationThemeGalleryPage);

    private async void PersonalizationClicked(object sender, RoutedEventArgs e)
    {
        ListPanel.Visibility = Visibility.Collapsed;
        PersonalizationPanel.Visibility = Visibility.Visible;

        var services = WinoApplication.Current.Services;
        _personalization ??= services.GetRequiredService<PersonalizationPageViewModel>();
        _personalization.Dispatcher = new WinUIDispatcher(DispatcherQueue);

        try
        {
            await _personalization.InitializeSettingsAsync();
            await LoadBackgroundThemesAsync(services.GetRequiredService<INewThemeService>());
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "The Windows 10 settings flyout could not load personalization.");
        }

        SynchronizeControls();
    }

    private async System.Threading.Tasks.Task LoadBackgroundThemesAsync(INewThemeService themeService)
    {
        var themes = await themeService.GetAvailableThemesAsync();

        // "No background picture" is the default theme; then the first few pictures, as Windows 10 Mail
        // offered a short row with Browse for the rest.
        var defaultTheme = themes.FirstOrDefault(theme => theme.ThemeName == DefaultThemeName);
        var pictures = themes.Where(theme => theme.AppThemeType == AppThemeType.PreDefined && theme.ThemeName != DefaultThemeName).Take(BackgroundThemeCount);

        BackgroundThemes.Clear();
        foreach (var theme in new[] { defaultTheme }.Concat(pictures).OfType<AppThemeBase>())
        {
            await theme.LoadPreviewImageAsync();
            BackgroundThemes.Add(theme);
        }

        _isSynchronizingControls = true;
        BackgroundGrid.SelectedItem = BackgroundThemes.FirstOrDefault(theme => theme.Id == themeService.CurrentApplicationThemeId);
        _isSynchronizingControls = false;
    }

    private void SynchronizeControls()
    {
        if (_personalization == null)
            return;

        _isSynchronizingControls = true;
        try
        {
            AccentColors.Clear();
            foreach (var color in _personalization.Colors.Where(color => !color.IsAccentColor))
                AccentColors.Add(color);

            AccentGrid.SelectedItem = _personalization.UseAccentColor ? null : _personalization.SelectedAppColor;
            UseWindowsAccentCheckBox.IsChecked = _personalization.UseAccentColor;

            var theme = _personalization.SelectedElementTheme?.NativeTheme ?? ApplicationElementTheme.Default;
            LightModeRadio.IsChecked = theme == ApplicationElementTheme.Light;
            DarkModeRadio.IsChecked = theme == ApplicationElementTheme.Dark;
            WindowsModeRadio.IsChecked = theme == ApplicationElementTheme.Default;
            LightModeRadio.IsEnabled = DarkModeRadio.IsEnabled = WindowsModeRadio.IsEnabled = _personalization.CanSelectElementTheme;

            var spacing = _personalization.PreferencesService.MailItemDisplayMode;
            SpaciousRadio.IsChecked = spacing == MailListDisplayMode.Spacious;
            MediumRadio.IsChecked = spacing == MailListDisplayMode.Medium;
            CompactRadio.IsChecked = spacing == MailListDisplayMode.Compact;
        }
        finally
        {
            _isSynchronizingControls = false;
        }
    }

    private void AccentSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSynchronizingControls || _personalization == null || AccentGrid.SelectedItem is not AppColorViewModel color)
            return;

        _personalization.SelectedAppColor = color;
        UseWindowsAccentCheckBox.IsChecked = false;
    }

    private void UseWindowsAccentClicked(object sender, RoutedEventArgs e)
    {
        if (_personalization == null)
            return;

        _personalization.UseAccentColor = UseWindowsAccentCheckBox.IsChecked == true;
        SynchronizeControls();
    }

    private async void BackgroundSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isSynchronizingControls || BackgroundGrid.SelectedItem is not AppThemeBase theme)
            return;

        try
        {
            await WinoApplication.Current.Services.GetRequiredService<INewThemeService>().SelectThemeAsync(theme.Id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "The Windows 10 settings flyout could not apply theme {ThemeName}.", theme.ThemeName);
        }
    }

    private void ModeChecked(object sender, RoutedEventArgs e)
    {
        if (_isSynchronizingControls || _personalization == null || sender is not FrameworkElement { Tag: string tag })
            return;

        if (!Enum.TryParse(tag, out ApplicationElementTheme theme))
            return;

        _personalization.SelectedElementTheme = _personalization.ElementThemes.Find(container => container.NativeTheme == theme)
            ?? _personalization.SelectedElementTheme;
    }

    private void SpacingChecked(object sender, RoutedEventArgs e)
    {
        if (_isSynchronizingControls || _personalization == null || sender is not FrameworkElement { Tag: string tag })
            return;

        if (Enum.TryParse(tag, out MailListDisplayMode spacing))
            _personalization.PreferencesService.MailItemDisplayMode = spacing;
    }

    private void ReleasePersonalization()
    {
        // The view model follows theme events while it is active; stop that whenever the panel is left.
        _personalization?.OnNavigatedFrom(NavigationMode.Back, null);
    }
}
