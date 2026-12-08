// UiPlaygroundScreen.cs
// Copyright (c) 2026 Thierry Meiers
// All rights reserved.
// AI-assisted development using Mistral Vibe Code;
// all output reviewed and adapted by the author.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoKit.App;
using MonoKit.App.Screens;
using MonoKit.App.Ui;

namespace MonoKit.Demo.Screens;

/// <summary>
///     Exercises every UI widget: text entries (OS keyboard input), sliders, checkboxes,
///     variable selectors, buttons (incl. disabled), a tab view, and a draggable/scrollable
///     clipped window.
/// </summary>
public class UiPlaygroundScreen(AppHost appHost, GameServiceContainer services) : UiScreen(services)
{
    public static readonly string[] DifficultyOptions = ["Easy", "Normal", "Hard", "Nightmare"];

    public override void Initialize()
    {
        DemoTextures.EnsureUiElements(appHost, services.GetService<GraphicsDevice>());
        var font = appHost.ContentProvider.Get<SpriteFont>("default");
        var buttonTex = appHost.ContentProvider.Get<Texture2D>("ui_button");
        var arrowL = appHost.ContentProvider.Get<Texture2D>("ui_arrow_l");
        var arrowR = appHost.ContentProvider.Get<Texture2D>("ui_arrow_r");
        var toggleTrue = appHost.ContentProvider.Get<Texture2D>("ui_toggle_true");
        var toggleFalse = appHost.ContentProvider.Get<Texture2D>("ui_toggle_false");
        var arrowScale = DemoTextures.ScaleFor(arrowL, 36f);
        var toggleScale = DemoTextures.ScaleFor(toggleTrue, 30f);

        Root.BackgroundColor = new Color(18, 18, 26);

        Root.Add(
            MainMenuScreen.MakeButton(
                appHost,
                font,
                buttonTex,
                "Back",
                () => appHost.ScreenManager.PopScreen()
            )
        );

        // ------- Left column: the widget rows -------
        var panel = new UiBox(UiOrientation.Vertical)
        {
            RelX = 0.04f,
            RelY = 0.05f,
            RelWidth = 0.52f,
            RelHeight = 0.9f,
            Gap = 0.06f,
        };
        Root.Add(panel);

        panel.Add(
            new UiText(font, "UI Playground")
            {
                AlignH = UiAlign.Center,
                Scale = 1.6f,
                Color = Color.White,
            }
        );

        var nameEntry = new UiTextEntry(font)
        {
            Placeholder = "Your name...",
            TextColor = Color.White,
            Padding = 8,
            Width = 300,
        };
        var passwordEntry = new UiTextEntry(font)
        {
            Placeholder = "Password...",
            IsPassword = true,
            TextColor = Color.White,
            Width = 300,
        };
        panel.Add(Row(font, "Name", nameEntry));
        panel.Add(Row(font, "Password", passwordEntry));

        panel.Add(
            new UiText(font, "Hello!")
            {
                AlignH = UiAlign.Center,
                Color = Color.MonoGameOrange,
                TextProvider = () =>
                    string.IsNullOrEmpty(nameEntry.Text) ? "Hello!" : $"Hello, {nameEntry.Text}!",
            }
        );

        var volume = new UiSlider(interactive: true)
        {
            LayoutWeight = 1,
            FillColor = Color.MonoGameOrange,
            BgColor = new Color(10, 10, 10),
        };
        volume.Value = 0.5f;
        panel.Add(Row(font, "Volume", volume));

        var vertical = new UiSlider(interactive: true)
        {
            FillColor = Color.CornflowerBlue,
            BgColor = new Color(10, 10, 10),
        };
        panel.Add(Row(font, "Vertical", vertical, weight: 2f));

        var vsync = new UiCheckBox(toggleTrue, toggleFalse) { TextureScale = toggleScale };
        var showFps = new UiCheckBox(toggleTrue, toggleFalse) { TextureScale = toggleScale };
        showFps.State = true;
        var boxes = new UiBox(UiOrientation.Horizontal) { Gap = 0.35f };
        boxes.Add(new UiText(font, "VSync") { Color = Color.White, AlignV = UiAlign.Center });
        boxes.Add(vsync);
        boxes.Add(new UiText(font, "Show FPS") { Color = Color.White, AlignV = UiAlign.Center });
        boxes.Add(showFps);
        panel.Add(Row(font, "Boxes", boxes));

        var difficulty = new UiVariableSelector<string>(arrowL, arrowR, font, DifficultyOptions)
        {
            LabelColor = Color.White,
            ArrowScale = arrowScale,
        };
        panel.Add(Row(font, "Difficulty", difficulty));

        var numbers = new UiVariableSelector<int>(arrowL, arrowR, font, [1, 2, 3, 4, 5])
        {
            LabelColor = Color.White,
            ArrowScale = arrowScale,
        };
        panel.Add(Row(font, "Number", numbers));

        var theme = new UiDropdown<string>(null, font, ["Dark", "Light", "Retro", "Neon"])
        {
            LabelColor = Color.White,
            BackgroundColor = new Color(50, 50, 60),
        };
        theme.ValueChanged += v => DemoAudio.PlayUi(appHost, "confirm");
        panel.Add(Row(font, "Theme", theme));

        var buttons = new UiBox(UiOrientation.Horizontal) { Gap = 0.25f };
        buttons.Add(
            MainMenuScreen.MakeButton(
                appHost,
                font,
                buttonTex,
                "Click me",
                () => DemoAudio.PlayUi(appHost, "confirm")
            )
        );
        var disabled = MainMenuScreen.MakeButton(appHost, font, buttonTex, "Disabled", () => { });
        disabled.Enabled = false;
        buttons.Add(disabled);
        panel.Add(Row(font, "Buttons", buttons));

        var submenu = new UiMenu(buttonTex, font, "More");
        submenu.AddEntry("Action A", () => DemoAudio.PlayUi(appHost, "confirm"));
        submenu.AddEntry("Action B", () => { });
        var menu = new UiMenu(buttonTex, font, "Menu");
        menu.AddEntry("Do something", () => DemoAudio.PlayUi(appHost, "click"));
        menu.AddMenu("More", submenu);
        panel.Add(Row(font, "Menu", menu));

        // ------- Right column: tab view -------
        var tabs = new UiTabView(new Color(30, 30, 38))
        {
            RelX = 0.58f,
            RelY = 0.05f,
            RelWidth = 0.38f,
            RelHeight = 0.55f,
            ActiveTabColor = Color.MonoGameOrange,
        };
        var tabA = new UiContainer { BackgroundColor = new Color(38, 38, 50) };
        var tabB = new UiContainer { BackgroundColor = new Color(38, 38, 50) };
        var tabC = new UiScrollArea { BackgroundColor = new Color(38, 38, 50) };
        tabs.AddTab(
            MainMenuScreen.MakeButton(appHost, font, buttonTex, "Entries", () => { }),
            tabA
        );
        tabs.AddTab(
            MainMenuScreen.MakeButton(appHost, font, buttonTex, "Buttons", () => { }),
            tabB
        );
        tabs.AddTab(MainMenuScreen.MakeButton(appHost, font, buttonTex, "Scroll", () => { }), tabC);
        tabs.Initialize(TabAxis.X, 0.16f);
        Root.Add(tabs);

        // Tab A: a live mirror of the name field plus a selector.
        var tabARow1 = new UiBox(UiOrientation.Vertical) { Gap = 0.2f };
        tabARow1.Add(
            new UiText(font, "Name is")
            {
                AlignH = UiAlign.Center,
                Color = Color.White,
                TextProvider = () => string.IsNullOrEmpty(nameEntry.Text) ? "..." : nameEntry.Text,
            }
        );
        tabARow1.Add(
            new UiVariableSelector<string>(arrowL, arrowR, font, DifficultyOptions)
            {
                LabelColor = Color.White,
                ArrowScale = arrowScale,
                AlignH = UiAlign.Center,
            }
        );
        tabA.Add(tabARow1);

        // Tab B: nested buttons.
        var tabBRow = new UiBox(UiOrientation.Vertical) { Gap = 0.15f };
        tabBRow.Add(
            MainMenuScreen.MakeButton(
                appHost,
                font,
                buttonTex,
                "Confirm",
                () => DemoAudio.PlayUi(appHost, "confirm")
            )
        );
        tabBRow.Add(MainMenuScreen.MakeButton(appHost, font, buttonTex, "Reset", () => { }));
        tabB.Add(tabBRow);

        // Tab C: wheel-scrollable rows in the clipped frame.
        var tabCRows = new UiBox(UiOrientation.Vertical) { Gap = 0.06f, Height = 24 * 40 };
        for (var i = 1; i <= 24; i++)
            tabCRows.Add(new UiText(font, $"Scrollable tab row {i:00}") { Color = Color.White });
        tabC.Add(tabCRows);

        // ------- Draggable, scrollable panel demonstrating edge-accurate clipping -------
        // Pattern: container with a title bar (drag handle) + scrollable content.
        var window = new UiContainer
        {
            X = 760,
            Y = 450,
            Width = 420,
            Height = 240,
            BackgroundColor = new Color(28, 28, 36),
            Draggable = true,
            // Restrict dragging to the title bar area (unscaled coords).
            DragHandle = new Rectangle(0, 0, 420, (int)(240 * 0.12f)),
        };
        var titleBar = new UiContainer
        {
            RelHeight = 0.12f,
            BackgroundColor = new Color(40, 40, 40, 220),
        };
        titleBar.Add(
            new UiText(font, "Scroll & Clip")
            {
                AlignH = UiAlign.Start,
                AlignV = UiAlign.Center,
                Color = Color.White,
            }
        );
        var content = new UiScrollArea { RelY = 0.12f, RelHeight = 0.88f };
        window.Add(titleBar);
        window.Add(content);

        var rows = new UiBox(UiOrientation.Vertical) { Gap = 0.06f, Height = 24 * 40 };
        for (var i = 1; i <= 24; i++)
            rows.Add(new UiText(font, $"Scrollable row {i:00}") { Color = Color.White });
        content.Add(rows);
        Root.Add(window);
    }

    /// <summary>Row with a label on the left and a control filling the right side.</summary>
    private static UiBox Row(SpriteFont font, string label, UiElement control, float weight = 1f)
    {
        var row = new UiBox(UiOrientation.Horizontal) { Gap = 0.05f, LayoutWeight = weight };
        row.Add(
            new UiText(font, label)
            {
                Color = Color.White,
                AlignH = UiAlign.Start,
                LayoutWeight = 0.25f,
            }
        );
        row.Add(control);
        return row;
    }
}
