' How the Sash.UI controls look in this app.

Imports System.Drawing
Imports Sash.UI.Theming

Module Ui

    ' The controls read these as they are created, so this runs before the first
    ' form does (ApplicationEvents.vb). The accent is the RoyalBlue the app has always used.
    ' SashTheme.Validate lists any pair here that is too faint to read.
    Public Sub UseTheme()
        SashTheme.Current = New SashTheme() With {
            .Surface = Color.White,
            .OnAccent = Color.White,
            .Danger = Color.FromArgb(178, 34, 34),
            .DangerHover = Color.FromArgb(150, 27, 27),
            .DangerPressed = Color.FromArgb(122, 21, 21),
            .Page = Color.FromArgb(237, 243, 254),
            .SurfaceBorder = Color.FromArgb(214, 221, 236),
            .Ink = Color.FromArgb(42, 40, 38),
            .InkMuted = Color.FromArgb(84, 86, 96),
            .Accent = Color.FromArgb(65, 105, 225),
            .AccentHover = Color.FromArgb(47, 84, 194),
            .AccentPressed = Color.FromArgb(36, 67, 163),
            .AccentSubtle = Color.FromArgb(245, 248, 255),
            .Outline = Color.FromArgb(112, 118, 138),
            .OutlineFocus = Color.FromArgb(65, 105, 225),
            .Disabled = Color.FromArgb(228, 231, 238),
            .DisabledInk = Color.FromArgb(88, 90, 98)}
    End Sub

End Module
