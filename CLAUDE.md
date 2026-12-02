# Windows 10 Mail skin for Wino Mail (personal fork)

@AGENTS.md

## Goal

Make this fork of Wino Mail look and feel like the discontinued **Windows 10 Mail** app: clean, flat, fast, light on resources. This is a visual reskin of the WinUI 3 app (`src/Wino.Mail.WinUI`). Don't change sync, storage or the core services unless a skin change truly needs it. Only the Windows app matters; the macOS/iOS/Android targets can be ignored but must not be broken by shared-code edits.

The upstream repo's own rules (AGENTS.md, imported above, and `docs/harness/`) still apply: Native AOT safe code, `x:Bind` over `Binding`, localized strings in `en_US/resources.json`, and so on.

## Where the skin lives

- `src/Wino.Mail.WinUI/Styles/Windows10Skin.xaml` — every skin value (corner radii, pane colors, dividers, selection colors, font). It is merged **last** in `App.xaml`, so its keys win over the WinUI defaults and the Wino styles. Runtime theme dictionaries (`AppThemes/*.xaml`, swapped in by `NewThemeService`) are merged after it, so don't put keys those themes define (`WinoApplicationBackgroundColor`, `AppBarBackgroundColor`, `MailListHeaderBackgroundColor`) in the skin. Use `Win10*` keys instead.
- Prefer adding a `Win10*` resource to the skin file and pointing a view at it, rather than hard-coding values in views.

## Already done (phase 1, from windows10-skin.patch)

- `ControlCornerRadius` / `OverlayCornerRadius` = 0: square corners app-wide.
- The nav pane is painted with the accent color (`SystemAccentColorDark1`). `PaneContentGrid` in `Styles/WinoAppShellNavigationViewStyle.xaml` has `RequestedTheme="Dark"` so pane text is white. Hover and selection are a white wash with no selection pill. InfoBadges in `Styles/ShellMenu/ShellMenuTemplates.xaml` are plain white numbers.
- Message list (`Views/Mail/MailListPage.xaml`) and reading pane (`Views/Mail/MailRenderingPage.xaml`, `ComposePage.xaml`) are flat: no card margin, rounding or shadow, and a 1px divider between list and reading pane.
- Unread messages have a 3px accent bar on the left (a `Rectangle` in the Compact/Medium/Spacious single item templates in `Styles/Mail/MailListItemTemplates.xaml`). The selected row gets a pale accent fill.
- Group headers ("Today", "Yesterday") are plain gray text.
- Solid title bar (`ShellWindow.xaml`), font Segoe UI.
- `Views/Mail/IdlePage.xaml` shows the theme's wallpaper when no message is open (Windows 10's "background picture").

## Target design (from the approved mockup)

Window 1280×800 reference. Segoe UI. Square corners everywhere. No Mica or acrylic on content.

**Left pane:** accent color, white text. 260px expanded, 48px collapsed.
- From top: hamburger (48×48), "New mail" with a + icon, then an "Accounts" heading with each account's name (15px) and email address (12px) and its unread count on the right, then a "Folders" heading with Inbox (count), Drafts, Sent Items, Archive, Junk Email, More.
- Bottom row of 48px icon buttons: Mail, Calendar, People, To Do, Settings. They run horizontally when the pane is expanded and stack vertically when it's collapsed.
- Selected item: white wash at about 20% opacity.

**Title bar:** 32px, solid content color, window title like "Inbox - Gmail".

**Message list:** 360px, solid background, 1px divider on the right.
- Header row: search box (32px tall, 1px gray border, square, search icon on the right), then Sync and Selection-mode icon buttons (36px).
- Under that: "Focused" and "Other" text tabs (14px; the active one is semibold with a 2px accent underline) and an "All ▾" filter on the right.
- Group headers: 12px gray.
- Rows have no gaps between them. Each row has the sender (15px, semibold when unread), then the subject (13px, accent-colored and semibold when unread) with attachment/flag icons and the time (12px) on the right, then a one-line preview (13px gray).
- Unread rows have a 4px accent bar on the left. The selected row is filled with pale accent (#CDE6F7 light, about #35506A dark).
- Row vertical padding: spacious 13px, medium 9px, compact 5px.

**Reading pane:**
- 48px toolbar with text+icon buttons: Reply, Reply all, Forward | (spacer) | Archive, Delete, Set flag, More (…).
- Subject 24px, weight 300.
- Sender block: 40px round avatar with initials, name (15px), then date and "To: You" (13px gray).
- Body 15px with 1.5 line height, max width about 680px.

**Compose** opens inline in the reading pane, not in a popup window:
- Ribbon tabs Format / Insert / Draw / Options (active tab semibold with accent underline), with Discard and Send on the right.
- A B / I / U row.
- Then From, To, Cc & Bcc rows with 1px dividers, a large Subject field (22px, weight 300), and the body.

**Empty reading pane:** the background picture fills it.

**Settings:** a 340px flyout on the right, below the title bar, over the app, with a shadow.
- The list of sections: Manage accounts, Personalization, Automatic replies, Focused inbox, Message list, Reading pane, Signature, Default font, Notifications, Email security, What's new, Help, Trust Center, Feedback, About.
- Personalization has: an accent color swatch grid (6 columns, 40px square swatches), "Use my Windows accent color", background picture thumbnails plus Browse, "Fill entire window", Light / Dark / Use my Windows mode, and folder and message spacing (Spacious / Medium / Compact).

**Calendar:** month view.
- Left pane in accent color with a mini month, a calendar list with colored checkboxes, and "+ Add calendars".
- Command bar: Today, up/down arrows, "Month Year" title (20px), and Day / Week / Work week / Month / Year.
- Month grid with 1px lines. Today's date sits on an accent square. Events are chips with a 3px left bar in the calendar's color.

Colors: light content #FFFFFF, dark content #1F1F1F, divider #E3E3E3 light and #3B3B3B dark, secondary text #5C5C5C light and #C2C2C2 dark. Text must keep at least 4.5:1 contrast.

## Phase 2 to-do (in priority order)

1. Move the search box out of the title bar (`ShellWindow.xaml`, `WinoTitleBarSearchHost`) to the top of the message list, with the Sync and Selection buttons beside it.
2. Paint the title bar strip above the nav pane in the pane color, matching the pane's width as it opens and closes.
3. Reading pane toolbar: text+icon buttons in the order above.
4. Compose: inline ribbon tabs and the field layout above.
5. Settings flyout and Personalization layout as above.
6. Calendar month view restyle.

## Build and run (Windows, PowerShell)

Requires Developer Mode, the .NET SDK in `global.json`, and WinApp CLI 0.7+.

```powershell
winapp run src/Wino.Mail.WinUI/Wino.Mail.WinUI.csproj --arch x64 --detach
```

Or press F5 in VS Code ("Debug Wino Mail (packaged, x64)"). The app installs as "Wino Mail (Debug)". After a XAML change, rebuild and relaunch. Ask me for a screenshot when a change needs a visual check.
