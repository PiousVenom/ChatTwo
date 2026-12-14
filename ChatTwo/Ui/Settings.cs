using System.Numerics;
using ChatTwo.Resources;
using ChatTwo.Ui.SettingsTabs;
using ChatTwo.Ui.Theme;
using ChatTwo.Util;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;
using Dalamud.Bindings.ImGui;

namespace ChatTwo.Ui;

public sealed class SettingsWindow : Window
{
    private readonly Plugin Plugin;

    private Configuration Mutable { get; }
    private List<ISettingsTab> Tabs { get; }
    private int CurrentTab;

    private VoidTheme.Scope ThemeScope = VoidTheme.Scope.None;

    // Sidebar icons for the Material look, in the same order as Tabs.
    private static readonly FontAwesomeIcon[] TabIcons =
    [
        FontAwesomeIcon.Desktop,     // Display
        FontAwesomeIcon.Comments,    // Chat log
        FontAwesomeIcon.Smile,       // Emotes
        FontAwesomeIcon.Eye,         // Preview
        FontAwesomeIcon.Font,        // Fonts
        FontAwesomeIcon.Palette,     // Chat colours
        FontAwesomeIcon.Columns,     // Tabs
        FontAwesomeIcon.Database,    // Database
        FontAwesomeIcon.Globe,       // Web interface
        FontAwesomeIcon.Cogs,        // Miscellaneous
        FontAwesomeIcon.History,     // Changelog
        FontAwesomeIcon.InfoCircle,  // About
    ];

    public SettingsWindow(Plugin plugin) : base($"{Language.Settings_Title.Format(Plugin.PluginName)}###chat2-settings")
    {
        Flags = ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(475, 600),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };

        Plugin = plugin;
        Mutable = new Configuration();

        Tabs =
        [
            new Display(Mutable),
            new ChatLogConfig(Plugin, Mutable),
            new Emote(Plugin, Mutable),
            new Preview(Mutable),
            new Fonts(Mutable),
            new ChatColours(Plugin, Mutable),
            new Tabs(Plugin, Mutable),
            new Database(Plugin, Mutable),
            new Webinterface(Plugin, Mutable),
            new Miscellaneous(Mutable),
            new Changelog(Mutable),
            new About()
        ];

        RespectCloseHotkey = false;
        DisableWindowSounds = true;

        Initialise();

        Plugin.Commands.Register("/chat2", "Perform various actions with Chat 2.").Execute += Command;
        Plugin.Interface.UiBuilder.OpenConfigUi += Toggle;
    }

    public void Dispose()
    {
        Plugin.Interface.UiBuilder.OpenConfigUi -= Toggle;
        Plugin.Commands.Register("/chat2").Execute -= Command;
    }

    private void Command(string command, string args)
    {
        if (string.IsNullOrWhiteSpace(args))
            Toggle();
    }

    private void Initialise()
    {
        Mutable.UpdateFrom(Plugin.Config, false);
    }

    public override void PreDraw()
    {
        if (Plugin.Config.MaterialLook)
            ThemeScope = VoidTheme.Push(Plugin.Config.VoidPalette);
    }

    public override void PostDraw()
    {
        if (ThemeScope == VoidTheme.Scope.None)
            return;

        VoidTheme.Pop(ThemeScope);
        ThemeScope = VoidTheme.Scope.None;
    }

    private static string DisplayName(string tabName)
    {
        var idx = tabName.IndexOf("###", StringComparison.Ordinal);
        return idx < 0 ? tabName : tabName[..idx];
    }

    public override void Draw()
    {
        if (ImGui.IsWindowAppearing())
            Initialise();

        if (Plugin.Config.MaterialLook)
        {
            DrawMaterial();
            return;
        }

        using (var table = ImRaii.Table("##chat2-settings-table", 2))
        {
            if (table.Success)
            {
                ImGui.TableSetupColumn("tab", ImGuiTableColumnFlags.WidthFixed);
                ImGui.TableSetupColumn("settings", ImGuiTableColumnFlags.WidthStretch);

                ImGui.TableNextColumn();

                var changed = false;
                for (var i = 0; i < Tabs.Count; i++)
                {
                    if (!ImGui.Selectable($"{Tabs[i].Name}###tab-{i}", CurrentTab == i))
                        continue;

                    CurrentTab = i;
                    changed = true;
                }

                ImGui.TableNextColumn();

                var style = ImGui.GetStyle();
                var height = ImGui.GetContentRegionAvail().Y - style.FramePadding.Y * 2 - style.ItemSpacing.Y - style.ItemInnerSpacing.Y * 2 - ImGui.CalcTextSize("A").Y;

                using var child = ImRaii.Child("##chat2-settings", new Vector2(-1, height));
                if (child.Success)
                    Tabs[CurrentTab].Draw(changed);
            }
        }

        ImGui.Separator();

        var save = ImGui.Button(Language.Settings_Save);

        ImGui.SameLine();

        if (ImGui.Button(Language.Settings_SaveAndClose)) {
            save = true;
            IsOpen = false;
        }

        ImGui.SameLine();

        if (ImGui.Button(Language.Settings_Discard)) {
            IsOpen = false;
        }

        const string buttonLabel = "Anna's Ko-fi";
        const string buttonLabel2 = "Infi's Ko-fi";

        using (ImRaii.PushColor(ImGuiCol.Button, ColourUtil.RgbaToAbgr(0xFF5E5BFF)))
        using (ImRaii.PushColor(ImGuiCol.ButtonHovered, ColourUtil.RgbaToAbgr(0xFF7775FF)))
        using (ImRaii.PushColor(ImGuiCol.ButtonActive, ColourUtil.RgbaToAbgr(0xFF4542FF)))
        using (ImRaii.PushColor(ImGuiCol.Text, 0xFFFFFFFF))
        {
            var buttonWidth = ImGui.CalcTextSize(buttonLabel).X + ImGui.GetStyle().FramePadding.X * 2;
            var buttonWidth2 = ImGui.CalcTextSize(buttonLabel2).X + ImGui.GetStyle().FramePadding.X * 2;
            ImGui.SameLine(ImGui.GetContentRegionAvail().X - buttonWidth - buttonWidth2);

            if (ImGui.Button(buttonLabel2))
                Dalamud.Utility.Util.OpenLink("https://ko-fi.com/infiii");

            ImGui.SameLine();

            if (ImGui.Button(buttonLabel))
                Dalamud.Utility.Util.OpenLink("https://ko-fi.com/lojewalo");
        }

        if (save)
            Save();
    }

    private void Save()
    {
        // calculate all conditions before updating config
        var hideChanged = !Mutable.HideChat && Mutable.HideChat != Plugin.Config.HideChat;
        var languageChanged = Mutable.LanguageOverride != Plugin.Config.LanguageOverride;
        var fontChanged = Mutable.GlobalFontV2 != Plugin.Config.GlobalFontV2
                          || Mutable.JapaneseFontV2 != Plugin.Config.JapaneseFontV2
                          || Mutable.ItalicFontV2 != Plugin.Config.ItalicFontV2
                          || Mutable.ExtraGlyphRanges != Plugin.Config.ExtraGlyphRanges;
        var fontSizeChanged = Math.Abs(Mutable.SymbolsFontSizeV2 - Plugin.Config.SymbolsFontSizeV2) > 0.001
                          || Math.Abs(Mutable.FontSizeV2 - Plugin.Config.FontSizeV2) > 0.001;
        var italicStateChanged = Mutable.ItalicEnabled != Plugin.Config.ItalicEnabled;

        Plugin.Config.UpdateFrom(Mutable, true);

        // save after 60 frames have passed, which should hopefully not
        // commit any changes that cause a crash
        Plugin.DeferredSaveFrames = 60;
        Plugin.MessageManager.ClearAllTabs();
        Plugin.MessageManager.FilterAllTabsAsync();

        if (fontChanged || fontSizeChanged || italicStateChanged)
            Plugin.FontManager.BuildFonts();

        if (languageChanged)
            Plugin.LanguageChanged(Plugin.Interface.UiLanguage);

        if (hideChanged)
            GameFunctions.GameFunctions.SetChatInteractable(true);

        if (Plugin.Config.ShowEmotes)
            Task.Run(EmoteCache.LoadData);

        Initialise();
    }

    private void DrawMaterial()
    {
        var scale = ImGuiHelpers.GlobalScale;
        var style = ImGui.GetStyle();
        var footerHeight = ImGui.GetTextLineHeight() + 12f * scale + style.ItemSpacing.Y * 2 + 4f * scale;
        var bodyTop = ImGui.GetCursorPosY();
        var bodyHeight = ImGui.GetContentRegionAvail().Y - footerHeight;
        var changed = false;

        using (var table = ImRaii.Table("##chat2-settings-material", 2))
        {
            if (table.Success)
            {
                ImGui.TableSetupColumn("nav", ImGuiTableColumnFlags.WidthFixed, 168f * scale);
                ImGui.TableSetupColumn("page", ImGuiTableColumnFlags.WidthStretch);
                ImGui.TableNextColumn();

                using (ImRaii.PushColor(ImGuiCol.ChildBg, VoidTheme.Alpha(VoidTheme.SurfaceLow, 0.90f)))
                using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(8f, 10f) * scale))
                using (ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(0f, 2f) * scale))
                using (var nav = ImRaii.Child("##chat2-settings-nav", new Vector2(-1, bodyHeight), true))
                {
                    if (nav.Success)
                    {
                        VoidTheme.PageHeader(Plugin.PluginName, $"v{Plugin.Interface.Manifest.AssemblyVersion}");
                        ImGui.Separator();
                        ImGui.Spacing();

                        for (var i = 0; i < Tabs.Count; i++)
                        {
                            var icon = i < TabIcons.Length ? TabIcons[i] : FontAwesomeIcon.Cog;
                            if (!VoidTheme.NavItem($"##settings-nav-{i}", DisplayName(Tabs[i].Name), icon, CurrentTab == i))
                                continue;

                            CurrentTab = i;
                            changed = true;
                        }
                    }
                }

                ImGui.TableNextColumn();

                var pageName = DisplayName(Tabs[CurrentTab].Name);
                VoidTheme.PageHeader(pageName, Plugin.PluginName + " / " + pageName);

                var cardHeight = bodyHeight - (ImGui.GetCursorPosY() - bodyTop);
                using (ImRaii.PushColor(ImGuiCol.ChildBg, VoidTheme.Alpha(VoidTheme.Surface, 0.85f)))
                using (ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(14f, 12f) * scale))
                using (var page = ImRaii.Child("##chat2-settings", new Vector2(-1, Math.Max(cardHeight, 50f * scale)), true))
                {
                    if (page.Success)
                        Tabs[CurrentTab].Draw(changed);
                }
            }
        }

        ImGui.Spacing();

        var save = VoidTheme.PillButton(Language.Settings_SaveAndClose, VoidTheme.ButtonKind.Filled);
        if (save)
            IsOpen = false;

        ImGui.SameLine();
        save |= VoidTheme.PillButton(Language.Settings_Save);

        ImGui.SameLine();
        if (VoidTheme.PillButton(Language.Settings_Discard, VoidTheme.ButtonKind.Outlined))
            IsOpen = false;

        const string buttonLabel = "Anna's Ko-fi";
        const string buttonLabel2 = "Infi's Ko-fi";
        var pad = 14f * scale * 2;
        var width = ImGui.CalcTextSize(buttonLabel).X + ImGui.CalcTextSize(buttonLabel2).X + pad * 2 + style.ItemSpacing.X;
        ImGui.SameLine(ImGui.GetContentRegionAvail().X - width);

        if (VoidTheme.PillButton(buttonLabel2, VoidTheme.ButtonKind.Outlined))
            Dalamud.Utility.Util.OpenLink("https://ko-fi.com/infiii");

        ImGui.SameLine();

        if (VoidTheme.PillButton(buttonLabel, VoidTheme.ButtonKind.Outlined))
            Dalamud.Utility.Util.OpenLink("https://ko-fi.com/lojewalo");

        if (save)
            Save();
    }
}
