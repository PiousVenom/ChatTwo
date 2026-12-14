using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace ChatTwo.Ui.Theme;

/// <summary>
/// A Material-style look for Chat 2, modelled on the newer Rotation Solver Reborn UI
/// (dark surfaces, rounded cards, pill buttons, a sidebar with an accent marker).
/// Colours come from the "Kensro Void" palette: near-black violet surfaces,
/// purple primary, cyan accent.
/// </summary>
public static class VoidTheme
{
    private static Plugin Plugin = null!;

    public static void Initialize(Plugin plugin)
    {
        Plugin = plugin;
    }

    // Role colours. Start as the Kensro Void palette; Push() sets them per frame,
    // either to the Void palette or derived from the current Dalamud/ImGui style.
    public static Vector4 Background { get; private set; } = Rgb(0x100C18);
    public static Vector4 SurfaceLow { get; private set; } = Rgb(0x150F20);
    public static Vector4 Surface { get; private set; } = Rgb(0x1A1228);
    public static Vector4 SurfaceHigh { get; private set; } = Rgb(0x281A42);
    public static Vector4 SurfaceHighest { get; private set; } = Rgb(0x34225A);
    public static Vector4 OutlineVariant { get; private set; } = Rgb(0x3C2860);
    public static Vector4 Outline { get; private set; } = Rgb(0x5C2AB2);
    public static Vector4 Primary { get; private set; } = Rgb(0x9E50FF);
    public static Vector4 PrimaryContainer { get; private set; } = Rgb(0x46248A);
    public static Vector4 OnPrimary { get; private set; } = Rgb(0x140826);
    public static Vector4 Lavender { get; private set; } = Rgb(0xB38CFF);
    public static Vector4 Accent { get; private set; } = Rgb(0x40E4FF);
    public static Vector4 OnAccent { get; private set; } = Rgb(0x04222A);
    public static Vector4 Text { get; private set; } = Rgb(0xE8E4F6);
    public static Vector4 TextMuted { get; private set; } = Rgb(0x82789B);

    public static readonly Vector4 InfoContainer = Rgb(0x0E3346);
    public static readonly Vector4 OnInfoContainer = Rgb(0xBFEFFF);
    public static readonly Vector4 WarningContainer = Rgb(0x4A3410);
    public static readonly Vector4 OnWarningContainer = Rgb(0xFFDFA6);
    public static readonly Vector4 Warning = Rgb(0xFFB938);

    public const float Pill = 999f;

    private static float Scale => ImGuiHelpers.GlobalScale;

    public static Vector4 Rgb(uint rgb, float alpha = 1f)
    {
        return new Vector4(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);
    }

    public static Vector4 Alpha(Vector4 colour, float alpha)
    {
        return colour with { W = alpha };
    }

    private static Vector4 Layer(Vector4 container, Vector4 content, float amount)
    {
        return Vector4.Lerp(container, content, amount) with { W = container.W };
    }

    private static void UseVoidPalette()
    {
        Background = Rgb(0x100C18);
        SurfaceLow = Rgb(0x150F20);
        Surface = Rgb(0x1A1228);
        SurfaceHigh = Rgb(0x281A42);
        SurfaceHighest = Rgb(0x34225A);
        OutlineVariant = Rgb(0x3C2860);
        Outline = Rgb(0x5C2AB2);
        Primary = Rgb(0x9E50FF);
        PrimaryContainer = Rgb(0x46248A);
        OnPrimary = Rgb(0x140826);
        Lavender = Rgb(0xB38CFF);
        Accent = Rgb(0x40E4FF);
        OnAccent = Rgb(0x04222A);
        Text = Rgb(0xE8E4F6);
        TextMuted = Rgb(0x82789B);
    }

    /// <summary>
    /// Derives the role colours from the colours currently in effect (Dalamud's style,
    /// or a style chosen with Override Style), so the Material shapes keep those colours.
    /// </summary>
    private static Vector4 Col(ImGuiCol idx) => ImGui.GetStyle().Colors[(int) idx];

    private static void UseStylePalette()
    {
        var bg = Col(ImGuiCol.WindowBg) with { W = 1f };
        var text = Col(ImGuiCol.Text) with { W = 1f };

        Vector4 Over(Vector4 colour) => Vector4.Lerp(bg, colour, Math.Clamp(colour.W, 0f, 1f)) with { W = 1f };
        Vector4 Mix(Vector4 a, Vector4 b, float t) => Vector4.Lerp(a, b, t) with { W = 1f };

        Background = bg;
        SurfaceLow = Mix(bg, text, 0.03f);
        Surface = Mix(bg, text, 0.06f);
        SurfaceHigh = Over(Col(ImGuiCol.FrameBg));
        SurfaceHighest = Over(Col(ImGuiCol.FrameBgHovered));
        OutlineVariant = Over(Col(ImGuiCol.Border));
        Outline = Col(ImGuiCol.Border) with { W = 1f };
        PrimaryContainer = Over(Col(ImGuiCol.TabActive));
        Primary = Mix(PrimaryContainer, text, 0.25f);
        Lavender = Mix(PrimaryContainer, text, 0.50f);
        OnPrimary = bg;
        Accent = Col(ImGuiCol.CheckMark) with { W = 1f };
        OnAccent = bg;
        Text = text;
        TextMuted = Col(ImGuiCol.TextDisabled) with { W = 1f };
    }

    /// <summary>
    /// Pushes the Material look. With <paramref name="voidPalette"/> the Kensro Void colours are pushed too;
    /// without it only the shapes change and the current colours are kept.
    /// Every call must be matched by a <see cref="Pop"/> with the returned scope.
    /// </summary>
    public static Scope Push(bool voidPalette)
    {
        if (voidPalette)
            UseVoidPalette();
        else
            UseStylePalette();

        var colours = voidPalette ? PushVoidColours() : 0;
        var vars = PushShapes();
        return new Scope(colours, vars);
    }

    private static int PushVoidColours()
    {
        var colours = 0;
        void C(ImGuiCol target, Vector4 value)
        {
            ImGui.PushStyleColor(target, value);
            colours++;
        }

        C(ImGuiCol.Text, Text);
        C(ImGuiCol.TextDisabled, TextMuted);
        C(ImGuiCol.WindowBg, Alpha(Background, 0.96f));
        C(ImGuiCol.ChildBg, Vector4.Zero);
        C(ImGuiCol.PopupBg, Alpha(Surface, 0.99f));
        C(ImGuiCol.Border, Alpha(OutlineVariant, 0.80f));
        C(ImGuiCol.BorderShadow, Vector4.Zero);

        C(ImGuiCol.FrameBg, Alpha(SurfaceHigh, 0.90f));
        C(ImGuiCol.FrameBgHovered, Layer(Alpha(SurfaceHigh, 0.90f), Text, 0.08f));
        C(ImGuiCol.FrameBgActive, Layer(Alpha(SurfaceHigh, 0.90f), Primary, 0.18f));

        C(ImGuiCol.TitleBg, SurfaceLow);
        C(ImGuiCol.TitleBgActive, Surface);
        C(ImGuiCol.TitleBgCollapsed, Alpha(SurfaceLow, 0.85f));
        C(ImGuiCol.MenuBarBg, Surface);

        C(ImGuiCol.ScrollbarBg, Vector4.Zero);
        C(ImGuiCol.ScrollbarGrab, Alpha(Outline, 0.45f));
        C(ImGuiCol.ScrollbarGrabHovered, Alpha(Outline, 0.75f));
        C(ImGuiCol.ScrollbarGrabActive, Alpha(Primary, 0.85f));

        C(ImGuiCol.CheckMark, Accent);
        C(ImGuiCol.SliderGrab, Primary);
        C(ImGuiCol.SliderGrabActive, Accent);

        C(ImGuiCol.Button, Alpha(SurfaceHigh, 0.92f));
        C(ImGuiCol.ButtonHovered, Layer(Alpha(SurfaceHigh, 0.92f), Lavender, 0.14f));
        C(ImGuiCol.ButtonActive, Layer(Alpha(SurfaceHigh, 0.92f), Lavender, 0.24f));

        C(ImGuiCol.Header, Alpha(PrimaryContainer, 0.55f));
        C(ImGuiCol.HeaderHovered, Alpha(Text, 0.08f));
        C(ImGuiCol.HeaderActive, Alpha(Primary, 0.22f));

        C(ImGuiCol.Separator, Alpha(OutlineVariant, 0.70f));
        C(ImGuiCol.SeparatorHovered, Alpha(Primary, 0.60f));
        C(ImGuiCol.SeparatorActive, Accent);

        C(ImGuiCol.ResizeGrip, Vector4.Zero);
        C(ImGuiCol.ResizeGripHovered, Alpha(Primary, 0.35f));
        C(ImGuiCol.ResizeGripActive, Alpha(Accent, 0.65f));

        C(ImGuiCol.Tab, Alpha(Surface, 0.90f));
        C(ImGuiCol.TabHovered, Alpha(SurfaceHighest, 0.95f));
        C(ImGuiCol.TabActive, PrimaryContainer);
        C(ImGuiCol.TabUnfocused, Alpha(SurfaceLow, 0.90f));
        C(ImGuiCol.TabUnfocusedActive, Alpha(PrimaryContainer, 0.70f));

        C(ImGuiCol.DockingPreview, Alpha(Primary, 0.70f));
        C(ImGuiCol.DockingEmptyBg, Background);

        C(ImGuiCol.PlotLines, Primary);
        C(ImGuiCol.PlotLinesHovered, Accent);
        C(ImGuiCol.PlotHistogram, Primary);
        C(ImGuiCol.PlotHistogramHovered, Accent);

        C(ImGuiCol.TableHeaderBg, SurfaceHigh);
        C(ImGuiCol.TableBorderStrong, Alpha(Outline, 0.55f));
        C(ImGuiCol.TableBorderLight, Alpha(OutlineVariant, 0.55f));
        C(ImGuiCol.TableRowBg, Vector4.Zero);
        C(ImGuiCol.TableRowBgAlt, Alpha(Text, 0.035f));

        C(ImGuiCol.TextSelectedBg, Alpha(Primary, 0.35f));
        C(ImGuiCol.DragDropTarget, Accent);
        C(ImGuiCol.NavHighlight, Alpha(Accent, 0.70f));
        C(ImGuiCol.NavWindowingHighlight, Alpha(Text, 0.35f));
        C(ImGuiCol.NavWindowingDimBg, Alpha(Rgb(0x0A0612), 0.40f));
        C(ImGuiCol.ModalWindowDimBg, Alpha(Rgb(0x0A0612), 0.55f));

        return colours;
    }

    private static int PushShapes()
    {
        var vars = 0;
        void V(ImGuiStyleVar target, Vector2 value)
        {
            ImGui.PushStyleVar(target, value * Scale);
            vars++;
        }

        void F(ImGuiStyleVar target, float value)
        {
            ImGui.PushStyleVar(target, value);
            vars++;
        }

        V(ImGuiStyleVar.WindowPadding, new Vector2(12f, 10f));
        V(ImGuiStyleVar.FramePadding, new Vector2(10f, 5f));
        V(ImGuiStyleVar.CellPadding, new Vector2(6f, 4f));
        V(ImGuiStyleVar.ItemSpacing, new Vector2(8f, 6f));
        V(ImGuiStyleVar.ItemInnerSpacing, new Vector2(8f, 6f));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowTitleAlign, new Vector2(0f, 0.5f));
        vars++;
        F(ImGuiStyleVar.IndentSpacing, 20f * Scale);
        F(ImGuiStyleVar.ScrollbarSize, 10f * Scale);
        F(ImGuiStyleVar.GrabMinSize, 14f * Scale);
        F(ImGuiStyleVar.WindowBorderSize, 0f);
        F(ImGuiStyleVar.ChildBorderSize, 0f);
        F(ImGuiStyleVar.PopupBorderSize, 1f);
        F(ImGuiStyleVar.FrameBorderSize, 0f);
        F(ImGuiStyleVar.WindowRounding, 16f * Scale);
        F(ImGuiStyleVar.ChildRounding, 12f * Scale);
        F(ImGuiStyleVar.FrameRounding, 8f * Scale);
        F(ImGuiStyleVar.PopupRounding, 12f * Scale);
        F(ImGuiStyleVar.ScrollbarRounding, Pill);
        F(ImGuiStyleVar.GrabRounding, Pill);
        F(ImGuiStyleVar.TabRounding, 8f * Scale);

        return vars;
    }

    public static void Pop(Scope scope)
    {
        if (scope.Vars > 0)
            ImGui.PopStyleVar(scope.Vars);

        if (scope.Colours > 0)
            ImGui.PopStyleColor(scope.Colours);
    }

    public readonly record struct Scope(int Colours, int Vars)
    {
        public static readonly Scope None = new(0, 0);
    }

    public enum ButtonKind
    {
        Filled,
        Tonal,
        Outlined,
    }

    /// <summary>
    /// Pill shaped button, like the "Open first start tutorial" / "What's new" / "Discord" row in RSR.
    /// </summary>
    public static bool PillButton(string label, ButtonKind kind = ButtonKind.Tonal, Vector2 size = default)
    {
        var (fill, content) = kind switch
        {
            ButtonKind.Filled => (Lavender, OnPrimary),
            ButtonKind.Outlined => (Vector4.Zero, Lavender),
            _ => (SurfaceHighest, Text),
        };

        var hover = kind == ButtonKind.Outlined ? Alpha(Lavender, 0.10f) : Layer(fill, content, 0.10f);
        var active = kind == ButtonKind.Outlined ? Alpha(Lavender, 0.18f) : Layer(fill, content, 0.20f);

        using var c1 = ImRaii.PushColor(ImGuiCol.Button, fill);
        using var c2 = ImRaii.PushColor(ImGuiCol.ButtonHovered, hover);
        using var c3 = ImRaii.PushColor(ImGuiCol.ButtonActive, active);
        using var c4 = ImRaii.PushColor(ImGuiCol.Text, content);
        using var c5 = ImRaii.PushColor(ImGuiCol.Border, Alpha(Outline, 0.9f));
        using var s1 = ImRaii.PushStyle(ImGuiStyleVar.FrameRounding, Pill);
        using var s2 = ImRaii.PushStyle(ImGuiStyleVar.FrameBorderSize, kind == ButtonKind.Outlined ? 1f * Scale : 0f);
        using var s3 = ImRaii.PushStyle(ImGuiStyleVar.FramePadding, new Vector2(14f, 6f) * Scale);
        return ImGui.Button(label, size);
    }

    /// <summary>
    /// A round icon button (FontAwesome glyph) for the chat input row.
    /// </summary>
    public static bool IconPill(FontAwesomeIcon icon, string id, bool accent = false)
    {
        var fill = accent ? PrimaryContainer : SurfaceHigh;
        using var c1 = ImRaii.PushColor(ImGuiCol.Button, fill);
        using var c2 = ImRaii.PushColor(ImGuiCol.ButtonHovered, Layer(fill, Lavender, 0.18f));
        using var c3 = ImRaii.PushColor(ImGuiCol.ButtonActive, Layer(fill, Lavender, 0.30f));
        using var c4 = ImRaii.PushColor(ImGuiCol.Text, accent ? Accent : Lavender);
        using var s1 = ImRaii.PushStyle(ImGuiStyleVar.FrameRounding, Pill);

        using (Plugin.FontManager.FontAwesome.Push())
            return ImGui.Button($"{icon.ToIconString()}##{id}");
    }

    /// <summary>
    /// Size of a <see cref="Chip"/> with this label.
    /// </summary>
    public static Vector2 ChipSize(string label, int badge = 0)
    {
        var scale = Scale;
        var visible = label;
        var hidden = visible.IndexOf("##", StringComparison.Ordinal);
        if (hidden >= 0)
            visible = visible[..hidden];

        var width = ImGui.CalcTextSize(visible).X + 24f * scale;
        if (badge > 0)
            width += ImGui.CalcTextSize(badge > 99 ? "99+" : badge.ToString()).X + 18f * scale;

        return new Vector2(width, ImGui.GetTextLineHeight() + 10f * scale);
    }

    /// <summary>
    /// A pill shaped tab for a horizontal tab strip. Selected: purple fill with a cyan underline.
    /// Returns true when clicked.
    /// </summary>
    public static bool Chip(string id, string label, bool selected, int badge = 0)
    {
        var scale = Scale;
        var size = ChipSize(label, badge);
        var start = ImGui.GetCursorScreenPos();
        var clicked = ImGui.InvisibleButton(id, size);
        var hovered = ImGui.IsItemHovered();
        var held = ImGui.IsItemActive();
        var end = start + size;
        var drawList = ImGui.GetWindowDrawList();

        Vector4 fill;
        if (selected)
            fill = Alpha(PrimaryContainer, 0.95f);
        else if (held)
            fill = Layer(SurfaceHigh, Lavender, 0.24f);
        else if (hovered)
            fill = Layer(SurfaceHigh, Lavender, 0.12f);
        else
            fill = Alpha(SurfaceHigh, 0.80f);

        drawList.AddRectFilled(start, end, ImGui.GetColorU32(fill), Pill);
        if (selected)
        {
            var inset = size.Y * 0.5f;
            drawList.AddRectFilled(new Vector2(start.X + inset, end.Y - 3f * scale), new Vector2(end.X - inset, end.Y - 1f * scale), ImGui.GetColorU32(Accent), Pill);
        }

        var textPos = new Vector2(start.X + 12f * scale, start.Y + (size.Y - ImGui.GetTextLineHeight()) / 2f);
        drawList.AddText(textPos, ImGui.GetColorU32(selected ? Text : Alpha(Text, 0.80f)), label);

        if (badge > 0)
        {
            var badgeText = badge > 99 ? "99+" : badge.ToString();
            var badgeSize = ImGui.CalcTextSize(badgeText);
            var badgePad = new Vector2(6f, 0f) * scale;
            var badgeMin = new Vector2(end.X - 8f * scale - badgeSize.X - badgePad.X * 2, start.Y + (size.Y - badgeSize.Y) / 2f);
            drawList.AddRectFilled(badgeMin, badgeMin + badgeSize + badgePad * 2, ImGui.GetColorU32(Accent), Pill);
            drawList.AddText(badgeMin + badgePad, ImGui.GetColorU32(OnAccent), badgeText);
        }

        return clicked;
    }

    /// <summary>
    /// A navigation entry for a sidebar: icon + label, rounded highlight when selected,
    /// a small cyan marker on the left, and an optional unread badge on the right.
    /// Returns true when clicked.
    /// </summary>
    public static bool NavItem(string id, string label, FontAwesomeIcon icon, bool selected, int badge = 0)
    {
        var scale = Scale;
        var padding = new Vector2(10f, 6f) * scale;
        var lineHeight = ImGui.GetTextLineHeight();
        var width = Math.Max(ImGui.GetContentRegionAvail().X, 1f);
        var height = lineHeight + padding.Y * 2;

        var start = ImGui.GetCursorScreenPos();
        var clicked = ImGui.InvisibleButton(id, new Vector2(width, height));
        var hovered = ImGui.IsItemHovered();
        var held = ImGui.IsItemActive();
        var end = start + new Vector2(width, height);

        var drawList = ImGui.GetWindowDrawList();
        var rounding = 10f * scale;

        if (selected)
        {
            drawList.AddRectFilled(start, end, ImGui.GetColorU32(Alpha(PrimaryContainer, 0.85f)), rounding);
            var markerHeight = height * 0.5f;
            var markerTop = start.Y + (height - markerHeight) / 2f;
            drawList.AddRectFilled(new Vector2(start.X + 2f * scale, markerTop), new Vector2(start.X + 5f * scale, markerTop + markerHeight), ImGui.GetColorU32(Accent), Pill);
        }
        else if (hovered || held)
        {
            drawList.AddRectFilled(start, end, ImGui.GetColorU32(Alpha(Text, held ? 0.12f : 0.06f)), rounding);
        }

        var contentColour = ImGui.GetColorU32(selected ? Text : Alpha(Text, 0.82f));
        var iconColour = ImGui.GetColorU32(selected ? Accent : Lavender);

        var iconWidth = 0f;
        using (Plugin.FontManager.FontAwesome.Push())
        {
            var glyph = icon.ToIconString();
            var glyphSize = ImGui.CalcTextSize(glyph);
            iconWidth = Math.Max(glyphSize.X, lineHeight);
            var glyphPos = new Vector2(start.X + padding.X + (iconWidth - glyphSize.X) / 2f, start.Y + (height - glyphSize.Y) / 2f);
            drawList.AddText(glyphPos, iconColour, glyph);
        }

        var badgeWidth = 0f;
        if (badge > 0)
        {
            var badgeText = badge > 99 ? "99+" : badge.ToString();
            var badgeSize = ImGui.CalcTextSize(badgeText);
            var badgePad = new Vector2(6f, 1f) * scale;
            badgeWidth = badgeSize.X + badgePad.X * 2;
            var badgeMin = new Vector2(end.X - padding.X - badgeWidth, start.Y + (height - badgeSize.Y) / 2f - badgePad.Y);
            var badgeMax = badgeMin + badgeSize + badgePad * 2;
            drawList.AddRectFilled(badgeMin, badgeMax, ImGui.GetColorU32(Accent), Pill);
            drawList.AddText(badgeMin + badgePad, ImGui.GetColorU32(OnAccent), badgeText);
        }

        var textPos = new Vector2(start.X + padding.X + iconWidth + 8f * scale, start.Y + (height - lineHeight) / 2f);
        var textMax = end.X - padding.X - (badgeWidth > 0 ? badgeWidth + 4f * scale : 0f);
        var clip = new Vector4(textPos.X, start.Y, Math.Max(textPos.X, textMax), end.Y);
        drawList.PushClipRect(new Vector2(clip.X, clip.Y), new Vector2(clip.Z, clip.W), true);
        drawList.AddText(textPos, contentColour, label);
        drawList.PopClipRect();

        return clicked;
    }

    /// <summary>
    /// Page title with a muted caption under it, like "About / About" at the top of RSR's window.
    /// </summary>
    public static void PageHeader(string title, string? caption = null)
    {
        using (ImRaii.PushColor(ImGuiCol.Text, Lavender))
            ImGui.TextUnformatted(title);

        if (!string.IsNullOrEmpty(caption))
        {
            using (ImRaii.PushColor(ImGuiCol.Text, TextMuted))
                ImGui.TextUnformatted(caption);
        }

        ImGui.Spacing();
    }

    public enum BannerKind
    {
        Info,
        Warning,
    }

    /// <summary>
    /// Full width coloured notice, like RSR's blue tip and amber warning blocks.
    /// </summary>
    public static void Banner(string text, BannerKind kind = BannerKind.Info)
    {
        var scale = Scale;
        var (fill, content, iconColour, icon) = kind switch
        {
            BannerKind.Warning => (WarningContainer, OnWarningContainer, Warning, FontAwesomeIcon.ExclamationTriangle),
            _ => (InfoContainer, OnInfoContainer, Accent, FontAwesomeIcon.Lightbulb),
        };

        var padding = new Vector2(12f, 8f) * scale;
        var width = Math.Max(ImGui.GetContentRegionAvail().X, 1f);

        float iconWidth;
        using (Plugin.FontManager.FontAwesome.Push())
            iconWidth = ImGui.CalcTextSize(icon.ToIconString()).X;

        var textStartX = padding.X + iconWidth + 10f * scale;
        var wrapWidth = Math.Max(width - textStartX - padding.X, 10f);
        var textSize = ImGui.CalcTextSize(text, false, wrapWidth);
        var height = Math.Max(textSize.Y, ImGui.GetTextLineHeight()) + padding.Y * 2;

        var start = ImGui.GetCursorScreenPos();
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(start, start + new Vector2(width, height), ImGui.GetColorU32(fill), 10f * scale);

        using (Plugin.FontManager.FontAwesome.Push())
            drawList.AddText(start + padding, ImGui.GetColorU32(iconColour), icon.ToIconString());

        ImGui.SetCursorScreenPos(start + new Vector2(textStartX, padding.Y));
        using (ImRaii.PushColor(ImGuiCol.Text, content))
        using (ImRaii.TextWrapPos(ImGui.GetCursorPosX() + wrapWidth))
            ImGui.TextUnformatted(text);

        ImGui.SetCursorScreenPos(start);
        ImGui.Dummy(new Vector2(width, height));
    }
}
