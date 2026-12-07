using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Wino.Core.Domain;
using Wino.Core.Domain.Enums;

namespace Wino.Mail.WinUI.Controls;

/// <summary>
/// Icon from the WinoIcons fonts. FontFamily comes from the implicit style in Styles/WinoIcons.xaml,
/// which follows the element theme and the user's icon style, so it is never set here.
/// FontSize is left to FontIcon's default and to the hosting control (AppBarButton, NavigationViewItem...).
/// The Windows 10 skin swaps the glyphs Windows 10 Mail had for their Segoe MDL2 Assets originals.
/// </summary>
public partial class WinoFontIcon : FontIcon
{
    private static readonly FontFamily Win10IconFont = new("Segoe MDL2 Assets");

    private bool _usesWin10Font;

    public WinoFontIcon()
    {
        // A theme change re-applies a template's ThemeResource font, which would show the MDL2 code point in the Wino font.
        RegisterPropertyChangedCallback(FontFamilyProperty, (_, _) =>
        {
            if (_usesWin10Font && FontFamily != Win10IconFont)
                FontFamily = Win10IconFont;
        });
    }

    [GeneratedDependencyProperty(DefaultValue = WinoIconGlyph.None)]
    public partial WinoIconGlyph Icon { get; set; }

    partial void OnIconChanged(WinoIconGlyph newValue)
    {
        var win10Glyph = GetWin10Glyph(newValue);

        if (win10Glyph != null)
        {
            _usesWin10Font = true;
            FontFamily = Win10IconFont;
            Glyph = win10Glyph;
            return;
        }

        if (_usesWin10Font)
        {
            _usesWin10Font = false;
            ClearValue(FontFamilyProperty);
        }

        Glyph = WinoIconGlyphs.GetGlyph(newValue);
    }

    public static string? GetWin10Glyph(WinoIconGlyph glyph) => glyph switch
    {
        WinoIconGlyph.Reply => "\uE97A",
        WinoIconGlyph.ReplyAll => "\uE8C2",
        WinoIconGlyph.Forward => "\uEE35",
        WinoIconGlyph.Archive => "\uE7B8",
        WinoIconGlyph.UnArchive => "\uE7B8",
        WinoIconGlyph.Delete => "\uE74D",
        WinoIconGlyph.Flag => "\uE7C1",
        WinoIconGlyph.ClearFlag => "\uE7C1",
        WinoIconGlyph.Mail => "\uE715",
        WinoIconGlyph.MarkUnread => "\uE715",
        WinoIconGlyph.MarkRead => "\uE8C3",
        WinoIconGlyph.Attachment => "\uE723",
        WinoIconGlyph.Find => "\uE721",
        WinoIconGlyph.Print => "\uE749",
        WinoIconGlyph.Save => "\uE74E",
        WinoIconGlyph.Calendar => "\uE787",
        WinoIconGlyph.Person => "\uE77B",
        WinoIconGlyph.Folder => "\uE8B7",
        WinoIconGlyph.Add => "\uE710",
        WinoIconGlyph.Dismiss => "\uE711",
        WinoIconGlyph.Move => "\uE8DE",
        WinoIconGlyph.Star => "\uE734",
        WinoIconGlyph.Tag => "\uE8EC",
        WinoIconGlyph.Zoom => "\uE71E",
        _ => null,
    };
}
